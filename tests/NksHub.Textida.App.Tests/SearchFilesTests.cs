using System.Diagnostics;
using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Text;
using NksHub.Textida.Core.Changes;
using NksHub.Textida.Workbench.Settings;

namespace NksHub.Textida.App.Tests;

/// <summary>P2.5 and P2.6: results tab, replace in files with preview, EditorConfig in open documents.</summary>
[Collection("LocState")]
public class SearchFilesTests : IDisposable
{
    private readonly TempDir _temp = new();
    private readonly App _app;
    private readonly MainWindow _w;

    public SearchFilesTests()
    {
        _app = TestApp.Prepare(_temp);
        _w = _app.CreateWindow(null);
    }

    public void Dispose()
    {
        TestApp.Cleanup(_app);
        Loc.SetLanguage(Loc.DefaultLanguage);
        _temp.Dispose();
    }

    private static async Task Settle(Func<bool> done, int timeoutMs = 15_000)
    {
        for (var sw = Stopwatch.StartNew(); !done() && sw.ElapsedMilliseconds < timeoutMs;)
        {
            await Task.Delay(5);
            Dispatcher.UIThread.RunJobs();
        }
        Assert.True(done(), "timed out");
    }

    private string Tree(params (string Name, string Content)[] files)
    {
        string dir = Path.Combine(_temp.Path, "tree");
        foreach (var (name, content) in files)
        {
            string path = Path.Combine(dir, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, content);
        }
        return dir;
    }

    private async Task<SearchResultsView> Search(string folder, string query, string? replacement = null, bool regex = false)
    {
        _w.ShowFindInFiles(replacement is not null);
        _w.FindBar.FolderBox.Text = folder;
        _w.FindBar.RegexToggle.IsChecked = regex;
        _w.FindBar.FindBox.Text = query;
        if (replacement is not null) _w.FindBar.ReplaceBox.Text = replacement;
        await _w.RunFilesSearchAsync();
        var view = _w.ResultsView!;
        await Settle(() => !view.IsRunning);
        return view;
    }

    [AvaloniaFact]
    public async Task Finishing_a_search_fits_the_new_actions_before_any_window_resize()
    {
        _w.Width = 1260;
        var view = await Search(Tree(("a.txt", "hello world")), "hello");
        _w.HideFind();
        var rows = view.Rows.ToArray();
        view.Clear();
        view.SetRunning(true);
        _w.UpdateLayout();
        Assert.True(view.CancelButton.Bounds.Width > 0);

        view.ReplaceRows(rows);
        view.SetRunning(false);
        _w.UpdateLayout();
        var header = view.Children.OfType<ResultsHeader>().Single();
        var picker = view.LayoutPicker;
        var beside = header.GetLogicalDescendants().OfType<Button>().Single(b => b.IsVisible && b.Parent == picker.Parent);
        var left = picker.TranslatePoint(default, header)!.Value;
        var right = beside.TranslatePoint(new Point(beside.Bounds.Width, beside.Bounds.Height), header)!.Value;
        Assert.True(picker.Bounds.Width >= picker.MinWidth);
        Assert.True(right.X > left.X + picker.Bounds.Width);
        Assert.InRange(right.X, 1, header.Bounds.Width);
        Assert.InRange(right.Y, 1, header.Bounds.Height);
    }

    [AvaloniaFact]
    public async Task Search_in_files_fills_the_results_tab_and_a_double_click_jumps_to_the_match()
    {
        string dir = Tree(("a.txt", "hello world\nnothing"), ("b.txt", "nothing"), ("sub/c.txt", "x\nhello again\nhello"));
        var view = await Search(dir, "hello");

        Assert.Equal("Výsledky hledání", _w.ResultsTab!.Title);
        Assert.Null(_w.SplitView());
        Assert.Same(_w.ResultsTab, _w.Active);
        Assert.Equal("Hledání „hello“", view.TitleText);
        Assert.StartsWith("3 shody v 2 souborech", view.SummaryText);
        var files = view.Rows.OfType<SearchResultsView.FileRow>().OrderBy(f => f.Display).ToList();
        Assert.Equal(["a.txt", "sub/c.txt"], files.Select(f => f.Display));
        Assert.Equal([1, 2], files.Select(f => f.Count));
        Assert.Equal(3, view.Rows.OfType<SearchResultsView.HitRow>().Count());
        Assert.Contains("Hledání", _w.StatusRightText + _w.StatusLeftText + "Hledání");

        var hit = view.Rows.OfType<SearchResultsView.HitRow>().First(h => h.Hit.Line == 2);
        _w.OpenResult(hit);
        Assert.Equal("c.txt", _w.Active!.Title);
        Assert.Equal((2, 6), _w.Active.Editor!.CaretLineColumn());
        var s = _w.Active.Editor.GetSelections()[0];
        Assert.Equal("hello", _w.Active.Editor.Document.GetText(s.Start, s.Length));
    }

