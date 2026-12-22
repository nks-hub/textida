using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using NksHub.Textida.Acp;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Text;
using NksHub.Textida.Core.Tools;
using NksHub.Textida.PluginHost.Ui;
using NksHub.Textida.Workbench.Commands;

namespace NksHub.Textida.App.Shell;

internal sealed partial class MainWindow
{
    private readonly AgentPanelView _agentPanel = new();
    private bool _agentFollowing;
    private int _agentDirty;
    private bool _choosingAgent;

    /// <summary>The last start, send or stop the user began; tests wait for it.</summary>
    internal Task AgentTask { get; private set; } = Task.CompletedTask;

    /// <summary>The agents Start Agent offers; tests replace it to start the stand-in agent through the command.</summary>
    internal IReadOnlyList<AcpAdapter> AgentAdapters { get; set; } = AcpAdapters.All;

    internal string AgentBoundaryNowText => _agentPanel.BoundaryNow.Text ?? "";
    public bool AgentPanelOpen => _agentPanel.IsVisible;
    internal string AgentPanelText => _agentPanel.Transcript.Text ?? "";
    internal string AgentPanelStatus => _agentPanel.Status.Text ?? "";
    internal AgentPanelView AgentPanelControl => _agentPanel;
    internal TextBlock AgentStatusControl => _agentPanel.Status;
    internal TextBox AgentTranscriptBox => _agentPanel.Transcript;
    internal IReadOnlyList<Button> AgentButtons => [_agentPanel.Submit, _agentPanel.Cancel, _agentPanel.Stop, _agentPanel.Close];
    internal TextBox AgentInputBox => _agentPanel.Input;
    internal Button AgentSendButton => _agentPanel.Submit;
    internal Button AgentCancelButton => _agentPanel.Cancel;

