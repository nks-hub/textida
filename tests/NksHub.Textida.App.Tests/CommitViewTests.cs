using System.Diagnostics;
using System.Text;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Text;
using NksHub.Textida.Workbench.Commands;

namespace NksHub.Textida.App.Tests;

/// <summary>P8.6.4: the commit panel. What the plugin does to a repository is tested with <c>GitPluginTests</c> on real repositories; here is what the panel shows of it and asks of it.</summary>
[Collection("LocState")]
public class CommitViewTests : IDisposable
{
    private readonly TempDir _temp = new();
    private readonly App _app;
    private readonly MainWindow _w;

    public CommitViewTests()
    {
        _app = TestApp.Prepare(_temp);
        _w = _app.CreateWindow(null);
        _w.Width = 1200;
        _w.Height = 800;
    }

    public void Dispose()
    {
        TestApp.Cleanup(_app);
        Loc.SetLanguage(Loc.DefaultLanguage);
        _temp.Dispose();
    }

    [AvaloniaFact]
    public void The_results_toolbar_wraps_below_the_summary_then_returns_to_the_right()
    {
        var title = new TextBlock { Text = "Project" };
        var summary = new TextBlock { Text = "Three files" };
        var buttons = Enumerable.Range(1, 4).Select(n => new Button { Content = $"Action {n}", Width = 96 }).ToArray();
        var header = new ResultsHeader(title, summary, buttons);
        foreach (int width in new[] { 980, 290, 980 })
        {
            header.Measure(new Size(width, 400));
            header.Arrange(new Rect(0, 0, width, header.DesiredSize.Height));
            Point At(Control control) => control.TranslatePoint(default, header)!.Value;
            Assert.All(buttons, b => Assert.InRange(At(b).X + b.Bounds.Width, 1, header.Bounds.Width));
            if (width == 290)
            {
                Assert.True(At(buttons[0]).Y >= At(summary).Y + summary.Bounds.Height);
                Assert.True(At(buttons[^1]).Y > At(buttons[0]).Y);
            }
            else Assert.True(At(buttons[0]).X >= At(title).X + title.Bounds.Width);
        }
    }

    private static async Task Pump(int milliseconds)
    {
        for (var sw = Stopwatch.StartNew(); sw.ElapsedMilliseconds < milliseconds;)
        {
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(10);
        }
    }

    private static async Task<bool> Eventually(Func<bool> condition, int milliseconds = 15_000)
    {
        for (var sw = Stopwatch.StartNew(); !condition() && sw.ElapsedMilliseconds < milliseconds;) await Pump(20);
        return condition();
    }

    private static byte[] U(string s) => Encoding.UTF8.GetBytes(s);

    /// <summary>A repository that is only a list of files and the calls made on it, standing in for the Git plugin.</summary>
    private sealed class Fake(string root)
    {
        public List<CommitEntry> Entries = [];
        public List<string> Messages = ["last message"];
        public string Branch = "main";
        public string? Upstream = "origin/main";
        public int Ahead = 2, Behind = 1;
        public bool HasCommits = true, CommitResult = true, ChecksResult = true;
        public readonly List<string> Calls = [];
        public readonly Dictionary<(string, bool), CommitBlob> Blobs = [];

        public CommitChanges Snapshot() => new(root, Branch, Upstream, Ahead, Behind, HasCommits, Entries.Count, [.. Entries], [.. Messages]);

        private static CommitEntry Staged(CommitEntry e, bool on) =>
            on ? new CommitEntry(e.Path, e.Untracked ? 'A' : e.Index == ' ' ? 'M' : e.Index, ' ', e.From, false)
               : new CommitEntry(e.Path, e.Index == 'A' ? '?' : ' ', e.Index == 'A' ? '?' : 'M', e.From, false);

        public CommitViewActions Actions => new(
            Read: () => Task.FromResult<CommitChanges?>(Snapshot()),
            Stage: (paths, unstage) =>
            {
                Calls.Add($"{(unstage ? "unstage" : "stage")} {string.Join(',', paths)}");
                Entries = [.. Entries.Select(e => paths.Contains(e.Path) ? Staged(e, !unstage) : e)];
                return Task.CompletedTask;
            },
            StageHunk: (file, unstage, line) =>
            {
                Calls.Add($"hunk {file} {(unstage ? "unstage" : "stage")} {line}");
                return Task.FromResult(true);
            },
            Blob: (file, head) => Task.FromResult<CommitBlob?>(Blobs.TryGetValue((file, head), out var blob) ? blob : new CommitBlob(false, false, [])),
            Commit: (message, amend) =>
            {
                Calls.Add($"commit {message}|{amend}");
                return Task.FromResult(CommitResult);
            },
            Push: () =>
            {
                Calls.Add("push");
                return Task.CompletedTask;
            },
            PreCommit: checks =>
            {
                Calls.Add($"checks save={checks.Save} format={checks.Format} [{string.Join(',', checks.Files)}]");
                return Task.FromResult(ChecksResult);
            });
    }

