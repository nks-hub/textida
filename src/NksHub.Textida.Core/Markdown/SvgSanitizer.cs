using System.Collections.Frozen;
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

    /// <summary>The picture nests too deep, refers to itself, or its references multiply into more work than a preview does.</summary>
    TooComplex,
}

/// <summary>What <see cref="SvgSanitizer.Clean"/> made of a text: the SVG that is safe to draw, or the reason there is none with the 1-based place of the error (0 when unknown).</summary>
public readonly record struct SvgSource(string? Svg, SvgProblem Problem = SvgProblem.None, int Line = 0, int Column = 0);

/// <summary>
/// Rewrites the text of an SVG file into one a renderer may draw without leaving the document (P9.3.5, P6.2.7). The result is put together only from what is listed here as harmless: the elements that
/// draw (no script, animation, foreign content or SVG font), their geometry and presentation attributes with plain values, and style declarations of presentation properties under selectors made of
/// names, classes and ids. An address stays in three forms: <c>href="#id"</c> on an element that reuses another, <c>url(#id)</c> in a paint, filter, clip, mask or marker, and an embedded raster picture
/// within the pixel limit, written again under the type its bytes have. Whatever is not on a list is left out, so a route the renderer has and this class does not know stays closed. The reader
/// resolves nothing outside the text, so an entity kept in another file or at an address is empty and nested entities stop at a size limit. The same pass bounds the work of the renderer: the nesting
/// depth, the depth of references and the cost of the picture once every reference and every inherited paint is followed, so a picture that multiplies itself is refused instead of drawn.
/// shortcut: a style with a backslash is dropped whole; a rule under an at-rule or with a selector beyond names, classes and ids, a <c>var()</c> value and an embedded picture other than base64 raster
/// data are left out; a pattern or a marker whose content uses another pattern or marker is refused. Add each when a real file needs it, together with its cost.
/// </summary>
public static partial class SvgSanitizer
{
    /// <summary>Deepest nesting of elements, counted through references. Decided: far above what drawing programs write (tens of levels) and far below where a recursive renderer runs out of stack; changed only when a real file asks for it.</summary>
    public const int MaxDepth = 128;

    /// <summary>Longest chain of references (an element that uses an element that uses another). Decided: real files stay under five; the time to draw a chain grows faster than its length; changed only when a real file asks for it.</summary>
    public const int MaxReferenceDepth = 16;

    /// <summary>
    /// Most work a picture may ask for once every reference is followed, counted in plain elements (about 25 µs each in the renderer; see <see cref="Weight"/> for what costs more). Decided: a round
    /// limit that keeps the drawing of the worst accepted picture to seconds off the UI thread; changed only when a measurement asks for it.
    /// </summary>
    public const int MaxElements = 100_000;

    /// <summary>Most characters entities of the document type may expand to. Decided: the size of the largest text the preview draws.</summary>
    private const int MaxEntityChars = 1 << 20;

    /// <summary>Longest selector of a style rule that is read. Decided: several times what drawing programs write; a longer one is left out with its rule.</summary>
    private const int MaxSelectorChars = 1024;

    /// <summary>Characters of text that cost the renderer as much as one plain element. Measured: 900 000 characters in one text element take 6 s.</summary>
    private const int TextCharsPerElement = 4;

    /// <summary>Longest chain of primitives in a filter, each working on the result of another. Measured: the renderer runs out of stack between 300 and 500 in a row. Decided: far below that and above the few tens a drawing program writes.</summary>
    public const int MaxFilterChain = 64;

    private const string SvgNamespace = "http://www.w3.org/2000/svg";
    private const string XlinkNamespace = "http://www.w3.org/1999/xlink";
    private const string XmlNamespace = "http://www.w3.org/XML/1998/namespace";

