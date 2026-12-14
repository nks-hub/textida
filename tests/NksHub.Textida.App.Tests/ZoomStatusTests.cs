using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Text;

namespace NksHub.Textida.App.Tests;

/// <summary>Text zoom (P3.6.1): Ctrl+0 and the Zoom submenu go back to the original size, and the status bar shows the zoom in percent and offers levels.</summary>
[Collection("LocState")]
public class ZoomStatusTests : IDisposable
{
    private readonly TempDir _temp = new();
    private readonly App _app;
    private readonly MainWindow _w;

    public ZoomStatusTests()
    {
        _app = TestApp.Prepare(_temp);
        _w = _app.CreateWindow(null, look: TestApp.WindowsLook);
    }

    public void Dispose()
    {
        TestApp.Cleanup(_app);
        Loc.SetLanguage(Loc.DefaultLanguage);
        _temp.Dispose();
    }

    private double FontSize => _app.Workbench.Settings.GetNumber("editor.fontSize");

    [AvaloniaFact]
    public void Ctrl_wheel_zooms_the_status_bar_shows_the_percent_and_Ctrl_0_goes_back_to_100()
    {
        var tab = _w.NewDocument();
        tab.Editor!.Document.Text = "text\n";
        Assert.Equal(14, FontSize);
        Assert.True(_w.ZoomItem.IsVisible);
        Assert.Equal("100 %", _w.ZoomItem.Content);
        Assert.Equal("Přiblížení textu 100 %", AutomationProperties.GetName(_w.ZoomItem));

        Settle(); // the new tab has no place in the window before its first layout
        var inside = tab.Editor.TranslatePoint(new Point(100, 50), _w)!.Value;
        _w.MouseWheel(inside, new Vector(0, 1), TestApp.Mod);
        _w.MouseWheel(inside, new Vector(0, 1), TestApp.Mod);
        Assert.Equal(16, FontSize);
        Assert.Equal("114 %", _w.ZoomItem.Content); // 16 of 14
        Assert.Contains("114 %", _w.StatusRightText);

        _w.KeyPress(Key.D0, TestApp.Mod, PhysicalKey.Digit0, "0");
        Assert.Equal(14, FontSize);
        Assert.Equal("100 %", _w.ZoomItem.Content);
        Assert.Equal(14, tab.Editor.FontSize);
    }

    [AvaloniaFact]
    public void The_zoom_submenu_holds_reset_zoom()
    {
        var view = _w.MenuModel.Single(g => g.Label == "Zobrazit");
        var zoom = Assert.Single(view.Items.OfType<MenuGroup>(), g => g.Label == "Lupa");
        var reset = Assert.Single(zoom.Items.OfType<MenuCommand>(), c => c.CommandId == "nks.view.zoomReset");
        Assert.Equal(new KeyGesture(Key.D0, Shortcuts.Primary), reset.Gesture);

        _w.NewDocument();
        _w.Zoom(3);
        reset.Run();
        Assert.Equal(14, FontSize);
    }

    [AvaloniaFact]
    public void A_click_on_the_percent_offers_levels_and_reset()
    {
        _w.NewDocument();
        _w.Zoom(1);
        var flyout = _w.ShowZoomMenu();
        var items = flyout.Items.OfType<MenuItem>().ToList();
        Assert.Equal("Původní velikost (100 %)", items[0].Header);
        // the levels read as the zoom the whole font size gives: 75 % of 14 is 10.5, so 11, which is 79 %
        Assert.Equal(["50 %", "79 %", "93 %", "100 %", "107 %", "129 %", "150 %", "200 %"], items.Skip(1).Select(i => (string)i.Header!));
        Assert.True(items.Single(i => (string)i.Header! == "107 %").IsChecked); // 15 of 14 is the current zoom

        items.Single(i => (string)i.Header! == "150 %").RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Assert.Equal(21, FontSize);
        Assert.Equal("150 %", _w.ZoomItem.Content);

        _w.ShowZoomMenu().Items.OfType<MenuItem>().First().RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Assert.Equal(14, FontSize);
        Assert.Equal(SettingSourceOf("editor.fontSize"), NksHub.Textida.Workbench.Settings.SettingSource.Default); // back to the default, not a copy of it
    }

    [AvaloniaFact]
    public void The_percent_is_translated()
    {
        _w.NewDocument();
        _app.SetLanguage("en");
        Assert.Equal("100%", _w.ZoomItem.Content);
        Assert.Equal("Original Size (100%)", _w.ShowZoomMenu().Items.OfType<MenuItem>().First().Header);
    }

    // ---- the page of a Markdown file ----