    private static CommitEntry Entry(string path, char index, char tree, bool conflict = false) => new(path, index, tree, null, conflict);

    [AvaloniaFact]
    public async Task Review_skips_sensitive_binary_large_and_missing_files_and_marks_a_shortened_preview()
    {
        Loc.SetLanguage("en");
        var repo = new Fake(_temp.Path);
        File.WriteAllText(Path.Combine(_temp.Path, ".env"), "private");
        File.WriteAllBytes(Path.Combine(_temp.Path, "file.bin"), [1, 0, 3]);
        File.WriteAllBytes(Path.Combine(_temp.Path, "large.txt"), new byte[Services.PluginLimits.GitChunkBytes + 1]);
        File.WriteAllLines(Path.Combine(_temp.Path, "many.txt"), Enumerable.Repeat("x", Services.PluginLimits.GitPeekMaxLines + 1));
        async Task<string> Message(string path)
        {
            var rows = await GitReviewFile.ReadAsync(_temp.Path, Entry(path, '?', '?'), repo.Actions, default);
            Assert.DoesNotContain(rows, r => r.Kind is GitReviewKind.Added or GitReviewKind.Removed or GitReviewKind.Context);
            return Assert.Single(rows, r => r.Kind == GitReviewKind.Note).Text;
        }
        Assert.Equal(Loc.Get(K.GitReviewHidden), await Message(".env"));
        Assert.Equal(Loc.Get(K.CommitBinary, ("file", "file.bin")), await Message("file.bin"));
        Assert.Equal(Loc.Get(K.CommitTooLarge, ("file", "large.txt")), await Message("large.txt"));
        Assert.Equal(Loc.Get(K.GitReviewUnavailable), await Message("../outside.txt"));
        Assert.Equal(Loc.Get(K.GitReviewUnavailable), await Message("missing.txt"));
        var preview = await GitReviewFile.ReadAsync(_temp.Path, Entry("many.txt", '?', '?'), repo.Actions, default);
        Assert.Equal(Services.PluginLimits.GitPeekMaxLines, preview.Count(r => r.Kind == GitReviewKind.Added));
        Assert.Equal(Loc.Get(K.GitReviewCut, ("limit", Services.PluginLimits.GitPeekMaxLines)), preview[^1].Text);
        File.WriteAllText(Path.Combine(_temp.Path, "long.txt"), new string('x', 32_000));
        var single = await GitReviewFile.ReadAsync(_temp.Path, Entry("long.txt", '?', '?'), repo.Actions, default);
        Assert.EndsWith("…", Assert.Single(single, r => r.Kind == GitReviewKind.Added).Text);
        Assert.DoesNotContain(single, r => r.Kind == GitReviewKind.Removed);
        Assert.Empty(repo.Calls);
    }

    [AvaloniaTheory]
    [InlineData('R')]
    [InlineData('C')]
    public async Task A_work_tree_rename_or_copy_reads_the_original_index_path(char change)
    {
        var entry = new CommitEntry("new.txt", ' ', change, "old.txt", false);
        var repo = new Fake(_temp.Path);
        repo.Blobs[("old.txt", false)] = new CommitBlob(true, false, U("original\n"));
        File.WriteAllText(Path.Combine(_temp.Path, entry.Path), "edited\n");
        var rows = await GitReviewFile.ReadAsync(_temp.Path, entry, repo.Actions, default);
        Assert.Equal("original", Assert.Single(rows, r => r.Kind == GitReviewKind.Removed).Text);
        Assert.Equal("edited", Assert.Single(rows, r => r.Kind == GitReviewKind.Added).Text);

        var hidden = await GitReviewFile.ReadAsync(_temp.Path, entry with { From = ".env" }, repo.Actions, default);
        Assert.Equal(Loc.Get(K.GitReviewHidden), Assert.Single(hidden).Text);
    }

    [AvaloniaFact]
    public async Task Refresh_keeps_the_selected_change_and_follows_its_file_when_staged()
    {
        var first = Entry("first.txt", '?', '?');
        var second = Entry("second.txt", '?', '?');
        var repo = new Fake(_temp.Path) { Entries = [first, second] };
        File.WriteAllText(Path.Combine(_temp.Path, first.Path), "one\n");
        File.WriteAllText(Path.Combine(_temp.Path, second.Path), "two\nthree\n");
        using var review = new GitChangesView(_temp.Path, repo.Actions, (_, _) => Assert.Fail("Unexpected file open."));
        await review.ReloadAsync();
        review.List.SelectedItem = review.Rows.Single(r => r.Text == "three");
        File.WriteAllText(Path.Combine(_temp.Path, first.Path), "one\nmore\n");
        await review.ReloadAsync();
        Assert.Equal("three", Assert.IsType<GitReviewRow>(review.List.SelectedItem).Text);

        repo.Entries[1] = Entry(second.Path, 'A', ' ');
        repo.Blobs[(second.Path, false)] = new CommitBlob(true, false, U("two\nthree\n"));
        await review.ReloadAsync();
        var staged = Assert.IsType<GitReviewRow>(review.List.SelectedItem);
        Assert.Equal(repo.Entries[1], staged.Entry);
        Assert.Equal(GitReviewKind.File, staged.Kind);
        repo.Entries.RemoveAt(1);
        await review.ReloadAsync();
        Assert.Equal(first, Assert.IsType<GitReviewRow>(review.List.SelectedItem).Entry);
    }

