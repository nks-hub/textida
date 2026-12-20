using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using NksHub.Textida.App.Text;
using NksHub.Textida.Workbench.Icons;

namespace NksHub.Textida.App.Shell;

/// <summary>One row per group, also used in the title bar on macOS.</summary>
internal sealed class DocumentTabRow : Panel
{
    private readonly TabStrip strip;
    private readonly ScrollViewer scroller;
    private ViewModeBar? modes;
    private readonly Button overflow = new()
    {
        Content = CommandIcons.Create(BuiltinIcons.All["list"], 16),
        Width = 27, Height = 26, Padding = new Thickness(4), IsVisible = false,
        VerticalAlignment = VerticalAlignment.Center
    };

    public DocumentTabRow(TabStrip strip)
    {
        this.strip = strip;
        scroller = new ScrollViewer
        {
            Content = strip, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
            // An empty stretch beside the tabs still belongs to the draggable title bar on macOS.
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden, VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        Children.Add(scroller);
        overflow.Classes.Add("toolbutton");
        overflow.Classes.Add("taboverflow");
        overflow.Click += (_, _) => ShowTabList();
        Children.Add(overflow);
        LabelTabList();
        scroller.SizeChanged += (_, _) => RevealSelection();
        scroller.ScrollChanged += (_, _) => UpdateEdges();
    }

    private void UpdateEdges()
    {
        double width = scroller.Viewport.Width;
        bool left = scroller.Offset.X > 1;
        // BringIntoView reveals the last tab up to its border, without the trailing gap.
        double gap = strip.Items.Count > 0 && strip.Items[^1] is Control last ? last.Margin.Right : 0;
        bool right = scroller.Extent.Width - width - scroller.Offset.X > gap + 1;
        if (width <= 0 || (!left && !right))
        {
            scroller.OpacityMask = null;
            return;
        }
        double edge = Math.Min(0.1, 16 / width);
        scroller.OpacityMask = new LinearGradientBrush
        {
            StartPoint = RelativePoint.TopLeft, EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(left ? Colors.Transparent : Colors.Black, 0),
                new GradientStop(Colors.Black, edge),
                new GradientStop(Colors.Black, 1 - edge),
                new GradientStop(right ? Colors.Transparent : Colors.Black, 1)
            }
        };
    }

    internal void LabelTabList()
    {
        string label = Loc.Get(K.A11yDocumentList);
        AutomationProperties.SetName(overflow, label);
        ToolTip.SetTip(overflow, label);
    }

    internal MenuFlyout ShowTabList()
    {
        var menu = new MenuFlyout();
        foreach (var item in strip.Items.OfType<TabStripItem>())
        {
            var choice = new MenuItem
            {
                Header = AutomationProperties.GetName(item), ToggleType = MenuItemToggleType.Radio,
                IsChecked = item == strip.SelectedItem
            };
            choice.Click += (_, _) =>
            {
                if (!strip.Items.Contains(item)) return;
                strip.SelectedItem = item;
                RevealSelection();
            };
            menu.Items.Add(choice);
        }
        menu.ShowAt(overflow);
        return menu;
    }

    public ViewModeBar? Modes
    {
        get => modes;
        set
        {
            if (modes == value) return;
            if (modes is not null) Children.Remove(modes);
            modes = value;
            if (value is not null) Children.Add(value);
            InvalidateMeasure();
        }
    }

    public void RevealSelection()
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (strip.SelectedItem is TabStripItem selected && selected.IsEffectivelyVisible)
                selected.BringIntoView();
        }, DispatcherPriority.Loaded);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        strip.Measure(new Size(double.PositiveInfinity, availableSize.Height));
        double tabs = strip.DesiredSize.Width;
        double limit = Math.Min(availableSize.Width * 0.55, Math.Max(36, availableSize.Width - 84));
        modes?.Fit(Math.Min(limit, availableSize.Width - tabs - 10));
        modes?.Measure(new Size(limit, availableSize.Height));
        double reserved = (modes?.DesiredSize.Width ?? 0) + (modes is null ? 0 : 6);
        overflow.IsVisible = tabs > availableSize.Width - reserved;
        overflow.Measure(availableSize);
        reserved += overflow.DesiredSize.Width;
        scroller.Measure(new Size(Math.Max(0, availableSize.Width - reserved), availableSize.Height));
        return new Size(Math.Min(availableSize.Width, tabs + reserved), Math.Max(30, Math.Max(scroller.DesiredSize.Height, modes?.DesiredSize.Height ?? 0)));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double width = modes?.DesiredSize.Width ?? 0;
        double list = overflow.DesiredSize.Width;
        double viewport = Math.Max(0, finalSize.Width - width - (modes is null ? 0 : 6) - list);
        scroller.Arrange(new Rect(0, 0, viewport, finalSize.Height));
        if (overflow.IsVisible) overflow.Arrange(new Rect(viewport, 0, list, finalSize.Height));
        modes?.Arrange(new Rect(finalSize.Width - width, 0, width, finalSize.Height));
        return finalSize;
    }
}
