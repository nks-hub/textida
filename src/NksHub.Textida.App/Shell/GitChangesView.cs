using Avalonia;
using Avalonia.Automation;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using NksHub.Textida.App.Help;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Text;

namespace NksHub.Textida.App.Shell;

/// <summary>A single scrollable, read-only view over the staged and unstaged changes of a repository.</summary>
internal sealed class GitChangesView : DockPanel, IDisposable
{
    private static readonly FontFamily Mono = new("Cascadia Mono, Consolas, Menlo, monospace");
    private readonly CommitViewActions _actions;
    private readonly Action<string, int> _open;
    private readonly Button _previous = new(), _next = new(), _source = new(), _refresh = new(), _stop = new(), _more = new();
    private readonly TextBlock _title = new(), _summary = new();
    private readonly ListBox _list = new() { Focusable = true, Background = Brushes.Transparent, Margin = new Thickness(16, 0, 16, 8) };
    private readonly AvaloniaList<GitReviewRow> _rows = [];
    private readonly Dictionary<CommitEntry, List<GitReviewRow>> _contents = [];
    private readonly HashSet<CommitEntry> _folded = [];
    private CancellationTokenSource? _loading;
    private CommitChanges? _changes;
    private int _loaded;
    private bool _disposed;
    private string? _language;

    public GitChangesView(string root, CommitViewActions actions, Action<string, int> open)
    {
        Root = root;
        _actions = actions;
        _open = open;
        Classes.Add("results");
        HelpContext.Set(this, "tools.gitCommit");
        Focusable = true;
        IsTabStop = false;
        GotFocus += (_, e) => { if (ReferenceEquals(e.Source, this)) _list.Focus(); };
        var header = new ResultsHeader(_title, _summary, _previous, _next, _source, _refresh, _stop, _more);
        SetDock(header, Dock.Top);
        Children.Add(header);
        _list.Classes.Add("resultlist");
        _list.ItemsSource = _rows;
        _list.ItemTemplate = new FuncDataTemplate<GitReviewRow>((row, _) => row is null ? null : BuildRow(row));
        Children.Add(_list);
        _refresh.Click += (_, _) => _ = ReloadAsync();
        _stop.Click += (_, _) => _loading?.Cancel();
        _more.Click += (_, _) => _ = LoadAsync(resume: true);
        _previous.Click += (_, _) => Jump(-1);
        _next.Click += (_, _) => Jump(1);
        _source.Click += (_, _) => OpenSelected();
        _list.SelectionChanged += (_, _) => _source.IsEnabled = OpenableRow is not null;
        _list.DoubleTapped += (_, e) =>
        {
            if (_list.SelectedItem is GitReviewRow { Kind: not GitReviewKind.File }) { OpenSelected(); e.Handled = true; }
        };
        AutomationProperties.SetLiveSetting(_summary, AutomationLiveSetting.Polite);
        ApplyTexts();
        UpdateButtons();
    }

    public string Root { get; }
    public string Summary => _summary.Text ?? "";
    public event Action? SummaryChanged;
    internal IReadOnlyList<GitReviewRow> Rows => _rows;
    internal ListBox List => _list;
    internal bool Loading => _loading is not null;
    internal Button Next => _next;
    internal Button Previous => _previous;
    internal Button Source => _source;

    public void ApplyTexts()
    {
        foreach (var (b, key) in new[] { (_previous, K.ComparePrevious), (_next, K.CompareNext), (_source, K.TranscriptOpenFile),
            (_refresh, K.CommitRefresh), (_stop, K.ResultsCancel), (_more, K.GitReviewMore) })
        {
            b.Content = Loc.Get(key);
            AutomationProperties.SetName(b, Loc.Get(key));
        }
        _title.Text = Loc.Get(K.GitReviewTitle);
        AutomationProperties.SetName(_list, _title.Text);
        bool reload = _language is not null && _language != Loc.Language;
        _language = Loc.Language;
        if (reload) _ = ReloadAsync();
    }

    public Task ReloadAsync(CommitChanges? initial = null) => LoadAsync(resume: false, initial);

