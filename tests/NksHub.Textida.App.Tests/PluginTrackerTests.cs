using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Avalonia.Headless.XUnit;
using Avalonia.Input.Platform;
using Avalonia.Threading;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Text;
using NksHub.Textida.PluginHost.Documents;
using NksHub.Textida.PluginHost.Mcp;

namespace NksHub.Textida.App.Tests;

/// <summary>What the status bar asks plugins in the background stops with the tab and never nags, and the text tools read the selection of every kind of view.</summary>
[Collection("LocState")]
public class PluginTrackerTests : IDisposable
{
    private readonly TempDir _temp = new();
    private readonly ScriptedDialogs _dialogs = new();
    private readonly App _app;
    private readonly MainWindow _w;

    public PluginTrackerTests()
    {
        _app = TestApp.Prepare(_temp, _dialogs);
        _w = _app.CreateWindow(null);
        _w.Width = 1000;
        _w.Height = 700;
    }

    public void Dispose()
    {
        TestApp.Cleanup(_app);
        Loc.SetLanguage(Loc.DefaultLanguage);
        _temp.Dispose();
    }

    private static void Settle() { for (int i = 0; i < 20; i++) Dispatcher.UIThread.RunJobs(); }

    private static async Task PumpFor(int milliseconds)
    {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < milliseconds)
        {
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(10);
        }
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

    private DispatcherTimer? Timer(string field) =>
        (DispatcherTimer?)typeof(PluginServices).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(_app.Plugins);

    [AvaloniaFact]
    public async Task The_trackers_rest_after_a_window_with_a_json_tab_closed()
    {
        var second = _app.CreateWindow(null);
        var tab = second.OpenFile(_temp.File("a.json", "{ \"alpha\": 1, \"beta\": 2 }\n"), null);
        Settle();
        _app.Plugins.TrackKeyPath(second, tab); // what the status bar does after a caret move
        _app.Plugins.TrackSchema(second, tab);
        second.Close();
        Settle();
        await PumpFor(3000); // a timer that was already waiting may tick once

        int ticks = 0;
        Timer("_keyPathTimer")!.Tick += (_, _) => ticks++;
        Timer("_schemaTimer")!.Tick += (_, _) => ticks++;
        await PumpFor(3000);

        Assert.Equal(0, ticks);
    }

    [AvaloniaFact]
    public async Task A_refused_question_about_hidden_values_is_not_asked_again()
    {
        for (int i = 0; i < 500; i++) _dialogs.Answers.Enqueue(1); // Cancel
        var tab = _w.OpenFile(_temp.File(".env.json", "{ \"password\": \"hunter2\" }\n"), null);
        Settle();
        await PumpFor(5000);
        Assert.Empty(_dialogs.Asked);
    }

    [AvaloniaTheory]
    [InlineData("text")]
    [InlineData("hex")]
    [InlineData("paged")]
    public async Task Calculate_hash_and_copy_hashes_the_selected_part(string view)
    {
        const string content = "abc and the rest of the file\n";
        if (view == "paged") _app.Workbench.Set("files.largeFileThreshold", System.Text.Json.Nodes.JsonValue.Create(1));
        string all = view == "paged" ? "abc" + string.Concat(Enumerable.Repeat(" and the rest of the file\n", 90_000)) : content;
        var tab = _w.OpenFile(_temp.File("data.txt", all), null);
        Settle();
        if (view == "hex")
        {
            Assert.True(_w.SetViewMode(tab.Doc, ViewMode.Hex));
            Settle();
            tab = _w.Active!;
            tab.Hex!.Select(0, 3);
        }
        else if (view == "paged") tab.Paged!.SelectBytes(0, 3);
        else tab.Editor!.Select(0, 3);
        Settle();
        await _w.Clipboard!.SetTextAsync("nothing");
        var run = _app.Plugins.RunTextToolAsync(_w, tab, "text.hash", ",\"copy\":true,\"algorithm\":\"md5\"");
        await Until(() => run.IsCompleted, "the hash");
        string? copied = "nothing";
        for (int i = 0; i < 500 && copied == "nothing"; i++)
        {
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(10);
            copied = await _w.Clipboard!.TryGetTextAsync();
        }
        string Md5(string text) => Convert.ToHexString(System.Security.Cryptography.MD5.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
        copied = (copied ?? "").Trim().ToLowerInvariant();
        Assert.Equal(Md5("abc"), copied);
    }
}