    /// <summary>
    /// The elements that draw. Left out on purpose: script, foreignObject, the animation elements (they set any attribute when the picture is loaded), SVG fonts, descriptions, and feConvolveMatrix
    /// (a kernel of 100 by 100 ends the process inside the renderer).
    /// </summary>
    private static readonly FrozenSet<string> Elements = new[]
    {
        "svg", "g", "defs", "symbol", "use", "switch", "a", "path", "rect", "circle", "ellipse", "line", "polyline", "polygon", "text", "tspan", "textPath", "image", "style",
        "linearGradient", "radialGradient", "stop", "pattern", "clipPath", "mask", "marker", "filter",
        "feBlend", "feColorMatrix", "feComponentTransfer", "feComposite", "feDiffuseLighting", "feDisplacementMap", "feDistantLight", "feFlood", "feFuncA", "feFuncB", "feFuncG",
        "feFuncR", "feGaussianBlur", "feImage", "feMerge", "feMergeNode", "feMorphology", "feOffset", "fePointLight", "feSpecularLighting", "feSpotLight", "feTile", "feTurbulence",
    }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>The attributes of geometry and of filter, gradient and text layout. Each holds numbers, keywords or names, so its value is kept only when it is plain (<see cref="IsPlain"/>).</summary>
    private static readonly FrozenSet<string> Attributes = new[]
    {
        "x", "y", "x1", "y1", "x2", "y2", "cx", "cy", "r", "rx", "ry", "fx", "fy", "fr", "width", "height", "d", "points", "viewBox", "preserveAspectRatio", "version", "dx", "dy", "rotate",
        "textLength", "lengthAdjust", "startOffset", "method", "spacing", "pathLength", "offset", "systemLanguage", "requiredFeatures", "media",
        "gradientUnits", "gradientTransform", "spreadMethod", "patternUnits", "patternContentUnits", "patternTransform", "clipPathUnits", "maskUnits", "maskContentUnits", "markerUnits",
        "markerWidth", "markerHeight", "refX", "refY", "orient", "filterUnits", "primitiveUnits", "in", "in2", "result", "stdDeviation", "mode", "type", "values", "operator", "k1", "k2", "k3", "k4",
        "scale", "xChannelSelector", "yChannelSelector", "baseFrequency", "numOctaves", "seed", "stitchTiles", "surfaceScale", "diffuseConstant", "specularConstant", "specularExponent",
        "kernelUnitLength", "azimuth", "elevation", "z", "pointsAtX", "pointsAtY", "pointsAtZ", "limitingConeAngle", "edgeMode", "radius", "tableValues", "slope", "intercept", "amplitude", "exponent",
    }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>
    /// The presentation properties, kept as attributes and as style declarations. The renderer applies every declaration of a style as if it were an attribute of that name, so a style may name only
    /// these. Left out on purpose: cursor and color-profile (they take an address), custom properties.
    /// </summary>
    private static readonly FrozenSet<string> Properties = new[]
    {
        "alignment-baseline", "baseline-shift", "clip", "clip-path", "clip-rule", "color", "color-interpolation", "color-interpolation-filters", "color-rendering", "direction", "display",
        "dominant-baseline", "fill", "fill-opacity", "fill-rule", "filter", "flood-color", "flood-opacity", "font", "font-family", "font-size", "font-size-adjust", "font-stretch", "font-style",
        "font-variant", "font-weight", "glyph-orientation-horizontal", "glyph-orientation-vertical", "image-rendering", "isolation", "kerning", "letter-spacing", "lighting-color", "marker",
        "marker-start", "marker-mid", "marker-end", "mask", "mix-blend-mode", "opacity", "overflow", "pointer-events", "shape-rendering", "stop-color", "stop-opacity", "stroke", "stroke-dasharray",
        "stroke-dashoffset", "stroke-linecap", "stroke-linejoin", "stroke-miterlimit", "stroke-opacity", "stroke-width", "text-anchor", "text-decoration", "text-rendering", "text-transform",
        "transform", "transform-box", "transform-origin", "unicode-bidi", "vector-effect", "visibility", "word-spacing", "writing-mode",
    }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>How an element points at another, which decides what the reference costs: drawn once where it stands, inherited by every descendant, or repeated at every vertex.</summary>
    private enum Link
    {
        /// <summary><c>href</c>: the content of the target is drawn in place.</summary>
        Use,

        /// <summary><c>fill</c> and <c>stroke</c>: inherited, so the target is built again for every descendant.</summary>
        Paint,

        /// <summary><c>marker-*</c>: inherited and drawn at every vertex of a line.</summary>
        Marker,

