using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Text;
using NksHub.Textida.AvaloniaEditAdapter;
using NksHub.Textida.Core.Documents;
using NksHub.Textida.Core.Journal;
using NksHub.Textida.Workbench.Commands;

namespace NksHub.Textida.App.Shell;

internal sealed partial class MainWindow
{
    public static StringComparison PathComparison => OperatingSystem.IsLinux() ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

    private long LargeFileBytes => _app.Workbench.Settings.GetInt("files.largeFileThreshold") << 20;

    // ---- opening ----

    public DocTab NewDocument()
    {
        var od = OpenDocument.New(Options.NewDocumentCodec);
        Adopt(od);
        return AddView(od, _activeGroup);
    }

    /// <summary>Opens a file in this window or activates its tab. Throws <see cref="IOException"/> with a localised message when it cannot be read.</summary>
    public DocTab OpenFile(string path, int? line) => OpenFileCore(path, line, openHex: false);

    private DocTab OpenFileCore(string path, int? line, bool openHex)
    {
        path = Path.GetFullPath(path);
        var tab = Tabs.FirstOrDefault(t => string.Equals(t.Path ?? t.Doc.AssemblyPath, path, PathComparison));
        _app.Recent.Add(path);
        if (tab is null && OpenAssembly(path, openHex) is { } assembly) return assembly;
        if (tab is null)
        {
            long t = Core.TypingTrace.Begin();
            var first = FirstMode(path, out bool picture);
            if (line is not null && first == ViewMode.Read) first = ViewMode.Text; // a line to go to is a line of the source
            var od = OpenDocument.Open(path, LargeFileBytes, first is ViewMode.Hex or ViewMode.Image ? first : ViewMode.Text);
            od.IsImageFile = picture;
            if (first is ViewMode.Read or ViewMode.Edit)
            {
                if (CanShow(od, first)) od.ChooseMode(first);
                else SetStatusMessage(Loc.Get(K.ViewModeUnavailable, ("limit", PluginLimits.PreviewLiveMaxChars)));
            }
            else if (IsDataMode(first) && CanShow(od, first)) od.ChooseMode(first);
            Core.TypingTrace.End("open.document", t);
            t = Core.TypingTrace.Begin();
            Adopt(od);
            Core.TypingTrace.End("open.adopt", t);
            t = Core.TypingTrace.Begin();
            tab = AddView(od, _activeGroup);
            Core.TypingTrace.End("open.addView", t);
            t = Core.TypingTrace.Begin();
            tab = OfferHex(tab);
            Core.TypingTrace.End("open.offerHex", t);
        }
        else { KeepTab(tab); SelectTab(tab); }
        if (line is { } l)
        {
            if (tab.Doc.Mode == ViewMode.Read && SetViewMode(tab.Doc, ViewMode.Text)) tab = Active is { } shown && shown.Doc == tab.Doc ? shown : tab.Doc.Views[0];
            tab.GoToLine(l);
        }
        FocusView(tab);
        return tab;
    }

    /// <summary>Wraps documents the journal brought back and shows them in the groups the saved session names.</summary>
    internal DocTab AddRecovered(OpenDocument od, TabGroup group)
    {
        Adopt(od);
        return AddView(od, group);
    }

    /// <summary>The setting <c>advanced.undoLimit</c>: the most undo steps a document keeps; 0 keeps all.</summary>
    private int UndoLimit => (int)Math.Clamp(_app.Workbench.Settings.GetInt("advanced.undoLimit"), 0, int.MaxValue);

    /// <summary>Makes the document one of this window. A document that <paramref name="moved"/> here from another window keeps the lock and the indentation it came with.</summary>
    private void Adopt(OpenDocument od, bool moved = false)
    {
        _docs.Add(od);
        od.Doc.UndoLimit = UndoLimit;
        od.Changed += () => OnDocChanged(od);
        od.Changed += () => ScheduleSpelling(od);
        od.Replaced += () => OnDocReplaced(od);
        od.ExternalChangeDetected += change => OnExternalChange(od, change);
        od.LanguageChanged += () => OnLanguageChangedForModes(od);
        od.HistoryProblem += ReportHistory;
        long t = Core.TypingTrace.Begin();
        if (!moved) AcquireLock(od);
        Core.TypingTrace.End("open.adopt.lock", t);
        t = Core.TypingTrace.Begin();
        if (od.Path is { } localPath) od.RemoteCopy ??= _app.Remote.Copies.FindByLocalPath(localPath);
        Core.TypingTrace.End("open.adopt.remoteCopy", t);
        t = Core.TypingTrace.Begin();
        _app.Journal.Track(od);
        Core.TypingTrace.End("open.adopt.journal", t);
        t = Core.TypingTrace.Begin();
        od.EnsureWatching();
        Core.TypingTrace.End("open.adopt.watching", t);
        t = Core.TypingTrace.Begin();
        AttachReview(od);
        Core.TypingTrace.End("open.adopt.review", t);
        t = Core.TypingTrace.Begin();
        TrackEdits(od);
        if (!moved) DetectIndentation(od);
        ConfigureAutosave(od);
        TrackLogHeat(od);
        Core.TypingTrace.End("open.adopt.rest", t);
    }

