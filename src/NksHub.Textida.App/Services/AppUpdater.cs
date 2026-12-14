using System.Diagnostics;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;

namespace NksHub.Textida.App.Services;

/// <summary>The one build the signed feed offers: <paramref name="Url"/> may be relative to the feed; <paramref name="Sha256"/> is hex, <paramref name="Size"/> in bytes.</summary>
internal sealed record UpdateRelease(string Version, string Rid, string Url, string Sha256, long Size);

internal enum UpdateError { NotConfigured, Network, BadFeed, BadSignature, WrongSystem, BadPackage, NoPrevious, StillRunning }

internal sealed class UpdateException(UpdateError error, string message, Exception? inner = null) : Exception(message, inner)
{
    public UpdateError Error { get; } = error;
}

/// <summary>
/// The ECDSA P-256 feed covers each package's size and SHA-256. Packages are staged next to the installation and switched after the editor exits.
/// Windows uses its installer; macOS and Linux exchange directories atomically. The old version stays in <c>Textida.previous</c>.
/// </summary>
internal sealed partial class AppUpdater(HttpClient http, string feedUrl, string publicKeyBase64, string installDir)
{
    public const string DefaultFeedUrl = "https://raw.githubusercontent.com/nks-hub/textida/update-feed/feed.json";

    /// <summary>SubjectPublicKeyInfo of the ECDSA P-256 key used by the release workflow.</summary>
    public const string DefaultPublicKey = "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAElYupDVhOG55mAUwjegigyhRNPeXv/ogvJGcFFdAyHkuSoRDZam6qoy31ctIVvHM/L3xw0V7uzeW4BjkxKUcp3g==";

    public const int FeedFormat = 1;
    private const int MaxFeedBytes = 64 * 1024;

    public string InstallDir { get; } = installDir.TrimEnd('\\', '/');
    public string StagingDir => InstallDir + ".new";
    public string PreviousDir => InstallDir + ".previous";
    internal UpdatePlatform Platform { get; init; } = CurrentPlatform;

    /// <summary>The registry key of Apps &amp; features that the setup keeps in step; null is the real one. Tests point it elsewhere.</summary>
    public string? UninstallKey { get; init; }

    /// <summary>The process the helper waits for before it touches the folders; tests set 0 because their host keeps running.</summary>
    public int WaitPid { get; init; } = Environment.ProcessId;

    public bool IsConfigured => feedUrl.Length > 0 && publicKeyBase64.Length > 0;

    /// <summary>Update and return need the setup program or the installer script next to the program.</summary>
    public bool IsInstalled => Platform == UpdatePlatform.Windows
        ? File.Exists(Path.Combine(InstallDir, "Textida.exe")) && (File.Exists(SetupProgram) || File.Exists(Path.Combine(InstallDir, "Setup.ps1")))
        : File.Exists(Executable(InstallDir, Platform)) && File.Exists(VersionFile(InstallDir));

    public bool UsesSystemPackageManager => Platform == UpdatePlatform.Linux &&
        (File.Exists(Path.Combine(InstallDir, ".deb-managed")) || InstallDir == "/opt/textida");

    public bool HasPortableMacProfile => Platform == UpdatePlatform.MacOS &&
        File.Exists(Path.Combine(InstallDir, "Contents", "MacOS", "textida.portable"));

    private string SetupProgram => Path.Combine(InstallDir, "TextidaSetup.exe");

    public bool HasPrevious => File.Exists(Executable(PreviousDir, Platform));

    /// <summary>The identifier of this system in the feed and in the package name, like <c>win-x64</c>.</summary>
    public static string CurrentRid => (CurrentPlatform switch { UpdatePlatform.Windows => "win-", UpdatePlatform.MacOS => "osx-", _ => "linux-" })
        + System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString().ToLowerInvariant();