    [AvaloniaFact]
    public async Task Refresh_does_not_move_to_the_staged_hunk_at_the_same_position()
    {
        var entry = Entry("partial.txt", 'M', 'M');
        var repo = new Fake(_temp.Path) { Entries = [entry] };
        repo.Blobs[(entry.Path, true)] = new CommitBlob(true, false, U("original\n"));
        repo.Blobs[(entry.Path, false)] = new CommitBlob(true, false, U("index\n"));
        File.WriteAllText(Path.Combine(_temp.Path, entry.Path), "working\n");
        using var review = new GitChangesView(_temp.Path, repo.Actions, (_, _) => Assert.Fail("Unexpected file open."));
        await review.ReloadAsync();
        var hunks = review.Rows.Where(r => r.Kind == GitReviewKind.Hunk).ToArray();
        Assert.Equal(2, hunks.Length);
        Assert.Equal(hunks[0].Text, hunks[1].Text);
        review.List.SelectedItem = hunks[1];
        await review.ReloadAsync();
        Assert.Same(review.Rows.Last(r => r.Kind == GitReviewKind.Hunk), review.List.SelectedItem);
    }

    [AvaloniaFact]
    public async Task A_staged_deletion_and_an_untracked_replacement_can_fold_independently()
    {
        var deleted = Entry("copy.txt", 'D', ' ');
        var added = Entry("copy.txt", '?', '?');
        var repo = new Fake(_temp.Path) { Entries = [deleted, added] };
        repo.Blobs[(deleted.Path, true)] = new CommitBlob(true, false, U("deleted content\n"));
        File.WriteAllText(Path.Combine(_temp.Path, added.Path), "replacement\n");
        using var review = new GitChangesView(_temp.Path, repo.Actions, (_, _) => Assert.Fail("Unexpected file open."));
        await review.ReloadAsync();
        Assert.Equal("@@ −1,1 +0,0 @@", Assert.Single(review.Rows, r => r.Kind == GitReviewKind.Hunk && r.Entry == deleted).Text);
        Assert.Equal("@@ −0,0 +1,1 @@", Assert.Single(review.Rows, r => r.Kind == GitReviewKind.Hunk && r.Entry == added).Text);
        review.List.SelectedItem = review.Rows.Single(r => r.Kind == GitReviewKind.Removed);
        Assert.False(review.Source.IsEnabled);
        review.Source.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        review.List.SelectedItem = review.Rows.Single(r => r.Kind == GitReviewKind.Added);
        Assert.True(review.Source.IsEnabled);
        review.Toggle(deleted);
        Assert.DoesNotContain(review.Rows, r => r.Kind == GitReviewKind.Removed);
        Assert.Contains(review.Rows, r => r.Kind == GitReviewKind.Added && r.Text == "replacement");
        review.Toggle(added);
        Assert.All(review.Rows, r => Assert.True(r.Folded));
        review.Toggle(deleted);
        Assert.Contains(review.Rows, r => r.Kind == GitReviewKind.Removed && r.Text == "deleted content");
        Assert.DoesNotContain(review.Rows, r => r.Kind == GitReviewKind.Added);
        Assert.Empty(repo.Calls);
    }

    /// <summary>The panel for a fake repository in the folder of the test, shown in a tab and filled.</summary>
    private async Task<(CommitView View, Fake Repo)> Open(params CommitEntry[] entries)
    {
        var repo = new Fake(_temp.Path) { Entries = [.. entries] };
        var view = new CommitView(_temp.Path, repo.Actions, () => _w.Options);
        _w.HostCommit(view);
        await view.ReloadAsync();
        await Pump(20);
        return (view, repo);
    }

    private static readonly CommitEntry[] Mixed =
    [
        Entry("a.txt", 'M', ' '), Entry("b.txt", 'M', 'M'), Entry("d.txt", ' ', 'M'), Entry("n.txt", '?', '?'), Entry("c.txt", 'U', 'U', conflict: true),
    ];

