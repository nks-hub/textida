using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Shell;
using NksHub.Textida.Core.Documents;
using NksHub.Textida.App.Text;
using NksHub.Textida.PluginHost.Documents;
using NksHub.Textida.PluginHost.Mcp;

namespace NksHub.Textida.App.Tests;

/// <summary>What an assistant can read of a shared tab follows the tab: the share ends with it, can always be taken back, and hidden values stay hidden.</summary>
[Collection("LocState")]
public class McpShareLifetimeTests : IDisposable
{
    private readonly TempDir _temp = new();
    private readonly ScriptedDialogs _dialogs = new();
    private readonly App _app;
    private readonly MainWindow _w;

    public McpShareLifetimeTests()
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

    private static async Task<T> Pump<T>(Task<T> task)
    {
        await Until(() => task.IsCompleted, "a call");
        return await task;
    }

    private async Task<string> ReadAsync(Guid document, long revision)
    {
        try
        {
            using var request = JsonDocument.Parse($"{{\"document\":\"{document}\",\"revision\":{revision},\"start\":0,\"end\":12,\"snap\":true}}");
            return Encoding.UTF8.GetString((await Pump(_app.Plugins.Documents.HandleAsync(McpServer.ClientId, DocumentMethods.ReadText, request.RootElement, default).AsTask()))!);
        }
        catch (Exception e) { return "refused: " + e.GetType().Name + " " + e.Message; }
    }

    private async Task ShareCommandAsync()
    {
        _w.ShareTabWithMcp();
        await Until(() => _w.McpTask.IsCompleted, "the share command");
        await _w.McpTask;
    }

    /// <summary>What the server does before it answers a request for the outline.</summary>
    private async Task OutlineAsync(Guid document)
    {
        var ensure = _app.Plugins.Mcp.EnsureOutlineAsync(document, CancellationToken.None);
        await Until(() => ensure.IsCompleted, "the outline");
        await ensure;
    }

    [AvaloniaFact]
    public async Task A_proposal_made_for_a_document_that_was_reloaded_is_stale_although_the_revision_is_the_same()
    {
        string path = _temp.File("a.json", "{\"a\":1}");
        var tab = _w.OpenFile(path, null);
        Settle();
        var before = tab.Doc.Doc;
        var proposal = new EditProposal("test.plugin", before.Id, before.Revision, [new ByteEdit(new ByteRange(0, 7), Encoding.UTF8.GetBytes("{}"))], "Format");
        File.WriteAllText(path, "{\"a\":1,\"b\":2}");
        var reload = _w.ReloadAsync(tab);
        await Until(() => reload.IsCompleted, "the reload");
        Assert.NotEqual(before.Id, tab.Doc.Doc.Id);
        Assert.Equal(proposal.Revision, tab.Doc.Doc.Revision);

        using var withdraw = new CancellationTokenSource(TimeSpan.FromSeconds(5)); // an open review would wait for the user
        var decision = await Pump(_w.ReviewPluginProposalAsync(proposal, tab, "p1", withdraw.Token));

        Assert.Equal(ProposalOutcome.Stale, decision.Outcome);
    }

    [AvaloniaFact]
    public void Diagnostics_are_underlined_in_every_view_of_a_split_editor()
    {
        var left = _w.OpenFile(_temp.File("a.txt", "alpha beta\n"), null);
        Settle();
        var right = Assert.IsType<DocTab>(_w.SplitView());
        Settle();

        _app.Plugins.PublishOwnDiagnostics(right, "check", right.Doc.Doc.Revision, [new Diagnostic(DiagnosticSeverity.Error, "wrong", null, new ByteRange(6, 10))]);
        Settle();

        Assert.All([left, right], view => Assert.Equal((6, 10), view.Surface!.Diagnostics.Select(d => (d.Start, d.End)).Single()));
    }

