using System.IO.Enumeration;
using NksHub.Textida.Core.Documents;
using NksHub.Textida.Core.Encodings;

namespace NksHub.Textida.Core.Secrets;

/// <summary>A run of characters in a text that holds a secret value (the value of a <c>.env</c> variable, quotes included).</summary>
public readonly record struct SecretSpan(int Start, int Length)
{
    public int End => Start + Length;
}

/// <summary>
/// The one filter that decides which part of a file is a secret and hides it. The renderer, the minimap, the clipboard, the search previews and the
/// plugin API all take their answer from here, so a value is hidden everywhere or nowhere. Hiding changes only what is shown or handed out; the
/// file and the document keep their bytes.
/// </summary>
public static class SecretValues
{
    /// <summary>What replaces a hidden value, whatever its length.</summary>
    public const string Placeholder = "••••";

    /// <summary>
    /// The default of the setting <c>files.secretFilePatterns</c>: <c>.env</c>, <c>.env.*</c> (<c>.env.local</c>) and <c>*.env</c> (<c>prod.env</c>).
    /// Decided: these patterns are the default list of secret files; the setting <c>files.secretFilePatterns</c> replaces it.
    /// </summary>
    public const string DefaultFilePatterns = ".env;.env.*;*.env";

    private static volatile string[] _filePatterns = SplitPatterns(DefaultFilePatterns);

    /// <summary>Name masks of the secret files, separated by semicolons (<c>*</c> and <c>?</c> stand for any text and any one character). The app sets it from the setting.</summary>
    public static string FilePatterns
    {
        get => string.Join(';', _filePatterns);
        set => _filePatterns = SplitPatterns(value);
    }

    private static string[] SplitPatterns(string? text) => text is null ? [] : [.. text.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];

    /// <summary>A file whose variables are secrets: its name (without the folder, in any case) fits one of the <see cref="FilePatterns"/>.</summary>
    public static bool IsSecretFile(string? path)
    {
        if (string.IsNullOrEmpty(path)) return false;
        var name = path.AsSpan(path.AsSpan().LastIndexOfAny('/', '\\') + 1);
        foreach (var mask in _filePatterns)
            if (FileSystemName.MatchesSimpleExpression(mask, name, ignoreCase: true)) return true;
        return false;
    }

    private static int LineEnd(ReadOnlySpan<char> text, int from)
    {
        int i = text[from..].IndexOfAny('\r', '\n');
        return i < 0 ? text.Length : from + i;
    }

    private static int NextLine(ReadOnlySpan<char> text, int lineEnd)
    {
        if (lineEnd >= text.Length) return text.Length;
        return text[lineEnd] == '\r' && lineEnd + 1 < text.Length && text[lineEnd + 1] == '\n' ? lineEnd + 2 : lineEnd + 1;
    }

    private static bool Blank(char c) => c is ' ' or '\t';

    /// <summary>
    /// The values of the variables of a <c>.env</c> text: <c>KEY=value</c>, <c>export KEY=value</c>, values in double, single or back quotes (which may span lines;
    /// the span includes the quotes), unquoted values up to a trailing <c> # comment</c>. Comments, blank lines and empty values hold nothing. A quote that is
    /// never closed hides the rest of the text.
    /// </summary>
    public static List<SecretSpan> Find(ReadOnlySpan<char> text)
    {
        var spans = new List<SecretSpan>();
        int i = 0;
        while (i < text.Length)
        {
            int lineEnd = LineEnd(text, i);
            int p = SkipBlanks(text, i, lineEnd);
            int eq = p >= lineEnd || text[p] == '#' ? -1 : text[p..lineEnd].IndexOf('=');
            i = eq < 0 ? NextLine(text, lineEnd) : AddValue(text, p + eq + 1, lineEnd, spans);
        }
        return spans;
    }

    /// <summary>
    /// What is hidden in a secrets file. Next to the values <see cref="Find"/> returns, a line that is neither a variable nor a comment is hidden whole, and in a file that does not start
    /// with a variable (<c>.env.json</c>, <c>.env.yaml</c>) every line is, because nothing tells there which part of a line is the secret.
    /// </summary>
    /// <param name="typedAt">An offset in the line the user is typing: a name there that has no <c>=</c> yet is not hidden. Negative for none.</param>
    public static List<SecretSpan> FindInFile(ReadOnlySpan<char> text, int typedAt = -1)
    {
        var spans = new List<SecretSpan>();
        bool variables = StartsWithVariable(text, typedAt);
        int i = 0;
        while (i < text.Length)
        {
            int lineEnd = LineEnd(text, i);
            int p = SkipBlanks(text, i, lineEnd);
            if (p >= lineEnd || (variables && text[p] == '#') || IsTypedName(text[p..lineEnd], i, lineEnd, typedAt)) i = NextLine(text, lineEnd);
            else if (variables && VariableLength(text[p..lineEnd]) is > 0 and var name) i = AddValue(text, p + name, lineEnd, spans);
            else
            {
                spans.Add(new SecretSpan(p, text[p..lineEnd].TrimEnd(" \t").Length));
                i = NextLine(text, lineEnd);
            }
        }
        return spans;
    }

