using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Text;
using NksHub.Textida.Core.Files;

namespace NksHub.Textida.App.Shell;

internal sealed partial class MainWindow
{
    private readonly StackPanel _location = new() { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
    private (string? File, bool Outline, string Locale) _lastLocation;
    private double _locationSpace;
    private int _folderRequest;

    private Control BuildStatusLocation()
    {
        var path = new Border
        {
            Child = _location, BorderThickness = new Thickness(0, 0, 1, 0),
            Margin = new Thickness(0, 0, 9, 0), Padding = new Thickness(0, 0, 4, 0)
        };
        path.Bind(Border.BorderBrushProperty, path.GetResourceObservable("Border"));
        path.Bind(IsVisibleProperty, _location.GetObservable(IsVisibleProperty));
        DockPanel.SetDock(path, Avalonia.Controls.Dock.Left);
        _statusLeft.TextTrimming = TextTrimming.CharacterEllipsis;
        ToolTip.SetPlacement(_statusLeft, PlacementMode.Top);
        _statusLeft.Bind(ToolTip.TipProperty, _statusLeft.GetObservable(TextBlock.TextProperty));
        var host = new DockPanel { ClipToBounds = true, Children = { path, _statusLeft } };
        host.SizeChanged += (_, e) =>
        {
            _locationSpace = e.NewSize.Width;
            SizeLocation();
        };
        return host;
    }

    private void SizeLocation()
    {
        // Leave the position, selection and messages enough room even when a plugin adds a status item.
        _location.IsVisible = _locationSpace >= 300 && _location.Children.Count > 0;
        var count = _locationSpace >= 600 ? 3 : _locationSpace >= 420 ? 2 : 1;
        double space = Math.Min(420, Math.Max(0, _locationSpace - 234));
        for (int i = 0; i < _location.Children.Count; i++)
        {
            var part = _location.Children[i];
            part.IsVisible = i >= _location.Children.Count - count;
            part.MaxWidth = space / Math.Min(count, _location.Children.Count);
        }
    }

    private void RefreshStatusLocation()
    {
        var tab = Active;
        string? file = tab is not null && tab.Doc.RemoteCopy is null && IsPlainDocument(tab.Doc) ? tab.Path : null;
        bool outline = file is not null && tab is not null && OutlineSource(tab) is not null;
        var key = (file, outline, Loc.Language);
        if (_lastLocation == key) return;
        _lastLocation = key;
        _folderRequest++;
        _location.Children.Clear();
        if (file is not null && tab is not null && Path.GetDirectoryName(file) is { Length: > 0 } directory)
        {
            var parent = Path.GetDirectoryName(directory);
            if (!string.IsNullOrEmpty(parent)) AddFolder(parent);
            AddFolder(directory);
            AddPart(Path.GetFileName(file), file, Loc.Get(outline ? K.TabOutline : K.A11yQuickOpen),
                () => ShowQuickOpen(outline ? "@" : ""));
        }
        SizeLocation();

        void AddFolder(string path)
        {
            string label = Path.GetFileName(path);
            AddPart((label.Length > 0 ? label : path) + "  ›", path, Loc.Get(K.TabLocation), () => _ = ShowNeighboursAsync(path));
        }

        void AddPart(string label, string path, string action, Action run)
        {
            var button = StatusItem();
            if (path == file) button.Classes.Add("currentfile");
            button.Content = new TextBlock { Text = label, TextTrimming = TextTrimming.CharacterEllipsis };
            AutomationProperties.SetName(button, action + " · " + path);
            ToolTip.SetTip(button, path + Environment.NewLine + action);
            ToolTip.SetPlacement(button, PlacementMode.Top);
            button.Click += (_, _) => run();
            _location.Children.Add(button);
        }
    }

    internal async Task ShowNeighboursAsync(string directory)
    {
        var tab = Active;
        int request = ++_folderRequest;
        bool hidden = ShowHiddenFiles;
        var skip = _showExcluded.IsChecked == true ? ProjectExclusions.None : _excludedPaths;
        DirectoryEntry[] entries;
        try
        {
            entries = await Task.Run(() => FileTree.List(directory, throwIfUnreadable: true)
                .Where(e => (hidden || !e.Hidden) && !skip.Hides(e.Path)).ToArray());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            if (request == _folderRequest) SetStatusMessage(ex.Message);
            return;
        }
        if (request != _folderRequest || Active != tab || !IsVisible || IsPaletteOpen) return;

        ShowPage(0, "");
        void ShowPage(int start, string initial) =>
            ShowChoice(directory, Loc.Get(K.TabLocation), [], emptyText: Loc.Get(K.FolderEmpty), initial: initial,
                page: query => MatchesPage(query, query == initial ? start : 0));

        List<QuickRow> MatchesPage(string query, int start)
        {
            const int pageSize = 250;
            var rows = new List<QuickRow>();
            bool all = string.IsNullOrWhiteSpace(query);
            if (all && Path.GetDirectoryName(directory) is { Length: > 0 } parent)
                rows.Add(new QuickRow("..", null, parent, null, true, null, parent, () => _ = ShowNeighboursAsync(parent)));
            var page = entries.Where(e => all || Matches(query, e.Name)).Skip(start).Take(pageSize + 1).ToArray();
            foreach (var entry in page.Take(pageSize))
            {
                string name = entry.Name + (entry.IsDirectory ? "  ›" : "");
                rows.Add(new QuickRow(name, null, null, null, true, null, entry.Path, () =>
                {
                    if (entry.IsDirectory) _ = ShowNeighboursAsync(entry.Path);
                    else JumpToFile(entry.Path, null);
                }));
            }
            if (page.Length > pageSize)
            {
                string more = Loc.Get(K.FolderMore);
                rows.Add(new QuickRow(more, null, null, null, true, null, more, () => ShowPage(start + pageSize, query)));
            }
            return rows;
        }
    }
}
