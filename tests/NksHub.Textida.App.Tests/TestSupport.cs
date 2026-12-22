using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using NksHub.Textida.App.Profile;
using NksHub.Textida.App.Services;
using NksHub.Textida.AvaloniaEditAdapter;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Startup;
using NksHub.Textida.Core.Encodings;

[assembly: AvaloniaTestApplication(typeof(NksHub.Textida.App.Tests.TestAppBuilder))]

namespace NksHub.Textida.App.Tests;

public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).With(Editing.EditorFontFallbacks.Options);
}

internal static class Repo
{
    public static string Root { get; } = Find();

    public static string AppSources => Path.Combine(Root, "src", "NksHub.Textida.App");

    private static string Find()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "NksHub.Textida.sln"))) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("NksHub.Textida.sln not found above " + AppContext.BaseDirectory);
    }
}

/// <summary>Temporary directory removed with the object.</summary>
internal sealed class TempDir : IDisposable
{
    public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "textida-test-" + Guid.NewGuid().ToString("N"));

    public TempDir() => Directory.CreateDirectory(Path);

    public string File(string name, string content = "")
    {
        var p = System.IO.Path.Combine(Path, name);
        System.IO.File.WriteAllText(p, content);
        return p;
    }

    public string Bytes(string name, byte[] content)
    {
        var p = System.IO.Path.Combine(Path, name);
        System.IO.File.WriteAllBytes(p, content);
        return p;
    }

    public void Dispose()
    {
        try { Directory.Delete(Path, recursive: true); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }
}

/// <summary>Answers dialogs from a script instead of opening windows. Unscripted questions fail the test.</summary>
internal sealed class ScriptedDialogs : IDialogs
{
    public Queue<int> Answers { get; } = new();
    public List<ChoiceRequest> Asked { get; } = [];
    public Queue<SaveAsChoice?> SaveAs { get; } = new();
    public List<SaveAsRequest> SaveAsAsked { get; } = [];
    public Queue<string?> Prompts { get; } = new();
    public List<string> Picked { get; } = [];
    public Queue<string?> Folders { get; } = new();
    public Queue<NksHub.Textida.Core.Colors.Rgba?> ScreenColors { get; } = new();
    public Task<NksHub.Textida.Core.Colors.Rgba?> PickScreenColorAsync(Window owner, Func<(NksHub.Textida.Core.Colors.Rgba Color, int X, int Y)?> read) => Task.FromResult(ScreenColors.Count > 0 ? ScreenColors.Dequeue() : null);

    /// <summary>Runs when a question is asked, before it is answered; a test changes the document here to see what a command does when the file moves under it.</summary>
    public Action? WhileAsking { get; set; }

    public Task<int> ChooseAsync(Window owner, ChoiceRequest request)
    {
        Asked.Add(request);
        WhileAsking?.Invoke();
        if (Answers.Count == 0) throw new InvalidOperationException("Unexpected dialog: " + request.Title + " / " + request.Message);
        return Task.FromResult(Answers.Dequeue());
    }

    public Task<SaveAsChoice?> SaveAsAsync(Window owner, SaveAsRequest request)
    {
        SaveAsAsked.Add(request);
        return Task.FromResult(SaveAs.Count > 0 ? SaveAs.Dequeue() : throw new InvalidOperationException("Unexpected Save As dialog"));
    }

    public Task<IReadOnlyList<string>> PickFilesAsync(Window owner) => Task.FromResult<IReadOnlyList<string>>([.. Picked]);

    public Task<string?> PickFolderAsync(Window owner) => Task.FromResult(Folders.Count > 0 ? Folders.Dequeue() : null);

    public Queue<string?> SaveFiles { get; } = new();
    public List<string> SaveFileNames { get; } = [];

    public Task<string?> PickSaveFileAsync(Window owner, string title, string suggestedName)
    {
        SaveFileNames.Add(suggestedName);
        return Task.FromResult(SaveFiles.Count > 0 ? SaveFiles.Dequeue() : null);
    }

