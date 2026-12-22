using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Input.Platform;
using Avalonia.Threading;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Profile;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Startup;
using NksHub.Textida.App.Text;
using NksHub.Textida.Core.Conversions;
using NksHub.Textida.Core.History;
using NksHub.Textida.Core.Journal;
using NksHub.Textida.Core.Search;
using NksHub.Textida.Core.Secrets;
using NksHub.Textida.Workbench.Clips;
using NksHub.Textida.Core.Tools;
using NksHub.Textida.Install;
using NksHub.Textida.Workbench.Settings;

namespace NksHub.Textida.App;

/// <summary>What <see cref="Program"/> decided before Avalonia started.</summary>
internal sealed record StartupContext(CommandLineArgs Args, ProfileStore Profile, string Channel, IDisposable? InstanceLock);

public sealed partial class App : Application
{
    internal static StartupContext Startup { get; set; } = null!;

    /// <summary>Theme and language as last applied; the source of truth is the user settings file behind <see cref="Workbench"/>.</summary>
    internal Settings Settings { get; private set; } = new();
    internal AppWorkbench Workbench { get; private set; } = null!;
    internal JournalService Journal { get; private set; } = null!;
    internal BackupService Backups { get; private set; } = null!;
    /// <summary>Local history of files: a revision for every save and every change from outside.</summary>
    internal FileHistory History { get; private set; } = null!;
    internal ReviewStore Reviews { get; private set; } = null!;
    internal OutputChannels Output { get; private set; } = null!;
    /// <summary>The editor locks of the files open in this run; a file another instance holds opens read only.</summary>
    internal NksHub.Textida.Core.Files.FileLocks Locks { get; private set; } = null!;
    /// <summary>Where passwords live: the credential store of the operating system. Tests replace it.</summary>
    /// <summary>The folder whose dot files hold the MCP server lists of the agents; tests point it at a fixture.</summary>
    internal string AgentConfigHome { get; set; } = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    /// <summary>Limits and timeouts of the MCP client; tests shorten them.</summary>
    internal NksHub.Textida.McpClient.McpClientOptions McpClientOptions { get; set; } = Services.PluginLimits.McpClient();
    internal NksHub.Textida.Core.Secrets.ICredentialStore Credentials { get; set; } = NksHub.Textida.Core.Secrets.CredentialStores.ForCurrentPlatform();
    /// <summary>Connections, local copies of remote files and the network policy.</summary>
    internal RemoteServices Remote { get; set; } = null!;
    internal PluginServices Plugins { get; private set; } = null!;

    /// <summary>How the editor reaches a place it has no right to; the system's own unless a test puts its own (PZ.4.2).</summary>
    internal IElevation Elevation { get; set; } = new SystemElevation();

    private SpellFiles? _spellFiles;

    /// <summary>Where the dictionaries and the personal words of the spelling check are kept (PZ.3.1).</summary>
    internal SpellFiles SpellFiles => _spellFiles ??= new SpellFiles(ProfileDirectory);

    /// <summary>The dictionary in use, or null; <see cref="SpellProblem"/> says why when the one the setting names could not be loaded.</summary>
    internal SpellChecker? Speller { get; set; }

    internal string? SpellProblem { get; set; }

    private IHexPlugins? _hexPlugins;

    /// <summary>What plugins add to the hex view; the plugin services unless a test puts its own.</summary>
    internal IHexPlugins HexPlugins { get => _hexPlugins ?? Plugins; set => _hexPlugins = value; }
    internal RecentFiles Recent { get; private set; } = null!;

    private HexTemplateHost? _hexTemplates;

    /// <summary>The structure templates the hex views of all windows share; the choice per file type lives in the setting <c>hex.structureTemplates</c>.</summary>
    internal HexTemplateHost HexTemplates => _hexTemplates ??= new HexTemplateHost
    {
        ReadChoices = () => Workbench.Settings.GetString("hex.structureTemplates"),
        WriteChoices = value => Workbench.Set("hex.structureTemplates", value),
    };
    internal WorkspaceStore Workspace { get; private set; } = null!;
    internal RecentChoices RecentEncodings { get; private set; } = null!;
    internal RecentChoices RecentLanguages { get; private set; } = null!;
    internal ClipboardHistory ClipboardHistory { get; private set; } = null!;

    /// <summary>The monitor that collects what other programs copy, once the user has switched it on; polled on a timer of the interface thread.</summary>
    internal ClipboardMonitor ClipboardWatch { get; private set; } = null!;