    /// <summary>With <c>editor.detectIndentation</c> on, the indentation of a file wins over the configured one for that file.</summary>
    private void DetectIndentation(OpenDocument od)
    {
        if (od.TextBackend is not { } text || od.Path is null || !_app.Workbench.Settings.GetBool("editor.detectIndentation")) return;
        int length = Math.Min(text.TextDocument.TextLength, 64 * 1024);
        od.IndentOverride = IndentDetector.Detect(text.TextDocument.GetText(0, length), EditorOptions.From(_app.Workbench.Settings, od.Language.Id).Indent);
    }

    /// <summary>With <c>files.autoSave</c> on, a named document is written to its own file now and then; off by default, and never the journal's job.</summary>
    private void ConfigureAutosave(OpenDocument od)
    {
        bool on = _app.Workbench.Settings.GetString("files.autoSave") == "afterDelay" && od.Path is not null && !od.IsLarge && !od.LockedReadOnly;
        if (!on)
        {
            od.Autosave?.Dispose();
            od.Autosave = null;
            return;
        }
        var interval = OpenDocument.AutosaveInterval > TimeSpan.Zero ? OpenDocument.AutosaveInterval : TimeSpan.FromSeconds(_app.Workbench.Settings.GetInt("advanced.autosaveIntervalSeconds"));
        od.Autosave ??= new AutosaveService(od.Doc, new AutosaveOptions { Enabled = true, Interval = interval },_app.Backups, a => Dispatcher.UIThread.Post(a))
        {
            Pipeline = () => AutosaveWithActionsAsync(od),
        };
    }

    private DocTab AddView(OpenDocument od, TabGroup group, int? index = null, bool pinned = false)
    {
        var tab = od.Mode switch
        {
            ViewMode.Image => new DocTab(od, OptionsFor(od), new ImageView(od)),
            ViewMode.Read => new DocTab(od, OptionsFor(od), OffersSvgModes(od) ? new ImageView(od, vector: true) : new MarkdownPreview(this, od)),
            _ => new DocTab(od, OptionsFor(od)),
        };
        if (tab.Surface is { } surface)
        {
            surface.TextArea.Caret.PositionChanged += (_, _) => { if (tab == Active) { UpdateStatus(); _app.Plugins.Mcp.SelectionChanged(tab); } };
            surface.TextArea.SelectionChanged += (_, _) =>
            {
                if (tab != Active) return;
                UpdateStatus();
                _app.Plugins.Mcp.SelectionChanged(tab);
                if (AgentPanelOpen) RefreshAgentSelection();
            };
            surface.CaretsChanged += () => { if (tab == Active) UpdateStatus(); };
            surface.TextArea.TextEntered += (_, e) => AutoCorrectTyped(tab, e.Text ?? "");
            AttachMarkdownWriting(tab, surface);
            if (SpellOn) _ = RefreshSpellingAsync(tab);
            surface.OccurrencesChanged += () => { if (tab == Active) UpdateStatus(); };
            surface.Occurrences.Announce += scan => { if (tab == Active && scan.Describe() is { } text) Announce(text); };
            surface.TextTyped += _app.Workbench.Commands.RecordText;
            surface.StackTraceClicked += link => _ = OpenStackLinkAsync(tab, link);
            surface.SnippetChoicesRequested += choices => { if (tab == Active) ShowSnippetChoices(surface, choices); };
            surface.KeyCommand = RunKeyCommand;
            surface.GitMarkClicked += mark => _ = ClickGitMarkAsync(tab, mark);
            tab.ViewClosed += () => _gitGutterDirty.Remove(tab);
            ScheduleGitGutter(tab);
            AutomationProperties.SetName(surface, Loc.Get(K.A11yEditor));
            surface.Watermark = od.Path is null ? Loc.Get(K.EditorPlaceholder) : "";
            if (od.Mode == ViewMode.Edit) tab.ShowSidePreview(OffersSvgModes(od) ? new ImageView(od, vector: true) : new MarkdownPreview(this, od, surface));
            if (tab.SidePicture is { } beside) WireImage(tab, beside);
        }
        else if (tab.Hex is { } hex) WireHex(tab, hex);
        else if (tab.Custom is ImageView image) WireImage(tab, image);
        else if (tab.Custom is not MarkdownPreview)
        {
            tab.Paged!.ViewChanged += () => { if (tab == Active) UpdateStatus(); };
            tab.Paged.OccurrencesChanged += () => { if (tab == Active) UpdateStatus(); };
            tab.Paged.Occurrences.Announce += scan => { if (tab == Active && scan.Describe() is { } text) Announce(text); };
            tab.Paged.Refused += SetStatusMessage;
            tab.Paged.Copied += RememberCopy;
            tab.Paged.StackTraceClicked += link => _ = OpenStackLinkAsync(tab, link);
            AutomationProperties.SetName(tab.Paged, Loc.Get(K.A11yEditor));
        }
        if (tab.Syntax is { } syntax) syntax.PendingChanged += () => { if (tab == Active) UpdateStatus(); };
        AttachEditorMenu(tab);
        if (IsDataMode(od.Mode)) ApplyDataMode(tab, od.Mode);
        RefreshModeBar(tab);
        TrackSection(tab);
        tab.IsPinned = pinned;
        group.Add(tab, index);
        _activeGroup = group;
        if (od.Lock is not null || od.IsVirtual || od.UserReadOnly) ApplyLock(od);
        if (od.RemoteCopy is not null && !od.LockedReadOnly) ShowRemoteBarOffline(tab);
        OnActiveTabChanged();
        _app.SessionChanged();
        return tab;
    }

