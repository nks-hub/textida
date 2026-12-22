using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Text;
using NksHub.Textida.Core.Markdown;
using NksHub.Textida.Workbench.Commands;

namespace NksHub.Textida.App.Shell;

/// <summary>
/// The view modes of a document (P3.6.11, P9.3.4, P9.3.5) and the one switcher bar that changes them: a picture file is shown as a picture, as text or as hex; a Markdown file as reading, editing or source;
/// an SVG file as the drawn picture, as the code with the picture beside it, or as code. The mode
/// belongs to the document, so all its tabs change together, and the window remembers it for the file until it closes. Changing it builds the views again over the same document, as the hex switch does,
/// and carries the caret and the place on the page over.
/// </summary>
internal sealed partial class MainWindow
{
    private readonly Dictionary<string, ViewMode> _rememberedModes = new(StringComparer.FromComparison(PathComparison));

    // ---- what a document offers ----

    /// <summary>The first bytes of a file, enough to tell a picture; empty when the file cannot be read.</summary>
    private static byte[] ReadHead(string path)
    {
        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var head = new byte[64];
            return head[..stream.Read(head, 0, head.Length)];
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return [];
        }
    }

    /// <summary>
    /// How a file is shown when it is opened from disk: what the window remembers for it, else a picture by <c>files.imageOpen</c>, a Markdown file by <c>markdown.defaultMode</c>, an SVG file as code with
    /// the picture beside it, anything else as text.
    /// <paramref name="image"/> tells that the file starts like a picture.
    /// </summary>
    private ViewMode FirstMode(string path, out bool image)
    {
        image = RasterImage.Detect(ReadHead(path)) is not null;
        var settings = _app.Workbench.Settings;
        ViewMode wanted;
        if (image) wanted = settings.GetString("files.imageOpen") switch { "text" => ViewMode.Text, "hex" => ViewMode.Hex, _ => ViewMode.Image };
        else if (LanguageModes.ForPath(path).Id == "markdown") wanted = settings.GetString("markdown.defaultMode") switch { "edit" => ViewMode.Edit, "source" => ViewMode.Text, _ => ViewMode.Read };
        else if (IsSvgPath(path)) wanted = ViewMode.Edit;
        else return _rememberedModes.TryGetValue(path, out var dataMode) ? dataMode : ViewMode.Text;
        return _rememberedModes.TryGetValue(path, out var kept) ? kept : wanted;
    }

    private static bool OffersMarkdownModes(OpenDocument od) => od.Language.Id == "markdown" && !od.IsResults && !od.IsVirtual && !od.IsLarge;

    private static bool IsSvgPath(string? path) => string.Equals(Path.GetExtension(path), ".svg", StringComparison.OrdinalIgnoreCase);

    /// <summary>An SVG file is XML with a <c>.svg</c> name; a text that only looks like one, or a file given another language, is not drawn.</summary>
    internal static bool OffersSvgModes(OpenDocument od) => od.Language.Id == "xml" && IsSvgPath(od.Path) && !od.IsResults && !od.IsVirtual && !od.IsLarge && !od.IsImageFile;

    /// <summary>The document has a drawn form that fills the tab or stands beside the editor: the page of a Markdown file, the picture of an SVG file.</summary>
    private static bool OffersPreviewModes(OpenDocument od) => OffersMarkdownModes(od) || OffersSvgModes(od);

    /// <summary>
    /// The modes the switcher bar of a document offers, in order; none for a document without modes. An SVG file shown as one of the data views of XML has the bar of those views, and its own again when
    /// it is back in the code.
    /// </summary>
    internal static IReadOnlyList<ViewMode> ModesOf(OpenDocument od) =>
        od.AssemblyPath is not null ? [ViewMode.Decompiled, ViewMode.Text, ViewMode.Hex]
        : od.IsResults || od.IsVirtual ? [] : od.IsImageFile ? [ViewMode.Image, ViewMode.Text, ViewMode.Hex]
        : OffersMarkdownModes(od) || OffersSvgModes(od) && !IsDataMode(od.Mode) ? [ViewMode.Read, ViewMode.Edit, ViewMode.Text, ViewMode.Hex]
        : OffersStructuredModes(od) ? [ViewMode.Text, ViewMode.Tree, ViewMode.Table, ViewMode.Graph, ViewMode.StructureSplit, ViewMode.Hex]
        : OffersDelimitedModes(od) ? [ViewMode.Text, ViewMode.Table, ViewMode.Hex] : [ViewMode.Text, ViewMode.Hex];

    /// <summary>The page is drawn only for text that is within <see cref="PluginLimits.PreviewLiveMaxChars"/>.</summary>
    private static bool PreviewFits(OpenDocument od) =>
        (od.TextBackend is { } text ? text.TextDocument.TextLength : od.Doc.ByteLength) <= PluginLimits.PreviewLiveMaxChars;

    internal static bool CanShow(OpenDocument od, ViewMode mode) => mode switch
    {
        ViewMode.Decompiled => od.AssemblyPath is not null,
        ViewMode.Image => od.IsImageFile,
        ViewMode.Read or ViewMode.Edit => OffersPreviewModes(od) && PreviewFits(od),
        ViewMode.Tree or ViewMode.Graph or ViewMode.StructureSplit => OffersStructuredModes(od),
        ViewMode.Table => OffersStructuredModes(od) || OffersDelimitedModes(od),
        _ => true,
    };

    /// <summary>The name of a mode for the bar of the document, the status and the screen reader.</summary>
    internal static string ModeName(OpenDocument od, ViewMode mode) => mode == ViewMode.Decompiled
        ? Loc.Get(K.AssemblyTitle, ("name", "C#")) : Loc.Get(mode switch
    {
        ViewMode.Read => OffersSvgModes(od) ? K.ViewModePreview : K.ViewModeRead,
        ViewMode.Edit => K.ViewModeEdit,
        ViewMode.Hex => K.ViewModeHex,
        ViewMode.Image => K.ViewModeImage,
        ViewMode.Tree => K.StructureModeTree,
        ViewMode.Table => K.StructureModeTable,
        ViewMode.Graph => K.StructureModeGraph,
        ViewMode.StructureSplit => K.StructureModeSplit,
        _ => OffersSvgModes(od) && !IsDataMode(od.Mode) ? K.ViewModeCode
            : OffersMarkdownModes(od) || OffersStructuredModes(od) || OffersDelimitedModes(od) ? K.ViewModeSource : K.ViewModeText,
    });

    private static string ButtonLabel(ViewMode mode) => Loc.Get(mode switch { ViewMode.Image => K.ViewModeShowImage, ViewMode.Hex => K.ViewModeShowHex, _ => K.ViewModeShowText });

    // ---- the bar ----

    private ViewModeBar? BuildModeBar(DocTab tab)
    {
        var od = tab.Doc;
        if (tab.Custom is not (null or ImageView or MarkdownPreview) || ModesOf(od) is not { Count: > 0 } modes) return null;
        bool picture = od.IsImageFile;
        var items = modes.Select(m => (m, picture ? ButtonLabel(m) : ModeName(od, m))).ToList();
        string topic = od.AssemblyPath is not null ? "files.assembly" : picture ? "view.image" : OffersSvgModes(od) ? "view.svg"
            : OffersMarkdownModes(od) ? "view.markdownModes" : OffersDelimitedModes(od) ? "table.view" : "hex.open";
        return new ViewModeBar(Loc.Get(K.ViewModeBar, ("mode", ModeName(od, od.Mode))), items, od.Mode, mode => _ = ChooseModeAsync(tab, mode, fromBar: true), topic);
    }

    private readonly TextBlock _modeItem = new() { VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, Margin = new Avalonia.Thickness(6, 0) };

    /// <summary>The status line of a picture (size in pixels, format, size of the file, zoom) and of the page of a Markdown file; the mode stands at the right, beside the zoom of the page.</summary>
    private void ShowViewerStatus(DocTab tab)
    {
        string text = tab.Custom is ImageView image ? image.StatusText : Loc.Get(K.StatusReady);
        _statusLeft.Text = _message.Length == 0 ? text : tab.Custom is ImageView ? text + " · " + _message : _message;
        _modeItem.Text = ModeName(tab.Doc, tab.Doc.Mode);
        if (tab.Custom is not MarkdownPreview)
        {
            ShowStatusItems([_modeItem]);
            return;
        }
        ShowZoomItem(relabel: true);
        ShowStatusItems([_modeItem, _zoomItem]);
    }

    private void WireImage(DocTab tab, ImageView image)
    {
        image.StateChanged += () => { if (tab == Active) UpdateStatus(); };
        image.Announced += text => { if (tab == Active) Announce(text); };
    }

    private void RefreshModeBar(DocTab tab) => tab.ShowModeBar(BuildModeBar(tab));

    private void RefreshModeBars(OpenDocument od)
    {
        foreach (var view in od.Views) RefreshModeBar(view);
    }

    /// <summary>The language of a document changed: a file that is Markdown or SVG now gets the bar, one that no longer is loses it and its page or picture.</summary>
    private void OnLanguageChangedForModes(OpenDocument od)
    {
        if (od.Mode is ViewMode.Read or ViewMode.Edit && (!OffersPreviewModes(od) || od.Views.Any(v => (v.Custom ?? v.SidePicture) is ImageView != OffersSvgModes(od)))
            || IsDataMode(od.Mode) && !CanShow(od, od.Mode)) SetViewMode(od, ViewMode.Text);
        else RefreshModeBars(od);
        RefreshMenuIfContextChanged();
    }

    /// <summary>The texts of the bars, the pictures and the pages follow the interface language.</summary>
    private void ApplyModeTexts()
    {
        foreach (var od in _docs) RefreshModeBars(od);
        foreach (var tab in Tabs)
        {
            (tab.Custom as ImageView ?? tab.SidePicture)?.Retranslate();
            (tab.Custom as MarkdownPreview ?? tab.SidePreview)?.Retranslate();
        }
    }

    /// <summary>What the pages of the Markdown previews are drawn with: the font of code, links that ask first, the pictures of this window, the folder of the document.</summary>
    internal PreviewRenderer.Ctx PreviewContext(OpenDocument doc, List<PreviewRenderer.Anchor>? anchors)
    {
        string? folder = doc.Doc.FilePath is { Length: > 0 } path && Path.IsPathRooted(path) ? Path.GetDirectoryName(path) : null;
        return new(new FontFamily(_app.Workbench.Settings.GetString("editor.fontFamily")), uri => _ = OpenPreviewLinkAsync(uri), PreviewPictures, folder, null, anchors);
    }

    /// <summary>The widest column of text of the Markdown reader (<c>markdown.readerMaxWidth</c>), 0 to follow the window.</summary>
    internal double ReaderMaxWidth => _app.Workbench.Settings.GetInt("markdown.readerMaxWidth");

    /// <summary>Gives every Markdown reader of the window the column width of the settings.</summary>
    private void ApplyReaderMaxWidth()
    {
        foreach (var tab in Tabs)
            if ((tab.Custom as MarkdownPreview ?? tab.SidePreview)?.Reader is { } reader) reader.MaxTextWidth = ReaderMaxWidth;
        if (_previewScroll.Content is MarkdownReader panel) panel.MaxTextWidth = ReaderMaxWidth;
    }

    /// <summary>The base font size of the Markdown reader: its own size at 100 %, zoomed like the text of the editor.</summary>
    internal double ReaderFontSize => MarkdownReader.DefaultFontSize * _app.Workbench.Settings.GetNumber("editor.fontSize") / DefaultFontSize();

    private void ApplyReaderFontSize()
    {
        foreach (var tab in Tabs) (tab.Custom as MarkdownPreview ?? tab.SidePreview)?.ApplyFontSize();
    }

    /// <summary>A host was allowed for pictures: the pages in the tabs are drawn again.</summary>
    private void RefreshTabPreviews()
    {
        foreach (var tab in Tabs) (tab.Custom as MarkdownPreview ?? tab.SidePreview)?.Refresh(force: true);
    }

    // ---- changing the mode ----

    /// <summary>Changes the mode of a document from the bar, a command or the file the user opened. Hex asks about text the encoding cannot hold first, like the hex switch does.</summary>
    internal async Task<bool> ChooseModeAsync(DocTab tab, ViewMode mode, bool fromBar = false)
    {
        var od = tab.Doc;
        if (od.Mode == mode && (mode != ViewMode.Text || SourceContentShown(od))) return true;
        if (!CanShow(od, mode))
        {
            SetStatusMessage(Loc.Get(K.ViewModeUnavailable, ("limit", PluginLimits.PreviewLiveMaxChars)));
            return false;
        }
        if (mode == ViewMode.Hex && !await ConfirmTypedLossAsync(tab, Loc.Get(K.LossHexShow))) return false;
        bool changed = SetViewMode(od, mode);
        // the user who pressed a button of the bar stays on the bar, which was built again with the tab
        if (changed && fromBar) Dispatcher.UIThread.Post(() => { if (Active?.Doc == od) Active.ModeBar?.FocusCurrent(); }, DispatcherPriority.Background);
        return changed;
    }

    /// <summary>The command <c>nks.view.cycleMode</c>: the next mode of the bar, after the last the first.</summary>
    internal CommandOutcome CycleMode()
    {
        if (Active is not { } tab || tab.Custom is not (null or ImageView or MarkdownPreview)) return CommandOutcome.NotHandled;
        // Keep the reading/editing/source shortcut independent of the hex shortcut.
        var modes = ModesOf(tab.Doc).Where(m => CanShow(tab.Doc, m) && (m != ViewMode.Hex || !OffersPreviewModes(tab.Doc))).ToList();
        if (modes.Count == 0) return CommandOutcome.NotHandled;
        _ = ChooseModeAsync(tab, modes[(modes.IndexOf(tab.Doc.Mode) + 1) % modes.Count]);
        return CommandOutcome.Handled;
    }

    /// <summary>The command that picks one mode of the bar; not handled in a tab whose bar does not offer it.</summary>
    internal CommandOutcome PickMode(ViewMode mode)
    {
        if (Active is not { } tab || tab.Custom is not (null or ImageView or MarkdownPreview) || !ModesOf(tab.Doc).Contains(mode)) return CommandOutcome.NotHandled;
        _ = ChooseModeAsync(tab, mode);
        return CommandOutcome.Handled;
    }

    private static double? TopLineOf(DocTab tab) => tab.Surface is { } surface ? TopLine(surface) : tab.Custom is MarkdownPreview page ? page.TopLine : null;

    private static void ApplyTopLine(DocTab tab, double line)
    {
        if (tab.Surface is { } surface) Dispatcher.UIThread.Post(() => MarkdownPreview.ScrollEditorTo(surface, line), DispatcherPriority.Background);
        else if (tab.Custom is MarkdownPreview page) page.ScrollToLine(line);
    }

    /// <summary>
    /// Shows a document in another mode in every view of it. Nothing is read again and nothing is written: identity, revision, undo and the unsaved state stay, and the caret, the selection and the place
    /// on the page move to the same bytes and lines. Returns false when the mode cannot be shown or the document cannot change (a save is running).
    /// </summary>
    internal bool SetViewMode(OpenDocument od, ViewMode mode, long? offset = null)
    {
        if (od.IsResults || !_docs.Contains(od) || od.Views.Count == 0) return false;
        if (od.Mode == mode)
        {
            if (mode == ViewMode.Text && !SourceContentShown(od)) return SetDataMode(od, mode, offset);
            if (offset is { } o && od.Views.FirstOrDefault(v => v.Hex is not null) is { } existing) { SelectTab(existing); ApplyOffsets(existing, o, o); }
            return true;
        }
        if (!CanShow(od, mode)) return false;
        if (od.Doc.IsSaving)
        {
            SetStatusMessage(Loc.Get(K.HexBusy));
            return false;
        }
        if (SetDataMode(od, mode, offset)) return true;
        long t = Core.TypingTrace.Begin();
        var views = od.Views.ToList();
        var from = Active is { } a && a.Doc == od ? a : views[0];
        var (anchor, caret) = CaptureOffsets(from);
        double? top = TopLineOf(from);
        bool switchSource = od.Mode == ViewMode.Decompiled || mode == ViewMode.Decompiled;
        var slots = views.Select(v => (Group: v.Group!, Index: v.Group!.Tabs.ToList().IndexOf(v), Active: v == Active, Source: v == from, v.IsPinned, v.ActivatedAt)).ToList();
        foreach (var v in views)
        {
            v.Group!.Remove(v);
            od.Views.Remove(v);
            v.Close();
            v.ShowBar(null);
        }
        Core.TypingTrace.End("hex.switch.close", t);
        t = Core.TypingTrace.Begin();
        Exception? failure = null;
        if (switchSource) _app.Plugins.EndShares(od.Doc); // the tab is about to show another document, which the user has not shared
        try
        {
            od.ChooseMode(mode);
            if (switchSource)
            {
                // C# offsets have no relationship to offsets in a PE file.
                var previous = (anchor, caret, top);
                (anchor, caret, top) = od.OtherAssemblyPosition;
                od.OtherAssemblyPosition = previous;
            }
        }
        catch (Exception e) when (e is NotSupportedException or InvalidOperationException or ArgumentException or OutOfMemoryException or IOException or UnauthorizedAccessException)
        {
            failure = e;
        }
        Core.TypingTrace.End("hex.switch.enter", t);
        t = Core.TypingTrace.Begin();
        DocTab? activeTab = null, source = null;
        foreach (var slot in slots.OrderBy(s => s.ActivatedAt)) // each new view becomes active, so the one used last comes last
        {
            var fresh = AddView(od, slot.Group, slot.Index, slot.IsPinned);
            if (slot.Active) activeTab = fresh;
            if (slot.Source) source = fresh;
        }
        Core.TypingTrace.End("hex.switch.addViews", t);
        t = Core.TypingTrace.Begin();
        if (source is not null && (failure is null || od.AssemblyPath is not null))
        {
            ApplyOffsets(source, offset ?? anchor, offset ?? caret);
            if (top is { } line) ApplyTopLine(source, line);
        }
        if (activeTab is not null) SelectTab(activeTab);
        Core.TypingTrace.End("hex.switch.offsets", t);
        t = Core.TypingTrace.Begin();
        od.NotifyChanged();
        Core.TypingTrace.End("hex.switch.notify", t);
        t = Core.TypingTrace.Begin();
        OnDocReplacedRefresh(od);
        Core.TypingTrace.End("hex.switch.refresh", t);
        if (failure is not null) SetStatusMessage(Loc.Get(K.HexSwitchFailed, ("reason", failure.Message)));
        else
        {
            StartDecompilation(od);
            if (od.Path is { } path && (od.IsImageFile || od.Language.Id == "markdown" || OffersSvgModes(od))) _rememberedModes[path] = od.Mode;
            Announce(Loc.Get(K.ViewModeBar, ("mode", ModeName(od, od.Mode))));
        }
        if (activeTab is not null)
        {
            FocusView(activeTab);
            var focusTab = activeTab; // the view has no size and no focus until the first layout
            Dispatcher.UIThread.Post(() => { if (Active == focusTab) FocusView(focusTab); }, DispatcherPriority.Background);
        }
        return failure is null;
    }

    private static bool SourceContentShown(OpenDocument document) => document.Views.All(tab => !tab.JsonShown && !tab.TableShown && !tab.StructureShown);
}