    private async Task LoadAsync(bool resume, CommitChanges? initial = null)
    {
        if (_disposed) return;
        _loading?.Cancel();
        using var cts = _loading = new CancellationTokenSource();
        var token = cts.Token;
        var selected = resume ? null : _list.SelectedItem as GitReviewRow;
        if (!resume)
        {
            _changes = null;
            _loaded = 0;
            _rows.Clear();
            _contents.Clear();
        }
        UpdateButtons();
        try
        {
            ShowSummary(Loc.Get(K.CompareBusy));
            var changes = initial ?? _changes ?? await _actions.Read();
            token.ThrowIfCancellationRequested();
            if (changes is null || !string.Equals(changes.Root, Root, MainWindow.PathComparison))
            {
                ShowSummary(Loc.Get(K.CommitUnavailable));
                return;
            }
            _changes = changes;
            if (!resume) _folded.IntersectWith(changes.Entries);
            var restore = selected?.Entry;
            if (restore is not null && !changes.Entries.Contains(restore))
            {
                // A staged deletion and an untracked replacement may share the same name.
                var matches = changes.Entries.Where(e => e.Path == restore.Path).Take(2).ToArray();
                restore = matches.Length == 1 ? matches[0] : null;
            }
            int lines = 0, chars = 0;
            while (_loaded < changes.Entries.Count)
            {
                var file = changes.Entries[_loaded];
                var contents = await GitReviewFile.ReadAsync(Root, file, _actions, token);
                token.ThrowIfCancellationRequested();
                _contents[file] = contents;
                int header = _rows.Count;
                _rows.Add(new(file, GitReviewKind.File, file.From is null ? file.Path : $"{file.From} → {file.Path}", Folded: _folded.Contains(file)));
                if (!_folded.Contains(file)) _rows.AddRange(contents);
                _loaded++;
                if (_list.SelectedIndex < 0 && (restore is null || restore == file))
                {
                    int index = header;
                    if (selected is not null && selected.Entry == file && !_folded.Contains(file))
                    {
                        int row = contents.FindIndex(r => r.Staged == selected.Staged && r.Kind == selected.Kind && r.Text == selected.Text &&
                            r.OldLine == selected.OldLine && r.NewLine == selected.NewLine && r.Target == selected.Target);
                        if (row >= 0) index += row + 1;
                    }
                    _list.SelectedIndex = index;
                    if (index > 0) _list.ScrollIntoView(index);
                }
                UpdateButtons();
                if (_loaded == 1 || _loaded % 10 == 0) ReportProgress();
                // Stop a very large review between files. No repository reads resume without a click.
                lines += contents.Count;
                chars += contents.Sum(r => r.Text.Length);
                if (lines >= 40_000 || chars >= 8 * PluginLimits.GitChunkBytes) break;
            }
            ReportProgress();
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            if (!_disposed && _loading == cts) ReportProgress();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or
                                      ArgumentException or System.Text.Json.JsonException or KeyNotFoundException)
        {
            if (!_disposed && _loading == cts) ShowSummary(Loc.Get(K.CommitUnavailable));
        }
        finally
        {
            if (_loading == cts)
            {
                _loading = null;
                if (!_disposed)
                {
                    if (_list.SelectedIndex < 0 && _rows.Count > 0) _list.SelectedIndex = 0;
                    UpdateButtons();
                }
            }
        }
    }

    private void ReportProgress()
    {
        if (_changes is not { } changes) { ShowSummary(Loc.Get(K.GitReviewTitle)); return; }
        string message = changes.Total == 0 ? Loc.Get(K.CommitEmpty)
            : Loc.Get(K.GitReviewProgress, ("loaded", _loaded), ("total", changes.Total));
        if (changes.Total > changes.Entries.Count)
            message += " " + Loc.Get(K.CommitTruncated, ("shown", changes.Entries.Count), ("total", changes.Total));
        ShowSummary($"{Path.GetFileName(Root)}  ·  {changes.Branch}  ·  {message}");
    }

    private void ShowSummary(string text)
    {
        _summary.Text = text;
        SummaryChanged?.Invoke();
    }

    private void UpdateButtons()
    {
        _source.IsEnabled = OpenableRow is not null;
        _previous.IsEnabled = _next.IsEnabled = _rows.Count > 0;
        _stop.IsVisible = Loading;
        _more.IsVisible = !Loading && _loaded < (_changes?.Entries.Count ?? 0);
    }

    // The editor also binds Alt+Up/Down, so route these before the window dispatches editor commands.
    internal bool HandleListKey(KeyEventArgs e)
    {
        if (!_list.IsKeyboardFocusWithin) return false;
        if (e.KeyModifiers == KeyModifiers.Alt && e.Key is Key.Down or Key.Up) Jump(e.Key == Key.Down ? 1 : -1);
        else if (e.KeyModifiers != KeyModifiers.None) return false;
        else if (e.Key == Key.Enter) OpenSelected();
        else if (e.Key == Key.Space && _list.SelectedItem is GitReviewRow row) Toggle(row.Entry);
        else return false;
        return true;
    }

    // A replacement under the path of a deleted file is a separate, untracked entry.
    private GitReviewRow? OpenableRow =>
        _list.SelectedItem is GitReviewRow row && (row.Entry.Conflict || row.Entry.Index != 'D' && row.Entry.Tree != 'D') ? row : null;

    private void OpenSelected()
    {
        if (OpenableRow is not { } row) return;
        try
        {
            if (GitReviewFile.WorkingPath(Root, row.Entry.Path) is { } path)
            {
                _open(path, row.Target);
                return;
            }
            ShowSummary(Loc.Get(K.GitReviewUnavailable));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            ShowSummary(Loc.Get(K.CommitFileFailed, ("file", row.Entry.Path), ("reason", ex.Message)));
        }
    }

