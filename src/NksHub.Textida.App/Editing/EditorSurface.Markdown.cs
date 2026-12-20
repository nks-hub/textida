using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using NksHub.Textida.App.Text;

namespace NksHub.Textida.App.Editing;

/// <summary>A non-focusing menu leaves normal typing, selection and IME handling in the editor.</summary>
internal sealed partial class EditorSurface
{
    private Popup? markdownPopup;
    private Button[] markdownButtons = [];
    private int markdownIndex;
    private bool markdownVertical;
    private Action<string>? markdownPick;

    internal Action? RequestMarkdownFormatting { get; set; }
    internal Popup? MarkdownPopup => markdownPopup;

    internal void ShowMarkdownMenu(IReadOnlyList<string> keys, bool blocks, bool keyboard, Action<string> choose)
    {
        CloseMarkdownMenu();
        var row = new StackPanel { Orientation = blocks ? Orientation.Vertical : Orientation.Horizontal, Spacing = 2 };
        var body = new Border { Child = row, Padding = new Thickness(4), CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1) };
        body.Bind(Border.BackgroundProperty, body.GetResourceObservable("Bg1"));
        body.Bind(Border.BorderBrushProperty, body.GetResourceObservable("Border"));
        AutomationProperties.SetName(row, Loc.Get(blocks ? K.MarkdownInsert : K.MarkdownFormat));
        AutomationProperties.SetLiveSetting(row, AutomationLiveSetting.Polite);
        markdownVertical = blocks;
        markdownPick = choose;
        markdownButtons = new Button[keys.Count];
        for (int i = 0; i < keys.Count; i++)
        {
            string key = keys[i];
            var button = new Button
            {
                Content = Loc.Get(key), Tag = key, Focusable = false, Padding = new Thickness(9, 4), MinHeight = 26,
                HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left,
            };
            AutomationProperties.SetName(button, Loc.Get(key));
            button.Click += (_, _) => PickMarkdown(key);
            row.Children.Add(button);
            markdownButtons[i] = button;
        }
        var caret = CaretRectangle();
        body.Measure(Size.Infinity);
        markdownPopup = new Popup
        {
            Child = body, PlacementTarget = TextArea.TextView, PlacementRect = caret,
            Placement = !blocks && caret.Top > body.DesiredSize.Height + 4 ? PlacementMode.Top : PlacementMode.Bottom,
            Focusable = false, IsLightDismissEnabled = false,
        };
        ((ISetLogicalParent)markdownPopup).SetParent(TextArea.TextView);
        markdownPopup.IsOpen = true;
        markdownIndex = -1;
        if (keyboard) SelectMarkdown(0);
        TextArea.SelectionChanged += DismissMarkdown;
        TextArea.Caret.PositionChanged += DismissMarkdown;
        TextArea.TextView.ScrollOffsetChanged += DismissMarkdown;
        TextArea.LostFocus += DismissMarkdown;
        TextArea.PointerPressed += DismissMarkdown;
    }

    private void DismissMarkdown(object? sender, EventArgs e) => CloseMarkdownMenu();

    internal void CloseMarkdownMenu()
    {
        if (markdownPopup is not { } popup) return;
        markdownPopup = null;
        markdownPick = null;
        markdownButtons = [];
        TextArea.SelectionChanged -= DismissMarkdown;
        TextArea.Caret.PositionChanged -= DismissMarkdown;
        TextArea.TextView.ScrollOffsetChanged -= DismissMarkdown;
        TextArea.LostFocus -= DismissMarkdown;
        TextArea.PointerPressed -= DismissMarkdown;
        popup.IsOpen = false;
        ((ISetLogicalParent)popup).SetParent(null);
    }

    private void SelectMarkdown(int index)
    {
        if (markdownIndex >= 0) markdownButtons[markdownIndex].ClearValue(TemplatedControl.BackgroundProperty);
        markdownIndex = (index + markdownButtons.Length) % markdownButtons.Length;
        var current = markdownButtons[markdownIndex];
        current.Background = TextArea.SelectionBrush;
        AutomationProperties.SetName(markdownPopup!.Child!, Loc.Get((string)current.Tag!));
    }

    private void PickMarkdown(string key)
    {
        var choose = markdownPick;
        CloseMarkdownMenu();
        choose?.Invoke(key);
    }

    internal bool MarkdownKey(KeyEventArgs e)
    {
        if (IsComposing || !TextArea.IsKeyboardFocusWithin) return false;
        if (e.KeyModifiers == KeyModifiers.Alt && e.Key == Key.Enter && Doc.Language.Id == "markdown" && HasSelection)
        {
            RequestMarkdownFormatting?.Invoke();
            return markdownPopup is not null;
        }
        if (markdownPopup is null) return false;
        if (e.KeyModifiers == KeyModifiers.None)
        {
            if (e.Key == Key.Escape) { CloseMarkdownMenu(); return true; }
            if (markdownIndex >= 0)
            {
                if (e.Key == Key.Enter) { PickMarkdown((string)markdownButtons[markdownIndex].Tag!); return true; }
                if (e.Key == (markdownVertical ? Key.Down : Key.Right)) { SelectMarkdown(markdownIndex + 1); return true; }
                if (e.Key == (markdownVertical ? Key.Up : Key.Left)) { SelectMarkdown(markdownIndex - 1); return true; }
            }
        }
        CloseMarkdownMenu();
        return false;
    }
}