    // ---- state changes of a document ----

    private void OnDocChanged(OpenDocument od)
    {
        long t = Core.TypingTrace.Begin();
        if (od.HasUnsavedWork) foreach (var view in od.Views) view.IsPreview = false;
        RefreshHeaders();
        Core.TypingTrace.End("win.refreshHeaders", t);
        if (Active?.Doc == od) { UpdateStatus(); t = Core.TypingTrace.Begin(); RefreshTitle(); Core.TypingTrace.End("win.refreshTitle", t); CheckMenuPath(od); }
        t = Core.TypingTrace.Begin();
        od.EnsureWatching();
        if (od.Autosave is null) ConfigureAutosave(od);
        Core.TypingTrace.End("win.watchAutosave", t);
        foreach (var view in od.Views)
        {
            ScheduleGitGutter(view);
            if (view.Json is { } json && json.SourceCodec != od.Doc.Codec) QueueJsonEncoding(od);
        }
    }

    /// <summary>The document under the tabs was swapped (reload). A view of the other kind (text or paged) is rebuilt in place.</summary>
    private void OnDocReplaced(OpenDocument od)
    {
        if (od.Mode is ViewMode.Read or ViewMode.Edit && !CanShow(od, od.Mode)) od.ChooseMode(ViewMode.Text); // the file grew past what the page draws
        foreach (var tab in od.Views.ToList())
        {
            var group = tab.Group!;
            int index = group.Tabs.ToList().IndexOf(tab);
            bool wasActive = Active == tab;
            tab.ShowBar(null);
            tab.Table?.Rebind();
            if (tab.Json is not null)
            {
                bool shown = tab.JsonShown;
                tab.DropJson(OptionsFor(tab));
                if (shown) SetJsonPretty(tab, true);
            }
            if (tab.Surface is { } s && !od.IsLarge && (tab.SidePreview is null && tab.SidePicture is null) == (od.Mode != ViewMode.Edit))
            {
                s.BindDocument();
                s.ApplyOptions(OptionsFor(tab));
                continue;
            }
            group.Remove(tab);
            od.Views.Remove(tab);
            tab.Close();
            var fresh = AddView(od, group, index, tab.IsPinned);
            if (wasActive) SelectTab(fresh);
        }
        od.EnsureWatching();
        TrackEdits(od);
        od.Autosave?.Dispose();
        od.Autosave = null;
        ConfigureAutosave(od);
        UpdateStatus();
    }

    private DocTab AddViewAt(OpenDocument od, TabGroup group, int index) => AddView(od, group, index);

