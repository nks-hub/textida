using System.Text;
using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Text;
using NksHub.Textida.Core.Encodings;
using NksHub.Textida.PluginHost;

namespace NksHub.Textida.App.Startup;

/// <summary>
/// <c>--smoke</c>: runs inside the published program (NativeAOT) and checks what a trimmed build could silently lose.
/// It edits and saves a single-byte file and checks that only the edited byte changed, edits a file in the paged mode,
/// uses the command palette, the settings view and a split, round-trips a request through the real IPC transport,
/// switches the language and the theme, then exits with 0. Any failure prints the reason and exits with 1.
/// </summary>
internal sealed partial class SmokeTest(App app, MainWindow window, IClassicDesktopStyleApplicationLifetime desktop)
{
    private const string Sample = "smoke";
    private const string Lines = "a\nb\nc";
    private readonly List<string> _log = [];
    private readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();

    public async Task RunAsync()
    {
        var watchdog = Task.Delay(TimeSpan.FromSeconds(90)).ContinueWith(_ => Fail("timeout after 90 s"), TaskScheduler.Default);
        string? temp = null;
        try
        {
            await NextFrameAsync();

            var doc = window.NewDocument();
            Check(window.Tabs.Count() == 1 && window.Active == doc, "new document is the only and active tab");
            doc.Editor!.Document.Text = Sample;
            Check(doc.Editor.Document.Text == Sample && doc.Doc.Doc.IsModified, "editor accepts text and the document is modified");
            Check(window.StatusRightText.Contains("UTF-8", StringComparison.Ordinal), "status bar shows the encoding");
            _log.Add($"transparency={window.ActualTransparencyLevel}");

            temp = Path.Combine(Path.GetTempPath(), "textida-smoke-" + Environment.ProcessId);
            Directory.CreateDirectory(temp);
            var file = Path.Combine(temp, "latin2.txt");
            // "Příliš žluťoučký kůň" in Windows-1250, then two more lines
            byte[] original = [0x50, 0xF8, 0xED, 0x6C, 0x69, 0x9A, 0x20, 0x9E, 0x6C, 0x75, 0x9D, 0x6F, 0x75, 0xE8, 0x6B, 0xFD, 0x20, 0x6B, 0xF9, 0xF2, 0x0D, 0x0A, 0x32, 0x0D, 0x0A, 0x33];
            await File.WriteAllBytesAsync(file, original);

            var channel = "smoke-" + Environment.ProcessId;
            await using (var server = new IpcServer(channel, request => Dispatcher.UIThread.InvokeAsync(() => app.OpenRequestAsync(request))))
            {
                var reply = await IpcClient.SendAsync(channel, new IpcRequest { Files = [new IpcFile { Path = file, Line = 3 }] }, TimeSpan.FromSeconds(5));
                Check(reply.Ok, $"IPC reply ok ({reply.Error})");
            }
            var opened = window.Active;
            Check(opened is { Path: not null } && opened.Path == file, "IPC request opened the file in a tab");
            Check(opened!.Editor!.Document.Text.StartsWith("Příliš žluťoučký kůň", StringComparison.Ordinal), "Windows-1250 file decoded");
            Check(opened.CaretPosition().Line == 3, "caret is on the requested line");
            Check(window.StatusRightText.Contains("Windows-1250", StringComparison.Ordinal), "the status bar names its encoding");
            if (OperatingSystem.IsMacOS()) await CheckMacAccessibilityAsync(opened);

            opened.Editor.Document.Replace(1, 1, "r"); // ř -> r: one byte changes
            Check(opened.Doc.Doc.IsModified, "an edit marks the tab modified");
            Check(await window.SaveAsync(opened), "save succeeds");
            var saved = await File.ReadAllBytesAsync(file);
            var expected = (byte[])original.Clone();
            expected[1] = 0x72;
            Check(saved.SequenceEqual(expected), "the saved file differs from the original only in the edited byte");
            Check(!opened.Doc.Doc.IsModified, "the tab is clean after saving");

            await CheckAssemblyViewerAsync(temp);
            await CheckBundledPluginsAsync(temp);
            await CheckDataPackageAsync(temp);
            await CheckMarkdownAsync(temp);
            await CheckSvgAsync(temp);
            CheckEncodings();

            // a file above the switch size opens in the paged mode and takes a typed character, undo and save
            app.Workbench.Set("files.largeFileThreshold", System.Text.Json.Nodes.JsonValue.Create(1));
            var big = Path.Combine(temp, "big.log");
            await File.WriteAllBytesAsync(big, Encoding.ASCII.GetBytes(string.Concat(Enumerable.Range(1, 120_000).Select(i => $"line {i}\n"))));
            var largeTab = window.OpenFile(big, null);
            Check(largeTab.Doc.IsLarge && largeTab.Paged is not null, "a file above the threshold opens paged");
            Check(largeTab.Doc.SizeBadge is not null, "the large file has a size badge");
            for (int i = 0; i < 100 && !largeTab.Paged!.Index.Complete; i++) await Task.Delay(50);
            Check(largeTab.Paged!.InsertText("é"), "the paged view takes a typed character once the lines are indexed");
            Check(largeTab.Doc.Doc.IsModified && largeTab.Doc.Doc.ReadBytes(new Core.Documents.ByteRange(0, 3)).SequenceEqual("él"u8.ToArray()), "the typed character is in the document bytes");
            window.Undo();
            Check(!largeTab.Doc.Doc.IsModified, "undo takes the typed character back");
            largeTab.Paged.InsertText("x");
            Check(await window.SaveAsync(largeTab) && (await File.ReadAllBytesAsync(big))[0] == (byte)'x', "the paged document saves the typed character into its file");
            window.CloseTab(largeTab);
            window.CloseTab(opened);

            await CheckNavigationAsync(temp);

            // palette, settings view, undo, split
            var edit = window.NewDocument();
            edit.Editor!.Document.Text = Lines;
            edit.Editor.CaretOffset = 0;
            window.ShowPalette();
            window.SetPaletteQuery("save");
            Check(window.PaletteResults.Any(r => r.CommandId == "nks.file.save"), "the palette finds Save");
            window.ClosePalette();
            Check(await app.Workbench.Commands.ExecuteAsync("nks.edit.duplicateLine", new ShellContext(window, true)) == NksHub.Textida.Workbench.Commands.CommandOutcome.Handled
                && edit.Editor.Document.Text == "a\na\nb\nc", "a line command runs through the registry");
            window.Undo();
            Check(edit.Editor.Document.Text == "a\nb\nc", "undo takes the line command back in one step");
            var second = window.SplitView();
            Check(second is not null && window.Groups.Count == 2 && second!.Doc == edit.Doc, "split shows the same document in a second group");
            app.OpenSettings("tab");
            Check(app.SettingsView is { } sv && sv.ShownIds.Contains("editor.tabSize"), "the settings view finds the tab settings");
            app.SettingsView!.Close();
            Check(app.Journal.IsActive, "the journal is active");

            var csHeader = window.MenuHeaders[0];
            foreach (var lang in Loc.Languages.Skip(1))
            {
                app.SetLanguage(lang);
                Check(Loc.Language == lang && window.MenuHeaders[0] != csHeader && window.MenuHeaders.All(h => h.Length > 0), $"switch to {lang} changes menu headers");
            }
            app.SetLanguage(Loc.DefaultLanguage);
            Check(window.MenuHeaders[0] == csHeader, "switch back restores the default language");
            app.SetTheme("dark");
            await NextFrameAsync();
            app.SetTheme("light");
            await NextFrameAsync();
            app.SetTheme("system");

            Console.Out.WriteLine("SMOKE_OK " + string.Join(' ', _log));
            Console.Out.Flush();
            RemoveTemp(temp);
            desktop.Shutdown(0);
        }
        catch (Exception e)
        {
            RemoveTemp(temp);
            Fail(e.Message);
        }
        finally
        {
            GC.KeepAlive(watchdog);
        }
    }