    [AvaloniaFact]
    public async Task The_share_command_takes_back_a_markdown_file_that_is_shown_as_a_page()
    {
        _app.Plugins.Mcp.Enable();
        try
        {
            var od = _w.OpenFile(_temp.File("notes.md", "# Title\n\nprivate text\n"), null).Doc;
            Settle();
            Assert.True(_w.SetViewMode(od, ViewMode.Text));
            Settle();
            await ShareCommandAsync();
            Assert.True(_app.Plugins.Mcp.IsSharedDocument(od.Doc.Id));

            Assert.True(_w.SetViewMode(od, ViewMode.Read));
            Settle();
            await ShareCommandAsync();

            Assert.False(_app.Plugins.Mcp.IsSharedDocument(od.Doc.Id));
            Assert.Equal(Loc.Get(K.McpShareOff, ("name", _w.Active!.Title)), _w.StatusMessageText);
            Assert.StartsWith("refused", await ReadAsync(od.Doc.Id, od.Doc.Revision));
        }
        finally { await _app.Plugins.Mcp.DisableAsync(); }
    }

    [AvaloniaFact]
    public async Task Showing_the_bytes_of_an_assembly_ends_the_share_of_its_source()
    {
        var tab = _w.OpenFile(typeof(SortedSet<int>).Assembly.Location, null);
        await Until(() => _w.AssemblyWork.IsCompleted, "the C#");
        Settle();
        var od = tab.Doc;
        var source = od.Doc;
        long revision = source.Revision;
        _app.Plugins.Mcp.Share(_w, _w.Active!, revealSecrets: false);
        Assert.True(_app.Plugins.Mcp.IsSharedDocument(source.Id));

        Assert.True(_w.SetViewMode(od, ViewMode.Hex));
        Settle();
        Assert.NotSame(source, od.Doc);
        Assert.False(_app.Plugins.Mcp.IsSharedDocument(source.Id)); // the tab no longer shows it, so nothing in the window could take it back

        Assert.True(await Pump(_w.CloseTabAsync(_w.Active!)));
        Settle();
        Assert.False(_app.Plugins.Documents.IsExposed(source.Id));
        Assert.StartsWith("refused", await ReadAsync(source.Id, revision));
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Closing_a_window_ends_the_shares_of_its_tabs(bool paged)
    {
        if (paged) _app.Workbench.Set("files.largeFileThreshold", System.Text.Json.Nodes.JsonValue.Create(1));
        var second = _app.CreateWindow(null);
        var tab = second.OpenFile(_temp.File("log.txt", string.Concat(Enumerable.Repeat("a line with a needle\n", paged ? 150_000 : 3))), null);
        _w.OpenFile(_temp.File("small.txt", "needle in the first window\n"), null);
        Settle();
        Assert.Equal(paged, tab.Paged is not null);
        _app.Plugins.Mcp.Share(second, tab, revealSecrets: false);
        var document = tab.Doc.Doc;

        second.Close();
        Settle();

        Assert.False(_app.Plugins.Mcp.IsSharedDocument(document.Id));
        Assert.False(_app.Plugins.Documents.IsExposed(document.Id));
        Assert.StartsWith("refused", await ReadAsync(document.Id, 0));
    }

    [AvaloniaFact]
    public async Task The_outline_an_assistant_asked_for_does_not_keep_the_document_visible_after_the_share()
    {
        var tab = _w.OpenFile(_temp.File("a.cs", "class Alpha\n{\n    void Beta() { }\n}\n"), null);
        Settle();
        _app.Plugins.Mcp.Share(_w, tab, revealSecrets: false);
        var id = tab.Doc.Doc.Id;
        await OutlineAsync(id);
        Assert.True(_app.Plugins.Documents.HasSymbols(id));

        Assert.True(_app.Plugins.Mcp.Unshare(id));

        Assert.False(_app.Plugins.Documents.IsExposed(id));
    }

    [AvaloniaFact]
    public async Task An_outline_the_user_opened_stays_after_the_share()
    {
        var tab = _w.OpenFile(_temp.File("a.cs", "class Alpha\n{\n    void Beta() { }\n}\n"), null);
        Settle();
        Assert.True(await Pump(_app.Plugins.IndexSymbolsAsync(_w, tab, reveal: true)));
        var id = tab.Doc.Doc.Id;
        _app.Plugins.Mcp.Share(_w, tab, revealSecrets: false);
        await OutlineAsync(id);

        Assert.True(_app.Plugins.Mcp.Unshare(id));

        Assert.True(_app.Plugins.Documents.HasSymbols(id));
    }

    [AvaloniaFact]
    public async Task The_assistant_sees_the_view_used_last_while_another_tab_is_in_front()
    {
        var left = _w.OpenFile(_temp.File("a.txt", "alpha beta gamma\n"), null);
        Settle();
        var right = _w.SplitView()!;
        Settle();
        left.Editor!.Select(0, 5);
        _w.SelectTab(right);
        right.Editor!.Select(6, 4);
        _app.Plugins.Mcp.Share(_w, right, revealSecrets: false);
        _w.OpenFile(_temp.File("b.txt", "other\n"), null); // in the group of the right view
        Settle();
        Assert.NotSame(left.Doc, _w.Active!.Doc);

        using var request = JsonDocument.Parse($"{{\"document\":\"{left.Doc.Doc.Id}\"}}");
        using var answer = JsonDocument.Parse((await Pump(_app.Plugins.Documents.HandleAsync(McpServer.ClientId, DocumentMethods.Selections, request.RootElement, default).AsTask()))!);
        var selection = Assert.Single(answer.RootElement.GetProperty("selections").EnumerateArray());

        Assert.Equal((6, 10), (selection.GetProperty("anchor").GetInt32(), selection.GetProperty("caret").GetInt32()));
    }

    [AvaloniaTheory]
    [InlineData(0, 16)]
    [InlineData(9, 7)]
    public async Task A_shared_selection_of_a_secrets_file_keeps_the_value_hidden(int start, int length)
    {
        _app.Plugins.Mcp.Enable();
        try
        {
            var tab = _w.OpenFile(_temp.File(".env", "PASSWORD=hunter2\nOTHER=1\n"), null);
            Settle();
            _w.SelectTab(tab);
            tab.Editor!.Select(start, length);
            Settle();
            for (int i = 0; i < 50; i++) _dialogs.Answers.Enqueue(0); // "Keep hidden"
            _w.ShareSelectionWithMcp();
            await Until(() => _w.McpTask.IsCompleted, "the share");
            await _w.McpTask;
            Settle();
            var excerpt = _w.Documents.Single(d => d.Doc.IsVirtual).Doc;
            using var request = JsonDocument.Parse($"{{\"document\":\"{excerpt.Id}\",\"revision\":{excerpt.Revision},\"start\":0,\"end\":{excerpt.ByteLength}}}");
            string answer = Encoding.UTF8.GetString((await Pump(_app.Plugins.Documents.HandleAsync(McpServer.ClientId, DocumentMethods.ReadText, request.RootElement, default).AsTask()))!);
            Assert.DoesNotContain("hunter2", answer);
        }
        finally { await _app.Plugins.Mcp.DisableAsync(); }
    }

    [AvaloniaFact]
    public async Task The_outline_of_a_shared_file_works_while_the_tab_shows_bytes()
    {
        var tab = _w.OpenFile(_temp.File("a.cs", "class Alpha\n{\n    void Beta() { }\n}\n"), null);
        Settle();
        _app.Plugins.Mcp.Share(_w, tab, revealSecrets: false);
        var id = tab.Doc.Doc.Id;
        Assert.True(_w.SetViewMode(tab.Doc, ViewMode.Hex));
        Settle();
        Assert.Equal(id, _w.Active!.Doc.Doc.Id);
        await OutlineAsync(id);
        Assert.True(_app.Plugins.Documents.HasSymbols(id));
    }

    [AvaloniaTheory]
    [InlineData(".env", "PASSWORD=hunter2\n")]
    [InlineData(".env.json", "{ \"password\": \"hunter2\" }\n")]
    [InlineData(".env.yaml", "password: hunter2\n")]
    public async Task An_assistant_that_was_refused_the_values_does_not_read_them(string name, string content)
    {
        for (int i = 0; i < 500; i++) _dialogs.Answers.Enqueue(1); // Cancel for the plugins that ask in the background
        var tab = _w.OpenFile(_temp.File(name, content), null);
        Settle();
        _app.Plugins.Mcp.Share(_w, tab, revealSecrets: false); // what "Keep hidden" does
        using var request = JsonDocument.Parse($"{{\"document\":\"{tab.Doc.Doc.Id}\",\"revision\":{tab.Doc.Doc.Revision},\"start\":0,\"end\":{tab.Doc.Doc.ByteLength}}}");
        var read = _app.Plugins.Documents.HandleAsync(McpServer.ClientId, DocumentMethods.ReadText, request.RootElement, default).AsTask();
        await Until(() => read.IsCompleted, "the read");
        string answer = Encoding.UTF8.GetString((await read)!);
        Assert.DoesNotContain("hunter2", answer);
    }
}
