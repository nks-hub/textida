using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using NksHub.Textida.App.Help;
using NksHub.Textida.App.Text;

namespace NksHub.Textida.App.Shell;

internal enum AgentPage { Chat, Mcp, Bridge }

/// <summary>One persistent draft and transcript. Changing pages never changes a connection.</summary>
internal sealed class AgentPanelView : Border
{
    internal readonly ToggleButton Chat = PageButton(), Mcp = PageButton(), Bridge = PageButton();
    internal readonly Button Close = ActionButton(), Cancel = ActionButton(), Stop = ActionButton();
    internal readonly Button Share = ActionButton(), Ask = ActionButton();
    internal readonly ToggleButton Permissions = PageButton();
    internal readonly TextBlock Status = Label(), Context = Label(), Hint = Label(wrap: true);
    internal readonly TextBlock Boundary = Label(wrap: true), BoundaryNow = Label(wrap: true);
    internal readonly TextBox Transcript = new() { IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, FontSize = 13 };
    internal readonly TextBox Input = new() { MinHeight = 32, MaxHeight = 78, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap };
    internal readonly Button Start = new() { MinHeight = 32, Margin = new Thickness(8, 0, 0, 0), Padding = new Thickness(12, 3) };
    internal readonly Button Submit = new() { MinHeight = 32, Margin = new Thickness(8, 0, 0, 0), Padding = new Thickness(12, 3) };

    internal readonly Button CopyPath = ActionButton();
    internal readonly Button Server = ActionButton(), Tools = ActionButton(), Clients = ActionButton();
    internal readonly Button OpenBridge = ActionButton(), Disconnect = ActionButton(), Mention = ActionButton();
    internal readonly Button ShareMcp = ActionButton(), Excerpt = ActionButton();
    internal readonly TextBlock Connection = Label(wrap: true), Guidance = Label(wrap: true), CurrentFile = Label();

    private readonly StackPanel _info = new() { Spacing = 6, Margin = new Thickness(14, 8) };
    private readonly ScrollViewer _connectionPage, _details, _chatScroll;
    private readonly Grid _conversation, _composer;
    private readonly WrapPanel _actions;
    internal AgentPage Page { get; private set; }