    /// <summary>
    /// Opens a real .NET assembly (a tiny one that is embedded in the program) through the assembly viewer: the decompiler of a NativeAOT build has to read the metadata, decompile and give the C# of a known type into a read-only tab.
    /// </summary>
    private async Task CheckAssemblyViewerAsync(string temp)
    {
        string dll = Path.Combine(temp, "SmokeAssembly.dll");
        await using (var resource = typeof(SmokeTest).Assembly.GetManifestResourceStream("smoke/SmokeAssembly.dll"))
        {
            Check(resource is not null, "the smoke assembly is embedded in the program");
            await using var target = File.Create(dll);
            await resource!.CopyToAsync(target);
        }
        var tab = window.OpenFile(dll, null);
        Check(tab.Path is null && tab.Doc.ReadOnly, "an assembly opens as a read-only tab, not as a file");
        await window.AssemblyWork;
        await NextFrameAsync();
        string text = tab.Editor!.Document.Text;
        Check(text.Contains("class SmokeAssemblyMarker", StringComparison.Ordinal) && text.Contains("left * right", StringComparison.Ordinal), $"the decompiled C# contains the known type and its body ({text.Length} characters)");
        window.CloseTab(tab);
    }

    private static string Digits(string text) => new(text.Where(char.IsAsciiDigit).ToArray());

