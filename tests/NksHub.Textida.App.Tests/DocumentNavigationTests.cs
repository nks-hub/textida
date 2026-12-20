using Avalonia;
using Avalonia.Controls;
using Avalonia.Automation;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Text;

namespace NksHub.Textida.App.Tests;

[Collection("LocState")]
public sealed class DocumentNavigationTests : IDisposable
{
    private readonly TempDir temporary = new();
    private readonly App app;
    private readonly MainWindow window;

    public DocumentNavigationTests()
    {
        app = TestApp.Prepare(temporary, new ScriptedDialogs());
        window = app.CreateWindow(null);
        window.Width = 1200;
        window.Height = 800;
        window.Show();
        window.UpdateLayout();
    }

    public void Dispose()
    {
        TestApp.Cleanup(app);
        Loc.SetLanguage(Loc.DefaultLanguage);
        temporary.Dispose();
    }

    [AvaloniaFact]
    public void The_mode_picker_moves_with_the_active_document_and_compacts_in_a_narrow_group()
    {
        var first = window.OpenFile(temporary.File("guide.md", "# One"), null);
        var second = window.OpenFile(temporary.File("values.json", "{}"), null);
        window.UpdateLayout();
        var row = window.ActiveGroup.Row;
        Assert.Same(second.ModeBar, row.Modes);
        Assert.False(row.Modes!.IsCompact);
        window.SelectTab(first);
        Assert.Same(first.ModeBar, row.Modes);
        var split = window.SplitView()!;
        Assert.Same(split.ModeBar, split.Group!.Row.Modes);
        Assert.NotSame(first.ModeBar, split.ModeBar);
        Assert.True(window.SetViewMode(first.Doc, ViewMode.Text));
        Assert.All(first.Doc.Views, v => Assert.Same(v.ModeBar, v.Group!.Row.Modes));
        row.Measure(new Size(190, 40));
        Assert.True(row.Modes!.IsCompact);
        row.Measure(new Size(1100, 40));
        Assert.False(row.Modes.IsCompact);
        Assert.Same(second, window.SelectTab(second));
        Assert.Same(second.ModeBar, row.Modes);
    }

    [AvaloniaFact]
    public void The_mode_picker_never_leaves_a_button_outside_the_group()
    {
        var tab = window.OpenFile(temporary.File("a.md", "# One"), null);
        window.UpdateLayout();
        var row = window.ActiveGroup.Row;
        var bar = tab.ModeBar!;
        bool expanded = false;
        foreach (int width in new[] { 105, 240, 300, 360, 420, 480, 540, 620, 900 })
        {
            row.Measure(new Size(width, 40));
            row.Arrange(new Rect(0, 0, width, 40));
            if (bar.IsCompact)
            {
                Assert.InRange(bar.Bounds.Width, 32, width);
                bar.FocusCurrent();
                Assert.True(bar.IsKeyboardFocusWithin);
                continue;
            }
            expanded = true;
            var last = bar.Buttons.Last();
            Assert.InRange(last.TranslatePoint(new Point(last.Bounds.Width, 0), row)!.Value.X, 1, width);
        }
        Assert.True(expanded);
    }

    [AvaloniaFact]
    public async Task The_tab_list_reaches_clipped_documents_and_disappears_when_every_header_fits()
    {
        window.Width = 560;
        var first = window.OpenFile(temporary.File("document-one.txt"), null);
        var row = window.ActiveGroup.Row;
        var menuButton = row.Children.OfType<Button>().Single(b => b.Classes.Contains("taboverflow"));
        window.UpdateLayout();
        Assert.False(menuButton.IsVisible);
        for (int i = 0; i < 6; i++) window.OpenFile(temporary.File($"long-document-{i}.txt"), null);
        await Until(() => menuButton.IsEffectivelyVisible && menuButton.Bounds.Width > 0);
        var menu = row.ShowTabList();
        var entry = menu.Items.OfType<MenuItem>().Single(m => m.Header?.ToString() == first.AccessibleTitle);
        entry.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        menu.Hide();
        await Until(() => window.Active == first);
        var strip = window.ActiveGroup.Strip;
        var header = Assert.IsType<Avalonia.Controls.Primitives.TabStripItem>(strip.SelectedItem);
        await Until(() => header.TranslatePoint(default, row) is { X: >= 0 } point &&
            point.X + header.Bounds.Width <= menuButton.Bounds.X + 1);
        Assert.True(await window.CloseOthersAsync(first));
        await Until(() => !menuButton.IsVisible);
    }