    internal AgentPanelView()
    {
        IsVisible = false;
        Classes.Add("outputpanel");
        Close.Classes.Remove("resultaction");
        Close.Classes.Add("outputaction");
        ClipToBounds = true;
        var pages = new StackPanel
        {
            Orientation = Orientation.Horizontal, Margin = new Thickness(4, 0),
            Children = { Chat, Mcp, Bridge },
        };
        Close.Content = "×";
        Close.FontSize = 17;
        Close.Margin = new Thickness(4, 0);
        Status.FontWeight = FontWeight.SemiBold;
        Status.Margin = new Thickness(10, 0);
        var heading = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), MinHeight = 34 };
        Grid.SetColumn(Status, 1);
        Grid.SetColumn(Close, 2);
        heading.Children.Add(pages);
        heading.Children.Add(Status);
        heading.Children.Add(Close);

        _actions = new WrapPanel { Margin = new Thickness(12, 3, 12, 0), Children = { Share, Ask, Permissions, Cancel, Stop } };
        Context.Classes.Add("findcount");
        Context.Margin = new Thickness(14, 2, 14, 0);
        Transcript.Classes.Add("outputtext");
        Input.Classes.Add("findinput");
        ScrollViewer.SetHorizontalScrollBarVisibility(Input, ScrollBarVisibility.Disabled);
        ScrollViewer.SetVerticalScrollBarVisibility(Input, ScrollBarVisibility.Auto);
        ScrollViewer.SetHorizontalScrollBarVisibility(Transcript, ScrollBarVisibility.Disabled);
        Submit.Classes.Add("accent");
        Start.Classes.Add("accent");
        _composer = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(12, 6, 12, 10) };
        Grid.SetColumn(Submit, 1);
        _composer.Children.Add(Input);
        _composer.Children.Add(Submit);
        Grid.SetColumn(Start, 1);
        _composer.Children.Add(Start);
        _info.Children.Add(Hint);
        _info.Children.Add(Boundary);
        _info.Children.Add(BoundaryNow);
        _details = Scrollable(_info);
        _conversation = new Grid { RowDefinitions = new RowDefinitions("Auto,Auto,*") };
        Grid.SetRow(_actions, 1);
        Grid.SetRow(Transcript, 2);
        Grid.SetRow(_details, 2);
        _conversation.Children.Add(Context);
        _conversation.Children.Add(_actions);
        _conversation.Children.Add(Transcript);
        _conversation.Children.Add(_details);

        Connection.FontWeight = FontWeight.SemiBold;
        CurrentFile.Classes.Add("findcount");
        _connectionPage = Scrollable(new StackPanel
        {
            Margin = new Thickness(14, 10), Spacing = 8,
            Children =
            {
                Connection, Guidance,
                new WrapPanel { Children = { Server, OpenBridge, Disconnect, CopyPath, Clients, Tools } },
                CurrentFile, new WrapPanel { Children = { ShareMcp, Excerpt, Mention } },
            },
        });
        // The draft stays visible while the user scrolls through messages or permissions.
        var layout = new Grid { RowDefinitions = new RowDefinitions("Auto,*,Auto") };
        _chatScroll = Scrollable(_conversation);
        _chatScroll.SizeChanged += (_, _) => FitConversation();
        _actions.SizeChanged += (_, _) => FitConversation();
        layout.SizeChanged += (_, e) =>
        {
            Input.MaxHeight = Math.Clamp(e.NewSize.Height - 135, 32, 78);
            _composer.Margin = e.NewSize.Height < 210 ? new Thickness(12, 3) : new Thickness(12, 6, 12, 10);
        };
        Grid.SetRow(_chatScroll, 1);
        Grid.SetRow(_composer, 2);
        Grid.SetRow(_connectionPage, 1);
        layout.Children.Add(heading);
        layout.Children.Add(_chatScroll);
        layout.Children.Add(_composer);
        layout.Children.Add(_connectionPage);
        Child = layout;
        AutomationProperties.SetLiveSetting(Status, AutomationLiveSetting.Polite);
        AutomationProperties.SetLiveSetting(Connection, AutomationLiveSetting.Polite);
        Select(AgentPage.Chat);
    }

    private static ScrollViewer Scrollable(Control content) =>
        new() { Content = content, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };

    private static TextBlock Label(bool wrap = false) => new()
    {
        VerticalAlignment = VerticalAlignment.Center, FontSize = 13,
        TextWrapping = wrap ? TextWrapping.Wrap : TextWrapping.NoWrap,
        TextTrimming = wrap ? TextTrimming.None : TextTrimming.CharacterEllipsis,
    };

    private static ToggleButton PageButton()
    {
        var b = new ToggleButton { Padding = new Thickness(10, 0), VerticalContentAlignment = VerticalAlignment.Center };
        b.Classes.Add("outputtab");
        return b;
    }

    private static Button ActionButton()
    {
        var b = new Button
        {
            Margin = new Thickness(0, 2, 5, 2), MinHeight = 28, Padding = new Thickness(9, 3),
            FontSize = 12, VerticalContentAlignment = VerticalAlignment.Center,
        };
        b.Classes.Add("resultaction");
        return b;
    }

    internal void Select(AgentPage page)
    {
        if (Page != page) _connectionPage.Offset = default;
        Page = page;
        Chat.IsChecked = _composer.IsVisible = _chatScroll.IsVisible = page == AgentPage.Chat;
        Mcp.IsChecked = page == AgentPage.Mcp;
        Bridge.IsChecked = page == AgentPage.Bridge;
        Status.IsVisible = page == AgentPage.Chat;
        _connectionPage.IsVisible = page != AgentPage.Chat;
        HelpContext.Set(this, page switch { AgentPage.Chat => "tools.agent", AgentPage.Mcp => "tools.mcp", _ => "tools.ide" });
    }

    internal bool FocusPage() => Page switch
    {
        AgentPage.Chat => Input.Focus(),
        AgentPage.Bridge => Bridge.Focus(),
        _ => Mcp.Focus(),
    };

    internal static void Caption(Button button, string text)
    {
        button.Content = text;
        AutomationProperties.SetName(button, text);
    }

    internal void ShowConnectionActions(bool serverOn, bool bridgeOn)
    {
        static void Primary(Button button, bool primary)
        {
            button.Classes.Set("resultaction", !primary);
            button.Classes.Set("accent", primary);
        }
        Height = serverOn ? 248 : 176;
        Primary(Server, !serverOn);
        Primary(OpenBridge, !bridgeOn);
    }

    internal void FitConversation()
    {
        bool compact = _chatScroll.Bounds.Height is > 0 and < 126;
        // Leave room for the reply when the terminal shares a short window.
        Transcript.Padding = new Thickness(12, compact ? 1 : 6);
        Cancel.IsVisible = !compact || Cancel.IsEnabled;
        Ask.IsVisible = Share.IsVisible && (!compact || Ask.IsEnabled);
        double minimum = _actions.IsVisible ? _actions.Bounds.Height + 53 : 48;
        _conversation.Height = Math.Max(minimum, _chatScroll.Bounds.Height);
        if (_chatScroll.Bounds.Height >= minimum) _chatScroll.Offset = default;
    }

    internal void ShowConversation(bool running, bool hasHistory)
    {
        if (Page == AgentPage.Chat) Height = running || hasHistory ? 280 : 184;
        Start.IsVisible = !running;
        Submit.IsVisible = running;
        if (_actions.IsVisible != running)
        {
            _actions.IsVisible = running;
            FitConversation();
        }
        if (!running) Permissions.IsChecked = false;
        bool details = running && Permissions.IsChecked == true;
        Hint.IsVisible = !running;
        Boundary.IsVisible = details;
        BoundaryNow.IsVisible = details && !string.IsNullOrEmpty(BoundaryNow.Text);
        _details.IsVisible = details || (!running && !hasHistory);
        Transcript.IsVisible = !_details.IsVisible;
    }

    internal void Localize()
    {
        Caption(Submit, Loc.Get(K.AgentSend));
        Caption(Chat, Loc.Get(K.PanelChat));
        Caption(Mcp, Loc.Get(K.PanelMcp));
        Caption(Bridge, Loc.Get(K.PanelBridge));
        Caption(Ask, Loc.Get(K.PanelAsk));
        Caption(Permissions, Loc.Get(K.PanelPermissions));
        Caption(Cancel, Loc.Get(K.AgentCancel));
        Caption(Stop, Loc.Get(K.AgentStop));
        Caption(CopyPath, Loc.Get(K.PanelCopyPath));
        Caption(Clients, Loc.Get(K.McpClientsTitle));
        Caption(Tools, Loc.Get(K.McpToolsTitle));
        Caption(Disconnect, Loc.Get(K.PanelDisconnect));
        Caption(Mention, Loc.Get(K.PanelMention));
        Caption(Excerpt, Loc.Get(K.PanelExcerpt));
        Boundary.Text = Loc.Get(K.AgentBoundary);
        AutomationProperties.SetName(this, Loc.Get(K.A11yAgentPanel));
        AutomationProperties.SetName(Transcript, Loc.Get(K.A11yAgentTranscript));
        AutomationProperties.SetName(Status, Loc.Get(K.A11yAgentStatus));
        AutomationProperties.SetName(Input, Loc.Get(K.A11yAgentInput));
        AutomationProperties.SetName(Close, Loc.Get(K.AgentClose));
        ToolTip.SetTip(Close, Loc.Get(K.AgentClose));
        ToolTip.SetTip(Permissions, Boundary.Text);
        ToolTip.SetTip(Bridge, Loc.Get(K.PanelBridgeHint));
        ToolTip.SetTip(Mcp, Loc.Get(K.PanelMcpHint));
    }
}
