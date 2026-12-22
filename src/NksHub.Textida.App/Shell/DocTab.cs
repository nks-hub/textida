using Avalonia;
using Avalonia.Controls;
using NksHub.Textida.Core.Csv;
using NksHub.Textida.Core.Documents;
using NksHub.Textida.Core.Secrets;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Text;

namespace NksHub.Textida.App.Shell;

/// <summary>
/// A tab: one view of an <see cref="OpenDocument"/> in a <see cref="TabGroup"/>. Two tabs of one document are the two views of a split;
/// they show the same revision and share the undo history because they share the document.
/// </summary>
internal sealed partial class DocTab
{
    private readonly ContentControl _barSlot = new() { [DockPanel.DockProperty] = Dock.Top };

    public DocTab(OpenDocument doc, EditorOptions options, Control? custom = null)
    {
        Doc = doc;
        Custom = custom;
        if (custom is null && doc.IsHex) Hex = new HexView(doc, options);
        else if (custom is null && doc.IsLarge) Paged = new PagedTextView(doc, options);
        else if (custom is null) Surface = new EditorSurface(doc, options);
        Root = new DockPanel { Children = { _barSlot } };
        if ((Surface is not null || Paged is not null) && (OperatingSystem.IsWindows() || OperatingSystem.IsMacOS()))
        {
            _automation = Surface?.CreateAutomationHost() ?? Paged!.CreateAutomationHost();
            _automation[DockPanel.DockProperty] = Dock.Top;
            Root.Children.Add(_automation);
        }
        if (custom is null && ((IMinimapHost?)Surface ?? Paged) is { } host)
        {
            Minimap = new Minimap(doc, host) { IsVisible = options.Minimap, [DockPanel.DockProperty] = Dock.Right };
            Root.Children.Add(Minimap);
        }
        Root.Children.Add(View);
        Syntax?.TrackVisibility(View);
        doc.Views.Add(this);
    }

    /// <summary>The reduced picture of the text at the right edge; null for a tab without a text surface.</summary>
    public Minimap? Minimap { get; }

    private readonly EditorAutomationHost? _automation;

    /// <summary>The name of the editor follows the interface language; the native accessibility element is told.</summary>
    public void RefreshAutomationLabel() => _automation?.LabelChanged();

    /// <summary>Raised when the tab is closed, before its views are released.</summary>
    public event Action? ViewClosed;

    /// <summary>Releases what the view holds outside the visual tree.</summary>
    public void Close()
    {
        ViewClosed?.Invoke();
        Table?.Dispose();
        Json?.Dispose();
        Structure?.Dispose();
        SidePreview?.Dispose();
        SidePicture?.Dispose();
        if (Custom is ImageView or MarkdownPreview) ((IDisposable)Custom).Dispose();
        Minimap?.Dispose();
        Syntax?.Dispose();
        _automation?.Dispose();
        Surface?.Detach();
    }

    /// <summary>The syntax colors of the view (null for tabs that show no document text); <see cref="SyntaxFeeder.Pending"/> tells that they are not complete yet.</summary>
    public SyntaxFeeder? Syntax => Surface?.Syntax ?? Paged?.Syntax;

    /// <summary>Grows with every activation of a tab; 0 for one that was never active.</summary>
    public long ActivatedAt { get; private set; }

    private static long s_activations;

    public void MarkActive() => ActivatedAt = ++s_activations;

    /// <summary>The selections as bytes of the document, in a text, paged or hex view; null in a view that has none.</summary>
    public SelectionSet? ByteSelections() => Surface?.ByteSelections() ?? Paged?.AllCarets() ?? Hex?.ByteSelections();

    public OpenDocument Doc { get; }
    public EditorSurface? Surface { get; }
    public PagedTextView? Paged { get; }
    /// <summary>The hex view; null for a text or paged view.</summary>
    public HexView? Hex { get; }
    /// <summary>The AvaloniaEdit surface; null for a paged (large) view.</summary>
    public EditorSurface? Editor => Surface;
    /// <summary>The table view of the document in this tab; null until it was shown once. It lies over the text view while <see cref="TableShown"/>.</summary>
    public CsvView? Table { get; private set; }
    public bool TableShown => Table is { } t && Root.Children.Contains(t);
    public Control View => (Control?)Surface ?? (Control?)Paged ?? (Control?)Hex ?? Custom!;
    /// <summary>The content of a tab that is not a text view (the search results); null for a document tab.</summary>
    public Control? Custom { get; }
    public DockPanel Root { get; }
    public TabGroup? Group { get; set; }

