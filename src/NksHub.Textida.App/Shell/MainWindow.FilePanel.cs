using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using NksHub.Textida.App.Text;
using NksHub.Textida.Core.Files;

namespace NksHub.Textida.App.Shell;

/// <summary>
/// The side panels, hidden until asked for: the open documents (Ctrl+B) and the files of a folder on disk (Ctrl+Shift+E). Where they are docked is in <c>MainWindow.PanelLayout.cs</c>.
/// </summary>
internal sealed partial class MainWindow
{
    private static readonly Geometry ChevronGlyph = Geometry.Parse("M5.5,3.5 L10,8 L5.5,12.5");

    private readonly DockPanel _docPanel = new();
    private readonly DockPanel _filePanel = new() { IsVisible = false };
    private readonly TextBox _docFilter = new() { Margin = new Thickness(8, 0, 8, 6) };
    private readonly List<DocTab> _docListTabs = [];
    private readonly TextBlock _filesTitle = new() { FontWeight = FontWeight.SemiBold, Margin = new Thickness(12, 10, 12, 6), TextTrimming = TextTrimming.CharacterEllipsis };
    private readonly ListBox _fileList = new() { Background = Brushes.Transparent };
    private readonly StackPanel _filesEmpty = new() { Margin = new Thickness(12, 4), Spacing = 8 };
    private readonly TextBlock _filesEmptyText = new() { TextWrapping = TextWrapping.Wrap, Opacity = 0.7 };
    private readonly Button _filesOpenButton = new();
    private readonly Button _filesFavoritesButton = new();
    private FileTree? _fileTree;
    private bool _folderClosed;

    public bool DocumentsPanelOpen => IsOpen(SidePanel.Documents);
    public bool FilePanelOpen => IsOpen(SidePanel.Files);

    internal FileTree? Files => _fileTree;
    internal Control FilePanelControl => _filePanel;
    internal ListBox FileList => _fileList;
    internal TextBox DocumentFilter => _docFilter;
    internal IReadOnlyList<DocTab> DocumentListTabs => _docListTabs;

    /// <summary>The row selected in the file panel, or null.</summary>
    internal FileTreeRow? SelectedFileRow => _fileList.SelectedItem is FileTreeRow row ? row : null;

