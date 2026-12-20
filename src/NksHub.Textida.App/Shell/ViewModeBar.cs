using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Help;

namespace NksHub.Textida.App.Shell;

/// <summary>
/// The one switcher bar of the view modes (P3.6.11, P9.3.4): a picture file offers picture, text and hex, a Markdown file reading, editing and source. It sits beside the tabs, one toggle per
/// mode with the current one pressed, and names the current mode for a screen reader. Choosing a mode hands it to <c>choose</c>; choosing the current one changes nothing.
/// </summary>
internal sealed class ViewModeBar : Border
{
    private readonly StackPanel row = new() { Orientation = Orientation.Horizontal, Spacing = 2 };
    private readonly Button compact = new() { MinWidth = 32, MaxWidth = 144, MinHeight = 24, Padding = new Thickness(7, 2), IsVisible = false };

    private readonly List<(ViewMode Mode, ToggleButton Button)> _buttons = [];

    /// <param name="name">The accessible name of the bar, with the current mode in it.</param>
    /// <param name="items">The modes the bar offers and the label of each button.</param>
    /// <param name="current">The mode the document is in.</param>
    /// <param name="choose">Runs when the user presses the button of another mode.</param>
    public ViewModeBar(string name, IReadOnlyList<(ViewMode Mode, string Label)> items, ViewMode current, Action<ViewMode> choose, string helpTopic)
    {
        Current = current;
        Classes.Add("modebar");
        HelpContext.Set(this, helpTopic);
        AutomationProperties.SetName(this, name);
        AutomationProperties.SetControlTypeOverride(this, Avalonia.Automation.Peers.AutomationControlType.Group);
        VerticalAlignment = VerticalAlignment.Center;
        var menu = new MenuFlyout();
        compact.Flyout = menu;
        AutomationProperties.SetName(compact, name);
        compact.Classes.Add("barbutton");
        foreach (var (mode, label) in items)
        {
            var button = new ToggleButton { Content = label, IsChecked = mode == current };
            button.Classes.Add("findtoggle");
            AutomationProperties.SetName(button, label);
            var target = mode;
            button.Click += (_, _) =>
            {
                button.IsChecked = target == Current; // the new bar shows the choice only after a successful switch
                choose(target);
            };
            var entry = new MenuItem { Header = label };
            entry.Click += (_, _) => choose(target);
            menu.Items.Add(entry);
            if (mode == current)
            {
                var arrow = new TextBlock { Text = " ▾" };
                DockPanel.SetDock(arrow, Dock.Right);
                compact.Content = new DockPanel
                {
                    Children = { arrow, new TextBlock { Text = label, TextTrimming = Avalonia.Media.TextTrimming.CharacterEllipsis } }
                };
                ToolTip.SetTip(compact, label);
            }
            row.Children.Add(button);
            _buttons.Add((mode, button));
        }
        Child = new Panel { Children = { row, compact } };
    }

    /// <summary>The mode the bar shows as the current one.</summary>
    public ViewMode Current { get; }
    internal bool IsCompact => compact.IsVisible;

    internal void Fit(double space)
    {
        // Measure the full set independently of the size of the drop-down.
        if (row.IsVisible)
        {
            row.Measure(Size.Infinity);
            expandedWidth = row.DesiredSize.Width + 6;
        }
        bool collapse = space < expandedWidth;
        if (collapse == IsCompact) return;
        bool focused = IsKeyboardFocusWithin;
        row.IsVisible = !collapse;
        compact.IsVisible = collapse;
        if (focused) Avalonia.Threading.Dispatcher.UIThread.Post(() => FocusCurrent());
    }

    private double expandedWidth;

    public IReadOnlyList<ToggleButton> Buttons => [.. _buttons.Select(b => b.Button)];

    /// <summary>Gives the keyboard to the button of the current mode (or the first one), so a keyboard user who switched with the bar stays on it.</summary>
    public bool FocusCurrent() => compact.IsVisible ? compact.Focus() : (_buttons.FirstOrDefault(b => b.Mode == Current).Button ?? _buttons.FirstOrDefault().Button)?.Focus() ?? false;
}