    /// <summary>Header state last drawn, so a keystroke does not rebuild the strip.</summary>
    public string HeaderState { get; set; } = "";

    /// <summary>The values in the file are secrets, whether or not this view shows them.</summary>
    public bool IsSecretFile => SecretValues.IsSecretFile(Doc.Doc.SecretsPath);

    /// <summary>The values of a secrets file are hidden in this tab, in the text, the paged or the hex view.</summary>
    public bool SecretsHidden => Surface?.SecretsHidden ?? Paged?.SecretsHidden ?? Hex?.SecretsHidden ?? false;

    /// <summary>The user showed the values of a secrets file in this tab.</summary>
    public bool SecretsRevealed => Surface?.SecretsRevealed ?? Paged?.SecretsRevealed ?? Hex?.SecretsRevealed ?? false;

    /// <summary>Shows or hides the values of this tab again; false for a tab without a text or byte view.</summary>
    public bool ToggleSecrets()
    {
        if (Surface is { } surface) surface.ToggleSecrets();
        else if (Paged is { } paged) paged.ToggleSecrets();
        else if (Hex is { } hex) hex.ToggleSecrets();
        else return false;
        return true;
    }

    /// <summary>The name of the file may have changed or the setting of the secret files did: the views look again at whether their values are hidden.</summary>
    public void RefreshSecrets()
    {
        Surface?.RefreshSecretsState();
        Paged?.RefreshSecretsState();
        Hex?.RefreshSecretsState();
        if (Custom is GitChangesView review) _ = review.ReloadAsync();
        if (Custom is SearchResultsView results) results.RefreshSecrets();
    }

    public string? Path => Doc.Path;
    public string Title => Doc.Title;
    internal bool IsPinned { get; set; }
    internal bool IsPreview { get; set; }
    internal string? FolderHint { get; set; }
    internal string DisplayTitle => FolderHint is null ? Title : $"{Title} · {FolderHint}";
    internal string AccessibleTitle
    {
        get
        {
            string label = IsPinned ? Loc.Get(K.TabPinnedName, ("title", DisplayTitle))
                : IsPreview ? Loc.Get(K.TabPreviewName, ("title", DisplayTitle)) : DisplayTitle;
            return Doc.HasUnsavedWork ? Loc.Get(K.TabModifiedName, ("title", label)) : label;
        }
    }
    public TaskCompletionSource Closed => Doc.Closed;

    /// <summary>
    /// Shows the document as a table over the text view, or the text view again. Both read the same document, so nothing is converted and the
    /// text view stays as it was; only one of them is on screen.
    /// </summary>
    public void ShowTable(bool on, EditorOptions options, ByteRange? region = null, CsvDialect? dialect = null)
    {
        if (on == TableShown && region is null) return;
        if (on)
        {
            if (JsonShown) ShowJson(false, options);
            if (region is not null || Table?.IsRegion == true)
            {
                if (TableShown) Root.Children.Remove(Table!);
                Table?.Dispose();
                Table = new CsvView(Doc, options, region, dialect);
            }
            Table ??= new CsvView(Doc, options);
            if (!TableShown) Root.Children.Add(Table);
        }
        else
        {
            Root.Children.Remove(Table!);
            if (Table!.IsRegion)
            {
                Table.Dispose();
                Table = null;
            }
        }
        View.IsVisible = !on;
        if (Minimap is { } minimap) minimap.IsVisible = !on && options.Minimap;
        _automation?.IsVisible = !on;
    }

    /// <summary>The formatted JSON view of the document (P3.1.14); null until it was shown once. It lies over the text view while <see cref="JsonShown"/>.</summary>
    public JsonPrettyView? Json { get; private set; }
    public bool JsonShown => Json is { } j && Root.Children.Contains(j);

    /// <summary>True while a view lies over the text view (the table or the formatted JSON), so the commands of the text view do not reach the hidden one.</summary>
    public bool OverlayShown => TableShown || JsonShown
        || StructureShown && (structureSplit is null || !sourceOwnsSplitCommands);