    private void Jump(int direction)
    {
        int count = _rows.Count;
        if (count == 0) return;
        int start = Math.Max(0, _list.SelectedIndex);
        for (int step = 1; step <= count; step++)
        {
            int index = (start + direction * step + count) % count;
            if (_rows[index] is { Kind: GitReviewKind.Hunk }) { Select(index); return; }
        }
        // Collapsed files still have a destination when every difference is folded.
        for (int step = 1; step <= count; step++)
        {
            int index = (start + direction * step + count) % count;
            if (_rows[index] is { Kind: GitReviewKind.File }) { Select(index); return; }
        }
    }

    private void Select(int index)
    {
        _list.SelectedIndex = index;
        _list.ScrollIntoView(index);
        _list.Focus();
    }

    internal void Toggle(CommitEntry entry)
    {
        if (!_contents.TryGetValue(entry, out var contents)) return;
        int at = _rows.IndexOf(_rows.First(r => r.Kind == GitReviewKind.File && r.Entry == entry));
        if (_folded.Remove(entry)) _rows.InsertRange(at + 1, contents);
        else
        {
            _folded.Add(entry);
            _rows.RemoveRange(at + 1, contents.Count);
        }
        _rows[at] = _rows[at] with { Folded = _folded.Contains(entry) };
        Select(at);
    }

    private Control BuildRow(GitReviewRow row)
    {
        if (row.Kind == GitReviewKind.File)
        {
            bool folded = row.Folded;
            string state = CommitView.DescribeOf(row.Entry);
            string title = $"{row.Text}   ·   {state}";
            var arrow = new TextBlock { Text = folded ? "▸" : "▾", Width = 20 };
            var file = new TextBlock { Text = row.Text, FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
            var status = new TextBlock { Text = state, TextAlignment = TextAlignment.Right, FontSize = 12, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
            file.Classes.Add("resultfile");
            status.Classes.Add("resultmuted");
            Grid.SetColumn(file, 1);
            Grid.SetColumn(status, 2);
            var b = new Button
            {
                Content = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,3*,2*"), Children = { arrow, file, status } },
                HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Padding = new Thickness(8, 5, 12, 5), MinHeight = 28, Margin = new Thickness(0, 5, 0, 2), IsTabStop = false,
            };
            b.Classes.Add("reviewfile");
            b.Click += (_, e) => { e.Handled = true; Toggle(row.Entry); };
            ToolTip.SetTip(b, title);
            AutomationProperties.SetName(b, Loc.Get(folded ? K.GitReviewExpand : K.GitReviewCollapse, ("file", title)));
            return b;
        }

        if (row.Kind is GitReviewKind.Section or GitReviewKind.Note or GitReviewKind.Hunk)
        {
            var label = new TextBlock { Text = row.Text, Margin = new Thickness(28, 4, 12, 4), TextWrapping = TextWrapping.Wrap };
            if (row.Kind == GitReviewKind.Section) label.FontWeight = FontWeight.SemiBold;
            else if (row.Kind == GitReviewKind.Hunk) { label.FontFamily = Mono; label.FontSize = 12; }
            if (row.Kind != GitReviewKind.Section) label.Classes.Add("resultmuted");
            return label;
        }

        string sign = row.Kind == GitReviewKind.Added ? "+" : row.Kind == GitReviewKind.Removed ? "−" : " ";
        var number = new TextBlock { FontFamily = Mono, Text = $"{row.OldLine,6} {row.NewLine,6}  {sign} ", Margin = new Thickness(2, 3, 4, 3) };
        number.Classes.Add(row.Kind == GitReviewKind.Added ? "resultgood" : row.Kind == GitReviewKind.Removed ? "resultbad" : "resultmuted");
        var text = new TextBlock { FontFamily = Mono, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 8, 3) };
        int offset = 0;
        foreach (var word in row.Words ?? [])
        {
            if (word.Start > offset) text.Inlines!.Add(new Run(row.Text[offset..word.Start]));
            var changed = new Run(row.Text.Substring(word.Start, word.Length)) { FontWeight = FontWeight.Bold };
            changed.Bind(Inline.BackgroundProperty, text.GetResourceObservable(row.Kind == GitReviewKind.Removed ? "DiffRemovedWord" : "DiffAddedWord"));
            text.Inlines!.Add(changed);
            offset = word.Start + word.Length;
        }
        if (offset < row.Text.Length) text.Inlines!.Add(new Run(row.Text[offset..]));
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Children = { number, text } };
        Grid.SetColumn(text, 1);
        if (row.Kind != GitReviewKind.Context)
            grid.Bind(BackgroundProperty, grid.GetResourceObservable(row.Kind == GitReviewKind.Removed ? "DiffRemoved" : "DiffAdded"));
        AutomationProperties.SetName(grid, $"{number.Text} {row.Text}");
        return grid;
    }

    public void Dispose()
    {
        _disposed = true;
        _loading?.Cancel();
    }
}