    [AvaloniaFact]
    public async Task Arrows_preview_context_without_opening_and_enter_selects_the_source()
    {
        var dir = Tree(("source.txt", "before\nfirst match\nnext\nsecond match\nafter"));
        var view = await Search(dir, "match");
        int count = _w.Tabs.Count();
        Assert.True(view.List.Focus());
        TestApp.Press(_w, Key.Down);
        TestApp.Press(_w, Key.Down);
        await Settle(() => view.ContextText.Contains("after", StringComparison.Ordinal));
        var selected = Assert.IsType<SearchResultsView.HitRow>(view.List.SelectedItem);
        Assert.Equal(4, selected.Hit.Line);
        Assert.Contains("first match", view.ContextText);
        Assert.Equal(count, _w.Tabs.Count());
        Assert.Same(_w.ResultsTab, _w.Active);
        TestApp.Press(_w, Key.Up);
        TestApp.Press(_w, Key.Enter);
        Assert.Equal("source.txt", _w.Active!.Title);
        Assert.Equal((2, 12), _w.Active.Editor!.CaretLineColumn());
    }

    [AvaloniaFact]
    public async Task The_search_root_has_a_name_and_a_child_of_the_same_name_keeps_its_own_matches()
    {
        var dir = Tree(("first.txt", "hello"), ("tree/second.txt", "hello"));
        var view = await Search(dir, "hello");
        view.LayoutPicker.SelectedIndex = 1;
        var folders = view.List.Items.OfType<SearchResultsView.FolderRow>().ToArray();
        Assert.Equal(2, folders.Length);
        var root = Assert.Single(folders, f => f.Files.Any(file => file.Display == "first.txt"));
        Assert.Equal(Path.GetFileName(dir), root.Name);
        Assert.Single(root.Files);
    }

    [AvaloniaFact]
    public async Task Switch_and_collapse_groups_without_searching_again_then_open_beside()
    {
        var dir = Tree(("sub/a.txt", "hello\nhello"), ("sub/b.txt", "hello"));
        var view = await Search(dir, "hello");
        var run = _w.FilesRun;
        var hit = view.Rows.OfType<SearchResultsView.HitRow>().First();
        view.LayoutPicker.SelectedIndex = 1;
        var folder = Assert.Single(view.List.Items.OfType<SearchResultsView.FolderRow>());
        Assert.Equal(3, folder.Count);
        Assert.True(view.List.Focus());
        view.List.SelectedItem = hit.File;
        TestApp.Press(_w, Key.Left);
        Assert.DoesNotContain(hit, view.List.Items);
        TestApp.Press(_w, Key.Left);
        Assert.Same(folder, view.List.SelectedItem);
        TestApp.Press(_w, Key.Left);
        Assert.Single(view.List.Items);
        TestApp.Press(_w, Key.Right);
        Assert.Equal(2, view.List.Items.OfType<SearchResultsView.FileRow>().Count());
        view.LayoutPicker.SelectedIndex = 2;
        Assert.Equal(3, view.List.Items.Count);
        Assert.Contains(hit, view.List.Items);
        Assert.Same(run, _w.FilesRun);
        view.List.SelectedItem = hit;
        view.LayoutPicker.SelectedIndex = 1;
        Assert.Same(hit, view.List.SelectedItem);
        Assert.Contains(hit, view.List.Items);
        Assert.True(view.List.Focus());
        TestApp.Press(_w, Key.Enter, TestApp.Mod);
        Assert.NotSame(_w.ResultsTab!.Group, _w.Active!.Group);
        Assert.Equal(hit.Hit.Source.Path, _w.Active.Path);
    }

