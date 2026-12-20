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
}