    /// <summary>What the preview of the prompt showed for the scripted answer, for tests of the preview.</summary>
    public List<string> Previews { get; } = [];
    public Queue<TextCodec?> Encodings { get; } = new();
    public List<IReadOnlyList<(TextCodec Codec, int Lost)>> EncodingsOffered { get; } = [];

    public Task<string?> PromptAsync(Window owner, string title, string label, string initial, Func<string, string>? preview = null)
    {
        var answer = Prompts.Count > 0 ? Prompts.Dequeue() : null;
        if (preview is not null && answer is not null) Previews.Add(preview(answer));
        return Task.FromResult(answer);
    }

    public Queue<string?> Secrets { get; } = new();
    public List<string> SecretsAsked { get; } = [];

    public Task<string?> PromptSecretAsync(Window owner, string title, string label)
    {
        SecretsAsked.Add(label);
        return Task.FromResult(Secrets.Count > 0 ? Secrets.Dequeue() : null);
    }

    public Task<TextCodec?> PickEncodingAsync(Window owner, string title, string label, IReadOnlyList<(TextCodec Codec, int Lost)> targets, TextCodec preselected)
    {
        EncodingsOffered.Add(targets);
        return Task.FromResult(Encodings.Count > 0 ? Encodings.Dequeue() : throw new InvalidOperationException("Unexpected encoding picker"));
    }

    public Task ShowAboutAsync(Window owner) => Task.CompletedTask;

    public Queue<HexBookmarkForm?> BookmarkForms { get; } = new();
    public List<HexBookmarkForm> BookmarkAsked { get; } = [];

    public Task<HexBookmarkForm?> HexBookmarkAsync(Window owner, HexBookmarkForm initial)
    {
        BookmarkAsked.Add(initial);
        return Task.FromResult(BookmarkForms.Count > 0 ? BookmarkForms.Dequeue() : throw new InvalidOperationException("Unexpected bookmark dialog"));
    }

    public Queue<NksHub.Textida.Core.Csv.CsvDialect?> TableRegions { get; } = new();
    /// <summary>What the preview of the table dialog showed for each scripted answer.</summary>
    public List<string> TableRegionPreviews { get; } = [];

    public Task<NksHub.Textida.Core.Csv.CsvDialect?> TableRegionAsync(Window owner, NksHub.Textida.Core.Csv.CsvDialect initial, Func<NksHub.Textida.Core.Csv.CsvDialect, string> preview)
    {
        var answer = TableRegions.Count > 0 ? TableRegions.Dequeue() : throw new InvalidOperationException("Unexpected table dialog");
        if (answer is { } dialect) TableRegionPreviews.Add(preview(dialect));
        return Task.FromResult(answer);
    }

    public Queue<LineInsertOptions?> InsertOptions { get; } = new();
    public Queue<SortOptions?> SortOptionsAnswers { get; } = new();
    /// <summary>What the preview of the insert and sort dialogs showed for the scripted answers.</summary>
    public List<string> LinePreviews { get; } = [];
    public int LineDialogsAsked { get; private set; }

    public Task<LineInsertOptions?> InsertIntoLinesAsync(Window owner, LineInsertOptions initial, Func<LineInsertOptions, string> preview)
    {
        LineDialogsAsked++;
        var answer = InsertOptions.Count > 0 ? InsertOptions.Dequeue() : null;
        if (answer is not null) LinePreviews.Add(preview(answer));
        return Task.FromResult(answer);
    }

    public Queue<IReadOnlyDictionary<string, string>?> ClipForms { get; } = new();
    /// <summary>What the form showed for each scripted answer: the refused fields and the preview.</summary>
    public List<ClipFormState> ClipStates { get; } = [];
    public List<IReadOnlyDictionary<string, string>> ClipInitial { get; } = [];
    public int ClipFormsAsked { get; private set; }

