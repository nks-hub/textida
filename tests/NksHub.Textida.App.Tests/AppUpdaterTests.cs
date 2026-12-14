using System.Diagnostics;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Avalonia.Headless.XUnit;
using Microsoft.Win32;
using NksHub.Textida.App.Services;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Text;
using NksHub.Textida.Workbench.Settings;

namespace NksHub.Textida.App.Tests;

/// <summary>A local HTTP server that serves fixed bodies and counts every request.</summary>
internal sealed class FeedServer : IDisposable
{
    private readonly HttpListener _listener = new();
    private readonly Task _loop;
    public Dictionary<string, byte[]> Routes { get; } = [];
    public List<string> Requests { get; } = [];
    public string Base { get; }

    public FeedServer()
    {
        var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        int port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        Base = $"http://127.0.0.1:{port}/";
        _listener.Prefixes.Add(Base);
        _listener.Start();
        _loop = Task.Run(async () =>
        {
            while (_listener.IsListening)
            {
                HttpListenerContext context;
                try { context = await _listener.GetContextAsync(); }
                catch (Exception e) when (e is HttpListenerException or ObjectDisposedException or InvalidOperationException or ArgumentException) { return; } // Close() while a request is being accepted
                try
                {
                    lock (Requests) Requests.Add(context.Request.Url!.AbsolutePath);
                    if (Routes.TryGetValue(context.Request.Url!.AbsolutePath, out var body)) await context.Response.OutputStream.WriteAsync(body);
                    else context.Response.StatusCode = 404;
                    context.Response.Close();
                }
                catch (Exception e) when (e is HttpListenerException or IOException or ObjectDisposedException or ArgumentException) { } // the client hung up: an updater cuts off a download that passes its signed size
            }
        });
    }

    public int Count { get { lock (Requests) return Requests.Count; } }

    public void Dispose()
    {
        _listener.Close();
        _loop.Wait(2000);
    }
}

/// <summary>
/// P3.7.2 on a fake package (whoami.exe stands in for Textida.exe) and a local HTTP server. The install folder, the Apps &amp; features key and the feed are all redirected: the real
/// <c>%LOCALAPPDATA%\Programs\Textida</c> is never touched, and the helper does not wait for the test process.
/// </summary>
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
public class AppUpdaterTests : IDisposable
{
    private readonly TempDir _temp = new();
    private readonly FeedServer _server = new();
    private readonly ECDsa _key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    private readonly string _keyPath = @"Software\Textida.Tests\" + Guid.NewGuid().ToString("N");
    private readonly string _dir;

