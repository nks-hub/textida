using Avalonia.Platform.Storage;
using Avalonia.Threading;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Text;
using NksHub.Textida.AvaloniaEditAdapter;
using NksHub.Textida.Core.Changes;
using NksHub.Textida.Core.Documents;
using NksHub.Textida.Core.Search;
using NksHub.Textida.PluginHost.Documents;
using NksHub.Textida.Workbench.Commands;

namespace NksHub.Textida.App.Shell;

/// <summary>
/// Search in files (P2.5): the folder and the open documents are searched by the search worker, the matches arrive in the "Search Results" tab while it runs,
/// a double click jumps to the match, and the same tab previews Replace in Files change by change and applies the chosen ones through the change service.
/// </summary>
internal sealed partial class MainWindow
{
    private const int FilesMaxResults = 10_000;

    private DocTab? _resultsTab;
    private SearchResultsView? _resultsView;
    private SearchRun? _filesRun;
    private CancellationTokenSource? _filesCancel;
    private int _filesGeneration;
    private ChangeProposal? _plan;
    private SearchPattern? _planPattern;
    private string _planReplacement = "", _planFolder = "";

    internal DocTab? ResultsTab => _resultsTab is { Group: not null } ? _resultsTab : null;
    internal SearchResultsView? ResultsView => ResultsTab is null ? null : _resultsView;

    private void ApplyResultsTexts() => _resultsView?.ApplyTexts();

    // ---- the strip in files mode ----

    /// <summary>Opens the strip for a search over a folder and the open documents (Ctrl+Shift+F), or for Replace in Files (Ctrl+Shift+H).</summary>
    internal CommandOutcome ShowFindInFiles(bool replace)
    {
        bool wasOpen = _find.IsVisible;
        _find.Open(files: true, replace);
        if (string.IsNullOrWhiteSpace(_find.FolderBox.Text))
            _find.FolderBox.Text = Active?.Path is { } p && System.IO.Path.GetDirectoryName(p) is { Length: > 0 } dir ? dir : Environment.CurrentDirectory;
        if (!wasOpen && Active is { Custom: null } tab) SetFindText(SelectedSingleLine(tab));
        var field = replace && !string.IsNullOrEmpty(_find.FindBox.Text) ? _find.ReplaceBox : _find.FindBox;
        field.Focus();
        field.SelectAll();
        return CommandOutcome.Handled;
    }

