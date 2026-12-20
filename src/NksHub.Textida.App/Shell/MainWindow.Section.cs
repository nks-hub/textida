using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using NksHub.Textida.App.Services;
using NksHub.Textida.Core.Markdown;
using NksHub.Textida.Core.Secrets;

namespace NksHub.Textida.App.Shell;

internal sealed partial class MainWindow
{
    // One header per view. Split views can be scrolled to different sections of the same revision.
    private void TrackSection(DocTab tab)
    {
        if (tab.Doc.IsLarge || tab.Doc.IsResults || tab.Doc.IsVirtual ||
            (tab.Surface is null && tab.Custom is not MarkdownPreview)) return;
        var section = new SectionHeader(this, tab);
        section.Attach();
    }

    private sealed class SectionHeader(MainWindow window, DocTab tab)
    {
        private readonly record struct Anchor(int Line, string Title);
        private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(PluginLimits.OutlineRefreshMilliseconds) };
        private (Guid Document, long Revision, string Language) Version => (tab.Doc.Doc.Id, tab.Doc.Doc.Revision, tab.Doc.Language.Id);
        private (Guid Document, long Revision, string Language)? indexed;
        private Anchor[] entries = [];
        private Button? header;
        private bool disposed, loading, queued;
        private int line = -1;

        public void Attach()
        {
            tab.ViewClosed += Detach;
            tab.Doc.Changed += Changed;
            tab.Doc.LanguageChanged += Changed;
            if (tab.Surface is { } surface) surface.TextArea.TextView.ScrollOffsetChanged += Scrolled;
            if (tab.Custom is MarkdownPreview page) page.ScrollChanged += Scrolled;
            timer.Tick += Read;
        }

        private void Detach()
        {
            disposed = true;
            timer.Stop();
            tab.Doc.Changed -= Changed;
            tab.Doc.LanguageChanged -= Changed;
            if (tab.Surface is { } surface) surface.TextArea.TextView.ScrollOffsetChanged -= Scrolled;
            if (tab.Custom is MarkdownPreview page) page.ScrollChanged -= Scrolled;
        }

        private bool Supported => !disposed && !tab.OverlayShown && tab.Doc.TextBackend is { } text
            && text.TextDocument.TextLength <= PluginLimits.PreviewLiveMaxChars
            && (tab.Doc.Language.Id == "markdown" || window._app.Plugins.SymbolSourceOf(tab) is PluginServices.CodeExplorerPluginId or PluginServices.LspPluginId)
            && !SecretValues.IsSecretFile(tab.Doc.Doc.SecretsPath);

        private double Top => tab.Custom is MarkdownPreview page ? page.TopLine : TopLine(tab.Surface!);

        private void Changed()
        {
            if (indexed == Version && Supported) return;
            if (indexed is null && !loading && !timer.IsEnabled) return;
            indexed = null;
            entries = [];
            Hide();
            ScheduleRead();
        }

        private void Scrolled(object? sender, EventArgs e)
        {
            if (disposed || queued) return;
            queued = true;
            Dispatcher.UIThread.Post(() =>
            {
                queued = false;
                if (disposed) return;
                if (!Supported || Top < 1) { Hide(); return; }
                if (indexed == Version) Update();
                else if (!loading && !timer.IsEnabled) Read(null, EventArgs.Empty);
            }, DispatcherPriority.Background);
        }

        private async void Read(object? sender, EventArgs e)
        {
            timer.Stop();
            if (!Supported || Top < 1 || loading || tab.Group is null) return;
            var version = Version;
            loading = true;
            Anchor[] collected;
            try
            {
                if (tab.Doc.Language.Id == "markdown")
                {
                    var text = tab.Doc.TextBackend!.TextDocument.Text;
                    collected = await Task.Run(() => CollectHeadings(text));
                }
                else
                {
                    var plugins = window._app.Plugins;
                    var symbols = plugins.TabSymbols(tab, out bool current);
                    // Never start a language server on scroll. Code Explorer is the bundled local outline.
                    if ((!current || symbols.Count == 0) && plugins.SymbolSourceOf(tab) == PluginServices.CodeExplorerPluginId)
                    {
                        await plugins.IndexOutlineAsync(window, tab, reveal: false, notify: false, passive: true);
                        if (disposed || Version != version) return;
                        symbols = plugins.TabSymbols(tab, out current);
                    }
                    var result = new List<Anchor>();
                    if (current)
                        foreach (var symbol in symbols.OrderBy(s => s.Range.Start))
                            if (tab.Doc.Doc.TryGetPosition(symbol.Range.Start, out var position))
                                result.Add(new Anchor((int)position.Line, symbol.Name));
                    collected = [.. result];
                }
                if (disposed || Version != version || !Supported) return;
                entries = collected;
                indexed = version;
                Update();
            }
            catch (OperationCanceledException) { }
            finally
            {
                loading = false;
                if (!disposed && Version != version) ScheduleRead();
            }
        }

        private void ScheduleRead()
        {
            timer.Stop();
            if (Supported) timer.Start();
        }

        private static Anchor[] CollectHeadings(string text)
        {
            try
            {
                var document = MarkdownSyntax.Parse(text, PluginLimits.PreviewMarkdownMaxDepth);
                return [.. MarkdownSyntax.Headings(document).Select(h => new Anchor(h.Line, h.Title))];
            }
            catch (MarkdownSyntaxException) { return []; }
        }

        private void Hide()
        {
            line = -1;
            if (header is not null) header.IsVisible = false;
        }

        private void Update()
        {
            int top = (int)(Top + .001);
            int lo = 0, hi = entries.Length;
            while (lo < hi)
            {
                int mid = lo + (hi - lo) / 2;
                if (entries[mid].Line < top) lo = mid + 1;
                else hi = mid;
            }
            // The heading at the top already labels the text. Do not show the previous section above it.
            if (lo == 0 || (lo < entries.Length && entries[lo].Line == top)) { Hide(); return; }
            var item = entries[lo - 1];
            if (line == item.Line) return;
            line = item.Line;
            if (header is null)
            {
                header = new Button
                {
                    HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left,
                    Padding = new Thickness(12, 1), MinHeight = 24, FontSize = 12
                };
                header.Classes.Add("barbutton");
                header.Classes.Add("sectionheader");
                header.Click += (_, _) =>
                {
                    if (disposed || line < 0 || indexed != Version) return;
                    window.SelectTab(tab);
                    window.RecordJump();
                    window.JumpToHeading(tab, line);
                };
                DockPanel.SetDock(header, Avalonia.Controls.Dock.Top);
                tab.Root.Children.Insert(1, header);
            }
            AutomationProperties.SetName(header, item.Title);
            header.Content = new TextBlock { Text = "↑   " + item.Title, TextTrimming = TextTrimming.CharacterEllipsis };
            header.IsVisible = true;
        }
    }
}