        /// <summary><c>filter</c>, <c>clip-path</c> and <c>mask</c>: applied once to the element that names them.</summary>
        Once,
    }

    private readonly record struct Node(int Parent, string Name, string? Id, string? Classes, int Vertices, int Weight);

    private readonly record struct Reference(int From, Link Kind, string Target);

    /// <summary>What <see cref="CopyAttributes"/> read of an element that the bounds need.</summary>
    private readonly record struct Seen(string? Id, string? Classes, int Vertices, string? In, string? In2, string? Result);

    /// <summary>What a result inside a filter stands for: the number of primitives worked through to get it, each counted every time it is reached, and the longest chain among them.</summary>
    private readonly record struct FilterResult(long Size, int Depth);

    /// <summary>A rule of a style sheet that points at elements of the document: its selector and what its declarations refer to.</summary>
    private sealed record SheetRule(string Selector, List<(Link Kind, string Target)> Targets);

    private const string SelectorNamePattern = @"-?[A-Za-z_][A-Za-z0-9_-]*";
    private const string CompoundPattern = @"(?:(?:\*|" + SelectorNamePattern + @")(?:[.#]" + SelectorNamePattern + @")*|(?:[.#]" + SelectorNamePattern + @")+)";
    private const string ComplexPattern = CompoundPattern + @"(?:\s*[>+~]\s*" + CompoundPattern + @"|\s+" + CompoundPattern + @")*";

    /// <summary>A selector list made only of element names, classes, ids, <c>*</c> and combinators, in ASCII. Only such a selector is modelled by <see cref="AddSheetReferences"/>, so only its rule is kept.</summary>
    [GeneratedRegex(@"^" + ComplexPattern + @"(?:\s*,\s*" + ComplexPattern + @")*$", RegexOptions.CultureInvariant)]
    private static partial Regex Selector();

    [GeneratedRegex(@"([.#]?)(" + SelectorNamePattern + ")", RegexOptions.CultureInvariant)]
    private static partial Regex SelectorName();