    // ---- closing ----

    /// <summary>Closes without asking and without keeping anything; for tests and for <c>--wait</c> callers that end the session themselves.</summary>
    public void CloseTab(DocTab tab) => RemoveTab(tab, untrack: true);

    /// <summary>Closes a tab. The last view of a document with unsaved changes asks: save, discard, or leave the work in the journal.</summary>
    public async Task<bool> CloseTabAsync(DocTab tab)
    {
        var od = tab.Doc;
        bool keep = false;
        if (od.Views.Count == 1 && od.BackgroundSave is { IsCompleted: false } running)
        {
            SetStatusMessage(Loc.Get(K.StatusSaveWaiting)); // the document goes away with its last tab, and a save cannot run on a closed one
            await Task.WhenAny(running); // returns when the save ends, whatever its outcome
        }
        if (od.Views.Count == 1 && od.HasUnsavedWork)
        {
            switch (await AskUnsavedAsync(od))
            {
                case UnsavedAnswer.Save:
                    if (!await SaveAsync(tab)) return false;
                    break;
                case UnsavedAnswer.Discard: break;
                case UnsavedAnswer.KeepInJournal: keep = true; break;
                default: return false;
            }
        }
        RemoveTab(tab, untrack: !keep);
        return true;
    }

    private void RemoveTab(DocTab tab, bool untrack)
    {
        var od = tab.Doc;
        var group = tab.Group;
        if (group is null) return;
        group.Remove(tab);
        od.Views.Remove(tab);
        tab.Close();
        tab.ShowBar(null);
        if (od.Views.Count == 0)
        {
            ForgetDocument(od);
            RememberClosed(od);
            FindDocumentClosed(od.Doc);
            if (untrack) _app.Journal.Untrack(od);
            _docs.Remove(od);
            od.Closed.TrySetResult();
            ForgetInPlugins(od);
            od.Dispose();
        }
        RemoveGroupIfEmpty(group);
        if (!_groups.Contains(_activeGroup)) _activeGroup = _groups[0];
        OnActiveTabChanged();
        _app.SessionChanged();
    }

    /// <summary>Plugins, assistants and agents stop seeing the document. Before it is disposed.</summary>
    private void ForgetInPlugins(OpenDocument od)
    {
        foreach (var document in od.Documents) _app.Plugins.Forget(document);
    }

    public async Task<bool> CloseOthersAsync(DocTab keep)
    {
        foreach (var tab in keep.Group!.Tabs.Where(t => t != keep && !t.IsPinned).ToList())
            if (!await CloseTabAsync(tab)) return false;
        return true;
    }

    // ---- groups and split ----

    /// <summary>Shows a second view of the active document in the group to the right; both views share revision and undo.</summary>
    public DocTab? SplitView()
    {
        if (Active is not { } tab || tab.Doc.IsResults) return null;
        KeepTab(tab);
        int at = _groups.IndexOf(tab.Group!);
        var target = at + 1 < _groups.Count ? _groups[at + 1] : AddGroup(at + 1);
        return AddView(tab.Doc, target);
    }

    public void MoveToOtherGroup()
    {
        if (Active is not { } tab) return;
        int at = _groups.IndexOf(tab.Group!);
        TabGroup target;
        if (_groups.Count == 1) { if (tab.Group!.Tabs.Count < 2) return; target = AddGroup(1); }
        else target = _groups[(at + 1) % _groups.Count];
        MoveTab(tab, target, target.Tabs.Count);
    }

    /// <summary>A tab was dropped on a group of this window. One from another window brings its document along.</summary>
    private void TakeDroppedTab(DocTab tab, TabGroup target, int index)
    {
        if (_docs.Contains(tab.Doc))
        {
            MoveTab(tab, target, index);
            return;
        }
        if (_app.Windows.FirstOrDefault(w => w._docs.Contains(tab.Doc)) is not { } owner) return; // closed while it was dragged
        if (!owner.CanHandOver(tab) || tab.Path is { } path && Tabs.Any(t => string.Equals(t.Path, path, PathComparison)))
        {
            SetStatusMessage(Loc.Get(K.StatusMoveToWindowRefused, ("title", tab.Title)));
            return;
        }
        MoveTab(owner.HandOver(tab, this), target, index);
    }

