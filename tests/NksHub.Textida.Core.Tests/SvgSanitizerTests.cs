using System.Text;
using NksHub.Textida.Core.Markdown;

namespace NksHub.Textida.Core.Tests;

/// <summary>P9.3.5: the text of an SVG file that reaches the renderer holds nothing that runs or points outside the document, and a picture that multiplies itself is refused before it is drawn.</summary>
public class SvgSanitizerTests
{
    private const string OnePixelPng = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==";
    private const string Open = "<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"10\" height=\"10\">";

    private static string Clean(string body, long pixels = 1_000_000)
    {
        var source = SvgSanitizer.Clean(Open + body + "</svg>", pixels);
        Assert.Equal(SvgProblem.None, source.Problem);
        return source.Svg!;
    }

    private static SvgProblem Problem(string text) => SvgSanitizer.Clean(text, 1_000_000).Problem;

    [Fact]
    public void Shapes_references_inside_the_document_and_embedded_pictures_are_kept()
    {
        string svg = Clean("<defs><linearGradient id=\"g\"><stop offset=\"0\" stop-color=\"red\"/></linearGradient><rect id=\"r\" width=\"4\" height=\"4\"/></defs>"
            + "<use xlink:href=\"#r\" fill=\"url(#g)\"/><use href=\"#r\" style=\"fill:url('#g')\"/><text x=\"1\" y=\"2\">a &lt; b</text>"
            + "<image width=\"1\" height=\"1\" href=\"data:image/png;base64," + OnePixelPng + "\"/>");

        Assert.Contains("xlink:href=\"#r\"", svg);
        Assert.Contains(" href=\"#r\"", svg);
        Assert.Contains("fill=\"url(#g)\"", svg);
        Assert.Contains("fill:url('#g')", svg);
        Assert.Contains("a &lt; b", svg);
        Assert.Contains("data:image/png;base64," + OnePixelPng, svg);
    }