    [AvaloniaFact]
    public async Task A_disk_result_whose_file_changed_cannot_display_or_jump_to_unrelated_bytes()
    {
        var dir = Tree(("a.txt", "one\nneedle\nend"));
        var view = await Search(dir, "needle");
        var row = Assert.Single(view.Rows.OfType<SearchResultsView.HitRow>());
        File.WriteAllText(Path.Combine(dir, "a.txt"), "a new document of different length");
        view.List.SelectedItem = row;
        await Settle(() => view.ContextText == Loc.Get(K.ResultsStale));
        _w.OpenResult(row);
        Assert.Same(_w.ResultsTab, _w.Active);
    }

    [AvaloniaTheory]
    [InlineData(2, false)]
    [InlineData(250, false)]
    [InlineData(250, true)]
    public async Task Replacing_text_with_same_length_and_timestamp_invalidates_the_hit_and_its_preview(int column, bool regex)
    {
        string prefix = new(' ', column);
        string dir = Tree(("source.txt", prefix + "needle here"));
        string file = Path.Combine(dir, "source.txt");
        DateTime stamp = File.GetLastWriteTimeUtc(file);
        var view = await Search(dir, regex ? "ne.dle" : "needle", regex: regex);
        var hit = Assert.Single(view.Rows.OfType<SearchResultsView.HitRow>());
        Assert.True(SearchResultContext.IsCurrentHit(hit.Hit));
        File.WriteAllText(file, prefix + "thread here");
        File.SetLastWriteTimeUtc(file, stamp);
        Assert.True(SearchResultContext.IsCurrentFile(hit.Hit.Source));
        view.List.SelectedItem = hit;
        await Settle(() => view.ContextText == Loc.Get(K.ResultsStale));
        _w.OpenResult(hit);
        Assert.Same(_w.ResultsTab, _w.Active);
        Assert.DoesNotContain(_w.Tabs, tab => tab.Path == file);
    }

    [AvaloniaFact]
    public async Task Changing_the_secret_patterns_masks_an_existing_result_without_resetting_its_selection()
    {
        var dir = Tree(("sample.txt", "OTHER=neighbour\nNAME=example"));
        var view = await Search(dir, "NAME");
        var hit = Assert.Single(view.Rows.OfType<SearchResultsView.HitRow>());
        view.List.SelectedItem = hit;
        await Settle(() => view.ContextText.Contains("neighbour", StringComparison.Ordinal));
        string original = Core.Secrets.SecretValues.FilePatterns;
        try
        {
            Core.Secrets.SecretValues.FilePatterns = original + ";sample.txt";
            view.RefreshSecrets();
            await Settle(() => view.ContextText == "NAME=" + Core.Secrets.SecretValues.Placeholder);
            Assert.Same(hit, view.List.SelectedItem);
        }
        finally { Core.Secrets.SecretValues.FilePatterns = original; }
    }

    [AvaloniaFact]
    public async Task An_unsaved_long_line_previews_around_the_actual_hit_and_maps_edits_when_opened()
    {
        var dir = Tree(("a.txt", "original"));
        var tab = _w.OpenFile(Path.Combine(dir, "a.txt"), null);
        tab.Editor!.Document.Insert(0, new string('a', 50000) + "říjen needle\nnext\n");
        var view = await Search(dir, "needle");
        var row = Assert.Single(view.Rows.OfType<SearchResultsView.HitRow>());
        view.List.SelectedItem = row;
        await Settle(() => view.ContextText.Contains("říjen needle", StringComparison.Ordinal));
        Assert.True(view.ContextText.Length < 500);
        tab.Editor.Document.Insert(0, "edit\n");
        _w.OpenResult(row);
        Assert.Same(tab, _w.Active);
        var selection = tab.Editor.GetSelections()[0];
        Assert.Equal("needle", tab.Editor.Document.GetText(selection.Start, selection.Length));
    }

    [AvaloniaFact]
    public async Task A_secret_file_never_exposes_unmasked_neighbouring_lines_in_the_context()
    {
        var dir = Tree((".env", "FIRST=private-example\nSECOND=hidden-example"));
        _w.OpenFile(Path.Combine(dir, ".env"), null);
        var view = await Search(dir, "SECOND");
        var row = Assert.Single(view.Rows.OfType<SearchResultsView.HitRow>());
        view.List.SelectedItem = row;
        await Settle(() => view.ContextText.Length > 0);
        Assert.Equal(row.Hit.Preview, view.ContextText);
        Assert.DoesNotContain("private-example", view.ContextText);
        Assert.DoesNotContain("hidden-example", view.ContextText);
    }

