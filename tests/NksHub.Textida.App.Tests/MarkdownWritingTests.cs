using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Shell;

namespace NksHub.Textida.App.Tests;

[Collection("LocState")]
public class MarkdownWritingTests : IDisposable
{
    private readonly TempDir temp = new();
    private readonly ScriptedDialogs dialogs = new();
    private readonly App app;
    private readonly MainWindow window;

    public MarkdownWritingTests()
    {
        app = TestApp.Prepare(temp, dialogs);
        window = app.CreateWindow(null);
    }

    public void Dispose()
    {
        TestApp.Cleanup(app);
        temp.Dispose();
    }

    private EditorSurface Open(string source, bool split = false)
    {
        var tab = window.OpenFile(temp.File("writing.md", source), null);
        if (split) Assert.True(window.SetViewMode(tab.Doc, ViewMode.Edit));
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        var editor = window.ActiveEditor!;
        editor.TextArea.Focus();
        return editor;
    }

    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void Slash_inserts_an_indented_fence_using_the_local_line_ending_and_undo_restores_the_slash(bool split)
    {
        var editor = Open("  \r\nNext", split);
        editor.CaretOffset = 2;
        TestApp.Type(window, "/");
        Assert.True(editor.MarkdownPopup?.IsOpen);
        for (int i = 0; i < 7; i++) TestApp.Press(window, Key.Down);
        TestApp.Press(window, Key.Enter);
        Assert.Equal("  ```\r\n  \r\n  ```\r\nNext", editor.Text);
        Assert.Equal(9, editor.CaretOffset);
        Assert.Null(editor.MarkdownPopup);
        window.Undo();
        Assert.Equal("  /\r\nNext", editor.Text);
    }

    [AvaloniaFact]
    public void Escape_and_ordinary_typing_keep_literal_slashes()
    {
        var editor = Open("");
        TestApp.Type(window, "/");
        TestApp.Press(window, Key.Escape);
        Assert.Null(editor.MarkdownPopup);
        TestApp.Type(window, "guide/");
        Assert.Null(editor.MarkdownPopup);
        Assert.Equal("/guide/", editor.Text);
        editor.CaretOffset = editor.Text.Length;
        editor.Document.Insert(editor.CaretOffset, "\n");
        editor.CaretOffset = editor.Text.Length;
        TestApp.Type(window, "/docs");
        Assert.Null(editor.MarkdownPopup);
        Assert.EndsWith("/docs", editor.Text);
    }

    [AvaloniaFact]
    public void Formatting_the_selection_keeps_whitespace_and_can_be_undone()
    {
        var editor = Open("One two three");
        editor.Select(3, 5);
        TestApp.Press(window, Key.Enter, RawInputModifiers.Alt);
        Assert.True(editor.MarkdownPopup?.IsOpen);
        TestApp.Press(window, Key.Enter);
        Assert.Equal("One **two** three", editor.Text);
        Assert.Equal("two", editor.SelectedText);
        window.Undo();
        Assert.Equal("One two three", editor.Text);
        Assert.Equal(" two ", editor.SelectedText);
    }

    [AvaloniaFact]
    public async Task A_block_edit_from_reading_changes_only_that_block_and_opens_editing_for_undo()
    {
        const string source = "# Project\r\n\r\nA **marked** paragraph.\r\n\r\nLast\r\n";
        var tab = window.OpenFile(temp.File("read.md", source), null);
        Assert.True(window.SetViewMode(tab.Doc, ViewMode.Read));
        var page = Assert.IsType<MarkdownPreview>(window.Active!.Custom);
        await page.RenderTask;
        Dispatcher.UIThread.RunJobs();
        var reader = page.Reader!;
        reader.Select(reader.Document.Blocks[1].DocStart, reader.Document.Blocks[1].DocStart);
        reader.Focus();
        dialogs.Prompts.Enqueue("New **content**");
        TestApp.Press(window, Key.F2);
        Assert.Equal(ViewMode.Edit, window.Active!.Doc.Mode);
        Assert.Equal("# Project\r\n\r\nNew **content**\r\n\r\nLast\r\n", window.ActiveEditor!.Text);
        window.Undo();
        Assert.Equal(source, window.ActiveEditor.Text);
    }

    [AvaloniaFact]
    public async Task A_stale_or_read_only_preview_never_applies_edits()
    {
        var editor = Open("One\n\nTwo\n", true);
        var page = window.Active!.SidePreview!;
        await page.RenderTask;
        Dispatcher.UIThread.RunJobs();
        var block = page.Reader!.Document.Blocks[1];
        dialogs.Prompts.Enqueue("Replacement");
        editor.Doc.UserReadOnly = true;
        await page.EditBlockAsync(block);
        editor.Doc.UserReadOnly = false;
        editor.Document.Insert(0, "Intro\n\n");
        await page.EditBlockAsync(block);
        page.Refresh();
        await page.RenderTask;
        await page.EditBlockAsync(block);
        Assert.Single(dialogs.Prompts);
        Assert.Equal("Intro\n\nOne\n\nTwo\n", editor.Text);
    }
}
