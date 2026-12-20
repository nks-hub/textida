using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Threading;

namespace NksHub.Textida.App.Shell;

/// <summary>One row per group, also used in the title bar on macOS.</summary>
internal sealed class DocumentTabRow : Panel
{
    private readonly TabStrip strip;
    private readonly ScrollViewer scroller;
    private ViewModeBar? modes;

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
        SizeChanged += (_, _) => RevealSelection();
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
        scroller.Measure(new Size(Math.Max(0, availableSize.Width - reserved), availableSize.Height));
        return new Size(Math.Min(availableSize.Width, tabs + reserved), Math.Max(30, Math.Max(scroller.DesiredSize.Height, modes?.DesiredSize.Height ?? 0)));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double width = modes?.DesiredSize.Width ?? 0;
        scroller.Arrange(new Rect(0, 0, Math.Max(0, finalSize.Width - width - (modes is null ? 0 : 6)), finalSize.Height));
        modes?.Arrange(new Rect(finalSize.Width - width, 0, width, finalSize.Height));
        return finalSize;
    }
}