    private static bool StartsWithVariable(ReadOnlySpan<char> text, int typedAt)
    {
        for (int i = 0; i < text.Length;)
        {
            int lineEnd = LineEnd(text, i);
            int p = SkipBlanks(text, i, lineEnd);
            if (p < lineEnd && text[p] != '#' && !IsTypedName(text[p..lineEnd], i, lineEnd, typedAt)) return VariableLength(text[p..lineEnd]) > 0;
            i = NextLine(text, lineEnd);
        }
        return true;
    }

    private static bool IsTypedName(ReadOnlySpan<char> line, int lineStart, int lineEnd, int typedAt) =>
        typedAt >= lineStart && typedAt <= lineEnd && NameLength(line) == line.TrimEnd(" \t").Length;

    /// <summary>The length of <c>KEY=</c> or <c>export KEY=</c> at the start of a line; 0 when it does not start with a variable.</summary>
    private static int VariableLength(ReadOnlySpan<char> line)
    {
        int p = NameLength(line);
        if (p == 0) return 0;
        p = SkipBlanks(line, p, line.Length);
        return p < line.Length && line[p] == '=' ? p + 1 : 0;
    }

    private static int NameLength(ReadOnlySpan<char> line)
    {
        int start = line.StartsWith("export", StringComparison.Ordinal) && line.Length > 6 && Blank(line[6]) ? SkipBlanks(line, 6, line.Length) : 0;
        int p = start;
        while (p < line.Length && (char.IsAsciiLetterOrDigit(line[p]) || line[p] is '_' or '.' or '-')) p++;
        return p > start ? p : 0;
    }

    private static int SkipBlanks(ReadOnlySpan<char> text, int from, int end)
    {
        while (from < end && Blank(text[from])) from++;
        return from;
    }

    /// <summary>Adds the value that starts after the <c>=</c> at <paramref name="start"/>, if there is one, and returns the start of the line after it.</summary>
    private static int AddValue(ReadOnlySpan<char> text, int start, int lineEnd, List<SecretSpan> spans)
    {
        start = SkipBlanks(text, start, lineEnd);
        int end;
        if (start < lineEnd && text[start] is '"' or '\'' or '`')
        {
            char quote = text[start];
            int k = start + 1;
            while (k < text.Length && text[k] != quote) k += quote == '"' && text[k] == '\\' && k + 1 < text.Length ? 2 : 1;
            end = k < text.Length ? k + 1 : text.Length;
        }
        else
        {
            end = start;
            for (int k = start; k < lineEnd; k++)
            {
                if (text[k] == '#' && k > start && Blank(text[k - 1])) break;
                if (!Blank(text[k])) end = k + 1;
            }
        }
        if (end > start) spans.Add(new SecretSpan(start, end - start));
        return NextLine(text, LineEnd(text, end));
    }

    /// <summary>
    /// <paramref name="text"/> is the part of the whole text that starts at <paramref name="offset"/>; every part of a secret that lies in it becomes one
    /// <see cref="Placeholder"/>. <paramref name="spans"/> are sorted, as <see cref="FindInFile"/> returns them.
    /// </summary>
    public static string Mask(string text, IReadOnlyList<SecretSpan> spans, int offset = 0)
    {
        if (text.Length == 0 || spans.Count == 0) return text;
        int end = offset + text.Length;
        System.Text.StringBuilder? sb = null;
        int copied = 0;
        foreach (var span in spans)
        {
            if (span.End <= offset) continue;
            if (span.Start >= end) break;
            sb ??= new System.Text.StringBuilder(text.Length);
            int from = Math.Max(span.Start, offset) - offset, to = Math.Min(span.End, end) - offset;
            sb.Append(text, copied, from - copied).Append(Placeholder);
            copied = to;
        }
        return sb is null ? text : sb.Append(text, copied, text.Length - copied).ToString();
    }

    /// <summary>
    /// A single line of a secrets file seen without the text around it (a list of recent edits): the value of a variable is hidden, a comment and a blank line stay,
    /// and any other line may be the rest of a value that spans lines, so it is hidden whole.
    /// </summary>
    public static string MaskLine(string line)
    {
        var trimmed = line.AsSpan().TrimStart();
        if (trimmed.IsEmpty || trimmed[0] == '#') return line;
        return Mask(line, FindInFile(line));
    }