    /// <summary>Shows the formatted JSON view over the text view, or the text view again; the outline is kept while the tab lives, so a second switch is instant.</summary>
    public void ShowJson(bool on, EditorOptions options)
    {
        if (on == JsonShown) return;
        if (on)
        {
            if (TableShown) ShowTable(false, options);
            Json ??= new JsonPrettyView(Doc, options);
            Root.Children.Add(Json);
        }
        else Root.Children.Remove(Json!);
        View.IsVisible = !on;
        if (Minimap is { } minimap) minimap.IsVisible = !on && options.Minimap;
        _automation?.IsVisible = !on;
    }

    /// <summary>Releases the formatted view, which reads the document it was made for (a reload swaps the document); the text view is shown again.</summary>
    public void DropJson(EditorOptions options)
    {
        if (Json is null) return;
        ShowJson(false, options);
        Json.Dispose();
        Json = null;
    }

    /// <summary>The rendered page beside the editor in the editing mode of a Markdown file (P9.3.4); null in every other mode.</summary>
    public MarkdownPreview? SidePreview { get; private set; }

    /// <summary>The drawn picture beside the editor in the editing mode of an SVG file (P9.3.5); null in every other mode.</summary>
    public ImageView? SidePicture { get; private set; }

    /// <summary>Show the rendered page or picture next to its source. Stack Markdown panes when the source would be too narrow.</summary>
    public void ShowSidePreview(Control preview)
    {
        SidePreview = preview as MarkdownPreview;
        SidePicture = preview as ImageView;
        var host = new Border
        {
            Child = preview, MinWidth = SidePreview is null ? 200 : 0, Width = 420,
            [DockPanel.DockProperty] = Dock.Right
        };
        host.Classes.Add("splitpreview");
        Root.SizeChanged += (_, e) => ArrangePreview(e.NewSize);
        Root.Children.Insert(Root.Children.IndexOf((Control?)Minimap ?? View), host);

        void ArrangePreview(Size size)
        {
            if (SidePreview is null)
            {
                host.Width = Math.Max(200, size.Width / 2);
                return;
            }

            // Keep each pane usable when the project tree or the outline takes part of the window.
            bool stacked = size.Width < 420 || (size.Width < 720 && size.Height >= 440);
            DockPanel.SetDock(host, stacked ? Dock.Bottom : Dock.Right);
            host.Width = stacked ? double.NaN : Math.Floor(size.Width / 2);
            host.Height = stacked ? Math.Floor(size.Height / 2) : double.NaN;
            host.BorderThickness = stacked ? new Thickness(0, 1, 0, 0) : new Thickness(1, 0, 0, 0);
            if (Minimap is { } map)
                map.MaxWidth = size.Width < 1050 ? 0 : Math.Min(Minimap.LogicalWidth, size.Width - 1000);
        }
    }

    public void ShowBar(Control? bar) => _barSlot.Content = bar;
    public Control? Bar => _barSlot.Content as Control;

    /// <summary>The switcher bar of the view mode (P3.6.11, P9.3.4), above the other bars; null for a tab that has no modes.</summary>
    public void ShowModeBar(ViewModeBar? bar)
    {
        ModeBar = bar;
        if (Group?.Active == this) Group.Row.Modes = bar;
    }

    public ViewModeBar? ModeBar { get; private set; }

    /// <summary>1-based line and column; for a paged view whose line index is not complete yet the first line on screen.</summary>
    public (long Line, long Column) CaretPosition()
    {
        if (Surface is { } s) return s.CaretLineColumn();
        if (Hex is not null) return (1, 1);
        return Paged is { } p ? (p.CaretLineColumn() is { } c ? (c.Line + 1, c.Column + 1) : (p.TopLine + 1, 1)) : (1, 1);
    }

    /// <summary>False when a paged view cannot find the line yet because its index does not reach it. Only a paged view takes the one-based UTF-16 <paramref name="column"/>.</summary>
    public bool GoToLine(int line, long column = 1)
    {
        if (Surface is { } s) s.GoToLine(line);
        else if (Paged is { } p) return p.GoToLine(line, column);
        return true;
    }
}
