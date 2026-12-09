using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Startup;
using NksHub.Textida.App.Text;

namespace NksHub.Textida.App.Tests;

/// <summary>P1.4.9: a file opens in a new window from the tab menu, the file panel and a new-window request, and a tab moves to a new window as the same document.</summary>
[Collection("LocState")]
public class OtherWindowTests : IDisposable
{
    private readonly TempDir _temp = new();
    private readonly ScriptedDialogs _dialogs = new();
    private App _app;
    private readonly MainWindow _w;

    public OtherWindowTests()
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

    private const string OpenLabel = "Otevřít v novém okně";
    private const string MoveLabel = "Přesunout do nového okna";

    private static string Text(DocTab t) => t.Editor!.Document.Text;

    private DocTab Open(string name, string content = "x") => _w.OpenFile(_temp.File(name, content), null);

    private static List<MenuItem> TabMenu(DocTab tab)
    {
        var item = tab.Group!.Strip.Items.OfType<TabStripItem>().ElementAt(tab.Group.Tabs.ToList().IndexOf(tab));
        return [.. item.ContextMenu!.Items.OfType<MenuItem>()];
    }

    private static IEnumerable<string> Labels(DocTab tab) => TabMenu(tab).Select(m => (string)m.Header!);

    private static void Click(IEnumerable<MenuItem> menu, string label) => menu.Single(m => (string)m.Header! == label).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));

    private static async Task WaitFor(Func<bool> condition, int milliseconds = 10_000)
    {
        var sw = Stopwatch.StartNew();
        while (!condition())
        {
            Assert.True(sw.ElapsedMilliseconds < milliseconds, "timed out waiting for the UI");
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(20);
        }
    }

    // ---- move ----

    [AvaloniaFact]
    public void A_moved_tab_is_the_same_document_with_its_unsaved_text_caret_and_undo_and_nothing_is_written()
    {
        var keep = Open("keep.txt");
        string path = _temp.File("a.txt", "one\ntwo\n");
        var tab = _w.OpenFile(path, null);
        tab.Editor!.Document.Insert(0, "new ");
        tab.Editor.TextArea.Caret.Offset = 6;
        var od = tab.Doc;
        var journal = od.JournalId;
        var written = File.GetLastWriteTimeUtc(path);
        Assert.NotNull(journal);

        Click(TabMenu(tab), MoveLabel);

        Assert.Equal(2, _app.Windows.Count);
        var other = _app.Windows[1];
        var moved = Assert.Single(other.Tabs);
        Assert.Same(od, moved.Doc);
        Assert.Same(moved, other.Active);
        Assert.Equal([od], other.Documents);
        Assert.Equal([keep], _w.Tabs);
        Assert.Equal([keep.Doc], _w.Documents);
        Assert.Same(keep, _w.Active);
        Assert.Equal("new one\ntwo\n", Text(moved));
        Assert.True(od.HasUnsavedWork);
        Assert.Equal(6, moved.Editor!.TextArea.Caret.Offset);
        Assert.Equal(journal, od.JournalId);
        Assert.False(od.Closed.Task.IsCompleted);
        Assert.Equal("one\ntwo\n", File.ReadAllText(path));
        Assert.Equal(written, File.GetLastWriteTimeUtc(path));

        // the new window listens to the document now: its undo runs there and the tab header follows
        other.Undo();
        Assert.Equal("one\ntwo\n", Text(moved));
        Assert.False(od.HasUnsavedWork);
        Assert.Equal(TabGroup.HeaderStateOf(moved), moved.HeaderState);
    }

    [AvaloniaFact]
    public void The_unsaved_text_of_a_moved_tab_stays_in_the_journal_under_the_same_record()
    {
        Open("keep.txt");
        string path = _temp.File("a.txt", "one\n");
        var tab = _w.OpenFile(path, null);
        tab.Editor!.Document.Insert(0, "unsaved ");
        var journal = tab.Doc.JournalId;

        Assert.NotNull(_w.MoveToNewWindow(tab));
        _app.SaveSession();
        _app.Journal.Flush();
        _app = TestApp.Restart(_temp, _app, _dialogs);

        var recovered = Assert.Single(_app.Journal.Recovery.Documents, d => string.Equals(d.Path, path, MainWindow.PathComparison));
        Assert.Equal(journal, recovered.DocId);
    }

    [AvaloniaFact]
    public void An_untitled_document_with_two_views_moves_as_one_document_with_one_view()
    {
        var keep = Open("keep.txt");
        var draft = _w.NewDocument();
        draft.Editor!.Document.Text = "draft";
        string title = draft.Title;
        Assert.NotNull(_w.SplitView());
        Assert.Equal(2, _w.Groups.Count);
        Assert.Equal(2, draft.Doc.Views.Count);

        var moved = _w.MoveToNewWindow(draft);

        Assert.NotNull(moved);
        Assert.Equal([keep], _w.Tabs);
        Assert.Single(_w.Groups);
        Assert.Same(moved, Assert.Single(draft.Doc.Views));
        Assert.Same(moved, Assert.Single(_app.Windows[1].Tabs));
        Assert.Null(moved.Path);
        Assert.Equal(title, moved.Title);
        Assert.Equal("draft", Text(moved));
        Assert.True(moved.Doc.HasUnsavedWork);
    }

    [AvaloniaFact]
    public void A_document_that_has_to_stay_is_not_offered_and_a_refused_move_changes_nothing()
    {
        var a = Open("a.txt");
        Assert.DoesNotContain(MoveLabel, Labels(a)); // the only document of the window
        Assert.Null(_w.MoveToNewWindow(a));
        Assert.Equal(Loc.Get(K.StatusMoveToWindowRefused, ("title", "a.txt")), _w.StatusMessageText);
        Assert.Single(_app.Windows);
        Assert.Same(a, Assert.Single(_w.Tabs));

        var b = Open("b.txt");
        Assert.Contains(MoveLabel, Labels(b));
        b.Doc.SaveInFlight = true;
        Assert.False(_w.CanMoveToNewWindow(b));
        b.Doc.SaveInFlight = false;

        var compare = _w.CompareWithFile(b, a.Path!)!;
        Assert.False(_w.CanMoveToNewWindow(compare)); // a comparison has no document of its own
        Assert.False(_w.CanMoveToNewWindow(b)); // the comparison reads it
        Assert.True(_w.CanMoveToNewWindow(a));
        Assert.DoesNotContain(MoveLabel, Labels(compare));
        Assert.DoesNotContain(OpenLabel, Labels(compare));
        Assert.Single(_app.Windows);
    }

    // ---- open ----

    [AvaloniaFact]
    public void Open_in_new_window_shows_an_unmodified_file_in_a_second_window_and_the_tab_stays()
    {
        var a = Open("a.txt", "text");

        Click(TabMenu(a), OpenLabel);

        Assert.Equal(2, _app.Windows.Count);
        Assert.Same(a, Assert.Single(_w.Tabs));
        var copy = Assert.Single(_app.Windows[1].Tabs);
        Assert.Equal(a.Path, copy.Path);
        Assert.NotSame(a.Doc, copy.Doc);
        Assert.Equal("text", Text(copy));
    }

    [AvaloniaFact]
    public void A_file_with_unsaved_changes_is_not_offered_and_a_new_window_request_leaves_it_where_it_is()
    {
        var a = Open("a.txt", "text");
        a.Editor!.Document.Insert(0, "unsaved ");
        Assert.DoesNotContain(OpenLabel, Labels(a));

        var request = _app.OpenRequestAsync(new IpcRequest { NewWindow = true, Files = [new IpcFile { Path = a.Path! }] });
        Dispatcher.UIThread.RunJobs();

        Assert.True(request.IsCompletedSuccessfully);
        Assert.Same(_w, Assert.Single(_app.Windows)); // the window made for the file is gone again
        Assert.Same(a, Assert.Single(_w.Tabs));
        Assert.Equal("unsaved text", Text(a));
        Assert.Equal(Loc.Get(K.StatusNewWindowUnsaved, ("title", "a.txt")), _w.StatusMessageText);
    }

    [AvaloniaFact]
    public void A_new_window_request_for_a_file_that_cannot_be_read_leaves_no_empty_window()
    {
        var request = _app.OpenRequestAsync(new IpcRequest { NewWindow = true, Files = [new IpcFile { Path = Path.Combine(_temp.Path, "missing.txt") }] });
        Dispatcher.UIThread.RunJobs();

        Assert.True(request.IsFaulted);
        Assert.IsAssignableFrom<IOException>(request.Exception!.InnerException);
        Assert.Same(_w, Assert.Single(_app.Windows));
    }

    [AvaloniaFact]
    public async Task The_file_panel_menu_opens_the_selected_file_in_a_new_window()
    {
        string folder = Path.Combine(_temp.Path, "tree");
        Directory.CreateDirectory(folder);
        string file = Path.Combine(folder, "t.txt");
        File.WriteAllText(file, "tree");
        Assert.True(await _w.ShowFolderAsync(folder));
        _w.SelectFilePath(file);

        Click(_w.FileList.ContextMenu!.Items.OfType<MenuItem>(), OpenLabel);

        await WaitFor(() => _app.Windows.Count == 2 && _app.Windows[1].Tabs.Any());
        Assert.Equal(file, _app.Windows[1].Tabs.Single().Path);
        Assert.Empty(_w.Tabs);
    }
}