    /// <summary>
    /// Runs a command of the editor on the tab, which has to hold the keyboard focus (the commands are enabled for a focused editor only). The command returns at once and the plugin answers
    /// later; waits until no plugin command runs on the UI side any more.
    /// </summary>
    private async Task RunPluginCommandAsync(DocTab tab, string command)
    {
        for (int i = 0; i < 60 && !tab.Editor!.TextArea.IsFocused; i++)
        {
            tab.Editor.TextArea.Focus();
            await Task.Delay(50);
        }
        Check(tab.Editor!.TextArea.IsFocused, $"the editor of the tab has the focus for {command}");
        var outcome = await app.Workbench.Commands.ExecuteAsync(command, new ShellContext(window, forMenu: false));
        Check(outcome == NksHub.Textida.Workbench.Commands.CommandOutcome.Handled, $"{command} is handled");
        for (int i = 0; i < 200 && app.Plugins.IsBusy; i++) await Task.Delay(50);
        Check(!app.Plugins.IsBusy, $"{command} ends");
        await NextFrameAsync();
    }

    /// <summary>Waits for a notice bar that matches; a failure names the bars that were there.</summary>
    private async Task CheckNoticeAsync(Func<string, bool> match, string what)
    {
        for (int i = 0; i < 100 && !window.Notices.Any(n => match(n.Message)); i++) await Task.Delay(50);
        Check(window.Notices.Any(n => match(n.Message)), $"{what} (notices: {string.Join(" | ", window.Notices.Select(n => n.Message))})");
    }