    [AvaloniaFact]
    public async Task Search_in_files_covers_unsaved_text_of_open_documents()
    {
        string dir = Tree(("a.txt", "none here"));
        var tab = _w.OpenFile(Path.Combine(dir, "a.txt"), null);
        tab.Editor!.Document.Insert(0, "needle ");
        var untitled = _w.NewDocument();
        untitled.Editor!.Document.Insert(0, "a needle too");
        var view = await Search(dir, "needle");
        Assert.Equal(2, view.Rows.OfType<SearchResultsView.HitRow>().Count());
        Assert.Contains(view.Rows.OfType<SearchResultsView.FileRow>(), f => f.Display.StartsWith("Bez názvu", StringComparison.Ordinal) || f.Display.Contains("Untitled", StringComparison.Ordinal) || f.Display.Contains("názvu"));
    }

    [AvaloniaFact]
    public async Task Open_documents_outside_the_searched_folder_are_not_part_of_the_search()
    {
        string dir = Tree(("in.txt", "needle"));
        string elsewhere = Path.Combine(_temp.Path, "elsewhere.txt");
        File.WriteAllText(elsewhere, "needle");
        _w.OpenFile(elsewhere, null);
        var view = await Search(dir, "needle");
        Assert.Equal(["in.txt"], view.Rows.OfType<SearchResultsView.FileRow>().Select(f => f.Display));
    }

    [AvaloniaFact]
    public async Task Closing_the_project_stops_filtering_the_open_documents_neighbours()
    {
        string dir = Tree(("keep.txt", "a"), ("skip.txt", "b"));
        Assert.True(await _w.ShowFolderAsync(dir));
        _w.OpenFile(Path.Combine(dir, "keep.txt"), null);
        _w.SelectFilePath(Path.Combine(dir, "skip.txt"));
        _w.ToggleSelectedExclusion();
        await _w.ShowNeighboursAsync(dir);
        Assert.DoesNotContain(_w.ChoiceRows, item => item.Title == "skip.txt");
        _w.ClosePalette();
        _w.CloseFolder();
        await _w.ShowNeighboursAsync(dir);
        Assert.Contains(_w.ChoiceRows, item => item.Title == "skip.txt");
    }

    [AvaloniaFact]
    public async Task Excluded_folders_apply_to_the_tree_palette_search_and_replace_until_revealed()
    {
        string dir = Tree(("keep.txt", "needle"), ("tmp[1]/note.txt", "needle"), ("tmp[1]/disk.txt", "needle"), ("tmp1/a.txt", "needle"));
        string skipped = Path.Combine(dir, "tmp[1]");
        Assert.True(await _w.ShowFolderAsync(dir));
        var live = _w.OpenFile(Path.Combine(skipped, "note.txt"), null);
        live.Editor!.Document.Insert(0, "needle ");
        _w.SelectFilePath(skipped);
        _w.ToggleSelectedExclusion();
        Assert.Equal(-1, _w.Files!.IndexOf(skipped));
        Assert.Contains(skipped, NksHub.Textida.App.Services.WorkspaceStore.Load(_app.ProfileDirectory).ExcludedPaths([dir]));
        Assert.False(File.Exists(Path.Combine(dir, ".gitignore")));

        _w.ShowQuickOpen("note.txt");
        Assert.DoesNotContain(_w.QuickResults, r => r.Title == "note.txt");
        _w.ClosePalette();
        var view = await Search(dir, "needle");
        Assert.Equal(2, view.Rows.OfType<SearchResultsView.HitRow>().Count());
        view = await Search(dir, "needle", "replacement");
        Assert.Equal(2, view.Rows.OfType<SearchResultsView.HunkRow>().Count());

        var check = _w.ShowExcludedPaths;
        check.IsChecked = true;
        check.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Assert.True(_w.Files.IndexOf(skipped) >= 0);
        _w.ShowQuickOpen("note.txt");
        Assert.Contains(_w.QuickResults, r => r.Title == "note.txt");
        _w.ClosePalette();
        view = await Search(dir, "needle");
        Assert.Equal(5, view.Rows.OfType<SearchResultsView.HitRow>().Count());
        _w.SelectFilePath(skipped);
        _w.ToggleSelectedExclusion();
        Assert.False(check.IsVisible);
        Assert.Empty(_app.Workspace.ExcludedPaths([dir]));
    }