    /// <summary>Builds the contents of the three side panels; <see cref="BuildPanelHosts"/> puts them on their sides.</summary>
    private void BuildSidePanels()
    {
        _docList.Classes.Add("doclist");
        _docFilter.Classes.Add("panelfilter");
        _docFilter.TextChanged += (_, _) => RefreshDocList();
        _docFilter.AddHandler(KeyDownEvent, OnDocFilterKey, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        _docPanel.Children.Add(Dock(DraggableTitle(_docListTitle, SidePanel.Documents), Avalonia.Controls.Dock.Top));
        _docPanel.Children.Add(Dock(_docFilter, Avalonia.Controls.Dock.Top));
        _docPanel.Children.Add(Dock(_docListEmpty, Avalonia.Controls.Dock.Bottom));
        _docPanel.Children.Add(_docList);

        _fileList.Classes.Add("filelist");
        _fileList.IsVisible = false;
        _fileList.Focusable = true; // a list is not a tab stop by default; the panel hands it the keyboard when it opens
        _docList.Focusable = true;
        _fileList.ItemTemplate = new FuncDataTemplate<FileTreeRow>((row, _) => BuildFileRow(row));
        _fileList.Tapped += (_, e) =>
        {
            if ((e.Source as Visual)?.FindAncestorOfType<ListBoxItem>(includeSelf: true)?.DataContext is FileTreeRow { Entry.IsDirectory: false } row)
                PreviewLocalFile(row.Entry.Path);
        };
        _fileList.DoubleTapped += (_, _) => _ = ActivateFileRowAsync();
        _fileList.AddHandler(KeyDownEvent, OnFileListKey, Avalonia.Interactivity.RoutingStrategies.Tunnel); // before the list takes the arrow keys for itself
        _fileList.PointerPressed += OnFileListPointer;
        _filesOpenButton.Classes.Add("panelaction");
        _filesOpenButton.Click += (_, _) => _ = OpenFolderWithDialogAsync();
        _filesEmpty.Children.Add(_filesEmptyText);
        _filesFavoritesButton.Classes.Add("panelaction");
        _filesFavoritesButton.Click += (_, _) => ShowFavorites();
        _filesEmpty.Children.Add(_filesOpenButton);
        _filesEmpty.Children.Add(_filesFavoritesButton);
        _filePanel.Children.Add(Dock(DraggableTitle(_filesTitle, SidePanel.Files), Avalonia.Controls.Dock.Top));
        _filePanel.Children.Add(Dock(_filesEmpty, Avalonia.Controls.Dock.Top));
        _showExcluded.Click += (_, _) => RefreshExclusions();
        _filePanel.Children.Add(Dock(_showExcluded, Avalonia.Controls.Dock.Bottom));
        _filePanel.Children.Add(_fileList);

        BuildPluginPanel();
        BuildToolPanels();
    }

    private void ApplyFileTexts()
    {
        _docFilter.PlaceholderText = Loc.Get(K.PanelDocumentsFilter);
        AutomationProperties.SetName(_docFilter, Loc.Get(K.A11yDocumentsFilter));
        _filesTitle.Text = _fileTree is { } tree ? FilesTitle(tree) : Loc.Get(K.PanelFilesTitle);
        _filesOpenButton.Content = Loc.Get(K.PanelFilesOpen);
        _filesFavoritesButton.Content = Loc.Get(K.PanelFilesFavorites);
        AutomationProperties.SetName(_filesFavoritesButton, Loc.Get(K.PanelFilesFavorites));
        UpdateFilesEmpty();
        AutomationProperties.SetName(_filePanel, Loc.Get(K.A11yFilesPanel));
        AutomationProperties.SetName(_fileList, Loc.Get(K.A11yFilesTree));
        AutomationProperties.SetName(_filesOpenButton, Loc.Get(K.PanelFilesOpen));
        _showExcluded.Content = new TextBlock { Text = Loc.Get(K.ResultsShowExcluded), TextWrapping = TextWrapping.Wrap };
        AutomationProperties.SetName(_showExcluded, Loc.Get(K.ResultsShowExcluded));
        _showExcluded.IsVisible = _fileTree is not null && !_excludedPaths.IsEmpty;
        _fileList.ContextMenu = BuildFileMenu();
        bool redraw = _fileRowsLanguage != Loc.Language;
        _fileRowsLanguage = Loc.Language;
        if (_fileTree is not null) SyncFileList(redraw);
    }

    private string _fileRowsLanguage = Loc.Language;

    private ContextMenu BuildFileMenu()
    {
        var wb = _app.Workbench;
        var menu = new ContextMenu();
        foreach (var id in new[] { "nks.files.newFile", "nks.files.newFolder", "nks.files.duplicate", "nks.files.rename", "nks.files.move", "nks.files.delete", "nks.files.history", "nks.files.refresh", "nks.favorite.add", "nks.favorite.open", "nks.files.openInNewWindow" })
        {
            if (!wb.Commands.TryGet(id, out var command)) continue;
            var item = new MenuItem { Header = wb.Strings.Get(command.TitleKey) };
            string commandId = id;
            item.Click += (_, _) => _ = wb.Commands.ExecuteAsync(commandId, new ShellContext(this, forMenu: true));
            if (id == "nks.files.openInNewWindow") menu.Opening += (_, _) => item.IsVisible = SelectedFileRow is { Entry.IsDirectory: false }; // a file only
            menu.Items.Add(item);
        }
        if (wb.Commands.TryGet("nks.file.closeFolder", out var closeFolder))
        {
            var item = new MenuItem { Header = wb.Strings.Get(closeFolder.TitleKey) };
            item.Click += (_, _) => _ = CloseSelectedFolderAsync();
            menu.Opening += (_, _) => item.IsVisible = SelectedFileRow is not { } row || _fileTree is { Roots.Count: > 1 } tree && tree.Roots.Contains(row.Entry.Path); // not on a folder inside, where it would read as collapsing it
            menu.Items.Add(item);
        }
        var exclude = new MenuItem { Header = Loc.Get(K.ResultsExclude) };
        menu.Opening += (_, _) =>
        {
            string? path = SelectedFileRow?.Entry.Path;
            exclude.IsVisible = path is not null && _fileTree is { } tree && (!tree.Roots.Contains(path) || _excludedPaths.Contains(path));
            exclude.Header = Loc.Get(path is not null && _excludedPaths.Contains(path) ? K.ResultsInclude : K.ResultsExclude);
        };
        exclude.Click += (_, _) => ToggleSelectedExclusion();
        menu.Items.Add(exclude);
        var special = new MenuItem { Header = Loc.Get(K.SpecialMenu) };
        foreach (var id in SpecialOpen.Variants)
        {
            if (!wb.Commands.TryGet(id, out var command) || !wb.Commands.HasHandler(id)) continue;
            var item = new MenuItem { Header = wb.Strings.Get(command.TitleKey) };
            string commandId = id;
            item.Click += (_, _) => _ = RunSpecialFromPanelAsync(commandId);
            special.Items.Add(item);
        }
        menu.Items.Add(special);
        return menu;
    }

    // ---- showing the panels ----

    public void ToggleDocuments(bool? open = null) => TogglePanel(SidePanel.Documents, open);

    public void ToggleFiles(bool? open = null) => TogglePanel(SidePanel.Files, open);

    // ---- the list of open documents with its filter ----

    private void OnDocFilterKey(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Down or Key.Up when _docListTabs.Count > 0:
                _syncing = true;
                _docList.SelectedIndex = Math.Clamp(_docList.SelectedIndex + (e.Key == Key.Down ? 1 : -1), 0, _docListTabs.Count - 1);
                _syncing = false;
                e.Handled = true;
                break;
            case Key.Enter:
                if (_docList.SelectedIndex is >= 0 and var i && i < _docListTabs.Count)
                {
                    var tab = _docListTabs[i];
                    _docFilter.Text = "";
                    SelectTab(tab);
                    FocusView(tab);
                }
                e.Handled = true;
                break;
        }
    }