    private async Task BrowseFolderAsync()
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = Loc.Get(K.FindFolder), AllowMultiple = false });
        if (folders.Count > 0 && folders[0].TryGetLocalPath() is { } path) _find.FolderBox.Text = path;
    }

    /// <summary>The open documents the search covers: the unnamed ones and the ones under the searched folder; a file elsewhere is not part of a search of this folder. Without a folder every open document counts.</summary>
    private IReadOnlyList<LiveBuffer> OpenBuffers(string? folder, bool editableOnly, Core.Files.ProjectExclusions? exclusions = null) =>
        [.. _app.Windows.SelectMany(w => w.Documents).Where(d => !d.IsResults && exclusions?.Hides(d.Path) != true && (!editableOnly || !d.ReadOnly) && (folder is null || d.Path is null || IsUnder(folder, d.Path))).DistinctBy(d => d.Doc.Id).Select(d => LiveBuffer.Of(d.Doc, d.Title))];

    private static bool IsUnder(string folder, string path) => PathMove.IsInside(path, folder);

    private Document? FindOpenDocument(Guid id) => _app.Windows.SelectMany(w => w.Documents).FirstOrDefault(d => d.Doc.Id == id)?.Doc;

    private string? BatchJournalDirectory => _app.Journal.Directory is { } dir ? System.IO.Path.Combine(dir, "batches") : null;

    // ---- running a search or a preview ----

    /// <summary>Runs the search of the strip over the folder; with a replacement field shown it plans Replace in Files instead and shows the changes for review.</summary>
    internal async Task RunFilesSearchAsync()
    {
        var pattern = FindPattern();
        string folder = (_find.FolderBox.Text ?? "").Trim();
        if (string.IsNullOrEmpty(pattern.Text)) return;
        if (RegexTools.Validate(pattern) is { } error) { SetStatusMessage(Loc.Get(K.FindInvalid, ("reason", error))); return; }
        if (folder.Length == 0 || !Directory.Exists(folder)) { SetStatusMessage(Loc.Get(K.FindFolderMissing, ("path", folder))); return; }
        folder = System.IO.Path.GetFullPath(folder);
        await StartResults(pattern, folder, _find.ReplaceShown, _find.ReplaceBox.Text ?? "");
    }

    private (DocTab Tab, SearchResultsView View) EnsureResultsTab()
    {
        if (ResultsTab is { } existing && _resultsView is { } view)
        {
            SelectTab(existing);
            return (existing, view);
        }
        view = new SearchResultsView { FindDocument = FindOpenDocument };
        var od = OpenDocument.NewResults();
        Adopt(od);
        var tab = new DocTab(od, Options, view);
        _activeGroup.Add(tab);
        OnActiveTabChanged();
        _app.SessionChanged();
        view.CancelRequested += CancelFromView;
        view.OpenRequested += OpenResult;
        view.OpenBesideRequested += hit => OpenResult(hit, beside: true);
        view.ApplyRequested += () => ApplyPlan();
        view.RepreviewRequested += () => { if (_planPattern is { } p) _ = StartResults(p, _planFolder, true, _planReplacement); };
        _ = od.Closed.Task.ContinueWith(_ => Dispatcher.UIThread.Post(() =>
        {
            RejectQueuedProposals();
            CancelFilesSearch();
            _plan = null;
        }));
        _resultsTab = tab;
        _resultsView = view;
        return (tab, view);
    }

    internal SearchRun? FilesRun => _filesRun;

    /// <summary>The user cancelled: the tab says so at once, the worker stops in the background.</summary>
    private void CancelFromView()
    {
        if (_resultsView is not { } view) return;
        bool decided = _proposal is not null || _reviewTab is not null;
        if (!view.IsRunning && !decided) return;
        CancelFilesSearch();
        view.SetRunning(false);
        if (decided) view.Clear();
        view.SetHeader(view.TitleText, Loc.Get(decided ? K.ResultsFileSkipped : K.ResultsCancelled));
        UpdateStatus();
        DrainProposals();
    }

    private void CancelFilesSearch()
    {
        ResolveProposal(ProposalOutcome.Rejected, 0);
        DropReview();
        _filesRun?.Cancel();
        _filesCancel?.Cancel();
    }

    private async Task StartResults(SearchPattern pattern, string folder, bool replace, string replacement)
    {
        CancelFilesSearch();
        int generation = ++_filesGeneration;
        var (tab, view) = EnsureResultsTab();
        view.Clear();
        _plan = null;
        view.Highlight = RegexTools.Create(pattern);
        string Display(string path) => DisplayPath(folder, path);
        string title = replace ? Loc.Get(K.ResultsTitleReplace, ("query", pattern.Text), ("text", replacement)) : Loc.Get(K.ResultsTitleSearch, ("query", pattern.Text));
        view.SetHeader(title, Loc.Get(K.FindSearching));
        view.SetRunning(true);
        UpdateStatus();
        var walk = new FileWalkOptions { Exclusions = _fileTree?.Exclusions ?? Core.Files.ProjectExclusions.None };
        var scope = new SearchScope([folder], OpenBuffers(folder, editableOnly: replace, walk.Exclusions));
        var sw = System.Diagnostics.Stopwatch.StartNew();

        if (replace)
        {
            var cts = _filesCancel = new CancellationTokenSource();
            ReplacePlan plan;
            try
            {
                plan = await ReplacePlanner.PlanAsync(pattern, replacement, scope, new SearchSettings { Walk = walk }, ct: cts.Token);
            }
            catch (OperationCanceledException)
            {
                if (generation == _filesGeneration) FinishResults(view, Loc.Get(K.ResultsCancelled));
                return;
            }
            if (generation != _filesGeneration) return;
            _plan = plan.Proposal;
            (_planPattern, _planReplacement, _planFolder) = (pattern, replacement, folder);
            view.AddPlan(plan.Proposal, Display);
            foreach (var skipped in plan.Skipped) view.AddNote(Loc.Get(K.ResultsNotPreviewed, ("text", skipped)), warning: true);
            long hunks = plan.Proposal.HunkCount;
            view.SetApplyVisible(hunks > 0, false);
            FinishResults(view, Summary(hunks, plan.Proposal.Files.Count, sw, Loc.Get(K.ResultsProposed, ("text", replacement))));
            return;
        }

        var run = _filesRun = SearchWorker.Start(pattern, scope, new SearchSettings { MaxResults = FilesMaxResults, StopAtLimit = true, Walk = walk });
        await foreach (var batch in run.Batches.ReadAllAsync())
        {
            if (generation != _filesGeneration) return;
            view.AddHits(batch.Hits, Display);
            view.SetHeader(title, Summary(batch.TotalMatches, -1, sw, null));
        }
        var summary = await run.Completion;
        if (generation != _filesGeneration) return;
        foreach (var e in summary.Errors) view.AddNote(e, warning: true);
        if (summary.LimitReached) view.SetLimit(Loc.Get(K.ResultsLimit, ("shown", summary.HitsDelivered)));
        string text = summary.End == SearchEnd.Cancelled ? Loc.Get(K.ResultsCancelled) : Summary(summary.TotalMatches, summary.FilesMatched, sw, null);
        FinishResults(view, text);
        view.SetHeader(title, text);
    }

    private void FinishResults(SearchResultsView view, string summary)
    {
        view.SetRunning(false);
        view.SetHeader(view.TitleText, summary);
        if (Active == ResultsTab && view.LayoutPicker.IsVisible && _find.IsKeyboardFocusWithin) view.List.Focus();
        _app.Output.Append(OutputChannel.Search, view.TitleText, summary);
        UpdateStatus();
    }

    private static string Summary(long matches, long files, System.Diagnostics.Stopwatch sw, string? extra)
    {
        var parts = new List<string> { Loc.Plural(K.ResultsMatches, matches) };
        if (files >= 0) parts[0] += " " + Loc.Plural(K.ResultsInFiles, files);
        if (extra is not null) parts.Add(extra);
        parts.Add(Loc.Get(K.ResultsElapsed, ("seconds", sw.Elapsed.TotalSeconds.ToString("0.0", System.Globalization.CultureInfo.CurrentCulture))));
        return string.Join(" · ", parts);
    }

    private static string DisplayPath(string folder, string path)
    {
        if (folder.Length == 0 || !System.IO.Path.IsPathRooted(path) || !IsUnder(folder, path)) return path;
        return System.IO.Path.GetRelativePath(folder, path).Replace('\\', '/');
    }

    // ---- opening a result ----

    internal void OpenResult(SearchResultsView.Row row) => OpenResult(row, beside: false);

    private void OpenResult(SearchResultsView.Row row, bool beside)
    {
        if (row is SearchResultsView.HitRow match)
        {
            try
            {
                if (!OpenMatch(match.Hit, beside)) SetStatusMessage(Loc.Get(K.ResultsStale));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ObjectDisposedException)
            {
                SetStatusMessage(Loc.Get(K.ResultsStale));
            }
            return;
        }
        (string? Path, Guid? Doc, int Line, int Column, int Length) at = row switch
        {
            SearchResultsView.HunkRow h => (h.File.Change?.Path, h.File.Change?.DocumentId, h.Hunk.Line, h.Hunk.LineBefore.Length, h.Hunk.OldText.Length),
            SearchResultsView.FileRow f => (f.Change?.Path ?? (f.Key.Length > 0 && File.Exists(f.Key) ? f.Key : null), f.Change?.DocumentId, 1, 0, 0),
            _ => default,
        };
        try
        {
            DocTab? tab = null;
            if (at.Doc is { } id && _docs.FirstOrDefault(d => d.Doc.Id == id)?.Views.FirstOrDefault() is { } live) tab = SelectTab(live);
            else if (at.Path is { } path) tab = OpenFile(path, null);
            if (tab is null) return;
            tab.GoToLine(at.Line);
            if (tab.Surface is { } s && at.Length > 0 && at.Line <= s.Document.LineCount)
            {
                var line = s.Document.GetLineByNumber(at.Line);
                if (at.Column + at.Length <= line.Length) s.SetSelections([new Sel(line.Offset + at.Column, line.Offset + at.Column + at.Length)]);
            }
            FocusView(tab);
        }
        catch (IOException e)
        {
            SetStatusMessage(e.Message);
        }
    }

    private bool OpenMatch(SearchHit hit, bool beside)
    {
        var source = hit.Source;
        var range = hit.Range;
        var results = ResultsTab;
        DocTab? existing;
        if (source.DocumentId is Guid id)
        {
            existing = Tabs.FirstOrDefault(t => t.Doc.Doc.Id == id && (!beside || t.Group != results?.Group))
                ?? Tabs.FirstOrDefault(t => t.Doc.Doc.Id == id);
            if (existing is null)
            {
                // A live result in another window must never reopen the older bytes on disk.
                var owner = _app.Windows.FirstOrDefault(w => w.Tabs.Any(t => t.Doc.Doc.Id == id));
                if (owner is null || !owner.OpenMatch(hit, beside: false)) return false;
                owner.Activate();
                return true;
            }
            if (source.Revision is not long revision || existing.Doc.Doc.MapRange(range, revision) is not { Ok: true } mapped) return false;
            range = mapped.Range;
        }
        else
        {
            if (!SearchResultContext.IsCurrentHit(hit)) return false;
            existing = Tabs.FirstOrDefault(t => string.Equals(t.Path, source.Path, PathComparison) && (!beside || t.Group != results?.Group))
                ?? Tabs.FirstOrDefault(t => string.Equals(t.Path, source.Path, PathComparison));
            if (existing?.Doc.Doc.IsModified == true) return false;
        }
        var tab = existing is null ? OpenFile(source.Path!, hit.Line) : SelectTab(existing);
        if (!source.IsLive && !SearchResultContext.IsCurrentHit(hit, tab.Doc.Doc.GetSnapshot())) return false;
        if (tab.Doc.Mode is ViewMode.Read || !SourceContentShown(tab.Doc))
        {
            if (!SetViewMode(tab.Doc, ViewMode.Text)) return false;
            tab = Active is { } shown && shown.Doc == tab.Doc ? shown : tab.Doc.Views[0];
        }
        if (beside && results?.Group == tab.Group)
        {
            if (existing is null) MoveToOtherGroup();
            else tab = SplitView() ?? tab;
            if (results is not null) SelectTab(results);
            SelectTab(tab);
        }
        if (tab.Paged is { } paged)
        {
            paged.GoToOffset(range.Start);
            paged.SelectBytes(range.Start, range.End);
        }
        else if (tab.Surface is { } editor)
        {
            int start = ToTextOffset(tab.Doc.Doc, editor.Document, range.Start);
            int end = ToTextOffset(tab.Doc.Doc, editor.Document, range.End);
            if (start < 0 || end < start) return false;
            editor.SetSelections([new Sel(start, end)]);
        }
        else tab.GoToLine(hit.Line);
        FocusView(tab);
        return true;
    }

    // ---- applying a replacement ----

    /// <summary>Applies the changes that are still ticked. A file that changed after the preview is left alone and reported; the others go on.</summary>
    internal ApplyReport? ApplyPlan()
    {
        if (_reviewTab is not null) return ApplyReview();
        if (_plan is not { } plan || _resultsView is not { } view) return null;
        var selection = new ChangeSelection();
        // The visibility of excluded files can change while a replacement preview is open.
        if (_planPattern is not null && _fileTree?.Exclusions is { IsEmpty: false } exclusions)
            foreach (var file in plan.Files)
                if (exclusions.Hides(file.Path) || file.DocumentId is Guid id && exclusions.Hides(FindOpenDocument(id)?.FilePath))
                    selection.RejectFile(file);
        var byKey = plan.Files.ToDictionary(f => f.Key);
        foreach (var row in view.Rows)
        {
            if (row is SearchResultsView.FileRow { Change: { } change, Selected: false }) selection.RejectFile(change);
            else if (row is SearchResultsView.HunkRow { Selected: false } h && h.File.Change is { } owner) selection.RejectHunk(owner, h.Hunk.Id);
        }
        string? journal = BatchJournalDirectory;
        if (journal is not null) Directory.CreateDirectory(journal);
        ApplyReport report;
        using (OwnWrite()) report = new ChangeApplier(FindOpenDocument, journal).Apply(plan, selection);
        FollowFileOperations(plan, report);

        var rows = new List<SearchResultsView.Row>();
        foreach (var outcome in report.Files)
        {
            var change = byKey[outcome.Key];
            var head = new SearchResultsView.FileRow(change.Key, DisplayPath(_planFolder, change.DisplayName), outcome.HunksApplied + outcome.HunksSkipped, change)
            {
                Status = outcome.Status switch
                {
                    ChangeStatus.Applied => change.Operation is null ? Loc.Plural(K.ResultsFileApplied, outcome.HunksApplied) : Loc.Get(K.WorkspaceDone),
                    ChangeStatus.Rejected => Loc.Get(K.ResultsFileSkipped),
                    ChangeStatus.Conflict => Loc.Get(ConflictKey(outcome.Conflict)),
                    _ => Loc.Get(K.ResultsFileFailed),
                },
                Failed = outcome.Status is ChangeStatus.Conflict or ChangeStatus.Failed,
            };
            rows.Add(head);
            if (outcome.Message is { } message && outcome.Status == ChangeStatus.Failed) rows.Add(new SearchResultsView.NoteRow(message, warning: true));
        }
        view.ReplaceRows(rows);
        view.SetApplyVisible(false, report.Conflicts > 0 && _proposal is null);
        view.SetCancelVisible(false);
        if (report.Conflicts > 0) view.AddNote(Loc.Get(K.ResultsConflictHint), warning: false);
        if (plan.Atomic && report.Applied == 0 && report.Conflicts + report.Failed > 0) view.AddNote(Loc.Get(K.WorkspaceBlocked), warning: true);
        if (plan.Atomic && report.Files.Any(f => f.Status == ChangeStatus.Applied && plan.Files.First(c => c.Key == f.Key).Operation is not null)) InvalidateWorkspaceIndex();
        if (report.BatchId is null && journal is null && report.Applied > 0) view.AddNote(Loc.Get(K.ResultsNoJournal), warning: false);
        view.SetHeader(view.TitleText, Loc.Get(K.ResultsApplied, ("applied", report.Applied), ("replacements", report.HunksApplied), ("skipped", report.Rejected), ("conflicts", report.Conflicts), ("failed", report.Failed)));
        _plan = null;
        SetStatusMessage(Loc.Plural(K.FindReplaced, report.HunksApplied));
        if (_proposal is not null) ResolveProposal(ProposalOutcomeOf(report, plan.ChangeCount), report.HunksApplied);
        DrainProposals();
        return report;
    }

    /// <summary>The tabs of a file that a reviewed batch renamed move with it; the tabs of a file it deleted close (a tab with unsaved work asks first).</summary>
    private void FollowFileOperations(ChangeProposal plan, ApplyReport report)
    {
        foreach (var outcome in report.Files.Where(f => f.Status == ChangeStatus.Applied))
        {
            var change = plan.Files.First(f => f.Key == outcome.Key);
            switch (change.Operation)
            {
                case { Kind: FileOperationKind.Rename, NewPath: { } to }:
                    foreach (var window in _app.Windows.ToList()) window.ApplyPathMove(change.Path!, to);
                    _app.Recent.Rename(change.Path!, to);
                    break;
                case { Kind: FileOperationKind.Delete }:
                    foreach (var window in _app.Windows.ToList()) window.ApplyPathDeleted(change.Path!);
                    _app.Recent.Remove(change.Path!);
                    break;
            }
        }
    }

    private static ProposalOutcome ProposalOutcomeOf(ApplyReport report, int total) =>
        report.Files.Any(f => f.Status == ChangeStatus.Conflict && f.NeedsRepreview) ? ProposalOutcome.Stale
        : report.Conflicts + report.Failed > 0 ? ProposalOutcome.Failed
        : report.HunksApplied == 0 ? ProposalOutcome.Rejected
        : report.HunksApplied == total ? ProposalOutcome.Applied : ProposalOutcome.Partial;

    // ---- a plugin proposal in the same review ----

    private sealed record PendingProposal(string Id, int Total, TaskCompletionSource<ProposalDecision> Done);

    private PendingProposal? _proposal;

    /// <summary>Answers the waiting plugin. Rejected/stale/failed outcomes also drop the plan, so a late click on Apply writes nothing.</summary>
    private void ResolveProposal(ProposalOutcome outcome, int accepted)
    {
        if (_proposal is not { } pending) return;
        _proposal = null;
        if (outcome is ProposalOutcome.Rejected) _plan = null;
        pending.Done.TrySetResult(new ProposalDecision(pending.Id, outcome, accepted, pending.Total));
    }

    /// <param name="Tab">The tab of a proposal for one document; null for a workspace edit, which names its documents and files itself.</param>
    private sealed record QueuedProposal(string Id, ChangeProposal Plan, DocTab? Tab, CancellationToken Cancellation, TaskCompletionSource<ProposalDecision> Done);

    private readonly List<QueuedProposal> _queuedProposals = [];

    /// <summary>A review with decisions in it is open: a replace preview, another proposal or a review of changes from outside. The tab being gone ends it.</summary>
    private bool ReviewOpen => _plan is not null && ResultsTab is not null;

    /// <summary>
    /// Shows what a plugin proposes in the Search Results tab, change by change with the same ticks as Replace in Files, and returns the decision once the user has applied
    /// the ticked changes (one undo step, only when the document is still at the revision of the proposal) or rejected all of them. A review that is already open is never
    /// replaced: the proposal waits (the tab says how many do) and opens when the review ends.
    /// </summary>
    internal Task<ProposalDecision> ShowProposalAsync(string id, string title, string origin, DocTab tab, FileChange change, CancellationToken cancellation) =>
        ShowPlanAsync(id, ChangeBuilder.Proposal(title, origin, change), tab, cancellation);

    /// <summary>The same review for a plan of several documents, files and file operations (a workspace edit).</summary>
    private Task<ProposalDecision> ShowPlanAsync(string id, ChangeProposal plan, DocTab? tab, CancellationToken cancellation)
    {
        var item = new QueuedProposal(id, plan, tab, cancellation, new TaskCompletionSource<ProposalDecision>(TaskCreationOptions.RunContinuationsAsynchronously));
        if (ReviewOpen)
        {
            _queuedProposals.Add(item);
            cancellation.Register(() => Dispatcher.UIThread.Post(() => DropQueued(item)));
            ShowQueueNote();
        }
        else OpenProposal(item);
        return item.Done.Task;
    }

    private void OpenProposal(QueuedProposal item)
    {
        CancelFilesSearch();
        ++_filesGeneration;
        var (_, view) = EnsureResultsTab();
        view.Clear();
        view.SetRunning(false);
        view.Highlight = null;
        var plan = item.Plan;
        _plan = plan;
        _planPattern = null;
        _planFolder = item.Tab is null ? FileRootFolder ?? "" : item.Tab.Path is { } file ? System.IO.Path.GetDirectoryName(file) ?? "" : "";
        var pending = _proposal = new PendingProposal(item.Id, plan.ChangeCount, item.Done);
        item.Cancellation.Register(() => Dispatcher.UIThread.Post(() =>
        {
            if (!ReferenceEquals(_proposal, pending)) return;
            CancelFromView();
        }));
        view.AddPlan(plan, item.Tab is null ? name => PlanName(_planFolder, name) : _ => item.Tab.Title);
        view.SetHeader(Loc.Get(K.PluginProposal, ("title", plan.Title), ("changes", plan.ChangeCount)), "");
        view.SetApplyVisible(plan.ChangeCount > 0, false);
        view.SetCancelVisible(true);
        ShowQueueNote();
        UpdateStatus();
    }

    private void DropQueued(QueuedProposal item)
    {
        if (!_queuedProposals.Remove(item)) return;
        item.Done.TrySetResult(new ProposalDecision(item.Id, ProposalOutcome.Rejected, 0, item.Plan.ChangeCount));
        ShowQueueNote();
    }

    /// <summary>The name of a file of a plan: relative to the folder, or the title of the tab for a document that has no file.</summary>
    private string PlanName(string folder, string name) =>
        Guid.TryParse(name, out var id) && _docs.FirstOrDefault(d => d.Doc.Id == id) is { } tab ? tab.Title : DisplayPath(folder, name);

    /// <summary>True when a document of the plan is gone or has moved on from the revision the plan was made for.</summary>
    private bool IsStale(ChangeProposal plan) =>
        plan.Files.Any(f => f.DocumentId is { } id && (FindOpenDocument(id) is not { } doc || doc.Revision != f.BaseRevision));

    private void RejectQueuedProposals()
    {
        foreach (var item in _queuedProposals.ToArray()) DropQueued(item);
    }

    private void ShowQueueNote() => _resultsView?.SetLimit(_queuedProposals.Count > 0 ? Loc.Get(K.ReviewQueued, ("count", _queuedProposals.Count)) : null);

    /// <summary>The review ended: the next waiting proposal opens. One made for a revision the document has left is answered as stale instead.</summary>
    private void DrainProposals()
    {
        while (!ReviewOpen && _queuedProposals.Count > 0)
        {
            var next = _queuedProposals[0];
            _queuedProposals.RemoveAt(0);
            if (next.Cancellation.IsCancellationRequested) next.Done.TrySetResult(new ProposalDecision(next.Id, ProposalOutcome.Rejected, 0, next.Plan.ChangeCount));
            else if (IsStale(next.Plan)) next.Done.TrySetResult(new ProposalDecision(next.Id, ProposalOutcome.Stale, 0, next.Plan.ChangeCount));
            else OpenProposal(next);
        }
        ShowQueueNote();
    }

    private static string ConflictKey(ChangeConflict conflict) => conflict switch
    {
        ChangeConflict.StaleRevision => K.ResultsConflictStale,
        ChangeConflict.DocumentUnavailable => K.ResultsConflictStale,
        ChangeConflict.ExternalChange => K.ResultsConflictExternal,
        ChangeConflict.Missing => K.ResultsConflictMissing,
        ChangeConflict.EncodingLoss => K.ResultsConflictEncoding,
        _ => K.ResultsConflictInvalid,
    };

    // ---- batches a crash interrupted ----

    /// <summary>At start: a Replace in Files that was cut off by a crash is offered for finishing or rolling back, file by file.</summary>
    internal void CheckPendingBatches()
    {
        if (BatchJournalDirectory is not { } dir) return;
        var pending = BatchRecovery.Find(dir);
        if (pending.Count == 0) return;
        void Resolve(bool finish)
        {
            int files = 0;
            foreach (var batch in pending)
            {
                var outcomes = finish ? batch.Finish() : batch.RollBack();
                files += outcomes.Count(o => o.Status == ChangeStatus.Applied);
                batch.Discard();
                batch.Dispose();
            }
            DismissNotice("batch");
            SetStatusMessage(Loc.Plural(finish ? K.BatchFinished : K.BatchRolledBack, files));
        }
        ShowNotice("batch", Loc.Plural(K.BatchPending, pending.Count),
            [(Loc.Get(K.BatchFinish), () => Resolve(true)), (Loc.Get(K.BatchRollBack), () => Resolve(false))], warning: true);
    }

    // ---- regular expression tester ----

    internal void ShowRegexTester()
    {
        var window = new RegexTesterWindow(FindPattern());
        window.Show(this);
    }
}
