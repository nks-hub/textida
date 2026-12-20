using System.Text.Json;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Text;
using NksHub.Textida.Core.Compare;
using NksHub.Textida.Core.Documents;
using NksHub.Textida.Core.Encodings;
using NksHub.Textida.Core.Secrets;

namespace NksHub.Textida.App.Shell;

internal enum GitReviewKind { File, Section, Hunk, Context, Removed, Added, Note }

/// <summary>Line numbers are one-based. Target points into the working file, even for an index hunk.</summary>
internal sealed record GitReviewRow(CommitEntry Entry, GitReviewKind Kind, string Text, int Target = 1,
    long? OldLine = null, long? NewLine = null, IReadOnlyList<WordSpan>? Words = null, bool Folded = false, bool Staged = false);

/// <summary>A read-only snapshot of both parts of one file's change. Only the displayed lines survive the comparison.</summary>
internal static class GitReviewFile
{
    private const int Context = 2;
    private static readonly CommitBlob Empty = new(false, false, []);

    public static async Task<List<GitReviewRow>> ReadAsync(string root, CommitEntry entry, CommitViewActions actions, CancellationToken token)
    {
        GitReviewRow Note(string text) => new(entry, GitReviewKind.Note, text);
        if (entry.Conflict) return [Note(Loc.Get(K.CommitConflictNote))];
        if (SecretValues.IsSecretFile(entry.Path) || SecretValues.IsSecretFile(entry.From))
            return [Note(Loc.Get(K.GitReviewHidden))];
        try
        {
            token.ThrowIfCancellationRequested();
            // For a rename in the working tree the index still uses the original path.
            string indexPath = entry.Tree is 'R' or 'C' ? entry.From ?? entry.Path : entry.Path;
            CommitBlob? head = entry.HasStaged && entry.Index != 'A' ? await ExistingBlob(entry.From ?? entry.Path, true) : Empty;
            token.ThrowIfCancellationRequested();
            CommitBlob? index = entry.Untracked || entry.Index == 'D' ? Empty : await ExistingBlob(indexPath, false);
            token.ThrowIfCancellationRequested();
            return await Task.Run(() =>
            {
                var rows = new List<GitReviewRow>();
                CommitBlob? disk = Empty;
                if (entry.HasUnstaged && entry.Tree != 'D')
                    disk = ReadDisk(root, entry.Path);

                // A partially staged file can have new lines in front of its staged change.
                var working = entry.HasUnstaged ? Compare(entry, index, disk, token) : default;
                if (entry.HasStaged)
                {
                    var staged = Compare(entry, head, index, token);
                    Section(rows, entry, staged, working.Diff, token, staged: true);
                }
                if (entry.HasUnstaged)
                    Section(rows, entry, working, null, token, staged: false);
                return rows;
            }, token);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or KeyNotFoundException or
                                      InvalidOperationException or ArgumentException or NotSupportedException or FormatException)
        {
            return [Note(Loc.Get(K.CommitFileFailed, ("file", entry.Path), ("reason", ex.Message)))];
        }

        async Task<CommitBlob?> ExistingBlob(string file, bool head)
        {
            var blob = await actions.Blob(file, head);
            return blob is { Exists: true } ? blob : null;
        }
    }

