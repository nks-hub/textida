using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Threading;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Shell;
using NksHub.Textida.Core.Documents;

namespace NksHub.Textida.App.Tests;

/// <summary>PZ.5.4: opening a .NET assembly shows decompiled C# in a read-only tab.</summary>
[Collection("LocState")]
public class AssemblyViewAppTests : IDisposable
{
    private readonly TempDir _temp = new();
    private readonly ScriptedDialogs _dialogs = new();
    private readonly App _app;

    public AssemblyViewAppTests() => _app = TestApp.Prepare(_temp, _dialogs);

    public void Dispose()
    {
        TestApp.Cleanup(_app);
        _temp.Dispose();
    }

    private static void Click(DocTab tab, ViewMode mode)
    {
        int index = MainWindow.ModesOf(tab.Doc).ToList().IndexOf(mode);
        tab.ModeBar!.Buttons[index].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    [AvaloniaFact]
    public async Task Hex_and_text_show_the_original_file_even_while_the_CSharp_is_being_generated()
    {
        string dll = typeof(SortedSet<int>).Assembly.Location;
        var bytes = File.ReadAllBytes(dll);
        var w = _app.CreateWindow(null);
        var tab = w.OpenFile(dll, null);
        var od = tab.Doc;
        var source = od.Doc;
        Assert.Equal(ViewMode.Decompiled, od.Mode);
        Assert.True(tab.ModeBar!.Buttons[0].IsChecked);
        Click(tab, ViewMode.Hex);
        Assert.True(w.Active!.Hex!.ReadOnly);
        Assert.Equal(bytes, od.Doc.ReadBytes(new ByteRange(0, od.Doc.ByteLength)));
        Assert.Same(w.Active, w.OpenFile(dll, null));
        var raw = od.Doc;
        Click(w.Active!, ViewMode.Text);
        Assert.NotNull(w.Active!.Paged);
        Assert.True(od.ReadOnly);
        Assert.Null(od.Path);
        Assert.Same(raw, od.Doc);
        await w.AssemblyWork;
        Assert.Equal(bytes, od.Doc.ReadBytes(new ByteRange(0, od.Doc.ByteLength)));
        Click(w.Active!, ViewMode.Decompiled);
        Assert.Same(source, od.Doc);
        Assert.Contains("class SortedSet<T>", w.Active!.Editor!.Document.Text);
        Assert.True(w.Active!.Surface!.IsReadOnly);
        w.Active.Editor.CaretOffset = 19;
        Assert.True(await w.SwitchHexAsync(w.Active));
        w.Active!.Hex!.Select(73, 73);
        Assert.True(await w.SwitchHexAsync(w.Active));
        Assert.Equal(ViewMode.Decompiled, od.Mode);
        Assert.Equal(19, w.Active!.Editor!.CaretOffset);
        Assert.True(await w.SwitchHexAsync(w.Active));
        Assert.Equal(73, w.Active!.Hex!.Editor.Caret);
        Assert.Single(w.Tabs);
        Assert.False(od.HasUnsavedWork);
    }

    [AvaloniaFact]
    public void Open_in_hex_maps_the_assembly_without_decompiling_and_switches_all_split_views()
    {
        string dll = typeof(SortedSet<int>).Assembly.Location;
        var w = _app.CreateWindow(null);
        var tab = w.OpenHex(dll, 73);
        Assert.Equal(73, tab.Hex!.Editor.Caret);
        Assert.False(tab.Doc.DecompileStarted);
        Assert.Equal("MZ"u8.ToArray(), tab.Doc.Doc.ReadBytes(new ByteRange(0, 2)));
        w.SplitView();
        Click(w.Active!, ViewMode.Decompiled);
        Assert.All(w.Tabs, view => Assert.Equal(ViewMode.Decompiled, view.ModeBar!.Current));
        Assert.True(tab.Doc.DecompileStarted);
        w.OpenHex(dll, 127);
        Assert.Equal(2, w.Tabs.Count());
        Assert.All(w.Tabs, view => Assert.True(view.Hex!.ReadOnly));
        Assert.Equal(127, w.Active!.Hex!.Editor.Caret);
    }

    [AvaloniaFact]
    public async Task A_managed_dll_opens_as_read_only_csharp_and_the_same_file_opens_one_tab_only()
    {
        string dll = typeof(System.Collections.Generic.SortedSet<int>).Assembly.Location;
        var w = _app.CreateWindow(null);

        var tab = w.OpenFile(dll, null);
        Assert.Null(tab.Path);
        Assert.True(tab.Doc.ReadOnly);
        Assert.Equal("csharp", tab.Doc.Language.Id);
        for (var clock = System.Diagnostics.Stopwatch.StartNew(); !w.AssemblyWork.IsCompleted && clock.ElapsedMilliseconds < 60_000;)
        {
            await Task.Delay(20);
            Dispatcher.UIThread.RunJobs();
        }
        await w.AssemblyWork;
        Dispatcher.UIThread.RunJobs();
        Assert.Contains("class SortedSet<T>", tab.Editor!.Document.Text);

        int tabs = w.Tabs.Count();
        Assert.Same(tab, w.OpenFile(dll, null));
        Assert.Equal(tabs, w.Tabs.Count());
    }

    /// <summary>Closing the tab stops the decompiler (System.Private.CoreLib runs into its time limit otherwise) and the text that would have come is not shown anywhere.</summary>
    [AvaloniaFact]
    public async Task Closing_the_tab_stops_a_long_decompile_and_shows_nothing_afterwards()
    {
        string dll = typeof(object).Assembly.Location;
        var w = _app.CreateWindow(null);
        var tab = w.OpenFile(dll, null);
        var text = tab.Editor!.Document;
        string working = text.Text;
        await Task.Delay(500); // the decompiler is under way
        Assert.False(w.AssemblyWork.IsCompleted, "the decompile ended before the tab was closed");

        var close = w.CloseTabAsync(tab);
        Dispatcher.UIThread.RunJobs();
        Assert.True(await close);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        while (!w.AssemblyWork.IsCompleted && clock.ElapsedMilliseconds < 30_000)
        {
            await Task.Delay(20);
            Dispatcher.UIThread.RunJobs();
        }
        Assert.True(w.AssemblyWork.IsCompleted && clock.ElapsedMilliseconds < 5_000, $"the decompile ran on for {clock.ElapsedMilliseconds} ms after the tab was closed");
        await w.AssemblyWork;
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(working, text.Text);
    }

    [AvaloniaFact]
    public void The_setting_turns_it_off_and_a_file_that_is_not_an_assembly_opens_as_before()
    {
        string dll = typeof(System.Collections.Generic.SortedSet<int>).Assembly.Location;
        var w = _app.CreateWindow(null);
        _app.Workbench.Set("files.decompileAssemblies", false);

        var tab = w.OpenFile(dll, null);
        Assert.NotNull(tab.Path);

        _app.Workbench.Set("files.decompileAssemblies", true);
        var fake = w.OpenFile(_temp.File("not.dll", "plain text"), null);
        Assert.NotNull(fake.Path);
        Assert.Equal([ViewMode.Text, ViewMode.Hex], MainWindow.ModesOf(fake.Doc));
    }
}
