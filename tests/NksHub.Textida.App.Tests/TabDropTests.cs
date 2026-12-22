using System.Diagnostics;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Threading;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Text;

namespace NksHub.Textida.App.Tests;

/// <summary>A tab dropped into another window takes its document along: the unsaved text, the save and the plugin commands work there.</summary>
[Collection("LocState")]
public class TabDropTests : IDisposable
{
    private readonly TempDir _temp = new();
    private readonly App _app;
    private readonly MainWindow _w, _second;

    public TabDropTests()
    {
        _app = TestApp.Prepare(_temp);
        _w = Window();
        _second = Window();
    }

    public void Dispose()
    {
        TestApp.Cleanup(_app);
        Loc.SetLanguage(Loc.DefaultLanguage);
        _temp.Dispose();
    }

    private MainWindow Window()
    {
        var window = _app.CreateWindow(null);
        window.Width = 1000;
        window.Height = 700;
        return window;
    }

    private static void Settle()
    {
        for (int i = 0; i < 20; i++) Dispatcher.UIThread.RunJobs();
    }

    private static async Task<T> Pump<T>(Task<T> task)
    {
        var sw = Stopwatch.StartNew();
        while (!task.IsCompleted)
        {
            Assert.True(sw.ElapsedMilliseconds < 30_000, "The call did not end.");
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(10);
        }
        return await task;
    }

    private static void Drop(DocTab tab, MainWindow window)
    {
        window.UpdateLayout();
        Settle();
        var target = window.Groups[0];
        var point = target.TranslatePoint(new Point(target.Bounds.Width / 2, 200), window)!.Value;
        var transfer = new DataTransfer();
        transfer.Add(DataTransferItem.Create(TabGroup.TabFormat, tab));
        window.DragDrop(point, RawDragEventType.DragEnter, transfer, DragDropEffects.Move);
        window.DragDrop(point, RawDragEventType.DragOver, transfer, DragDropEffects.Move);
        window.DragDrop(point, RawDragEventType.Drop, transfer, DragDropEffects.Move);
        Settle();
    }

    [AvaloniaFact]
    public void The_document_of_a_dropped_tab_belongs_to_the_window_it_was_dropped_into()
    {
        _second.OpenFile(_temp.File("other.txt", "other\n"), null);
        _w.OpenFile(_temp.File("one.txt", "one\n"), null);
        var tab = _w.OpenFile(_temp.File("two.txt", "two\n"), null);

        Drop(tab, _second);

        Assert.DoesNotContain(tab.Doc, _w.Documents);
        Assert.Contains(tab.Doc, _second.Documents);
        Assert.Same(tab.Doc, _second.Active!.Doc);
        Assert.Single(_w.Tabs);
    }

    [AvaloniaFact]
    public async Task Text_typed_into_a_dropped_tab_is_saved_after_its_first_window_closed()
    {
        _w.OpenFile(_temp.File("other.txt", "other\n"), null);
        string path = _temp.File("two.txt", "two\n");
        var tab = _second.OpenFile(path, null); // the only tab of its window

        Drop(tab, _w);
        _second.Close();
        Settle();
        var moved = _w.Active!;
        Assert.Equal(path, moved.Path);
        moved.Editor!.Document.Insert(0, "typed ");
        Settle();

        Assert.True(moved.Doc.Doc.IsModified);
        Assert.True(await Pump(_w.SaveAsync(moved)));
        Assert.Equal("typed two\n", File.ReadAllText(path));
    }

    [AvaloniaFact]
    public void A_file_that_is_already_open_in_the_other_window_stays_where_it_is()
    {
        string path = _temp.File("same.txt", "text\n");
        _second.OpenFile(path, null);
        var tab = _w.OpenFile(path, null);
        tab.Editor!.Document.Insert(0, "unsaved ");

        Drop(tab, _second);

        Assert.Same(tab, Assert.Single(_w.Tabs));
        Assert.Equal("unsaved text\n", tab.Editor.Document.Text);
        Assert.Single(_second.Tabs);
        Assert.Equal(Loc.Get(K.StatusMoveToWindowRefused, ("title", tab.Title)), _second.StatusMessageText);
    }

    [AvaloniaFact]
    public async Task A_command_after_the_drop_uses_the_selection_of_the_new_window()
    {
        const string css = "a { color: #ff0000; }\nb { color: #0000ff; }\n";
        _second.OpenFile(_temp.File("other.txt", "other\n"), null);
        var left = _w.OpenFile(_temp.File("a.css", css), null);
        left.Editor!.Select(css.IndexOf("#ff0000", StringComparison.Ordinal), 7);
        Settle();
        var right = _w.SplitView()!;

        Drop(right, _second);
        var moved = _second.Active!;
        Assert.Same(left.Doc, moved.Doc);
        Assert.Same(moved, Assert.Single(moved.Doc.Views));
        moved.Editor!.Select(css.IndexOf("#0000ff", StringComparison.Ordinal), 7);
        Assert.True(await Pump(_app.Plugins.RunColorAsync(_second, moved, "rgb")));
        Settle();

        Assert.StartsWith("a { color: #ff0000; }\nb { color: rgb(", moved.Editor.Document.Text);
    }
}
