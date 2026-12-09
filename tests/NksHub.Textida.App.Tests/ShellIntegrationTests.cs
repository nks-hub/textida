using System.Diagnostics;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Microsoft.Win32;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Shell;
using NksHub.Textida.Install;
using NksHub.Textida.App.Text;
using NksHub.Textida.Workbench.Commands;

namespace NksHub.Textida.App.Tests;

/// <summary>
/// P3.7.1: the Explorer menu entry and the optional associations. Every write goes to <c>HKCU\Software\Textida.Tests\{guid}</c> standing in for <c>HKCU\Software\Classes</c>;
/// the real classes key is never opened here.
/// </summary>
[Collection("LocState")]
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
public class ShellIntegrationTests : IDisposable
{
    private const string Exe = @"C:\Program Files\Some Folder\Textida.exe";
    private readonly string _path = @"Software\Textida.Tests\" + Guid.NewGuid().ToString("N");
    private readonly RegistryKey? _root;
    private readonly TempDir _temp = new();

    public ShellIntegrationTests()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "the registry exists on Windows only");
        _root = Registry.CurrentUser.CreateSubKey(_path);
    }

    public void Dispose()
    {
        ShellHost.LocationsOverride = null;
        ShellHost.ExeOverride = null;
        _root?.Dispose();
        if (OperatingSystem.IsWindows()) Registry.CurrentUser.DeleteSubKeyTree(_path, throwOnMissingSubKey: false);
        _temp.Dispose();
    }

    private static void Walk(RegistryKey key, string prefix, List<string> lines)
    {
        foreach (var name in key.GetValueNames())
            lines.Add($"{prefix}|{name}|{key.GetValueKind(name)}|{(key.GetValue(name) is byte[] b ? Convert.ToHexString(b) : key.GetValue(name))}");
        foreach (var sub in key.GetSubKeyNames())
        {
            lines.Add(prefix + @"\" + sub);
            using var child = key.OpenSubKey(sub)!;
            Walk(child, prefix + @"\" + sub, lines);
        }
    }

    private List<string> Snapshot()
    {
        var lines = new List<string>();
        Walk(_root!, "", lines);
        lines.Sort(StringComparer.Ordinal);
        return lines;
    }

    [Fact]
    public void The_menu_entry_runs_the_program_with_the_clicked_file_quoted()
    {
        new ShellIntegration(_root!, Exe).AddMenu("Open with Textida");

        using var verb = _root!.OpenSubKey(@"*\shell\Textida")!;
        Assert.Equal("Open with Textida", verb.GetValue(""));
        Assert.Equal($"\"{Exe}\",0", verb.GetValue("Icon"));
        using var command = verb.OpenSubKey("command")!;
        Assert.Equal($"\"{Exe}\" \"%1\"", command.GetValue(""));
        Assert.True(new ShellIntegration(_root!, Exe).HasMenu());
    }

    [Fact]
    public void The_new_window_entry_sits_beside_the_menu_entry_and_goes_away_with_it()
    {
        var before = Snapshot();
        var shell = new ShellIntegration(_root!, Exe);
        shell.AddMenu("Open with Textida", "Open with Textida in new window");

        using (var verb = _root!.OpenSubKey(@"*\shell\Textida.NewWindow")!)
        {
            Assert.Equal("Open with Textida in new window", verb.GetValue(""));
            Assert.Equal($"\"{Exe}\",0", verb.GetValue("Icon"));
            using var command = verb.OpenSubKey("command")!;
            Assert.Equal($"\"{Exe}\" --new-window \"%1\"", command.GetValue(""));
        }
        using (var open = _root.OpenSubKey(@"*\shell\Textida\command")!) Assert.Equal($"\"{Exe}\" \"%1\"", open.GetValue(""));

        shell.RemoveMenu();
        Assert.Equal(before, Snapshot());

        shell.AddMenu("x", "y");
        shell.RemoveAll(); // what the uninstaller runs
        Assert.Equal(before, Snapshot());
    }

    [Fact]
    public void An_entry_written_before_the_new_window_entry_existed_gets_it_only_where_it_is_on_and_names_this_program()
    {
        var shell = new ShellIntegration(_root!, Exe);
        var before = Snapshot();
        Assert.False(shell.CompleteMenu("New window")); // the menu is switched off: nothing is added
        Assert.Equal(before, Snapshot());

        shell.AddMenu("Open with Textida"); // what a version without the entry wrote
        Assert.Null(_root!.OpenSubKey(@"*\shell\Textida.NewWindow"));
        Assert.False(new ShellIntegration(_root, @"C:\Elsewhere\Textida.exe").CompleteMenu("New window")); // the entry is of another copy of the program
        Assert.Null(_root.OpenSubKey(@"*\shell\Textida.NewWindow"));

        Assert.True(shell.CompleteMenu("New window"));
        using (var verb = _root.OpenSubKey(@"*\shell\Textida.NewWindow")!)
        {
            Assert.Equal("New window", verb.GetValue(""));
            using var command = verb.OpenSubKey("command")!;
            Assert.Equal($"\"{Exe}\" --new-window \"%1\"", command.GetValue(""));
        }
        Assert.False(shell.CompleteMenu("Another label")); // once: what is there is left alone
        using (var verb = _root.OpenSubKey(@"*\shell\Textida.NewWindow")!) Assert.Equal("New window", verb.GetValue(""));
    }

    [Fact]
    public void The_start_of_the_program_completes_the_entry_and_a_refusal_of_the_registry_does_not_reach_it()
    {
        ShellHost.LocationsOverride = new SystemLocations { OpenClasses = () => _root!.CreateSubKey("Classes"), NotifyExplorer = false };
        ShellHost.ExeOverride = Exe;
        using (var classes = _root!.CreateSubKey("Classes")) new ShellIntegration(classes, Exe).AddMenu("Open with Textida");

        App.CompleteSystemIntegration("New window", "unused here");

        using (var command = _root.OpenSubKey(@"Classes\*\shell\Textida.NewWindow\command")!) Assert.Equal($"\"{Exe}\" --new-window \"%1\"", command.GetValue(""));

        ShellHost.LocationsOverride = new SystemLocations { OpenClasses = () => throw new UnauthorizedAccessException("refused"), NotifyExplorer = false };
        App.CompleteSystemIntegration("New window", "unused here"); // nothing is thrown into the start
    }

    [Fact]
    public void Removing_the_menu_leaves_the_root_as_it_was()
    {
        var before = Snapshot();
        var shell = new ShellIntegration(_root!, Exe);
        shell.AddMenu("x");
        Assert.NotEqual(before, Snapshot());
        shell.RemoveMenu();
        Assert.Equal(before, Snapshot());
        Assert.False(shell.HasMenu());
    }

    [Fact]
    public void An_association_adds_an_open_with_entry_and_a_program_id_but_no_default()
    {
        var shell = new ShellIntegration(_root!, Exe);
        shell.Associate(".log");

        Assert.True(shell.IsAssociated(".log"));
        Assert.False(shell.IsAssociated(".txt"));
        using var progIds = _root!.OpenSubKey(@".log\OpenWithProgids")!;
        Assert.Equal(RegistryValueKind.None, progIds.GetValueKind(ShellIntegration.ProgId + ".log"));
        Assert.Null(_root.OpenSubKey(".log")!.GetValue(""));
        using var command = _root.OpenSubKey(ShellIntegration.ProgId + @".log\shell\open\command")!;
        Assert.Equal($"\"{Exe}\" \"%1\"", command.GetValue(""));
    }

    [Fact]
    public void Removing_everything_deletes_what_was_written_and_keeps_what_belongs_to_others()
    {
        // an unrelated program's keys and a neighbouring value in the same OpenWithProgids key
        using (var other = _root!.CreateSubKey(@"*\shell\PSPad\command")) other.SetValue("", @"C:\pspad\PSPad.exe ""%1""");
        using (var other = _root.CreateSubKey(@".txt\OpenWithProgids")) other.SetValue("OtherApp.txt", Array.Empty<byte>(), RegistryValueKind.None);
        using (var other = _root.CreateSubKey(".md")) other.SetValue("", "markdown");
        var before = Snapshot();

        var shell = new ShellIntegration(_root, Exe);
        shell.AddMenu("x");
        shell.Associate(".txt");
        shell.Associate(".md");
        shell.Associate(".json");
        shell.RemoveAll();

        Assert.Equal(before, Snapshot());
    }

    [Fact]
    public void Dissociating_the_last_extension_removes_the_program_id()
    {
        var before = Snapshot();
        var shell = new ShellIntegration(_root!, Exe);
        shell.Associate(".log");
        shell.Associate(".css");
        shell.Dissociate(".log");
        Assert.NotNull(_root!.OpenSubKey(ShellIntegration.ProgId + ".web"));
        Assert.Null(_root.OpenSubKey(ShellIntegration.ProgId + ".log"));
        shell.Dissociate(".css");
        Assert.Equal(before, Snapshot());
    }

    [Fact]
    public void Every_listed_extension_gets_the_program_id_and_icon_of_its_group_and_removing_it_leaves_nothing()
    {
        var folder = Path.Combine(_temp.Path, "app");
        Directory.CreateDirectory(Path.Combine(folder, FileTypeIcons.WindowsFolder));
        foreach (var g in FileTypeIcons.Groups) File.WriteAllBytes(Path.Combine(folder, FileTypeIcons.WindowsFolder, g.IcoFile), [0]);
        var exe = Path.Combine(folder, "Textida.exe");
        var before = Snapshot();
        var shell = new ShellIntegration(_root!, exe);

        foreach (var extension in FileTypeIcons.Groups.SelectMany(g => g.Extensions))
        {
            shell.Associate(extension);
            var group = FileTypeIcons.GroupOf(extension)!;
            using var progIds = _root!.OpenSubKey(extension + @"\OpenWithProgids")!;
            Assert.NotNull(progIds.GetValue("Textida.File." + group.Id));
            using var icon = _root.OpenSubKey($@"Textida.File.{group.Id}\DefaultIcon")!;
            Assert.Equal($"\"{Path.Combine(folder, FileTypeIcons.WindowsFolder, group.Id + ".ico")}\"", icon.GetValue(""));
        }
        shell.RemoveAll();
        Assert.Equal(before, Snapshot());
    }

    [Fact]
    public void A_missing_icon_file_falls_back_to_the_icon_of_the_program_and_an_old_entry_is_replaced()
    {
        using (var old = _root!.CreateSubKey(@".md\OpenWithProgids")) old.SetValue(ShellIntegration.ProgId, Array.Empty<byte>(), RegistryValueKind.None);
        var shell = new ShellIntegration(_root, Exe);
        Assert.True(shell.IsAssociated(".md")); // the association of an older version still counts

        shell.Associate(".md");

        using (var icon = _root.OpenSubKey(@"Textida.File.md\DefaultIcon")!) Assert.Equal($"\"{Exe}\",0", icon.GetValue(""));
        using (var progIds = _root.OpenSubKey(@".md\OpenWithProgids")!) Assert.Null(progIds.GetValue(ShellIntegration.ProgId));
        shell.Dissociate(".md");
        Assert.Null(_root.OpenSubKey("Textida.File.md"));
    }

    [Fact]
    public void The_folder_entry_opens_the_clicked_folder_or_the_open_folder_as_a_project()
    {
        var shell = new ShellIntegration(_root!, Exe);
        Assert.False(shell.HasFolderMenu());
        shell.AddFolderMenu("Open in Textida as project");

        Assert.True(shell.HasFolderMenu());
        foreach (var (key, argument) in new[] { (@"Directory\shell\Textida.Project", "%1"), (@"Directory\Background\shell\Textida.Project", "%V") })
        {
            using var verb = _root!.OpenSubKey(key)!;
            Assert.Equal("Open in Textida as project", verb.GetValue(""));
            Assert.Equal($"\"{Exe}\",0", verb.GetValue("Icon"));
            using var command = verb.OpenSubKey("command")!;
            Assert.Equal($"\"{Exe}\" --project \"{argument}\"", command.GetValue(""));
        }
        Assert.False(shell.HasMenu()); // the entry of files is a switch of its own
    }

    [Fact]
    public void Removing_the_folder_entry_leaves_the_root_as_it_was_and_keeps_the_entries_of_others()
    {
        using (var other = _root!.CreateSubKey(@"Directory\shell\git_shell\command")) other.SetValue("", "git-bash.exe");
        var before = Snapshot();
        var shell = new ShellIntegration(_root, Exe);

        shell.AddFolderMenu("x");
        shell.RemoveFolderMenu();
        Assert.Equal(before, Snapshot());
        Assert.False(shell.HasFolderMenu());

        shell.AddFolderMenu("x");
        shell.AddMenu("y");
        shell.RemoveAll(); // the uninstaller and Remove Explorer Menu take it too
        Assert.Equal(before, Snapshot());
    }

    [Fact]
    public void Removing_the_folder_entry_from_an_empty_root_removes_every_key_it_made()
    {
        var shell = new ShellIntegration(_root!, Exe);
        shell.AddFolderMenu("x");
        shell.RemoveFolderMenu();
        Assert.Null(_root!.OpenSubKey("Directory"));
    }

    [Fact]
    public void Removing_when_nothing_was_added_changes_nothing()
    {
        var before = Snapshot();
        new ShellIntegration(_root!, Exe).RemoveAll();
        Assert.Equal(before, Snapshot());
    }

    private static async Task Until(Func<bool> condition, string what)
    {
        var sw = Stopwatch.StartNew();
        while (!condition())
        {
            Assert.True(sw.ElapsedMilliseconds < 30_000, "Not reached: " + what);
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(10);
        }
    }

    [AvaloniaFact]
    public async Task The_commands_add_associate_and_remove_through_the_window_without_touching_the_real_classes()
    {
        var app = TestApp.Prepare(_temp, new ScriptedDialogs());
        try
        {
            var w = app.CreateWindow(null);
            ShellHost.LocationsOverride = new SystemLocations { OpenClasses = () => _root!.CreateSubKey("Classes"), NotifyExplorer = false };
            ShellHost.ExeOverride = Exe;
            var shell = new ShellIntegration(_root!.CreateSubKey("Classes"), Exe);

            await app.Workbench.Commands.ExecuteAsync("nks.tools.shellMenuAdd", new ShellContext(w, forMenu: false)).AsTask();
            Assert.True(shell.HasMenu());
            using (var verb = _root.OpenSubKey(@"Classes\*\shell\Textida")!) Assert.Equal(Loc.Get(K.ShellMenuLabel), verb.GetValue(""));

            await app.Workbench.Commands.ExecuteAsync("nks.tools.shellAssociate", new ShellContext(w, forMenu: false)).AsTask();
            await Until(() => w.IsPaletteOpen && w.QuickResults.Count == ShellIntegration.Extensions.Count, "the extension list");
            w.RunPaletteSelection();
            await Until(() => shell.IsAssociated(ShellIntegration.Extensions[0]), "the first extension to be associated");
            await Until(() => w.IsPaletteOpen && w.QuickResults.Count == ShellIntegration.Extensions.Count, "the list again");
            w.ClosePalette();
            await Until(() => w.ShellTask.IsCompleted, "the list to end");

            await app.Workbench.Commands.ExecuteAsync("nks.tools.shellRemove", new ShellContext(w, forMenu: false)).AsTask();
            Assert.False(shell.HasMenu());
            Assert.All(ShellIntegration.Extensions, e => Assert.False(shell.IsAssociated(e)));
            Assert.Null(_root.OpenSubKey(@"Classes\" + ShellIntegration.ProgId));
        }
        finally { TestApp.Cleanup(app); }
    }
}