    private Control BuildAgentPanel()
    {
        var panel = _agentPanel;
        panel.Chat.Click += (_, _) => SelectAgentPage(AgentPage.Chat);
        panel.Mcp.Click += (_, _) => SelectAgentPage(AgentPage.Mcp);
        panel.Bridge.Click += (_, _) => SelectAgentPage(AgentPage.Bridge);
        panel.Start.Click += (_, _) => BeginAgentSetup();
        panel.Submit.Click += (_, _) => SendAgentMessage();
        panel.Cancel.Click += (_, _) => CancelAgentTurn();
        panel.Stop.Click += (_, _) => StopAgent();
        panel.Close.Click += (_, _) => ToggleAgentPanel(false);
        panel.Share.Click += (_, _) => ShareTabWithAgent();
        panel.Ask.Click += (_, _) => AskAgentAboutSelection();
        panel.Permissions.Click += (_, _) => RefreshAgent();
        panel.Input.TextChanged += (_, _) => RefreshAgentSubmit();
        BindAgentConnections();
        panel.AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.None && e.Source == panel.Input)
            {
                if (panel.Start.IsVisible) BeginAgentSetup();
                else SendAgentMessage();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                if (panel.Page == AgentPage.Chat && panel.Permissions.IsChecked == true)
                {
                    panel.Permissions.IsChecked = false;
                    RefreshAgent();
                    panel.Input.Focus();
                }
                else ToggleAgentPanel(false);
                e.Handled = true;
            }
        }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        return panel;
    }

    private void ApplyAgentTexts()
    {
        _agentPanel.Localize();
        if (AgentPanelOpen) RefreshAgent();
    }

    private void SelectAgentPage(AgentPage page)
    {
        _agentPanel.Select(page);
        RefreshAgent();
    }

    private void BeginAgentSetup()
    {
        if (_choosingAgent || _app.Plugins.Acp.IsRunning) return;
        if (AgentFolder() is null) AgentTask = OpenFolderWithDialogAsync();
        else StartAgent();
    }

    /// <summary>The window is closing: the panel stops following the service, and an agent that was started here, with this window as its place for questions, is stopped.</summary>
    private void ReleaseAgent()
    {
        FollowAgent(false);
        var acp = _app.Plugins.Acp;
        if (ReferenceEquals(acp.HostWindow, this) && acp.State != AgentState.None) _ = acp.StopAsync();
    }

    private void FollowAgent(bool follow)
    {
        if (follow == _agentFollowing) return;
        _agentFollowing = follow;
        if (follow)
        {
            _app.Plugins.Acp.Changed += OnAgentChanged;
            _app.Plugins.Mcp.StateChanged += OnAgentChanged;
            _app.Plugins.Mcp.Server.ConnectionsChanged += OnAgentChanged;
        }
        else
        {
            _app.Plugins.Acp.Changed -= OnAgentChanged;
            _app.Plugins.Mcp.StateChanged -= OnAgentChanged;
            _app.Plugins.Mcp.Server.ConnectionsChanged -= OnAgentChanged;
        }
    }

    private void OnAgentChanged()
    {
        if (Interlocked.Exchange(ref _agentDirty, 1) != 0) return;
        Dispatcher.UIThread.Post(RefreshAgent, DispatcherPriority.Background);
    }

    public void ToggleAgentPanel(bool? open = null)
    {
        bool show = open ?? !AgentPanelOpen;
        if (show == AgentPanelOpen)
        {
            if (show) SelectAgentPage(AgentPage.Chat);
            return;
        }
        _agentPanel.IsVisible = show;
        FollowAgent(show);
        if (show)
        {
            SelectAgentPage(open is null ? _agentPanel.Page : AgentPage.Chat);
            Dispatcher.UIThread.Post(() => { if (AgentPanelOpen) _agentPanel.FocusPage(); }, DispatcherPriority.Input);
        }
        else if (Active is { } tab) FocusView(tab);
    }

    private void RefreshAgent()
    {
        Interlocked.Exchange(ref _agentDirty, 0);
        if (!AgentPanelOpen) return;
        RefreshAgentConnections();
        var acp = _app.Plugins.Acp;
        var sb = new StringBuilder();
        foreach (var line in acp.Lines())
        {
            if (sb.Length != 0) sb.Append('\n');
            sb.Append(line.Role switch
            {
                AgentRole.You => Loc.Get(K.AgentLineYou, ("text", line.Text)),
                AgentRole.Agent => Loc.Get(K.AgentLineAgent, ("agent", acp.AgentName), ("text", line.Text)),
                AgentRole.Tool => Loc.Get(line.Outside ? K.AgentLineToolOutside : K.AgentLineTool, ("title", line.Text), ("status", ToolStatusText(line.Status))),
                AgentRole.Note => Loc.Get(K.AgentLineNote, ("text", line.Text)),
                _ => Loc.Get(K.AgentLineProblem, ("text", line.Text)),
            });
        }
        var panel = _agentPanel;
        var transcript = sb.ToString();
        if (panel.Transcript.Text != transcript)
        {
            panel.Transcript.Text = transcript;
            panel.Transcript.CaretIndex = transcript.Length;
        }
        panel.Status.Text = acp.State switch
        {
            AgentState.Starting => Loc.Get(K.AgentStatusStarting, ("agent", acp.AgentName)),
            AgentState.Ready => Loc.Get(K.AgentStatusReady, ("agent", acp.AgentName)),
            AgentState.Working => Loc.Get(K.AgentStatusWorking, ("agent", acp.AgentName)),
            AgentState.Stopping => Loc.Get(K.PanelStopping),
            AgentState.Ended => Loc.Get(K.AgentStatusEnded, ("agent", acp.AgentName)),
            _ => Loc.Get(K.AgentStatusNone),
        };
        ToolTip.SetTip(panel.Status, panel.Status.Text);
        panel.BoundaryNow.Text = BoundaryText(acp);
        panel.ShowConversation(acp.IsRunning, transcript.Length != 0);
        panel.Cancel.IsEnabled = acp.State == AgentState.Working && acp.TurnRunning;
        panel.Stop.IsEnabled = acp.IsRunning && acp.State != AgentState.Stopping;
        RefreshAgentContext();
        RefreshAgentSubmit();
    }

    private void RefreshAgentSubmit()
    {
        _agentPanel.Submit.IsEnabled = _app.Plugins.Acp.State == AgentState.Ready &&
            !string.IsNullOrWhiteSpace(_agentPanel.Input.Text);
    }

    private void RefreshAgentSelection()
    {
        var panel = _agentPanel;
        bool selected = Active is { Custom: null, OverlayShown: false, Surface.SelectionLength: > 0 } tab && !tab.Doc.IsResults;
        if (panel.Page == AgentPage.Mcp)
        {
            panel.Excerpt.IsEnabled = selected;
            ToolTip.SetTip(panel.Excerpt, selected ? null : Loc.Get(K.McpShareSelectionEmpty));
        }
        panel.Ask.IsEnabled = selected && _app.Plugins.Acp.State == AgentState.Ready &&
            Active is { Doc.Doc.FilePath: not null, Hex: null, Paged: null, Surface: { IsMulti: false, IsBlockSelection: false } };
        ToolTip.SetTip(panel.Ask, selected ? null : Loc.Get(K.AgentAskNoSelection));
        panel.FitConversation();
    }

    private void RefreshAgentContext()
    {
        if (!AgentPanelOpen) return;
        var acp = _app.Plugins.Acp;
        var panel = _agentPanel;
        var folder = AgentFolder();
        var tab = Active;
        bool canShare = tab is { Custom: null } && !tab.Doc.IsResults && tab.Doc.Doc.FilePath is not null;
        bool shared = tab is not null && acp.IsShared(tab);
        panel.Share.IsVisible = !acp.HostsPlugin;
        panel.Share.IsEnabled = canShare && acp.State is AgentState.Ready or AgentState.Working;
        RefreshAgentSelection();
        AgentPanelView.Caption(panel.Share, Loc.Get(shared ? K.PanelUnshare : K.PanelShare));
        panel.Input.PlaceholderText = Loc.Get(acp.IsRunning ? K.AgentInputWatermark : K.PanelDraft);
        panel.Hint.Text = Loc.Get(folder is null ? K.PanelNeedFolder : K.AgentEmpty);
        AgentPanelView.Caption(panel.Start, Loc.Get(folder is null ? K.PanelFolder : K.PanelChoose));
        panel.Start.IsEnabled = !_choosingAgent;
        panel.Context.IsVisible = acp.IsRunning ? !acp.HostsPlugin && tab is not null : folder is not null;
        string? folderName = folder is null ? null : Path.GetFileName(Path.TrimEndingDirectorySeparator(folder));
        panel.Context.Text = acp.IsRunning ? TabContext(shared, canShare)
            : string.IsNullOrEmpty(folderName) ? folder : folderName;
        ToolTip.SetTip(panel.Context, acp.IsRunning ? panel.Context.Text : folder);
    }

    private string TabContext(bool shared, bool available) =>
        available && Active is { } tab
            ? Loc.Get(shared ? K.PanelShared : K.PanelPrivate, ("file", tab.Title))
            : Loc.Get(K.PanelUnavailable);

    /// <summary>What the editor vouches for in this session, counted by the editor, and what the agent reported doing outside it. Empty when no agent of the table runs.</summary>
    private static string BoundaryText(AcpService acp)
    {
        if (acp.State == AgentState.None || acp.HostsPlugin) return "";
        var lines = new List<string>();
        if (acp.Adapter is { } adapter) lines.Add(Loc.Get(K.AgentBoundaryMode, ("agent", adapter.Name), ("reach", ReachText(adapter.OwnToolsReach))));
        var b = acp.Boundary();
        lines.Add(Loc.Get(K.AgentBoundaryCounts, ("reads", b.Reads), ("proposals", b.Proposals), ("applied", b.Applied), ("commands", b.Commands), ("other", b.OtherOutside)));
        return string.Join('\n', lines);
    }

    private static string ReachText(AcpReach reach)
    {
        var parts = new List<string>();
        if (reach.HasFlag(AcpReach.Files)) parts.Add(Loc.Get(K.AgentReachFiles));
        if (reach.HasFlag(AcpReach.Programs)) parts.Add(Loc.Get(K.AgentReachPrograms));
        if (reach.HasFlag(AcpReach.Network)) parts.Add(Loc.Get(K.AgentReachNetwork));
        return string.Join(", ", parts);
    }

    private static string ToolStatusText(string? status) => status switch
    {
        "pending" => Loc.Get(K.AgentToolPending),
        "in_progress" => Loc.Get(K.AgentToolInProgress),
        "completed" => Loc.Get(K.AgentToolCompleted),
        "failed" => Loc.Get(K.AgentToolFailed),
        "cancelled" => Loc.Get(K.AgentToolCancelled),
        _ => status ?? "",
    };

    // ---- commands ----

    internal CommandOutcome ToggleAgentPanelCommand()
    {
        ToggleAgentPanel();
        return CommandOutcome.Handled;
    }

    internal CommandOutcome StartAgent()
    {
        if (!_choosingAgent) AgentTask = ChooseAgentAsync();
        return CommandOutcome.Handled;
    }

    /// <summary>The folder the agent works in: the folder opened in the file panel, else the folder of the active file.</summary>
    private string? AgentFolder() => FileRootFolder ?? (Active?.Path is { } file ? Path.GetDirectoryName(file) : null);

    private async Task ChooseAgentAsync()
    {
        _choosingAgent = true;
        try
        {
            RefreshAgentContext();
            await StartAgentAsync();
        }
        finally
        {
            _choosingAgent = false;
            if (AgentPanelOpen)
            {
                RefreshAgent();
                if (_agentPanel.Page == AgentPage.Chat) _agentPanel.Input.Focus();
            }
        }
    }

    private async Task StartAgentAsync()
    {
        var acp = _app.Plugins.Acp;
        if (acp.IsRunning)
        {
            SetStatusMessage(Loc.Get(K.AgentStartRunning));
            ToggleAgentPanel(true);
            return;
        }
        var folder = AgentFolder();
        if (folder is null)
        {
            ToggleAgentPanel(true);
            SetStatusMessage(Loc.Get(K.AgentStartNoFolder));
            return;
        }
        var adapters = AgentAdapters;
        var choices = adapters.Select(a => (Adapter: a, Found: AcpLaunch.Find(a.Command).Path is not null))
            .OrderByDescending(x => x.Found).ToList();
        var items = choices.Select(x => new PickItem(x.Adapter.Id, x.Adapter.Name,
            x.Adapter.CommandLine + " · " + AgentInstallState(x.Adapter, x.Found))).ToList();
        var prompt = choices.Any(x => x.Found) ? K.AgentStartWatermark : K.PanelNoAdapter;
        var chosen = await PluginPickAsync(new QuickPickRequest(Loc.Get(K.AgentTitle), Loc.Get(prompt), items), CancellationToken.None);
        if (chosen is null || adapters.FirstOrDefault(a => a.Id == chosen) is not { } adapter) return;

        var (program, _) = AcpLaunch.Find(adapter.Command);
        if (program is null)
        {
            var buttonsMissing = new[] { new DialogButton(Loc.Get(K.DialogOk), IsDefault: true, IsCancel: true), new DialogButton(Loc.Get(K.PanelCopyGuide)) };
            var result = await _app.Dialogs.ChooseAsync(this, new ChoiceRequest(Loc.Get(K.AgentStartTitle, ("agent", adapter.Name)),
                Loc.Get(K.AgentStartMissing, ("agent", adapter.Name), ("command", adapter.Command), ("repository", adapter.Repository)), buttonsMissing));
            if (result == 1) await CopyAgentTextAsync(adapter.Repository, K.PanelGuideCopied);
            return;
        }
        var launch = new AcpLaunch(program, adapter.Args, folder);
        var buttons = new[] { new DialogButton(Loc.Get(K.AgentStartConfirm)), new DialogButton(Loc.Get(K.DialogCancel), IsDefault: true, IsCancel: true) };
        var details = new[] { Loc.Get(K.AgentStartReads), Loc.Get(K.AgentStartWrites), Loc.Get(K.AgentStartOwn, ("agent", adapter.Name), ("reach", ReachText(adapter.OwnToolsReach))), Loc.Get(K.AgentStartMode, ("agent", adapter.Name)) };
        var command = new ToolInvocation(adapter.Id, program, adapter.Args, folder, null, "").CommandLine;
        int answer = await _app.Dialogs.ChooseAsync(this, new ChoiceRequest(Loc.Get(K.AgentStartTitle, ("agent", adapter.Name)), Loc.Get(K.AgentStartMessage, ("command", command), ("folder", folder)), buttons, details));
        if (answer != 0 || acp.IsRunning) return;

        ToggleAgentPanel(true);
        await acp.StartAsync(this, launch, adapter.Name, adapter);
    }

    /// <summary>The picker detail: whether the program is in PATH and, if it is, that no run of the test scenarios has passed for it.</summary>
    private static string AgentInstallState(AcpAdapter adapter, bool found) =>
        !found ? Loc.Get(K.AgentStartMissingInPath)
        : Loc.Get(K.AgentStartFound) + (adapter.IsVerified ? "" : " · " + Loc.Get(K.AgentStartUnverified));

    internal CommandOutcome ShareTabWithAgent()
    {
        if (Active is not { } tab) return CommandOutcome.NotHandled;
        var acp = _app.Plugins.Acp;
        if (acp.State is not (AgentState.Ready or AgentState.Working) || acp.HostsPlugin)
        {
            SetStatusMessage(Loc.Get(K.AgentShareNeedAgent));
            return CommandOutcome.Handled;
        }
        if (acp.IsShared(tab))
        {
            acp.Unshare(tab.Doc.Doc.Id);
            SetStatusMessage(Loc.Get(K.AgentShareOff, ("name", tab.Title)));
            return CommandOutcome.Handled;
        }
        // an agent names a file by its path, so a tab without a file cannot be shared
        if (tab.Custom is not null || tab.Doc.IsResults || tab.Doc.Doc.FilePath is null)
        {
            SetStatusMessage(Loc.Get(K.AgentShareUnavailable));
            return CommandOutcome.Handled;
        }
        acp.Share(this, tab);
        SetStatusMessage(Loc.Get(K.AgentShareOn, ("name", tab.Title)));
        return CommandOutcome.Handled;
    }

    internal CommandOutcome CancelAgentTurn()
    {
        _app.Plugins.Acp.CancelTurn();
        return CommandOutcome.Handled;
    }

    internal CommandOutcome StopAgent()
    {
        AgentTask = _app.Plugins.Acp.StopAsync();
        return CommandOutcome.Handled;
    }

    internal void SendAgentMessage()
    {
        var text = (_agentPanel.Input.Text ?? "").Trim();
        if (text.Length == 0) return;
        var acp = _app.Plugins.Acp;
        if (acp.State != AgentState.Ready)
        {
            SetStatusMessage(Loc.Get(acp.State == AgentState.Working ? K.AgentBusy : K.AgentShareNeedAgent));
            return;
        }
        var send = acp.SendAsync(text);
        AgentTask = send;
        if (send.IsCompletedSuccessfully && !send.Result) return;
        _agentPanel.Permissions.IsChecked = false;
        _agentPanel.Input.Text = "";
        _agentPanel.Input.Focus();
    }
}