    public void MoveTab(DocTab tab, TabGroup target, int index)
    {
        KeepTab(tab);
        var source = tab.Group!;
        if (source == target)
        {
            int from = source.Tabs.ToList().IndexOf(tab);
            if (index > from) index--;
            source.Remove(tab);
            target.Add(tab, index);
        }
        else
        {
            source.Remove(tab);
            target.Add(tab, index);
            RemoveGroupIfEmpty(source);
        }
        _activeGroup = target;
        SelectTab(tab);
        _app.SessionChanged();
    }

    // ---- another window ----

    /// <summary>The document is a file or a new text shown as it is: not the results, a comparison, a fragment, a plugin's view, nor a file that came through a converter or a plugin source.</summary>
    private static bool IsPlainDocument(OpenDocument od) => od is { IsResults: false, IsVirtual: false, TitleOverride: null, Converted: null, Source: null };

    /// <summary>True for a tab <see cref="CanHandOver"/> allows whose document is not the only one here (the new window would only replace this one).</summary>
    internal bool CanMoveToNewWindow(DocTab tab) => _docs.Count > 1 && CanHandOver(tab);

    /// <summary>
    /// True when the document of the tab can go to another window as it is: a plain document that is not being saved or sent to its server and that no comparison, fragment or change review of this window reads.
    /// </summary>
    private bool CanHandOver(DocTab tab)
    {
        var od = tab.Doc;
        return IsPlainDocument(od) && !od.Doc.IsSaving && !od.SaveInFlight && od.BackgroundSave is not { IsCompleted: false }
            && !(od.RemoteCopy is not null && _remoteTransfer is not null) // a transfer of this window may be sending it
            && !_docs.Any(d => ReferenceEquals(d.FragmentParent, od))
            && !CompareViews.Any(v => ReferenceEquals(v.Session.Left.Document, od) || ReferenceEquals(v.Session.Right.Document, od))
            && !ReferenceEquals(_reviewTab?.Doc, od);
    }

    /// <summary>
    /// Moves the document of the tab to a new window (<see cref="HandOver"/>). Null, with the reason in the status bar, when the document has to stay.
    /// </summary>
    internal DocTab? MoveToNewWindow(DocTab tab)
    {
        if (!CanMoveToNewWindow(tab))
        {
            SetStatusMessage(Loc.Get(K.StatusMoveToWindowRefused, ("title", tab.Title)));
            return null;
        }
        return HandOver(tab, _app.NewWindow(this)); // the window comes first: when it cannot be made, the tab is still here
    }

    /// <summary>
    /// Gives the document of the tab to <paramref name="target"/>. It is the same document there, with its unsaved changes, undo history, bookmarks, journal record, lock and file watch, so nothing is read
    /// and nothing is written. Every view of it here closes and the other window shows one, with the caret, the selection and the place of <paramref name="tab"/>.
    /// </summary>
    private DocTab HandOver(DocTab tab, MainWindow target)
    {
        var od = tab.Doc;
        var (anchor, caret) = CaptureOffsets(tab);
        double? top = TopLineOf(tab);
        bool changedOnDisk = od.Views.Any(v => v.Bar is { } bar && Help.HelpContext.Of(bar) == ExternalChangeTopic);
        foreach (var view in od.Views.ToList())
        {
            var group = view.Group!;
            group.Remove(view);
            od.Views.Remove(view);
            view.Close();
            view.ShowBar(null);
            RemoveGroupIfEmpty(group);
        }
        // Back and the last edits of this window must not lead to the file: it would be read from the disk as a second document beside the one that moved
        _edits.Drop(od.Doc);
        _jumps.Drop(od.Doc);
        FindDocumentClosed(od.Doc);
        DropLogSession(od);
        if (_spellJobs.Remove(od, out var spelling)) spelling.Cancel();
        if (_heatJobs.Remove(od, out var heat)) heat.Cancel();
        _acceptedServerVersion.Remove(od);
        _docs.Remove(od);
        ForgetInPlugins(od);
        od.Autosave?.Dispose(); // it saves through this window
        od.Autosave = null;
        if (!_groups.Contains(_activeGroup)) _activeGroup = _groups[0];
        OnActiveTabChanged();
        od.DropListeners();
        var received = target.Receive(od, anchor, caret, top, changedOnDisk);
        if (tab.IsPinned) target.TogglePin(received);
        return received;
    }