    /// <summary>The version of the installed package: <c>version.txt</c> next to the program, else the assembly.</summary>
    public static string InstalledVersion(string dir)
    {
        try { if (File.ReadAllText(VersionFile(dir)).Trim() is { Length: > 0 } v) return v; }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* a portable copy without the file */ }
        return typeof(AppUpdater).Assembly.GetName().Version?.ToString(3) ?? "0";
    }

    /// <summary>The signed feed text for <paramref name="release"/>; the release tooling and the tests build their feeds with it.</summary>
    public static string CreateFeed(ECDsa key, UpdateRelease release) =>
        SignFeed(key, Dated(new JsonObject { ["version"] = release.Version, ["rid"] = release.Rid, ["url"] = release.Url, ["sha256"] = release.Sha256, ["size"] = release.Size }).ToJsonString());

    /// <summary>The validity window tools/SignUpdateFeed.cs signs into a feed, here one day from now.</summary>
    private static JsonObject Dated(JsonObject payload)
    {
        var now = DateTimeOffset.UtcNow;
        payload["issued"] = now.ToUnixTimeSeconds();
        payload["expires"] = now.AddDays(1).ToUnixTimeSeconds();
        return payload;
    }

    public static string CreateFeed(ECDsa key, IEnumerable<UpdateRelease> releases)
    {
        var items = new JsonArray();
        foreach (var release in releases)
            items.Add((JsonNode)new JsonObject { ["version"] = release.Version, ["rid"] = release.Rid, ["url"] = release.Url, ["sha256"] = release.Sha256, ["size"] = release.Size });
        return SignFeed(key, Dated(new JsonObject { ["releases"] = items }).ToJsonString());
    }

    private static string SignFeed(ECDsa key, string payload)
    {
        var signature = key.SignData(Encoding.UTF8.GetBytes(payload), HashAlgorithmName.SHA256);
        return new JsonObject { ["format"] = FeedFormat, ["payload"] = payload, ["signature"] = Convert.ToBase64String(signature) }.ToJsonString();
    }

    /// <summary>Fetches and verifies the feed. Null when it offers nothing newer than <paramref name="currentVersion"/> (an older or equal version is ignored).</summary>
    public async Task<UpdateRelease?> CheckAsync(string currentVersion, string rid, CancellationToken cancel)
    {
        if (!IsConfigured) throw new UpdateException(UpdateError.NotConfigured, "No update address or signing key is set in this build.");
        var feedUri = RequireSecure(new Uri(feedUrl));
        var text = Encoding.UTF8.GetString(await GetBytesAsync(feedUri, MaxFeedBytes, cancel));
        var release = Verify(text, rid);
        if (release.Rid != rid) throw new UpdateException(UpdateError.WrongSystem, $"The feed offers {release.Rid}, this system is {rid}.");
        return Compare(release.Version, currentVersion) > 0 ? release with { Url = new Uri(feedUri, release.Url).AbsoluteUri } : null;
    }

    private UpdateRelease Verify(string text, string rid)
    {
        JsonObject root;
        try { root = JsonNode.Parse(text) as JsonObject ?? throw new FormatException(); }
        catch (Exception e) when (e is System.Text.Json.JsonException or FormatException) { throw new UpdateException(UpdateError.BadFeed, "The feed is not valid JSON.", e); }
        if (root["format"]?.GetValue<int>() != FeedFormat) throw new UpdateException(UpdateError.BadFeed, "The feed has a format this Textida does not know.");
        string? payload = root["payload"]?.GetValue<string>(), signature = root["signature"]?.GetValue<string>();
        if (payload is null || signature is null) throw new UpdateException(UpdateError.BadFeed, "The feed has no payload or signature.");
        try
        {
            using var key = ECDsa.Create();
            key.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKeyBase64), out _);
            if (!key.VerifyData(Encoding.UTF8.GetBytes(payload), Convert.FromBase64String(signature), HashAlgorithmName.SHA256))
                throw new UpdateException(UpdateError.BadSignature, "The signature of the feed does not match.");
        }
        catch (Exception e) when (e is FormatException or CryptographicException) { throw new UpdateException(UpdateError.BadSignature, "The signature of the feed cannot be verified.", e); }
        try
        {
            var p = (JsonNode.Parse(payload) as JsonObject)!;
            // a feed replayed by whoever sits between the editor and the feed would keep it on an old version: a feed counts only until its signed expiry, and one without it predates this check
            if (p["expires"]?.GetValue<long>() is not { } expires) throw new UpdateException(UpdateError.BadFeed, "The feed has no expiry date; it is older than this Textida.");
            if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > expires)
                throw new UpdateException(UpdateError.BadFeed, $"The feed expired on {DateTimeOffset.FromUnixTimeSeconds(expires):yyyy-MM-dd}; the update address may be serving an old copy.");
            if (p["releases"] is JsonArray releases)
            {
                var matches = releases.OfType<JsonObject>().Where(r => r["rid"]?.GetValue<string>() == rid).ToArray();
                if (matches.Length != 1) throw new UpdateException(UpdateError.WrongSystem, "The feed must offer exactly one package for this system.");
                p = matches[0];
            }
            var release = new UpdateRelease(p["version"]!.GetValue<string>(), p["rid"]!.GetValue<string>(), p["url"]!.GetValue<string>(), p["sha256"]!.GetValue<string>(), p["size"]!.GetValue<long>());
            if (release.Size <= 0 || release.Sha256.Length != 64 || release.Version.Length == 0) throw new FormatException();
            _ = Compare(release.Version, "0");
            return release;
        }
        catch (Exception e) when (e is System.Text.Json.JsonException or FormatException or NullReferenceException or InvalidOperationException)
        {
            throw new UpdateException(UpdateError.BadFeed, "The signed part of the feed is incomplete.", e);
        }
    }

    /// <summary>Downloads the package into <paramref name="folder"/> and checks it against the signed size and SHA-256. A mismatch, a failure or a cancel deletes it.</summary>
    public async Task<string> DownloadAsync(UpdateRelease release, string folder, CancellationToken cancel, Action<long>? progress = null)
    {
        Directory.CreateDirectory(folder);
        var zip = Path.Combine(folder, "Textida-" + release.Version + (Platform == UpdatePlatform.Linux ? ".tar.gz" : ".zip"));
        try
        {
            using var file = new FileStream(zip, FileMode.Create, FileAccess.ReadWrite);
            await FetchAsync(RequireSecure(new Uri(release.Url)), release.Size, file, cancel, progress);
            file.Position = 0;
            var hash = Convert.ToHexString(await SHA256.HashDataAsync(file, cancel));
            if (file.Length == release.Size && hash.Equals(release.Sha256, StringComparison.OrdinalIgnoreCase)) return zip;
        }
        catch { File.Delete(zip); throw; }
        File.Delete(zip);
        throw new UpdateException(UpdateError.BadPackage, "The downloaded package does not match the signed checksum.");
    }

    /// <summary>Unpacks the verified ZIP next to the installed folder and checks that it is a whole package of <paramref name="release"/>. The running version is not touched.</summary>
    public string Stage(string zip, UpdateRelease release)
    {
        if (UsesSystemPackageManager) throw new UpdateException(UpdateError.WrongSystem, "Update this installation through apt.");
        RequireSafeProfile();
        if (Platform != UpdatePlatform.Windows) return StageUnix(zip, release);
        ClearStaging();
        try
        {
            ZipFile.ExtractToDirectory(zip, StagingDir);
            File.Delete(Path.Combine(StagingDir, "Install.cmd"));
            foreach (var required in new[] { "Textida.exe", "Setup.ps1", "version.txt" })
                if (!File.Exists(Path.Combine(StagingDir, required))) throw new UpdateException(UpdateError.BadPackage, $"The package has no {required}.");
            if (File.ReadAllText(Path.Combine(StagingDir, "version.txt")).Trim() != release.Version)
                throw new UpdateException(UpdateError.BadPackage, "The version inside the package is not the version the feed announced.");
            return StagingDir;
        }
        catch (Exception e) when (e is InvalidDataException or IOException or UnauthorizedAccessException)
        {
            ClearStaging();
            throw new UpdateException(UpdateError.BadPackage, "The package cannot be unpacked: " + e.Message, e);
        }
        catch (UpdateException) { ClearStaging(); throw; }
    }

    private void ClearStaging()
    {
        if (Directory.Exists(StagingDir)) Directory.Delete(StagingDir, recursive: true);
    }

    /// <summary>
    /// Starts the switch of the staged folder (<paramref name="staged"/> is the result of <see cref="Stage"/>) and returns the helper; the caller ends Textida at once. The helper is a copy of
    /// the setup program (or of the installer script) run from a temporary folder, waits for this process to end, and starts Textida again when <paramref name="restart"/> is set.
    /// </summary>
    public Process Switch(string staged, bool restart) => StartHelper(staged, restart);

    /// <summary>Same as <see cref="Switch"/> for the return to <c>Textida.previous</c>; the version that is running now becomes the previous one.</summary>
    public Process Rollback(bool restart)
    {
        if (!HasPrevious) throw new UpdateException(UpdateError.NoPrevious, "There is no previous version.");
        return StartHelper(null, restart);
    }

    /// <summary>The switch to <paramref name="staged"/>, or the return to the previous version when it is null.</summary>
    private Process StartHelper(string? staged, bool restart)
    {
        if (Platform != UpdatePlatform.Windows) return StartUnixHelper(staged, restart);
        var folder = Path.Combine(Path.GetTempPath(), "textida-update-" + Guid.NewGuid().ToString("N")[..12]);
        Directory.CreateDirectory(folder);
        ProcessStartInfo start;
        if (File.Exists(SetupProgram))
        {
            var copy = Path.Combine(folder, "TextidaSetup.exe");
            File.Copy(SetupProgram, copy);
            start = new ProcessStartInfo(copy) { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = folder };
            if (staged is null) start.ArgumentList.Add("--rollback");
            else { start.ArgumentList.Add("--apply-update"); start.ArgumentList.Add(staged); }
            foreach (var a in new[] { "--dir", InstallDir }) start.ArgumentList.Add(a);
            if (WaitPid > 0) { start.ArgumentList.Add("--wait-pid"); start.ArgumentList.Add(WaitPid.ToString()); }
            if (UninstallKey is not null) { start.ArgumentList.Add("--uninstall-key"); start.ArgumentList.Add(UninstallKey); }
            if (restart) start.ArgumentList.Add("--restart");
            start.ArgumentList.Add("--temp-copy"); // the copy removes itself when it is done
            return Process.Start(start)!;
        }

        File.Copy(Path.Combine(InstallDir, "Setup.ps1"), Path.Combine(folder, "Setup.ps1"));
        var powershell = Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe");
        start = new ProcessStartInfo(powershell) { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = folder };
        string[] mode = staged is null ? ["-Rollback"] : ["-ApplyUpdate", staged];
        foreach (var a in new[] { "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", Path.Combine(folder, "Setup.ps1"), "-Dir", InstallDir }.Concat(mode)) start.ArgumentList.Add(a);
        if (WaitPid > 0) { start.ArgumentList.Add("-WaitPid"); start.ArgumentList.Add(WaitPid.ToString()); }
        if (UninstallKey is not null) { start.ArgumentList.Add("-UninstallKey"); start.ArgumentList.Add(UninstallKey); }
        if (restart) start.ArgumentList.Add("-Restart");
        return Process.Start(start)!;
    }

    /// <summary>Seconds an update waits for other Textida processes of the installation to end. Decided: a closed editor was measured to need up to 12 s until its process ended.</summary>
    public const int DefaultOtherProcessSeconds = 20;

    /// <summary>The wait of <see cref="WaitForOtherProcessesAsync"/>; tests set a short one.</summary>
    public TimeSpan OtherProcessWait { get; init; } = TimeSpan.FromSeconds(DefaultOtherProcessSeconds);

    /// <summary>
    /// Waits until this is the only process that runs the installed program. The setup refuses to move the folders while another one does, and the editor is closed by then, so nobody would see why.
    /// Such a process is mostly an editor that was closed a moment ago: it lets a new one start before it has ended itself. Only Windows needs this, the other systems exchange folders in use.
    /// </summary>
    public async Task WaitForOtherProcessesAsync(CancellationToken cancel)
    {
        if (!OperatingSystem.IsWindows()) return;
        var exe = Path.Combine(InstallDir, "Textida.exe");
        var waited = Stopwatch.StartNew();
        while (Install.Installer.ProgramIsRunning(exe, except: Environment.ProcessId))
        {
            if (waited.Elapsed >= OtherProcessWait) throw new UpdateException(UpdateError.StillRunning, "Another Textida process still runs from the installation folder.");
            await Task.Delay(100, cancel);
        }
    }

    /// <summary>The page a user can download the package from by hand: the release page of the package address on GitHub, else the releases page of the project.</summary>
    public static string ReleasePage(UpdateRelease release)
    {
        string[] parts = Uri.TryCreate(release.Url, UriKind.Absolute, out var uri) && uri.Host == "github.com" ? uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries) : [];
        return parts is [var owner, var repo, "releases", "download", var tag, ..] ? $"https://github.com/{owner}/{repo}/releases/tag/{tag}" : "https://github.com/nks-hub/textida/releases";
    }

    /// <summary>The comparison of versions like 1.2.3 or 1.2.3-rc1: the numbers first, and a version without suffix is newer than the same numbers with one.</summary>
    public static int Compare(string a, string b)
    {
        static (int[] Numbers, string Suffix) Split(string v)
        {
            int cut = v.IndexOfAny(['-', '+']);
            return ([.. (cut < 0 ? v : v[..cut]).Split('.').Select(int.Parse)], cut < 0 ? "" : v[cut..]);
        }
        var (an, asuffix) = Split(a);
        var (bn, bsuffix) = Split(b);
        for (int i = 0; i < Math.Max(an.Length, bn.Length); i++)
        {
            int x = i < an.Length ? an[i] : 0, y = i < bn.Length ? bn[i] : 0;
            if (x != y) return x.CompareTo(y);
        }
        if (asuffix == bsuffix) return 0;
        if (asuffix.Length == 0) return 1;
        return bsuffix.Length == 0 ? -1 : string.CompareOrdinal(asuffix, bsuffix);
    }

    private static Uri RequireSecure(Uri uri) =>
        uri.Scheme == Uri.UriSchemeHttps || (uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback) ? uri
            : throw new UpdateException(UpdateError.BadFeed, "Updates are fetched over https only.");

    private async Task<byte[]> GetBytesAsync(Uri uri, long limit, CancellationToken cancel)
    {
        using var buffer = new MemoryStream();
        await FetchAsync(uri, limit, buffer, cancel);
        return buffer.ToArray();
    }

    /// <summary>
    /// Seconds without a single byte after which a download attempt is given up and resumed. Decided: a slow link still delivers something every few seconds, so 30 s of silence means a dead
    /// connection; it is long enough not to cut a server that pauses to reconnect to its storage.
    /// </summary>
    public const int DefaultStallSeconds = 30;

    /// <summary>Most attempts of one download (the first and the resumes). Decided: three resumes cover a flaky link; more only delay the message that points to the release page.</summary>
    public const int MaxDownloadAttempts = 4;

    /// <summary>The silence after which an attempt is abandoned; tests set a short one.</summary>
    public TimeSpan StallTimeout { get; init; } = TimeSpan.FromSeconds(DefaultStallSeconds);

    /// <summary>
    /// Fills <paramref name="sink"/> (seekable) from <paramref name="uri"/>. A stall or a dropped connection resumes after the bytes already in the sink with a Range request; a server that
    /// answers 200 instead of 206 starts the sink over. <paramref name="progress"/> is called with the bytes in the sink.
    /// </summary>
    private async Task FetchAsync(Uri uri, long limit, Stream sink, CancellationToken cancel, Action<long>? progress = null)
    {
        for (int attempt = 1; ; attempt++)
        {
            try { await FetchOnceAsync(uri, limit, sink, cancel, progress); return; }
            catch (Exception e) when (e is HttpRequestException or IOException or TimeoutException)
            {
                if (e is HttpRequestException { StatusCode: HttpStatusCode.RequestedRangeNotSatisfiable }) sink.SetLength(0);
                bool final = e is HttpRequestException { StatusCode: >= HttpStatusCode.MultipleChoices and < HttpStatusCode.InternalServerError and not HttpStatusCode.RequestedRangeNotSatisfiable };
                if (final || attempt >= MaxDownloadAttempts || cancel.IsCancellationRequested) throw new UpdateException(UpdateError.Network, e.Message, e);
            }
        }
    }

    private async Task FetchOnceAsync(Uri uri, long limit, Stream sink, CancellationToken cancel, Action<long>? progress)
    {
        long offset = sink.Length;
        using var stall = CancellationTokenSource.CreateLinkedTokenSource(cancel);
        try
        {
            stall.CancelAfter(StallTimeout);
            using var response = await FetchResponseAsync(uri, offset, stall.Token);
            response.EnsureSuccessStatusCode();
            if (offset > 0 && response.StatusCode != HttpStatusCode.PartialContent) { sink.SetLength(0); offset = 0; }
            else if (offset > 0 && response.Content.Headers.ContentRange?.From != offset) { sink.SetLength(0); throw new IOException("The server answered a different part than the one asked for."); }
            if (response.Content.Headers.ContentLength > limit - offset) throw new UpdateException(UpdateError.BadPackage, "The server sent more than the signed size.");
            sink.Seek(offset, SeekOrigin.Begin);
            await using var body = await response.Content.ReadAsStreamAsync(stall.Token);
            var chunk = new byte[81920];
            long total = offset;
            progress?.Invoke(total);
            while (true)
            {
                stall.CancelAfter(StallTimeout);
                int read = await body.ReadAsync(chunk, stall.Token);
                if (read == 0) break;
                total += read;
                if (total > limit) throw new UpdateException(UpdateError.BadPackage, "The server sent more than the signed size.");
                await sink.WriteAsync(chunk.AsMemory(0, read), stall.Token);
                progress?.Invoke(total);
            }
        }
        catch (OperationCanceledException) when (!cancel.IsCancellationRequested)
        {
            throw new TimeoutException($"No data from the server for {StallTimeout.TotalSeconds:0.##} s.");
        }
    }

    private async Task<HttpResponseMessage> FetchResponseAsync(Uri uri, long offset, CancellationToken cancel)
    {
        async Task<HttpResponseMessage> Get(Uri address)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, address);
            if (offset > 0) request.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(offset, null);
            return await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancel);
        }
        var response = await Get(uri);
        // GitHub serves release assets from a separate host; other redirects keep the network policy's same-host rule.
        if (uri.Host == "github.com" && response.StatusCode is HttpStatusCode.Found or HttpStatusCode.SeeOther &&
            response.Headers.Location is { IsAbsoluteUri: true } next && next.Scheme == "https" &&
            next.Host is "release-assets.githubusercontent.com" or "objects.githubusercontent.com")
        {
            response.Dispose();
            return await Get(next);
        }
        return response;
    }
}