    private readonly Avalonia.Threading.DispatcherTimer _clipboardTimer = new() { Interval = TimeSpan.FromMilliseconds(700) };

    /// <summary>The text on the system clipboard, read through the first window; tests replace it.</summary>
    internal Func<Task<string?>>? ReadClipboard { get; set; }

    /// <summary>Reads the clipboard of the first open window (what the monitor uses when <see cref="ReadClipboard"/> is not set).</summary>
    internal async Task<string?> ReadSystemClipboardAsync() =>
        _windows.FirstOrDefault()?.Clipboard is { } clipboard ? await clipboard.TryGetTextAsync() : null;

    /// <summary>The way the colour picker asks whether the screen can be read and reads a pixel; tests replace them, since the real ones need a desktop.</summary>
    internal Func<(Core.Colors.ScreenColorSupport Support, string Reason)> ScreenColorCheck { get; set; } = () => (Core.Colors.ScreenColor.Support(out var reason), reason);
    internal Func<(Core.Colors.Rgba Color, int X, int Y)?> ScreenColorReader { get; set; } = () => Core.Colors.ScreenColor.TryRead(out var color, out int x, out int y) ? (color, x, y) : null;
    internal Func<bool> ScreenColorPermission { get; set; } = Core.Colors.ScreenColor.RequestPermission;
    /// <summary>Clips and file templates of the data plugins in the <c>plugins</c> folder of the profile.</summary>
    internal ClipLibrary Clips { get; private set; } = null!;

    /// <summary>The macros the user saved, in the <c>macros</c> folder of the profile.</summary>
    internal MacroStore Macros { get; private set; } = null!;

    /// <summary>The buttons of the user toolbar, in <c>toolbar.json</c> of the profile.</summary>
    internal ToolbarStore Toolbar { get; private set; } = null!;

    /// <summary>The views of logs the user saved, in <c>logviews.json</c> of the profile.</summary>
    internal NksHub.Textida.Core.Tools.LogViewStore LogViews { get; private set; } = null!;

    /// <summary>The recipes the user keeps as files, in the <c>recipes</c> folder of the profile.</summary>
    internal RecipeStore RecipeFiles { get; private set; } = null!;
    /// <summary>The special conversions the conversion list offers next to the converters of data plugins; tests replace the list.</summary>
    internal IReadOnlyList<SpecialConversion> SpecialConversions { get; set; } = NksHub.Textida.Core.Conversions.SpecialConversions.All;
    internal ToolCatalog Tools { get; private set; } = null!;
    internal ToolApprovals ToolApprovals { get; private set; } = null!;
    /// <summary>The time source of the commands that insert the date; tests replace it.</summary>
    internal Func<DateTime> Clock { get; set; } = () => DateTime.Now;

    /// <summary>Opens a web address in the browser of the system; true when it was opened. Null uses the launcher of the window. Settable so tests open nothing.</summary>
    internal Func<Uri, Task<bool>>? UriOpener { get; set; }

    /// <summary>Hands a file or folder to the default app or the file manager of the system; true when it was started. Null starts the process of <see cref="SystemLauncher"/>. Settable so tests start nothing.</summary>
    internal Func<string, Task<bool>>? PathOpener { get; set; }
    internal LastParameters LastParameters { get; private set; } = new();
    internal IDialogs Dialogs { get; set; } = new AvaloniaDialogs();
    /// <summary>Folder of the settings, journal and backups of this run; a private subfolder in smoke mode so a check never touches the real profile.</summary>
    internal string ProfileDirectory { get; private set; } = "";
    /// <summary>What the restore of a configuration backup staged before this start did; null when none was staged.</summary>
    internal ConfigRestoreResult? ConfigRestore { get; private set; }

    private readonly List<MainWindow> _windows = [];
    private MainWindow? _active;
    private IpcServer? _server;
    private IClassicDesktopStyleApplicationLifetime? _desktop;
    private SettingsWindow? _settingsWindow;
    private HelpWindow? _helpWindow;
    private DispatcherTimer? _sessionTimer;