    /// <summary>
    /// P3b.5.3, P8b.2.3: the built-in plugins sit next to the published program and start as processes of this app. The JSON formatter changes only the selected range of a Windows-1250 file with
    /// three kinds of line ending and refuses a text over its limit, the text tools count a document, the code explorer outlines Markdown.
    /// </summary>
    private async Task CheckBundledPluginsAsync(string temp)
    {
        foreach (var (id, _) in PluginServices.BuiltIns)
        {
            var problem = await app.Plugins.StartPluginAsync(id);
            Check(problem is null && app.Plugins.StatusOf(id)?.State == PluginState.Running, $"the bundled plugin {id} runs as a process ({problem})");
        }

        const string json = "{\"a\":[1,2],\"b\":\"ž\"}", head = "Příliš\r\n", tail = "\nkonec\r";
        var file = Path.Combine(temp, "mixed.json");
        byte[] original = TextCodec.Cp1250.Encode(head + json + tail);
        await File.WriteAllBytesAsync(file, original);
        var tab = window.OpenFile(file, null);
        await NextFrameAsync();
        tab.Editor!.Select(head.Length, json.Length);
        await RunPluginCommandAsync(tab, "nks.edit.formatJson");
        var formatted = tab.Editor.Document.Text;
        Check(formatted.StartsWith(head + "{", StringComparison.Ordinal) && formatted.EndsWith("}" + tail, StringComparison.Ordinal) && formatted.Length > original.Length, "the JSON plugin formats the selected range only");
        Check(formatted[head.Length..^tail.Length].Contains('\n') && JsonNode.DeepEquals(JsonNode.Parse(formatted[head.Length..^tail.Length]), JsonNode.Parse(json)), "the formatted range holds the same JSON");
        Check(await window.SaveAsync(tab), "the formatted file is saved");
        var saved = await File.ReadAllBytesAsync(file);
        var headBytes = TextCodec.Cp1250.Encode(head);
        var tailBytes = TextCodec.Cp1250.Encode(tail);
        Check(saved.AsSpan(0, headBytes.Length).SequenceEqual(headBytes) && saved.AsSpan(saved.Length - tailBytes.Length).SequenceEqual(tailBytes) && saved.Contains((byte)0x9E) && !saved.Contains((byte)0xC5),
            "the bytes outside the range and the code page of the file are kept");
        window.Undo();
        Check(tab.Editor.Document.Text == head + json + tail, "one undo takes the formatting back");
        var restart = await app.Plugins.RestartPluginAsync(PluginServices.JsonPluginId);
        Check(restart is null && app.Plugins.StatusOf(PluginServices.JsonPluginId)?.State == PluginState.Running && tab.Editor.Document.Text == head + json + tail, $"a restart of the JSON plugin repeats no write ({restart})");
        tab.Editor.Select(head.Length, json.Length);
        await RunPluginCommandAsync(tab, "nks.edit.formatJson");
        Check(tab.Editor.Document.Text == formatted, "the restarted plugin formats the same way");
        window.CloseTab(tab);

        var bigText = "[\n" + string.Concat(Enumerable.Repeat(string.Concat(Enumerable.Repeat("1,", 50)) + "\n", 10_400)) + "1]"; // 1 MiB and a little more, in 10 401 lines
        var bigFile = Path.Combine(temp, "toolarge.json");
        await File.WriteAllTextAsync(bigFile, bigText);
        var big = window.OpenFile(bigFile, null);
        await NextFrameAsync();
        Check(big.Surface is not null, "a JSON text of 1 MiB opens as text");
        await RunPluginCommandAsync(big, "nks.edit.formatJson");
        Check(big.Editor!.Document.TextLength == bigText.Length, "a text over the limit of the formatter is left alone");
        await CheckNoticeAsync(m => Digits(m).Contains("1048576", StringComparison.Ordinal) && Digits(m).Contains(bigText.Length.ToString(), StringComparison.Ordinal), "the notice names the size and the limit");
        window.CloseTab(big);

        var statsFile = Path.Combine(temp, "stats.txt");
        await File.WriteAllTextAsync(statsFile, "ab cd\r\nef\n");
        var stats = window.OpenFile(statsFile, null);
        await NextFrameAsync();
        Check(await app.Plugins.RunTextToolAsync(window, stats, "text.stats"), "the statistics start");
        await CheckNoticeAsync(m => Digits(m).StartsWith("1010335", StringComparison.Ordinal), "the text tools count 10 bytes, 10 characters, 3 words, 3 lines and 5 characters in the longest");
        window.CloseTab(stats);

        var outlineFile = Path.Combine(temp, "outline.md");
        await File.WriteAllTextAsync(outlineFile, "# Title\n## Part\ntext\n");
        app.Workbench.Set("markdown.defaultMode", "read"); // the reading page has no text surface: the outline reads the document
        var outline = window.OpenFile(outlineFile, null);
        await NextFrameAsync();
        Check(outline.Custom is MarkdownPreview, "a Markdown file opens in the reading page");
        Check(await app.Plugins.IndexSymbolsAsync(window, outline, reveal: false), "the Markdown outline is read");
        var symbols = app.Plugins.TabSymbols(outline, out bool current);
        Check(current && symbols.Select(s => s.Name).SequenceEqual(["Title", "Part"]), "the headings are the symbols of the current revision");
        window.CloseTab(outline);
    }

    /// <summary>
    /// P8b.2.3: a data package (a clip, a converter and a grammar) is installed from a ZIP, works without a process and is uninstalled; the own clip of the user, the other package
    /// and the files of the profile stay as they were.
    /// </summary>
    /// <summary>
    /// Code pages from the runtime (KOI8-R, Shift-JIS, GB18030) and one from a table of the editor (ISO-8859-16) turn a short sample into bytes and back to the same text and the same bytes: the
    /// published program carries the code page data, which a NativeAOT build might have trimmed.
    /// </summary>
    private void CheckEncodings()
    {
        foreach (var (name, text) in new[] { ("KOI8-R", "Привет, мир"), ("ISO-8859-16", "Șase țărani în Țara Românească"), ("Shift-JIS", "日本語テキスト ｶﾀｶﾅ"), ("GB18030", "中文 😀 ř") })
        {
            var codec = Core.Encodings.TextCodec.ByName(name);
            Check(codec is not null, $"the encoding {name} is listed");
            if (codec is null) continue;
            byte[] bytes;
            try { bytes = codec.Encode(text); }
            catch (Core.Encodings.UnrepresentableCharactersException) { Check(false, $"{name} writes its sample"); continue; }
            var decoded = codec.Decode(bytes);
            Check(decoded.Text == text && decoded.InvalidCount == 0, $"{name} reads its sample back");
            Check(codec.Encode(decoded.Text).SequenceEqual(bytes), $"{name} writes the same bytes again");
        }
    }

