using Avalonia.Threading;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Text;
using NksHub.Textida.AvaloniaEditAdapter;
using NksHub.Textida.Core;
using NksHub.Textida.Core.Csv;
using NksHub.Textida.Core.Documents;
using NksHub.Textida.Core.Encodings;
using NksHub.Textida.Core.History;
using NksHub.Textida.Core.Hex;
using NksHub.Textida.Core.Journal;
using NksHub.Textida.Core.Syntax;
using NksHub.Textida.Core.Tools;
using NksHub.Textida.Workbench.Settings;

namespace NksHub.Textida.App.Editing;

/// <summary>
/// One document of the app: the <see cref="Document"/> (bytes, revision, undo), what the UI knows about it (language mode,
/// how the encoding was guessed, line ending summary) and the views that show it. Views of one document share the text,
/// the revision and the undo history because they all sit on the same <see cref="Document"/>.
/// </summary>
internal sealed class OpenDocument : IDisposable
{
    internal const int SampleBytes = 1 << 20;
    private const int EolBlockChars = 1 << 14;

    /// <summary>Where saves and changes from outside are recorded; set once by the app, null leaves documents without history.</summary>
    public static FileHistory? History { get; set; }

    private static int _untitled;
    private HistoryRecorder? _recorder;

    /// <summary>Raised on the UI thread when a revision could not be written (for example the disk is full).</summary>
    public event Action<HistoryRecordResult>? HistoryProblem;
    private readonly DispatcherTimer _eolTimer;
    private Document _doc;
    private EolStats _eol;

    private OpenDocument(Document doc, int number, EncodingGuess? guess, LanguageMode language)
    {
        _doc = doc;
        Number = number;
        Bookmarks = new Bookmarks(doc);
        HexBookmarks = new HexBookmarks(doc);
        Guess = guess;
        Language = language;
        _eolTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _eolTimer.Tick += (_, _) => { _eolTimer.Stop(); RefreshEol(); Changed?.Invoke(); };
        RefreshEol();
        RefreshEditorConfig();
        Hook(doc);
    }

    public Document Doc => _doc;
    /// <summary>The bookmarks of the document; all views show the same ones.</summary>
    public Bookmarks Bookmarks { get; }
    /// <summary>The regions marked in the hex view of the document; they follow the bytes through every edit and are kept in the session.</summary>
    public HexBookmarks HexBookmarks { get; }
    public int Number { get; }
    /// <summary>The link to the string of another document that this document is the text of (P8.9.1); null for every other document.</summary>
    public Core.Fragments.FragmentLink? Fragment { get; set; }
    /// <summary>The document that holds the string of <see cref="Fragment"/>.</summary>
    public OpenDocument? FragmentParent { get; set; }
    public LanguageMode Language { get; private set; }
    /// <summary>The user picked the language; the file name no longer decides it, also after a reload or a save under another name.</summary>
    public bool LanguageChosen { get; private set; }
    /// <summary>Raised when <see cref="Language"/> changed, so the views choose another grammar.</summary>
    public event Action? LanguageChanged;
    /// <summary>The rules that give the lines of this document their level while its language is log; the defaults until the user picks others.</summary>
    public LogLevelRules LogLevels { get; private set; } = LogLevelRules.Default;
    /// <summary>The name of the level rules in use, shown in the confirmation when the user picked them.</summary>
    public string LogLevelsName { get; private set; } = "";
    /// <summary>Raised when <see cref="LogLevels"/> changed, so the views color the lines again.</summary>
    public event Action? LogLevelsChanged;
    /// <summary>The expression of the live log view whose matches get a background; null when the view has none.</summary>
    public System.Text.RegularExpressions.Regex? LogHighlight { get; private set; }
    /// <summary>Raised when <see cref="LogHighlight"/> changed, so the views mark the lines again.</summary>
    public event Action? LogHighlightChanged;