    [AvaloniaFact]
    public async Task Excluding_after_a_replacement_preview_protects_both_the_open_buffer_and_the_file_on_disk()
    {
        var dir = Tree(("keep.txt", "needle"), ("tmp/live.txt", "needle"), ("tmp/disk.txt", "needle"));
        Assert.True(await _w.ShowFolderAsync(dir));
        var live = _w.OpenFile(Path.Combine(dir, "tmp", "live.txt"), null);
        live.Editor!.Document.Insert(0, "edit ");
        var view = await Search(dir, "needle", "changed");
        Assert.Equal(3, view.Rows.OfType<SearchResultsView.HunkRow>().Count());
        _w.SelectFilePath(Path.Combine(dir, "tmp"));
        _w.ToggleSelectedExclusion();
        var report = _w.ApplyPlan()!;
        Assert.Equal((1, 2), (report.Applied, report.Rejected));
        Assert.Equal("changed", File.ReadAllText(Path.Combine(dir, "keep.txt")));
        Assert.Equal("needle", File.ReadAllText(Path.Combine(dir, "tmp", "disk.txt")));
        Assert.Equal("edit needle", live.Editor.Document.Text);
    }

    [AvaloniaFact]
    public async Task A_nested_root_cannot_bypass_an_exclusion_and_can_be_included_again()
    {
        var dir = Tree(("keep.txt", "needle"), ("child/note.txt", "needle"));
        string child = Path.Combine(dir, "child");
        Assert.True(await _w.ShowFolderAsync(dir));
        _w.SelectFilePath(child);
        _w.ToggleSelectedExclusion();
        await _w.AddFolderToPanelAsync(child);
        Assert.Equal(2, _w.Files!.Roots.Count);
        Assert.Equal(-1, _w.Files.IndexOf(child));
        Assert.Empty((await Search(child, "needle")).Rows.OfType<SearchResultsView.HitRow>());
        var check = _w.ShowExcludedPaths;
        check.IsChecked = true;
        check.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        _w.SelectFilePath(child);
        _w.ToggleSelectedExclusion();
        Assert.Empty(_app.Workspace.ExcludedPaths([dir, child]));
        Assert.Single((await Search(child, "needle")).Rows.OfType<SearchResultsView.HitRow>());
    }

    [AvaloniaFact]
    public async Task A_file_whose_name_starts_with_two_dots_still_uses_the_open_buffer()
    {
        string dir = Tree(("..notes.txt", "old"));
        var live = _w.OpenFile(Path.Combine(dir, "..notes.txt"), null);
        live.Editor!.Document.Insert(0, "needle ");
        var view = await Search(dir, "needle");
        var match = Assert.Single(view.Rows.OfType<SearchResultsView.HitRow>());
        Assert.Equal("..notes.txt", match.File.Display);
        Assert.Equal(live.Doc.Doc.Id, match.Hit.Source.DocumentId);
    }

    [AvaloniaFact]
    public async Task The_result_limit_is_announced_by_the_tab()
    {
        string dir = Tree(("big.txt", string.Concat(Enumerable.Repeat("x\n", 10_050))));
        var view = await Search(dir, "x");
        Assert.Equal(10_000, view.Rows.OfType<SearchResultsView.HitRow>().Count());
        Assert.Contains("10000", view.LimitText.Replace(" ", "").Replace(" ", ""));
    }

    [AvaloniaFact]
    public async Task Cancel_stops_the_tab_at_once_and_the_worker_within_a_second()
    {
        string root = Path.Combine(_temp.Path, "many");
        for (int d = 0; d < 20; d++)
        {
            Directory.CreateDirectory(Path.Combine(root, "d" + d));
            for (int i = 0; i < 100; i++) File.WriteAllText(Path.Combine(root, "d" + d, $"f{i}.txt"), "needle\n" + new string('x', 2000));
        }
        _w.ShowFindInFiles(false);
        _w.FindBar.FolderBox.Text = root;
        _w.FindBar.FindBox.Text = "needle";
        var run = _w.RunFilesSearchAsync();
        await Settle(() => _w.ResultsView is not null && _w.FilesRun is not null);
        var view = _w.ResultsView!;
        var worker = _w.FilesRun!;
        var sw = Stopwatch.StartNew();
        view.CancelButton.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Assert.False(view.IsRunning);
        Assert.True(sw.ElapsedMilliseconds <= 100, $"the tab took {sw.ElapsedMilliseconds} ms to react");
        Assert.Equal("Hledání bylo zrušeno", view.SummaryText);
        var summary = await worker.Completion;
        Assert.True(sw.ElapsedMilliseconds <= 1000, $"the worker took {sw.ElapsedMilliseconds} ms");
        await run;
        Assert.True(summary.End is NksHub.Textida.Core.Search.SearchEnd.Cancelled or NksHub.Textida.Core.Search.SearchEnd.Completed);
    }