    [AvaloniaFact]
    public async Task The_panel_lists_conflicts_first_then_the_tracked_files_then_the_new_ones_with_the_state_of_each_box_and_row()
    {
        Loc.SetLanguage("en");
        var (view, _) = await Open(Mixed);

        Assert.Equal(["c.txt", "a.txt", "b.txt", "d.txt", "n.txt"], view.Files.Items.OfType<ListBoxItem>().Where(i => i.IsEnabled).Select(i => (AutomationProperties.GetName(i) ?? "").Split(',')[0]));
        Assert.Equal(["Changes (4)", "Unversioned files (1)"], view.GroupNames); // the new files are listed apart from the changes
        Assert.Equal(["Changes (4)", "c.txt", "a.txt", "b.txt", "d.txt", "Unversioned files (1)", "n.txt"],
            view.Files.Items.OfType<ListBoxItem>().Select(i => (AutomationProperties.GetName(i) ?? "").Split(',')[0]));
        Assert.True(view.CheckOf("a.txt")!.IsChecked);           // everything of it is in the index
        Assert.Null(view.CheckOf("b.txt")!.IsChecked);           // a part of it is
        Assert.False(view.CheckOf("d.txt")!.IsChecked);
        Assert.False(view.CheckOf("n.txt")!.IsChecked);
        Assert.False(view.CheckOf("c.txt")!.IsEnabled);          // a conflict is resolved first
        Assert.Equal("a.txt, staged: modified, in the commit", view.RowName("a.txt"));
        Assert.Equal("b.txt, staged: modified; not staged: modified, partly in the commit", view.RowName("b.txt"));
        Assert.Equal("n.txt, untracked, not in the commit", view.RowName("n.txt"));
        Assert.Equal("c.txt, conflict, not in the commit", view.RowName("c.txt"));
        Assert.Equal("Branch main", view.BranchText);
        Assert.Equal("tracks origin/main · 2 commits to push · 1 commit to pull", view.DistanceText);
        Assert.Equal("5 changed files, 2 in the commit.", view.SummaryText);
        Assert.Null(view.AllBox.IsChecked);
        Assert.Equal("Commit: " + Path.GetFileName(_temp.Path), _w.CommitTool.Title.Text);
        Assert.Equal(Loc.Get(K.A11yCommitPanel), AutomationProperties.GetName(view));
        Assert.Equal(Loc.Get(K.A11yCommitInclude, ("file", "a.txt")), AutomationProperties.GetName(view.CheckOf("a.txt")!));
        Assert.Equal(Loc.Get(K.A11yCommitMessage), AutomationProperties.GetName(view.MessageBox));
    }

    [AvaloniaFact]
    public async Task A_clean_repository_without_an_upstream_says_so()
    {
        Loc.SetLanguage("en");
        var repo = new Fake(_temp.Path) { Upstream = null, Ahead = 0, Behind = 0, Messages = [] };
        var view = new CommitView(_temp.Path, repo.Actions, () => _w.Options);
        _w.HostCommit(view);
        await view.ReloadAsync();

        Assert.Equal("No changes. The working tree is clean.", view.SummaryText);
        Assert.Equal("tracks no remote branch", view.DistanceText);
        Assert.False(view.RecentBox.IsVisible);
        Assert.False(view.CommitButton.IsEnabled);
        Assert.False(view.AllBox.IsEnabled);
    }

