using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace NksHub.Textida.Core.Markdown;

/// <summary>Why a text cannot be drawn as an SVG picture.</summary>
public enum SvgProblem
{
    None,

    /// <summary>The text is not well-formed XML; the line and column say where.</summary>
    Malformed,

    /// <summary>The root element is not <c>svg</c>.</summary>
    NotSvg,

    /// <summary>The picture nests too deep, refers to itself, or its references multiply into more elements than a preview draws.</summary>
    TooComplex,
}

/// <summary>What <see cref="SvgSanitizer.Clean"/> made of a text: the SVG that is safe to draw, or the reason there is none with the 1-based place of the error (0 when unknown).</summary>
public readonly record struct SvgSource(string? Svg, SvgProblem Problem = SvgProblem.None, int Line = 0, int Column = 0);

/// <summary>
/// Rewrites the text of an SVG file into one a renderer may draw without leaving the document (P9.3.5, P6.2.7). Nothing of the result runs or points outside: scripts and event attributes are dropped, a
/// reference stays only when it names an element of the same document (<c>#id</c>), a picture only when it is embedded raster data within the pixel limit, and the document type, processing instructions and
/// style imports go. The reader resolves nothing outside the text, so an entity kept in another file or at an address is empty and nested entities stop at a size limit. The same pass bounds the work of the renderer: the nesting
/// depth, the depth of references and the number of elements once every reference is followed, so a picture that multiplies itself is refused instead of drawn.
/// shortcut: a style sheet or style attribute that contains a backslash is dropped whole, and embedded pictures other than base64 raster data (a nested SVG, percent-encoded data) are dropped; add a CSS
/// escape decoder or a nested pass when a real file needs one.
/// </summary>
public static partial class SvgSanitizer
{
    /// <summary>Deepest nesting of elements, counted through references. Decided: far above what drawing programs write (tens of levels) and far below where a recursive renderer runs out of stack; changed only when a real file asks for it.</summary>
    public const int MaxDepth = 128;

    /// <summary>Longest chain of references (an element that uses an element that uses another). Decided: real files stay under five; the time to draw a chain grows faster than its length; changed only when a real file asks for it.</summary>
    public const int MaxReferenceDepth = 16;

    /// <summary>Most elements a picture may have once every reference is followed. Decided: a round limit that keeps the drawing of the worst accepted picture to seconds off the UI thread; changed only when a measurement asks for it.</summary>
    public const int MaxElements = 100_000;

    /// <summary>Most characters entities of the document type may expand to. Decided: the size of the largest text the preview draws.</summary>
    private const int MaxEntityChars = 1 << 20;

    private const string XmlNamespace = "http://www.w3.org/XML/1998/namespace";

    private readonly record struct Node(int Parent, string Name, string? Id, string? Classes);

    /// <summary>A rule of a style sheet that points at elements of the document: the text before its block and the ids its block refers to.</summary>
    private sealed record SheetRule(string Prelude, List<string> Targets);

