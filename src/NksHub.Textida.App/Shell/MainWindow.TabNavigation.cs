namespace NksHub.Textida.App.Shell;

internal sealed partial class MainWindow
{
    internal void TogglePin(DocTab tab)
    {
        if (tab.Group is not { } group || tab.Doc.IsResults || tab.Doc.IsVirtual) return;
        group.SetPinned(tab, !tab.IsPinned);
        RefreshDocList();
        _app.SessionChanged();
    }

    private void KeepTab(DocTab tab)
    {
        if (!tab.IsPreview) return;
        tab.IsPreview = false;
        tab.Group?.Refresh();
        RefreshDocList();
        _app.SessionChanged();
    }

    internal void PreviewLocalFile(string path)
    {
        // Only a new local view may replace a preview. Open it first so a failed read leaves the previous tab intact.
        var existing = Tabs.FirstOrDefault(t => string.Equals(t.Path ?? t.Doc.AssemblyPath, path, PathComparison));
        if (existing is not null)
        {
            SelectTab(existing);
            _fileList.Focus();
            return;
        }
        var previous = _activeGroup.Tabs.FirstOrDefault(t => t.IsPreview);
        DocTab? tab;
        try { tab = JumpToFile(path, null); }
        catch (UnauthorizedAccessException ex) { SetStatusMessage(ex.Message); return; }
        if (tab?.Group is not { } group || !IsPlainDocument(tab.Doc) || tab.Doc.HasUnsavedWork || tab.Doc.RemoteCopy is not null) return;
        tab.IsPreview = true;
        if (previous is { IsPreview: true } && previous.Group == group)
        {
            if (!previous.IsPinned && previous.Doc.Views.Count == 1 && !previous.Doc.HasUnsavedWork &&
                previous.Bar is null && CanMoveToNewWindow(previous))
                RemoveTab(previous, untrack: true);
            else KeepTab(previous);
        }
        group.Refresh();
        RefreshDocList();
        _fileList.Focus();
    }

    private void RefreshFolderHints()
    {
        var comparer = StringComparer.FromComparison(PathComparison);
        var changed = new HashSet<TabGroup>();
        foreach (var sameName in Tabs.GroupBy(t => t.Title, comparer))
        {
            var folders = sameName.Select(Parent).OfType<string>().Distinct(comparer).ToArray();
            foreach (var tab in sameName)
            {
                string? hint = folders.Length > 1 && Parent(tab) is { } dir ? UniqueSuffix(dir, folders) : null;
                if (tab.FolderHint == hint) continue;
                tab.FolderHint = hint;
                if (tab.Group is { } group) changed.Add(group);
            }
        }
        foreach (var group in changed) group.Refresh();

        static string? Parent(DocTab t) => t.Path is { } path && t.Doc.RemoteCopy is null && IsPlainDocument(t.Doc)
            ? Path.GetDirectoryName(path) : null;
    }

    private static string UniqueSuffix(string directory, string[] folders)
    {
        int start = directory.Length;
        while (start > 0)
        {
            start = directory.LastIndexOf(Path.DirectorySeparatorChar, start - 1);
            if (start < 0 || start == directory.Length - 1) break;
            string suffix = directory[start..];
            if (!folders.Any(f => !f.Equals(directory, PathComparison) && f.EndsWith(suffix, PathComparison)))
                return suffix[1..];
        }
        return directory;
    }
}
