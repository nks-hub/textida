using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Shell;

namespace NksHub.Textida.App.Tests;

/// <summary>
/// PR.6.4 for the view modes (P3.6.11, P9.3.4): the page of a Markdown file in reading and in editing, and a picture file, make no outbound attempt of any process when the file names remote hosts,
/// and the remote pictures wait behind the button that asks. A network proxy is set that nothing may reach.
/// </summary>
[Collection("LocState")]
[Trait("Category", "Network")]
public class NetworkViewModeTests
{
    private static IEnumerable<Control> Tree(Control root) => new[] { root }.Concat(root.GetLogicalDescendants().OfType<Control>());

    [AvaloniaFact]
    public async Task The_page_in_reading_and_in_editing_and_a_picture_file_connect_nowhere_and_offer_to_load_instead()
    {
        using var rig = new NetworkRig();
        rig.App.Workbench.Set("markdown.defaultMode", "read");
        const string remote = "https://assets.example.test/";
        var tab = rig.Window.OpenFile(rig.ProjectFile("readme.md", $"# Title\n\n![logo]({remote}logo.png)\n\n[docs]({remote}docs)\n\n<img src=\"{remote}b.png\">\n"), null);
        await rig.Settle(700);
        rig.Window.UpdateLayout();
        var page = Assert.IsType<MarkdownPreview>(tab.Custom);
        Assert.Empty(Tree(page).OfType<Image>());
        Assert.NotEmpty(Tree(page).OfType<Button>());

        Assert.True(rig.Window.SetViewMode(tab.Doc, ViewMode.Edit));
        await rig.Settle(700);
        rig.Window.UpdateLayout();
        var side = rig.Window.Active!.SidePreview!;
        Assert.Empty(Tree(side).OfType<Image>());
        Assert.NotEmpty(Tree(side).OfType<Button>());

        // a picture file is read from the disk and nothing else
        string logo = Path.Combine(rig.Temp.Path, "proj", "logo.png");
        File.WriteAllBytes(logo, Pictures.Png());
        rig.Window.OpenFile(logo, null);
        await rig.Until(() => rig.Window.Active?.Custom is ImageView { Loading: false }, "the picture");
        Assert.Empty(rig.Dialogs.Asked);

        NetworkNoConsentTests.AssertSilent(await rig.Net.FinishAsync(), rig);
    }

    /// <summary>P9.3.5: the picture of an SVG file beside its code and over the whole tab.</summary>
    [AvaloniaFact]
    public async Task An_svg_file_that_names_remote_hosts_in_every_place_is_drawn_without_an_outbound_attempt()
    {
        using var rig = new NetworkRig();
        const string remote = "https://assets.example.test/";
        string text = $"<?xml-stylesheet type=\"text/css\" href=\"{remote}a.css\"?>\n<!DOCTYPE svg PUBLIC \"-//W3C//DTD SVG 1.1//EN\" \"{remote}svg11.dtd\" [<!ENTITY web SYSTEM \"{remote}entity.txt\">]>\n"
            + "<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"40\" height=\"20\" onload=\"fetch('" + remote + "run')\">"
            + $"<script href=\"{remote}a.js\"/><script>fetch('{remote}inline')</script><style>@import url({remote}b.css); @font-face {{ font-family: web; src: url({remote}font.woff); }} text {{ font-family: web; }}</style>"
            + $"<image width=\"20\" height=\"20\" href=\"{remote}a.png\"/><image width=\"20\" height=\"20\" xlink:href=\"//assets.example.test/b.png\"/><use href=\"{remote}shapes.svg#x\"/>"
            + $"<rect width=\"20\" height=\"20\" fill=\"url({remote}paint.svg#g)\" filter=\"url({remote}paint.svg#f)\" style=\"mask:url({remote}paint.svg#m)\"/>"
            + $"<font-face font-family=\"old\"><font-face-src><font-face-uri xlink:href=\"{remote}font.svg#f\"/></font-face-src></font-face><g xml:base=\"{remote}\"><image width=\"4\" height=\"4\" href=\"c.png\"/></g>"
            + "<text x=\"2\" y=\"12\">&web; text</text></svg>";
        var tab = rig.Window.OpenFile(rig.ProjectFile("logo.svg", text), null);
        Assert.Equal(ViewMode.Edit, tab.Doc.Mode);
        await rig.Until(() => tab.SidePicture is { Loading: false, RenderTask.IsCompleted: true }, "the picture beside the code");
        Assert.Null(tab.SidePicture!.Problem);

        Assert.True(rig.Window.SetViewMode(tab.Doc, ViewMode.Read));
        await rig.Until(() => rig.Window.Active?.Custom is ImageView { Loading: false, RenderTask.IsCompleted: true }, "the picture over the whole tab");
        rig.Window.UpdateLayout();
        await rig.Settle(700);
        Assert.Null(((ImageView)rig.Window.Active!.Custom!).Problem);
        Assert.Empty(rig.Dialogs.Asked);

        NetworkNoConsentTests.AssertSilent(await rig.Net.FinishAsync(), rig);
    }
}