    [AvaloniaFact]
    public async Task Markdown_reflows_as_panels_open_and_restores_the_configured_map()
    {
        var doc = window.OpenFile(temporary.File("narrow.md", "# Heading\n\nBody"), null).Doc;
        if (doc.Mode != ViewMode.Edit) Assert.True(window.SetViewMode(doc, ViewMode.Edit));
        var tab = window.Active!;
        var source = tab.Surface!;
        var page = Assert.IsType<Border>(tab.SidePreview!.Parent);
        var map = tab.Minimap!;
        window.Width = 670;
        await Until(() => page.Bounds.Top > 100 && page.Bounds.Width > 500 && map.Bounds.Width == 0);
        Assert.True(source.Bounds.Width > 500);
        Assert.True(page.Bounds.Top >= source.Bounds.Bottom);
        window.Width = 960;
        await Until(() => page.Bounds.Left > 350 && page.Bounds.Top < 50 && source.Bounds.Width > 350);
        Assert.Equal(0, map.Bounds.Width);
        window.Width = 1400;
        await Until(() => map.Bounds.Width > 0 && source.Bounds.Width > 430);
        Assert.Same(tab, window.Active);
    }

    [AvaloniaFact]
    public async Task A_click_previews_and_space_moves_the_preview_until_enter_keeps_it()
    {
        var dir = Directory.CreateDirectory(Path.Combine(temporary.Path, "folder"));
        var first = temporary.File(Path.Combine("folder", "a.txt"), "a");
        var second = temporary.File(Path.Combine("folder", "b.txt"), "b");
        Assert.True(await window.ShowFolderAsync(dir.FullName));
        var list = window.FileList;
        await Until(() => list.ContainerFromIndex(0) is { Bounds.Height: > 0 });
        var item = list.ContainerFromIndex(0)!;
        var point = item.TranslatePoint(new Point(item.Bounds.Width / 2, item.Bounds.Height / 2), window)!.Value;
        window.MouseMove(point);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(first, window.Active?.Path);
        Assert.True(window.Active!.IsPreview);
        Assert.True(list.IsKeyboardFocusWithin);
        TestApp.Press(window, Key.Down);
        TestApp.Press(window, Key.Space);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(second, window.Active?.Path);
        Assert.True(window.Active!.IsPreview);
        Assert.DoesNotContain(window.Tabs, tab => tab.Path == first);
        TestApp.Press(window, Key.Enter);
        Assert.False(window.Active!.IsPreview);
        window.PreviewLocalFile(first);
        Assert.Contains(window.Tabs, tab => tab.Path == second);
    }

    [AvaloniaFact]
    public void The_next_preview_replaces_only_an_unmodified_temporary_tab()
    {
        var a = temporary.File("one.txt", "a");
        var b = temporary.File("two.txt", "b");
        var c = temporary.File("three.txt", "c");
        window.PreviewLocalFile(a);
        Assert.True(window.Active!.IsPreview);
        window.PreviewLocalFile(b);
        Assert.DoesNotContain(window.Tabs, tab => tab.Path == a);
        var second = window.Active!;
        second.Surface!.Document.Insert(0, "edit");
        Assert.False(second.IsPreview);
        window.PreviewLocalFile(c);
        Assert.Contains(second, window.Tabs);
        Assert.True(window.Active!.IsPreview);
        Assert.False(window.OpenFile(c, null).IsPreview);
        window.PreviewLocalFile(a);
        Assert.Equal(3, window.Tabs.Count(tab => tab.Path is not null));
    }

    [AvaloniaFact]
    public async Task Pins_keep_their_order_and_duplicate_names_use_the_shortest_unique_parent()
    {
        foreach (var dir in new[] { "one", "two" })
            Directory.CreateDirectory(Path.Combine(temporary.Path, dir, "common"));
        var a = window.OpenFile(temporary.File(Path.Combine("one", "common", "note.txt")), null);
        var b = window.OpenFile(temporary.File(Path.Combine("two", "common", "note.txt")), null);
        Assert.Equal(Path.Combine("one", "common"), a.FolderHint);
        Assert.Equal(Path.Combine("two", "common"), b.FolderHint);
        window.PreviewLocalFile(temporary.File("keep.txt"));
        var pin = window.Active!;
        window.TogglePin(pin);
        Assert.False(pin.IsPreview);
        Assert.Same(pin, window.ActiveGroup.Tabs[0]);
        Assert.True(window.CaptureSession().AllTabs.First().Pinned);
        Assert.True(await window.CloseOthersAsync(a));
        Assert.Contains(pin, window.Tabs);
        Assert.Null(a.FolderHint);
        window.TogglePin(pin);
        Assert.True(await window.CloseOthersAsync(a));
        Assert.Same(a, Assert.Single(window.Tabs));
    }