    private void Settle()
    {
        for (int i = 0; i < 6; i++)
        {
            Dispatcher.UIThread.RunJobs();
            _w.UpdateLayout();
        }
    }

    private async Task<(DocTab Tab, MarkdownPreview Page)> OpenPage(string text, string mode)
    {
        (_w.Width, _w.Height) = (1400, 900);
        _app.Workbench.Set("markdown.defaultMode", mode);
        var tab = _w.OpenFile(_temp.File("page.md", text), null);
        var page = (tab.Custom as MarkdownPreview ?? tab.SidePreview)!;
        await page.RenderTask;
        Settle();
        return (tab, page);
    }

    private static Rect Shown(Visual control, Visual on) =>
        new(control.TranslatePoint(default, on)!.Value, control.TranslatePoint(new Point(control.Bounds.Width, control.Bounds.Height), on)!.Value);

    [AvaloniaFact]
    public async Task Ctrl_wheel_zooms_the_text_and_the_pictures_of_a_Markdown_page()
    {
        File.WriteAllBytes(Path.Combine(_temp.Path, "wide.png"), Pictures.Png(1600, 400));
        var (_, page) = await OpenPage("Words above.\n\n![wide](wide.png)\n\nWords below.\n", "read");
        Image? Picture() => page.GetVisualDescendants().OfType<Image>().FirstOrDefault();
        for (int i = 0; i < 200 && Picture() is null; i++)
        {
            await Task.Delay(20);
            Settle();
        }
        Assert.Equal(1600, Assert.IsType<Bitmap>(Picture()!.Source).PixelSize.Width); // the pixels a zoomed page shows
        Assert.Equal(new Size(800, 200), Shown(Picture()!, page).Size);
        Assert.Equal(16, page.Reader!.BaseFontSize);
        Assert.Equal("100 %", _w.ZoomItem.Content);
        Assert.Contains("100 %", _w.StatusRightText);

        var inside = page.TranslatePoint(new Point(200, 60), _w)!.Value;
        _w.MouseWheel(inside, new Vector(0, 1), TestApp.Mod);
        _w.MouseWheel(inside, new Vector(0, 1), TestApp.Mod);
        Settle();
        Assert.Equal(16, FontSize);
        Assert.Equal(16 * 16 / 14.0, page.Reader.BaseFontSize, 3);
        Assert.Contains("114 %", _w.StatusRightText);
        var picture = Shown(Picture()!, page.Reader);
        Assert.Equal(800 * 16 / 14.0, picture.Width, 1);
        Assert.Equal(200 * 16 / 14.0, picture.Height, 1);
        Assert.True(page.Reader.BlockBounds(2).Top >= picture.Bottom, "the picture does not cover the text below it");

        _w.KeyPress(Key.D0, TestApp.Mod, PhysicalKey.Digit0, "0");
        Settle();
        Assert.Equal(16, page.Reader.BaseFontSize);
        Assert.Equal(new Size(800, 200), Shown(Picture()!, page).Size);
    }

    [AvaloniaFact]
    public async Task Zooming_a_long_Markdown_page_keeps_the_line_at_its_top()
    {
        var (_, page) = await OpenPage(string.Concat(Enumerable.Range(0, 400).Select(i => i % 10 == 0 ? $"## Part {i}\n\n" : $"Paragraph {i} " + string.Concat(Enumerable.Repeat("with more words ", i % 7 * 8)) + "\n\n")), "read");
        page.ScrollToLine(500);
        Settle();
        Assert.Equal(500, page.TopLine, 0.5);
        var inside = page.TranslatePoint(new Point(200, 60), _w)!.Value;
        foreach (int step in Enumerable.Repeat(1, 10).Concat(Enumerable.Repeat(-1, 14)))
        {
            _w.MouseWheel(inside, new Vector(0, step), TestApp.Mod);
            Settle();
            Assert.Equal(500, page.TopLine, 1.0);
        }
        Assert.Equal(10, FontSize);
    }

    [AvaloniaFact]
    public async Task Ctrl_wheel_over_the_page_beside_the_editor_zooms_both()
    {
        var (tab, page) = await OpenPage("# Title\n\nWords.\n", "edit");
        _w.MouseWheel(page.TranslatePoint(new Point(60, 60), _w)!.Value, new Vector(0, 1), TestApp.Mod);
        Settle();
        Assert.Equal(15, tab.Editor!.FontSize);
        Assert.Equal(16 * 15 / 14.0, page.Reader!.BaseFontSize, 3);
    }

    private NksHub.Textida.Workbench.Settings.SettingSource SettingSourceOf(string key) => _app.Workbench.Settings.Resolve(key)!.Source;
}
