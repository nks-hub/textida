using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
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
}
