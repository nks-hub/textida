using NksHub.Textida.Core.Documents;
using NksHub.Textida.Core.Search;
using NksHub.Textida.Core.Secrets;

namespace NksHub.Textida.App.Shell;

internal sealed record SearchResultContext(string Before, string Match, string After)
{
    // Keep both the read and the rendered lines bounded even for a single multi-gigabyte line.
    private const int Radius = 16 * 1024;
    private const int Neighbours = 3;

    public static bool IsCurrentFile(SearchSource source)
    {
        if (source.Path is null) return false;
        var info = new FileInfo(source.Path);
        return info.Exists && info.Length == source.Length && info.LastWriteTimeUtc == source.LastWriteUtc;
    }

    // A copy can preserve both the size and the timestamp. Check the portion of the
    // match retained by the scanner too. A clipped or masked preview is not raw text.
    private static bool MatchesPreview(SearchHit hit, ReadOnlySpan<byte> bytes)
    {
        if (hit.Column >= hit.Preview.Length || SecretValues.IsSecretFile(hit.Source.Path)) return true;
        string actual = hit.Source.Codec.GetString(bytes);
        int length = Math.Min(hit.Preview.Length - hit.Column, actual.Length);
        return actual.AsSpan(0, length).SequenceEqual(hit.Preview.AsSpan(hit.Column, length));
    }

    public static bool IsCurrentHit(SearchHit hit, DocumentSnapshot? opened = null)
    {
        if (!IsCurrentFile(hit.Source)) return false;
        var bytes = new byte[(int)Math.Min(hit.Range.Length, Radius)];
        if (opened is null)
        {
            using var stream = new FileStream(hit.Source.Path!, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            stream.Position = hit.Range.Start;
            stream.ReadExactly(bytes);
        }
        else if (opened.ByteLength != hit.Source.Length || opened.Read(hit.Range.Start, bytes) != bytes.Length) return false;
        return MatchesPreview(hit, bytes);
    }

    public static SearchResultContext? Read(SearchHit hit, DocumentSnapshot? snapshot, CancellationToken token)
    {
        var source = hit.Source;
        if (hit.Range.End > source.Length || token.IsCancellationRequested) return null;
        long from = Math.Max(0, hit.Range.Start - Radius);
        int start = (int)(hit.Range.Start - from);
        int count = start + (int)Math.Min(Radius, source.Length - hit.Range.Start);
        byte[] bytes = new byte[count];
        if (source.IsLive)
        {
            if (snapshot is null || snapshot.DocumentId != source.DocumentId || snapshot.Revision != source.Revision ||
                snapshot.ByteLength != source.Length || snapshot.Read(from, bytes) != count) return null;
        }
        else
        {
            if (!IsCurrentFile(source)) return null;
            using var stream = new FileStream(source.Path!, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            stream.Position = from;
            stream.ReadExactly(bytes);
            if (!IsCurrentFile(source)) return null;
        }
        if (token.IsCancellationRequested) return null;
        var codec = source.Codec;
        string left = codec.GetString(bytes.AsSpan(0, start));
        if (from == 0) left = left.TrimStart('\uFEFF');
        int length = (int)Math.Min(hit.Range.Length, count - start);
        if (!source.IsLive && !MatchesPreview(hit, bytes.AsSpan(start, length))) return null;
        string match = codec.GetString(bytes.AsSpan(start, length));
        string right = codec.GetString(bytes.AsSpan(start + length));
        string[] previous = left.ReplaceLineEndings("\n").Split('\n').TakeLast(Neighbours + 1).ToArray();
        string[] following = right.ReplaceLineEndings("\n").Split('\n').Take(Neighbours + 1).ToArray();
        for (int i = 0; i + 1 < previous.Length; i++) previous[i] = Clip(previous[i]);
        if (previous[^1].Length > 36)
        {
            int at = previous[^1].Length - 36;
            if (char.IsLowSurrogate(previous[^1][at])) at++;
            previous[^1] = "…" + previous[^1][at..];
        }
        for (int i = 0; i < following.Length; i++) following[i] = Clip(following[i]);
        return new(string.Join('\n', previous), Clip(match.ReplaceLineEndings("↵")), string.Join('\n', following));
    }

    private static string Clip(string line) =>
        line.Length <= 160 ? line : line[..(char.IsHighSurrogate(line[159]) ? 159 : 160)] + "…";
}
