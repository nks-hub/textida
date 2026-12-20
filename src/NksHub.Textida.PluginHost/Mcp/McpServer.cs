using System.Text.Json;
using NksHub.Textida.PluginHost.Documents;
using NksHub.Textida.Rpc;

namespace NksHub.Textida.PluginHost.Mcp;

/// <summary>Limits and hooks of the MCP server. Sizes and counts are owner decisions, so none of them has a default.</summary>
public sealed record McpServerOptions
{
    /// <summary>The document API every tool goes through, so grants, hidden <c>.env</c> values, revisions and the call log are the ones plugins have.</summary>
    public required DocumentApi Documents { get; init; }
    public required ProposalLedger Proposals { get; init; }
    public required RpcLimits Limits { get; init; }
    public required string ServerName { get; init; }
    public required string ServerVersion { get; init; }
    /// <summary>Longest text one tool result may hold, in UTF-16 code units; a longer one is refused and the assistant is told to narrow the request.</summary>
    public required int MaxResultChars { get; init; }
    /// <summary>Most bytes <c>editor_read_range</c> returns.</summary>
    public required int MaxRangeBytes { get; init; }
    /// <summary>Most matches, log lines or symbols one tool call returns.</summary>
    public required int MaxItems { get; init; }
    /// <summary>Bytes of text around a match in a search result.</summary>
    public required int SnippetBytes { get; init; }
    /// <summary>Longest log line returned, in UTF-16 code units.</summary>
    public required int MaxLineChars { get; init; }
    /// <summary>Most proposals that may wait for the decision of the user at once; a further one is refused until the user decides on one.</summary>
    public required int MaxPendingProposals { get; init; }
    /// <summary>Name of a document for the assistant (the tab title); the file name is used when this is missing or answers null.</summary>
    public Func<Guid, string?>? TitleOf { get; init; }
    /// <summary>
    /// Whether the client of this name (from its <c>clientInfo</c>; <see cref="McpServer.UnknownClient"/> when it gave none) may use the editor. A client that is not allowed sees no tools and every call
    /// of it is refused. Null: every client is allowed (tests, and the connections of the /ide bridge, which the user switched on and which prove themselves with a token).
    /// </summary>
    public Func<string, bool>? ClientGate { get; init; }
    /// <summary>Makes sure an outline of the live text exists before it is read (indexes the tab).</summary>
    public Func<Guid, CancellationToken, Task>? EnsureOutline { get; init; }
    /// <summary>The tools plugins offer now; asked at every list and every call, so a permission the user took back is gone at once.</summary>
    public Func<IReadOnlyList<McpPluginTool>>? PluginTools { get; init; }
}

/// <summary>A command of a plugin offered as a tool. <paramref name="Run"/> gets the arguments the assistant gave and answers with the text of the result; it throws <see cref="McpToolRefusedException"/> to tell the assistant why it cannot.</summary>
public sealed record McpPluginTool(string Name, string Title, string Description, string InputSchema, bool ReadOnly, Func<JsonElement, CancellationToken, Task<string>> Run);

/// <summary>A plugin tool cannot do what was asked; the assistant reads the message in the result.</summary>
public sealed class McpToolRefusedException(string message) : Exception(message);

/// <summary>What a tool is, for the list the user sees when the server is switched on.</summary>
public sealed record McpToolInfo(string Name, string Title, string Description, bool ReadOnly);

/// <summary>
/// The editor as an MCP server. The protocol is the current revision (2026-07-28: no handshake, every request carries its version in <c>_meta</c>) and, for clients that
/// still open with <c>initialize</c>, the 2025-11-25 handshake. Tools reach documents only through <see cref="DocumentApi"/> as the client <see cref="ClientId"/>:
/// a tab the user has not shared is not listed and cannot be read, and a revoked grant stops the request that is running.
/// </summary>
public sealed class McpServer
{
    /// <summary>The id the assistant has in the permission model and the call log.</summary>
    public const string ClientId = "mcp";
    /// <summary>The name a client has for the permissions of clients when it said none.</summary>
    public const string UnknownClient = "(unknown)";
    public const string ModernVersion = "2026-07-28";
    public const string LegacyVersion = "2025-11-25";
    /// <summary>Largest range <c>editor_read_bytes</c> returns.</summary>
    public const int MaxReadBytes = 64 * 1024;

    private readonly object _gate = new();
    private readonly HashSet<string> _disabled = [];
    private readonly List<McpSession> _sessions = [];

    public McpServer(McpServerOptions options)
    {
        if (options.MaxResultChars < 1 || options.MaxRangeBytes < 1 || options.MaxItems < 1 || options.SnippetBytes < 1 || options.MaxLineChars < 1 || options.MaxPendingProposals < 1)
            throw new ArgumentException("Every MCP limit must be positive.", nameof(options));
        Options = options;
    }

    internal McpServerOptions Options { get; }

    /// <summary>The set of tools changed (the user switched one on or off).</summary>
    public event Action? ToolsChanged;

    public static IReadOnlyList<McpToolInfo> AllTools { get; } = [.. McpTools.All.Select(t => new McpToolInfo(t.Name, t.Title, t.Description, t.ReadOnly))];

    /// <summary>The built-in tools and the tools plugins offer now, switched on or off.</summary>
    public IReadOnlyList<McpToolInfo> CurrentTools() =>
        [.. AllTools, .. (Options.PluginTools?.Invoke() ?? []).Where(t => McpTools.Find(t.Name) is null).Select(t => new McpToolInfo(t.Name, t.Title, t.Description, t.ReadOnly))];