    public AppUpdaterTests()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "the per-user install is Windows only");
        _dir = Path.Combine(_temp.Path, "Textida");
        WriteVersion(_dir, "1.0.0");
        Directory.CreateDirectory(Path.Combine(_dir, "profile"));
        File.WriteAllText(Path.Combine(_dir, "profile", "settings.json"), "mine");
        using var entry = Registry.CurrentUser.CreateSubKey(_keyPath + @"\Uninstall");
        entry.SetValue("DisplayVersion", "1.0.0");
    }

    public void Dispose()
    {
        Registry.CurrentUser.DeleteSubKeyTree(_keyPath, throwOnMissingSubKey: false);
        _server.Dispose();
        _key.Dispose();
        _temp.Dispose();
    }

    private static void WriteVersion(string dir, string version)
    {
        Directory.CreateDirectory(dir);
        File.Copy(Path.Combine(Environment.SystemDirectory, "whoami.exe"), Path.Combine(dir, "Textida.exe"), overwrite: true);
        File.Copy(Path.Combine(Repo.Root, "tools", "windows-installer", "Setup.ps1"), Path.Combine(dir, "Setup.ps1"), overwrite: true);
        File.WriteAllText(Path.Combine(dir, "version.txt"), version);
        File.WriteAllText(Path.Combine(dir, "marker.txt"), "v" + version);
    }

    private string PublicKey => Convert.ToBase64String(_key.ExportSubjectPublicKeyInfo());

    private AppUpdater Updater(string? publicKey = null, string? feed = null) =>
        new(new HttpClient(), feed ?? _server.Base + "feed.json", publicKey ?? PublicKey, _dir) { UninstallKey = @"HKCU:\" + _keyPath + @"\Uninstall", WaitPid = 0 };

    /// <summary>Builds a package of <paramref name="version"/>, publishes it with a feed signed by <paramref name="signer"/>, and returns the release as the feed names it.</summary>
    private UpdateRelease Publish(string version, ECDsa? signer = null)
    {
        var folder = Path.Combine(_temp.Path, "pack-" + version);
        WriteVersion(folder, version);
        File.WriteAllText(Path.Combine(folder, "Install.cmd"), "@echo off");
        var zip = Path.Combine(_temp.Path, $"Textida-{version}.zip");
        File.Delete(zip);
        ZipFile.CreateFromDirectory(folder, zip);
        var bytes = File.ReadAllBytes(zip);
        var release = new UpdateRelease(version, AppUpdater.CurrentRid, $"Textida-{version}.zip", Convert.ToHexString(SHA256.HashData(bytes)), bytes.Length);
        _server.Routes["/feed.json"] = Encoding.UTF8.GetBytes(AppUpdater.CreateFeed(signer ?? _key, release));
        _server.Routes["/" + release.Url] = bytes;
        return release with { Url = _server.Base + release.Url };
    }

    private static int Run(Process process)
    {
        Assert.True(process.WaitForExit(120_000), "Setup.ps1 did not finish");
        return process.ExitCode;
    }

    private static string Marker(string dir) => File.ReadAllText(Path.Combine(dir, "marker.txt"));

    private async Task<string> Stage(AppUpdater updater, UpdateRelease release)
    {
        var zip = await updater.DownloadAsync(release, Path.Combine(_temp.Path, "download"), CancellationToken.None);
        return updater.Stage(zip, release);
    }

    [Fact]
    public async Task A_valid_update_is_unpacked_next_to_the_old_version_and_switched_only_by_the_helper()
    {
        Publish("1.1.0");
        var updater = Updater();

        var release = await updater.CheckAsync("1.0.0", AppUpdater.CurrentRid, CancellationToken.None);
        Assert.NotNull(release);
        var staged = await Stage(updater, release);

        Assert.Equal(updater.StagingDir, staged);
        Assert.Equal("v1.1.0", Marker(staged));
        Assert.Equal("v1.0.0", Marker(_dir));
        Assert.False(File.Exists(Path.Combine(staged, "Install.cmd")));
        Assert.Equal(["/feed.json", "/Textida-1.1.0.zip"], _server.Requests);

        Assert.Equal(0, Run(updater.Switch(staged, restart: false)));

        Assert.Equal("v1.1.0", Marker(_dir));
        Assert.Equal("v1.0.0", Marker(updater.PreviousDir));
        Assert.False(Directory.Exists(updater.StagingDir));
        Assert.Equal("mine", File.ReadAllText(Path.Combine(_dir, "profile", "settings.json")));
        using var entry = Registry.CurrentUser.OpenSubKey(_keyPath + @"\Uninstall")!;
        Assert.Equal("1.1.0", entry.GetValue("DisplayVersion"));
    }

    [Fact]
    public async Task Return_swaps_back_to_the_previous_version_and_keeps_the_newer_one_for_a_second_return()
    {
        Publish("1.1.0");
        var updater = Updater();
        Assert.Equal(0, Run(updater.Switch(await Stage(updater, (await updater.CheckAsync("1.0.0", AppUpdater.CurrentRid, CancellationToken.None))!), restart: false)));
        File.WriteAllText(Path.Combine(_dir, "profile", "settings.json"), "changed in 1.1.0");

        Assert.Equal(0, Run(updater.Rollback(restart: false)));

        Assert.Equal("v1.0.0", Marker(_dir));
        Assert.Equal("v1.1.0", Marker(updater.PreviousDir));
        Assert.Equal("changed in 1.1.0", File.ReadAllText(Path.Combine(_dir, "profile", "settings.json")));
        using (var entry = Registry.CurrentUser.OpenSubKey(_keyPath + @"\Uninstall")!) Assert.Equal("1.0.0", entry.GetValue("DisplayVersion"));

        Assert.Equal(0, Run(updater.Rollback(restart: false)));
        Assert.Equal("v1.1.0", Marker(_dir));
    }

    /// <summary>whoami.exe stands in for TextidaSetup.exe: it starts, ends at once and takes any arguments, so the real setup never runs here.</summary>
    private void AddSetupProgram() => File.Copy(Path.Combine(Environment.SystemDirectory, "whoami.exe"), Path.Combine(_dir, "TextidaSetup.exe"), overwrite: true);

    [Fact]
    public void An_install_made_by_the_setup_program_updates_through_a_temporary_copy_of_it()
    {
        AddSetupProgram();
        var updater = Updater();
        var staged = _dir + ".new";
        Directory.CreateDirectory(staged);

        using var helper = updater.Switch(staged, restart: true);
        helper.WaitForExit(30_000);

        var copy = helper.StartInfo.FileName;
        Assert.Equal("TextidaSetup.exe", Path.GetFileName(copy));
        Assert.StartsWith(Path.Combine(Path.GetTempPath(), "textida-update-"), copy);
        Assert.NotEqual(Path.Combine(_dir, "TextidaSetup.exe"), copy);
        Assert.Equal(["--apply-update", staged, "--dir", _dir, "--uninstall-key", @"HKCU:\" + _keyPath + @"\Uninstall", "--restart", "--temp-copy"], helper.StartInfo.ArgumentList);
    }

    [Fact]
    public void The_return_and_the_wait_for_the_editor_are_passed_to_the_setup_program()
    {
        AddSetupProgram();
        Directory.CreateDirectory(Path.Combine(_dir + ".previous"));
        File.Copy(Path.Combine(_dir, "Textida.exe"), Path.Combine(_dir + ".previous", "Textida.exe"));
        var updater = new AppUpdater(new HttpClient(), _server.Base + "feed.json", PublicKey, _dir) { WaitPid = 4321 };

        using var helper = updater.Rollback(restart: false);
        helper.WaitForExit(30_000);

        Assert.Equal(["--rollback", "--dir", _dir, "--wait-pid", "4321", "--temp-copy"], helper.StartInfo.ArgumentList);
    }

    /// <summary>A process that runs the Textida.exe of the install folder for <paramref name="seconds"/>, like an editor that was closed and has not ended yet.</summary>
    internal static Process StartLingering(string dir, int seconds)
    {
        var exe = Path.Combine(dir, "Textida.exe");
        File.Copy(Path.Combine(Environment.SystemDirectory, "PING.EXE"), exe, overwrite: true);
        return Process.Start(new ProcessStartInfo(exe, ["-n", (seconds + 1).ToString(), "127.0.0.1"]) { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = Path.GetTempPath() })!;
    }

    [Fact]
    public async Task The_switch_waits_for_a_closed_editor_whose_process_has_not_ended_yet()
    {
        using var closing = StartLingering(_dir, seconds: 2);

        await Updater().WaitForOtherProcessesAsync(CancellationToken.None);

        Assert.True(closing.HasExited);
    }

    [Fact]
    public async Task Another_process_that_stays_is_named_as_the_reason_after_the_wait()
    {
        using var other = StartLingering(_dir, seconds: 60);
        try
        {
            var updater = new AppUpdater(new HttpClient(), _server.Base + "feed.json", PublicKey, _dir) { OtherProcessWait = TimeSpan.FromMilliseconds(300) };

            var error = await Assert.ThrowsAsync<UpdateException>(() => updater.WaitForOtherProcessesAsync(CancellationToken.None));

            Assert.Equal(UpdateError.StillRunning, error.Error);
        }
        finally { other.Kill(); other.WaitForExit(); }
    }

    [Fact]
    public void The_setup_program_alone_is_enough_for_the_update_and_without_either_there_is_none()
    {
        File.Delete(Path.Combine(_dir, "Setup.ps1"));
        Assert.False(Updater().IsInstalled);

        AddSetupProgram();
        Assert.True(Updater().IsInstalled);
    }

    [Fact]
    public async Task An_install_without_the_setup_program_still_uses_the_script()
    {
        Publish("1.1.0");
        var updater = Updater();
        var staged = await Stage(updater, (await updater.CheckAsync("1.0.0", AppUpdater.CurrentRid, CancellationToken.None))!);

        using var helper = updater.Switch(staged, restart: false);
        Assert.EndsWith("powershell.exe", helper.StartInfo.FileName);
        Assert.Equal(0, Run(helper));
        Assert.Equal("v1.1.0", Marker(_dir));
    }

    [Fact]
    public void Return_without_a_previous_version_is_refused_before_anything_starts()
    {
        var error = Assert.Throws<UpdateException>(() => Updater().Rollback(restart: false));
        Assert.Equal(UpdateError.NoPrevious, error.Error);
        Assert.Equal("v1.0.0", Marker(_dir));
    }

    [Fact]
    public async Task A_tampered_package_is_refused_and_leaves_nothing_behind()
    {
        var release = Publish("1.1.0");
        var tampered = (byte[])_server.Routes["/Textida-1.1.0.zip"].Clone();
        tampered[tampered.Length / 2] ^= 0xFF;
        _server.Routes["/Textida-1.1.0.zip"] = tampered;
        var updater = Updater();

        var error = await Assert.ThrowsAsync<UpdateException>(() => updater.DownloadAsync(release, Path.Combine(_temp.Path, "download"), CancellationToken.None));

        Assert.Equal(UpdateError.BadPackage, error.Error);
        Assert.Empty(Directory.GetFiles(Path.Combine(_temp.Path, "download")));
        Assert.False(Directory.Exists(updater.StagingDir));
        Assert.Equal("v1.0.0", Marker(_dir));
    }

    [Fact]
    public async Task A_package_longer_than_the_signed_size_is_cut_off()
    {
        var release = Publish("1.1.0");
        _server.Routes["/Textida-1.1.0.zip"] = [.. _server.Routes["/Textida-1.1.0.zip"], .. new byte[1000]];
        var error = await Assert.ThrowsAsync<UpdateException>(() => Updater().DownloadAsync(release, Path.Combine(_temp.Path, "download"), CancellationToken.None));
        Assert.Equal(UpdateError.BadPackage, error.Error);
    }

    [Fact]
    public async Task A_feed_signed_by_another_key_or_changed_after_signing_is_refused_before_any_download()
    {
        using var other = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        Publish("1.1.0", signer: other);
        var error = await Assert.ThrowsAsync<UpdateException>(() => Updater().CheckAsync("1.0.0", AppUpdater.CurrentRid, CancellationToken.None));
        Assert.Equal(UpdateError.BadSignature, error.Error);

        Publish("1.1.0");
        var feed = JsonNode.Parse(Encoding.UTF8.GetString(_server.Routes["/feed.json"]))!.AsObject();
        feed["payload"] = feed["payload"]!.GetValue<string>().Replace("1.1.0", "9.9.9");
        _server.Routes["/feed.json"] = Encoding.UTF8.GetBytes(feed.ToJsonString());
        error = await Assert.ThrowsAsync<UpdateException>(() => Updater().CheckAsync("1.0.0", AppUpdater.CurrentRid, CancellationToken.None));
        Assert.Equal(UpdateError.BadSignature, error.Error);
        Assert.DoesNotContain(_server.Requests, r => r.EndsWith(".zip"));
    }

    [Fact]
    public async Task A_feed_is_believed_until_it_expires_and_one_without_an_expiry_is_refused()
    {
        var release = Publish("1.1.0");
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        // the shape tools/SignUpdateFeed.cs signs; 0.1.4 verifies the same bytes and reads only the releases from them
        string Feed(long? expires)
        {
            var item = new JsonObject { ["version"] = "1.1.0", ["rid"] = AppUpdater.CurrentRid, ["url"] = "Textida-1.1.0.zip", ["sha256"] = release.Sha256, ["size"] = release.Size };
            var payload = new JsonObject { ["issued"] = now - 60, ["releases"] = new JsonArray(item) };
            if (expires is { } at) payload["expires"] = at;
            var text = payload.ToJsonString();
            return new JsonObject { ["format"] = 1, ["payload"] = text, ["signature"] = Convert.ToBase64String(_key.SignData(Encoding.UTF8.GetBytes(text), HashAlgorithmName.SHA256)) }.ToJsonString();
        }

        _server.Routes["/feed.json"] = Encoding.UTF8.GetBytes(Feed(now + 86400));
        Assert.Equal("1.1.0", (await Updater().CheckAsync("1.0.0", AppUpdater.CurrentRid, CancellationToken.None))?.Version);

        foreach (var stale in new[] { Feed(now - 1), Feed(null) }) // a replayed feed: expired, or older than the expiry
        {
            _server.Routes["/feed.json"] = Encoding.UTF8.GetBytes(stale);
            var error = await Assert.ThrowsAsync<UpdateException>(() => Updater().CheckAsync("1.0.0", AppUpdater.CurrentRid, CancellationToken.None));
            Assert.Equal(UpdateError.BadFeed, error.Error);
        }
    }

    [Fact]
    public async Task A_feed_with_the_same_or_an_older_version_is_ignored()
    {
        Publish("1.0.0");
        Assert.Null(await Updater().CheckAsync("1.0.0", AppUpdater.CurrentRid, CancellationToken.None));
        Publish("0.9.0");
        Assert.Null(await Updater().CheckAsync("1.0.0", AppUpdater.CurrentRid, CancellationToken.None));
        Assert.Null(await Updater().CheckAsync("1.0.0", AppUpdater.CurrentRid, CancellationToken.None));
        Assert.All(_server.Requests, r => Assert.Equal("/feed.json", r));
    }

    [Fact]
    public async Task A_build_without_address_or_key_makes_no_request()
    {
        Publish("1.1.0");
        foreach (var updater in new[] { Updater(publicKey: ""), Updater(feed: "") })
        {
            var error = await Assert.ThrowsAsync<UpdateException>(() => updater.CheckAsync("1.0.0", AppUpdater.CurrentRid, CancellationToken.None));
            Assert.Equal(UpdateError.NotConfigured, error.Error);
        }
        Assert.Equal(0, _server.Count);
    }

    [Fact]
    public void The_release_build_trusts_a_complete_nist_p256_public_key()
    {
        var bytes = Convert.FromBase64String(AppUpdater.DefaultPublicKey);
        using var key = ECDsa.Create();
        key.ImportSubjectPublicKeyInfo(bytes, out var read);
        Assert.Equal(bytes.Length, read);
        Assert.Equal("1.2.840.10045.3.1.7", key.ExportParameters(false).Curve.Oid.Value);
        Assert.True(new AppUpdater(new HttpClient(), AppUpdater.DefaultFeedUrl, AppUpdater.DefaultPublicKey, _dir).IsConfigured);
    }

    [Fact]
    public async Task A_package_that_is_not_the_announced_version_or_is_incomplete_is_not_staged()
    {
        var release = Publish("1.1.0");
        var updater = Updater();
        var zip = await updater.DownloadAsync(release, Path.Combine(_temp.Path, "download"), CancellationToken.None);

        var error = Assert.Throws<UpdateException>(() => updater.Stage(zip, release with { Version = "1.2.0" }));
        Assert.Equal(UpdateError.BadPackage, error.Error);
        Assert.False(Directory.Exists(updater.StagingDir));

        using (var archive = ZipFile.Open(zip, ZipArchiveMode.Update)) archive.GetEntry("Textida.exe")!.Delete();
        error = Assert.Throws<UpdateException>(() => updater.Stage(zip, release));
        Assert.Equal(UpdateError.BadPackage, error.Error);
        Assert.False(Directory.Exists(updater.StagingDir));
        Assert.Equal("v1.0.0", Marker(_dir));
    }

    [Fact]
    public void A_switch_to_a_folder_that_is_not_a_package_changes_nothing()
    {
        var updater = Updater();
        Directory.CreateDirectory(updater.StagingDir);
        File.WriteAllText(Path.Combine(updater.StagingDir, "junk.txt"), "x");

        Assert.Equal(1, Run(updater.Switch(updater.StagingDir, restart: false)));

        Assert.Equal("v1.0.0", Marker(_dir));
        Assert.False(Directory.Exists(updater.PreviousDir));
        using var entry = Registry.CurrentUser.OpenSubKey(_keyPath + @"\Uninstall")!;
        Assert.Equal("1.0.0", entry.GetValue("DisplayVersion"));
    }

    [Fact]
    public void An_interrupted_switch_is_finished_by_the_next_helper_run()
    {
        Directory.Move(_dir, _dir + ".aside");
        var script = Path.Combine(_dir + ".aside", "Setup.ps1");
        var args = new[] { "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", script, "-Dir", _dir, "-Rollback", "-UninstallKey", @"HKCU:\" + _keyPath + @"\Uninstall" };
        using var process = Process.Start(new ProcessStartInfo("powershell.exe", args) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true })!;
        process.StandardOutput.ReadToEnd();

        Assert.Equal(1, Run(process));
        Assert.Equal("v1.0.0", Marker(_dir));
    }

    [Theory]
    [InlineData("1.1.0", "1.0.0", 1)]
    [InlineData("1.0.0", "1.0.0", 0)]
    [InlineData("1.0", "1.0.0", 0)]
    [InlineData("1.0.0", "1.0.0-rc1", 1)]
    [InlineData("0.0.0-abc", "1.0.0", -1)]
    [InlineData("1.10.0", "1.9.9", 1)]
    public void Versions_compare_by_number_and_a_suffix_makes_a_version_older(string a, string b, int expected) =>
        Assert.Equal(expected, Math.Sign(AppUpdater.Compare(a, b)));

    [Fact]
    public async Task The_feed_must_come_over_https_unless_it_is_on_this_computer()
    {
        var error = await Assert.ThrowsAsync<UpdateException>(() => Updater(feed: "http://updates.example.invalid/feed.json").CheckAsync("1.0.0", AppUpdater.CurrentRid, CancellationToken.None));
        Assert.Equal(UpdateError.BadFeed, error.Error);
    }
}

[Collection("LocState")]
public class AppUpdaterWindowTests : IDisposable
{
    private readonly TempDir _temp = new();
    private readonly FeedServer _server = new();

    public void Dispose()
    {
        if (Avalonia.Application.Current is App app && app.Journal is not null) TestApp.Cleanup(app);
        _server.Dispose();
        _temp.Dispose();
    }

    private AppUpdater Updater()
    {
        var dir = Path.Combine(_temp.Path, "Textida");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "Textida.exe"), "");
        File.WriteAllText(Path.Combine(dir, "Setup.ps1"), "");
        File.WriteAllText(Path.Combine(dir, "version.txt"), "1.0.0");
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        _server.Routes["/feed.json"] = Encoding.UTF8.GetBytes(AppUpdater.CreateFeed(key, new UpdateRelease("1.1.0", AppUpdater.CurrentRid, "p.zip", new string('0', 64), 10)));
        return new AppUpdater(new HttpClient(), _server.Base + "feed.json", Convert.ToBase64String(key.ExportSubjectPublicKeyInfo()), dir);
    }

    private (App App, MainWindow Window, ScriptedDialogs Dialogs) Open(bool? checkOnStart = null)
    {
        var dialogs = new ScriptedDialogs();
        var app = TestApp.Prepare(_temp, dialogs);
        var w = app.CreateWindow(null);
        w.UpdaterOverride = Updater();
        w.AutoCheckDelay = TimeSpan.Zero;
        w.AutoCheckInterval = TimeSpan.FromMilliseconds(100);
        if (checkOnStart is { } on) app.Workbench.Settings.SetLayer(SettingSource.User, new JsonObject { ["updates.checkOnStart"] = on });
        return (app, w, dialogs);
    }

    private static async Task Until(Func<bool> condition, string what)
    {
        var sw = Stopwatch.StartNew();
        while (!condition())
        {
            Assert.True(sw.Elapsed < TimeSpan.FromSeconds(30), "Not reached: " + what);
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            await Task.Delay(10);
        }
    }

    [AvaloniaFact]
    public async Task With_the_setting_off_no_automatic_request_is_made()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "the per-user install is Windows only");
        var (_, w, _) = Open(checkOnStart: false);

        w.CheckUpdatesOnStart();
        await Task.Delay(700); // several intervals

        Assert.Equal(0, _server.Count);
        Assert.False(w.UpdateItem.IsVisible);
        w.Close();
        await w.AutoCheckTask;
    }

    [AvaloniaFact]
    public async Task By_default_the_feed_is_asked_again_every_interval_and_a_newer_version_shows_one_bar_and_a_badge()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "the per-user install is Windows only");
        var (app, w, _) = Open();
        Assert.True(app.Workbench.Settings.GetBool("updates.checkOnStart"));

        w.CheckUpdatesOnStart();
        await Until(() => w.UpdateItem.IsVisible, "the badge");
        var bar = Assert.Single(w.Notices);
        Assert.Equal(Loc.Get(K.UpdateBadge, ("version", "1.1.0")), w.UpdateItem.Content);
        Assert.Equal(Loc.Get(K.UpdateBadge, ("version", "1.1.0")), Avalonia.Automation.AutomationProperties.GetName(w.UpdateItem));

        w.DismissNotice("update");
        await Until(() => _server.Count >= 3, "two more checks");
        Assert.All(_server.Requests, r => Assert.Equal("/feed.json", r));
        Assert.Empty(w.Notices); // the bar came once for 1.1.0
        Assert.True(w.UpdateItem.IsVisible);

        _server.Routes.Remove("/feed.json"); // an offline or failed check changes nothing
        int seen = _server.Count;
        await Until(() => _server.Count > seen + 1, "failed checks");
        Assert.True(w.UpdateItem.IsVisible);
        Assert.Empty(w.Notices);
        w.Close();
        await w.AutoCheckTask;
    }

    [AvaloniaFact]
    public async Task Clicking_the_badge_starts_the_install_flow()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "the per-user install is Windows only");
        var (_, w, dialogs) = Open();
        w.AutoCheckInterval = TimeSpan.FromHours(1);
        dialogs.Answers.Enqueue(0);
        w.CheckUpdatesOnStart();
        await Until(() => w.UpdateItem.IsVisible, "the badge");

        w.UpdateItem.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));
        await w.UpdateTask;

        var asked = Assert.Single(dialogs.Asked);
        Assert.Contains("1.1.0", asked.Message);
        Assert.Contains(w.Notices, n => n.Message.StartsWith(Loc.Get(K.UpdateFailed, ("reason", "")).TrimEnd())); // the package is not on the server: the install ran and reported
        w.Close();
        await w.AutoCheckTask;
    }

    [AvaloniaFact]
    public async Task An_install_that_another_process_blocks_keeps_the_editor_open_and_says_why()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "the per-user install is Windows only");
        var dir = Path.Combine(_temp.Path, "Textida");
        var pack = Directory.CreateDirectory(Path.Combine(_temp.Path, "pack")).FullName;
        foreach (var (name, text) in new[] { ("Textida.exe", "new"), ("Setup.ps1", ""), ("version.txt", "1.1.0") }) File.WriteAllText(Path.Combine(pack, name), text);
        var zip = Path.Combine(_temp.Path, "p.zip");
        ZipFile.CreateFromDirectory(pack, zip);
        var bytes = File.ReadAllBytes(zip);
        var (_, w, dialogs) = Open(checkOnStart: false);
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        _server.Routes["/feed.json"] = Encoding.UTF8.GetBytes(AppUpdater.CreateFeed(key, new UpdateRelease("1.1.0", AppUpdater.CurrentRid, "p.zip", Convert.ToHexString(SHA256.HashData(bytes)), bytes.Length)));
        _server.Routes["/p.zip"] = bytes;
        w.UpdaterOverride = new AppUpdater(new HttpClient(), _server.Base + "feed.json", Convert.ToBase64String(key.ExportSubjectPublicKeyInfo()), dir) { OtherProcessWait = TimeSpan.FromMilliseconds(300) };
        dialogs.Answers.Enqueue(0);
        using var other = AppUpdaterTests.StartLingering(dir, seconds: 60);
        try
        {
            w.CheckForUpdates();
            await w.UpdateTask;
        }
        finally { other.Kill(); other.WaitForExit(); }

        var bar = Assert.Single(w.Notices);
        Assert.Equal(Loc.Get(K.UpdateFailed, ("reason", Loc.Get(K.UpdateStillRunning))), bar.Message);
        Assert.Equal("1.0.0", AppUpdater.InstalledVersion(dir));
        w.Close();
    }

    [AvaloniaFact]
    public void A_restart_into_the_old_version_after_an_update_is_reported()
    {
        var (app, w, _) = Open(checkOnStart: false);
        var current = AppUpdater.InstalledVersion(AppUpdater.InstallationFolder(AppContext.BaseDirectory));
        File.WriteAllText(Path.Combine(app.ProfileDirectory, "updated-from.txt"), current);

        w.AnnounceUpdateResult();

        Assert.Equal(Loc.Get(K.UpdateNotInstalled, ("version", current)), Assert.Single(w.Notices).Message);
        w.DismissNotice("update:failed");
        w.AnnounceUpdateResult(); // said once
        Assert.Empty(w.Notices);
        w.Close();
    }

    [AvaloniaFact]
    public async Task An_unconfigured_build_says_so_and_makes_no_request()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "the per-user install is Windows only");
        var app = TestApp.Prepare(_temp);
        var w = app.CreateWindow(null);
        var updater = Updater();
        w.UpdaterOverride = new AppUpdater(new HttpClient(), "", "", updater.InstallDir);

        w.CheckForUpdates();
        await w.UpdateTask;

        Assert.Equal(Loc.Get(K.UpdateNotConfigured), w.StatusMessageText);
        Assert.Equal(0, _server.Count);
        w.Close();
    }
}
