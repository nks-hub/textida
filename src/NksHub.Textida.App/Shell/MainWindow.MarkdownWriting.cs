using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Text;
using NksHub.Textida.AvaloniaEditAdapter;

namespace NksHub.Textida.App.Shell;

internal sealed partial class MainWindow
{
    private static readonly string[] MarkdownBlocks =
    [
        K.MarkdownH1, K.MarkdownH2, K.MarkdownH3, K.MarkdownBullets, K.MarkdownNumbers, K.MarkdownTask,
        K.MarkdownQuote, K.MarkdownFence, K.MarkdownTable, K.MarkdownLink, K.MarkdownPicture, K.MarkdownRule,
    ];

    private static readonly string[] MarkdownStyles =
    [
        K.MarkdownBold, K.MarkdownItalic, K.MarkdownStrike, K.MarkdownCode, K.MarkdownLink,
    ];

    private void AttachMarkdownWriting(DocTab tab, EditorSurface surface)
    {
        tab.ViewClosed += surface.CloseMarkdownMenu;
        surface.RequestMarkdownFormatting = () => ShowMarkdownChoices(surface, blocks: false, keyboard: true);
        surface.TextArea.TextEntered += (_, e) =>
        {
            if (e.Text == "/" && tab.Doc.Language.Id == "markdown")
                ShowMarkdownChoices(surface, blocks: true, keyboard: true);
        };
        surface.TextArea.AddHandler(PointerReleasedEvent, (_, e) =>
        {
            if (e.InitialPressMouseButton != MouseButton.Left || tab.Doc.Language.Id != "markdown" || !surface.HasSelection) return;
            Dispatcher.UIThread.Post(() => ShowMarkdownChoices(surface, blocks: false, keyboard: false), DispatcherPriority.Input);
        }, RoutingStrategies.Bubble, handledEventsToo: true);
    }

    internal bool CanWriteMarkdown(EditorSurface s) =>
        ActiveEditor == s && s.Doc.Language.Id == "markdown" && s.Doc.Mode is ViewMode.Text or ViewMode.Edit
        && !s.Doc.ReadOnly && !s.IsReadOnly && !s.IsSecretFile && !s.IsMulti && !s.IsBlockSelection
        && !s.InSnippet && !s.BlockMode && !s.IsComposing && !s.Doc.Doc.IsSaving;

    private void ShowMarkdownChoices(EditorSurface surface, bool blocks, bool keyboard)
    {
        if (!surface.TextArea.IsKeyboardFocusWithin || !CanWriteMarkdown(surface)) return;
        var document = surface.Document;
        var version = document.Version;
        var selection = surface.GetSelections()[0];
        var line = document.GetLineByOffset(selection.Start);
        if (blocks)
        {
            if (!selection.IsEmpty || selection.Start <= line.Offset || selection.Start != line.EndOffset
                || document.GetCharAt(selection.Start - 1) != '/' || line.Length > 4
                || document.GetText(line.Offset, line.Length - 1).Any(c => c != ' ')) return;
        }
        else if (selection.IsEmpty || selection.End > line.EndOffset ||
            string.IsNullOrWhiteSpace(document.GetText(selection.Start, selection.End - selection.Start))) return;

        surface.ShowMarkdownMenu(blocks ? MarkdownBlocks : MarkdownStyles, blocks, keyboard, key =>
        {
            if (!CanWriteMarkdown(surface) || surface.Document != document || !ReferenceEquals(document.Version, version)
                || surface.GetSelections()[0] != selection) return;
            RunEdit((s, _) =>
            {
                if (!blocks) return [StyleMarkdown(s, selection, key)];
                string indent = document.GetText(line.Offset, line.Length - 1);
                string newline = line.DelimiterLength == 0 ? s.Doc.NewLine(s.Settings.ConfiguredEol) : document.GetText(line.EndOffset, line.DelimiterLength);
                var (text, start, length) = MarkdownTemplate(key, newline + indent);
                int at = selection.Start - 1;
                document.Replace(at, 1, text);
                return [new Sel(at + start, at + start + length)];
            });
            surface.TextArea.Focus();
        });
    }

    private static (string Text, int Start, int Length) MarkdownTemplate(string key, string next)
    {
        string prefix = key switch
        {
            K.MarkdownH1 => "# ", K.MarkdownH2 => "## ", K.MarkdownH3 => "### ",
            K.MarkdownBullets => "- ", K.MarkdownNumbers => "1. ", K.MarkdownTask => "- [ ] ", K.MarkdownQuote => "> ",
            K.MarkdownFence => "```" + next, K.MarkdownRule => "---" + next,
            K.MarkdownTable => "| ", K.MarkdownLink => "[", K.MarkdownPicture => "![",
            _ => throw new ArgumentOutOfRangeException(nameof(key)),
        };
        string field = key switch
        {
            K.MarkdownTable => Loc.Get(K.MarkdownColumn),
            K.MarkdownLink or K.MarkdownPicture => Loc.Get(K.MarkdownLabel),
            _ => "",
        };
        string suffix = key switch
        {
            K.MarkdownTable => " | " + field + " 2 |" + next + "| --- | --- |" + next + "|     |     |",
            K.MarkdownLink or K.MarkdownPicture => "]()",
            K.MarkdownFence => next + "```",
            _ => "",
        };
        return (prefix + field + suffix, prefix.Length, field.Length);
    }