    [AvaloniaFact]
    public async Task The_status_path_opens_the_neighbour_in_the_current_group()
    {
        var current = temporary.File("current.txt", "a");
        string neighbour = temporary.File("next.txt", "b");
        window.OpenFile(current, null);
        window.UpdateLayout();
        var folder = window.GetVisualDescendants().OfType<Button>().Single(b =>
            b.Classes.Contains("statusitem") && AutomationProperties.GetName(b)?.EndsWith(" · " + temporary.Path, StringComparison.Ordinal) == true);
        Assert.True(folder.IsEffectivelyVisible);
        folder.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await Until(() => window.IsPaletteOpen);
        var row = Assert.Single(window.ChoiceRows, candidate => candidate.Title == "next.txt");
        window.ClosePalette();
        row.Run();
        Assert.Equal(neighbour, window.Active!.Path);
        Assert.Equal(2, window.ActiveGroup.Tabs.Count(t => t.Path is not null));
    }

    [AvaloniaFact]
    public async Task Filtering_a_folder_reaches_files_beyond_the_first_page_and_keeps_the_query()
    {
        var dir = Directory.CreateDirectory(Path.Combine(temporary.Path, "many"));
        for (int i = 0; i < 251; i++) File.WriteAllText(Path.Combine(dir.FullName, $"item{i:000}.txt"), "data");
        window.OpenFile(temporary.File("current.txt", "a"), null);
        await window.ShowNeighboursAsync(dir.FullName);
        window.SetPaletteQuery("item");
        Assert.DoesNotContain(window.QuickResults, row => row.Title == "item250.txt");
        var more = window.QuickResults.Last();
        window.ClosePalette();
        more.Run();
        Assert.Equal("item", window.PaletteInput.Text);
        Assert.Equal("item250.txt", Assert.Single(window.QuickResults).Title);
        window.SetPaletteQuery("item010");
        Assert.Equal("item010.txt", Assert.Single(window.QuickResults).Title);
        window.SetPaletteQuery("item250");
        Dispatcher.UIThread.RunJobs();
        TestApp.Press(window, Key.Enter);
        Assert.Equal(Path.Combine(dir.FullName, "item250.txt"), window.Active?.Path);
    }

    [AvaloniaFact]
    public void The_status_file_switches_from_symbols_to_files_when_hex_has_no_outline()
    {
        var path = temporary.File("code.cs", "class Demo {}");
        var tab = window.OpenFile(path, null);
        void ClickFile()
        {
            window.UpdateLayout();
            var file = window.GetVisualDescendants().OfType<Button>().Single(b =>
                b.Classes.Contains("statusitem") && AutomationProperties.GetName(b)?.EndsWith(" · " + path, StringComparison.Ordinal) == true);
            file.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(window.IsPaletteOpen);
        }
        ClickFile();
        Assert.Equal("@", window.PaletteInput.Text);
        window.ClosePalette();
        Assert.True(window.SetViewMode(tab.Doc, ViewMode.Hex));
        Dispatcher.UIThread.RunJobs();
        ClickFile();
        Assert.Equal("", window.PaletteInput.Text);
    }

    [AvaloniaTheory]
    [InlineData("main.cs", "class Demo\n{\n    void Run()\n    {\n", "Run", 3)]
    [InlineData("notes.md", "# Notes\n\n## Second\n\n", "Second", 3)]
    public async Task Scrolling_keeps_the_current_heading_or_method_and_clicking_jumps_to_it(string name, string start, string title, int line)
    {
        var text = start + string.Concat(Enumerable.Repeat("        // line\n", 120)) + "    }\n}\n";
        var tab = window.OpenFile(temporary.File(name, text), null);
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        MarkdownPreview.ScrollEditorTo(tab.Surface!, 44);
        Button? Header() => tab.Root.Children.OfType<Button>().SingleOrDefault(b => b.Classes.Contains("sectionheader") && b.IsVisible);
        await Until(() => Header() is not null);
        var button = Header()!;
        Assert.Contains(title, AutomationProperties.GetName(button));
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await Until(() => tab.Surface!.CaretLineColumn().Line == line
            && Math.Abs(MainWindow.TopLine(tab.Surface) - (line - 1)) < .5 && Header() is null);
        MarkdownPreview.ScrollEditorTo(tab.Surface!, 0);
        await Until(() => MainWindow.TopLine(tab.Surface!) < .5 && Header() is null);
    }

    private async Task Until(Func<bool> done)
    {
        var deadline = Environment.TickCount64 + 30000;
        while (!done())
        {
            Assert.True(Environment.TickCount64 < deadline, "Navigation did not settle");
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(15);
        }
    }
}
