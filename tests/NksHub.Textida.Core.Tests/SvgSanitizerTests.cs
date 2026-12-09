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
        Assert.Contains("fill:url(#g)", svg);
        Assert.Contains("a &lt; b", svg);
        Assert.Contains("data:image/png;base64," + OnePixelPng, svg);
    }

    [Fact]
    public void Script_event_attributes_and_the_base_address_are_dropped()
    {
        string svg = Clean("<script>alert(1)</script><script href=\"http://192.0.2.1/x.js\"/><g xml:base=\"http://192.0.2.1/\" base=\"http://192.0.2.1/\"><rect onclick=\"alert(1)\" ONLOAD=\"x()\" width=\"1\" height=\"1\"/></g>"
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
    [InlineData("<image width=\"1\" height=\"1\" style=\"href:http://192.0.2.1/a.png\"/><image style=\"href:secret.png;xlink:href:secret.png\"/><use style=\"HREF: secret.svg#x\"/>")]
    [InlineData("<image width=\"1\" height=\"1\" style=\"href:data:image/svg+xml,&lt;svg xmlns='http://www.w3.org/2000/svg'/&gt;\"/>")]
    [InlineData("<style>image { href: http://192.0.2.1/a.png } use { href: secret.svg#x } image { href: data:image/svg+xml,secret }</style><image width=\"1\" height=\"1\"/><use/>")]
    [InlineData("<rect filter=\"http://192.0.2.1/secret.svg#f\" clip-path=\"file:///C:/secret.svg#c\" mask=\"secret.svg#m\" width=\"1\" height=\"1\"/>")]
    [InlineData("<path d=\"M0 0L1 1\" marker-start=\"http://192.0.2.1/secret.svg#m\" marker-mid=\"\\\\192.0.2.1\\share\\secret.svg#m\" marker-end=\"//192.0.2.1/secret.svg#m\"/>")]
    [InlineData("<rect style=\"filter:secret.svg#f;clip-path:http://192.0.2.1/secret.svg#c;marker:secret.svg#m\" width=\"1\" height=\"1\"/>")]
    [InlineData("<image width=\"1\" height=\"1\"><set attributeName=\"href\" to=\"http://192.0.2.1/a.png\"/><animate attributeName=\"href\" values=\"secret.png;secret.png\"/></image>")]
    [InlineData("<use><set attributeName=\"href\" to=\"secret.svg#x\"/></use><rect><animateTransform/><animateMotion><mpath href=\"secret.svg#p\"/></animateMotion><animateColor to=\"secret\"/></rect>")]
    [InlineData("<g base=\"http://192.0.2.1/secret/\"><image width=\"1\" height=\"1\"/></g>")]
    [InlineData("<g xmlns:x=\"urn:x\" x:base=\"http://192.0.2.1/secret/\"><image x:href=\"http://192.0.2.1/a.png\" width=\"1\" height=\"1\"/><use x:href=\"secret.svg#x\"/></g>")]
    [InlineData("<g style=\"--a: url(http://192.0.2.1/secret.svg#g)\"><rect fill=\"var(--a)\" style=\"stroke:var(--a)\" width=\"1\" height=\"1\"/></g>")]
    [InlineData("<rect cursor=\"url(http://192.0.2.1/secret.cur)\" color-profile=\"url(secret.icc)\" font-family=\"http://192.0.2.1/secret\" width=\"1\" height=\"1\"/>")]
    [InlineData("<rect width=\"http://192.0.2.1/secret\" x=\"secret:1\" unknown=\"secret\"/><secret/><tref xlink:href=\"secret.svg#t\"/><feConvolveMatrix order=\"secret\"/>")]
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
    public void Only_listed_elements_attributes_and_declarations_reach_the_renderer()
    {
        string svg = Clean("<title>t</title><desc>d</desc><metadata><x xmlns=\"urn:x\"/></metadata><g xmlns:x=\"urn:x\" x:id=\"n\" id=\"g1\" x:fill=\"red\" data-name=\"layer\" tabindex=\"1\">"
            + "<rect x=\"1\" width=\"2\" height=\"3\" rx=\"1\" fill=\"red\" stroke-width=\"2\" transform=\"rotate(45)\" style=\"FILL: blue ; width:9;d:M0 0;unknown:1;opacity:.5;--x:1;stroke:rgb(1, 2, 3)\"/>"
            + "<x:rect width=\"7\"/><animate attributeName=\"x\" to=\"5\"/><set attributeName=\"fill\" to=\"green\"/><text xml:space=\"preserve\" xml:lang=\"cs\"> a </text></g>"
            + "<style>rect { fill: green; href: #g1; x: 4 } g &gt; rect.a, #g1 { stroke: red }</style>");

        Assert.DoesNotContain("title", svg);
        Assert.DoesNotContain("desc", svg);
        Assert.DoesNotContain("metadata", svg);
        Assert.DoesNotContain("urn:x", svg);
        Assert.DoesNotContain("\"n\"", svg);
        Assert.DoesNotContain("layer", svg);
        Assert.DoesNotContain("tabindex", svg);
        Assert.DoesNotContain("animate", svg);
        Assert.DoesNotContain("<set", svg);
        Assert.DoesNotContain("green\"", svg);
        Assert.DoesNotContain("href", svg);
        Assert.DoesNotContain("width=\"7\"", svg);
        Assert.DoesNotContain("lang", svg);
        Assert.Contains("<g id=\"g1\">", svg);
        Assert.Contains("<rect x=\"1\" width=\"2\" height=\"3\" rx=\"1\" fill=\"red\" stroke-width=\"2\" transform=\"rotate(45)\" style=\"fill:blue;opacity:.5;stroke:rgb(1, 2, 3);\"", svg);
        Assert.Contains("<text xml:space=\"preserve\"> a </text>", svg);
        Assert.Contains("<style>rect{fill:green;}g &gt; rect.a, #g1{stroke:red;}</style>", svg);
    }

    [Theory]
    [InlineData("filter=\"url(#f)\"", true)]
    [InlineData("filter=\"URL( '#f' )\"", true)]
    [InlineData("filter=\"none\"", true)]
    [InlineData("filter=\"#f\"", false)]
    [InlineData("filter=\"f\"", false)]
    [InlineData("filter=\"url(#f) url(#f)\"", false)]
    [InlineData("clip-path=\"#f\"", false)]
    [InlineData("mask=\"#f\"", false)]
    [InlineData("marker-start=\"#f\"", false)]
    [InlineData("marker-mid=\"url(#f)\"", true)]
    [InlineData("marker-end=\"inherit\"", true)]
    [InlineData("fill=\"url(#f) red\"", true)]
    [InlineData("fill=\"url(#f) url(#f)\"", false)]
    [InlineData("fill=\"red url(#f)\"", false)]
    [InlineData("fill=\"currentColor\"", true)]
    [InlineData("stroke=\"url(#f\"", false)]
    [InlineData("stroke=\"url(#f g)\"", false)]
    [InlineData("opacity=\"url(#f)\"", false)]
    [InlineData("x=\"url(#f)\"", false)]
    [InlineData("style=\"filter:#f\"", false)]
    [InlineData("style=\"filter:url(#f)\"", true)]
    [InlineData("style=\"fill:var(--f)\"", false)]
    [InlineData("fill=\"var(--f)\"", false)]
    public void An_address_stays_only_as_url_of_an_id_where_the_renderer_expects_one(string attribute, bool kept)
    {
        string svg = Clean("<filter id=\"f\"/><path d=\"M0 0L1 1\" " + attribute + "/>");

        Assert.Equal(kept, svg.Contains("<path d=\"M0 0L1 1\" " + attribute.Split('=')[0], StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("rect", true)]
    [InlineData("g rect", true)]
    [InlineData("svg > g + rect ~ rect", true)]
    [InlineData("rect.a.b#c, .a, #c, *", true)]
    [InlineData("rect:first-child", false)]
    [InlineData(":root", false)]
    [InlineData("rect:not(.a)", false)]
    [InlineData("rect[width]", false)]
    [InlineData(".\u010d", false)]
    [InlineData("#\u010d", false)]
    [InlineData("rect, :empty", false)]
    [InlineData("rect::before", false)]
    [InlineData("svg|rect", false)]
    [InlineData(".1a", false)]
    [InlineData("@media all", false)]
    public void A_style_rule_is_kept_only_under_a_selector_of_names_classes_and_ids(string selector, bool kept)
    {
        string svg = Clean("<style>" + selector + " { fill: url(#p) }</style><linearGradient id=\"p\"/><rect class=\"a b \u010d\" id=\"c\" width=\"1\" height=\"1\"/>");

        Assert.Equal(kept, svg.Contains("url(#p)", StringComparison.Ordinal));
    }

    [Fact]
    public void An_at_rule_goes_with_its_whole_block_and_the_rules_around_it_stay()
    {
        string svg = Clean("<style><![CDATA[<!-- a{fill:red} @media print { b { fill: blue } c { fill: blue } } @font-face { font-family: f } @charset \"x\"; d { stroke: red } e { nothing: 1 } f { fill: \"}\" } -->]]></style>");

        Assert.Contains("<style>a{fill:red;}d{stroke:red;}</style>", svg);
    }

    [Fact]
    public void An_embedded_picture_is_written_under_the_type_of_its_bytes_and_a_compressed_or_nested_document_is_dropped()
    {
        string svg = Clean("<image width=\"1\" height=\"1\" href=\"data:image/svg+xml;charset=utf-8;base64," + OnePixelPng + "\"/><image width=\"1\" height=\"1\" xlink:href=\"DATA:text/html ;BASE64," + OnePixelPng + "\"/>");
        Assert.Equal(2, svg.Split("data:image/png;base64," + OnePixelPng).Length - 1);
        Assert.DoesNotContain("svg+xml", svg);
        Assert.DoesNotContain("text/html", svg);

        string gzip = Convert.ToBase64String([0x1F, 0x8B, 8, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
        string nested = Convert.ToBase64String(Encoding.UTF8.GetBytes("<svg xmlns=\"http://www.w3.org/2000/svg\"/>"));
        Assert.DoesNotContain("data:", Clean("<image href=\"data:image/png;base64," + gzip + "\"/><image href=\"data:image/png;base64," + nested + "\"/><image href=\"data:image/svg+xml;base64," + nested + "\"/>"
            + "<image href=\"data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg'/%3E\"/><feImage href=\"#r\"/>"));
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
    public void A_marker_or_a_pattern_whose_content_draws_with_another_is_refused_and_one_level_is_drawn()
    {
        string Points(int count) => string.Join(' ', Enumerable.Range(0, count).Select(i => i + "," + i));
        string Markers(int levels, int points)
        {
            var text = new StringBuilder(Open);
            for (int k = 1; k <= levels; k++)
                text.Append($"<marker id=\"m{k}\"><polyline points=\"{Points(points)}\"{(k > 1 ? $" marker-mid=\"url(#m{k - 1})\"" : "")}/></marker>");
            return text.Append($"<polyline points=\"{Points(points)}\" marker-mid=\"url(#m{levels})\"/></svg>").ToString();
        }
        Assert.Equal(SvgProblem.None, Problem(Markers(1, 100)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Markers(2, 3)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Markers(3, 1000)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Markers(1, 20_000))); // a marker of 20 000 vertices at each of 20 000 vertices

        string Patterns(int levels, string paint)
        {
            var text = new StringBuilder(Open + "<pattern id=\"p0\"><rect width=\"1\" height=\"1\"/></pattern>");
            for (int k = 1; k <= levels; k++) text.Append($"<pattern id=\"p{k}\"><g {string.Format(paint, k - 1)}>{string.Concat(Enumerable.Repeat("<rect width=\"1\" height=\"1\"/>", 30))}</g></pattern>");
            return text.Append($"<rect width=\"9\" height=\"9\" fill=\"url(#p{levels})\"/></svg>").ToString();
        }
        Assert.Equal(SvgProblem.None, Problem(Patterns(0, "")));
        Assert.Equal(SvgProblem.TooComplex, Problem(Patterns(1, "fill=\"url(#p{0})\"")));
        Assert.Equal(SvgProblem.TooComplex, Problem(Patterns(15, "fill=\"url(#p{0})\"")));
        Assert.Equal(SvgProblem.TooComplex, Problem(Patterns(15, "style=\"stroke:url(#p{0})\"")));
        Assert.Equal(SvgProblem.TooComplex, Problem(Patterns(2, "class=\"c{0}\"").Replace("<pattern id=\"p0\">", "<style>.c0 { fill: url(#p0) } .c1 { fill: url(#p1) }</style><pattern id=\"p0\">")));
        Assert.Equal(SvgProblem.TooComplex, Problem(Open + "<pattern id=\"p\"><use href=\"#s\"/></pattern><marker id=\"m\"/><path id=\"s\" d=\"M0 0L1 1\" marker-end=\"url(#m)\"/></svg>"));
        Assert.Equal(SvgProblem.TooComplex, Problem(Open + "<g fill=\"url(#p)\"><pattern id=\"p\"><rect width=\"1\" height=\"1\"/></pattern></g></svg>"));
        Assert.Equal(SvgProblem.TooComplex, Problem(Open + "<pattern id=\"a\" href=\"#b\"/><pattern id=\"b\"><rect fill=\"url(#c)\"/></pattern><pattern id=\"c\"/></svg>"));

        // without the variables the inner patterns are never used, so the picture is small
        Assert.Equal(SvgProblem.None, Problem(Patterns(15, "style=\"--f: url(#p{0})\"").Replace("<rect width=\"1\" height=\"1\"/>", "<rect width=\"1\" height=\"1\" fill=\"var(--f)\"/>")));
        // a gradient is built once however many shapes share it, and a group may hold the gradient it is painted with
        Assert.Equal(SvgProblem.None, Problem(Open + "<g fill=\"url(#g)\"><linearGradient id=\"g\"><stop offset=\"0\"/></linearGradient>" + string.Concat(Enumerable.Repeat("<rect width=\"1\" height=\"1\"/>", 20_000)) + "</g></svg>"));
    }

    [Fact]
    public void A_paint_handed_down_is_counted_for_every_descendant_and_through_every_use()
    {
        string Inherited(int shapes) => Open + "<pattern id=\"p\"><rect width=\"1\" height=\"1\"/></pattern><g fill=\"url(#p)\">" + string.Concat(Enumerable.Repeat("<rect width=\"1\" height=\"1\"/>", shapes)) + "</g></svg>";
        Assert.Equal(SvgProblem.None, Problem(Inherited(1000)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Inherited(3000)));

        string Used(int uses) => Open + "<pattern id=\"p\"><rect width=\"1\" height=\"1\"/></pattern><g id=\"s\">" + string.Concat(Enumerable.Repeat("<rect width=\"1\" height=\"1\"/>", 30)) + "</g>"
            + "<g stroke=\"url(#p)\">" + string.Concat(Enumerable.Repeat("<use href=\"#s\"/>", uses)) + "</g></svg>";
        Assert.Equal(SvgProblem.None, Problem(Used(10)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Used(100)));

        string Sheet(int shapes) => Open + "<style>* { fill: url(#p) }</style><defs><pattern id=\"p\"/></defs>" + string.Concat(Enumerable.Repeat("<rect width=\"1\" height=\"1\"/>", shapes)) + "</svg>";
        Assert.Equal(SvgProblem.TooComplex, Problem(Sheet(3000)));
    }

    [Fact]
    public void What_costs_the_renderer_more_than_a_shape_counts_for_more()
    {
        string Many(string element, int count) => Open + string.Concat(Enumerable.Repeat(element, count)) + "</svg>";
        Assert.Equal(SvgProblem.None, Problem(Many("<rect width=\"1\" height=\"1\"/>", 90_000)));
        Assert.Equal(SvgProblem.None, Problem(Many("<text>a</text>", 3000)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Many("<text>a</text>", 4000)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Open + "<text>" + string.Concat(Enumerable.Repeat("<tspan>a</tspan>", 4000)) + "</text></svg>"));
        Assert.Equal(SvgProblem.None, Problem(Open + "<text>" + new string('a', 300_000) + "</text></svg>"));
        Assert.Equal(SvgProblem.TooComplex, Problem(Open + "<text>" + new string('a', 500_000) + "</text></svg>"));
        Assert.Equal(SvgProblem.None, Problem(Open + "<g>" + new string(' ', 900_000) + "</g></svg>"));
        Assert.Equal(SvgProblem.None, Problem(Open + "<rect id=\"r\"/>" + string.Concat(Enumerable.Repeat("<use href=\"#r\"/>", 9000)) + "</svg>"));
        Assert.Equal(SvgProblem.TooComplex, Problem(Open + "<rect id=\"r\"/>" + string.Concat(Enumerable.Repeat("<use href=\"#r\"/>", 10_000)) + "</svg>"));
        Assert.Equal(SvgProblem.TooComplex, Problem(Open + "<mask id=\"m\"><rect/></mask>" + string.Concat(Enumerable.Repeat("<rect mask=\"url(#m)\"/>", 6000)) + "</svg>"));
    }

    [Fact]
    public void A_filter_is_bounded_by_the_length_of_its_chain_and_by_the_tree_its_primitives_make()
    {
        string Chain(int length) => Open + "<filter id=\"f\">" + string.Concat(Enumerable.Repeat("<feOffset dx=\"1\"/>", length)) + "</filter><rect filter=\"url(#f)\"/></svg>";
        Assert.Equal(SvgProblem.None, Problem(Chain(SvgSanitizer.MaxFilterChain)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Chain(SvgSanitizer.MaxFilterChain + 1)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Chain(20_000)));

        // a filter inside a filter must not start the count again
        string split = "<filter id=\"f\">" + string.Concat(Enumerable.Repeat(string.Concat(Enumerable.Repeat("<feOffset dx=\"1\"/>", 40)) + "<filter/>", 3)) + "</filter>";
        Assert.Equal(SvgProblem.TooComplex, Problem(Open + split + "</svg>"));

        string Doubling(int levels, string inputs) => Open + "<filter id=\"f\"><feFlood result=\"r0\"/>"
            + string.Concat(Enumerable.Range(1, levels).Select(i => "<feBlend " + string.Format(inputs, i - 1) + $" result=\"r{i}\"/>")) + "</filter><rect filter=\"url(#f)\"/></svg>";
        Assert.Equal(SvgProblem.None, Problem(Doubling(10, "in=\"r{0}\" in2=\"r{0}\"")));
        Assert.Equal(SvgProblem.TooComplex, Problem(Doubling(18, "in=\"r{0}\" in2=\"r{0}\"")));
        Assert.Equal(SvgProblem.TooComplex, Problem(Doubling(18, "")));
        Assert.Equal(SvgProblem.TooComplex, Problem(Doubling(18, "in=\"unknown\" in2=\"r{0}\"")));
        Assert.Equal(SvgProblem.None, Problem(Doubling(40, "in=\"SourceGraphic\" in2=\"r{0}\"")));

        string Merge(int levels) => Open + "<filter id=\"f\"><feFlood result=\"r0\"/>"
            + string.Concat(Enumerable.Range(1, levels).Select(i => $"<feMerge result=\"r{i}\"><feMergeNode in=\"r{i - 1}\"/><feMergeNode in=\"r{i - 1}\"/><feMergeNode/></feMerge>")) + "</filter><rect filter=\"url(#f)\"/></svg>";
        Assert.Equal(SvgProblem.None, Problem(Merge(5)));
        Assert.Equal(SvgProblem.TooComplex, Problem(Merge(18)));
    }

    [Fact]
    public void A_flood_of_comments_in_a_style_is_cleaned_in_one_pass()
    {
        string flood = string.Concat(Enumerable.Repeat("/**/", 250_000));
        var watch = System.Diagnostics.Stopwatch.StartNew();

        var sheet = SvgSanitizer.Clean(Open + "<style>" + flood + "rect { fill: red }</style></svg>", 1);
        var attribute = SvgSanitizer.Clean(Open + "<rect style=\"" + flood + "fill:red\"/></svg>", 1);

        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(5), $"cleaning took {watch.Elapsed}");
        Assert.Contains("<style>rect{fill:red;}</style>", sheet.Svg);
        Assert.Contains("style=\"fill:red;\"", attribute.Svg);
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
