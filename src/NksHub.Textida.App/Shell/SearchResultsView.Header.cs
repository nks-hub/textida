using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace NksHub.Textida.App.Shell;

/// <summary>Keep the tools beside the result summary when they fit and below it in narrow groups.</summary>
internal sealed class ResultsHeader : Panel
{
    private readonly StackPanel caption = new() { Spacing = 2 };
    private readonly WrapPanel tools = new() { ItemSpacing = 6, LineSpacing = 6 };
    private bool stacked;

    public ResultsHeader(TextBlock title, TextBlock summary, params Control[] actions)
    {
        Margin = new Thickness(20, 12, 20, 10);
        title.FontSize = 18;
        title.FontWeight = FontWeight.SemiBold;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.Bind(ToolTip.TipProperty, title.GetObservable(TextBlock.TextProperty));
        summary.FontSize = 12;
        summary.Classes.Add("resultmuted");
        summary.TextWrapping = TextWrapping.Wrap;
        caption.Children.Add(title);
        caption.Children.Add(summary);
        foreach (var action in actions)
        {
            action.MinHeight = 28;
            action.VerticalAlignment = VerticalAlignment.Center;
            if (action is Button button)
            {
                button.Classes.Add("barbutton");
                button.Classes.Add("resultaction");
                button.Padding = new Thickness(10, 3);
            }
            tools.Children.Add(action);
        }
        Children.Add(caption);
        Children.Add(tools);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        tools.Measure(Size.Infinity);
        double width = tools.DesiredSize.Width;
        stacked = width > 0 && availableSize.Width < width + 240;
        if (stacked) tools.Measure(availableSize);
        tools.HorizontalAlignment = stacked ? HorizontalAlignment.Left : HorizontalAlignment.Right;
        double reserved = stacked || width == 0 ? 0 : width + 16;
        caption.Measure(new Size(availableSize.Width - reserved, availableSize.Height));
        var text = caption.DesiredSize;
        var bar = tools.DesiredSize;
        return stacked
            ? new Size(Math.Max(text.Width, bar.Width), text.Height + 8 + bar.Height)
            : new Size(text.Width + reserved, Math.Max(text.Height, bar.Height));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var bar = tools.DesiredSize;
        double y = stacked ? caption.DesiredSize.Height + 8 : Math.Max(0, (finalSize.Height - bar.Height) / 2);
        double width = stacked || bar.Width == 0 ? finalSize.Width : Math.Max(0, finalSize.Width - bar.Width - 16);
        caption.Arrange(new Rect(0, 0, width, caption.DesiredSize.Height));
        // The set of actions changes when a search finishes, even if the window stays the same size.
        tools.Arrange(new Rect(0, y, finalSize.Width, bar.Height));
        return finalSize;
    }
}
