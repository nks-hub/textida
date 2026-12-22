using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Text;

namespace NksHub.Textida.App.Shell;

internal sealed partial class MainWindow
{
    private void BindAgentConnections()
    {
        var panel = _agentPanel;
        panel.Server.Click += (_, _) => ToggleMcpServer();
        panel.OpenBridge.Click += (_, _) => ToggleIdeBridge();
        panel.ShareMcp.Click += (_, _) => ShareTabWithMcp();
        panel.Excerpt.Click += (_, _) => ShareSelectionWithMcp();
        panel.Mention.Click += (_, _) => SendIdeMention();
        panel.Disconnect.Click += (_, _) => DisconnectIdeAgent();
        panel.Tools.Click += (_, _) => ShowMcpTools();
        panel.Clients.Click += (_, _) => ShowMcpClients();
        panel.CopyPath.Click += async (_, _) => await CopyAgentTextAsync(McpService.BridgeProgram, K.PanelCopied);
    }

    private async Task CopyAgentTextAsync(string text, string confirmation)
    {
        try
        {
            if (Clipboard is { } clipboard)
            {
                await clipboard.SetTextAsync(text);
                SetStatusMessage(Loc.Get(confirmation));
                return;
            }
        }
        catch (Exception e) when (e is ExternalException or InvalidOperationException or IOException or TimeoutException)
        {
            // A different program may hold the clipboard.
        }
        SetStatusMessage(Loc.Get(K.PanelCopyError));
    }

    private void RefreshAgentConnections()
    {
        var panel = _agentPanel;
        if (panel.Page == AgentPage.Chat) return;

        var mcp = _app.Plugins.Mcp;
        bool bridgePage = panel.Page == AgentPage.Bridge;
        var bridge = mcp.IdeOf(this);
        var agents = bridge?.ReadyAgents;
        bool connected = agents is { Count: > 0 };
        bool canShare = Active is { Custom: null } tab && !tab.Doc.IsResults;
        bool shared = Active is { } current && mcp.IsShared(current);

        panel.ShowConnectionActions(mcp.Enabled, bridge is not null);
        panel.Server.IsVisible = !bridgePage || !mcp.Enabled;
        panel.OpenBridge.IsVisible = bridgePage && mcp.Enabled;
        panel.Disconnect.IsVisible = bridgePage && bridge?.ConnectionCount > 0;
        panel.Clients.IsVisible = panel.Tools.IsVisible = !bridgePage;
        panel.CopyPath.IsVisible = !bridgePage && mcp.Enabled;
        panel.CurrentFile.IsVisible = panel.ShareMcp.IsVisible = mcp.Enabled;
        panel.ShareMcp.IsEnabled = canShare;
        panel.Excerpt.IsVisible = !bridgePage && mcp.Enabled;
        panel.Mention.IsVisible = bridgePage && connected;
        bool hasPath = Active is { Custom: null } source && source.Doc.Doc.FilePath is not null;
        panel.Mention.IsEnabled = connected && shared && hasPath;
        ToolTip.SetTip(panel.Mention, hasPath ? null : Loc.Get(K.PanelNeedPath));
        panel.CurrentFile.Text = TabContext(shared, canShare);
        if (bridgePage && connected && !hasPath) panel.CurrentFile.Text += " · " + Loc.Get(K.PanelNeedPath);
        ToolTip.SetTip(panel.CurrentFile, panel.CurrentFile.Text);
        AgentPanelView.Caption(panel.ShareMcp, Loc.Get(shared ? K.PanelUnshare : K.PanelShare));
        AgentPanelView.Caption(panel.Server, Loc.Get(mcp.Enabled ? K.PanelServerOff : K.PanelServerOn));
        AgentPanelView.Caption(panel.OpenBridge, Loc.Get(bridge is null ? K.IdeOnConfirm : K.PanelBridgeOff));

        if (!bridgePage)
        {
            panel.Connection.Text = mcp.Enabled
                ? Loc.Get(K.PanelServerRunning, ("count", mcp.Server.ConnectionCount))
                : Loc.Get(K.PanelServerStopped);
            panel.Guidance.Text = !mcp.Enabled ? Loc.Get(K.PanelMcpHint)
                : mcp.Server.ConnectionCount == 0 ? Loc.Get(K.PanelMcpProgram, ("program", McpService.BridgeProgram))
                : Loc.Get(shared ? K.PanelSharedHint : K.PanelMcpActive);
        }
        else
        {
            panel.Connection.Text = bridge is null ? Loc.Get(K.PanelBridgeStopped)
                : !connected && bridge.ConnectionCount > 0 ? Loc.Get(K.PanelConnecting)
                : connected ? Loc.Get(K.IdeStatusConnected, ("agent", string.Join(", ", agents!.Select(IdeAgentName))))
                : Loc.Get(K.PanelWaiting, ("port", bridge.Port));
            panel.Guidance.Text = Loc.Get(!mcp.Enabled ? K.PanelBridgeNeedsMcp
                : bridge is null ? K.PanelBridgeHint : connected ? K.PanelConnected : K.PanelConnect);
        }
        if (mcp.Enabled && Active?.Doc.IsResults == true && ResultsView?.ApplyButton.IsVisible == true)
        {
            panel.Guidance.Text = Loc.Get(K.PanelReview);
            panel.CurrentFile.IsVisible = panel.ShareMcp.IsVisible = panel.Excerpt.IsVisible = panel.Mention.IsVisible = false;
        }
    }
}