    public Task<IReadOnlyDictionary<string, string>?> ClipFormAsync(Window owner, string title, IReadOnlyList<NksHub.Textida.Workbench.Clips.ClipField> fields,
        IReadOnlyDictionary<string, string> initial, Func<IReadOnlyDictionary<string, string>, ClipFormState> evaluate)
    {
        ClipFormsAsked++;
        ClipInitial.Add(initial);
        var answer = ClipForms.Count > 0 ? ClipForms.Dequeue() : null;
        if (answer is not null) ClipStates.Add(evaluate(answer));
        return Task.FromResult(answer);
    }

    public Task<SortOptions?> SortLinesAsync(Window owner, SortOptions initial, Func<SortOptions, string> preview)
    {
        LineDialogsAsked++;
        var answer = SortOptionsAnswers.Count > 0 ? SortOptionsAnswers.Dequeue() : null;
        if (answer is not null) LinePreviews.Add(preview(answer));
        return Task.FromResult(answer);
    }
}

internal static class TestApp
{
    /// <summary>Points the static startup context at a throw-away profile (settings, journal and backups live in it) and builds the services of that run.</summary>
    public static App Prepare(TempDir temp, ScriptedDialogs? dialogs = null)
    {
        // the channel names a machine-wide pipe and lock file, so a second test run on the same machine (another suite, another checkout) must not share it: the MCP server of one would answer the client of the other
        App.Startup = new StartupContext(CommandLine.Parse(["--smoke"], temp.Path), new ProfileStore(temp.Path), "test-" + Environment.ProcessId, null);
        var app = (App)Application.Current!;
        // a process start takes tens of seconds on an overloaded machine; the 10 s the product allows for the handshake would fail every test that waits for a plugin
        PluginLimits.HandshakeTimeout = TimeSpan.FromSeconds(60);
        app.Configure();
        app.Dialogs = dialogs ?? new ScriptedDialogs();
        // the test clients of the MCP server do not say who they are; a new client has no permission, so the tests of the server's tools allow that name (McpClientPermissionTests do not)
        app.Plugins.Mcp.Clients.Decide(NksHub.Textida.PluginHost.Mcp.McpServer.UnknownClient, true);
        // a Markdown file opens in reading by default (P9.3.4); the tests of the other features open .md files and work in the editor, so the layer under the user's settings (nothing is written)
        // gives them source; the tests of the modes set the user's value
        // the same layer keeps the hot exit for the tests that close windows with unsaved text; the tests of files.restoreTabs set the user's value
        app.Workbench.Settings.SetLayer(NksHub.Textida.Workbench.Settings.SettingSource.Plugin, new System.Text.Json.Nodes.JsonObject { ["markdown.defaultMode"] = "source", ["files.restoreTabs"] = "always" }, name: "tests");
        return app;
    }

    /// <summary>Same profile, new run: the journal of the previous run is left as a crash leaves it (no clean-exit flag).</summary>
    public static App Restart(TempDir temp, App previous, ScriptedDialogs? dialogs = null)
    {
        foreach (var w in previous.Windows.ToList()) w.CloseWithoutQuestions();
        previous.Journal.Dispose();
        return Prepare(temp, dialogs);
    }

    /// <summary>Closes every window and releases the journal so the folder can be deleted.</summary>
    public static void Cleanup(App app)
    {
        // settings and help belong to no main window; left open they stay subscribed to Loc.Changed and answer the next test's language switch
        app.SettingsView?.Close();
        app.HelpView?.Close();
        foreach (var w in app.Windows.ToList())
        {
            foreach (var t in w.Tabs.ToList()) w.CloseTab(t); // no question at the end of a test
            w.Close();
        }
        app.Journal.Dispose();
        // plugin processes and the MCP listener of this run must not outlive it: their callbacks would land in the next test
        Finish(Task.Run(() => app.Plugins.DisposeAsync().AsTask()), TimeSpan.FromSeconds(15));
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Waits for <paramref name="task"/> while the UI thread keeps working: stopping an agent continues there, and a plain Wait would hold it until the limit. A failed task does not fail the cleanup.</summary>
    public static void Finish(Task task, TimeSpan limit)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (!task.IsCompleted && sw.Elapsed < limit)
        {
            Dispatcher.UIThread.RunJobs();
            Thread.Sleep(5);
        }
        _ = task.Exception;
    }

