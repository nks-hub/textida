using Avalonia.Automation;
using Avalonia.Controls;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Text;
using NksHub.Textida.AvaloniaEditAdapter;
using NksHub.Textida.Core.Documents;
using NksHub.Textida.Core.Secrets;
using NksHub.Textida.PluginHost.Mcp;
using NksHub.Textida.PluginHost.Ui;
using NksHub.Textida.Workbench.Commands;

namespace NksHub.Textida.App.Shell;

/// <summary>
/// Tools, MCP Server / Share This Tab with MCP / Share Selection with MCP / MCP Tools: the editor as an MCP server for the assistant of the user. The server is off until the user has read
/// what the assistant gets and switched it on; it sees only the tabs shared one by one, or the text of a selection as a read-only excerpt, and the values of a secrets file only when
/// the user allows them for that tab (<see cref="McpService"/>).
/// </summary>
internal sealed partial class MainWindow
{
    /// <summary>The last server switch, share or tool choice the user started; tests wait for it.</summary>
    internal Task McpTask { get; private set; } = Task.CompletedTask;

    internal CommandOutcome ToggleMcpServer()
    {
        McpTask = ToggleMcpServerAsync();
        return CommandOutcome.Handled;
    }

    private async Task ToggleMcpServerAsync()
    {
        var mcp = _app.Plugins.Mcp;
        if (mcp.Enabled)
        {
            await mcp.DisableAsync();
            SetStatusMessage(Loc.Get(K.McpOffStatus));
            return;
        }
        var tools = mcp.Server.CurrentTools().Where(t => mcp.Server.IsEnabled(t.Name)).Select(t => "• " + McpToolLabel(t)).ToList();
        var buttons = new[] { new DialogButton(Loc.Get(K.McpOnConfirm), IsDefault: true), new DialogButton(Loc.Get(K.DialogCancel), IsCancel: true) };
        int answer = await _app.Dialogs.ChooseAsync(this, new ChoiceRequest(Loc.Get(K.McpOnTitle), Loc.Get(K.McpOnMessage, ("program", McpService.BridgeProgram)), buttons, tools));
        if (answer != 0) return;
        try { mcp.Enable(); }
        catch (IOException e)
        {
            SetStatusMessage(Loc.Get(K.McpFailed, ("reason", e.Message)));
            return;
        }
        SetStatusMessage(Loc.Get(K.McpOnStatus, ("program", McpService.BridgeProgram)));
    }

    internal CommandOutcome ToggleIdeBridge()
    {
        if (!_app.Plugins.Mcp.IdeEnabled(this))
        {
            if (!AgentPanelOpen) ToggleAgentPanel(true);
            SelectAgentPage(AgentPage.Bridge);
        }
        McpTask = ToggleIdeBridgeAsync();
        return CommandOutcome.Handled;
    }

    /// <summary>Opens the port of the /ide bridge of this window only after the user has been told what the agent gets; the same command closes it.</summary>
    private async Task ToggleIdeBridgeAsync()
    {
        var mcp = _app.Plugins.Mcp;
        if (mcp.IdeEnabled(this))
        {
            await mcp.DisableIdeAsync(this);
            SetStatusMessage(Loc.Get(K.IdeOffStatus));
            return;
        }
        if (!mcp.Enabled)
        {
            SetStatusMessage(Loc.Get(K.McpShareNeedServer));
            return;
        }
        var buttons = new[] { new DialogButton(Loc.Get(K.IdeOnConfirm), IsDefault: true), new DialogButton(Loc.Get(K.DialogCancel), IsCancel: true) };
        int answer = await _app.Dialogs.ChooseAsync(this, new ChoiceRequest(Loc.Get(K.IdeOnTitle), Loc.Get(K.IdeOnMessage, ("folder", mcp.IdeLockDirectory)), buttons));
        if (answer != 0 || !mcp.Enabled || mcp.IdeEnabled(this)) return;
        try { mcp.EnableIde(this); }
        catch (IOException e)
        {
            SetStatusMessage(Loc.Get(K.IdeFailed, ("reason", e.Message)));
            return;
        }
        SetStatusMessage(Loc.Get(K.IdeOnStatus, ("port", mcp.IdeOf(this)!.Port)));
    }