    public override void Initialize()
    {
        TimerResolution.Request();
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
        {
            base.OnFrameworkInitializationCompleted();
            return;
        }

        _desktop = desktop;
        var ctx = Startup;
        Configure();

        var first = CreateWindow(ctx.Args.Smoke ? null : ctx.Profile.LoadWindow(), show: false);
        desktop.MainWindow = first;
        desktop.Exit += (_, _) =>
        {
            Journal.Shutdown();
            Plugins.Shutdown();
            if (!ctx.Args.Smoke) return;
            try { Directory.Delete(ProfileDirectory, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* a check leaves nothing in the profile it ran in */ }
        };

        if (!ctx.Args.Smoke)
        {
            _server = new IpcServer(ctx.Channel, request => Dispatcher.UIThread.InvokeAsync(() => OpenRequestAsync(request)));
            desktop.Exit += (_, _) => StopServer();
            // a file opened from Finder, the Dock or a quick action reaches the running program as an event of the system, not as a command line
            if (OperatingSystem.IsMacOS() && TryGetFeature(typeof(IActivatableLifetime)) is IActivatableLifetime activatable) activatable.Activated += (_, e) => OpenFromSystem(e);
            first.Opened += (_, _) =>
            {
                first.RestoreFrom(Journal);
                first.ShowJournalWarnings();
                first.ShowConfigRestore();
                first.StartWorkspace();
                Plugins.ActivateStartup();
                first.CheckUpdatesOnStart();
                first.StartGitAutoFetch();
                string menuLabel = Loc.Get(K.ShellMenuNewWindowLabel), actionLabel = Loc.Get(K.MacNewWindowActionLabel);
                _ = Task.Run(() => CompleteSystemIntegration(menuLabel, actionLabel));
                if (ctx.Args.Files.Count > 0 || ctx.Args.Diff is not null) RunStartupOpen(ctx.Args);
                else if (first.Active is null) first.NewDocument(); // nothing to open or restore: start with an empty document, not an empty window
                _ = Remote.PruneCopiesAsync(PathsInUse());
            };
        }
        else if (PagedMeasure.Requested) first.Opened += (_, _) => _ = new PagedMeasure(this, first, desktop).RunAsync();
        else first.Opened += (_, _) => _ = new SmokeTest(this, first, desktop).RunAsync();

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>
    /// Builds the services of one run from <see cref="Startup"/>: workbench (commands, keys, settings), journal and backups.
    /// Called once at start; tests call it for each throw-away profile.
    /// </summary>
    internal void Configure()
    {
        var ctx = Startup;
        Journal?.Dispose();
        ProfileDirectory = ctx.Args.Smoke ? Path.Combine(ctx.Profile.Directory, "smoke-" + Environment.ProcessId) : ctx.Profile.Directory;
        ConfigRestore = ConfigBackup.ApplyPending(ProfileDirectory, Clock()); // before any service reads the files it puts back
        ToolRunner.NetworkGuard = info => NksHub.Textida.Remote.ToolProxy.Shared.Apply(info, "formatter-or-linter"); // formatters and linters have no host on any list: they reach nothing outside the machine
        if (!OperatingSystem.IsWindows()) // Windows ends the children of a killed editor with a job object, see ProcessLaunch.Track
        {
            ChildProcessGuard.Configure(Path.Combine(ProfileDirectory, PluginLimits.ChildListFolder), TimeSpan.FromMilliseconds(PluginLimits.StartTimeToleranceMilliseconds));
            ChildProcessGuard.SweepLeftovers();
        }
        Workbench = new AppWorkbench(ProfileDirectory, Loc.DefaultLanguage);
        AppCommands.Register(this);
        Workbench.SettingChanged += OnSettingChanged;

        var settings = Workbench.Settings;
        Settings = new Settings { Theme = settings.GetString("workbench.theme"), Language = ctx.Args.Smoke ? Loc.DefaultLanguage : EffectiveLanguage() };
        Workbench.SetLanguage(Settings.Language);
        EditorFontFallbacks.Shared.UseLanguage(Settings.Language);
        Loc.SetLanguage(Settings.Language);
        ApplyThemeVariant();
        WatchContrast();
        EditorThemesOrNull = new EditorThemes(this);
        ApplyRegexTimeout();
        ApplySecretFilePatterns();

        string primary = settings.GetString("files.journalDirectory") is { Length: > 0 } p ? p : Path.Combine(ProfileDirectory, "journal");
        string fallback = settings.GetString("files.journalFallbackDirectory") is { Length: > 0 } f ? f : Path.Combine(Path.GetTempPath(), "Textida", "journal-" + Environment.UserName);
        Journal = JournalService.Start(primary, fallback);
        RecentEncodings = new RecentChoices(Path.Combine(ProfileDirectory, "recent-encodings.txt"));
        RecentLanguages = new RecentChoices(Path.Combine(ProfileDirectory, "recent-languages.txt"));
        Recent = RecentFiles.Load(ProfileDirectory, () => (int)Workbench.Settings.GetInt("advanced.recentFilesCount"));
        Workspace = WorkspaceStore.Load(ProfileDirectory);
        ClipboardHistory = new ClipboardHistory(() => (int)Workbench.Settings.GetInt("editor.clipboardHistorySize"));
        ClipboardWatch = new ClipboardMonitor(() => Workbench.Settings.GetBool("editor.clipboardMonitor"), () => ReadClipboard is { } read ? read() : ReadSystemClipboardAsync(), text => ClipboardHistory.Add(text));
        _clipboardTimer.Tick += (_, _) => _ = ClipboardWatch.PollAsync();
        _clipboardTimer.Start();
        LastParameters = new LastParameters();
        Output = new OutputChannels(Path.Combine(ProfileDirectory, "output"));
        Tools = new ToolCatalog(ProfileDirectory);
        ToolApprovals = new ToolApprovals(Path.Combine(ProfileDirectory, "tool-approvals.txt"));
        Plugins?.DisposeAsync().AsTask().Wait(TimeSpan.FromSeconds(3));
        Plugins = new PluginServices(this);
        Macros = new MacroStore(Path.Combine(ProfileDirectory, "macros"));
        Toolbar = new ToolbarStore(ProfileDirectory);
        LogViews = new NksHub.Textida.Core.Tools.LogViewStore(Path.Combine(ProfileDirectory, "logviews.json"));
        RecipeFiles = new RecipeStore(Path.Combine(ProfileDirectory, "recipes"));
        Clips = new ClipLibrary(Path.Combine(ProfileDirectory, "plugins"), Workbench.Commands, Plugins.Manager.ContributingFolders, Plugins.DeclarePlugin, Plugins.UndeclarePlugin);
        IconSkin.Use(Workbench.Settings.GetString("appearance.iconSkin")); // the optional bitmap skin of the icons (PZ.4.3)
        ReloadClips();
        Backups = new BackupService(new BackupPolicy { Enabled = true, Placement = BackupPlacement.Directory, Directory = Path.Combine(ProfileDirectory, "backups"), KeepVersions = 5 });
        History = new FileHistory(Path.Combine(ProfileDirectory, "history"), ReadHistoryPolicy());
        OpenDocument.History = History;
        PruneHistoryInBackground();
        Locks = new NksHub.Textida.Core.Files.FileLocks(Path.Combine(ProfileDirectory, "locks"), Guid.NewGuid().ToString("N")[..8]);
        Remote = new RemoteServices(ProfileDirectory, Credentials);
        Plugins.SyncToolNetwork(); // the tools' proxy follows the network policy from the first server on
        Reviews =new ReviewStore(Path.Combine(ProfileDirectory, "reviews"));
    }

    /// <summary>Reads the data plugins of the profile again; a plugin seen for the first time gets its commands.</summary>
    internal void ReloadClips()
    {
        Clips.Load();
        LanguageModes.UseUserGrammars(Clips.Grammars);
        AppCommands.BindClips(this);
        Plugins.McpToolsMayHaveChanged();
    }

    /// <summary>
    /// The facts every variable is resolved from (see <see cref="VariableScope"/>): the file, the selection, the clock in the date format of the settings and the
    /// user's own variables and those of the project the file is in. Clips, recipes and tools all take their variables from here. Problem: why the user variables
    /// file or the one of the project could not be read, or null.
    /// </summary>
    internal VariableContext VariableContextFor(string? path, string selection, out string? problem)
    {
        string userFile = Path.Combine(ProfileDirectory, UserVariables.FileName);
        var (user, why) = UserVariables.Load(userFile);
        var (project, projectWhy, _) = ProjectVariables.Load(path, userFile);
        problem = why ?? projectWhy;
        return new VariableContext
        {
            FilePath = path, Selection = selection, Now = Clock(), User = user, Project = project,
            DateTimeFormat = Workbench.Settings.GetString("editor.dateTimeFormat"),
            Culture = CultureInfo.GetCultureInfo(Loc.Language),
        };
    }

    private string EffectiveLanguage()
    {
        var chosen = Workbench.Settings.GetString("workbench.uiLanguage");
        if (chosen != "auto") return chosen;
        return SystemLanguage.Pick(CultureInfo.CurrentUICulture, Loc.Languages);
    }

    private void RunStartupOpen(CommandLineArgs args)
    {
        var request = new IpcRequest { NewWindow = false, Wait = false, Files = args.Files.Select(f => new IpcFile { Path = f.Path, Line = f.Line, Hex = f.Hex, Offset = f.Offset }).ToList(), Diff = args.Diff?.ToList(), Project = args.Project };
        _ = OpenRequestAsync(request).ContinueWith(t => { if (t.Exception is { } e) _active?.SetStatusMessage(e.InnerException?.Message ?? e.Message); }, TaskScheduler.FromCurrentSynchronizationContext());
    }

    /// <summary>The system asked the running program to open files (macOS: <c>open</c>, a double click, a drop on the icon). They open in the window that was used last; a folder opens as the root of a window.</summary>
    private void OpenFromSystem(ActivatedEventArgs e)
    {
        if (e is not FileActivatedEventArgs activated) return;
        var paths = activated.Files.Select(f => Avalonia.Platform.Storage.StorageProviderExtensions.TryGetLocalPath(f)).OfType<string>().ToList();
        var folder = paths.FirstOrDefault(Directory.Exists);
        var files = paths.Where(p => !Directory.Exists(p)).Select(p => new IpcFile { Path = p }).ToList();
        if (files.Count == 0 && folder is null) return;
        var request = new IpcRequest { Files = files, Project = folder };
        Dispatcher.UIThread.Post(() => _ = OpenRequestAsync(request).ContinueWith(t => { if (t.Exception is { } failure) _active?.SetStatusMessage(failure.InnerException?.Message ?? failure.Message); }, TaskScheduler.FromCurrentSynchronizationContext()));
    }

    private void StopServer()
    {
        if (_server is null) return;
        _server.DisposeAsync().AsTask().Wait(TimeSpan.FromSeconds(3));
        _server = null;
    }

    internal MainWindow CreateWindow(SavedWindow? saved, bool show = true, ShellLook? look = null)
    {
        var window = new MainWindow(this, look ?? ShellLook.ForThisMachine(), saved);
        window.Activated += (_, _) => _active = window;
        _windows.Add(window);
        _active = window;
        if (show) window.Show();
        return window;
    }

    /// <summary>Opens another window slightly offset from <paramref name="from"/>.</summary>
    internal MainWindow NewWindow(MainWindow? from)
    {
        var g = from?.CaptureGeometry();
        if (g is not null) { g.X += 32; g.Y += 32; g.Maximized = false; }
        return CreateWindow(g);
    }

    /// <summary>Opens the file in a new window the way <c>--new-window</c> does; what could not be opened is said in the status bar of <paramref name="from"/>, the window that asked.</summary>
    internal async Task OpenInNewWindowAsync(string path, MainWindow from)
    {
        try { await OpenRequestAsync(new IpcRequest { NewWindow = true, Files = [new IpcFile { Path = path }] }); }
        catch (IOException e) { from.SetStatusMessage(e.Message); }
    }

    internal void WindowClosed(MainWindow window)
    {
        SaveWindowState(window);
        _windows.Remove(window);
        if (_active == window) _active = _windows.LastOrDefault();
        if (_windows.Count > 0) SaveSession();
    }

    /// <summary>Writes the geometry of the window and the layout of its panels into the profile: when the window closes, and when the layout changes, so a crash does not lose it.</summary>
    internal void SaveWindowState(MainWindow window)
    {
        if (Startup.Args.Smoke) return;
        try { Startup.Profile.SaveWindow(window.CaptureGeometry()); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* losing the window position must not block closing */ }
    }

    /// <summary>Ends the program without questions (an update or a restore restarts it); unsaved work stays in the journal and comes back at the next start.</summary>
    internal void Exit() => _desktop?.Shutdown();

    /// <summary>The Quit command: closes the windows the way the user closes them, so each can ask about unsaved work and a cancel keeps it open.</summary>
    internal void Quit()
    {
        foreach (var window in _windows.ToList()) window.Close();
    }

    internal IReadOnlyList<MainWindow> Windows => _windows;

    internal MainWindow? ActiveWindow => _active ?? _windows.LastOrDefault();

    // ---- session ----

    /// <summary>The tab layout changed; it is written shortly after, not on every click.</summary>
    internal void SessionChanged()
    {
        _sessionTimer ??= new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
        _sessionTimer.Tick -= OnSessionTimer;
        _sessionTimer.Tick += OnSessionTimer;
        _sessionTimer.Stop();
        _sessionTimer.Start();
    }

    private void OnSessionTimer(object? sender, EventArgs e)
    {
        _sessionTimer?.Stop();
        SaveSession();
    }

    /// <summary>Writes the tab layout of every window into the journal.</summary>
    /// <summary>The full paths of the files the editor has open or will open again: tabs, saved sessions, projects and the documents of the journal.</summary>
    internal HashSet<string> PathsInUse()
    {
        var paths = new HashSet<string>(OperatingSystem.IsLinux() ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase);
        void Add(string? path)
        {
            if (!string.IsNullOrEmpty(path)) try { paths.Add(Path.GetFullPath(path)); } catch (ArgumentException) { /* not a path */ }
        }
        foreach (var window in _windows)
            foreach (var tab in window.Tabs) Add(tab.Doc.Path);
        foreach (var session in Workspace.Sessions())
            foreach (var tab in session.Groups.SelectMany(g => g.Tabs)) Add(tab.Path);
        foreach (var file in Workspace.Projects.SelectMany(p => p.Files)) Add(file);
        foreach (var document in Journal.Recovery.Documents) Add(document.Path);
        foreach (var document in Journal.Pending) Add(document.Path);
        return paths;
    }

    internal void SaveSession()
    {
        var groups = new List<SessionGroup>();
        int active = 0;
        foreach (var w in _windows)
        {
            var model = w.CaptureSession();
            if (w == ActiveWindow) active = groups.Count + model.ActiveGroup;
            groups.AddRange(model.Groups);
        }
        Journal.UpdateSession(new SessionModel(groups, active));
    }

    /// <summary>
    /// Runs on the UI thread. The returned task completes when every requested tab is closed if <see cref="IpcRequest.Wait"/> is set, otherwise at once.
    /// Fails with the first file that could not be read, after opening the others. A file that is open already is shown where it is; a request for a new window
    /// opens it there a second time, the way opening it from another window does, unless it holds unsaved changes: the copy would not have them, so it stays where it is.
    /// </summary>
    internal Task OpenRequestAsync(IpcRequest request)
    {
        var project = request.Project is { } asked ? Path.GetFullPath(asked) : null;
        if (project is not null && !Directory.Exists(project)) return Task.FromException(new DirectoryNotFoundException(Loc.Get(K.FilesErrorOpenFolder, ("reason", project))));
        var before = _active;
        // where a file that is not open yet goes; a file that stays in the window it is open in does not send the others there
        var target = project is not null ? WindowForProject(project, request.NewWindow) : request.NewWindow || _active is null ? NewWindow(_active) : _active;
        var made = project is null && request.NewWindow && before is not null ? target : null;
        MainWindow? kept = null;
        var waits = new List<Task>();
        if (project is not null && !string.Equals(target.FileRootFolder, project, MainWindow.PathComparison)) waits.Add(target.ShowFolderAsync(project));
        Exception? failure = null;
        foreach (var f in request.Files)
        {
            try
            {
                string path = Path.GetFullPath(f.Path);
                var owner = _windows.FirstOrDefault(w => w.Documents.Any(d => string.Equals(d.Path, path, MainWindow.PathComparison) && (!request.NewWindow || d.Doc.IsModified))) ?? target;
                var tab = owner.OpenFile(f.Path, f.Line);
                if (f.Hex) tab = owner.OpenHex(tab, f.Offset);
                if (!ReferenceEquals(owner, target))
                {
                    kept = owner;
                    if (request.NewWindow) owner.SetStatusMessage(Loc.Get(K.StatusNewWindowUnsaved, ("title", tab.Title)));
                }
                if (request.Wait) waits.Add(tab.Closed.Task);
            }
            catch (IOException e) { failure ??= e; }
        }

        // the window that comes to the front: the new one that was made for the files, else the one that already had a file of the request
        var window = made ?? kept ?? target;
        if (request.Diff is { Count: 2 } diff)
        {
            try
            {
                var compare = window.CompareFiles(diff[0], diff[1]);
                if (request.Wait) waits.Add(compare.Closed.Task);
            }
            catch (IOException e) { failure ??= e; }
        }

        // none of the files went into the window made for them (unsaved changes kept them where they are, or they could not be read): it would stay empty
        if (made is not null && request.Files.Count > 0 && !made.Tabs.Any())
        {
            window = kept ?? before!;
            made.Close();
        }

        if (window.WindowState == WindowState.Minimized) window.WindowState = WindowState.Normal;
        window.Activate();
        Dispatcher.UIThread.Post(window.FocusActiveView, DispatcherPriority.Background); // the keyboard goes to the document, not to the menu
        if (failure is not null) return Task.FromException(failure);
        return waits.Count == 0 ? Task.CompletedTask : Task.WhenAll(waits);
    }

    /// <summary>The window for a folder opened as a project: the one that has it as its root already, else the active window while it shows no folder and no file, else a new one.</summary>
    private MainWindow WindowForProject(string folder, bool newWindow)
    {
        if (_windows.FirstOrDefault(w => string.Equals(w.FileRootFolder, folder, MainWindow.PathComparison)) is { } shown) return shown;
        if (!newWindow && _active is { FileRootFolder: null } active && active.Tabs.All(t => t.Path is null)) return active;
        return NewWindow(_active);
    }

    // ---- settings ----

    /// <summary>Opens the settings (one window). With a <paramref name="query"/> the search is filled in; with a <paramref name="key"/> (a setting, or the command of a shortcut) the page of its category opens with that row framed and in view.</summary>
    internal void OpenSettings(string? query = null, string? key = null)
    {
        if (_settingsWindow is null)
        {
            _settingsWindow = new SettingsWindow(this, query, key);
            _settingsWindow.Closed += (_, _) => _settingsWindow = null;
            _settingsWindow.Show();
            return;
        }
        _settingsWindow.Activate();
        if (query is not null) _settingsWindow.SetQuery(query);
        if (key is not null) _settingsWindow.ShowKey(key, keepSearch: query is not null);
    }

    internal SettingsWindow? SettingsView => _settingsWindow;

    /// <summary>Opens the offline help (one window) at a topic id; without one it keeps the topic on screen, or the start page.</summary>
    internal void OpenHelp(string? topic = null)
    {
        if (_helpWindow is null)
        {
            _helpWindow = new HelpWindow();
            _helpWindow.Closed += (_, _) => _helpWindow = null;
            _helpWindow.Show();
        }
        else _helpWindow.Activate();
        if (topic is not null) _helpWindow.ShowTopic(topic);
    }

    internal HelpWindow? HelpView => _helpWindow;

    internal void SetTheme(string tag) => Workbench.Set("workbench.theme", tag);

    internal void SetLanguage(string tag) => Workbench.Set("workbench.uiLanguage", tag);

    private void OnSettingChanged(string key)
    {
        switch (key)
        {
            case "workbench.theme":
                Settings.Theme = Workbench.Settings.GetString("workbench.theme");
                ApplyThemeVariant();
                foreach (var w in _windows) w.ApplyTexts();
                break;
            case "workbench.uiLanguage":
                Settings.Language = EffectiveLanguage();
                Workbench.SetLanguage(Settings.Language);
                EditorFontFallbacks.Shared.UseLanguage(Settings.Language);
                Loc.SetLanguage(Settings.Language);
                foreach (var w in _windows) w.ApplyTexts();
                break;
            case var k when k.StartsWith("history.", StringComparison.Ordinal):
                History.Policy = ReadHistoryPolicy();
                PruneHistoryInBackground();
                break;
            case "search.regexTimeoutMs":
                ApplyRegexTimeout();
                break;
            case "files.secretFilePatterns":
                ApplySecretFilePatterns();
                foreach (var w in _windows) w.RefreshSecrets();
                break;
            case EditorThemes.ThemeSetting or EditorThemes.ColorsSetting:
                EditorThemes.Reload();
                break;
            case MainWindow.IconSkinSetting:
                IconSkin.Use(Workbench.Settings.GetString(MainWindow.IconSkinSetting));
                foreach (var w in _windows) w.RefreshToolbar();
                break;
        }
    }

    private void ApplySecretFilePatterns() => SecretValues.FilePatterns = Workbench.Settings.GetString("files.secretFilePatterns");

    /// <summary>The history settings; 0 in a limit means no limit.</summary>
    private HistoryPolicy ReadHistoryPolicy()
    {
        var s = Workbench.Settings;
        long? Limit(string key, long unit = 1) => s.GetInt(key) is > 0 and var n ? n * unit : null;
        return new HistoryPolicy
        {
            Enabled = s.GetBool("history.enabled"),
            StoreSecretFiles = s.GetBool("history.storeSecretFiles"),
            MaxRevisionsPerFile = (int?)Limit("history.maxRevisionsPerFile"),
            MaxAge = Limit("history.maxAgeDays") is { } days ? TimeSpan.FromDays(days) : null,
            MaxBytesPerFile = Limit("history.maxMiBPerFile", 1L << 20),
            MaxTotalBytes = Limit("history.maxTotalMiB", 1L << 20),
            MaxRevisionBytes = PluginLimits.HistoryRevisionMaxBytes,
            PatchAboveBytes = PluginLimits.HistoryPatchAboveBytes,
            MaxPatchPercent = PluginLimits.HistoryPatchMaxPercent,
        };
    }

    /// <summary>
    /// An update inside the program replaces the files and leaves the integration as the older version wrote it. Where the user has "Open in Textida" switched on and the entry
    /// that opens a file in a new window is not there yet, it is written now: the Explorer verb on Windows, the quick action on macOS. Nothing is added where the entry is switched off,
    /// and a refusal of the system is not an error of the start.
    /// </summary>
    internal static void CompleteSystemIntegration(string menuLabel, string actionLabel)
    {
        try
        {
            if (OperatingSystem.IsWindows() && ShellHost.Open() is { } shell && shell.CompleteMenu(menuLabel)) shell.Notify();
            MacHost.Open()?.CompleteFinderAction(actionLabel);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException or InvalidOperationException) { /* the switch in the settings writes it too */ }
    }

    /// <summary>Applies the retention limits to the whole store off the UI thread; a store that cannot be opened is reported when the user next uses the history.</summary>
    private void PruneHistoryInBackground()
    {
        var history = History;
        _ = Task.Run(() =>
        {
            try { history.PruneAll(); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or HistoryFormatException) { /* retried at the next start or settings change */ }
        });
    }

    private void ApplyRegexTimeout() => RegexTools.MatchTimeoutMs = (int)Workbench.Settings.GetInt("search.regexTimeoutMs");

    private void ApplyThemeVariant() => RequestedThemeVariant = Contrast.Colors is { } contrast ? (contrast.IsDark ? ThemeVariant.Dark : ThemeVariant.Light) : Settings.Theme switch
    {
        "light" => ThemeVariant.Light,
        "dark" => ThemeVariant.Dark,
        _ => ThemeVariant.Default,
    };

    private ContrastTheme? _contrast;
    private bool _contrastWatched;

    /// <summary>The colours of high contrast, while the system asks for it.</summary>
    internal ContrastTheme Contrast
    {
        get
        {
            if (_contrast is null)
            {
                _contrast = new ContrastTheme(this);
                _contrast.Changed += () => EditorThemesOrNull?.Reload();
            }
            return _contrast;
        }
    }

    /// <summary>The colour themes of the editor (P3.2.5); null before the first <see cref="Configure"/>.</summary>
    internal EditorThemes? EditorThemesOrNull { get; private set; }

    internal EditorThemes EditorThemes => EditorThemesOrNull!;

    /// <summary>Raised when the colours the editors draw in changed: another colour theme, other custom colours, high contrast on or off.</summary>
    internal event Action? EditorColorsChanged;

    internal void NotifyEditorColors() => EditorColorsChanged?.Invoke();

    /// <summary>Tests set this to ask for high contrast, or to refuse it, without the system doing so; null follows the system.</summary>
    internal bool? ForceContrast { get; set; }

    private void WatchContrast()
    {
        UpdateContrast();
        if (_contrastWatched || PlatformSettings is not { } settings) return;
        _contrastWatched = true;
        settings.ColorValuesChanged += (_, _) => Dispatcher.UIThread.Post(UpdateContrast);
    }

    /// <summary>Follows the system: when it asks for high contrast its colours go over the shell; when it stops asking, the theme of the settings shows again.</summary>
    internal void UpdateContrast()
    {
        var values = PlatformSettings?.GetColorValues();
        bool high = ForceContrast ?? values?.ContrastPreference == ColorContrastPreference.High;
        if (high) Contrast.Apply(ContrastColors.FromSystem() ?? (values?.ThemeVariant == PlatformThemeVariant.Dark ? ContrastColors.Black : ContrastColors.White));
        else if (Contrast.IsOn)
        {
            Contrast.Restore();
            ApplyThemeVariant();
        }
    }
}