    /// <summary>The window frame of Windows 11: the menu is drawn inside the window. On macOS the default look puts it into the system menu bar.</summary>
    public static ShellLook WindowsLook { get; } = ShellLook.Choose(true, false, 22621);

    public static RawInputModifiers Mod =>Shortcuts.Primary == KeyModifiers.Meta ? RawInputModifiers.Meta : RawInputModifiers.Control;

    public static void Press(Window w, Key key, RawInputModifiers mods = RawInputModifiers.None, string? text = null) =>
        w.KeyPress(key, mods, PhysicalKeyFor(key), text);

    // The default keymap gives these commands another chord on macOS (the "mac" entries); each helper presses the chord of the platform.
    private static readonly bool Mac = OperatingSystem.IsMacOS();
    private const RawInputModifiers Cmd = RawInputModifiers.Meta;

    /// <summary>The modifier of the word keys: Ctrl, Option on macOS.</summary>
    public static RawInputModifiers Word => Mac ? RawInputModifiers.Alt : RawInputModifiers.Control;

    /// <summary>Alt+Left or Alt+Right, Command+Control+Left or Right on macOS, where Option+arrow moves by word.</summary>
    public static void Jump(Window w, bool back = true) => Press(w, back ? Key.Left : Key.Right, Mac ? Cmd | RawInputModifiers.Control : RawInputModifiers.Alt);

    /// <summary>Ctrl+Y, Command+Shift+Z on macOS.</summary>
    public static void Redo(Window w) => Press(w, Mac ? Key.Z : Key.Y, Mac ? Cmd | RawInputModifiers.Shift : RawInputModifiers.Control);

    /// <summary>F3 or Shift+F3, Command+G or Command+Shift+G on macOS.</summary>
    public static void FindNext(Window w, bool backwards = false)
    {
        var shift = backwards ? RawInputModifiers.Shift : RawInputModifiers.None;
        if (Mac) Press(w, Key.G, Cmd | shift);
        else Press(w, Key.F3, shift);
    }

    /// <summary>Ctrl+H, Command+Option+F on macOS.</summary>
    public static void Replace(Window w) => Press(w, Mac ? Key.F : Key.H, Mac ? Cmd | RawInputModifiers.Alt : RawInputModifiers.Control);

    /// <summary>Ctrl+F3, Command+E on macOS.</summary>
    public static void FindWord(Window w) => Press(w, Mac ? Key.E : Key.F3, Mac ? Cmd : RawInputModifiers.Control);

    /// <summary>Insert, Command+Option+I on macOS.</summary>
    public static void ToggleInsert(Window w) => Press(w, Mac ? Key.I : Key.Insert, Mac ? Cmd | RawInputModifiers.Alt : RawInputModifiers.None);

    private static PhysicalKey PhysicalKeyFor(Key key) => Enum.TryParse<PhysicalKey>(key.ToString(), out var p) ? p : PhysicalKey.None;

    public static void Type(Window w, string text)
    {
        foreach (var c in text) w.KeyTextInput(c.ToString());
    }

    /// <summary>Lets the pool end the column count of a far move into a long line, and runs the move that waited for it on the UI thread.</summary>
    public static void Settle(Editing.PagedTextView paged, int milliseconds = 30_000)
    {
        for (var sw = System.Diagnostics.Stopwatch.StartNew(); paged.CaretMovePending && sw.ElapsedMilliseconds < milliseconds;)
        {
            Thread.Sleep(5);
            Dispatcher.UIThread.RunJobs();
        }
        Assert.False(paged.CaretMovePending, "the far move did not end");
    }
}