    [Fact]
    public void Script_event_attributes_and_the_base_address_are_dropped()
    {
        string svg = Clean("<script>alert(1)</script><script href=\"http://192.0.2.1/x.js\"/><g xml:base=\"http://192.0.2.1/\"><rect onclick=\"alert(1)\" ONLOAD=\"x()\" width=\"1\" height=\"1\"/></g>"
            + "<a href=\"javascript:alert(1)\"><circle r=\"1\"/></a>");

        Assert.DoesNotContain("script", svg);
        Assert.DoesNotContain("alert", svg);
        Assert.DoesNotContain("onclick", svg, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("onload", svg, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("192.0.2.1", svg);
        Assert.Contains("<rect width=\"1\" height=\"1\"", svg);
        Assert.Contains("<circle", svg);
    }

    [Theory]
    [InlineData("<image href=\"http://192.0.2.1/a.png\" width=\"1\" height=\"1\"/>")]
    [InlineData("<image xlink:href=\"https://192.0.2.1/a.png\" width=\"1\" height=\"1\"/>")]
    [InlineData("<image href=\"file:///C:/secret/a.png\" width=\"1\" height=\"1\"/>")]
    [InlineData("<image href=\"secret.png\" width=\"1\" height=\"1\"/>")]
    [InlineData("<image href=\"../secret.png\" width=\"1\" height=\"1\"/>")]
    [InlineData("<image href=\"\\\\192.0.2.1\\share\\secret.png\" width=\"1\" height=\"1\"/>")]
    [InlineData("<image href=\"data:image/svg+xml;base64,PHN2Zy8+\" width=\"1\" height=\"1\"/>")]
    [InlineData("<image href=\"data:image/png,secret\" width=\"1\" height=\"1\"/>")]
    [InlineData("<image href=\"data:image/x-icon;base64,AAABAAEAAQEAAAEAIAAwAAAAFgAAAA==\" width=\"1\" height=\"1\"/>")]
    [InlineData("<feImage href=\"http://192.0.2.1/a.png\"/>")]
    [InlineData("<use href=\"secret.svg#x\"/>")]
    [InlineData("<use xlink:href=\"http://192.0.2.1/secret.svg#x\"/>")]
    [InlineData("<use href=\"data:image/png;base64," + OnePixelPng + "\"/>")]
    [InlineData("<rect fill=\"url(http://192.0.2.1/secret.svg#g)\" width=\"1\" height=\"1\"/>")]
    [InlineData("<rect filter=\"url('secret.svg#f')\" width=\"1\" height=\"1\"/>")]
    [InlineData("<rect style=\"fill:url(secret.svg#g);mask:URL( 'http://192.0.2.1/secret' )\" width=\"1\" height=\"1\"/>")]
    [InlineData("<rect style=\"fill:\\75 rl(secret.svg#g)\" width=\"1\" height=\"1\"/>")]
    [InlineData("<style>@import url(http://192.0.2.1/secret.css); @import 'secret.css'; rect { fill: red }</style>")]
    [InlineData("<style>@font-face { font-family: f; src: url(http://192.0.2.1/secret.woff) } text { font-family: f }</style>")]
    [InlineData("<style>/* */ rect { fill: url(secret.svg#g) } @media all { rect { mask: url(\"file:///C:/secret.svg#m\") } }</style>")]
    [InlineData("<style>@im\\70ort 'secret.css'; rect { fill: u\\72l(secret.svg#g) }</style>")]
    [InlineData("<style><![CDATA[ @import url(secret.css); ]]></style>")]
    [InlineData("<font-face><font-face-src><font-face-uri xlink:href=\"http://192.0.2.1/secret.svg#f\"/></font-face-src></font-face>")]
    [InlineData("<?xml-stylesheet href=\"http://192.0.2.1/secret.css\" type=\"text/css\"?><rect width=\"1\" height=\"1\"/>")]
    [InlineData("<!-- secret --><foreignObject><iframe xmlns=\"http://www.w3.org/1999/xhtml\" src=\"http://192.0.2.1/secret\"/></foreignObject>")]
    public void Nothing_that_points_outside_the_document_reaches_the_renderer(string body)
    {
        string svg = Clean(body);

        Assert.DoesNotContain("192.0.2.1", svg);
        Assert.DoesNotContain("secret", svg);
        Assert.DoesNotContain("@import", svg, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("data:", svg);
        Assert.DoesNotContain('\\', svg);
    }

    [Fact]
    public void An_embedded_picture_over_the_pixel_limit_is_dropped()
    {
        string picture = "<image width=\"1\" height=\"1\" href=\"data:image/png;base64," + OnePixelPng + "\"/>";

        string svg = Clean(picture + picture + picture, pixels: 2);

        Assert.Equal(2, svg.Split("data:image/png").Length - 1);
    }

    [Fact]
    public void A_document_type_with_its_own_entities_is_read_and_an_entity_from_a_file_or_an_address_stays_empty()
    {
        const string Head = "<!DOCTYPE svg PUBLIC \"-//W3C//DTD SVG 1.1//EN\" \"http://192.0.2.1/svg11.dtd\" [";
        var own = SvgSanitizer.Clean("<?xml version=\"1.0\"?>" + Head + "<!ENTITY colour \"red\">]><svg xmlns=\"http://www.w3.org/2000/svg\"><rect fill=\"&colour;\"/></svg>", 1);

        Assert.Equal(SvgProblem.None, own.Problem);
        Assert.Contains("fill=\"red\"", own.Svg);
        Assert.DoesNotContain("DOCTYPE", own.Svg);
        Assert.DoesNotContain("192.0.2.1", own.Svg);

        string file = Path.Combine(Path.GetTempPath(), "svg-entity-" + Guid.NewGuid().ToString("N") + ".txt");
        File.WriteAllText(file, "outside-content");
        try
        {
            var fromFile = SvgSanitizer.Clean(Head + "<!ENTITY xxe SYSTEM \"" + new Uri(file).AbsoluteUri + "\">]><svg xmlns=\"http://www.w3.org/2000/svg\"><text>[&xxe;]</text></svg>", 1);
            Assert.Equal(SvgProblem.None, fromFile.Problem);
            Assert.Contains("<text>[]</text>", fromFile.Svg);
        }
        finally { File.Delete(file); }

        var fromAddress = SvgSanitizer.Clean(Head + "<!ENTITY xxe SYSTEM \"http://192.0.2.1/outside\">]><svg xmlns=\"http://www.w3.org/2000/svg\"><text>[&xxe;]</text></svg>", 1);
        Assert.Contains("<text>[]</text>", fromAddress.Svg);
        Assert.Equal(SvgProblem.Malformed, Problem(Head + "<!ENTITY % ext SYSTEM \"http://192.0.2.1/outside.dtd\"> %ext;]><svg xmlns=\"http://www.w3.org/2000/svg\"><text>&defined;</text></svg>"));
    }

    [Fact]
    public void Entities_that_multiply_stop_at_a_limit()
    {
        var text = new StringBuilder("<!DOCTYPE svg [<!ENTITY a0 \"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa\">");
        for (int i = 1; i <= 12; i++) text.Append($"<!ENTITY a{i} \"&a{i - 1};&a{i - 1};&a{i - 1};&a{i - 1};&a{i - 1};&a{i - 1};&a{i - 1};&a{i - 1};\">");
        text.Append("]><svg xmlns=\"http://www.w3.org/2000/svg\"><text>&a12;</text></svg>");

        Assert.Equal(SvgProblem.Malformed, Problem(text.ToString()));
    }

    [Fact]
    public void Text_that_is_not_xml_gives_the_place_of_the_error_and_another_root_is_not_svg()
    {
        var broken = SvgSanitizer.Clean("<svg xmlns=\"http://www.w3.org/2000/svg\">\n  <rect width=\"1\"\n  <circle/>\n</svg>", 1);

        Assert.Equal(SvgProblem.Malformed, broken.Problem);
        Assert.Null(broken.Svg);
        Assert.Equal(3, broken.Line);
        Assert.True(broken.Column > 0);

        Assert.Equal(SvgProblem.Malformed, Problem(""));
        Assert.Equal(SvgProblem.Malformed, Problem("just text"));
        Assert.Equal(SvgProblem.NotSvg, Problem("<html><svg/></html>"));
    }

    [Fact]
    public void A_picture_that_nests_too_deep_refers_to_itself_or_multiplies_its_references_is_refused()
    {
        string Nested(int depth) => Open + string.Concat(Enumerable.Repeat("<g>", depth)) + string.Concat(Enumerable.Repeat("</g>", depth)) + "</svg>";
        Assert.Equal(SvgProblem.None, Problem(Nested(100)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Nested(200)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Nested(20_000)));

        Assert.Equal(SvgProblem.TooComplex, Problem(Open + "<g id=\"a\"><use href=\"#a\"/></g></svg>"));
        Assert.Equal(SvgProblem.TooComplex, Problem(Open + "<g id=\"a\"><use href=\"#b\"/></g><g id=\"b\"><use xlink:href=\"#a\"/></g></svg>"));
        Assert.Equal(SvgProblem.TooComplex, Problem(Open + "<pattern id=\"p\"><rect fill=\"url(#p)\"/></pattern></svg>"));
        Assert.Equal(SvgProblem.TooComplex, Problem(Open + "<style>rect { fill: url(#p) }</style><pattern id=\"p\"><rect/></pattern></svg>"));

        string Doubling(int levels)
        {
            var text = new StringBuilder(Open + "<rect id=\"u0\" width=\"1\" height=\"1\"/>");
            for (int i = 1; i <= levels; i++) text.Append($"<g id=\"u{i}\"><use href=\"#u{i - 1}\"/><use href=\"#u{i - 1}\"/></g>");
            return text.Append("</svg>").ToString();
        }
        Assert.Equal(SvgProblem.None, Problem(Doubling(8)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Doubling(30)));

        string Chain(int length)
        {
            var text = new StringBuilder(Open + "<rect id=\"c0\" width=\"1\" height=\"1\"/>");
            for (int i = 1; i <= length; i++) text.Append($"<use id=\"c{i}\" href=\"#c{i - 1}\"/>");
            return text.Append("</svg>").ToString();
        }
        Assert.Equal(SvgProblem.None, Problem(Chain(SvgSanitizer.MaxReferenceDepth)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Chain(SvgSanitizer.MaxReferenceDepth + 1)));

        var many = new StringBuilder(Open + "<pattern id=\"p\">" + string.Concat(Enumerable.Repeat("<circle r=\"1\"/>", 500)) + "</pattern>");
        many.Append(string.Concat(Enumerable.Repeat("<rect fill=\"url(#p)\" width=\"1\" height=\"1\"/>", 500))).Append("</svg>");
        Assert.Equal(SvgProblem.TooComplex, Problem(many.ToString()));
    }

    [Fact]
    public void A_large_plain_picture_is_cleaned_in_one_pass()
    {
        var text = new StringBuilder(Open);
        for (int i = 0; i < 50_000; i++) text.Append("<rect x=\"1\" y=\"2\" width=\"3\" height=\"4\"/>");
        text.Append("</svg>");

        var watch = System.Diagnostics.Stopwatch.StartNew();
        var source = SvgSanitizer.Clean(text.ToString(), 1);

        Assert.Equal(SvgProblem.None, source.Problem);
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(5), $"cleaning took {watch.Elapsed}");
    }
}