    [GeneratedRegex(@"@import\b[^;]*;?", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ImportRule();

    [GeneratedRegex(@"([.#]?)(-?[A-Za-z_][\w-]*)", RegexOptions.CultureInvariant)]
    private static partial Regex SelectorName();

    /// <summary>Cleans <paramref name="text"/>; <paramref name="maxImagePixels"/> is the most pixels all embedded pictures may have together.</summary>
    public static SvgSource Clean(string text, long maxImagePixels)
    {
        var nodes = new List<Node>();
        var references = new List<(int From, string Target)>();
        var ids = new Dictionary<string, int>(StringComparer.Ordinal);
        var rules = new List<SheetRule>();
        var output = new StringBuilder(text.Length);
        long pixelsLeft = maxImagePixels;
        try
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Parse, XmlResolver = null, MaxCharactersFromEntities = MaxEntityChars, IgnoreComments = true, IgnoreProcessingInstructions = true };
            using var reader = XmlReader.Create(new StringReader(text), settings);
            using var writer = XmlWriter.Create(output, new XmlWriterSettings { OmitXmlDeclaration = true, NewLineHandling = NewLineHandling.None });
            var open = new Stack<int>();
            bool more = reader.Read();
            while (more)
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        string name = reader.LocalName;
                        if (nodes.Count == 0 && name != "svg") return new(null, SvgProblem.NotSvg);
                        if (reader.Depth >= MaxDepth) return new(null, SvgProblem.TooComplex);
                        if (name == "script")
                        {
                            reader.Skip();
                            more = !reader.EOF;
                            continue;
                        }
                        int index = nodes.Count;
                        bool empty = reader.IsEmptyElement;
                        writer.WriteStartElement(reader.Prefix, name, reader.NamespaceURI);
                        var (id, classes) = CopyAttributes(reader, writer, name, index, ids, references, ref pixelsLeft);
                        nodes.Add(new Node(open.Count > 0 ? open.Peek() : -1, name, id, classes));
                        if (name == "style" && !empty)
                        {
                            writer.WriteString(CleanCss(reader.ReadElementContentAsString(), rules, null));
                            writer.WriteEndElement();
                            more = !reader.EOF;
                            continue;
                        }
                        if (empty) writer.WriteEndElement();
                        else open.Push(index);
                        break;
                    case XmlNodeType.EndElement:
                        writer.WriteFullEndElement();
                        open.Pop();
                        break;
                    case XmlNodeType.Text or XmlNodeType.CDATA or XmlNodeType.Whitespace or XmlNodeType.SignificantWhitespace:
                        if (open.Count > 0) writer.WriteString(reader.Value);
                        break;
                }
                more = reader.Read();
            }
        }
        catch (XmlException e)
        {
            return new(null, SvgProblem.Malformed, e.LineNumber, e.LinePosition);
        }
        catch (Exception e) when (e is ArgumentException or InvalidOperationException) // a name or a character the writer refuses
        {
            return new(null, SvgProblem.Malformed);
        }
        if (nodes.Count == 0) return new(null, SvgProblem.Malformed);
        AddSheetReferences(nodes, rules, references);
        return Bounded(nodes, references, ids) ? new(output.ToString()) : new(null, SvgProblem.TooComplex);
    }

    /// <summary>Writes the attributes of the element the reader stands on that are safe to keep and records the elements they refer to; returns the id and the classes of the element.</summary>
    private static (string? Id, string? Classes) CopyAttributes(XmlReader reader, XmlWriter writer, string element, int index, Dictionary<string, int> ids, List<(int, string)> references, ref long pixelsLeft)
    {
        string? id = null, classes = null;
        if (!reader.MoveToFirstAttribute()) return (null, null);
        do
        {
            string name = reader.LocalName, value = reader.Value;
            bool declaration = reader.Prefix == "xmlns" || reader.Prefix.Length == 0 && name == "xmlns";
            if (!declaration)
            {
                if (name.StartsWith("on", StringComparison.OrdinalIgnoreCase) || name == "base" && reader.NamespaceURI == XmlNamespace) continue;
                if (name is "href" or "src")
                {
                    string target = value.Trim();
                    if (target.StartsWith('#') && IsId(target.AsSpan(1)))
                    {
                        if (element != "a") references.Add((index, target[1..]));
                    }
                    else if (element is not ("image" or "feImage") || !IsEmbeddedPicture(target, ref pixelsLeft)) continue;
                }
                else if (name == "style" || value.Contains("url(", StringComparison.OrdinalIgnoreCase))
                {
                    var targets = new List<string>();
                    value = CleanCss(value, null, targets);
                    if (value.Length == 0) continue;
                    foreach (var target in targets) references.Add((index, target));
                }
                else if (name == "id" && reader.NamespaceURI.Length == 0)
                {
                    if (!ids.TryAdd(value, index)) continue; // a second element with the id is never the one a reference finds
                    id = value;
                }
                else if (name == "class") classes = value;
            }
            writer.WriteAttributeString(reader.Prefix, name, reader.NamespaceURI, value);
        }
        while (reader.MoveToNextAttribute());
        reader.MoveToElement();
        return (id, classes);
    }

    private static bool IsId(ReadOnlySpan<char> id) => id.Length > 0 && id.IndexOfAny(" \t\r\n()'\"\\%#") < 0;

    /// <summary>True for a <c>data:</c> address that holds a base64 raster picture of a kind every preview draws whose pixels fit in what is left of the limit; the pixels are taken from it.</summary>
    private static bool IsEmbeddedPicture(string address, ref long pixelsLeft)
    {
        int comma = address.IndexOf(',');
        if (comma < 0 || !address.StartsWith("data:", StringComparison.OrdinalIgnoreCase) || !address.AsSpan(0, comma).EndsWith(";base64", StringComparison.OrdinalIgnoreCase)) return false;
        byte[] bytes;
        try { bytes = Convert.FromBase64String(address[(comma + 1)..]); }
        catch (FormatException) { return false; }
        if (RasterImage.FormatName(bytes) is null or "ICO" || RasterImage.Size(bytes) is not { Width: > 0, Height: > 0 } size) return false;
        long pixels = (long)size.Width * size.Height;
        if (pixels > pixelsLeft) return false;
        pixelsLeft -= pixels;
        return true;
    }

    /// <summary>
    /// Cleans the text of a style sheet (<paramref name="rules"/> given) or of one attribute (<paramref name="targets"/> given): comments and imports go, and <c>url(...)</c> stays only when it names an
    /// element of the document, which is recorded with the rule or the attribute it stands in. Empty when the text has a backslash, whose escapes could spell any of this.
    /// </summary>
    private static string CleanCss(string css, List<SheetRule>? rules, List<string>? targets)
    {
        if (css.Contains('\\')) return "";
        for (int start; (start = css.IndexOf("/*", StringComparison.Ordinal)) >= 0;)
        {
            int end = css.IndexOf("*/", start + 2, StringComparison.Ordinal);
            css = end < 0 ? css[..start] : string.Concat(css.AsSpan(0, start), " ", css.AsSpan(end + 2));
        }
        css = ImportRule().Replace(css, " ");
        var result = new StringBuilder(css.Length);
        var blocks = new Stack<SheetRule>();
        int statement = 0;
        char quote = '\0';
        for (int i = 0; i < css.Length; i++)
        {
            char c = css[i];
            if (css.AsSpan(i).StartsWith("url(", StringComparison.OrdinalIgnoreCase))
            {
                int close = css.IndexOf(')', i);
                if (close < 0) break;
                var inner = css.AsSpan(i + 4, close - i - 4).Trim().Trim("'\"").Trim();
                var into = rules is null ? targets : blocks.Count > 0 && !blocks.Peek().Prelude.StartsWith('@') ? blocks.Peek().Targets : null;
                if (into is not null && inner.StartsWith("#") && IsId(inner[1..]))
                {
                    into.Add(inner[1..].ToString());
                    result.Append(css, i, close - i + 1);
                }
                else result.Append("none");
                i = close;
                continue;
            }
            result.Append(c);
            if (quote != '\0')
            {
                if (c == quote || c == '\n') quote = '\0';
            }
            else if (c is '"' or '\'') quote = c;
            else if (rules is null) continue;
            else if (c == '{')
            {
                var rule = new SheetRule(result.ToString(statement, result.Length - 1 - statement).Trim(), []);
                rules.Add(rule);
                blocks.Push(rule);
                statement = result.Length;
            }
            else if (c is '}' or ';')
            {
                if (c == '}' && blocks.Count > 0) blocks.Pop();
                statement = result.Length;
            }
        }
        return result.ToString();
    }

    /// <summary>
    /// Gives every element a rule of a style sheet may select a reference to what the rule points at. The selector is not evaluated: an element counts when its name, its id or one of its classes is
    /// written anywhere in it, and every element counts for a selector with <c>*</c>, an attribute test or a function, so the count is never too low.
    /// </summary>
    private static void AddSheetReferences(List<Node> nodes, List<SheetRule> rules, List<(int From, string Target)> references)
    {
        var everywhere = new List<string>();
        var byName = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        var byId = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var byClass = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var rule in rules)
        {
            if (rule.Targets.Count == 0) continue;
            var names = SelectorName().Matches(rule.Prelude);
            if (names.Count == 0 || rule.Prelude.AsSpan().IndexOfAny("*[(") >= 0) everywhere.AddRange(rule.Targets);
            else
                foreach (Match match in names)
                {
                    var map = match.Groups[1].Value switch { "." => byClass, "#" => byId, _ => byName };
                    if (!map.TryGetValue(match.Groups[2].Value, out var list)) map[match.Groups[2].Value] = list = [];
                    list.AddRange(rule.Targets);
                }
        }
        if (everywhere.Count + byName.Count + byId.Count + byClass.Count == 0) return;
        for (int i = 0; i < nodes.Count && references.Count <= MaxElements; i++)
        {
            var node = nodes[i];
            foreach (var target in everywhere) references.Add((i, target));
            if (byName.TryGetValue(node.Name, out var named)) foreach (var target in named) references.Add((i, target));
            if (node.Id is not null && byId.TryGetValue(node.Id, out var known)) foreach (var target in known) references.Add((i, target));
            if (node.Classes is null) continue;
            foreach (var part in node.Classes.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
                if (byClass.TryGetValue(part, out var classed)) foreach (var target in classed) references.Add((i, target));
        }
    }

    /// <summary>
    /// True when the picture stays within <see cref="MaxDepth"/>, <see cref="MaxReferenceDepth"/> and <see cref="MaxElements"/> with every reference followed. The sums are repeated until they stop
    /// growing; a reference that leads back to itself grows them past a limit, so a cycle is refused too.
    /// </summary>
    private static bool Bounded(List<Node> nodes, List<(int From, string Target)> references, Dictionary<string, int> ids)
    {
        if (references.Count > MaxElements) return false;
        int count = nodes.Count;
        var targets = new List<int>?[count];
        foreach (var (from, target) in references)
            if (ids.TryGetValue(target, out int to)) (targets[from] ??= []).Add(to);
        var total = new long[count];
        var depth = new int[count];
        var hops = new int[count];
        var childTotal = new long[count];
        var childDepth = new int[count];
        var childHops = new int[count];
        for (bool changed = true; changed;)
        {
            changed = false;
            Array.Clear(childTotal);
            Array.Clear(childDepth);
            Array.Clear(childHops);
            for (int i = count - 1; i >= 0; i--) // a child stands after its parent, so the sums of the children are ready
            {
                long t = 1 + childTotal[i];
                int d = 1 + childDepth[i], h = childHops[i];
                if (targets[i] is { } list)
                    foreach (int to in list)
                    {
                        t += Math.Max(1, total[to]);
                        d = Math.Max(d, 1 + depth[to]);
                        h = Math.Max(h, 1 + hops[to]);
                    }
                if (t > MaxElements || d > MaxDepth || h > MaxReferenceDepth) return false;
                changed |= t != total[i] || d != depth[i] || h != hops[i];
                total[i] = t;
                depth[i] = d;
                hops[i] = h;
                if (nodes[i].Parent is >= 0 and var parent)
                {
                    childTotal[parent] += t;
                    childDepth[parent] = Math.Max(childDepth[parent], d);
                    childHops[parent] = Math.Max(childHops[parent], h);
                }
            }
        }
        return true;
    }
}
