using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Startup;
using NksHub.Textida.App.Text;
using NksHub.Textida.AvaloniaEditAdapter;
using NksHub.Textida.Core.Documents;
using NksHub.Textida.Core.Files;
using NksHub.Textida.Workbench.Commands;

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

    /// <summary>What another running Textida is told when it asks for the file: read only while a document of this one holds its lock.</summary>
    private LockState LockSeenByAnotherInstance(string path)
    {
        using var asked = new FileLocks(Path.Combine(_app.ProfileDirectory, "locks"), "other").Acquire(path);
        return asked.State;
    }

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
        tab.Editor.SetSelections([new Sel(2, 6)]);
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
        Assert.Equal(new Sel(2, 6), moved.Editor!.GetSelections()[0]); // the selection, anchor first
        Assert.Equal(6, moved.Editor.TextArea.Caret.Offset);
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

    [AvaloniaFact]
    public async Task A_folder_of_the_file_panel_is_not_offered_and_does_not_open_in_a_new_window()
    {
        string folder = Path.Combine(_temp.Path, "tree"), sub = Path.Combine(folder, "sub");
        Directory.CreateDirectory(sub);
        string file = Path.Combine(folder, "t.txt");
        File.WriteAllText(file, "tree");
        Assert.True(await _w.ShowFolderAsync(folder));
        var menu = _w.FileList.ContextMenu!;
        var item = menu.Items.OfType<MenuItem>().Single(m => (string)m.Header! == OpenLabel);

        _w.SelectFilePath(sub);
        Assert.NotNull(_w.SelectedFileRow);
        _w.FileList.RaiseEvent(new Avalonia.Input.ContextRequestedEventArgs()); // the way a right click or the menu key asks for it
        Assert.False(item.IsVisible);
        menu.Close();
        Assert.Equal(CommandOutcome.NotHandled, _w.OpenSelectedFileInNewWindow());
        Dispatcher.UIThread.RunJobs();
        Assert.Same(_w, Assert.Single(_app.Windows));
        Assert.Equal(folder, _w.FileRootFolder); // the folder shown here stays the root

        _w.SelectFilePath(file);
        _w.FileList.RaiseEvent(new Avalonia.Input.ContextRequestedEventArgs()); // the way a right click or the menu key asks for it
        Assert.True(item.IsVisible);
        menu.Close();
    }

    // ---- the request for a new window with several files ----

    [AvaloniaFact]
    public void A_file_that_stays_for_its_unsaved_changes_does_not_take_the_other_files_of_the_request_with_it()
    {
        var a = Open("a.txt", "text");
        a.Editor!.Document.Insert(0, "unsaved ");
        string b = _temp.File("b.txt", "other");

        var request = _app.OpenRequestAsync(new IpcRequest { NewWindow = true, Files = [new IpcFile { Path = a.Path! }, new IpcFile { Path = b }] });
        Dispatcher.UIThread.RunJobs();

        Assert.True(request.IsCompletedSuccessfully);
        Assert.Equal(2, _app.Windows.Count);
        Assert.Same(a, Assert.Single(_w.Tabs));
        Assert.Equal("unsaved text", Text(a));
        Assert.Equal(b, Assert.Single(_app.Windows[1].Tabs).Path);
        Assert.Same(_app.Windows[1], _app.ActiveWindow);
        Assert.Equal(Loc.Get(K.StatusNewWindowUnsaved, ("title", "a.txt")), _w.StatusMessageText);
    }

    [AvaloniaFact]
    public async Task What_cannot_be_opened_is_said_in_the_window_that_asked()
    {
        var second = _app.NewWindow(_w); // the active window now, and not the one that asks
        string missing = Path.Combine(_temp.Path, "missing.txt");

        await _app.OpenInNewWindowAsync(missing, _w);

        Assert.Equal(2, _app.Windows.Count);
        Assert.Contains(missing, _w.StatusMessageText);
        Assert.DoesNotContain(missing, second.StatusMessageText);
    }

    // ---- what a move leaves behind and takes along ----

    [AvaloniaFact]
    public async Task After_the_old_window_closes_the_moved_document_keeps_its_lock_its_journal_record_and_its_unsaved_text()
    {
        Open("keep.txt");
        string path = _temp.File("a.txt", "one\n");
        var tab = _w.OpenFile(path, null);
        tab.Editor!.Document.Insert(0, "unsaved ");
        var od = tab.Doc;
        var journal = od.JournalId;
        var held = od.Lock;
        Assert.NotNull(journal);
        Assert.Equal(LockState.Writable, held!.State);
        Assert.Equal(LockState.ReadOnlyOtherInstance, LockSeenByAnotherInstance(path));

        var moved = _w.MoveToNewWindow(tab)!;
        var other = _app.Windows[1];
        _w.Close();
        await WaitFor(() => _app.Windows.Count == 1);

        Assert.Same(other, Assert.Single(_app.Windows));
        Assert.Same(od, Assert.Single(other.Documents));
        Assert.Same(held, od.Lock);
        Assert.Equal(LockState.ReadOnlyOtherInstance, LockSeenByAnotherInstance(path)); // still held
        Assert.Equal(journal, od.JournalId);
        Assert.Equal(journal, _app.Journal.Session.IdOf(od.Doc));
        Assert.False(od.Closed.Task.IsCompleted);
        Assert.Equal("unsaved one\n", Text(moved));
        Assert.True(od.Doc.IsModified);
        moved.Editor!.Document.Insert(0, "still "); // and it is still edited as one document
        Assert.Equal("still unsaved one\n", Text(moved));
        Assert.Equal("one\n", File.ReadAllText(path));

        // the record of the journal holds the text, not only the id: after a restart the tab comes back with it
        _app.SaveSession();
        _app.Journal.Flush();
        _app = TestApp.Restart(_temp, _app, _dialogs);
        var recovered = Assert.Single(_app.Journal.Recovery.Documents, d => string.Equals(d.Path, path, MainWindow.PathComparison));
        Assert.Equal(journal, recovered.DocId);
        var again = _app.CreateWindow(null);
        again.RestoreFrom(_app.Journal);
        var restored = again.Tabs.Single(t => string.Equals(t.Path, path, MainWindow.PathComparison));
        Assert.Equal("still unsaved one\n", Text(restored));
        Assert.True(restored.Doc.Doc.IsModified);
        Assert.Equal("one\n", File.ReadAllText(path));
    }

    [AvaloniaFact]
    public async Task A_save_in_the_new_window_writes_the_file_once_and_closing_that_window_gives_the_lock_back()
    {
        Open("keep.txt");
        string path = _temp.File("a.txt", "one\n");
        var tab = _w.OpenFile(path, null);
        tab.Editor!.Document.Insert(0, "saved ");
        var od = tab.Doc;
        var moved = _w.MoveToNewWindow(tab)!;
        var other = _app.Windows[1];
        int saves = 0;
        od.Doc.Saved += (_, _) => saves++;

        Assert.True(await other.SaveAsync(moved));

        Assert.Equal(1, saves);
        Assert.Equal("saved one\n", File.ReadAllText(path));
        Assert.False(od.Doc.IsModified);
        Assert.False(od.HasUnsavedWork);
        Assert.Equal(TabGroup.HeaderStateOf(moved), moved.HeaderState);
        Assert.Equal(LockState.ReadOnlyOtherInstance, LockSeenByAnotherInstance(path));

        other.Close();
        await WaitFor(() => _app.Windows.Count == 1);
        Assert.True(od.Closed.Task.IsCompleted);
        Assert.Equal(LockState.Writable, LockSeenByAnotherInstance(path));
    }

    [AvaloniaFact]
    public void Back_and_the_last_edits_of_the_old_window_do_not_bring_the_moved_file_back_as_a_second_document()
    {
        var keep = Open("keep.txt", "k\n");
        string path = _temp.File("a.txt", "one\ntwo\n");
        var tab = _w.OpenFile(path, null);
        tab.Editor!.Document.Insert(0, "unsaved ");
        Assert.NotNull(_w.JumpToFile(keep.Path!, 1)); // leaves a place in a.txt to come back to
        Assert.Equal(1, _w.Jumps.BackCount);
        Assert.Contains(_w.EditLocations.Places, p => ReferenceEquals(p.Document, tab.Doc.Doc));

        Assert.NotNull(_w.MoveToNewWindow(tab));

        Assert.Equal(0, _w.Jumps.BackCount);
        Assert.Empty(_w.EditLocations.Places);
        _w.JumpBack();
        Assert.Equal(Loc.Get(K.NavNoBack), _w.StatusMessageText);
        Assert.Equal([keep.Doc], _w.Documents);
        Assert.Same(tab.Doc, Assert.Single(_app.Windows[1].Documents));
    }

    [AvaloniaFact]
    public void The_closed_views_of_the_old_window_no_longer_hear_the_edits_of_the_moved_document()
    {
        Open("keep.txt");
        var tab = _w.OpenFile(_temp.File("a.txt", "one\ntwo\nthree\n"), null);
        var dead = tab.Editor!;
        dead.Document.Insert(0, "x");
        var marked = dead.EditedLines.ToList();
        Assert.NotEmpty(marked);

        var moved = _w.MoveToNewWindow(tab)!;
        moved.Editor!.Document.Insert(moved.Editor.Document.TextLength, "four\n");

        Assert.Equal(marked, dead.EditedLines); // the surface that was closed is not told
        Assert.NotEmpty(moved.Editor.EditedLines);
    }

    [AvaloniaFact]
    public void The_bar_of_a_file_changed_on_disk_goes_along_with_the_move()
    {
        Open("keep.txt");
        string path = _temp.File("a.txt", "mine");
        var tab = _w.OpenFile(path, null);
        File.WriteAllText(path, "theirs");
        tab.Doc.Doc.CheckExternalChange();
        Dispatcher.UIThread.RunJobs();
        string message = Assert.IsType<InfoBar>(tab.Bar).Message;
        Assert.Equal(Loc.Get(K.BarChanged, ("title", "a.txt")), message);

        var moved = _w.MoveToNewWindow(tab)!;

        var bar = Assert.IsType<InfoBar>(moved.Bar);
        Assert.Equal(message, bar.Message);
        Assert.Equal("mine", Text(moved));
        bar.Buttons.Single(b => (string?)b.Content == Loc.Get(K.BarReload)).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
        Assert.Equal("theirs", Text(moved)); // the bar works in the new window
        Assert.Null(moved.Bar);
    }

    // ---- the other kinds of view ----

    [AvaloniaFact]
    public void A_hex_document_moves_with_its_changed_bytes_and_its_selection()
    {
        Open("keep.txt");
        string path = _temp.Bytes("data.bin", [0, 1, 2, 3, 4, 5, 6, 7]);
        var tab = _w.OpenHex(path, null);
        var od = tab.Doc;
        Assert.NotNull(tab.Hex);
        od.Doc.Replace(new ByteRange(1, 2), new byte[] { 0x41 });
        tab.Hex!.Select(2, 5);

        var moved = _w.MoveToNewWindow(tab)!;

        Assert.Same(od, moved.Doc);
        Assert.NotNull(moved.Hex);
        Assert.Equal([od], _app.Windows[1].Documents);
        Assert.DoesNotContain(od, _w.Documents);
        Assert.Equal((2L, 5L), (moved.Hex!.Editor.Anchor, moved.Hex.Editor.Caret));
        Assert.Equal(new byte[] { 0, 0x41, 2, 3, 4, 5, 6, 7 }, od.Doc.ReadBytes(new ByteRange(0, od.Doc.ByteLength)));
        Assert.True(od.Doc.IsModified);
        Assert.Equal(new byte[] { 0, 1, 2, 3, 4, 5, 6, 7 }, File.ReadAllBytes(path));
        _app.Windows[1].Undo();
        Assert.Equal(new byte[] { 0, 1, 2, 3, 4, 5, 6, 7 }, od.Doc.ReadBytes(new ByteRange(0, od.Doc.ByteLength)));
    }

    [AvaloniaFact]
    public void A_large_document_moves_in_the_paged_view_with_its_unsaved_text_and_its_caret()
    {
        _app.Workbench.Set("files.largeFileThreshold", System.Text.Json.Nodes.JsonValue.Create(1));
        Open("keep.txt");
        var lines = new System.Text.StringBuilder();
        for (int i = 1; i <= 150_000; i++) lines.Append("line ").Append(i).Append('\n');
        string path = _temp.Bytes("huge.log", System.Text.Encoding.ASCII.GetBytes(lines.ToString()));
        var tab = _w.OpenFile(path, null);
        var od = tab.Doc;
        Assert.True(od.IsLarge);
        tab.Paged!.GoToOffset(7);
        Assert.True(tab.Paged.InsertText("NEW "));
        long caret = tab.Paged.CaretOffset;
        long length = od.Doc.ByteLength;
        var written = File.GetLastWriteTimeUtc(path);

        var moved = _w.MoveToNewWindow(tab)!;

        Assert.Same(od, moved.Doc);
        Assert.NotNull(moved.Paged);
        Assert.True(od.IsLarge);
        Assert.Equal([od], _app.Windows[1].Documents);
        Assert.Equal(caret, moved.Paged!.CaretOffset);
        Assert.Equal(length, od.Doc.ByteLength);
        Assert.Equal("line 1\nNEW line 2\n", System.Text.Encoding.ASCII.GetString(od.Doc.ReadBytes(new ByteRange(0, 18))));
        Assert.True(od.Doc.IsModified);
        Assert.Equal(written, File.GetLastWriteTimeUtc(path));
        Assert.True(moved.Paged.InsertText("x")); // the view of the new window edits it
        _app.Windows[1].Undo();
        _app.Windows[1].Undo();
        Assert.Equal("line 1\nline 2\n", System.Text.Encoding.ASCII.GetString(od.Doc.ReadBytes(new ByteRange(0, 14))));
    }
}
