using System.Runtime.InteropServices;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Text;
using NksHub.Textida.Core.Markdown;

namespace NksHub.Textida.App.Tests;

/// <summary>
/// P9.3.5 in the app: an SVG file as the drawn picture, as code with the picture beside it and as code. The picture is drawn from the text of the document, and drawing it runs nothing, connects nowhere
/// and reads no other file, whatever the text names.
/// </summary>
[Collection("LocState")]
public class SvgPreviewTests : IDisposable
{
    private const string Head = "<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"40\" height=\"20\">";
    private const string Blue = "<rect width=\"20\" height=\"20\" fill=\"#0000ff\"/>";

    private readonly TempDir _temp = new();
    private readonly App _app;
    private readonly MainWindow _w;
    private readonly ScriptedDialogs _dialogs = new();

    public SvgPreviewTests()
    {
        _app = TestApp.Prepare(_temp, _dialogs);
        _w = _app.CreateWindow(null);
    }

    public void Dispose()
    {
        TestApp.Cleanup(_app);
        Loc.SetLanguage(Loc.DefaultLanguage);
        _temp.Dispose();
    }

    // ---- helpers ----

    private static async Task Until(Func<bool> condition, string what, int seconds = 30)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (!condition())
        {
            Assert.True(sw.Elapsed < TimeSpan.FromSeconds(seconds), "Not reached: " + what);
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(10);
        }
    }

    private void Layout()
    {
        Dispatcher.UIThread.RunJobs();
        _w.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        _w.UpdateLayout();
    }

    private static void Click(Button button) => button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    private static Button ButtonOf(DocTab tab, string key) => tab.ModeBar!.Buttons.Single(b => (string?)b.Content == Loc.Get(key));

    private void Chord(Key second)
    {
        Dispatcher.UIThread.RunJobs();
        TestApp.Press(_w, Key.K, TestApp.Mod);
        TestApp.Press(_w, second, TestApp.Mod);
        Dispatcher.UIThread.RunJobs();
    }

    private static ImageView PictureOf(DocTab tab) => tab.Custom as ImageView ?? tab.SidePicture ?? throw new InvalidOperationException("the tab draws no picture");

    /// <summary>Waits until the picture of the active tab shows the text of the document as it is now, or the message that stands for it.</summary>
    private async Task<ImageView> Drawn()
    {
        ImageView? view = null;
        await Until(() => (view = PictureOf(_w.Active!)) is { Loading: false, RenderTask.IsCompleted: true } && (view.Problem is not null || view.Surface.Source is not null), "the picture to be drawn");
        Layout();
        await Until(() => view!.RenderTask.IsCompleted, "the picture to be drawn at its zoom");
        return view!;
    }

    private async Task<ImageView> Open(string name, string text)
    {
        _w.OpenFile(_temp.File(name, text), null);
        return await Drawn();
    }

    /// <summary>The pixels of the drawn picture as (blue, green, red, alpha).</summary>
    private static (int Width, int Height, byte[] Bgra) Pixels(ImageView view) => Pixels(Assert.IsAssignableFrom<WriteableBitmap>(view.Surface.Source));

    private static (int Width, int Height, byte[] Bgra) Pixels(WriteableBitmap bitmap)
    {
        using var buffer = bitmap.Lock();
        var bytes = new byte[buffer.RowBytes * buffer.Size.Height];
        Marshal.Copy(buffer.Address, bytes, 0, bytes.Length);
        if (buffer.RowBytes == buffer.Size.Width * 4) return (buffer.Size.Width, buffer.Size.Height, bytes);
        var packed = new byte[buffer.Size.Width * 4 * buffer.Size.Height];
        for (int y = 0; y < buffer.Size.Height; y++) Array.Copy(bytes, y * buffer.RowBytes, packed, y * buffer.Size.Width * 4, buffer.Size.Width * 4);
        return (buffer.Size.Width, buffer.Size.Height, packed);
    }

    private static int Count(byte[] p, Func<byte, byte, byte, byte, bool> match)
    {
        int count = 0;
        for (int i = 0; i < p.Length; i += 4)
            if (match(p[i], p[i + 1], p[i + 2], p[i + 3])) count++;
        return count;
    }

    private static int BlueIn(byte[] pixels) => Count(pixels, (b, g, r, a) => a > 200 && b > 200 && r < 60 && g < 60);

    /// <summary>Pixels with any red in them: every picture, shape, gradient and style kept outside the document under test is red.</summary>
    private static int RedIn(byte[] pixels) => Count(pixels, (b, g, r, a) => a > 0 && r > 60 && b < 60 && g < 60);

    private static int BluePixels(ImageView view) => BlueIn(Pixels(view).Bgra);

    private static int RedPixels(ImageView view) => RedIn(Pixels(view).Bgra);

    /// <summary>Draws a text with no view and counts its red and blue pixels; null when there is no picture. A text that is not cleaned goes into the library as it was written.</summary>
    private static (int Red, int Blue)? Direct(string text, bool cleaned)
    {
        using var drawing = cleaned ? SvgDrawing.Load(text, out _) : SvgDrawing.Read(text);
        if (drawing is not { Fits: true }) return null;
        using var bitmap = (WriteableBitmap)drawing.Rasterize(1);
        byte[] pixels = Pixels(bitmap).Bgra;
        return (RedIn(pixels), BlueIn(pixels));
    }

    /// <summary>Runs <paramref name="draw"/> while the library may fetch from files and from the network, which the program never lets it; every class that draws SVG is in this collection, so none draws meanwhile.</summary>
    private static T Fetching<T>(Func<T> draw)
    {
        System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(SvgDrawing).TypeHandle); // its settings are made before they are opened here and put back
        Svg.SvgDocument.ResolveExternalImages = Svg.SvgDocument.ResolveExternalElements = Svg.SvgDocument.ResolveExternalXmlEntites = Svg.ExternalType.Local | Svg.ExternalType.Remote;
        try { return draw(); }
        finally { Svg.SvgDocument.ResolveExternalImages = Svg.SvgDocument.ResolveExternalElements = Svg.SvgDocument.ResolveExternalXmlEntites = Svg.ExternalType.None; }
    }

    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(30);

    // ---- modes ----

    [AvaloniaFact]
    public async Task An_svg_file_opens_as_code_with_the_picture_beside_it_and_the_bar_switches_preview_editing_and_code()
    {
        var view = await Open("logo.svg", Head + Blue + "</svg>");
        var tab = _w.Active!;
        Assert.Equal(ViewMode.Edit, tab.Doc.Mode);
        Assert.NotNull(tab.Editor);
        Assert.Same(view, tab.SidePicture);
        Assert.Null(tab.SidePreview);
        Assert.False(tab.Doc.IsImageFile);
        Assert.Equal([Loc.Get(K.ViewModePreview), Loc.Get(K.ViewModeEdit), Loc.Get(K.ViewModeCode), Loc.Get(K.ViewModeHex)], tab.ModeBar!.Buttons.Select(b => (string?)b.Content));
        Assert.Equal(Loc.Get(K.ViewModeBar, ("mode", Loc.Get(K.ViewModeEdit))), Avalonia.Automation.AutomationProperties.GetName(tab.ModeBar!));
        Assert.Equal((40, 20, "SVG"), (view.Info!.Value.Width, view.Info.Value.Height, view.Info.Value.Format));
        Assert.True(BluePixels(view) > 0, "the blue square is drawn");
        Assert.True(view.Bounds.Width > 100 && tab.Surface!.Bounds.Width > 100);
        Assert.True(view.TranslatePoint(default, _w)!.Value.X > tab.Surface.TranslatePoint(default, _w)!.Value.X, "the picture stands right of the editor");
        Assert.Equal("view.svg", _w.HelpContextTopic());
        Assert.False(_w.MarkdownPreviewShown(tab));

        Click(ButtonOf(tab, K.ViewModePreview));
        var full = await Drawn();
        tab = _w.Active!;
        Assert.Equal(ViewMode.Read, tab.Doc.Mode);
        Assert.Same(full, tab.Custom);
        Assert.Null(tab.Surface);
        Assert.Equal(Loc.Get(K.ViewModeBar, ("mode", Loc.Get(K.ViewModePreview))), Avalonia.Automation.AutomationProperties.GetName(tab.ModeBar!));
        Assert.Contains("40 × 20 px", _w.StatusLeftText);
        Assert.Contains("SVG", Avalonia.Automation.AutomationProperties.GetName(full));
        Assert.True(BluePixels(full) > 0);
        Assert.True(full.Paper.IsVisible, "the checkerboard is under the picture");
        Assert.Equal("view.svg", _w.HelpContextTopic());

        full.ZoomBy(4);
        await Until(() => full.RenderTask.IsCompleted, "the picture at the new zoom");
        Assert.Contains(full.ZoomPercent.ToString(), _w.AnnouncedText);
        Assert.True(Pixels(full).Width > 40, "a zoomed picture is drawn again, not stretched");

        Click(ButtonOf(tab, K.ViewModeCode));
        tab = _w.Active!;
        Assert.Equal(ViewMode.Text, tab.Doc.Mode);
        Assert.NotNull(tab.Editor);
        Assert.Null(tab.Custom);
        Assert.Null(tab.SidePicture);
        Assert.Equal(Loc.Get(K.ViewModeBar, ("mode", Loc.Get(K.ViewModeCode))), _w.AnnouncedText);
        Assert.Equal(4, tab.ModeBar!.Buttons.Count);
    }

    [AvaloniaFact]
    public async Task The_cycle_key_goes_through_the_modes_and_the_window_remembers_the_mode_of_the_file()
    {
        string path = _temp.File("cycle.svg", Head + Blue + "</svg>");
        _w.OpenFile(path, null);
        await Drawn();

        Chord(Key.V);
        Assert.Equal(ViewMode.Text, _w.Active!.Doc.Mode);
        Assert.Equal(Loc.Get(K.ViewModeBar, ("mode", Loc.Get(K.ViewModeCode))), _w.AnnouncedText);
        Chord(Key.V);
        Assert.Equal(ViewMode.Read, _w.Active!.Doc.Mode);
        await Drawn();
        Assert.Contains("40 × 20 px", _w.AnnouncedText); // the mode was said first, the picture when it appeared
        Chord(Key.V);
        Assert.Equal(ViewMode.Edit, _w.Active!.Doc.Mode);
        await Drawn();
        Chord(Key.V);
        Chord(Key.V);
        Assert.Equal(ViewMode.Read, _w.Active!.Doc.Mode);
        await Drawn();

        _w.CloseTab(_w.Active!);
        Dispatcher.UIThread.RunJobs();
        var again = _w.OpenFile(path, null);
        Assert.Equal(ViewMode.Read, again.Doc.Mode);
        Assert.IsType<ImageView>(again.Custom);
        await Drawn();
    }

    [AvaloniaFact]
    public async Task The_data_views_of_xml_stay_reachable_from_the_code_and_another_xml_file_has_no_picture()
    {
        await Open("data.svg", Head + Blue + "</svg>");
        var doc = _w.Active!.Doc;
        Assert.True(_w.SetViewMode(doc, ViewMode.Tree));
        Assert.Equal(ViewMode.Tree, doc.Mode);
        Assert.Null(_w.Active!.SidePicture);
        Assert.Contains(ViewMode.Tree, MainWindow.ModesOf(doc));
        Assert.DoesNotContain(ViewMode.Read, MainWindow.ModesOf(doc));
        Assert.True(_w.SetViewMode(doc, ViewMode.Text));
        Assert.Equal([ViewMode.Read, ViewMode.Edit, ViewMode.Text, ViewMode.Hex], MainWindow.ModesOf(doc));
        Assert.Equal(Loc.Get(K.ViewModeCode), MainWindow.ModeName(doc, doc.Mode));

        var xml = _w.OpenFile(_temp.File("plain.xml", Head + Blue + "</svg>"), null);
        Assert.Equal(ViewMode.Text, xml.Doc.Mode);
        Assert.Null(xml.SidePicture);
        Assert.DoesNotContain(ViewMode.Read, MainWindow.ModesOf(xml.Doc));
    }

    // ---- the text of the document ----

    [AvaloniaFact]
    public async Task The_picture_follows_text_that_is_not_saved_and_a_broken_text_shows_where_the_error_is()
    {
        var view = await Open("live.svg", Head + Blue + "</svg>");
        var tab = _w.Active!;
        string path = tab.Path!;
        Assert.Equal(0, RedPixels(view));

        var editor = tab.Editor!;
        editor.Document.Replace(editor.Document.Text.IndexOf("#0000ff", StringComparison.Ordinal), 7, "#ff0000");
        await Until(() => view.RenderTask.IsCompleted && view.Surface.Source is not null && RedPixels(view) > 0, "the picture to follow the edit");
        Assert.Equal(0, BluePixels(view));
        Assert.Contains("#0000ff", File.ReadAllText(path)); // the file on the disk was not touched
        Assert.True(tab.Doc.Doc.IsModified);

        editor.Document.Insert(editor.Document.Text.IndexOf("<rect", StringComparison.Ordinal), "\n<g>\n<broken\n");
        await Until(() => view.Problem is not null, "the message of a broken picture");
        var place = SvgSanitizer.Clean(editor.Document.Text, 1);
        Assert.Equal((SvgProblem.Malformed, 4), (place.Problem, place.Line));
        Assert.Equal(Loc.Get(K.SvgMalformedAt, ("line", place.Line), ("column", place.Column)), view.Problem);
        Assert.False(view.Paper.IsVisible);
        Assert.NotNull(tab.Editor); // the code stays where it was
        Assert.Equal(ViewMode.Edit, tab.Doc.Mode);

        editor.Document.Text = Head + Blue + "</svg>";
        await Until(() => view.Problem is null && view.RenderTask.IsCompleted && view.Surface.Source is not null && BluePixels(view) > 0, "the picture to come back");

        editor.Document.Text = "<html><body/></html>";
        await Until(() => view.Problem == Loc.Get(K.SvgNotSvg), "the message of a text that is not SVG");
    }

    [AvaloniaFact]
    public async Task The_picture_follows_the_file_when_it_is_read_again_from_the_disk()
    {
        await Open("disk.svg", Head + Blue + "</svg>");
        var tab = _w.Active!;
        File.WriteAllText(tab.Path!, (Head + Blue + "</svg>").Replace("#0000ff", "#ff0000"));
        await _w.ReloadAsync(tab);
        await Until(() => PictureOf(_w.Active!) is { RenderTask.IsCompleted: true, Surface.Source: not null } now && RedPixels(now) > 0, "the picture of the file as it is now");
        Assert.Empty(_dialogs.Asked);
        Assert.Equal(ViewMode.Edit, _w.Active!.Doc.Mode);
    }

    [AvaloniaFact]
    public async Task A_broken_file_opens_with_the_message_in_preview_and_the_code_one_step_away()
    {
        const string Text = "<svg xmlns=\"http://www.w3.org/2000/svg\">\n  <rect width=\"1\"\n</svg>";
        var side = await Open("broken.svg", Text);
        var place = SvgSanitizer.Clean(Text, 1);
        Assert.Equal(3, place.Line);
        Assert.Equal(Loc.Get(K.SvgMalformedAt, ("line", 3), ("column", place.Column)), side.Problem);
        Assert.NotNull(_w.Active!.Editor);

        Assert.True(_w.SetViewMode(_w.Active.Doc, ViewMode.Read));
        var full = await Drawn();
        Assert.Equal(side.Problem, full.Problem);
        Assert.Equal(full.Problem, _w.StatusLeftText);
        Assert.Equal(4, _w.Active!.ModeBar!.Buttons.Count);
        Click(ButtonOf(_w.Active, K.ViewModeCode));
        Assert.Contains("<rect", _w.Active!.Editor!.Document.Text);
    }

    [AvaloniaFact]
    public void A_file_over_the_limit_of_the_preview_opens_as_code_with_the_message()
    {
        var text = new StringBuilder(Head);
        while (text.Length <= PluginLimits.PreviewLiveMaxChars) text.Append(Blue).Append('\n');
        var tab = _w.OpenFile(_temp.File("large.svg", text.Append("</svg>").ToString()), null);

        Assert.Equal(ViewMode.Text, tab.Doc.Mode);
        Assert.NotNull(tab.Editor);
        Assert.Null(tab.SidePicture);
        Assert.Equal(Loc.Get(K.ViewModeUnavailable, ("limit", PluginLimits.PreviewLiveMaxChars)), _w.StatusMessageText);
        Assert.False(_w.SetViewMode(tab.Doc, ViewMode.Read));
        Assert.False(_w.SetViewMode(tab.Doc, ViewMode.Edit));
    }

    // ---- safety ----

    public static IEnumerable<object[]> Outside()
    {
        // {0} is an address of the counting server, {1} the address of the folder with red.png, red.svg and red.css, {2} that folder as a path
        yield return ["script", "<script>document.documentElement.setAttribute('fill','red')</script><script href=\"http://{0}/a.js\"/><script xlink:href=\"{1}/red.js\"/>"];
        yield return ["event attribute", "<rect x=\"20\" width=\"20\" height=\"20\" fill=\"#0000ff\" onload=\"this.setAttribute('fill','red')\" onclick=\"fetch('http://{0}/click')\"/>"];
        yield return ["http image", "<image x=\"20\" width=\"20\" height=\"20\" href=\"http://{0}/red.png\"/><image x=\"20\" width=\"20\" height=\"20\" xlink:href=\"http://{0}/red2.png\"/>"];
        yield return ["file image", "<image x=\"20\" width=\"20\" height=\"20\" href=\"{1}/red.png\"/><image x=\"20\" width=\"20\" height=\"20\" xlink:href=\"{2}\\red.png\"/>"];
        yield return ["relative image", "<image x=\"20\" width=\"20\" height=\"20\" href=\"red.png\"/><image x=\"20\" width=\"20\" height=\"20\" xlink:href=\"./red.png\"/><image x=\"20\" width=\"20\" height=\"20\" href=\"sub/../red.png\"/>"];
        yield return ["nested svg image", "<image x=\"20\" width=\"20\" height=\"20\" href=\"red.svg\"/><image x=\"20\" width=\"20\" height=\"20\" href=\"http://{0}/red.svg\"/>"];
        yield return ["external use", "<use x=\"20\" href=\"red.svg#x\"/><use x=\"20\" xlink:href=\"{1}/red.svg#x\"/><use x=\"20\" href=\"http://{0}/red.svg#x\"/>"];
        yield return ["external paint", "<rect x=\"20\" width=\"20\" height=\"20\" fill=\"url(red.svg#g)\"/><rect x=\"20\" width=\"20\" height=\"20\" fill=\"url(http://{0}/red.svg#g)\" filter=\"url({1}/red.svg#f)\" mask=\"url('http://{0}/m.svg#m')\" clip-path=\"url(red.svg#c)\"/>"];
        yield return ["stylesheet import", "<style>@import url(\"http://{0}/red.css\"); @import 'red.css'; @import url({1}/red.css);</style><rect class=\"r\" x=\"20\" width=\"20\" height=\"20\" fill=\"#0000ff\"/>"];
        yield return ["stylesheet link", "<?xml-stylesheet type=\"text/css\" href=\"http://{0}/red.css\"?><?xml-stylesheet type=\"text/css\" href=\"red.css\"?><rect class=\"r\" x=\"20\" width=\"20\" height=\"20\" fill=\"#0000ff\"/>"];
        yield return ["font address", "<style>@font-face {{ font-family: web; src: url(http://{0}/font.woff), url(red.woff), url({1}/red.woff); }} text {{ font-family: web; }}</style><text x=\"22\" y=\"15\" fill=\"#0000ff\">ab</text>"
            + "<font-face font-family=\"old\"><font-face-src><font-face-uri xlink:href=\"http://{0}/font.svg#f\"/><font-face-uri href=\"red.svg#f\"/></font-face-src></font-face>"];
        yield return ["style address", "<rect x=\"20\" width=\"20\" height=\"20\" style=\"fill:url(http://{0}/red.svg#g);background:url({1}/red.png);mask:url(red.svg#m)\"/><style>rect {{ cursor: url(http://{0}/c.cur), auto; }}</style>"];
        yield return ["base address", "<g xml:base=\"http://{0}/\"><image x=\"20\" width=\"20\" height=\"20\" href=\"red.png\"/><use href=\"red.svg#x\"/></g><g xml:base=\"{1}/\"><image x=\"20\" width=\"20\" height=\"20\" href=\"red.png\"/></g>"];
        yield return ["link and foreign content", "<a href=\"http://{0}/link\"><rect x=\"20\" width=\"20\" height=\"20\" fill=\"#0000ff\"/></a><foreignObject width=\"20\" height=\"20\"><img xmlns=\"http://www.w3.org/1999/xhtml\" src=\"http://{0}/red.png\"/></foreignObject>"];
        yield return ["relative path that exists", "<image x=\"20\" width=\"20\" height=\"20\" href=\"{3}/red.png\"/><use x=\"20\" href=\"{3}/red.svg#x\"/>"];
        yield return ["address in a style", "<image x=\"20\" width=\"20\" height=\"20\" style=\"href:http://{0}/red.png\"/><image x=\"20\" width=\"20\" height=\"20\" style=\"href:{1}/red.png\"/><image x=\"20\" width=\"20\" height=\"20\" style=\"xlink:href:http://{0}/red.png\"/>"
            + "<use x=\"20\" style=\"href:{1}/red.svg#x\"/><use x=\"20\" style=\"href:http://{0}/red.svg#x\"/>"];
        yield return ["address in a style sheet", "<style>image {{ href: http://{0}/red.png }} .f {{ href: {1}/red.png }} use {{ href: {1}/red.svg#x }}</style><image x=\"20\" width=\"20\" height=\"20\"/><image class=\"f\" x=\"20\" width=\"20\" height=\"20\"/><use x=\"20\"/>"];
        yield return ["address without url", "<rect x=\"20\" width=\"20\" height=\"20\" fill=\"#0000ff\" filter=\"http://{0}/red.svg#f\" clip-path=\"{1}/red.svg#c\" mask=\"http://{0}/red.svg#m\"/><rect x=\"20\" width=\"20\" height=\"20\" fill=\"#0000ff\" filter=\"{1}/red.svg#f\"/>"
            + "<path d=\"M20 0L30 10L40 0\" fill=\"none\" stroke=\"#0000ff\" marker-start=\"http://{0}/red.svg#k\" marker-mid=\"{1}/red.svg#k\" marker-end=\"{3}/red.svg#k\"/><path d=\"M20 0L30 10L40 0\" fill=\"none\" style=\"marker-mid:http://{0}/red.svg#k\"/>"];
        yield return ["base without a namespace", "<g base=\"http://{0}/\"><image x=\"20\" width=\"20\" height=\"20\" href=\"red.png\"/><use x=\"20\" href=\"red.svg#x\"/></g><g base=\"{1}/\"><image x=\"20\" width=\"20\" height=\"20\" href=\"red.png\"/><use x=\"20\" href=\"red.svg#x\"/></g>"];
        yield return ["another namespace", "<g xmlns:x=\"urn:x\" x:base=\"{1}/\"><image x=\"20\" width=\"20\" height=\"20\" x:href=\"http://{0}/red.png\"/><image x=\"20\" width=\"20\" height=\"20\" x:href=\"{1}/red.png\"/><image x=\"20\" width=\"20\" height=\"20\" href=\"red.png\"/><use x=\"20\" x:href=\"{1}/red.svg#x\"/></g>"];
        yield return ["animation", "<image x=\"20\" width=\"20\" height=\"20\"><set attributeName=\"href\" to=\"http://{0}/red.png\"/></image><image x=\"20\" width=\"20\" height=\"20\"><animate attributeName=\"href\" values=\"{1}/red.png;{1}/red.png\" dur=\"1s\" fill=\"freeze\"/></image>"
            + "<use x=\"20\"><set attributeName=\"href\" to=\"{1}/red.svg#x\"/></use><use x=\"20\"><set attributeName=\"xlink:href\" to=\"http://{0}/red.svg#x\"/></use>"];
        yield return ["variable", "<g style=\"--a: url(http://{0}/red.svg#g); --b: url({1}/red.svg#g)\"><rect x=\"20\" width=\"20\" height=\"20\" fill=\"var(--a)\" stroke=\"var(--b)\"/></g><style>svg {{ --c: url(http://{0}/red.svg#g) }} rect {{ stroke: var(--c) }}</style>"];
    }

    /// <summary>What the library draws when a text reaches it as it was written and names only things of its own document; the cleaning has to keep each of them from the picture.</summary>
    public static IEnumerable<object[]> Hidden()
    {
        const string Target = "<defs><rect id=\"r\" width=\"20\" height=\"20\" fill=\"red\"/></defs>";
        string nested = Convert.ToBase64String(Encoding.UTF8.GetBytes("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"20\" height=\"20\"><rect width=\"20\" height=\"20\" fill=\"red\"/></svg>"));
        yield return ["address in a style", Target + "<use x=\"20\" style=\"href:#r\"/>"];
        yield return ["address in a style sheet", Target + "<style>use { href: #r }</style><use x=\"20\"/>"];
        yield return ["set", Target + "<use x=\"20\"><set attributeName=\"href\" to=\"#r\"/></use>"];
        yield return ["animate", Target + "<use x=\"20\"><animate attributeName=\"href\" values=\"#r;#r\" dur=\"1s\" fill=\"freeze\"/></use>"];
        yield return ["set of a paint", "<rect x=\"20\" width=\"20\" height=\"20\" fill=\"#0000ff\"><set attributeName=\"fill\" to=\"red\"/></rect>"];
        yield return ["filter without url", "<filter id=\"f\"><feFlood flood-color=\"red\"/></filter><rect x=\"20\" width=\"20\" height=\"20\" fill=\"#0000ff\" filter=\"#f\"/>"];
        yield return ["marker without url", "<marker id=\"k\" markerWidth=\"20\" markerHeight=\"20\"><rect width=\"20\" height=\"20\" fill=\"red\"/></marker><path d=\"M20 0L30 10L40 0\" fill=\"none\" stroke=\"#0000ff\" marker-mid=\"#k\"/>"];
        yield return ["id of another namespace", "<defs xmlns:x=\"urn:x\"><rect x:id=\"r\" width=\"20\" height=\"20\" fill=\"red\"/></defs><use x=\"20\" href=\"#r\"/>"];
        yield return ["first child", "<style>rect:first-child { fill: red }</style><g><rect x=\"20\" width=\"20\" height=\"20\" fill=\"#0000ff\"/></g>"];
        yield return ["not", "<style>g:not(.a) rect { fill: red }</style><g><rect x=\"20\" width=\"20\" height=\"20\" fill=\"#0000ff\"/></g>"];
        yield return ["class outside ASCII", "<style>.č { fill: red }</style><rect class=\"č\" x=\"20\" width=\"20\" height=\"20\" fill=\"#0000ff\"/>"];
        yield return ["variable", "<g style=\"--x: red\"><rect x=\"20\" width=\"20\" height=\"20\" fill=\"var(--x)\"/></g>"];
        yield return ["variable in a style sheet", "<style>svg { --x: red } .v { fill: var(--x) }</style><rect class=\"v\" x=\"20\" width=\"20\" height=\"20\"/>"];
        yield return ["document inside a picture", "<image x=\"20\" width=\"20\" height=\"20\" href=\"data:image/svg+xml;base64," + nested + "\"/>"];
        yield return ["document inside a picture that is set", "<image x=\"20\" width=\"20\" height=\"20\"><set attributeName=\"href\" to=\"data:image/svg+xml;base64," + nested + "\"/></image>"];
    }

    /// <summary>The folder of the document holds a red picture, a red SVG and a style sheet that paints red; a drawing that read any of them shows red.</summary>
    private void WriteRedFiles()
    {
        using (var bitmap = new SkiaSharp.SKBitmap(20, 20))
        {
            bitmap.Erase(SkiaSharp.SKColors.Red);
            using var data = bitmap.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);
            _temp.Bytes("red.png", data.ToArray());
        }
        _temp.File("red.svg", "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"20\" height=\"20\"><rect id=\"x\" width=\"20\" height=\"20\" fill=\"red\"/>"
            + "<linearGradient id=\"g\"><stop offset=\"0\" stop-color=\"red\"/><stop offset=\"1\" stop-color=\"red\"/></linearGradient>"
            + "<filter id=\"f\"><feFlood flood-color=\"red\"/></filter><marker id=\"k\" markerWidth=\"20\" markerHeight=\"20\"><rect width=\"20\" height=\"20\" fill=\"red\"/></marker></svg>");
        _temp.File("red.css", ".r, rect { fill: red !important; }");
        _temp.File("red.txt", "red");
    }

    /// <summary>A listener that answers every address with the red picture, or with the red style sheet.</summary>
    private CountingServer RedServer()
    {
        WriteRedFiles();
        byte[] red = File.ReadAllBytes(Path.Combine(_temp.Path, "red.png"));
        return new CountingServer { Respond = line => line.Contains(".css", StringComparison.Ordinal) ? Http.Ok(Encoding.UTF8.GetBytes(".r, rect { fill: red !important; }")) : Http.Ok(red) };
    }

    private string FolderAddress => new Uri(_temp.Path).AbsoluteUri.TrimEnd('/');

    private string Filled(string body, CountingServer server) => Head + Blue + string.Format(System.Globalization.CultureInfo.InvariantCulture, body, server.Authority, FolderAddress, _temp.Path,
        Path.GetRelativePath(Environment.CurrentDirectory, _temp.Path).Replace('\\', '/')) + "</svg>";

    [AvaloniaFact]
    public async Task With_neither_the_cleaning_nor_its_settings_the_library_fetches_and_reads_so_the_cases_below_can_fail()
    {
        using var server = RedServer();
        string web = Head + Blue + "<image x=\"20\" width=\"20\" height=\"20\" href=\"http://" + server.Authority + "/red.png\"/></svg>";
        string file = Head + Blue + "<image x=\"20\" width=\"20\" height=\"20\" href=\"" + FolderAddress + "/red.png\"/></svg>";

        Assert.True(await Task.Run(() => Fetching(() => Direct(web, cleaned: false))).WaitAsync(Limit) is { Red: > 0 }, "the picture of the listener is drawn");
        Assert.True(server.Connections > 0);
        Assert.True(await Task.Run(() => Fetching(() => Direct(file, cleaned: false))).WaitAsync(Limit) is { Red: > 0 }, "the picture of the folder is drawn");
    }

    [AvaloniaTheory]
    [MemberData(nameof(Outside))]
    public async Task Either_the_cleaning_or_the_settings_of_the_library_alone_keeps_the_drawing_inside_the_document(string what, string body)
    {
        using var server = RedServer();
        string text = Filled(body, server);

        var cleaned = await Task.Run(() => Fetching(() => Direct(text, cleaned: true))).WaitAsync(Limit); // the library may fetch whatever the cleaning lets through
        Assert.True(cleaned is { Red: 0, Blue: > 0 }, $"{what}, cleaned and free to fetch: {cleaned}");

        var written = await Task.Run(() => Direct(text, cleaned: false)).WaitAsync(Limit); // the library gets the text as it was written and only its settings hold
        Assert.True(written is null or { Red: 0 }, $"{what}, not cleaned: {written}");

        await Task.Delay(300); // a fetch that was started would have reached the listener by now
        Assert.Equal(0, server.Connections);
    }

    [AvaloniaTheory]
    [MemberData(nameof(Hidden))]
    public async Task What_the_library_would_draw_from_a_hidden_reference_is_not_drawn(string what, string body)
    {
        string text = Head + Blue + body + "</svg>";

        Assert.True(await Task.Run(() => Direct(text, cleaned: false)).WaitAsync(Limit) is { Red: > 0 }, what + ": the library alone draws it, so the case tests something");
        var cleaned = await Task.Run(() => Fetching(() => Direct(text, cleaned: true))).WaitAsync(Limit);
        Assert.True(cleaned is { Red: 0, Blue: > 0 }, $"{what}: {cleaned}");

        var view = await Open("hidden.svg", text);
        Assert.True(view.Problem is null, $"{what}: {view.Problem}");
        Assert.Equal(0, RedPixels(view));
    }

    [AvaloniaFact]
    public async Task An_embedded_picture_is_drawn_by_its_bytes_and_a_packed_document_inside_one_is_not()
    {
        string png;
        using (var bitmap = new SkiaSharp.SKBitmap(4, 4))
        {
            bitmap.Erase(SkiaSharp.SKColors.Blue);
            using var data = bitmap.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);
            png = Convert.ToBase64String(data.ToArray());
        }
        var named = await Task.Run(() => Direct(Head + "<image width=\"20\" height=\"20\" href=\"data:image/svg+xml;charset=utf-8;base64," + png + "\"/></svg>", cleaned: true)).WaitAsync(Limit);
        Assert.True(named is { Blue: > 0 }, "a PNG named as SVG is drawn as the PNG it is");

        using var packed = new MemoryStream();
        using (var gzip = new System.IO.Compression.GZipStream(packed, System.IO.Compression.CompressionLevel.Optimal, leaveOpen: true))
            gzip.Write(Encoding.UTF8.GetBytes("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"20\" height=\"20\"><rect width=\"20\" height=\"20\" fill=\"red\"/></svg>"));
        string text = Head + Blue + "<image x=\"20\" width=\"20\" height=\"20\" href=\"data:image/png;base64," + Convert.ToBase64String(packed.ToArray()) + "\"/></svg>";
        Assert.True(await Task.Run(() => Direct(text, cleaned: false)).WaitAsync(Limit) is { Red: > 0 }, "the library alone unpacks and draws it");
        Assert.True(await Task.Run(() => Direct(text, cleaned: true)).WaitAsync(Limit) is { Red: 0, Blue: > 0 });
    }

    [AvaloniaTheory]
    [MemberData(nameof(Outside))]
    public async Task Drawing_connects_nowhere_and_reads_no_other_file(string what, string body)
    {
        using var server = RedServer();
        string text = Filled(body, server);

        var side = await Open("outside.svg", text);
        Assert.True(side.Problem is null, $"{what}: {side.Problem}");
        Assert.True(BluePixels(side) > 0, what + ": the shapes of the document are drawn");
        Assert.Equal(0, RedPixels(side));

        Assert.True(_w.SetViewMode(_w.Active!.Doc, ViewMode.Read));
        var full = await Drawn();
        full.ZoomBy(2);
        await Until(() => full.RenderTask.IsCompleted, "the picture at the new zoom");
        Assert.True(BluePixels(full) > 0);
        Assert.Equal(0, RedPixels(full));

        await Task.Delay(300); // a fetch that was started would have reached the listener by now
        Assert.Equal(0, server.Connections);
        Assert.Empty(_dialogs.Asked);
    }

    [AvaloniaFact]
    public async Task A_document_type_reads_no_file_and_no_address_and_entities_that_multiply_show_the_message()
    {
        WriteRedFiles();
        using var server = new CountingServer { Respond = _ => Http.Ok(Encoding.UTF8.GetBytes("<!ENTITY colour \"red\">")) };
        string folder = new Uri(_temp.Path).AbsoluteUri.TrimEnd('/');
        string external = "<?xml version=\"1.0\"?>\n<!DOCTYPE svg PUBLIC \"-//W3C//DTD SVG 1.1//EN\" \"http://" + server.Authority + "/svg11.dtd\" [\n"
            + "<!ENTITY file SYSTEM \"" + folder + "/red.txt\">\n<!ENTITY web SYSTEM \"http://" + server.Authority + "/red.txt\">\n<!ENTITY own \"#0000ff\">\n]>\n"
            + Head + "<rect width=\"20\" height=\"20\" fill=\"&own;\"/><text x=\"22\" y=\"12\" fill=\"red\">&file;&web;</text></svg>";

        var view = await Open("entities.svg", external);
        Assert.Null(view.Problem);
        Assert.True(BluePixels(view) > 0, "the entity of the document itself is used");
        Assert.Equal(0, RedPixels(view));
        Assert.True(await Task.Run(() => Fetching(() => Direct(external, cleaned: true))).WaitAsync(Limit) is { Red: 0, Blue: > 0 }, "cleaned, with the library free to fetch");
        Assert.True(await Task.Run(() => Direct(external, cleaned: false)).WaitAsync(Limit) is null or { Red: 0 }, "not cleaned, with the settings of the library alone");

        var parameter = await Open("parameter.svg", "<!DOCTYPE svg [<!ENTITY % ext SYSTEM \"http://" + server.Authority + "/ext.dtd\"> %ext;]>" + Head + "<rect width=\"20\" height=\"20\" fill=\"&colour;\"/></svg>");
        Assert.NotNull(parameter.Problem);
        var attribute = await Open("attribute.svg", "<!DOCTYPE svg [<!ENTITY file SYSTEM \"" + folder + "/red.txt\">]>" + Head + "<rect width=\"20\" height=\"20\" fill=\"&file;\"/></svg>");
        Assert.NotNull(attribute.Problem); // XML allows no outside entity in an attribute

        var laughs = new StringBuilder("<!DOCTYPE svg [<!ENTITY a0 \"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa\">");
        for (int i = 1; i <= 12; i++) laughs.Append($"<!ENTITY a{i} \"&a{i - 1};&a{i - 1};&a{i - 1};&a{i - 1};&a{i - 1};&a{i - 1};&a{i - 1};&a{i - 1};\">");
        laughs.Append("]>").Append(Head).Append("<text>&a12;</text></svg>");
        long before = GC.GetTotalMemory(false);
        var bomb = await Open("laughs.svg", laughs.ToString());
        Assert.NotNull(bomb.Problem);
        Assert.NotNull(_w.Active!.Editor);
        Assert.True(GC.GetTotalMemory(false) - before < 256L << 20, "the entities were not expanded");

        await Task.Delay(300);
        Assert.Equal(0, server.Connections);
    }

    [AvaloniaFact]
    public async Task Embedded_pictures_and_references_inside_the_document_are_drawn()
    {
        string png;
        using (var bitmap = new SkiaSharp.SKBitmap(4, 4))
        {
            bitmap.Erase(SkiaSharp.SKColors.Blue);
            using var data = bitmap.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);
            png = Convert.ToBase64String(data.ToArray());
        }

        var embedded = await Open("embedded.svg", Head + "<image width=\"20\" height=\"20\" href=\"data:image/png;base64," + png + "\"/></svg>");
        Assert.Null(embedded.Problem);
        Assert.True(BluePixels(embedded) > 0, "the embedded picture is drawn");

        var referenced = await Open("referenced.svg", Head + "<defs><linearGradient id=\"g\"><stop offset=\"0\" stop-color=\"#0000ff\"/><stop offset=\"1\" stop-color=\"#0000ff\"/></linearGradient>"
            + "<rect id=\"r\" width=\"10\" height=\"10\" fill=\"url(#g)\"/></defs><use href=\"#r\"/><use xlink:href=\"#r\" x=\"20\"/></svg>");
        Assert.Null(referenced.Problem);
        Assert.True(BluePixels(referenced) >= 150, "both uses of the shape are drawn with the gradient of the document");
    }

    // ---- cost ----

    [AvaloniaFact]
    public async Task A_huge_size_a_picture_that_multiplies_itself_and_deep_nesting_show_a_message_and_make_no_pixels()
    {
        long before = GC.GetTotalMemory(true);

        var huge = await Open("huge.svg", "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"1000000\" height=\"1000000\"><rect width=\"10\" height=\"10\"/></svg>");
        Assert.Equal(Loc.Get(K.SvgTooManyPixels, ("width", 1000000L), ("height", 1000000L), ("limit", PluginLimits.PreviewImageMaxPixels / 1_000_000), ("side", SvgDrawing.MaxSide)), huge.Problem);
        Assert.Null(huge.Surface.Source);

        // few pixels, and one side longer than any bitmap takes
        var thin = await Open("thin.svg", "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"0.01\" height=\"4e9\"><rect width=\"0.01\" height=\"10\"/></svg>");
        Assert.Equal(Loc.Get(K.SvgTooManyPixels, ("width", 1L), ("height", 4000000000L), ("limit", PluginLimits.PreviewImageMaxPixels / 1_000_000), ("side", SvgDrawing.MaxSide)), thin.Problem);
        Assert.Null(thin.Surface.Source);
        using (var narrow = SvgDrawing.Read("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"0.01\" height=\"30000\"><rect width=\"0.01\" height=\"10\"/></svg>")!)
        {
            Assert.True(narrow.Fits);
            foreach (double scale in new[] { 0.001, 1, 64 })
            {
                var size = narrow.PixelsAt(scale);
                Assert.True(size is { Width: >= 1, Height: >= 1 } && size.Height <= SvgDrawing.MaxSide && (long)size.Width * size.Height <= PluginLimits.PreviewImageMaxPixels, $"{scale}: {size}");
            }
            narrow.Rasterize(64).Dispose();
        }

        var box = await Open("box.svg", "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 1e9 1e9\" width=\"1e9\" height=\"1e9\"><rect width=\"10\" height=\"10\"/></svg>");
        Assert.NotNull(box.Problem);
        Assert.Null(box.Surface.Source);

        var bomb = new StringBuilder(Head + "<rect id=\"u0\" width=\"1\" height=\"1\"/>");
        for (int i = 1; i <= 40; i++) bomb.Append($"<g id=\"u{i}\"><use href=\"#u{i - 1}\"/><use href=\"#u{i - 1}\"/></g>");
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var multiplied = await Open("bomb.svg", bomb.Append("<use href=\"#u40\"/></svg>").ToString());
        Assert.Equal(Loc.Get(K.SvgTooComplex), multiplied.Problem);

        var self = await Open("self.svg", Head + "<g id=\"a\"><use href=\"#b\"/></g><g id=\"b\"><use href=\"#a\"/></g><pattern id=\"p\"><rect width=\"1\" height=\"1\" fill=\"url(#p)\"/></pattern><rect width=\"9\" height=\"9\" fill=\"url(#p)\"/></svg>");
        Assert.Equal(Loc.Get(K.SvgTooComplex), self.Problem);

        var deep = await Open("deep.svg", Head + string.Concat(Enumerable.Repeat("<g>", 50_000)) + Blue + string.Concat(Enumerable.Repeat("</g>", 50_000)) + "</svg>");
        Assert.Equal(Loc.Get(K.SvgTooComplex), deep.Problem);
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(20), $"refusing took {watch.Elapsed}");

        Assert.True(GC.GetTotalMemory(true) - before < 256L << 20, "no giant bitmap was made");
        Assert.All(_w.Tabs, t => Assert.NotNull(t.Editor)); // the code of every one of them stays reachable
    }

    [AvaloniaFact]
    public async Task Markers_and_patterns_that_multiply_show_the_message_and_a_flood_of_comments_is_drawn_in_time()
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        string points = string.Join(' ', Enumerable.Range(0, 100).Select(i => $"{i % 20},{i / 20 % 20}"));

        // measured in the library alone: 31 s
        var markers = new StringBuilder(Head);
        for (int k = 1; k <= 3; k++) markers.Append($"<marker id=\"m{k}\" markerWidth=\"2\" markerHeight=\"2\"><polyline points=\"{points}\" fill=\"none\" stroke=\"#0000ff\"{(k > 1 ? $" marker-mid=\"url(#m{k - 1})\"" : "")}/></marker>");
        var marked = await Open("markers.svg", markers.Append($"<polyline points=\"{points}\" fill=\"none\" stroke=\"#0000ff\" marker-mid=\"url(#m3)\"/></svg>").ToString());
        Assert.Equal(Loc.Get(K.SvgTooComplex), marked.Problem);

        // measured in the library alone: over 90 s; the fill comes down from the group
        var patterns = new StringBuilder(Head + "<pattern id=\"p0\" width=\"2\" height=\"2\" patternUnits=\"userSpaceOnUse\"><rect width=\"1\" height=\"1\" fill=\"#0000ff\"/></pattern>");
        for (int k = 1; k <= 4; k++)
            patterns.Append($"<pattern id=\"p{k}\" width=\"2\" height=\"2\" patternUnits=\"userSpaceOnUse\"><g fill=\"url(#p{k - 1})\">{string.Concat(Enumerable.Repeat("<rect width=\"1\" height=\"1\"/>", 30))}</g></pattern>");
        var tiled = await Open("patterns.svg", patterns.Append("<rect width=\"20\" height=\"20\" fill=\"url(#p4)\"/></svg>").ToString());
        Assert.Equal(Loc.Get(K.SvgTooComplex), tiled.Problem);

        // measured before the fix: 32 s of cleaning
        var flood = await Open("comments.svg", Head + "<style>" + string.Concat(Enumerable.Repeat("/**/", 200_000)) + "rect { stroke: #0000ff }</style>" + Blue + "</svg>");
        Assert.Null(flood.Problem);
        Assert.True(BluePixels(flood) > 0);

        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(20), $"took {watch.Elapsed}");
    }

    [AvaloniaFact]
    public async Task In_editing_the_screen_reader_hears_the_picture_and_the_message_when_it_cannot_be_drawn()
    {
        var view = await Open("said.svg", Head + Blue + "</svg>");
        var tab = _w.Active!;
        Assert.Equal(ViewMode.Edit, tab.Doc.Mode);
        Assert.Contains("40 × 20 px", _w.AnnouncedText);

        tab.Editor!.Document.Text = "<html/>";
        await Until(() => view.Problem is not null, "the message of a text that is not SVG");
        Assert.Equal(Loc.Get(K.SvgNotSvg), _w.AnnouncedText);

        tab.Editor.Document.Text = Head + Blue + "</svg>";
        await Until(() => view.Problem is null && view.RenderTask.IsCompleted, "the picture to come back");
        Assert.Contains("40 × 20 px", _w.AnnouncedText);
    }

    [AvaloniaFact]
    public async Task One_picture_is_drawn_at_a_time_and_a_tab_closed_while_it_waits_draws_nothing()
    {
        ImageView closed, waiting;
        Assert.True(await ImageView.Gate.WaitAsync(Limit), "the turn is free"); // from here another drawing has the turn
        try
        {
            var gone = _w.OpenFile(_temp.File("gone.svg", Head + Blue + "</svg>"), null);
            closed = PictureOf(gone);
            var kept = _w.OpenFile(_temp.File("kept.svg", Head + Blue + "</svg>"), null);
            waiting = PictureOf(kept);
            for (int i = 0; i < 30; i++)
            {
                Dispatcher.UIThread.RunJobs();
                await Task.Delay(10);
            }
            Assert.True(closed.Loading && waiting.Loading, "nothing is drawn until the turn comes");

            _w.CloseTab(gone);
            kept.Editor!.Document.Text = (Head + Blue + "</svg>").Replace("#0000ff", "#ff0000");
        }
        finally
        {
            ImageView.Gate.Release();
        }

        await Until(() => closed.RenderTask.IsCompleted, "the closed view to give up its turn");
        Assert.Null(closed.Surface.Source);
        Assert.Null(closed.Info);
        Assert.Same(waiting, await Drawn());
        Assert.True(RedPixels(waiting) > 0 && BluePixels(waiting) == 0, "the text is read when the turn comes, so the text that was replaced is never drawn");
        Assert.Equal(1, ImageView.Gate.CurrentCount);
    }

    /// <summary>The UI thread of a view that is gone: nothing sent to it runs any more.</summary>
    private sealed class Gone : SynchronizationContext
    {
        public override void Post(SendOrPostCallback d, object? state)
        {
        }
    }

    [AvaloniaFact]
    public async Task A_drawing_whose_view_never_comes_back_for_it_and_a_drawing_that_fails_leave_the_turn_to_the_next_document()
    {
        var first = _w.OpenFile(_temp.File("first.svg", Head + Blue + "</svg>"), null);
        await Drawn();

        // the dispatcher of a view can go before its drawing ends (the program closes, a test ends): what the view meant to do after the drawing never runs
        var here = SynchronizationContext.Current;
        ImageView lost;
        SynchronizationContext.SetSynchronizationContext(new Gone());
        try { lost = new ImageView(first.Doc, vector: true); }
        finally { SynchronizationContext.SetSynchronizationContext(here); }

        var failed = await Open("failed.svg", "<svg");
        Assert.NotNull(failed.Problem);
        var closed = PictureOf(_w.OpenFile(_temp.File("closed.svg", Head + Blue + "</svg>"), null));
        _w.CloseTab(_w.Active!);
        var next = await Open("next.svg", Head + Blue + "</svg>");
        Assert.Null(next.Problem);
        Assert.True(BluePixels(next) > 0);

        await Until(() => closed.RenderTask.IsCompleted, "the closed view to end");
        Assert.False(lost.RenderTask.IsCompleted, "the lost view never came back");
        Assert.Equal(1, ImageView.Gate.CurrentCount);
        lost.Dispose();
    }

    [AvaloniaFact]
    public async Task A_zoom_past_the_pixel_limit_is_drawn_smaller_and_stretched()
    {
        var view = await Open("wide.svg", "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"4000\" height=\"3000\"><rect width=\"4000\" height=\"3000\" fill=\"#0000ff\"/></svg>");
        Assert.True(_w.SetViewMode(_w.Active!.Doc, ViewMode.Read));
        view = await Drawn();
        Assert.Null(view.Problem);
        view.ActualSize();
        for (int i = 0; i < 12; i++) view.ZoomBy(1);
        await Until(() => view.RenderTask.IsCompleted, "the picture at the largest zoom");

        var (width, height, _) = Pixels(view);
        Assert.True((long)width * height <= PluginLimits.PreviewImageMaxPixels, $"{width} × {height}");
        Assert.True(view.Paper.Width > width, "the view stretches what was drawn");
    }

    [AvaloniaFact]
    public async Task Closing_the_tab_while_the_picture_is_drawn_leaves_nothing_behind()
    {
        var text = new StringBuilder(Head);
        for (int i = 0; i < 12_000; i++) text.Append("<rect x=\"1\" y=\"1\" width=\"3\" height=\"3\" fill=\"#0000ff\"/>");
        var tab = _w.OpenFile(_temp.File("slow.svg", text.Append("</svg>").ToString()), null);
        var view = PictureOf(tab);
        Assert.False(view.RenderTask.IsCompleted);

        _w.CloseTab(tab);
        await Until(() => view.RenderTask.IsCompleted, "the drawing to end");
        Dispatcher.UIThread.RunJobs();
        Assert.Null(view.Surface.Source);
        Assert.Null(view.Info);
    }
}