    /// <summary>Names of the tools the user switched off, built-in or of plugins; a plugin tool keeps its state while the plugin is away.</summary>
    public IReadOnlyList<string> DisabledTools()
    {
        lock (_gate) return [.. _disabled.Order(StringComparer.Ordinal)];
    }

    /// <summary>Switches off the tools the user switched off in an earlier run, before any client connects; names of tools that are not offered now are kept for when they are.</summary>
    public void RestoreDisabled(IEnumerable<string> tools)
    {
        lock (_gate) _disabled.UnionWith(tools);
    }

    public bool IsEnabled(string tool)
    {
        if (McpTools.Find(tool) is null && !IsPluginTool(tool)) return false;
        lock (_gate) return !_disabled.Contains(tool);
    }

    public void SetEnabled(string tool, bool enabled)
    {
        if (McpTools.Find(tool) is null && !IsPluginTool(tool)) throw new ArgumentException($"There is no tool '{tool}'.", nameof(tool));
        lock (_gate)
        {
            if (!(enabled ? _disabled.Remove(tool) : _disabled.Add(tool))) return;
        }
        ToolsChanged?.Invoke();
        foreach (var session in Sessions()) session.ToolsListChanged();
    }

    /// <summary>The permission of a client changed: every connection hears that its list of tools changed.</summary>
    public void ClientsChanged()
    {
        foreach (var session in Sessions()) session.ToolsListChanged();
    }

    /// <summary>Ends the connections of the client of this name (the user took its permission away).</summary>
    public void DisconnectClient(string name)
    {
        foreach (var session in Sessions().Where(s => string.Equals(s.ClientName, name, StringComparison.Ordinal))) session.Close();
    }

    /// <summary>The names the connected clients gave.</summary>
    public IReadOnlyList<string> ConnectedClients()
    {
        lock (_gate) return [.. _sessions.Select(s => s.ClientName).Where(n => n is not null).Select(n => n!).Distinct()];
    }

    public event Action? ConnectionsChanged;

    public int ConnectionCount
    {
        get { lock (_gate) return _sessions.Count; }
    }

    private McpSession[] Sessions()
    {
        lock (_gate) return [.. _sessions];
    }

    /// <summary>Serves one client until it closes the stream, <paramref name="cancellation"/> fires or <see cref="CloseAll"/> is called.</summary>
    public Task ServeAsync(Stream input, Stream output, CancellationToken cancellation = default) => ServeAsync(input, output, null, cancellation);

    /// <summary>As above for a client with a <paramref name="peer"/>: tools of its own and notifications the editor sends it.</summary>
    internal async Task ServeAsync(Stream input, Stream output, McpPeer? peer, CancellationToken cancellation)
    {
        var session = new McpSession(this, peer);
        peer?.Attach(session);
        await using var rpc = new JsonRpcDispatcher(input, output, RpcProtocols.Mcp, Options.Limits, session);
        session.Attach(rpc);
        lock (_gate) _sessions.Add(session);
        try
        {
            ConnectionsChanged?.Invoke();
            using var stop = cancellation.Register(() => _ = rpc.DisposeAsync().AsTask());
            await rpc.Completion.ConfigureAwait(false);
        }
        finally
        {
            lock (_gate) _sessions.Remove(session);
            ConnectionsChanged?.Invoke();
        }
    }

    /// <summary>Ends every connection (the user switched the server off).</summary>
    public void CloseAll()
    {
        foreach (var session in Sessions()) session.Close();
    }

    internal IReadOnlyList<McpToolDefinition> EnabledTools()
    {
        lock (_gate) return [.. McpTools.All.Concat(PluginDefinitions()).Where(t => !_disabled.Contains(t.Name))];
    }

    internal McpToolDefinition? FindEnabled(string name)
    {
        lock (_gate) return _disabled.Contains(name) ? null : McpTools.Find(name) ?? PluginDefinitions().FirstOrDefault(t => t.Name == name);
    }

    private bool IsPluginTool(string name) => McpTools.Find(name) is null && (Options.PluginTools?.Invoke() ?? []).Any(t => t.Name == name);

    /// <summary>The tools of plugins as definitions of the server; a name that a built-in tool has is not offered.</summary>
    private IEnumerable<McpToolDefinition> PluginDefinitions() =>
        (Options.PluginTools?.Invoke() ?? []).Where(t => McpTools.Find(t.Name) is null).Select(t => new McpToolDefinition(t.Name, t.Title, t.Description, t.InputSchema, t.ReadOnly, async (context, args) =>
        {
            try { return await t.Run(args, context.Cancellation).ConfigureAwait(false); }
            catch (McpToolRefusedException e) { throw new ToolFailure(e.Message); }
        }));

    internal static string Instructions =>
        "Textida is a text editor. Only the tabs the user shared with you are visible; editor_list_documents lists them, editor_get_selection tells where the user's cursor and selection are. " +
        "Positions are byte offsets of a revision of the document: a read or a change names the revision it was made for, and a change for a revision that is no longer current is refused. " +
        "You never write to a document: editor_prepare_changes and editor_prepare_byte_changes put a proposal in front of the user, who sees it as a diff and decides; read the outcome with editor_get_change_status. " +
        "Values of .env files are shown as * unless the user allowed them for that tab.";
}
