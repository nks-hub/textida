using Avalonia.Automation;
using Avalonia.Input.Platform;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Text;
using NksHub.Textida.Core.Data;
using NksHub.Textida.Workbench.Commands;

namespace NksHub.Textida.App.Shell;

/// <summary>
/// The formatted JSON view of the window (P3.1.14): it lies over the text view of the tab like the table view and reads the same document.
/// Switching keeps the place: the caret goes to the line that shows the byte the other view stood on.
/// </summary>
internal sealed partial class MainWindow
{
    private string _lastJsonKey = "";

    internal JsonPrettyView? ActiveJson => Active is { JsonShown: true } tab ? tab.Json : null;
    internal bool CanShowJsonPretty => Active is { Custom: null, Hex: null } tab && !tab.Doc.IsResults && !tab.Doc.IsHex && (tab.JsonShown || !tab.SecretsHidden); // the formatted text would show the hidden values
    internal bool CanReadJsonStructure => Active is { } tab && JsonOutline.Supports(tab.Doc.Doc.Codec)
        && (!tab.JsonShown || tab.Json?.SourceCodec == tab.Doc.Doc.Codec);

    private readonly HashSet<OpenDocument> _jsonEncodingQueued = [];

    private void QueueJsonEncoding(OpenDocument document)
    {
        if (!_jsonEncodingQueued.Add(document)) return;
        var source = document.Doc;
        var views = document.Views.Where(tab => tab.Json is { } json && json.SourceCodec != source.Codec)
            .Select(tab => (Tab: tab, View: tab.Json!, Offset: tab.Json!.SourceOffset)).ToArray();
        // Capture the caret before the old outline handles this edit; dispose it only after Document.Changed returns.
        Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            _jsonEncodingQueued.Remove(document);
            if (!document.Closed.Task.IsCompleted && ReferenceEquals(document.Doc, source)) RefreshJsonEncoding(document, views);
        });
    }

    private void RefreshJsonEncoding(OpenDocument document, (DocTab Tab, JsonPrettyView View, long Offset)[] views)
    {
        bool changed = false;
        foreach (var (tab, before, savedOffset) in views)
        {
            if (!document.Views.Contains(tab) || !ReferenceEquals(tab.Json, before) || before.SourceCodec == document.Doc.Codec) continue;
            bool shown = tab.JsonShown, focused = before.IsKeyboardFocusWithin;
            var options = OptionsFor(tab);
            tab.DropJson(options);
            changed = true;
            if (!shown) continue;
            tab.ShowJson(true, options);
            var fresh = tab.Json!;
            WireJson(tab, fresh);
            long offset = Math.Clamp(savedOffset, document.Doc.BomLength, document.Doc.ByteLength);
            fresh.RevealOffset(offset, offset);
            if (Active == tab && focused) FocusView(tab);
        }
        if (changed && Active?.Doc == document)
        {
            UpdateStatus();
            RefreshMenuIfContextChanged();
        }
    }

    /// <summary>The command <c>nks.view.jsonPretty</c>: the active document is shown formatted, or as text again.</summary>
    internal CommandOutcome ToggleJsonPretty()
    {
        if (Active is not { } tab || !CanShowJsonPretty) return CommandOutcome.NotHandled;
        SetJsonPretty(tab, !tab.JsonShown);
        return CommandOutcome.Handled;
    }

    internal void SetJsonPretty(DocTab tab, bool on)
    {
        if (on && tab.StructureShown) SetViewMode(tab.Doc, ViewMode.Text);
        if (on == tab.JsonShown) return;
        long offset = on ? TextCaretOffset(tab) : tab.Json!.SourceOffset;
        var before = tab.Json;
        tab.ShowJson(on, OptionsFor(tab));
        if (tab.Json != before) WireJson(tab, tab.Json!);
        if (on) tab.Json!.RevealOffset(offset, offset);
        else GoToByte(tab, offset);
        FocusView(tab);
        Avalonia.Threading.Dispatcher.UIThread.Post(() => { if (Active == tab && !IsFocusInTextInput()) FocusView(tab); }, Avalonia.Threading.DispatcherPriority.Background);
        UpdateStatus();
        RefreshMenuIfContextChanged();
    }

    private static long TextCaretOffset(DocTab tab)
    {
        if (tab.Paged is { } paged) return paged.CaretOffset;
        if (tab.Surface is { } surface && tab.Doc.TextBackend is { } backend) return backend.ToByteOffset(surface.CaretOffset);
        return tab.Doc.Doc.BomLength;
    }

    private void WireJson(DocTab tab, JsonPrettyView json)
    {
        json.ViewChanged += () => { if (tab == Active) UpdateStatus(); };
        json.Refused += SetStatusMessage;
        AutomationProperties.SetName(json, Loc.Get(K.A11yJsonPretty));
    }

    /// <summary>
    /// Copy and cut in the formatted view (and the command <c>nks.json.copySource</c> with <paramref name="source"/>): the formatted text of the
    /// selection with whole values, or the document text it came from. A cut deletes only a selection inside one key or value.
    /// </summary>
    internal async Task<CommandOutcome> JsonCopyAsync(JsonPrettyView json, bool cut, bool source)
    {
        if (cut && !json.CanCut()) return CommandOutcome.Handled;
        if (json.CopyText(source) is not { } text || Clipboard is not { } clipboard) return CommandOutcome.Handled;
        text = AvaloniaEdit.Document.TextUtilities.NormalizeNewLines(text, Environment.NewLine);
        RememberCopy(text);
        await clipboard.SetTextAsync(text);
        if (cut) json.DeleteSelection();
        return CommandOutcome.Handled;
    }

    /// <summary>The command <c>nks.json.goToKey</c>: asks for a key name and moves to its next occurrence after the caret, in the formatted view.</summary>
    internal async Task GoToJsonKeyAsync()
    {
        if (Active is not { } tab || !CanShowJsonPretty || !CanReadJsonStructure) return;
        if (!tab.JsonShown) SetJsonPretty(tab, true);
        if (tab.Json is not { } json) return;
        if (await _app.Dialogs.PromptAsync(this, Loc.Get(K.JsonGoToKeyTitle), Loc.Get(K.JsonGoToKeyLabel), _lastJsonKey) is not { Length: > 0 } key) return;
        _lastJsonKey = key;
        await json.GoToKeyAsync(key);
        if (Active == tab) FocusView(tab);
    }
}