    private DocTab Receive(OpenDocument od, long anchor, long caret, double? top, bool changedOnDisk)
    {
        Adopt(od, moved: true);
        var tab = AddView(od, _activeGroup);
        ApplyOffsets(tab, anchor, caret);
        if (top is { } line) ApplyTopLine(tab, line);
        // the document reports a state of its file once, so the bar the old window showed for it is put up again here
        if (changedOnDisk && od.Path is { } path) ShowExternalChange(od, File.Exists(path) ? ExternalChangeKind.Modified : ExternalChangeKind.Missing);
        Activate();
        FocusView(tab);
        return tab;
    }

    /// <summary>The command <c>nks.files.openInNewWindow</c>: the file chosen in the file panel opens in a new window. Not for a folder: a folder shown on its own would end the project of the program.</summary>
    internal CommandOutcome OpenSelectedFileInNewWindow()
    {
        if (SelectedFileRow is not { Entry.IsDirectory: false } row) return CommandOutcome.NotHandled;
        _ = _app.OpenInNewWindowAsync(row.Entry.Path, this);
        return CommandOutcome.Handled;
    }

    private IReadOnlyList<(string Label, Action Run)> TabContextActions(DocTab tab)
    {
        var actions = new List<(string, Action)> { (Loc.Get(K.TabMenuClose), () => _ = CloseTabAsync(tab)) };
        if (tab.IsPreview) actions.Add((Loc.Get(K.TabKeep), () => KeepTab(tab)));
        if (!tab.Doc.IsResults && !tab.Doc.IsVirtual)
            actions.Add((Loc.Get(tab.IsPinned ? K.TabUnpin : K.TabPin), () => TogglePin(tab)));
        if (tab.Group!.Tabs.Any(t => t != tab && !t.IsPinned)) actions.Add((Loc.Get(K.TabMenuCloseOthers), () => _ = CloseOthersAsync(tab)));
        if (!tab.Doc.IsResults) actions.Add((Loc.Get(K.TabMenuSplit), () => { SelectTab(tab); SplitView(); }));
        if (_groups.Count > 1 || tab.Group.Tabs.Count > 1) actions.Add((Loc.Get(K.TabMenuMove), () => { SelectTab(tab); MoveToOtherGroup(); }));
        // a second window reads the file from the disk again, so a copy of a document with unsaved changes would not have them: that one can only move
        if (tab.Path is { } file && IsPlainDocument(tab.Doc) && !tab.Doc.Doc.IsModified) actions.Add((Loc.Get(K.TabMenuOpenInNewWindow), () => _ = _app.OpenInNewWindowAsync(file, this)));
        if (CanMoveToNewWindow(tab)) actions.Add((Loc.Get(K.TabMenuMoveToNewWindow), () => MoveToNewWindow(tab)));
        if (tab.Path is { } path) actions.Add((Loc.Get(K.TabMenuCopyPath), () => _ = Clipboard?.SetTextAsync(path)));
        if (tab.Custom is null && tab.Path is { } historyPath) actions.Add((Loc.Get(K.TabMenuHistory), () => OpenHistoryPanel(tab, historyPath)));
        return actions;
    }

    // ---- files dropped from the system ----

    private DragEventArgs? _dropHandled;

    private void OnWindowDragOver(object? sender, DragEventArgs e)
    {
        if (e.DataTransfer.TryGetFiles() is not { Length: > 0 }) return;
        e.DragEffects = DragDropEffects.Copy;
        e.Handled = true;
    }

    private void OnWindowDrop(object? sender, DragEventArgs e)
    {
        if (e.DataTransfer.TryGetFiles() is not { Length: > 0 } files || _dropHandled == e) return;
        _dropHandled = e;
        var paths = files.Select(f => f.TryGetLocalPath()).OfType<string>().ToList();
        var group = (e.Source as Visual)?.FindAncestorOfType<TabGroup>() ?? _activeGroup;
        OpenDropped(group, paths);
        e.Handled = true;
    }

    internal void OpenDropped(TabGroup group, IReadOnlyList<string> paths)
    {
        _activeGroup = group;
        foreach (var path in paths)
        {
            try { OpenFile(path, null); }
            catch (IOException ex)
            {
                SetStatusMessage(ex.Message);
                if (ex.InnerException is UnauthorizedAccessException) _ = OfferElevatedOpenAsync(path);
            }
        }
    }

    internal async Task OpenWithDialogAsync()
    {
        foreach (var path in await _app.Dialogs.PickFilesAsync(this))
        {
            try { OpenFile(path, null); }
            catch (IOException e)
            {
                SetStatusMessage(e.Message);
                if (e.InnerException is UnauthorizedAccessException) _ = OfferElevatedOpenAsync(path);
            }
        }
    }
}