    private async Task CheckDataPackageAsync(string temp)
    {
        var manager = app.Plugins.Manager;
        Check(app.Clips.AddUserClip("Mine", "my own text", out _, out var detail) == SaveClipResult.Saved, $"an own clip is saved ({detail})");
        var userClips = await File.ReadAllBytesAsync(app.Clips.UserManifestPath);

        string Zip(string id, string contributes, params (string Name, string Text)[] files)
        {
            var path = Path.Combine(temp, id + ".zip");
            using var zip = System.IO.Compression.ZipFile.Open(path, System.IO.Compression.ZipArchiveMode.Create);
            void Add(string name, string text)
            {
                using var writer = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false));
                writer.Write(text);
            }
            Add("nkspad-plugin.json", $"{{\"schemaVersion\":1,\"id\":\"{id}\",\"name\":\"{id}\",\"version\":\"1.0.0\",\"api\":{{\"min\":1,\"max\":1}},\"permissions\":[],\"contributes\":{{{contributes}}}}}");
            foreach (var (name, text) in files) Add(name, text);
            return path;
        }

        async Task InstallAsync(string zip)
        {
            var package = manager.Prepare(zip);
            await manager.CommitAsync(package, package.NewPermissions);
            app.Plugins.SyncInstalled(package.Id);
            app.ReloadClips();
        }

        await InstallAsync(Zip("smoke.keep", "\"clips\":[{\"id\":\"keep\",\"title\":\"Keep\",\"text\":\"kept\"}]"));
        await InstallAsync(Zip("smoke.data",
            "\"clips\":[{\"id\":\"hi\",\"title\":\"Hi\",\"text\":\"hi\"}],\"converters\":[{\"id\":\"up\",\"title\":\"Up\",\"rules\":[{\"find\":\"a\",\"replace\":\"b\"}]}],\"grammars\":[\"lang.json\"]",
            ("lang.json", "{\"formatVersion\":1,\"id\":\"smoke-lang\",\"name\":\"Smoke\",\"extensions\":[\".smkl\"],\"comments\":{\"line\":\"#\"},\"rules\":[{\"match\":\"#.*\",\"token\":\"comment\"}]}")));
        Check(app.Clips.Problems.Count == 0, $"the library reads both packages ({string.Join("; ", app.Clips.Problems)})");
        Check(app.Clips.FindClip("smoke.data", "hi") is not null && app.Clips.FindConverter("smoke.data", "up") is not null && LanguageModes.ForPath("x.smkl").Id == "smoke-lang", "the package brings a clip, a converter and a grammar");

        var tab = window.NewDocument();
        tab.Editor!.Document.Insert(0, "a-a");
        tab.Editor.CaretOffset = 3;
        Check(window.RunDataCommand("smoke.data", "up", "converter") == NksHub.Textida.Workbench.Commands.CommandOutcome.Handled && tab.Editor.Document.Text == "b-b", "the converter of the package converts the text");
        tab.Editor.Select(3, 0); // the converter left its result selected
        window.RunDataCommand("smoke.data", "hi", "clip");
        for (int i = 0; i < 100 && tab.Editor.Document.Text == "b-b"; i++) await Task.Delay(50);
        Check(tab.Editor.Document.Text == "b-bhi", $"the clip of the package is inserted at the caret (text '{tab.Editor.Document.Text}')");

        await manager.UninstallAsync("smoke.data");
        app.Plugins.SyncInstalled("smoke.data");
        app.ReloadClips();
        Check(!Directory.Exists(Path.Combine(manager.Root, "smoke.data")) && Directory.Exists(Path.Combine(manager.Root, "smoke.keep")), "only the folder of the uninstalled package is gone");
        Check(app.Clips.FindClip("smoke.data", "hi") is null && app.Clips.FindConverter("smoke.data", "up") is null && LanguageModes.ForPath("x.smkl").Id == LanguageModes.PlainId, "its clip, converter and grammar are gone");
        Check(app.Clips.FindClip("smoke.keep", "keep") is not null && app.Clips.FindClip(ClipLibrary.UserPluginId, "mine") is not null, "the other package and the own clip of the user are still there");
        Check((await File.ReadAllBytesAsync(app.Clips.UserManifestPath)).SequenceEqual(userClips), "the file with the own clips of the user is byte for byte what it was");
        Check(tab.Editor.Document.Text == "b-bhi", "the open document is not touched by the uninstall");
        window.CloseTab(tab);
    }

    /// <summary>The file panel on a real folder, Go to Anything, the related file, a rename that carries an open document along, and the system recycle bin.</summary>
    private async Task CheckNavigationAsync(string temp)
    {
        string proj = Path.Combine(temp, "proj");
        Directory.CreateDirectory(Path.Combine(proj, "src"));
        File.WriteAllText(Path.Combine(proj, "src", "main.c"), "int main(void) { return 0; }\n");
        File.WriteAllText(Path.Combine(proj, "src", "main.h"), "#pragma once\n");
        Check(await window.ShowFolderAsync(proj) && window.FilePanelOpen && window.Files!.Rows.Count == 1, "the file panel lists the first level of a folder");
        await window.Files!.ExpandAsync(Path.Combine(proj, "src"));
        Check(window.Files.Rows.Select(r => r.Entry.Name).SequenceEqual(["src", "main.c", "main.h"]), "an opened folder lists its entries, folders first");

        var main = window.OpenFile(Path.Combine(proj, "src", "main.c"), null);
        window.GoToRelatedFile();
        Check(window.Active?.Path == Path.Combine(proj, "src", "main.h"), "the related file of main.c is main.h");

        window.ShowQuickOpen("src main");
        for (int i = 0; i < 100 && !window.QuickResults.Any(r => r.Title == "main.c" && r.Category is null); i++) await Task.Delay(50);
        Check(window.QuickResults.Any(r => r.Title == "main.c"), "Go to Anything finds a file by parts of its path");
        window.ClosePalette();

        main.Editor!.Document.Insert(0, "// ");
        string renamed = Path.Combine(proj, "src", "start.c");
        await window.RenameEntryAsync(Path.Combine(proj, "src", "main.c"), "start.c");
        Check(main.Path == renamed && main.Doc.Doc.IsModified && File.Exists(renamed) && !File.Exists(Path.Combine(proj, "src", "main.c")), "renaming an open file renames the tab and keeps the unsaved change");

        window.ShowPalette();
        window.SetPaletteQuery("=1+2*3");
        Check(window.QuickResults is [{ Title: "= 7" }], "the palette calculates 1+2*3");
        window.ClosePalette();
        CheckRecycleBin(temp);
    }

    private void CheckRecycleBin(string temp)
    {
        if (!Services.RecycleBin.IsSupported) return;
        string name = $"textida-smoke-{Environment.ProcessId}.txt";
        string victim = Path.Combine(temp, name);
        File.WriteAllText(victim, "x");
        Services.RecycleBin.Move(victim);
        Check(!File.Exists(victim), "the system recycle bin took the file out of its folder");
        string? found = null;
        if (OperatingSystem.IsMacOS())
        {
            string trash = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".Trash");
            found = Directory.EnumerateFiles(trash, "textida-smoke-" + Environment.ProcessId + "*").FirstOrDefault();
            Check(found is not null, "the file is in the Trash");
            if (found is not null) File.Delete(found);
        }
        else if (OperatingSystem.IsWindows())
        {
            string bin = Path.Combine(Path.GetPathRoot(victim)!, "$Recycle.Bin", System.Security.Principal.WindowsIdentity.GetCurrent().User!.Value);
            foreach (var meta in Directory.EnumerateFiles(bin, "$I*"))
            {
                var bytes = File.ReadAllBytes(meta);
                if (bytes.Length < 28 || BitConverter.ToInt64(bytes, 0) != 2 || !Encoding.Unicode.GetString(bytes, 28, Math.Max(0, BitConverter.ToInt32(bytes, 24) - 1) * 2).Equals(victim, StringComparison.OrdinalIgnoreCase)) continue;
                found = meta;
                File.Delete(meta);
                string data = Path.Combine(bin, "$R" + Path.GetFileName(meta)[2..]);
                if (File.Exists(data)) File.Delete(data);
            }
            Check(found is not null, "the file is in the recycle bin");
        }
    }

    [System.Runtime.Versioning.SupportedOSPlatform("macos")]
    private async Task CheckMacAccessibilityAsync(DocTab tab)
    {
        var editor = tab.Editor!;
        string FocusDetails() => $"managed {window.FocusManager?.GetFocusedElement()?.GetType().Name ?? "none"}, AX {MacAccessibilitySmoke.FocusedRole()}";
        nint root = window.TryGetPlatformHandle()!.Handle;
        editor.TextArea.Focus();
        await NextFrameAsync();
        nint element = 0;
        for (int i = 0; i < 30 && element == 0; i++)
        {
            element = MacAccessibilitySmoke.FindEditor(root);
            if (element == 0) await Task.Delay(100);
        }
        if (element == 0) Console.Error.WriteLine(MacAccessibilitySmoke.Dump(root));
        Check(element != 0, "the accessibility tree of the window contains the editor text element");
        Check(MacAccessibilitySmoke.Value(element) == editor.Document.Text, "AXValue is the document text");
        editor.CaretOffset = 5;
        await NextFrameAsync();
        Check(MacAccessibilitySmoke.SelectedRange(element) == (5, 0), "AXSelectedTextRange follows the caret");
        editor.Select(2, 3);
        await NextFrameAsync();
        Check(MacAccessibilitySmoke.SelectedRange(element) == (2, 3) && MacAccessibilitySmoke.SelectedText(element) == editor.SelectedText, "AXSelectedTextRange and AXSelectedText follow the selection");
        // Render frames can run before the Input and Background focus callbacks queued by IPC.
        await Dispatcher.UIThread.InvokeAsync(() =>
            Check(ReferenceEquals(window.FocusManager?.GetFocusedElement(), editor.TextArea) && MacAccessibilitySmoke.FocusedRole() == "AXTextArea",
                $"the editor text element is the focused element ({FocusDetails()})"), DispatcherPriority.ContextIdle);
        var strip = window.Groups[0].Strip;
        var item = strip.ContainerFromIndex(strip.SelectedIndex);
        Check(item?.Focus() == true && ReferenceEquals(window.FocusManager?.GetFocusedElement(), item),
            $"the tab strip item takes the keyboard focus ({FocusDetails()})");
        await NextFrameAsync();
        string focusedRole = MacAccessibilitySmoke.FocusedRole();
        Check(ReferenceEquals(window.FocusManager?.GetFocusedElement(), item) && !string.IsNullOrEmpty(focusedRole) && focusedRole != "AXTextArea",
            $"the focused element leaves the editor for the tab strip ({FocusDetails()})");
        editor.TextArea.Focus();
        await NextFrameAsync();
        Check(ReferenceEquals(window.FocusManager?.GetFocusedElement(), editor.TextArea) && MacAccessibilitySmoke.FocusedRole() == "AXTextArea",
            $"the focus returns to the editor text element ({FocusDetails()})");
    }

    private static void RemoveTemp(string? dir)
    {
        if (dir is not null) try { Directory.Delete(dir, recursive: true); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }

    private void Check(bool condition, string what)
    {
        if (!condition) throw new InvalidOperationException(what);
        _log.Add("ok:" + what.Replace(' ', '_') + "@" + _clock.ElapsedMilliseconds);
    }

    private Task NextFrameAsync()
    {
        var tcs = new TaskCompletionSource();
        window.RequestAnimationFrame(_ => window.RequestAnimationFrame(_ => tcs.TrySetResult()));
        return tcs.Task;
    }

    private void Fail(string reason)
    {
        Console.Error.WriteLine("SMOKE_FAIL " + reason);
        Console.Error.Flush();
        Environment.Exit(1);
    }
}