    [AvaloniaFact]
    public async Task A_box_stages_or_unstages_the_whole_file_and_the_box_of_all_files_does_it_for_every_file_that_is_not_in_conflict()
    {
        Loc.SetLanguage("en");
        var (view, repo) = await Open(Mixed);

        view.CheckOf("d.txt")!.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Primitives.ToggleButton.ClickEvent));
        Assert.True(await Eventually(() => repo.Calls.Count == 1));
        Assert.Equal("stage d.txt", repo.Calls[0]);
        Assert.True(await Eventually(() => view.CheckOf("d.txt")!.IsChecked == true)); // the list is read again

        view.CheckOf("a.txt")!.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Primitives.ToggleButton.ClickEvent));
        Assert.True(await Eventually(() => repo.Calls.Count == 2 && view.CheckOf("a.txt")!.IsChecked == false));
        Assert.Equal("unstage a.txt", repo.Calls[1]);

        view.CheckOf("b.txt")!.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Primitives.ToggleButton.ClickEvent)); // only a part is in: the rest goes in
        Assert.True(await Eventually(() => repo.Calls.Count == 3 && view.CheckOf("b.txt")!.IsChecked == true));
        Assert.Equal("stage b.txt", repo.Calls[2]);

        view.AllBox.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Primitives.ToggleButton.ClickEvent));
        Assert.True(await Eventually(() => repo.Calls.Count == 4 && view.AllBox.IsChecked == true));
        Assert.Equal("stage a.txt,b.txt,d.txt,n.txt", repo.Calls[3]); // not c.txt
        view.AllBox.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Primitives.ToggleButton.ClickEvent));
        Assert.True(await Eventually(() => repo.Calls.Count == 5 && view.AllBox.IsChecked != true));
        Assert.StartsWith("unstage ", repo.Calls[4]);
    }

    [AvaloniaFact]
    public async Task Commit_needs_something_in_the_index_and_a_message_and_amend_needs_only_a_commit_and_fills_the_old_message()
    {
        Loc.SetLanguage("en");
        var (view, repo) = await Open(Entry("a.txt", ' ', 'M'));
        Assert.False(view.CommitButton.IsEnabled);                        // nothing staged
        view.MessageBox.Text = "wanted";
        await Pump(40); // the box tells about a change of its text a moment later
        Assert.False(view.CommitButton.IsEnabled);

        repo.Entries = [Entry("a.txt", 'M', ' ')];
        await view.ReloadAsync();
        await Pump(40);
        Assert.True(view.CommitButton.IsEnabled);
        Assert.True(view.CommitPushButton.IsEnabled);
        view.MessageBox.Text = "  ";
        await Pump(40);
        Assert.False(view.CommitButton.IsEnabled);                        // a message of blanks is none

        view.AmendBox.IsChecked = true;                                   // amend: the old message is offered, the index may be empty
        Assert.Equal("last message", view.MessageBox.Text);
        Assert.True(view.CommitButton.IsEnabled);
        repo.HasCommits = false;
        await view.ReloadAsync();
        Assert.False(view.CommitButton.IsEnabled);                        // nothing to amend in a repository without a commit
    }

    [AvaloniaFact]
    public async Task A_commit_sends_the_message_and_empties_the_box_only_when_it_was_made_and_commit_and_push_pushes_after_it()
    {
        Loc.SetLanguage("en");
        var (view, repo) = await Open(Entry("a.txt", 'M', ' '));
        view.MessageBox.Text = "first line\n\nsecond paragraph";

        repo.CommitResult = false;
        view.CommitButton.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Assert.True(await Eventually(() => repo.Calls.Contains("commit first line\n\nsecond paragraph|False")));
        Assert.Equal("first line\n\nsecond paragraph", view.MessageBox.Text); // not made: the message stays
        Assert.DoesNotContain("push", repo.Calls);

        repo.CommitResult = true;
        view.CommitPushButton.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Assert.True(await Eventually(() => repo.Calls.Contains("push")));
        Assert.Equal("", view.MessageBox.Text);
        Assert.False(view.AmendBox.IsChecked);
        Assert.Equal(["commit first line\n\nsecond paragraph|False", "commit first line\n\nsecond paragraph|False", "push"], repo.Calls);
    }

    [AvaloniaFact]
    public async Task An_earlier_message_fills_the_box()
    {
        Loc.SetLanguage("en");
        var (view, repo) = await Open(Entry("a.txt", 'M', ' '));
        repo.Messages = ["Fix the thing\n\nBecause it broke", "Older"];
        await view.ReloadAsync();
        Assert.Equal(["Fix the thing", "Older"], view.RecentBox.Items.OfType<ComboBoxItem>().Select(i => (string)i.Content!));

        view.RecentBox.SelectedIndex = 0;

        Assert.Equal("Fix the thing\n\nBecause it broke", view.MessageBox.Text);
    }

    [AvaloniaFact]
    public async Task The_chosen_file_is_shown_as_what_is_staged_and_what_is_not_and_a_button_stages_the_change_the_comparison_is_on()
    {
        Loc.SetLanguage("en");
        _temp.File("b.txt", "1\n2\n3\nfour\n");
        var repo = new Fake(_temp.Path) { Entries = [Entry("a.txt", 'M', ' '), Entry("b.txt", 'M', 'M')] };
        repo.Blobs[("b.txt", true)] = new CommitBlob(true, false, U("1\n2\n"));
        repo.Blobs[("b.txt", false)] = new CommitBlob(true, false, U("1\n2\n3\n"));
        repo.Blobs[("a.txt", true)] = new CommitBlob(true, false, U("x\n"));
        repo.Blobs[("a.txt", false)] = new CommitBlob(true, false, U("y\n"));
        var view = new CommitView(_temp.Path, repo.Actions, () => _w.Options);
        _w.HostCommit(view);
        await view.ReloadAsync();

        Assert.True(view.Select("b.txt"));
        Assert.True(await Eventually(() => view.StagedDiff?.Session.Diff is not null && view.UnstagedDiff?.Session.Diff is not null));
        var staged = view.StagedDiff!;
        var unstaged = view.UnstagedDiff!;
        Assert.Equal("1\n2\n", staged.Session.Left.Text);
        Assert.Equal("1\n2\n3\n", staged.Session.Right.Text);
        Assert.Equal(["HEAD", "Index"], [staged.LeftTitleText, staged.RightTitleText]);
        Assert.Equal("1\n2\n3\n", unstaged.Session.Left.Text);
        Assert.Equal(Path.Combine(_temp.Path, "b.txt"), unstaged.Session.Right.FilePath);
        Assert.Equal(["Index", "File"], [unstaged.LeftTitleText, unstaged.RightTitleText]);
        Assert.Equal("b.txt  ·  staged: modified; not staged: modified", view.FileHeaderText);
        Assert.Equal("Stage change", unstaged.ActionButtons.Single().Content);
        Assert.Equal("Unstage change", staged.ActionButtons.Single().Content);

        Assert.True(await Eventually(() => staged.CurrentHunk == 0 && unstaged.CurrentHunk == 0)); // the first difference is current from the start
        Assert.True(unstaged.RunAction(0));
        Assert.True(await Eventually(() => repo.Calls.Any(c => c.StartsWith("hunk ", StringComparison.Ordinal))));
        Assert.Equal("hunk b.txt stage 3", repo.Calls.Single(c => c.StartsWith("hunk ", StringComparison.Ordinal))); // the fourth line is line 3
        // the list is read again and the comparisons are made again; the buttons of the new ones act
        Assert.True(await Eventually(() => view.StagedDiff is { } s && !ReferenceEquals(s, staged) && s.Session.Diff is not null && s.CurrentHunk == 0));
        Assert.True(view.StagedDiff!.RunAction(0));
        Assert.True(await Eventually(() => repo.Calls.Contains("hunk b.txt unstage 2")));

        Assert.True(view.Select("a.txt"));
        Assert.True(await Eventually(() => view.StagedDiff is not null && view.UnstagedDiff is null)); // nothing is unstaged in a.txt
    }

    [AvaloniaFact]
    public async Task A_file_that_is_binary_too_large_or_in_conflict_is_only_named()
    {
        Loc.SetLanguage("en");
        _temp.File("n.txt", "text\n");
        var repo = new Fake(_temp.Path) { Entries = [Entry("bin.dat", 'M', ' '), Entry("big.txt", 'M', ' '), Entry("c.txt", 'U', 'U', conflict: true)] };
        repo.Blobs[("bin.dat", true)] = new CommitBlob(true, false, [1, 2, 0, 3]);
        repo.Blobs[("bin.dat", false)] = new CommitBlob(true, false, [1, 2, 0, 4]);
        repo.Blobs[("big.txt", false)] = new CommitBlob(true, true, []);
        var view = new CommitView(_temp.Path, repo.Actions, () => _w.Options);
        _w.HostCommit(view);
        await view.ReloadAsync();

        view.Select("bin.dat");
        Assert.True(await Eventually(() => view.NoteText == "bin.dat is a binary file. No comparison is shown."));
        Assert.Null(view.StagedDiff);
        view.Select("big.txt");
        Assert.True(await Eventually(() => view.NoteText == "big.txt is too large to be compared here."));
        view.Select("c.txt");
        Assert.True(await Eventually(() => view.NoteText == Loc.Get(K.CommitConflictNote)));
    }

    [AvaloniaFact]
    public async Task A_new_file_is_compared_with_nothing_and_a_file_gone_from_the_disk_with_an_empty_side()
    {
        Loc.SetLanguage("en");
        _temp.File("n.txt", "one\ntwo\n");
        var repo = new Fake(_temp.Path) { Entries = [Entry("n.txt", '?', '?'), Entry("gone.txt", ' ', 'D')] };
        repo.Blobs[("gone.txt", false)] = new CommitBlob(true, false, U("was here\n"));
        var view = new CommitView(_temp.Path, repo.Actions, () => _w.Options);
        _w.HostCommit(view);
        await view.ReloadAsync();

        view.Select("n.txt");
        Assert.True(await Eventually(() => view.UnstagedDiff?.Session.Diff is not null && view.UnstagedDiff.Session.Right.FilePath!.EndsWith("n.txt", StringComparison.Ordinal)));
        Assert.Equal("", view.UnstagedDiff!.Session.Left.Text);
        Assert.Null(view.StagedDiff);
        Assert.Single(view.UnstagedDiff.Session.Diff!.Hunks);

        view.Select("gone.txt");
        Assert.True(await Eventually(() => view.UnstagedDiff?.Session.Left.Text == "was here\n"));
        Assert.Equal("", view.UnstagedDiff!.Session.Right.Text);
    }

    [AvaloniaFact]
    public async Task A_group_header_cannot_be_chosen_and_a_clean_repository_has_none()
    {
        Loc.SetLanguage("en");
        var (view, _) = await Open(Entry("a.txt", 'M', ' '), Entry("n.txt", '?', '?'));
        var headers = view.Files.Items.OfType<ListBoxItem>().Where(i => !i.IsEnabled).ToList();
        Assert.Equal(2, headers.Count);
        Assert.All(headers, h => Assert.False(h.Focusable));
        Assert.Equal("a.txt", view.SelectedPath); // the first file, not the header above it

        var (clean, _) = await Open();
        Assert.Empty(clean.GroupNames);
    }

    [AvaloniaFact]
    public async Task A_new_file_and_a_changed_one_are_staged_one_by_one_and_only_the_path_that_was_ticked_is_sent()
    {
        Loc.SetLanguage("en");
        var (view, repo) = await Open(Entry("a.txt", ' ', 'M'), Entry("d.txt", ' ', 'M'), Entry("n.txt", '?', '?'));

        view.CheckOf("n.txt")!.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Primitives.ToggleButton.ClickEvent));
        Assert.True(await Eventually(() => repo.Calls.Count == 1 && view.CheckOf("n.txt")!.IsChecked == true));
        view.CheckOf("a.txt")!.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Primitives.ToggleButton.ClickEvent));
        Assert.True(await Eventually(() => repo.Calls.Count == 2 && view.CheckOf("a.txt")!.IsChecked == true));

        Assert.Equal(["stage n.txt", "stage a.txt"], repo.Calls);
        Assert.False(view.CheckOf("d.txt")!.IsChecked); // the others stay out of the commit
        Assert.Equal("3 changed files, 2 in the commit.", view.SummaryText);
    }

    [AvaloniaFact]
    public async Task Every_change_of_a_file_has_a_box_and_a_box_stages_or_takes_back_that_change_alone()
    {
        Loc.SetLanguage("en");
        _temp.File("b.txt", "1\nX\n3\n4\n5\n6\n7\nY\n9\n");
        var repo = new Fake(_temp.Path) { Entries = [Entry("b.txt", 'M', 'M')] };
        repo.Blobs[("b.txt", true)] = new CommitBlob(true, false, U("1\n2\n3\n"));
        repo.Blobs[("b.txt", false)] = new CommitBlob(true, false, U("1\n2\n3\n4\n5\n6\n7\n8\n9\n"));
        var view = new CommitView(_temp.Path, repo.Actions, () => _w.Options);
        _w.HostCommit(view);
        await view.ReloadAsync();

        Assert.True(await Eventually(() => view.UnstagedHunkBoxes.Count == 2 && view.StagedHunkBoxes.Count >= 1));
        var unstaged = view.UnstagedHunkBoxes;
        Assert.All(unstaged, b => Assert.False(b.IsChecked)); // in the tree, not in the index
        Assert.All(view.StagedHunkBoxes, b => Assert.True(b.IsChecked));
        Assert.Equal("Include change 2, line 8 in the commit", AutomationProperties.GetName(unstaged[1]));

        unstaged[1].RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Primitives.ToggleButton.ClickEvent));
        Assert.True(await Eventually(() => repo.Calls.Any(c => c.StartsWith("hunk ", StringComparison.Ordinal))));
        Assert.Equal("hunk b.txt stage 7", repo.Calls.Single(c => c.StartsWith("hunk ", StringComparison.Ordinal))); // the eighth line is line 7; nothing else was staged
        Assert.DoesNotContain(repo.Calls, c => c.StartsWith("stage ", StringComparison.Ordinal));

        Assert.True(await Eventually(() => view.UnstagedHunkBoxes.Count == 2 && view.StagedHunkBoxes.Count >= 1));
        repo.Calls.Clear();
        view.StagedHunkBoxes[0].RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Primitives.ToggleButton.ClickEvent));
        Assert.True(await Eventually(() => repo.Calls.Count == 1));
        Assert.StartsWith("hunk b.txt unstage ", repo.Calls[0]);
    }

    [AvaloniaFact]
    public async Task Amend_sends_the_flag_with_the_old_message_and_needs_no_staged_file()
    {
        Loc.SetLanguage("en");
        var (view, repo) = await Open(Entry("a.txt", ' ', 'M'));
        view.AmendBox.IsChecked = true;
        Assert.Equal("last message", view.MessageBox.Text);

        view.CommitButton.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));

        Assert.True(await Eventually(() => repo.Calls.Contains("commit last message|True")));
        Assert.True(await Eventually(() => view.AmendBox.IsChecked == false)); // done: the box is cleared like the message
        Assert.Equal("", view.MessageBox.Text);
    }

    [AvaloniaFact]
    public async Task The_checks_before_the_commit_run_first_over_the_files_wholly_in_it_and_a_failed_check_stops_the_commit()
    {
        Loc.SetLanguage("en");
        var (view, repo) = await Open(Entry("a.txt", 'M', ' '), Entry("b.txt", 'M', 'M'));
        Assert.False(view.SaveCheckBox.IsChecked);
        Assert.False(view.FormatCheckBox.IsChecked);
        view.MessageBox.Text = "msg";
        await Pump(40);

        view.CommitButton.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent)); // nothing ticked: no check runs
        Assert.True(await Eventually(() => repo.Calls.Contains("commit msg|False")));
        Assert.DoesNotContain(repo.Calls, c => c.StartsWith("checks", StringComparison.Ordinal));

        repo.Calls.Clear();
        view.MessageBox.Text = "second";
        view.SaveCheckBox.IsChecked = true;
        view.FormatCheckBox.IsChecked = true;
        await Pump(40);
        view.CommitButton.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Assert.True(await Eventually(() => repo.Calls.Contains("commit second|False")));
        Assert.Equal(["checks save=True format=True [a.txt]", "commit second|False"], repo.Calls); // b.txt is only partly in the commit: left alone

        repo.Calls.Clear();
        repo.ChecksResult = false;
        view.MessageBox.Text = "third";
        await Pump(40);
        view.CommitPushButton.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Assert.True(await Eventually(() => view.SummaryText == Loc.Get(K.CommitChecksFailed)));
        Assert.Equal(["checks save=True format=True [a.txt]"], repo.Calls); // no commit, no push
        Assert.Equal("third", view.MessageBox.Text); // the message stays
    }

    [AvaloniaFact]
    public async Task The_messages_of_the_last_commits_are_offered_again_and_the_one_just_made_comes_first()
    {
        Loc.SetLanguage("en");
        var (view, repo) = await Open(Entry("a.txt", 'M', ' '));
        view.MessageBox.Text = "Add the panel\n\nIn detail";
        await Pump(40);
        view.CommitButton.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Assert.True(await Eventually(() => repo.Calls.Contains("commit Add the panel\n\nIn detail|False")));
        repo.Messages = ["Add the panel\n\nIn detail", .. repo.Messages]; // the repository tells it in the next list
        await view.ReloadAsync();

        Assert.Equal(["Add the panel", "last message"], view.RecentBox.Items.OfType<ComboBoxItem>().Select(i => (string)i.Content!));
        view.RecentBox.SelectedIndex = 0;
        Assert.Equal("Add the panel\n\nIn detail", view.MessageBox.Text);
    }

    [AvaloniaFact]
    public async Task The_panel_stands_on_the_host_and_lays_its_halves_one_above_the_other_at_a_side()
    {
        var (view, _) = await Open(Mixed);
        Assert.Same(view, _w.CommitPanelView);
        Assert.Equal(PanelDock.Bottom, _w.SideLayout.DockOf(SidePanel.Commit));
        Assert.Equal(3, view.ColumnDefinitions.Count);

        _w.MovePanel(SidePanel.Commit, PanelDock.Right);
        _w.UpdateLayout();
        Assert.Same(_w.PanelHost(PanelDock.Right), _w.CommitTool.Parent?.Parent);
        Assert.Equal(1, view.ColumnDefinitions.Count);
        Assert.Equal(3, view.RowDefinitions.Count);
    }

    [AvaloniaFact]
    public async Task The_panel_follows_the_language()
    {
        Loc.SetLanguage("en");
        var (view, _) = await Open(Mixed);
        Assert.Equal("Commit and Push", view.CommitPushButton.Content);

        Loc.SetLanguage("cs");
        _w.ApplyTexts();

        Assert.Equal(Loc.Get(K.CommitCommitPush), view.CommitPushButton.Content);
        Assert.Equal("Commit a odeslat", view.CommitPushButton.Content);
        Assert.Equal("Větev main", view.BranchText);
        Assert.Equal("Všechny soubory", view.AllBox.Content);
        Assert.Contains("v indexu: změněno", view.RowName("a.txt"));
        Assert.Equal("Panel commitu", AutomationProperties.GetName(view));
        Assert.Equal("Změny (4)", view.GroupNames[0]);
        Assert.Equal(Loc.Get(K.CommitCheckSave), view.SaveCheckBox.Content);
        Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetName(view.FormatCheckBox)));
    }

    [AvaloniaFact]
    public async Task Hiding_the_panel_keeps_it_and_a_panel_of_another_repository_replaces_and_disposes_it()
    {
        Loc.SetLanguage("en");
        var (view, repo) = await Open(Mixed);
        Assert.Same(view, _w.CommitPanelView);
        Assert.True(_w.IsPanelOpen(SidePanel.Commit));
        Assert.Equal(PanelDock.Bottom, _w.SideLayout.DockOf(SidePanel.Commit));

        _w.CommitTool.Close.RaiseEvent(new RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        Assert.False(_w.IsPanelOpen(SidePanel.Commit));
        Assert.Same(view, _w.CommitPanelView);
        Assert.True(_w.StripButton(SidePanel.Commit).IsVisible); // the hidden panel is a button on the edge

        var second = new CommitView(_temp.Path, repo.Actions, () => _w.Options);
        _w.HostCommit(second);
        Assert.Same(second, _w.CommitPanelView);
        Assert.Equal([second], _w.CommitViews);
        Assert.True(_w.IsPanelOpen(SidePanel.Commit));
        Assert.Null(view.StagedDiff); // the replaced panel let go of its comparisons
    }

    [AvaloniaFact]
    public void The_commands_of_the_toolbar_and_the_branch_and_stash_commands_have_handlers_and_say_when_there_is_no_repository()
    {
        Loc.SetLanguage("en");
        var registry = _app.Workbench.Commands;
        string[] ids = ["nks.git.commit", "nks.git.changes", "nks.git.fetch", "nks.git.pull", "nks.git.push", "nks.git.switchBranch", "nks.git.createBranch", "nks.git.deleteBranch",
            "nks.git.stashSave", "nks.git.stashApply", "nks.git.stashDrop", "nks.git.logFile", "nks.git.logRepo"];
        Assert.All(ids, id => Assert.True(registry.HasHandler(id), id));
        Assert.False(registry.Commands.Single(c => c.Id == "nks.git.logFile").Enablement!.Evaluate(new WhenContext().Set(ContextKeys.HasDocument, false)));

        foreach (var id in ids.Where(i => i != "nks.git.logFile")) // the history of a file needs a file: it is off without a document
        {
            registry.ExecuteAsync(id, new ShellContext(_w, forMenu: true)).AsTask().GetAwaiter().GetResult();
            Assert.Equal(Loc.Get(K.GitNoRepository), _w.StatusMessageText);
            _w.SetStatusMessage("");
        }
    }
}