    /// <summary>Cuts the agents off the bridge of this window. The bridge stays open, so the agent can connect again with <c>/ide</c>.</summary>
    internal CommandOutcome DisconnectIdeAgent()
    {
        if (_app.Plugins.Mcp.IdeOf(this) is not { } bridge) SetStatusMessage(Loc.Get(K.IdeNotOn));
        else
        {
            var names = string.Join(", ", bridge.Agents.Select(IdeAgentName));
            SetStatusMessage(bridge.DisconnectAgents() == 0 ? Loc.Get(K.IdeNoAgent) : Loc.Get(K.IdeDisconnected, ("agent", names)));
        }
        return CommandOutcome.Handled;
    }

    /// <summary>Hands the connected agent the active tab as context (<c>at_mentioned</c>): its file, and the lines of the selection. Only a shared tab goes out.</summary>
    internal CommandOutcome SendIdeMention()
    {
        if (Active is not { } tab) return CommandOutcome.NotHandled;
        McpTask = SendIdeMentionAsync(tab);
        return CommandOutcome.Handled;
    }

    private async Task SendIdeMentionAsync(DocTab tab)
    {
        bool sent = await _app.Plugins.Mcp.MentionAsync(this, tab);
        SetStatusMessage(Loc.Get(sent ? K.IdeMentionSent : K.IdeMentionNone, ("name", tab.Title)));
    }