    // ---- the files of a folder ----

    /// <summary>Opens a folder in the panel (reading only its first level) and shows the panel. False, with a message, when the folder cannot be read.</summary>
    internal async Task<bool> ShowFolderAsync(string path)
    {
        if (!await ShowTreeAsync(path, [])) return false;
        _app.Workspace.SetActive(null); // a single folder opened on its own is no project
        ApplyProjectSettings(null);
        return true;
    }

    private string FilesTitle(FileTree tree) =>
        _app.Workspace.Active is { } project && tree.Roots.Count > 1 ? project.Name : Path.GetFileName(tree.Root) is { Length: > 0 } n ? n : tree.Root;

    /// <summary>Shows the folders in the panel, the first one reading its first level before the panel opens.</summary>
    private async Task<bool> ShowTreeAsync(string first, IEnumerable<string> more)
    {
        var tree = new FileTree(first, more);
        try
        {
            await tree.LoadRootAsync();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            tree.Dispose();
            SetStatusMessage(Loc.Get(K.FilesErrorOpenFolder, ("reason", e.Message)));
            return false;
        }
        SetFileTree(tree);
        TogglePanel(SidePanel.Files, true);
        return true;
    }

    private void SetFileTree(FileTree tree)
    {
        _fileTree?.Dispose();
        _fileTree = tree;
        if (AgentPanelOpen) OnAgentChanged();
        _gitFiles = [];
        tree.ShowHidden = ShowHiddenFiles;
        _showExcluded.IsChecked = false;
        RefreshExclusions();
        tree.Changed += () => SyncFileList();
        tree.DiskChanged += OnFolderChangedOnDisk;
        tree.ContentChanged += () => Dispatcher.UIThread.Post(() => OnTreeContentChanged(tree));
        tree.Watch();
        ApplyFileLookSettings("files.gitStatus");
        StartFolderReview(tree);
        _app.Recent.SetFolder(tree.Root);
        ApplyFileTexts();
        _menuModel = BuildMenuModel();
        // the panel was opened before the folder was read: the keyboard waited on the button that is gone now
        if (FilePanelOpen && !IsPaletteOpen) Dispatcher.UIThread.Post(() => _fileList.Focus(), DispatcherPriority.Input);
    }