    /// <summary>Sets the highlight expression of the log view; empty or null clears it. Throws <see cref="ArgumentException"/> for an expression that is not a valid regular expression.</summary>
    public void SetLogHighlight(string? expression, TimeSpan matchTimeout)
    {
        LogHighlight = string.IsNullOrWhiteSpace(expression)
            ? null
            : new System.Text.RegularExpressions.Regex(expression, System.Text.RegularExpressions.RegexOptions.CultureInvariant, matchTimeout);
        LogHighlightChanged?.Invoke();
    }

    /// <summary>The document is shown in log mode: lines are colored by level and the log commands apply.</summary>
    public bool IsLog => Language.Id == LanguageModes.LogId;

    public void SetLogLevels(LogLevelRules rules, string name)
    {
        LogLevels = rules;
        LogLevelsName = name;
        LogLevelsChanged?.Invoke();
    }

    /// <summary>The view the user was in last; the first one when none was active yet.</summary>
    public DocTab? LastView => Views.MaxBy(v => v.ActivatedAt);

    /// <summary>How the encoding was chosen when the file was read; null for new documents and after an explicit choice.</summary>
    public EncodingGuess? Guess { get; private set; }
    public Guid? JournalId { get; set; }
    /// <summary>Indentation detected from the content of the file when it was opened; replaces the configured one for this document.</summary>
    public IndentSettings? IndentOverride { get; set; }
    public AutosaveService? Autosave { get; set; }
    /// <summary>The save that runs on a worker now (the hex view, or text in paged mode), with what the app does after it; null when none. Closing the tab or the window waits for it, because the document cannot be disposed under it.</summary>
    public Task? BackgroundSave { get; set; }
    /// <summary>True from the start of a background save (the copy of the old file included) to the end of its write, so a second save is refused instead of queued.</summary>
    public bool SaveInFlight { get; set; }
    /// <summary>Overrides the interval of the <c>advanced.autosaveIntervalSeconds</c> setting when above zero (tests use it for a short wait).</summary>
    public static TimeSpan AutosaveInterval { get; set; } = TimeSpan.Zero;
    public TaskCompletionSource Closed { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public List<DocTab> Views { get; } = [];

    /// <summary>Raised on the UI thread after every content or state change of the document.</summary>
    public event Action? Changed;
    /// <summary>Raised with the change of the text before <see cref="Changed"/>, so a view can bring its caches up to date before the status bar and the title read them.</summary>
    internal event Action<ChangeSet>? Edited;
    /// <summary>Raised when the whole document was swapped (reload), so views must bind again.</summary>
    public event Action? Replaced;

    /// <summary>Forgets everyone who listens to the events of the document. The window that held it calls this once its views are closed and the document goes to another window, which listens anew.</summary>
    internal void DropListeners() =>
        (Changed, Edited, Replaced, LanguageChanged, LogLevelsChanged, LogHighlightChanged, ExternalChangeDetected, HistoryProblem) = (null, null, null, null, null, null, null, null);

    public AvaloniaEditBackend? TextBackend => _doc.Backend as AvaloniaEditBackend;
    /// <summary>Opened in the paged backend: shown and edited on the paged surface.</summary>
    public bool IsLarge => TextBackend is null && !_switchedForHex;
    public bool ReadOnly => IsResults || (IsVirtual && !_doc.VirtualEditable) || LockedReadOnly || UserReadOnly;
    /// <summary>The user opened the file read only (Open Special); saving is refused until the tab is closed.</summary>
    public bool UserReadOnly { get; set; }

    /// <summary>Set for a tab that shows a file through a converter (PZ.5.2): the file is not this document's path, a save goes back through the converter.</summary>
    public Shell.ConvertedFile? Converted { get; set; }
    /// <summary>The document is a view of data a plugin supplies (P6.2.6): never written to a file, never journaled and not part of the session. Read only unless the plugin made it editable, and then a save goes to the plugin.</summary>
    public bool IsVirtual => _doc.IsVirtual;
    /// <summary>The plugin that supplies this virtual document and what it said about it; null for a virtual document the editor made itself and for every other document.</summary>
    public Services.VirtualBinding? Virtual { get; set; }
    /// <summary>The lock this document holds on its file, or the reason the file opened read only; null for a document without a file.</summary>
    public Core.Files.FileLockResult? Lock { get; set; }
    /// <summary>Another program or another editor window holds the file, so this tab only reads it.</summary>
    public bool LockedReadOnly => Lock is { IsReadOnly: true };
    /// <summary>Set when this document is the local copy of a remote file; the copy knows the server revision it was made from.</summary>
    public Remote.WorkingCopy? RemoteCopy { get; set; }
    /// <summary>Set when this document is a file served by a plugin source (P6.2.1): where it came from and the revision it was read at, which a save is conditional on.</summary>
    public Services.SourceBinding? Source { get; set; }
    /// <summary>The document behind the "Search Results" tab: it has no text of its own, is never saved and never journaled.</summary>
    public bool IsResults { get; private init; }
    /// <summary>The <c>.editorconfig</c> properties of the file; empty for a document without a path. Refreshed by <see cref="RefreshEditorConfig"/>.</summary>
    public EditorConfigResult EditorConfig { get; private set; } = EditorConfigResult.Empty;
    public string? Path => _doc.FilePath;

    /// <summary>Changes worth asking about: modified, and not just a new document nobody typed into.</summary>
    public bool HasUnsavedWork => !IsResults && (!IsVirtual || _doc.VirtualEditable) && _doc.IsModified && (IsVirtual || !(Path is null && _doc.ByteLength == _doc.BomLength));
    public EolStats Eol => _eol;

    /// <summary>The title of a tab with a view of its own other than the search results (a comparison); read again each time the tab strip is drawn, so it follows the language.</summary>
    public Func<string>? TitleOverride { get; set; }

    public string Title => TitleOverride?.Invoke() ?? (IsResults ? Loc.Get(K.ResultsTab) : Path is null ? Loc.Get(K.TabUntitled, ("number", Number)) : System.IO.Path.GetFileName(Path));

    /// <summary>True when the encoding was a guess the user should confirm (status bar marks it).</summary>
    public bool EncodingUncertain => Guess is { IsUncertain: true };

    /// <summary>Size badge for the tab of a large file, like "10 GiB".</summary>
    public string? SizeBadge => Mode == ViewMode.Image ? null : IsHex ? (IsLarge ? "HEX · " + FormatSize(_doc.ByteLength) : "HEX") : IsLarge ? FormatSize(_doc.ByteLength) : null;

    /// <summary>Badge for the tab of a virtual document a plugin supplies: says it is a view of plugin data, and whether it can be edited.</summary>
    public string? VirtualBadge => Virtual is null ? null : Loc.Get(_doc.VirtualEditable ? K.VirtualBadgeEditable : K.VirtualBadgeReadOnly);

    /// <summary>The change from outside that waits for review in this document (P6.1.1); null when there is none.</summary>
    internal NksHub.Textida.App.Services.ReviewState? Review { get; set; }
    /// <summary>How many changes the pending review lists, as of the last time it was built.</summary>
    public int ReviewCount { get; set; }
    public string? ReviewBadge => Review is null ? null : Loc.Get(K.ReviewBadge, ("count", ReviewCount));

    public static string FormatSize(long bytes) => bytes switch
    {
        >= 1L << 30 => $"{bytes / (double)(1L << 30):0.#} GiB",
        >= 1L << 20 => $"{bytes / (double)(1L << 20):0.#} MiB",
        >= 1L << 10 => $"{bytes / (double)(1L << 10):0.#} KiB",
        _ => $"{bytes} B",
    };

    // ---- table ----

    private CsvDialect? _tableDialect;

    /// <summary>How the table views of this document split the text; the delimiter is detected from the start of the text (the file extension when that is unclear) until the user picks one.</summary>
    public CsvDialect TableDialect
    {
        get => _tableDialect ??= DetectTableDialect();
        set => _tableDialect = value;
    }

    private CsvDialect DetectTableDialect()
    {
        var byPath = CsvDialect.ForPath(Path);
        long start = Doc.BomLength, end = Math.Min(Doc.ByteLength, start + PluginLimits.CsvDetectSampleBytes);
        while (end > start && end < Doc.ByteLength && !Doc.IsCharBoundary(end)) end--;
        return end <= start ? byPath : CsvDialect.Detect(Doc.ReadText(new ByteRange(start, end)), byPath, truncated: end < Doc.ByteLength);
    }

    // ---- hex ----

    private static readonly PagedBackendFactory HexBackend = new(startIndexing: false);
    private bool _switchedForHex;

    /// <summary>The bytes of this document sit in the byte backend, which takes any byte anywhere: the hex views and the picture view read them there.</summary>
    public bool IsHex { get; private set; }

    /// <summary>What the tabs of this document show (P3.6.11, P9.3.4). <see cref="ViewMode.Hex"/> and <see cref="ViewMode.Image"/> go with <see cref="IsHex"/>.</summary>
    public ViewMode Mode { get; private set; }

    /// <summary>The mode before the current one, so leaving the hex view goes back to where the user came from.</summary>
    public ViewMode PreviousMode { get; private set; }

    /// <summary>The file starts like a picture the viewer draws; the switcher bar then offers the picture next to the text and the hex view.</summary>
    public bool IsImageFile { get; set; }

    // Both views are read-only virtual documents. Only Text and Hex share byte offsets.
    public string? AssemblyPath { get; private init; }
    private Document? _assemblyBytes;
    private Document? _assemblySource;
    internal bool DecompileStarted { get; set; }
    internal (long Anchor, long Caret, double? Top) OtherAssemblyPosition { get; set; }

    internal static OpenDocument NewAssembly(string path, Document source)
    {
        var od = new OpenDocument(source, 0, null, LanguageModes.ForPath(source.VirtualName))
        {
            AssemblyPath = path, _assemblySource = source, Mode = ViewMode.Decompiled,
        };
        string name = System.IO.Path.GetFileName(path);
        od.TitleOverride = () => od.Mode == ViewMode.Decompiled ? Loc.Get(K.AssemblyTitle, ("name", name)) : name;
        return od;
    }

    /// <summary>The document on screen and, for an assembly, the one behind its other modes.</summary>
    internal IEnumerable<Document> Documents => new[] { _doc, _assemblySource, _assemblyBytes }.OfType<Document>().Distinct();

    private void ChooseAssemblyMode(ViewMode mode)
    {
        var next = mode == ViewMode.Decompiled ? _assemblySource!
            : _assemblyBytes ??= Document.OpenVirtualFile(AssemblyPath!, PagedBackendFactory.Instance, TextCodec.Cp1252);
        if (next != _doc)
        {
            Language = next == _assemblySource ? LanguageModes.ForPath(next.VirtualName) : LanguageModes.Plain;
            LanguageChosen = false;
            BindReplacement(next, null);
        }
        IsHex = mode == ViewMode.Hex;
    }

    /// <summary>
    /// Changes the mode. A mode that shows bytes moves the bytes of a text document to the byte backend (nothing is written, revision, undo and the unsaved state stay), a mode that shows text
    /// moves them back. The caller has closed the views first.
    /// </summary>
    public void ChooseMode(ViewMode mode)
    {
        if (AssemblyPath is not null) ChooseAssemblyMode(mode);
        else if (mode is ViewMode.Hex or ViewMode.Image) EnterHex(); else LeaveHex();
        if (mode != Mode) PreviousMode = Mode;
        Mode = mode;
    }

    private void EnterHex()
    {
        if (IsHex) return;
        if (TextBackend is not null)
        {
            // the paged backend cannot scan UTF-16 or UTF-32 for newlines; the hex view does not need to
            var codec = _doc.Codec;
            _doc.SwitchBackend(HexBackend, codec.Kind is CodecKind.Utf16 or CodecKind.Utf32 ? TextCodec.Cp1252 : null);
            _switchedForHex = true;
        }
        IsHex = true;
    }

    private void LeaveHex()
    {
        if (!IsHex) return;
        if (_switchedForHex)
        {
            _doc.SwitchBackend(AvaloniaEditBackendFactory.Instance);
            _switchedForHex = false;
        }
        IsHex = false;
    }

    // ---- creation ----

    public static OpenDocument New(TextCodec? codec = null)
    {
        codec ??= TextCodec.Utf8;
        var doc = Document.FromBytes(codec.Bom, AvaloniaEditBackendFactory.Instance, new DocumentOptions { Format = codec });
        return new OpenDocument(doc, ++_untitled, null, LanguageModes.Plain);
    }

    /// <summary>An empty document that stands behind a tab with a view of its own (the search results).</summary>
    public static OpenDocument NewResults() =>
        new(Document.FromBytes(ReadOnlyMemory<byte>.Empty, AvaloniaEditBackendFactory.Instance, new DocumentOptions { Format = TextCodec.Utf8 }), 0, null, LanguageModes.Plain) { IsResults = true };

    /// <summary>Wraps a virtual document (see <see cref="Document.CreateVirtual"/>); its name decides the language mode.</summary>
    public static OpenDocument NewVirtual(Document doc) => new(doc, 0, null, LanguageModes.ForPath(doc.VirtualName));

    /// <summary>A document made of the bytes a file source served (P6.2.1): no file of its own; <paramref name="name"/> decides the language mode.</summary>
    public static OpenDocument FromSource(byte[] bytes, string name)
    {
        var guess = EncodingGuesser.Guess(bytes.AsSpan(0, Math.Min(bytes.Length, SampleBytes)), bytes.Length <= SampleBytes);
        var doc = Document.FromBytes(bytes, AvaloniaEditBackendFactory.Instance, new DocumentOptions { Format = guess.Codec });
        return new OpenDocument(doc, 0, guess, LanguageModes.ForPath(name));
    }

    /// <summary>Reads the <c>.editorconfig</c> files that apply to the path of the document again; call it when the document is activated or saved.</summary>
    public void RefreshEditorConfig()
    {
        EditorConfig = Path is { } p ? EditorConfigResolver.Resolve(System.IO.Path.GetFullPath(p), new DiskEditorConfigFiles()) : EditorConfigResult.Empty;
        UpdateSqlDialect();
    }

    // ---- SQL dialect ----

    private string? _sqlChosen;
    private string? _sqlGlobal;

    /// <summary>The dialect that colors and formats this document when it is SQL: the one chosen for the file, else the one of its folder (<c>sql_dialect</c> in <c>.editorconfig</c>), else the global setting.</summary>
    public string SqlDialect { get; private set; } = SqlDialects.Generic;

    /// <summary>The dialect chosen for this file alone; null when none was.</summary>
    public string? SqlDialectChosen => _sqlChosen;

    /// <summary>Chooses the dialect of this file (null takes it back); the views color the file again when the result changes.</summary>
    public void ChooseSqlDialect(string? id)
    {
        _sqlChosen = id;
        UpdateSqlDialect();
    }

    /// <summary>The global dialect (the <c>sql.dialect</c> setting) changed or is read for the first time.</summary>
    public void SetGlobalSqlDialect(string? id)
    {
        _sqlGlobal = id;
        UpdateSqlDialect();
    }

    private void UpdateSqlDialect()
    {
        var next = SqlDialects.Resolve(_sqlChosen, EditorConfig.Get(SqlDialects.FolderProperty), _sqlGlobal);
        if (next == SqlDialect) return;
        SqlDialect = next;
        if (Language.Id == "sql") LanguageChanged?.Invoke();
    }

    /// <summary>A document of the file at <paramref name="path"/> whose bytes were read some other way (a file only an administrator can read): the text is in memory, the path is the file's, and a save goes where the path says.</summary>
    public static OpenDocument FromProtectedBytes(string path, byte[] bytes)
    {
        path = System.IO.Path.GetFullPath(path);
        var guess = EncodingGuesser.Guess(bytes.AsSpan(0, Math.Min(bytes.Length, SampleBytes)), bytes.Length <= SampleBytes);
        var doc = Document.FromBytes(bytes, AvaloniaEditBackendFactory.Instance, new DocumentOptions { Format = guess.Codec });
        doc.BindPath(path);
        return new OpenDocument(doc, 0, guess, LanguageModes.ForPath(path));
    }

    /// <summary>Opens a file; above <paramref name="largeFileBytes"/> (the <c>files.largeFileThreshold</c> setting) it maps the file in the paged backend. Throws <see cref="IOException"/> with a localised message.</summary>
    public static OpenDocument Open(string path, long largeFileBytes, ViewMode mode = ViewMode.Text)
    {
        bool bytes = mode is ViewMode.Hex or ViewMode.Image;
        var (doc, guess) = OpenDocumentOnly(path, largeFileBytes, bytes);
        long t = Core.TypingTrace.Begin();
        var opened = new OpenDocument(doc, 0, guess, LanguageModes.ForPath(doc.FilePath));
        if (bytes) (opened._switchedForHex, opened.IsHex) = (true, true);
        opened.Mode = mode;
        Core.TypingTrace.End("open.document.wrap", t);
        return opened;
    }

    /// <summary>
    /// The <see cref="Document"/> of a file and how its encoding was guessed; used to open and to reload. With <paramref name="bytes"/> the file goes straight to the byte backend, which a picture or a
    /// file shown in hex needs and which reads nothing but the start of the file; text in a UTF-16 or UTF-32 encoding is read as Windows-1252 there, as when a text document switches to hex.
    /// </summary>
    public static (Document Doc, EncodingGuess Guess) OpenDocumentOnly(string path, long largeFileBytes, bool bytes = false)
    {
        path = System.IO.Path.GetFullPath(path);
        try
        {
            long t = Core.TypingTrace.Begin();
            FileSwap.RecoverAbandoned(path);
            var info = new FileInfo(path);
            if (!info.Exists) throw new FileNotFoundException(null, path);
            Core.TypingTrace.End("open.document.recover", t);
            IBackendFactory factory = bytes ? (info.Length <= PluginLimits.ImageViewMaxBytes ? ResidentBytesFactory.Instance : HexBackend) : info.Length > largeFileBytes ? PagedBackendFactory.Instance : AvaloniaEditBackendFactory.Instance;
            t = Core.TypingTrace.Begin();
            var guess = GuessFile(path, info.Length);
            if (bytes && guess.Codec.Kind is CodecKind.Utf16 or CodecKind.Utf32) guess = guess with { Codec = TextCodec.Cp1252 };
            Core.TypingTrace.End("open.document.guess", t);
            t = Core.TypingTrace.Begin();
            try { return (Document.Open(path, factory, new DocumentOptions { Format = guess.Codec, HashInBackgroundAboveBytes = PluginLimits.OpenHashInBackgroundBytes }), guess); }
            catch (NotSupportedException) when (factory is PagedBackendFactory)
            {
                throw new IOException(Loc.Get(K.ErrorOpenLargeEncoding, ("path", path), ("encoding", guess.Codec.Name)));
            }
            finally { Core.TypingTrace.End("open.document.core", t); }
        }
        catch (Exception e) when (e is UnauthorizedAccessException or IOException or System.Security.SecurityException)
        {
            throw new IOException(e is IOException io && io.Message.Contains(path, StringComparison.Ordinal) ? io.Message : Loc.Get(K.ErrorOpenFailed, ("path", path), ("reason", e.Message)), e);
        }
    }

    private static EncodingGuess GuessFile(string path, long length)
    {
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        var sample = new byte[(int)Math.Min(length, SampleBytes)];
        fs.ReadExactly(sample);
        return EncodingGuesser.Guess(sample, length <= SampleBytes);
    }

    /// <summary>Wraps a document the journal rebuilt after a crash or a clean exit; the journal already tracks it.</summary>
    public static OpenDocument FromRecovered(RecoveredDocument recovered, int? numberHint = null)
    {
        var doc = recovered.Document!;
        int number = 0;
        if (recovered.Path is null)
        {
            number = numberHint is > 0 ? numberHint.Value : _untitled + 1;
            _untitled = Math.Max(_untitled, number);
        }
        return new OpenDocument(doc, number, null, LanguageModes.ForPath(doc.FilePath)) { JournalId = recovered.DocId };
    }

    // ---- state ----

    private void Hook(Document doc)
    {
        doc.Changed += OnDocChanged;
        doc.Saved += OnSaved;
        doc.ExternalChangeDetected += OnExternalChange;
        // a file of the paged backend is read from disk like any other: up to the size limit of the history, as a whole copy first and then as patches
        _recorder = History is { } history ? new HistoryRecorder(history, doc, (_, result) => Dispatcher.UIThread.Post(() => HistoryProblem?.Invoke(result))) : null;
    }

    private void Unhook(Document doc)
    {
        doc.Changed -= OnDocChanged;
        doc.Saved -= OnSaved;
        doc.ExternalChangeDetected -= OnExternalChange;
        _recorder?.Dispose();
        _recorder = null;
        doc.StopWatching();
        _watching = null;
    }

    private string? _watching;

    /// <summary>Raised on the UI thread when the file of the document changed on disk behind the app.</summary>
    public event Action<ExternalChange>? ExternalChangeDetected;

    private void OnExternalChange(object? sender, ExternalChange change) =>
        Dispatcher.UIThread.Post(() => ExternalChangeDetected?.Invoke(change));

    /// <summary>Starts watching the file of a named document (again after the path changed).</summary>
    public void EnsureWatching()
    {
        if (_doc.FilePath is not { } path || string.Equals(_watching, path, StringComparison.Ordinal)) return;
        // a folder the account cannot list (the file of a protected path was read by a helper) is not watched; the next save still looks at the file
        try { _doc.StartWatching(); }
        catch (Exception e) when (e is ArgumentException or UnauthorizedAccessException or IOException) { return; }
        _watching = path;
    }

    private void OnDocChanged(object? sender, DocumentChangedEventArgs e)
    {
        Edited?.Invoke(e.Change);
        // another reading of the same bytes has other line endings: never show those of the old one, not even for the typing pause
        if (e.Change.Kind == ChangeKind.View) { _eolTimer.Stop(); RefreshEol(); }
        else if (e.Change.TouchesLineBreaks && !_eolTimer.IsEnabled) _eolTimer.Start();
        Changed?.Invoke();
    }

    private void OnSaved(object? sender, EventArgs e)
    {
        RefreshEditorConfig();
        if (!LanguageChosen) SetLanguage(LanguageModes.ForPath(Path));
        Changed?.Invoke();
    }

    public void NotifyChanged() => Changed?.Invoke();

    /// <summary>Sets the language by the user's choice; it wins over the one the file name gives.</summary>
    public void ChooseLanguage(LanguageMode mode)
    {
        LanguageChosen = true;
        SetLanguage(mode);
    }

    /// <summary>Drops the user's choice of the language; the file name decides it again.</summary>
    public void ResetLanguage()
    {
        LanguageChosen = false;
        SetLanguage(LanguageModes.ForPath(Path));
    }

    private void SetLanguage(LanguageMode mode)
    {
        if (ReferenceEquals(Language, mode)) return;
        Language = mode;
        LanguageChanged?.Invoke();
    }

    /// <summary>Recomputes the line ending summary now instead of after the typing pause.</summary>
    public void FlushEol()
    {
        if (_disposed) return; // a completion posted from the index pool thread can arrive after the tab closed
        _eolTimer.Stop();
        RefreshEol();
        Changed?.Invoke();
    }

    private void RefreshEol()
    {
        long t = Core.TypingTrace.Begin();
        RefreshEolCore();
        Core.TypingTrace.End("od.refreshEol", t);
    }

    private void RefreshEolCore()
    {
        if (TextBackend is { } text)
        {
            // block by block: the whole text as one string would double the memory of a large document at every pause in typing
            var scanner = new Core.Encodings.EolScanner();
            var d = text.TextDocument;
            for (int at = 0; at < d.TextLength; at += EolBlockChars) scanner.Add(d.GetText(at, Math.Min(EolBlockChars, d.TextLength - at)));
            _eol = scanner.Finish();
        }
        else if (WatchIndex(_doc.Backend as PagedBackend) is { } paged && paged.TryGetEolStats(out var counted))
        {
            _eol = counted;
        }
        else
        {
            // the index is not complete yet: the first block stands in until OnIndexProgress refreshes it
            var head = new byte[(int)Math.Min(_doc.ByteLength, 64 * 1024)];
            int n = _doc.Read(0, head);
            var complete = _doc.Codec.CompleteLength(head.AsSpan(0, n));
            _eol = Core.Encodings.Eol.Analyze(_doc.Codec.GetString(head.AsSpan(0, complete)));
        }
    }

    private PagedDocument? _indexWatch;

    /// <summary>Follows the line index of the paged document under this one (it changes with the backend), subscribing before the caller looks at the index so a completion is not missed.</summary>
    private PagedDocument? WatchIndex(PagedBackend? backend)
    {
        var paged = backend?.Paged;
        if (ReferenceEquals(paged, _indexWatch)) return paged;
        if (_indexWatch is not null) _indexWatch.IndexProgress -= OnIndexProgress;
        _indexWatch = paged;
        if (paged is not null) paged.IndexProgress += OnIndexProgress;
        return paged;
    }

    // raised on a pool thread; Source state is safe to read there, the document is not
    private void OnIndexProgress(object? sender, EventArgs e)
    {
        if (_indexWatch?.Source.LineIndexState.Complete == true) Dispatcher.UIThread.Post(FlushEol);
    }

    /// <summary>The line ending the text the user types gets: the configured one, else the one the document already uses.</summary>
    public string NewLine(EolStyle? configured) => Core.Encodings.Eol.ForNewLine(_eol, configured, OperatingSystem.IsWindows() ? EolStyle.CrLf : EolStyle.Lf);

    public void SetEncodingChosen() => Guess = null;

    /// <summary>The file was renamed or moved on disk: the document, its tabs and its journal follow it, with text, undo history and unsaved changes intact.</summary>
    public void MoveTo(string newPath)
    {
        bool derived = Path is { } old && Language.Id == LanguageModes.ForPath(old).Id;
        _doc.MoveTo(newPath);
        if (derived) Language = LanguageModes.ForPath(newPath);
        EnsureWatching();
        Changed?.Invoke();
    }

    /// <summary>Replaces the document by a freshly opened one (reload). Views bind again through <see cref="Replaced"/>.</summary>
    public void Replace(Document next, EncodingGuess? guess = null)
    {
        var old = _doc;
        BindReplacement(next, guess);
        Replaced?.Invoke();
        old.Dispose();
        EnsureWatching();
        Changed?.Invoke();
    }

    private void BindReplacement(Document next, EncodingGuess? guess)
    {
        Unhook(_doc);
        WatchIndex(null);
        _doc = next;
        Bookmarks.Rebind(next);
        HexBookmarks.Rebind(next);
        Hook(next);
        Guess = guess;
        RefreshEol();
    }

    private bool _disposed;

    public void Dispose()
    {
        _disposed = true;
        if (_indexWatch is not null) _indexWatch.IndexProgress -= OnIndexProgress;
        _indexWatch = null;
        _eolTimer.Stop();
        Autosave?.Dispose();
        Lock?.Dispose();
        Unhook(_doc);
        HexBookmarks.Dispose();
        if (_assemblyBytes != _doc) _assemblyBytes?.Dispose();
        if (_assemblySource != _doc) _assemblySource?.Dispose();
        _doc.Dispose();
    }
}