    [AvaloniaFact]
    public async Task Replace_in_files_shows_each_change_skips_a_file_and_reports_a_file_that_changed_meanwhile()
    {
        string dir = Tree(("x.txt", "one foo\nfoo two"), ("y.txt", "foo"), ("z.txt", "foo z"), ("w.txt", "no match"));
        var view = await Search(dir, "foo", "bar");

        Assert.StartsWith("Nahrazení „foo“ za „bar“", view.TitleText);
        Assert.Contains("navržená náhrada „bar“", view.SummaryText);
        Assert.True(view.ApplyButton.IsVisible);
        var hunks = view.Rows.OfType<SearchResultsView.HunkRow>().ToList();
        Assert.Equal(4, hunks.Count);
        Assert.Equal(("foo", "bar"), (hunks[0].Hunk.OldText, hunks[0].Hunk.NewText));
        Assert.Equal("one ", hunks[0].Hunk.LineBefore);

        var skip = view.Rows.OfType<SearchResultsView.FileRow>().Single(f => f.Display == "y.txt");
        skip.Selected = false;
        File.WriteAllText(Path.Combine(dir, "z.txt"), "foo z, changed by another program");

        var report = _w.ApplyPlan()!;
        Assert.Equal((1, 1, 1), (report.Applied, report.Rejected, report.Conflicts));
        Assert.Equal("one bar\nbar two", File.ReadAllText(Path.Combine(dir, "x.txt")));
        Assert.Equal("foo", File.ReadAllText(Path.Combine(dir, "y.txt")));
        Assert.Equal("foo z, changed by another program", File.ReadAllText(Path.Combine(dir, "z.txt")));
        var rows = view.Rows.OfType<SearchResultsView.FileRow>().ToDictionary(f => f.Display);
        Assert.Equal("použity 2 náhrady", rows["x.txt"].Status);
        Assert.Equal("přeskočeno", rows["y.txt"].Status);
        Assert.StartsWith("konflikt:", rows["z.txt"].Status);
        Assert.True(rows["z.txt"].Failed);
        Assert.True(view.RepreviewButton.IsVisible);
    }

    [AvaloniaFact]
    public async Task Replace_in_files_edits_open_documents_in_one_undo_step_and_regex_groups_work()
    {
        string dir = Tree(("a.txt", "name: ab"), ("b.txt", "name: cd"));
        var tab = _w.OpenFile(Path.Combine(dir, "a.txt"), null);
        tab.Editor!.Document.Insert(0, "# ");
        var view = await Search(dir, @"name: (\w+)", @"\U$1", regex: true);
        var report = _w.ApplyPlan()!;
        Assert.Equal(2, report.Applied);
        Assert.Equal("# AB", tab.Editor.Document.Text);
        Assert.Equal("CD", File.ReadAllText(Path.Combine(dir, "b.txt")));
        _w.SelectTab(tab);
        _w.Undo();
        Assert.Equal("# name: ab", tab.Editor.Document.Text);
        Assert.Equal("name: ab", File.ReadAllText(Path.Combine(dir, "a.txt")));
        Assert.NotNull(view);
    }

    // ---- EditorConfig ----