    /// <summary>Do not follow a link from an untracked or replaced path out of the working tree.</summary>
    internal static string? WorkingPath(string root, string path)
    {
        if (Path.IsPathRooted(path)) return null;
        string file = root;
        foreach (var part in path.Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar]))
        {
            if (part is ".." or "." or "" || Path.IsPathRooted(part)) return null;
            file = Path.Combine(file, part);
            if ((File.GetAttributes(file) & FileAttributes.ReparsePoint) != 0) return null;
        }
        return File.Exists(file) ? file : null;
    }

    private static CommitBlob? ReadDisk(string root, string path)
    {
        try
        {
            if (WorkingPath(root, path) is not { } full) return null;
            using var stream = new FileStream(full, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            long length = stream.Length;
            if (length > PluginLimits.GitChunkBytes) return new CommitBlob(true, true, []);
            var bytes = new byte[(int)length];
            stream.ReadExactly(bytes);
            return new CommitBlob(true, false, bytes);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            // A missing working file must not hide a change already staged in the index.
            return null;
        }
    }

    private static DiffSource Source(byte[] bytes)
    {
        var codec = EncodingGuesser.Guess(bytes, true).Codec;
        return new DiffSource(new ArraySnapshot(bytes), codec, codec.BomLengthIn(bytes));
    }

    private static (TextDiff? Diff, string? Note) Compare(CommitEntry entry, CommitBlob? before, CommitBlob? after, CancellationToken token)
    {
        if (before is not { } a || after is not { } b) return (null, Loc.Get(K.GitReviewUnavailable));
        if (a.TooLarge || b.TooLarge) return (null, Loc.Get(K.CommitTooLarge, ("file", entry.Path)));
        if (CommitView.IsBinary(a.Bytes) || CommitView.IsBinary(b.Bytes)) return (null, Loc.Get(K.CommitBinary, ("file", entry.Path)));
        var old = Source(a.Bytes);
        var current = Source(b.Bytes);
        // The editor counts an empty document and a trailing newline as an extra empty line.
        // A new or deleted file must not show a fictitious change on its missing side.
        if (old.Start == old.Length || current.Start == current.Length)
        {
            var left = LineIndex.Build(old, token);
            var right = LineIndex.Build(current, token);
            long removed = FileLines(left);
            long added = FileLines(right);
            if (removed == 0 && added == 0) return (null, null);
            return (new TextDiff([new DiffHunk(0, removed, 0, added)], left, right, true), null);
        }
        var diff = LineDiff.Compute(old, current, ct: token);
        return (diff, null);
    }

    private static long FileLines(LineIndex index) =>
        index.LineCount - (index.OffsetOf(index.LineCount - 1) == index.Source.Length ? 1 : 0);

    private static int Target(long line, TextDiff? working) =>
        (int)(working?.Layout.MapLine(DiffSide.A, line) ?? line) + 1;

    private static void Section(List<GitReviewRow> rows, CommitEntry entry,
        (TextDiff? Diff, string? Note) result, TextDiff? working, CancellationToken token, bool staged)
    {
        // The same range can occur in both sections. Keep their rows distinct for list selection.
        void Add(GitReviewKind kind, string text, int target = 1, long? oldLine = null, long? newLine = null, IReadOnlyList<WordSpan>? words = null) =>
            rows.Add(new(entry, kind, text, target, oldLine, newLine, words, Staged: staged));

        Add(GitReviewKind.Section, Loc.Get(staged ? K.CommitDiffStaged : K.CommitDiffUnstaged));
        if (result.Diff is not { Hunks.Count: > 0 } diff)
        {
            Add(GitReviewKind.Note, result.Note ?? Loc.Get(K.GitReviewNoText));
            return;
        }
        if (!diff.Exact) Add(GitReviewKind.Note, Loc.Get(K.CompareApproximate));
        long previous = 0;
        int remaining = PluginLimits.GitPeekMaxLines;
        for (int h = 0; h < diff.Hunks.Count; h++)
        {
            var hunk = diff.Hunks[h];
            token.ThrowIfCancellationRequested();
            int target = Target(hunk.BStart, working);
            // A range of zero lines points at the line before the change, including 0 at the start of a file.
            long oldStart = hunk.ACount == 0 ? hunk.AStart : hunk.AStart + 1;
            long newStart = hunk.BCount == 0 ? hunk.BStart : hunk.BStart + 1;
            Add(GitReviewKind.Hunk, $"@@ −{oldStart},{hunk.ACount} +{newStart},{hunk.BCount} @@", target);
            int first = (int)Math.Max(previous, hunk.BStart - Context);
            int before = (int)hunk.BStart - first;
            int left = (int)Math.Min(hunk.ACount, remaining);
            int right = (int)Math.Min(hunk.BCount, remaining);
            var oldLines = diff.A.ReadLines(hunk.AStart, left, markTruncation: true);
            var lines = diff.B.ReadLines(first, before + right + Context, markTruncation: true);
            if (lines.Count > before + right && lines[^1].Length == 0 && first + lines.Count == diff.B.LineCount)
                lines.RemoveAt(lines.Count - 1);
            for (int i = 0; i < before; i++)
                Add(GitReviewKind.Context, lines[i], Target(first + i, working), hunk.AStart - before + i + 1, first + i + 1);
            var words = new WordDiffResult[Math.Min(left, right)];
            for (int i = 0; i < words.Length; i++)
            {
                token.ThrowIfCancellationRequested();
                words[i] = WordDiff.Compute(oldLines[i], lines[before + i], maxTokens: 160);
            }
            for (int i = 0; i < left; i++)
                Add(GitReviewKind.Removed, oldLines[i], Target(hunk.BStart + Math.Min(i, Math.Max(0, right - 1)), working),
                    hunk.AStart + i + 1, null, i < words.Length ? words[i].Old : null);
            for (int i = 0; i < right; i++)
                Add(GitReviewKind.Added, lines[before + i], Target(hunk.BStart + i, working), null, hunk.BStart + i + 1, i < words.Length ? words[i].New : null);
            remaining -= Math.Max(left, right);
            if (left < hunk.ACount || right < hunk.BCount || remaining == 0 && hunk != diff.Hunks[^1])
            {
                Add(GitReviewKind.Note, Loc.Get(K.GitReviewCut, ("limit", PluginLimits.GitPeekMaxLines)), target);
                break;
            }
            previous = hunk.BStart + right;
            for (int i = before + right; i < lines.Count; i++)
            {
                if (h + 1 < diff.Hunks.Count && diff.Hunks[h + 1].BStart <= previous) break;
                Add(GitReviewKind.Context, lines[i], Target(previous, working), hunk.AStart + left + i - before - right + 1, previous + 1);
                previous++;
            }
        }
    }
}