    /// <summary>Cleans <paramref name="text"/>; <paramref name="maxImagePixels"/> is the most pixels all embedded pictures may have together.</summary>
    public static SvgSource Clean(string text, long maxImagePixels)
    {
        var nodes = new List<Node>();
        var references = new List<Reference>();
        var ids = new Dictionary<string, int>(StringComparer.Ordinal);
        var rules = new List<SheetRule>();
        var output = new StringBuilder(text.Length);
        long pixelsLeft = maxImagePixels;
        var filter = new FilterGraph();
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
                        bool known = reader.NamespaceURI is SvgNamespace or "" && Elements.Contains(name);
                        if (nodes.Count == 0 && !(known && name == "svg")) return new(null, SvgProblem.NotSvg);
                        if (reader.Depth >= MaxDepth) return new(null, SvgProblem.TooComplex);
                        int index = nodes.Count, above = open.Count > 0 ? open.Peek() : -1;
                        if (!known || name == "filter" && Within(nodes, above, "filter")) // a filter inside a filter would let two chains of primitives pass for one
                        {
                            reader.Skip();
                            more = !reader.EOF;
                            continue;
                        }
                        bool empty = reader.IsEmptyElement;
                        writer.WriteStartElement(reader.Prefix, name, reader.NamespaceURI);
                        var seen = CopyAttributes(reader, writer, name, index, ids, references, ref pixelsLeft);
                        if (filter.Weigh(name, index, above, seen, nodes) is not { } weight) return new(null, SvgProblem.TooComplex);
                        nodes.Add(new Node(above, name, seen.Id, seen.Classes, name == "line" ? 2 : seen.Vertices, Math.Max(weight, Weight(name))));
                        if (name == "style" && !empty)
                        {
                            writer.WriteString(CleanSheet(reader.ReadElementContentAsString(), rules));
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
                        if (open.Count == 0) break;
                        writer.WriteString(reader.Value);
                        if (nodes[open.Peek()] is { Name: "text" or "tspan" or "textPath" } parent)
                            nodes[open.Peek()] = parent with { Weight = (int)Math.Min(MaxElements + 1L, parent.Weight + reader.Value.Length / TextCharsPerElement) };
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

    /// <summary>True when the element at <paramref name="index"/> or one above it has the name.</summary>
    private static bool Within(List<Node> nodes, int index, string name)
    {
        for (; index >= 0; index = nodes[index].Parent)
            if (nodes[index].Name == name) return true;
        return false;
    }

    /// <summary>
    /// Follows the primitives of the filter being read. A primitive works on the result of the one before it or on a result it names, and the renderer walks that whole tree for every primitive:
    /// one that takes the same result twice doubles the tree (18 in a row take 8 s), and a chain a few hundred long runs it out of stack. Each primitive is given the size of its tree as its weight.
    /// </summary>
    private sealed class FilterGraph
    {
        private readonly Dictionary<string, FilterResult> _results = new(StringComparer.Ordinal);
        private FilterResult _before, _merged;
        private int _merge = -1;
        private string? _mergeResult;

        /// <summary>The weight of the element as a part of a filter, 0 when it is none; null when its chain is longer than <see cref="MaxFilterChain"/>.</summary>
        public int? Weigh(string name, int index, int above, Seen seen, List<Node> nodes)
        {
            if (name == "filter")
            {
                _results.Clear();
                (_before, _merge) = (default, -1);
                return 0;
            }
            if (above >= 0 && nodes[above].Name == "filter")
            {
                if (_merge >= 0) (_before, _merge) = (_merged, -1);
                FilterResult first = name == "feMerge" ? default : Input(seen.In), second = name is "feBlend" or "feComposite" or "feDisplacementMap" ? Input(seen.In2) : default;
                var own = new FilterResult(Math.Min(MaxElements + 1L, 1 + first.Size + second.Size), 1 + Math.Max(first.Depth, second.Depth));
                if (name == "feMerge") (_merge, _mergeResult, _merged) = (index, seen.Result, own);
                else _before = own;
                if (seen.Result is not null) _results[seen.Result] = own;
                return own.Depth > MaxFilterChain ? null : (int)own.Size;
            }
            if (name != "feMergeNode" || _merge < 0 || above != _merge) return 0;
            var input = Input(seen.In); // of what stood before the merge
            _merged = new(Math.Min(MaxElements + 1L, _merged.Size + input.Size), Math.Max(_merged.Depth, 1 + input.Depth));
            if (_mergeResult is not null) _results[_mergeResult] = _merged;
            nodes[_merge] = nodes[_merge] with { Weight = (int)_merged.Size };
            return _merged.Depth > MaxFilterChain ? null : 0;
        }

        /// <summary>What a primitive takes in: the result it names, nothing more than the picture for one of the standard names, and the result before it otherwise.</summary>
        private FilterResult Input(string? result) =>
            result is null || !_results.TryGetValue(result, out var named) && result is not ("SourceGraphic" or "SourceAlpha" or "BackgroundImage" or "BackgroundAlpha" or "FillPaint" or "StrokePaint") ? _before : named;
    }

    /// <summary>
    /// What an element costs the renderer where it stands, in plain elements. Measured on the renderer in use: a text, a line of text or a text on a path takes 1 to 1.4 ms, an element drawn again by
    /// <c>use</c> 0.25 to 0.35 ms, a plain shape 0.025 ms. Rounded down so that the worst accepted picture stays at seconds.
    /// </summary>
    private static int Weight(string name) => name switch { "text" or "tspan" or "textPath" => 30, "use" => 10, _ => 1 };

    /// <summary>
    /// What it costs to build an element for one that refers to it, on top of its content. Measured: a pattern 0.6 ms for the first thousand and growing with their number (8000 take 25 s), a mask
    /// 0.3 ms, a filter 0.09 ms; a gradient or a clip costs no more than the element that names it.
    /// </summary>
    private static int BuildWeight(string name) => name switch { "pattern" => 50, "mask" => 15, "filter" => 3, _ => 0 };

    /// <summary>Writes the attributes of the element the reader stands on that are on a list, with the values a list allows, and records the elements they refer to; returns what the bounds need of the element.</summary>
    private static Seen CopyAttributes(XmlReader reader, XmlWriter writer, string element, int index, Dictionary<string, int> ids, List<Reference> references, ref long pixelsLeft)
    {
        string? id = null, classes = null, input = null, input2 = null, result = null;
        int vertices = 0;
        if (!reader.MoveToFirstAttribute()) return default;
        var found = new List<(Link Kind, string Target)>();
        do
        {
            string name = reader.LocalName, space = reader.NamespaceURI, value = reader.Value;
            string? kept = null;
            if (reader.Prefix == "xmlns" || reader.Prefix.Length == 0 && name == "xmlns") kept = value is SvgNamespace or XlinkNamespace ? value : null;
            else if (name == "href" && space is "" or XlinkNamespace) kept = CleanAddress(element, value.Trim(), found, ref pixelsLeft);
            else if (space == XmlNamespace) kept = name == "space" && value is "preserve" or "default" ? value : null;
            else if (space.Length > 0) kept = null; // the renderer reads an attribute by its local name, so one in any other namespace would act as the plain one
            else if (name == "id")
            {
                if (IsId(value) && ids.TryAdd(value, index)) kept = id = value; // a second element with the id is never the one a reference finds
            }
            else if (name == "class") kept = classes = IsPlain(value) ? value : null;
            else if (name == "style") kept = CleanDeclarations(value, found) is { Length: > 0 } style ? style : null;
            else if (Properties.Contains(name)) kept = CleanValue(name, value, found);
            else if (Attributes.Contains(name) && IsPlain(value))
            {
                kept = value;
                if (name is "d" or "points") vertices = value.Length / 2 + 2; // a vertex takes at least a digit and a separator
                else if (name == "in") input = value;
                else if (name == "in2") input2 = value;
                else if (name == "result") result = value;
            }
            if (kept is not null) writer.WriteAttributeString(reader.Prefix, name, space, kept);
        }
        while (reader.MoveToNextAttribute());
        reader.MoveToElement();
        foreach (var (kind, target) in found) references.Add(new(index, kind, target));
        return new(id, classes, vertices, input, input2, result);
    }

    /// <summary>True for a name of letters, digits, <c>_</c>, <c>-</c> and <c>.</c>: what drawing programs write, and nothing that means something inside <c>url(...)</c> or a style.</summary>
    private static bool IsId(ReadOnlySpan<char> id)
    {
        foreach (char c in id)
            if (!char.IsLetterOrDigit(c) && c is not ('_' or '-' or '.')) return false;
        return id.Length > 0;
    }

    /// <summary>
    /// True for a value that is numbers, keywords, names or functions of them: no address (<c>:</c>, <c>//</c>, a backslash, <c>url(</c>), no variable, nothing that ends a declaration or a rule and
    /// no quote left open. Every kept attribute and declaration other than the three forms of an address passes this, whatever the renderer would make of the value.
    /// </summary>
    private static bool IsPlain(ReadOnlySpan<char> value) =>
        value.IndexOfAny(":\\;{}") < 0 && value.IndexOf("//") < 0 && !value.Contains("url(", StringComparison.OrdinalIgnoreCase) && !value.Contains("var(", StringComparison.OrdinalIgnoreCase)
        && value.Count('"') % 2 == 0 && value.Count('\'') % 2 == 0;

    /// <summary>The address of an <c>href</c> as it may stay: <c>#id</c> on an element that reuses another, recorded as a reference, or an embedded picture on an element that shows one; null otherwise.</summary>
    private static string? CleanAddress(string element, string address, List<(Link, string)> found, ref long pixelsLeft)
    {
        if (address.StartsWith('#') && IsId(address.AsSpan(1)))
        {
            // not feImage: the renderer draws the element it names into a picture of its own, 6 ms apiece and growing with their number
            if (element is not ("use" or "linearGradient" or "radialGradient" or "pattern" or "filter" or "textPath")) return null;
            found.Add((Link.Use, address[1..]));
            return address;
        }
        return element is "image" or "feImage" ? EmbeddedPicture(address, ref pixelsLeft) : null;
    }

    /// <summary>
    /// A <c>data:</c> address of base64 data whose bytes are a raster picture of a kind every preview draws and whose pixels fit in what is left of the limit, written again under the type of the
    /// bytes; null for anything else. The declared type is not kept: the renderer chooses by it between a raster decoder and a nested SVG document.
    /// </summary>
    private static string? EmbeddedPicture(string address, ref long pixelsLeft)
    {
        int comma = address.IndexOf(',');
        if (comma < 0 || !address.StartsWith("data:", StringComparison.OrdinalIgnoreCase) || !address.AsSpan(0, comma).TrimEnd().EndsWith(";base64", StringComparison.OrdinalIgnoreCase)) return null;
        byte[] bytes;
        try { bytes = Convert.FromBase64String(address[(comma + 1)..]); }
        catch (FormatException) { return null; }
        if (RasterImage.Detect(bytes) is not { } format || format == "ICO" || RasterImage.Size(bytes) is not { Width: > 0, Height: > 0 } size) return null;
        long pixels = (long)size.Width * size.Height;
        if (pixels > pixelsLeft) return null;
        pixelsLeft -= pixels;
        return "data:image/" + format.ToLowerInvariant() + ";base64," + Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// The value of a presentation property as it may stay, or null. A paint, filter, clip, mask or marker may name an element of the document as <c>url(#id)</c>, which is recorded; a paint may add
    /// a plain fallback or be plain, the others are <c>none</c> or <c>inherit</c> otherwise (the renderer would follow a bare <c>#id</c> or an address there). Every other value must be plain.
    /// </summary>
    private static string? CleanValue(string property, string value, List<(Link, string)> found)
    {
        value = value.Trim();
        if (value.Length == 0) return null;
        Link? kind = property switch { "fill" or "stroke" => Link.Paint, "marker" or "marker-start" or "marker-mid" or "marker-end" => Link.Marker, "filter" or "clip-path" or "mask" => Link.Once, _ => null };
        if (!value.StartsWith("url(", StringComparison.OrdinalIgnoreCase))
            return IsPlain(value) && (kind is null or Link.Paint || value.Equals("none", StringComparison.OrdinalIgnoreCase) || value.Equals("inherit", StringComparison.OrdinalIgnoreCase)) ? value : null;
        int close = value.IndexOf(')');
        if (kind is null || close < 0) return null;
        var target = value.AsSpan(4, close - 4).Trim().Trim("'\"").Trim();
        var fallback = value.AsSpan(close + 1).Trim();
        if (!target.StartsWith("#") || !IsId(target[1..]) || fallback.Length > 0 && (kind != Link.Paint || !IsPlain(fallback))) return null;
        found.Add((kind.Value, target[1..].ToString()));
        return fallback.Length == 0 ? $"url({target})" : $"url({target}) {fallback}";
    }

    /// <summary>The declarations of a style attribute or of the block of a rule that name a presentation property and hold a value <see cref="CleanValue"/> keeps, written again one after another. Empty when the text has a backslash, whose escapes could spell anything.</summary>
    private static string CleanDeclarations(string css, List<(Link, string)> found)
    {
        if (css.Contains('\\')) return "";
        css = WithoutComments(css);
        var result = new StringBuilder(css.Length);
        for (int start = 0; start < css.Length;)
        {
            int end = Next(css, start, ';', ';');
            var declaration = css.AsSpan(start, end - start);
            start = end + 1;
            int colon = declaration.IndexOf(':');
            if (colon <= 0) continue;
            string name = declaration[..colon].Trim().ToString().ToLowerInvariant();
            if (Properties.Contains(name) && CleanValue(name, declaration[(colon + 1)..].ToString(), found) is { } value) result.Append(name).Append(':').Append(value).Append(';');
        }
        return result.ToString();
    }

    /// <summary>
    /// The rules of a style sheet that may stay, written again: a selector <see cref="Selector"/> accepts with the declarations <see cref="CleanDeclarations"/> keeps. Imports, fonts, media and every
    /// other at-rule go with their blocks. A kept rule that refers to elements of the document is added to <paramref name="rules"/>.
    /// </summary>
    private static string CleanSheet(string css, List<SheetRule> rules)
    {
        if (css.Contains('\\')) return "";
        css = WithoutComments(css).Replace("<!--", " ").Replace("-->", " "); // the marks old pages hid a style sheet behind
        var result = new StringBuilder(css.Length);
        for (int start = 0; start < css.Length;)
        {
            int open = Next(css, start, '{', ';');
            if (open >= css.Length) break;
            if (css[open] == ';') // a statement without a block
            {
                start = open + 1;
                continue;
            }
            int close = open;
            for (int depth = 0; close < css.Length; close++)
            {
                close = Next(css, close, '{', '}');
                if (close < css.Length && (depth += css[close] == '{' ? 1 : -1) == 0) break;
            }
            var selector = css.AsSpan(start, open - start).Trim();
            string block = css[(open + 1)..Math.Min(close, css.Length)];
            start = close + 1;
            if (selector.Length > MaxSelectorChars || !Selector().IsMatch(selector) || block.Contains('{')) continue;
            var targets = new List<(Link, string)>();
            string declarations = CleanDeclarations(block, targets);
            if (declarations.Length == 0) continue;
            result.Append(selector).Append('{').Append(declarations).Append('}');
            if (targets.Count > 0) rules.Add(new SheetRule(selector.ToString(), targets));
        }
        return result.ToString();
    }

    /// <summary>The text with every <c>/* */</c> replaced by a space, in one pass; a comment left open takes the rest.</summary>
    private static string WithoutComments(string css)
    {
        int start = css.IndexOf("/*", StringComparison.Ordinal);
        if (start < 0) return css;
        var result = new StringBuilder(css.Length);
        int from = 0;
        while (start >= 0)
        {
            result.Append(css, from, start - from).Append(' ');
            int end = css.IndexOf("*/", start + 2, StringComparison.Ordinal);
            if (end < 0) return result.ToString();
            from = end + 2;
            start = css.IndexOf("/*", from, StringComparison.Ordinal);
        }
        return result.Append(css, from, css.Length - from).ToString();
    }

    /// <summary>The index of the first <paramref name="a"/> or <paramref name="b"/> at or after <paramref name="start"/> that is not inside a quoted string, or the length of the text.</summary>
    private static int Next(string css, int start, char a, char b)
    {
        char quote = '\0';
        for (int i = start; i < css.Length; i++)
        {
            char c = css[i];
            if (quote != '\0')
            {
                if (c == quote || c == '\n') quote = '\0';
            }
            else if (c is '"' or '\'') quote = c;
            else if (c == a || c == b) return i;
        }
        return css.Length;
    }

    /// <summary>
    /// Gives every element a rule of a style sheet may select a reference to what the rule points at. The selector is not evaluated: an element counts when its name, its id or one of its classes is
    /// written anywhere in it, and every element counts for a selector with <c>*</c>, so the count is never too low for the selectors <see cref="Selector"/> lets through.
    /// </summary>
    private static void AddSheetReferences(List<Node> nodes, List<SheetRule> rules, List<Reference> references)
    {
        var everywhere = new List<(Link, string)>();
        var byName = new Dictionary<string, List<(Link, string)>>(StringComparer.OrdinalIgnoreCase);
        var byId = new Dictionary<string, List<(Link, string)>>(StringComparer.OrdinalIgnoreCase);
        var byClass = new Dictionary<string, List<(Link, string)>>(StringComparer.OrdinalIgnoreCase);
        foreach (var rule in rules)
        {
            if (rule.Selector.Contains('*')) everywhere.AddRange(rule.Targets);
            else
                foreach (Match match in SelectorName().Matches(rule.Selector))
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
            foreach (var (kind, target) in everywhere) references.Add(new(i, kind, target));
            if (byName.TryGetValue(node.Name, out var named)) foreach (var (kind, target) in named) references.Add(new(i, kind, target));
            if (node.Id is not null && byId.TryGetValue(node.Id, out var known)) foreach (var (kind, target) in known) references.Add(new(i, kind, target));
            if (node.Classes is null) continue;
            foreach (var part in node.Classes.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
                if (byClass.TryGetValue(part, out var classed)) foreach (var (kind, target) in classed) references.Add(new(i, kind, target));
        }
    }

    /// <summary>
    /// True when the picture stays within <see cref="MaxDepth"/>, <see cref="MaxReferenceDepth"/> and <see cref="MaxElements"/> with every reference followed the way the renderer follows it: the
    /// content of a used element once more where it is used, a paint for the element that names it and for each of its descendants, a marker for each of their vertices. A pattern or a marker whose
    /// content draws with a pattern or a marker is refused outright, because the renderer builds the inner one again for every tile of the outer. The sums are repeated until they stop growing; a
    /// reference that leads back to itself grows them past a limit, so a cycle is refused too.
    /// </summary>
    private static bool Bounded(List<Node> nodes, List<Reference> references, Dictionary<string, int> ids)
    {
        if (references.Count > MaxElements) return false;
        int count = nodes.Count;
        var links = new List<(Link Kind, int To)>?[count];
        foreach (var (from, kind, target) in references)
            if (ids.TryGetValue(target, out int to)) (links[from] ??= []).Add((kind, to));
        long[] total = new long[count], vertices = new long[count], paint = new long[count], marker = new long[count], childTotal = new long[count], childVertices = new long[count];
        int[] depth = new int[count], hops = new int[count], childDepth = new int[count], childHops = new int[count];
        bool[] tiles = new bool[count], tiled = new bool[count], childTiles = new bool[count];
        long Build(int to) => Math.Min(MaxElements + 1L, BuildWeight(nodes[to].Name) + Math.Max(1, total[to]));
        for (bool changed = true; changed;)
        {
            changed = false;
            Array.Clear(childTotal);
            Array.Clear(childVertices);
            Array.Clear(childDepth);
            Array.Clear(childHops);
            Array.Clear(childTiles);
            for (int i = 0; i < count; i++) // a parent stands before its children, so what it hands down is ready
            {
                int parent = nodes[i].Parent;
                long p = parent < 0 ? 0 : paint[parent], m = parent < 0 ? 0 : marker[parent];
                bool t = parent >= 0 && tiled[parent];
                if (links[i] is { } list)
                    foreach (var (kind, to) in list)
                    {
                        if (kind == Link.Paint && nodes[to].Name == "pattern") (p, t) = (p + Build(to), true);
                        else if (kind == Link.Marker) (m, t) = (m + Build(to), true);
                    }
                paint[i] = Math.Min(MaxElements + 1L, p);
                marker[i] = Math.Min(MaxElements + 1L, m);
                tiled[i] = t;
            }
            for (int i = count - 1; i >= 0; i--) // a child stands after its parent, so the sums of the children are ready
            {
                var node = nodes[i];
                long t = node.Weight + childTotal[i] + paint[i] + node.Vertices * marker[i], v = node.Vertices + childVertices[i];
                int d = 1 + childDepth[i], h = childHops[i];
                bool inside = childTiles[i];
                if (links[i] is { } list)
                    foreach (var (kind, to) in list)
                    {
                        if (kind == Link.Use)
                        {
                            t += Math.Max(1, total[to]) * (1 + paint[i]) + vertices[to] * marker[i];
                            v += vertices[to];
                        }
                        else if (kind == Link.Once) t += Build(to);
                        else t++;
                        if (kind == Link.Paint && nodes[to].Name != "pattern") continue; // a gradient has no content to draw, so a rule that paints everything with it, the gradient too, is no loop
                        d = Math.Max(d, (kind is Link.Paint or Link.Marker ? 1 + childDepth[i] : 1) + depth[to]); // an inherited one is built as deep as the deepest descendant stands
                        h = Math.Max(h, 1 + hops[to]);
                        inside |= tiles[to];
                    }
                if (t > MaxElements || d > MaxDepth || h > MaxReferenceDepth || inside && node.Name is "pattern" or "marker") return false;
                bool tile = inside || tiled[i];
                changed |= t != total[i] || v != vertices[i] || d != depth[i] || h != hops[i] || tile != tiles[i];
                total[i] = t;
                vertices[i] = v;
                depth[i] = d;
                hops[i] = h;
                tiles[i] = tile;
                if (node.Parent is >= 0 and var parent)
                {
                    childTotal[parent] += t;
                    childVertices[parent] += v;
                    childDepth[parent] = Math.Max(childDepth[parent], d);
                    childHops[parent] = Math.Max(childHops[parent], h);
                    childTiles[parent] |= tile;
                }
            }
        }
        return true;
    }
}