    /// <summary>The folder of the last run is read when the panel or Go to Anything is first used, not at startup.</summary>
    private void RestoreFolder()
    {
        if (_fileTree is not null || _folderClosed) return;
        if (_app.Workspace.Active is { } project && project.Folders.Where(Directory.Exists).ToList() is [var first, ..var more])
            _ = ShowTreeAsync(first, more);
        else if (_app.Recent.Folder is { } folder && Directory.Exists(folder))
            _ = ShowFolderAsync(folder);
    }

    internal async Task OpenFolderWithDialogAsync()
    {
        if (await _app.Dialogs.PickFolderAsync(this) is { } folder) await ShowFolderAsync(folder);
    }

    /// <summary>Closes the folder, or all folders of the project, so that the panel offers to open one again. The open files stay, and the next start does not bring the folder back.</summary>
    internal void CloseFolder()
    {
        if (_fileTree is not { } tree) return;
        string name = FilesTitle(tree);
        bool hadFocus = _fileList.IsKeyboardFocusWithin;
        UpdateActiveProject();
        ReleaseNavigation();
        _folderClosed = true;
        ApplyGitFiles([]);
        _app.Workspace.SetActive(null);
        ApplyProjectSettings(null);
        if (string.Equals(_app.Recent.Folder, tree.Root, PathComparison)) _app.Recent.SetFolder(null); // another window may have opened its folder later
        _fileList.ItemsSource = null;
        ApplyFileTexts();
        _menuModel = BuildMenuModel();
        SetStatusMessage(Loc.Get(K.FilesFolderClosed, ("name", name)));
        if (hadFocus) Dispatcher.UIThread.Post(() => _filesOpenButton.Focus(), DispatcherPriority.Input);
    }

    /// <summary>Closes the folder selected among several of the panel and keeps the others; anywhere else it closes everything the panel shows.</summary>
    internal async Task CloseSelectedFolderAsync()
    {
        if (_fileTree is { Roots.Count: > 1 } tree && SelectedFileRow is { } row && tree.Roots.Contains(row.Entry.Path)) await RemoveFolderFromPanelAsync(row.Entry.Path);
        else CloseFolder();
    }

    private void OnFolderChangedOnDisk(IReadOnlyCollection<string> directories) => Dispatcher.UIThread.Post(async () =>
    {
        if (_fileTree is not { } tree) return;
        InvalidateWorkspaceIndex();
        try
        {
            foreach (var directory in directories.Where(tree.IsLoaded).ToList()) await tree.RefreshAsync(directory);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* the next change tries again */ }
    });

    /// <summary>Shows the rows of the tree in the list, keeping the selection and the scroll position. <paramref name="redraw"/>: the rows are the same ones, but their names are written again (the language changed).</summary>
    private void SyncFileList(bool redraw = false)
    {
        if (_fileTree is not { } tree) return;
        string? keep = SelectedFileRow?.Entry.Path;
        var scroll = _fileList.Scroll as ScrollViewer;
        var offset = scroll?.Offset;
        bool hadFocus = _fileList.IsKeyboardFocusWithin;
        if (redraw) _fileList.ItemsSource = null;
        _fileList.ItemsSource = tree.Rows;
        _fileList.SelectedIndex = keep is null ? -1 : tree.IndexOf(keep);
        // the row that held the keyboard was replaced with the others; without this the keys would go nowhere
        if (hadFocus) Dispatcher.UIThread.Post(() => _fileList.Focus(), DispatcherPriority.Input);
        UpdateFilesEmpty();
        _filesTitle.Text = FilesTitle(tree);
        if (offset is { } o) Dispatcher.UIThread.Post(() => { if (_fileList.Scroll is ScrollViewer sv) sv.Offset = o; }, DispatcherPriority.Loaded);
        _menuModel = BuildMenuModel();
    }

