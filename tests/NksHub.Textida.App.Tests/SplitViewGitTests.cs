using System.Diagnostics;
using System.Text;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using NksHub.Textida.App.Shell;
using NksHub.Textida.App.Text;
using NksHub.Textida.Core.Tools;

namespace NksHub.Textida.App.Tests;

/// <summary>Git commands in a split editor work with the caret of the view the user ran them in.</summary>
[Collection("LocState")]
public class SplitViewGitTests : IDisposable
{
    private readonly TempDir _temp = new();
    private readonly App _app;
    private readonly MainWindow _w;
    private readonly string _repo;

    public SplitViewGitTests()
    {
        _app = TestApp.Prepare(_temp);
        _w = _app.CreateWindow(null);
        _repo = Path.Combine(_temp.Path, "repo");
        Directory.CreateDirectory(_repo);
    }

    public void Dispose()
    {
        TestApp.Cleanup(_app);
        Loc.SetLanguage(Loc.DefaultLanguage);
        _temp.Dispose();
    }

    private string Git(params string[] args)
    {
        var info = new ProcessStartInfo(ToolLocator.Find("git")!) { WorkingDirectory = _repo, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true, StandardOutputEncoding = Encoding.UTF8 };
        foreach (var a in new[] { "-c", "user.name=Test", "-c", "user.email=test@example.invalid", "-c", "core.autocrlf=false" }.Concat(args)) info.ArgumentList.Add(a);
        using var p = Process.Start(info)!;
        string output = p.StandardOutput.ReadToEnd();
        string error = p.StandardError.ReadToEnd();
        Assert.True(p.WaitForExit(30_000));
        Assert.True(p.ExitCode == 0, $"git {string.Join(' ', args)}: {error}");
        return output.Replace("\r\n", "\n");
    }

    private static string Lines(Func<int, string?> change) => string.Concat(Enumerable.Range(1, 12).Select(i => (change(i) ?? $"line {i}") + "\n"));

    [AvaloniaFact]
    public async Task Stage_hunk_in_the_right_view_stages_the_change_at_its_caret()
    {
        Git("init", "-q");
        string file = Path.Combine(_repo, "f.txt");
        File.WriteAllText(file, Lines(_ => null));
        Git("add", "f.txt");
        Git("commit", "-q", "-m", "first");
        string edited = Lines(i => i switch { 2 => "line 2 changed", 10 => "line 10 changed", _ => null });
        File.WriteAllText(file, edited);

        var left = _w.OpenFile(file, null);
        Dispatcher.UIThread.RunJobs();
        left.Editor!.CaretOffset = edited.IndexOf("line 2 changed", StringComparison.Ordinal) + 3;
        var right = Assert.IsType<DocTab>(_w.SplitView());
        _w.SelectTab(right);
        Dispatcher.UIThread.RunJobs();
        right.Editor!.CaretOffset = edited.IndexOf("line 10 changed", StringComparison.Ordinal) + 3;
        Assert.Same(right, _w.Active);

        var run = _app.Workbench.Commands.ExecuteAsync("nks.git.stageHunk", new ShellContext(_w, forMenu: false)).AsTask();
        var sw = Stopwatch.StartNew();
        while (true)
        {
            Dispatcher.UIThread.RunJobs();
            if (run.IsCompleted && Git("diff", "--cached", "--name-only").Contains("f.txt", StringComparison.Ordinal)) break;
            Assert.True(sw.Elapsed.TotalSeconds < 60, "no hunk reached the index");
            await Task.Delay(50);
        }
        string cached = Git("diff", "--cached", "-U0", "--no-color");
        var staged = cached.Split('\n').Where(l => l.StartsWith('+') && !l.StartsWith("+++", StringComparison.Ordinal));
        Assert.Equal("+line 10 changed", Assert.Single(staged));
    }
}