    private static Sel StyleMarkdown(EditorSurface surface, Sel selection, string key)
    {
        var document = surface.Document;
        string original = document.GetText(selection.Start, selection.End - selection.Start);
        string text = original.Trim();
        int at = selection.Start + original.Length - original.TrimStart().Length;
        if (key == K.MarkdownLink)
        {
            const string address = "https://";
            string label = text.Replace("[", "\\[").Replace("]", "\\]");
            document.Replace(at, text.Length, "[" + label + "](" + address + ")");
            int target = at + label.Length + 3;
            return new Sel(target, target + address.Length);
        }
        string marker = key switch
        {
            K.MarkdownBold => "**", K.MarkdownItalic => "*", K.MarkdownStrike => "~~",
            K.MarkdownCode => CodeMarker(text),
            _ => throw new ArgumentOutOfRangeException(nameof(key)),
        };
        string pad = key == K.MarkdownCode && (text.StartsWith('`') || text.EndsWith('`')) ? " " : "";
        string left = marker + pad, right = pad + marker;
        bool wrapped = at >= left.Length && at + text.Length + right.Length <= document.TextLength
            && document.GetText(at - left.Length, left.Length) == left && document.GetText(at + text.Length, right.Length) == right;
        if (wrapped && key is K.MarkdownBold or K.MarkdownItalic)
        {
            // A pair of stars is bold; a third one toggles italics. Escaped stars are literal text.
            int first = at, last = at + text.Length;
            while (first > 0 && document.GetCharAt(first - 1) == '*') first--;
            while (last < document.TextLength && document.GetCharAt(last) == '*') last++;
            int escape = first;
            while (escape > 0 && document.GetCharAt(escape - 1) == '\\') escape--;
            int depth = Math.Min(at - first - ((first - escape) % 2), last - at - text.Length);
            wrapped = key == K.MarkdownItalic ? depth % 2 == 1 : depth >= 2;
        }
        if (wrapped)
        {
            at -= left.Length;
            document.Replace(at, left.Length + text.Length + right.Length, text);
        }
        else
        {
            document.Replace(at, text.Length, left + text + right);
            at += left.Length;
        }
        return new Sel(at, at + text.Length);
    }

    internal async Task EditMarkdownBlockAsync(OpenDocument doc, MarkdownReaderDocument page, ReaderBlock block, Func<bool> current)
    {
        if (doc.TextBackend?.TextDocument is not { } document || document.Text != page.Source) return;
        // Rendered text can omit Markdown punctuation and list markers. Only edit the original source lines.
        int from = document.GetLineByOffset(block.SourceStart).Offset;
        int end = block.SourceEnd;
        while (end > from && page.Source[end - 1] is '\r' or '\n') end--;
        if (end <= from) return;
        int to = document.GetLineByOffset(end - 1).EndOffset;
        string original = page.Source[from..to];
        var version = document.Version;
        string? value = await _app.Dialogs.PromptValueAsync(this, Loc.Get(K.MarkdownBlockTitle), Loc.Get(K.MarkdownSource),
            original, Services.PluginLimits.PreviewLiveMaxChars);
        if (value is null || value.ReplaceLineEndings("\n") == original.ReplaceLineEndings("\n")) return;
        if (!current() || doc.TextBackend?.TextDocument != document || !ReferenceEquals(document.Version, version))
        {
            SetStatusMessage(Loc.Get(K.MarkdownStale));
            return;
        }
        if (doc.Mode == ViewMode.Read && !SetViewMode(doc, ViewMode.Edit)) return;
        if (ActiveEditor is not { } surface || surface.Doc != doc || surface.Document != document ||
            !CanWriteMarkdown(surface) || !ReferenceEquals(document.Version, version)) return;
        string replacement = PreserveMarkdownLineEndings(original, value, doc.NewLine(surface.Settings.ConfiguredEol));
        RunEdit((s, _) =>
        {
            s.Document.Replace(from, to - from, replacement);
            return [Sel.At(from + replacement.Length)];
        });
        surface.TextArea.Focus();
    }

    private static string PreserveMarkdownLineEndings(string original, string value, string fallback)
    {
        var result = new System.Text.StringBuilder(value.Length);
        int start = 0, old = 0;
        for (int i = 0; i < value.Length; i++)
        {
            if (value[i] is not ('\r' or '\n')) continue;
            result.Append(value, start, i - start);
            if (value[i] == '\r' && i + 1 < value.Length && value[i + 1] == '\n') i++;
            start = i + 1;
            while (old < original.Length && original[old] is not ('\r' or '\n')) old++;
            if (old == original.Length) result.Append(fallback);
            else
            {
                result.Append(original[old++]);
                if (original[old - 1] == '\r' && old < original.Length && original[old] == '\n') result.Append(original[old++]);
            }
        }
        return result.Append(value, start, value.Length - start).ToString();
    }

    private static string CodeMarker(string text)
    {
        int maximum = 0, current = 0;
        foreach (char c in text)
        {
            current = c == '`' ? current + 1 : 0;
            maximum = Math.Max(maximum, current);
        }
        return new string('`', maximum + 1);
    }
}