    private void UpdateFilesEmpty()
    {
        bool noFolder = _fileTree is null;
        bool emptyFolder = _fileTree is { Rows.Count: 0 };
        _filesEmpty.IsVisible = noFolder || emptyFolder;
        _filesOpenButton.IsVisible = noFolder;
        _filesFavoritesButton.IsVisible = noFolder;
        _filesEmptyText.Text = Loc.Get(noFolder ? K.PanelFilesEmpty : K.PanelFilesEmptyFolder);
        _fileList.IsVisible = !noFolder;
    }

    private async Task ToggleFolderAsync(string directory)
    {
        if (_fileTree is not { } tree) return;
        if (tree.IsExpanded(directory)) tree.Collapse(directory);
        else await tree.ExpandAsync(directory);
    }

    /// <summary>Enter or a double click: a folder opens or closes, a file opens in a tab.</summary>
    internal async Task ActivateFileRowAsync()
    {
        if (SelectedFileRow is not { } row) return;
        if (row.Entry.IsDirectory) await ToggleFolderAsync(row.Entry.Path);
        else JumpToFile(row.Entry.Path, null);
    }

    private void OnFileListKey(object? sender, KeyEventArgs e)
    {
        if (_fileTree is not { } tree) return;
        var row = SelectedFileRow;
        switch (e.Key)
        {
            case Key.Space when row is { Entry.IsDirectory: false }:
                PreviewLocalFile(row.Value.Entry.Path);
                break;
            case Key.Enter:
                _ = ActivateFileRowAsync();
                break;
            case Key.Right when row is { Entry.IsDirectory: true, Expanded: false }:
                _ = tree.ExpandAsync(row.Value.Entry.Path);
                break;
            case Key.Left when row is { Entry.IsDirectory: true, Expanded: true }:
                tree.Collapse(row.Value.Entry.Path);
                break;
            case Key.Left when row is { } r && r.Depth > 0:
                SelectFilePath(Path.GetDirectoryName(r.Entry.Path)!);
                break;
            case Key.F2: _ = RunFileCommand("nks.files.rename"); break;
            case Key.Delete: _ = RunFileCommand("nks.files.delete"); break;
            case Key.F5: _ = RunFileCommand("nks.files.refresh"); break;
            case Key.Escape: CloseSidePanel(); break;
            default: return;
        }
        e.Handled = true;
    }

    private ValueTask<NksHub.Textida.Workbench.Commands.CommandOutcome> RunFileCommand(string id) =>
        _app.Workbench.Commands.ExecuteAsync(id, new ShellContext(this, forMenu: true));

    private void OnFileListPointer(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(_fileList).Properties.IsRightButtonPressed) return;
        _fileList.SelectedItem = (e.Source as Visual)?.FindAncestorOfType<ListBoxItem>(includeSelf: true)?.DataContext; // beside the rows the menu belongs to the folder itself
    }

    internal void SelectFilePath(string path)
    {
        if (_fileTree is not { } tree) return;
        int index = tree.IndexOf(path);
        if (index < 0) return;
        _fileList.SelectedIndex = index;
        _fileList.ScrollIntoView(index);
    }

    /// <summary>The folder a new file goes into: the selected folder, the folder of the selected file, or the root.</summary>
    private string TargetDirectory() => SelectedFileRow is { } row ? row.Entry.IsDirectory ? row.Entry.Path : Path.GetDirectoryName(row.Entry.Path)! : _fileTree!.Root;
}