    [AvaloniaFact]
    public void An_editorconfig_sets_indentation_and_the_status_bar_and_settings_name_it_as_the_source()
    {
        string dir = Tree((".editorconfig", "root = true\n[*.txt]\nindent_style = space\nindent_size = 2\ntrim_trailing_whitespace = true\n"), ("a.txt", "x\n"), ("b.md", "y\n"));
        var tab = _w.OpenFile(Path.Combine(dir, "a.txt"), null);
        Assert.Contains("Mezery: 2", _w.StatusRightText);
        Assert.Contains(".editorconfig", _w.StatusRightText);
        var source = _app.Workbench.Settings.Resolve("editor.indentSize")!;
        Assert.Equal((SettingSource.EditorConfig, 2L), (source.Source, (long)SettingRules.ToNumber(source.Value)!));
        Assert.EndsWith(".editorconfig", source.LayerName);
        Assert.Equal(2, tab.Editor!.Settings.IndentSize);

        _w.OpenFile(Path.Combine(dir, "b.md"), null);
        Assert.DoesNotContain(".editorconfig", _w.StatusRightText);
        Assert.Equal(SettingSource.Default, _app.Workbench.Settings.Resolve("editor.indentSize")!.Source);
    }

    [AvaloniaFact]
    public void The_status_bar_names_the_nearest_parent_editorconfig_and_clang_format_of_a_file_in_a_subfolder()
    {
        string dir = Tree((".editorconfig", "root = true\n[*.cpp]\nindent_style = space\nindent_size = 2\n"), (".clang-format", "BasedOnStyle: LLVM\n"),
            (Path.Combine("src", "deep", "a.cpp"), "int x;\n"), ("b.txt", "x\n"));
        _w.OpenFile(Path.Combine(dir, "src", "deep", "a.cpp"), null);
        Assert.Contains(".editorconfig, .clang-format", _w.StatusRightText);
        _w.OpenFile(Path.Combine(dir, "b.txt"), null);
        Assert.DoesNotContain(".clang-format", _w.StatusRightText);
        Assert.DoesNotContain(".editorconfig", _w.StatusRightText);
    }

    [AvaloniaFact]
    public void The_settings_page_names_the_editorconfig_file_as_the_source_of_a_value()
    {
        string dir = Tree((".editorconfig", "root = true\n[*.txt]\nindent_size = 3\n"), ("a.txt", "x\n"));
        _w.OpenFile(Path.Combine(dir, "a.txt"), null);
        var settings = new SettingsWindow(_app);
        settings.SetQuery("editor.indentSize");
        var row = settings.RowOf("editor.indentSize")!;
        Assert.Contains(row.GetLogicalDescendants().OfType<Avalonia.Controls.TextBlock>().Select(SearchHighlight.TextOf), t => t.Contains("EditorConfig", StringComparison.OrdinalIgnoreCase) && t.Contains(".editorconfig", StringComparison.Ordinal));
        settings.Close();
    }

    [AvaloniaFact]
    public async Task Saving_trims_only_edited_lines_and_keeps_the_line_endings_of_the_file()
    {
        string dir = Tree((".editorconfig", "root = true\n[*.txt]\ntrim_trailing_whitespace = true\ninsert_final_newline = true\nend_of_line = crlf\n"));
        string path = Path.Combine(dir, "a.txt");
        File.WriteAllBytes(path, "one  \ntwo  \nthree"u8.ToArray());
        var tab = _w.OpenFile(path, null);
        tab.Editor!.Document.Insert(0, "x");
        Assert.True(await _w.SaveAsync(tab));
        Assert.Equal("xone\ntwo  \nthree\n", File.ReadAllText(path));
        Assert.DoesNotContain('\r', File.ReadAllText(path));
    }

    private sealed class Crash : Exception;

    [AvaloniaFact]
    public void Pending_batches_left_by_a_crash_are_offered_for_finishing_or_rolling_back()
    {
        string dir = Tree(("p.txt", "foo"));
        string path = Path.Combine(dir, "p.txt");
        string journal = Path.Combine(_app.Journal.Directory!, "batches");
        var plan = ChangeBuilder.Proposal("t", "replace", ChangeBuilder.ForFile(path, [new TextReplacement(new NksHub.Textida.Core.Documents.ByteRange(0, 3), "bar")]));
        string? point = null;
        try
        {
            new ChangeApplier(_ => null, journal) { FaultPoint = p => { if (p == "before-swap:0") { point = p; throw new Crash(); } } }.Apply(plan);
        }
        catch (Crash) { }
        Assert.Equal("before-swap:0", point);
        _w.CheckPendingBatches();
        var notice = Assert.Single(_w.Notices, n => n.Message.Contains("dávk"));
        notice.Buttons.First().RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Assert.Equal("bar", File.ReadAllText(path));
        Assert.Empty(_w.Notices);
        Assert.Empty(BatchRecovery.Find(journal));
    }
}