    /// <summary>The first span that contains <paramref name="offset"/>, or null.</summary>
    public static SecretSpan? SpanAt(IReadOnlyList<SecretSpan> spans, int offset)
    {
        foreach (var span in spans)
        {
            if (span.Start > offset) break;
            if (offset < span.End) return span;
        }
        return null;
    }

    /// <summary>Whether [<paramref name="start"/>, <paramref name="end"/>) touches a span; an empty range counts when it lies strictly inside one.</summary>
    public static bool Overlaps(IReadOnlyList<SecretSpan> spans, int start, int end)
    {
        foreach (var span in spans)
        {
            if (span.Start >= Math.Max(end, start + 1)) break;
            if (start == end ? start > span.Start && start < span.End : start < span.End && end > span.Start) return true;
        }
        return false;
    }

    /// <summary>The secrets of a revision as byte ranges of the document (after the byte order mark).</summary>
    public static List<ByteRange> ByteRanges(DocumentSnapshot snapshot, int bomLength)
    {
        var decoded = snapshot.Codec.WithBom(false).Decode(snapshot.ReadBytes(new ByteRange(bomLength, snapshot.ByteLength)));
        return [.. FindInFile(decoded.Text).Select(s => new ByteRange(bomLength + decoded.ByteOffsetOf(s.Start), bomLength + decoded.ByteOffsetOf(s.End)))];
    }

    /// <summary>
    /// The secrets of a revision for a view that shows bytes. A file larger than <paramref name="maxScanBytes"/> is hidden whole, because finding its values
    /// would read all of it.
    /// </summary>
    public static List<ByteRange> HiddenRanges(DocumentSnapshot snapshot, int bomLength, long maxScanBytes) =>
        snapshot.ByteLength > maxScanBytes ? [new ByteRange(bomLength, snapshot.ByteLength)] : ByteRanges(snapshot, bomLength);

    /// <summary>
    /// The parts of <paramref name="text"/> (bytes of the document decoded without a byte order mark, starting at byte <paramref name="start"/>) that lie in
    /// <paramref name="secrets"/>, as character spans of its text. <paramref name="secrets"/> are sorted, as <see cref="ByteRanges"/> returns them.
    /// </summary>
    public static List<SecretSpan> SpansIn(DecodedText text, long start, IReadOnlyList<ByteRange> secrets)
    {
        var spans = new List<SecretSpan>();
        long end = start + text.Bytes.Length;
        foreach (var r in secrets)
        {
            if (r.End <= start) continue;
            if (r.Start >= end) break;
            int from = text.CharIndexOf(Math.Max(r.Start, start) - start), to = text.CharIndexOf(Math.Min(r.End, end) - start);
            if (to > from) spans.Add(new SecretSpan(from, to - from));
        }
        return spans;
    }

    /// <summary>Whether [<paramref name="start"/>, <paramref name="end"/>) of the document touches a secret (an empty range: lies strictly inside one).</summary>
    public static bool Overlaps(IReadOnlyList<ByteRange> secrets, long start, long end)
    {
        foreach (var r in secrets)
        {
            if (r.Start >= Math.Max(end, start + 1)) break;
            if (start == end ? start > r.Start && start < r.End : start < r.End && end > r.Start) return true;
        }
        return false;
    }

    /// <summary>
    /// Overwrites the secret bytes of <paramref name="data"/> (bytes of the document from <paramref name="dataStart"/>) with <c>*</c> written in the encoding
    /// of the document, one per code unit, so the length, the byte offsets and the validity of the text stay as they were.
    /// </summary>
    public static void MaskBytes(Span<byte> data, long dataStart, IReadOnlyList<ByteRange> secrets, TextCodec codec)
    {
        var star = codec.WithBom(false).Encode("*");
        long dataEnd = dataStart + data.Length;
        foreach (var r in secrets)
        {
            if (r.End <= dataStart) continue;
            if (r.Start >= dataEnd) break;
            for (long p = Math.Max(r.Start, dataStart); p < Math.Min(r.End, dataEnd); p++)
                data[(int)(p - dataStart)] = star[(int)((p - r.Start) % star.Length)];
        }
    }
}

/// <summary>
/// Bytes of a document with every secret read as <c>*</c> (see <see cref="SecretValues.MaskBytes"/>). A copy, a histogram or a template that runs over it
/// never sees a value; the document itself is not touched.
/// </summary>
public sealed class MaskedSnapshot(IByteSnapshot inner, IReadOnlyList<ByteRange> secrets, TextCodec codec) : IByteSnapshot
{
    public long ByteLength => inner.ByteLength;

    public int Read(long offset, Span<byte> destination)
    {
        int n = inner.Read(offset, destination);
        SecretValues.MaskBytes(destination[..n], offset, secrets, codec);
        return n;
    }
}
