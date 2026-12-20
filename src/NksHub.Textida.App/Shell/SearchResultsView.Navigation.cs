using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using NksHub.Textida.App.Text;
using NksHub.Textida.Core.Documents;
using NksHub.Textida.Core.Secrets;

namespace NksHub.Textida.App.Shell;

internal sealed partial class SearchResultsView
{
    internal sealed class FolderRow(string? name) : Row
    {
        public string Name => name ?? Loc.Get(K.PanelDocumentsTitle);
        public List<FileRow> Files { get; } = [];
        public int Count => Files.Sum(f => f.Count);
    }

    private readonly ComboBoxItem _files = new(), _folders = new(), _matches = new();
    private readonly ComboBox _layout = new() { MinWidth = 120, Padding = new Thickness(8, 2), IsVisible = false };
    private readonly Button _beside = new() { IsVisible = false };
    private readonly TextBlock _location = new() { FontSize = 12, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly TextBlock _context = new() { FontFamily = Mono, FontSize = 13, TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly Border _preview = new() { Margin = new Thickness(16, 4, 16, 14), Padding = new Thickness(12, 8), IsVisible = false };
    private readonly HashSet<Row> _collapsed = [];
    private readonly Dictionary<FileRow, FolderRow> _parents = [];
    private readonly Dictionary<FileRow, int> _firstHit = [];
    private CancellationTokenSource? _reading;
    private bool GroupedByFolder => _layout.SelectedItem == _folders;
    private bool FlatList => _layout.SelectedItem == _matches;
    internal ComboBox LayoutPicker => _layout;
    internal string ContextText => string.Concat(_context.Inlines!.OfType<Run>().Select(run => run.Text));
    internal Func<Guid, Document?>? FindDocument { get; init; }
    internal event Action<HitRow>? OpenBesideRequested;

    private void ConfigureNavigation()
    {
        _layout.Classes.Add("resultlayout");
        _layout.Items.Add(_files);
        _layout.Items.Add(_folders);
        _layout.Items.Add(_matches);
        _layout.SelectedItem = _files;
        _layout.SelectionChanged += (_, _) =>
        {
            if (_layout.IsVisible) ProjectRows(_list.SelectedItem as Row);
        };
        _layout.DropDownClosed += (_, _) => _list.Focus();
        _beside.Click += (_, _) =>
        {
            if (_list.SelectedItem is HitRow selected) OpenBesideRequested?.Invoke(selected);
        };
        _location.Classes.Add("resultfile");
        _preview.Classes.Add("resultcontext");
        _preview.Child = new StackPanel { Spacing = 6, Children = { _location, _context } };
        SetDock(_preview, Dock.Bottom);
        Children.Add(_preview);
        _list.SelectionChanged += (_, _) => _ = PreviewSelectedAsync();
        _list.DoubleTapped += (_, e) => { if (!e.Handled) OpenSelected(false); };
        _list.AddHandler(KeyDownEvent, OnResultKey, RoutingStrategies.Tunnel);
        DetachedFromVisualTree += (_, _) => _reading?.Cancel();
        AttachedToVisualTree += (_, _) => _ = PreviewSelectedAsync();
    }

    private void ApplyNavigationTexts()
    {
        _files.Content = Loc.Get(K.ResultsByFile);
        _folders.Content = Loc.Get(K.ResultsByFolder);
        _matches.Content = Loc.Get(K.ResultsFlat);
        _beside.Content = Loc.Get(K.ResultsBeside);
        ToolTip.SetTip(_beside, Shortcuts.Display(Key.Enter));
        AutomationProperties.SetName(_layout, Loc.Get(K.ResultsLayout));
        AutomationProperties.SetName(_context, Loc.Get(K.ResultsContext));
    }

    private void ResetNavigation()
    {
        _reading?.Cancel();
        _layout.IsVisible = _beside.IsVisible = _preview.IsVisible = false;
        _list.SelectedItem = null;
        _list.ItemsSource = _rows;
        _collapsed.Clear();
        _parents.Clear();
        _firstHit.Clear();
    }

    // Keep the search and review rows untouched. Only the list's projection changes.
    private void EnableNavigation()
    {
        _parents.Clear();
        _firstHit.Clear();
        var folders = new Dictionary<string, FolderRow>(StringComparer.Ordinal);
        for (int i = 0; i < _rows.Count; i++)
        {
            if (_rows[i] is not FileRow file) continue;
            _firstHit[file] = i + 1;
            // The root and a subfolder named like the root must remain separate groups.
            string directory = Path.GetDirectoryName(file.Display) ?? "";
            if (!folders.TryGetValue(directory, out var folder))
            {
                string? title = directory.Length > 0 ? directory : null;
                if (title is null && Path.IsPathFullyQualified(file.Key) && Path.GetDirectoryName(file.Key) is { } parent)
                    title = Path.GetFileName(parent) is { Length: > 0 } name ? name : parent;
                folders.Add(directory, folder = new FolderRow(title));
            }
            folder.Files.Add(file);
            _parents.Add(file, folder);
        }
        _layout.IsVisible = _beside.IsVisible = true;
        ProjectRows(_list.SelectedItem as Row);
    }

    private void ProjectRows(Row? selected)
    {
        // A hit picked in the flat list can belong to a collapsed file or folder.
        // Reveal that exact hit on a layout change instead of selecting the header.
        if (!FlatList && selected is HitRow match)
        {
            _collapsed.Remove(match.File);
            if (GroupedByFolder) _collapsed.Remove(_parents[match.File]);
        }
        var visible = new List<Row>();
        void AddFile(FileRow file)
        {
            visible.Add(file);
            if (_collapsed.Contains(file)) return;
            int first = _firstHit[file];
            for (int i = 0; i < file.Count; i++) visible.Add(_rows[first + i]);
        }
        if (FlatList) visible.AddRange(_rows.OfType<HitRow>());
        else if (GroupedByFolder)
        {
            foreach (var group in _parents.Values.Distinct())
            {
                visible.Add(group);
                if (!_collapsed.Contains(group)) foreach (var file in group.Files) AddFile(file);
            }
        }
        else foreach (var file in _firstHit.Keys) AddFile(file);
        visible.AddRange(_rows.OfType<NoteRow>());
        if (selected is FolderRow folder && !GroupedByFolder) selected = folder.Files[0];
        if (FlatList && selected is FileRow header) selected = _rows[_firstHit[header]];
        if (GroupedByFolder && selected is FileRow f && _collapsed.Contains(_parents[f])) selected = _parents[f];
        _list.ItemsSource = visible;
        if (selected is not null && visible.Contains(selected)) SelectRow(selected);
        _beside.IsEnabled = _list.SelectedItem is HitRow;
    }

    private void SelectRow(Row row)
    {
        _list.SelectedItem = row;
        _list.ScrollIntoView(row);
    }

    private void Toggle(Row row)
    {
        if (!_collapsed.Add(row)) _collapsed.Remove(row);
        ProjectRows(row);
        _list.Focus();
    }

    private Control BuildGroup(Row row, string name, int count)
    {
        bool nested = GroupedByFolder && row is FileRow;
        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), Margin = new Thickness(nested ? 26 : 8, 5, 12, 5) };
        var arrow = new TextBlock { Text = _collapsed.Contains(row) ? "▸" : "▾", Width = 20 };
        var label = new TextBlock { Text = name, FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
        label.Classes.Add("resultfile");
        var total = new TextBlock { Text = count.ToString(System.Globalization.CultureInfo.CurrentCulture), FontSize = 12, Margin = new Thickness(12, 0, 0, 0) };
        total.Classes.Add("resultmuted");
        Grid.SetColumn(label, 1);
        Grid.SetColumn(total, 2);
        grid.Children.Add(arrow);
        grid.Children.Add(label);
        grid.Children.Add(total);
        var button = new Button { Content = grid, HorizontalContentAlignment = HorizontalAlignment.Stretch, HorizontalAlignment = HorizontalAlignment.Stretch, Padding = default, Margin = new Thickness(0, 3, 0, 2), IsTabStop = false };
        button.Classes.Add("reviewfile");
        if (nested) button.Background = Brushes.Transparent;
        ToolTip.SetTip(button, name);
        AutomationProperties.SetName(button, Loc.Get(K.ResultsFileA11y, ("file", name), ("matches", count)));
        button.Click += (_, _) => Toggle(row);
        button.DoubleTapped += (_, e) => e.Handled = true;
        return button;
    }

    private void OpenSelected(bool beside)
    {
        if (_list.SelectedItem is not Row row) return;
        if (_layout.IsVisible && row is FolderRow or FileRow) Toggle(row);
        else if (beside && row is HitRow hit) OpenBesideRequested?.Invoke(hit);
        else if (row is HitRow or HunkRow or FileRow) OpenRequested?.Invoke(row);
    }

    private void OnResultKey(object? sender, KeyEventArgs e)
    {
        if (e.Handled) return;
        if (e.Key == Key.Enter && (e.KeyModifiers == KeyModifiers.None || e.KeyModifiers == Shortcuts.Primary))
        {
            OpenSelected(e.KeyModifiers == Shortcuts.Primary);
            e.Handled = true;
            return;
        }
        if (!_layout.IsVisible || e.KeyModifiers != KeyModifiers.None) return;
        if (e.Key is Key.Up or Key.Down)
        {
            int step = e.Key == Key.Down ? 1 : -1;
            int at = _list.SelectedIndex < 0 && step < 0 ? _list.Items.Count : _list.SelectedIndex;
            for (int i = at + step; i >= 0 && i < _list.Items.Count; i += step)
            {
                if (_list.Items[i] is not Row row || (row is not HitRow && !_collapsed.Contains(row))) continue;
                SelectRow(row);
                break;
            }
            e.Handled = true;
        }
        else if (!FlatList && e.Key is Key.Left or Key.Right && _list.SelectedItem is Row selected)
        {
            bool close = e.Key == Key.Left;
            if (close && selected is HitRow hit) SelectRow(hit.File);
            else if (selected is FileRow or FolderRow)
            {
                if (_collapsed.Contains(selected) != close) Toggle(selected);
                else if (close && GroupedByFolder && selected is FileRow file) SelectRow(_parents[file]);
                else if (!close && _list.SelectedIndex + 1 < _list.Items.Count && _list.Items[_list.SelectedIndex + 1] is Row next) SelectRow(next);
            }
            e.Handled = true;
        }
    }

    private bool IsSecret(HitRow row)
    {
        var source = row.Hit.Source;
        return SecretValues.IsSecretFile(source.Path) || SecretValues.IsSecretFile(source.Title)
            || source.DocumentId is Guid id && SecretValues.IsSecretFile(FindDocument?.Invoke(id)?.SecretsPath);
    }

    private async Task PreviewSelectedAsync()
    {
        _reading?.Cancel();
        _context.Inlines!.Clear();
        _beside.IsEnabled = _preview.IsVisible = _list.SelectedItem is HitRow;
        if (_list.SelectedItem is not HitRow row) return;
        var hit = row.Hit;
        var source = hit.Source;
        _location.Text = $"{row.File.Display}  ·  {hit.Line}:{hit.Column + 1}";
        var doc = source.DocumentId is Guid id ? FindDocument?.Invoke(id) : null;
        if (IsSecret(row))
        {
            _context.Inlines.Add(new Run(SecretValues.MaskLine(hit.Preview)));
            return;
        }
        using var reading = new CancellationTokenSource();
        _reading = reading;
        try
        {
            var snapshot = doc?.GetSnapshot();
            var token = reading.Token;
            var context = await Task.Run(() => SearchResultContext.Read(hit, snapshot, token), token);
            if (token.IsCancellationRequested) return;
            if (IsSecret(row))
            {
                _context.Inlines.Add(new Run(SecretValues.MaskLine(hit.Preview)));
                return;
            }
            if (context is not null && (!source.IsLive || (doc is not null && doc.Revision == source.Revision && ReferenceEquals(doc, FindDocument?.Invoke(doc.Id)))))
            {
                _context.Inlines.Add(new Run(context.Before));
                _context.Inlines.Add(Marked(_context, context.Match, "Highlight"));
                _context.Inlines.Add(new Run(context.After));
            }
            else _context.Inlines.Add(new Run(Loc.Get(K.ResultsStale)));
        }
        catch (OperationCanceledException) when (reading.IsCancellationRequested) { }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ObjectDisposedException or ArgumentException)
        {
            if (!reading.IsCancellationRequested) _context.Inlines.Add(new Run(Loc.Get(K.ResultsStale)));
        }
        finally
        {
            if (ReferenceEquals(_reading, reading)) _reading = null;
        }
    }
}