    /// <summary>
    /// Opens or brings forward the file the agent asked for (<c>openFile</c>) and selects the text it named. A file that is not open comes in a tab of its own that is not shared. The text is looked for
    /// in a text tab only, and never in a secrets file. Throws <see cref="IdeOpenRefusedException"/> when the file cannot be opened. Call on the UI thread.
    /// </summary>
    internal IdeOpenedFile IdeOpenFile(IdeOpenFileRequest request)
    {
        DocTab tab;
        if (request.MakeFrontmost)
        {
            try { tab = OpenFile(request.Path, null); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { throw new IdeOpenRefusedException(e.Message); }
        }
        else tab = Tabs.FirstOrDefault(t => t.Custom is null && string.Equals(t.Path, request.Path, PathComparison)) ?? throw new IdeOpenRefusedException("The file is not open in this window.");
        if (request.StartText is { Length: > 0 } && tab.Surface is { } surface && !SecretValues.IsSecretFile(tab.Doc.Doc.SecretsPath)) SelectIdeText(surface, request);
        return new IdeOpenedFile(tab.Path ?? request.Path, tab.Doc.Language.Id, tab.Doc.Doc.LineIndexState.Lines);
    }

    /// <summary>
    /// Selects from the first <c>StartText</c> through the end of the first <c>EndText</c> after it, or through <c>StartText</c> alone; to the end of that line when asked. Nothing is selected when
    /// <c>StartText</c> is not in the text. shortcut: the protocol description gives the two patterns no more exact meaning than this reading of them.
    /// </summary>
    private static void SelectIdeText(EditorSurface surface, IdeOpenFileRequest request)
    {
        var document = surface.Document;
        var text = document.Text;
        int start = text.IndexOf(request.StartText!, StringComparison.Ordinal);
        if (start < 0) return;
        int end = start + request.StartText!.Length;
        if (request.EndText is { Length: > 0 } endText && text.IndexOf(endText, end, StringComparison.Ordinal) is >= 0 and var found) end = found + endText.Length;
        if (request.SelectToEndOfLine) end = document.GetLineByOffset(end).EndOffset;
        surface.SetSelections([new Sel(start, end)]);
    }

    private static string IdeAgentName(IdeAgent agent) =>
        agent.Name is null ? Loc.Get(K.IdeAgentUnnamed) : agent.Version is null ? agent.Name : agent.Name + " " + agent.Version;

    /// <summary>The folders the lock file of this window lists: the folders of the file panel, else the folders of the files shared with the agent.</summary>
    internal IReadOnlyList<string> IdeWorkspaceFolders()
    {
        if (_fileTree is { Roots.Count: > 0 } tree) return [.. tree.Roots];
        return [.. Tabs.Where(t => t.Path is not null && _app.Plugins.Mcp.IsShared(t)).Select(t => System.IO.Path.GetDirectoryName(t.Path)!).Distinct(StringComparer.OrdinalIgnoreCase)];
    }

    private readonly Button _ideItem = StatusItem();

    internal Button IdeItem => _ideItem;

    /// <summary>The status bar item of the /ide bridge: it shows the connected agent, and a click disconnects it. Hidden while the bridge of this window is off.</summary>
    private void StartIdeItem()
    {
        _ideItem.IsVisible = false;
        _ideItem.Click += (_, _) => DisconnectIdeAgent();
        _app.Plugins.Mcp.IdeChanged += OnIdeChanged;
        _app.Plugins.Mcp.IdeIncompatible += OnIdeIncompatible;
    }

    private void ReleaseIde()
    {
        _app.Plugins.Mcp.IdeChanged -= OnIdeChanged;
        _app.Plugins.Mcp.IdeIncompatible -= OnIdeIncompatible;
        _ = _app.Plugins.Mcp.DisableIdeAsync(this);
    }

    private void OnIdeChanged(MainWindow window)
    {
        if (!ReferenceEquals(window, this)) return;
        RefreshIdeItem();
        if (AgentPanelOpen) OnAgentChanged();
    }

    private void OnIdeIncompatible(MainWindow window, string reason)
    {
        if (!ReferenceEquals(window, this)) return;
        RefreshIdeItem();
        ShowNotice("ide", Loc.Get(K.IdeIncompatible, ("reason", reason)), warning: true);
    }

    internal void RefreshIdeItem()
    {
        var bridge = _app.Plugins.Mcp.IdeOf(this);
        _ideItem.IsVisible = bridge is not null;
        if (bridge is null) return;
        var agents = bridge.ReadyAgents;
        string text = agents.Count == 0 ? Loc.Get(K.IdeStatusWaiting) : Loc.Get(K.IdeStatusConnected, ("agent", string.Join(", ", agents.Select(IdeAgentName))));
        string tip = Loc.Get(K.IdeStatusTip, ("port", bridge.Port));
        _ideItem.Content = text;
        ToolTip.SetTip(_ideItem, tip);
        AutomationProperties.SetName(_ideItem, text);
        AutomationProperties.SetHelpText(_ideItem, tip);
    }

    internal CommandOutcome ShareTabWithMcp()
    {
        if (Active is not { } tab) return CommandOutcome.NotHandled;
        McpTask = ShareTabWithMcpAsync(tab);
        return CommandOutcome.Handled;
    }

    private async Task ShareTabWithMcpAsync(DocTab tab)
    {
        var mcp = _app.Plugins.Mcp;
        if (!mcp.Enabled)
        {
            if (!AgentPanelOpen) ToggleAgentPanel(true);
            SelectAgentPage(AgentPage.Mcp);
            SetStatusMessage(Loc.Get(K.McpShareNeedServer));
            return;
        }
        if (mcp.IsShared(tab))
        {
            mcp.Unshare(tab.Doc.Doc.Id);
            SetStatusMessage(Loc.Get(K.McpShareOff, ("name", tab.Title)));
            return;
        }
        if (tab.Custom is not null || tab.Doc.IsResults)
        {
            SetStatusMessage(Loc.Get(K.McpShareUnavailable));
            return;
        }
        if (await AskRevealSecretsAsync(tab) is not { } reveal) return;
        if (!mcp.Enabled || mcp.IsShared(tab)) return; // the server was switched off, or the tab shared, while the question was open
        mcp.Share(this, tab, reveal);
        SetStatusMessage(Loc.Get(K.McpShareOn, ("name", tab.Title)));
    }

    /// <summary>Asks whether the assistant may see the real values of a secrets file; null when the user cancelled. Any other file needs no question.</summary>
    private async Task<bool?> AskRevealSecretsAsync(DocTab tab)
    {
        if (!SecretValues.IsSecretFile(tab.Doc.Doc.SecretsPath)) return false;
        var buttons = new[] { new DialogButton(Loc.Get(K.McpSecretsKeep), IsDefault: true), new DialogButton(Loc.Get(K.McpSecretsShow)), new DialogButton(Loc.Get(K.DialogCancel), IsCancel: true) };
        int answer = await _app.Dialogs.ChooseAsync(this, new ChoiceRequest(Loc.Get(K.McpSecretsTitle), Loc.Get(K.McpSecretsMessage, ("file", tab.Title)), buttons));
        return answer is 0 or 1 ? answer == 1 : null;
    }

    internal CommandOutcome ShareSelectionWithMcp()
    {
        if (Active is not { } tab) return CommandOutcome.NotHandled;
        McpTask = ShareSelectionWithMcpAsync(tab);
        return CommandOutcome.Handled;
    }

    /// <summary>
    /// Gives the assistant the selected text (the primary selection) as a read-only excerpt in a tab of its own, so the rest of the tab stays hidden from it. The excerpt is a copy:
    /// it does not follow the tab, and the assistant cannot propose changes to it. The excerpt carries the file name of its source, so the values of a secrets file stay hidden in it.
    /// </summary>
    private async Task ShareSelectionWithMcpAsync(DocTab tab)
    {
        var mcp = _app.Plugins.Mcp;
        if (!mcp.Enabled)
        {
            if (!AgentPanelOpen) ToggleAgentPanel(true);
            SelectAgentPage(AgentPage.Mcp);
            SetStatusMessage(Loc.Get(K.McpShareNeedServer));
            return;
        }
        if (tab.Custom is not null || tab.Doc.IsResults || PrimarySelectionOf(tab) is not { } first)
        {
            SetStatusMessage(Loc.Get(K.McpShareUnavailable));
            return;
        }
        if (first.IsEmpty)
        {
            SetStatusMessage(Loc.Get(K.McpShareSelectionEmpty));
            return;
        }
        if (await AskRevealSecretsAsync(tab) is not { } reveal) return;
        var selection = PrimarySelectionOf(tab) ?? first; // read again: the question may have been open for a while
        if (!mcp.Enabled || selection.IsEmpty) return;
        if (selection.Length > PluginLimits.McpMaxSelectionShareBytes)
        {
            SetStatusMessage(Loc.Get(K.McpShareSelectionTooLarge, ("limit", PluginLimits.McpMaxSelectionShareBytes)));
            return;
        }
        var source = tab.Doc.Doc;
        var name = source.SecretsPath is { } path ? System.IO.Path.GetFileName(path) : tab.Title;
        var bytes = source.ReadBytes(selection.ToRange());
        // hidden in the whole file: a part of it need not look like a variable any more
        if (!reveal && tab.IsSecretFile)
            SecretValues.MaskBytes(bytes, selection.Start, SecretValues.HiddenRanges(source.GetSnapshot(), source.BomLength, PluginLimits.SecretScanMaxBytes), source.Codec);
        var excerpt = Document.CreateVirtual(name, bytes, AvaloniaEditBackendFactory.Instance, source.Codec.WithBom(false));
        var opened = OpenVirtualDocument(excerpt, Loc.Get(K.McpSelectionTab, ("name", tab.Title)));
        mcp.Share(this, opened, reveal);
        SetStatusMessage(Loc.Get(K.McpShareSelectionOn, ("name", tab.Title), ("bytes", selection.Length)));
    }

    private static TextSelection? PrimarySelectionOf(DocTab tab) => tab.Surface?.ByteSelections()?.PrimarySelection;

    internal CommandOutcome ShowMcpTools()
    {
        McpTask = ChooseMcpToolsAsync();
        return CommandOutcome.Handled;
    }

    /// <summary>Lists the tools with their state; choosing one switches it, and the list stays until it is dismissed.</summary>
    private async Task ChooseMcpToolsAsync()
    {
        var server = _app.Plugins.Mcp.Server;
        while (true)
        {
            var items = server.CurrentTools().Select(t => new PickItem(t.Name, McpToolLabel(t), Loc.Get(server.IsEnabled(t.Name) ? K.McpToolsOn : K.McpToolsOff))).ToList();
            var chosen = await PluginPickAsync(new QuickPickRequest(Loc.Get(K.McpToolsTitle), Loc.Get(K.McpToolsWatermark), items), CancellationToken.None);
            if (chosen is null) return;
            server.SetEnabled(chosen, !server.IsEnabled(chosen));
        }
    }

    /// <summary>The task of the last question about a client or the list of clients; tests wait for it.</summary>
    internal Task McpClientTask { get; private set; } = Task.CompletedTask;

    /// <summary>A client with no decision connected: asks the user once whether it may use the editor. Until the answer it sees nothing.</summary>
    internal void AskMcpClient(string name) => McpClientTask = AskMcpClientAsync(name);

    private async Task AskMcpClientAsync(string name)
    {
        var buttons = new List<DialogButton> { new(Loc.Get(K.McpClientAllow)), new(Loc.Get(K.McpClientDeny), IsDefault: true, IsCancel: true) };
        int answer = await _app.Dialogs.ChooseAsync(this, new ChoiceRequest(Loc.Get(K.McpClientTitle), Loc.Get(K.McpClientMessage, ("name", McpClientLabel(name))), buttons));
        _app.Plugins.Mcp.ClientDecided(name, answer == 0);
    }

    internal CommandOutcome ShowMcpClients()
    {
        McpClientTask = ChooseMcpClientsAsync();
        return CommandOutcome.Handled;
    }

    /// <summary>Lists the clients with a decision and the ones connected now; choosing one gives its actions: take the permission away or give it, or forget the decision.</summary>
    private async Task ChooseMcpClientsAsync()
    {
        var mcp = _app.Plugins.Mcp;
        while (true)
        {
            var decisions = mcp.Clients.Decisions;
            var names = decisions.Keys.Concat(mcp.Server.ConnectedClients()).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
            if (names.Count == 0)
            {
                SetStatusMessage(Loc.Get(K.McpClientsNone));
                return;
            }
            var items = names.Select(n => new PickItem(n, McpClientLabel(n), Loc.Get(decisions.TryGetValue(n, out var allowed) && allowed ? K.McpClientsAllowed : K.McpClientsDenied))).ToList();
            var chosen = await PluginPickAsync(new QuickPickRequest(Loc.Get(K.McpClientsTitle), Loc.Get(K.McpClientsWatermark), items), CancellationToken.None);
            if (chosen is null) return;
            bool allowedNow = decisions.TryGetValue(chosen, out var was) && was;
            var actions = new List<PickItem> { new("toggle", Loc.Get(allowedNow ? K.McpClientsRevoke : K.McpClientsGrant), null), new("forget", Loc.Get(K.McpClientsForget), null) };
            var action = await PluginPickAsync(new QuickPickRequest(McpClientLabel(chosen), Loc.Get(K.McpClientsWatermark), actions), CancellationToken.None);
            if (action == "toggle") mcp.ClientDecided(chosen, !allowedNow);
            else if (action == "forget") mcp.ClientForgotten(chosen);
        }
    }

    /// <summary>The name of a client as the user reads it; a client that gave none is stored under a fixed name, which is shown in the language of the interface.</summary>
    internal static string McpClientLabel(string name) => name == McpServer.UnknownClient ? Loc.Get(K.McpClientUnknown) : name;

    /// <summary>The label of a built-in tool in the language of the interface; a tool of a plugin has the title its plugin gave it.</summary>
    internal static string McpToolLabel(McpToolInfo tool) => McpServer.AllTools.Any(t => t.Name == tool.Name) ? McpToolLabel(tool.Name) : tool.Title;

    internal static string McpToolLabel(string tool) => Loc.Get(tool switch
    {
        "editor_list_documents" => K.McpToolListDocuments,
        "editor_read_range" => K.McpToolReadRange,
        "editor_search" => K.McpToolSearch,
        "editor_get_selection" => K.McpToolGetSelection,
        "editor_prepare_changes" => K.McpToolPrepareChanges,
        "editor_get_change_status" => K.McpToolChangeStatus,
        "editor_outline" => K.McpToolOutline,
        "editor_find_in_files" => K.McpToolFindInFiles,
        "editor_file_facts" => K.McpToolFileFacts,
        "editor_log_query" => K.McpToolLogQuery,
        "editor_diagnostics" => K.McpToolDiagnostics,
        "editor_read_bytes" => K.McpToolReadBytes,
        "editor_search_bytes" => K.McpToolSearchBytes,
        "editor_prepare_byte_changes" => K.McpToolPrepareByteChanges,
        _ => throw new ArgumentOutOfRangeException(nameof(tool), tool, "No label for this MCP tool."),
    });
}
