using Avalonia;
using Avalonia.Controls;
using NksHub.Textida.App.Text;
using NksHub.Textida.Core.Documents;
using NksHub.Textida.Core.Files;

namespace NksHub.Textida.App.Shell;

internal sealed partial class MainWindow
{
    private readonly CheckBox _showExcluded = new() { Margin = new Thickness(8, 2, 8, 6), IsVisible = false };
    private ProjectExclusions _excludedPaths = ProjectExclusions.None;
    internal CheckBox ShowExcludedPaths => _showExcluded;

    internal void ToggleSelectedExclusion()
    {
        if (_fileTree is not { } tree || SelectedFileRow is not { } row) return;
        string path = row.Entry.Path;
        // A nested project root may already own the exclusion even when the parent is listed first.
        var root = tree.Roots.FirstOrDefault(r => _app.Workspace.ExcludedPaths([r]).Any(p => string.Equals(p, path, PathComparison)));
        if (root is null)
        {
            if (tree.Roots.Any(r => string.Equals(r, path, PathComparison))) return;
            root = tree.Roots.Where(r => PathMove.IsInside(path, r)).MaxBy(r => r.Length);
            if (root is null) return;
        }
        try { _app.Workspace.ToggleExclusion(root, path); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            SetStatusMessage(Loc.Get(K.FilesErrorFailed, ("reason", e.Message)));
            return;
        }
        foreach (var window in _app.Windows)
            if (window.Files?.Contains(path) == true) window.RefreshExclusions();
    }

    private void RefreshExclusions()
    {
        if (_fileTree is not { } tree) return;
        _excludedPaths = new ProjectExclusions(_app.Workspace.ExcludedPaths(tree.Roots));
        _showExcluded.IsVisible = !_excludedPaths.IsEmpty;
        if (_excludedPaths.IsEmpty) _showExcluded.IsChecked = false;
        tree.Exclusions = _showExcluded.IsChecked == true ? ProjectExclusions.None : _excludedPaths;
        if (_showExcluded.IsChecked == true) SyncFileList(redraw: true);
        InvalidateWorkspaceIndex();
        if (IsPaletteOpen && _paletteMode == PaletteMode.Files) { EnsureWorkspaceIndex(); RefreshPalette(); }
    }
}
