using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Shell;
using NksHub.Textida.AvaloniaEditAdapter;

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

    [AvaloniaTheory]
    [InlineData("**word**", "***word***")]
    [InlineData(@"\*word*", @"\**word**")]
    public void Italics_toggle_inside_bold_and_preserve_escaped_stars(string source, string formatted)
    {
        var editor = Open(source);
        editor.Select(2, 4);
        void Italics()
        {
            TestApp.Press(window, Key.Enter, RawInputModifiers.Alt);
            TestApp.Press(window, Key.Right);
            TestApp.Press(window, Key.Enter);
        }
        Italics();
        Assert.Equal(formatted, editor.Text);
        Assert.Equal("word", editor.SelectedText);
        Italics();
        Assert.Equal(source, editor.Text);
        window.Undo();
        Assert.Equal(formatted, editor.Text);
        window.Redo();
        Assert.Equal(source, editor.Text);
    }

    [AvaloniaFact]
    public async Task F2_edits_the_block_of_the_link_focused_by_tab_and_undo_restores_the_original_link()
    {
        const string source = "# First\n\nSee [first](#first).\n";
        var editor = Open(source, true);
        var page = window.Active!.SidePreview!;
        await page.RenderTask;
        Dispatcher.UIThread.RunJobs();
        var reader = page.Reader!;
        Assert.True(reader.Focus());
        TestApp.Press(window, Key.Tab);
        Assert.Equal(0, reader.FocusedLink);
        dialogs.Prompts.Enqueue("Changed");
        TestApp.Press(window, Key.F2);
        Assert.Equal("# First\n\nChanged\n", editor.Text);
        Assert.True(editor.TextArea.IsKeyboardFocusWithin);
        window.Undo();
        Assert.Equal(source, editor.Text);
    }

    [AvaloniaFact]
    public async Task Refreshing_the_preview_keeps_the_block_target_when_the_source_has_not_changed()
    {
        var editor = Open("First\n\nSecond\n", true);
        var page = window.Active!.SidePreview!;
        await page.RenderTask;
        Dispatcher.UIThread.RunJobs();
        var reader = page.Reader!;
        int second = reader.Document.Blocks[1].DocStart;
        reader.Select(second, second);
        page.Refresh(force: true);
        await page.RenderTask;
        Dispatcher.UIThread.RunJobs();
        Assert.True(reader.Focus());
        dialogs.Prompts.Enqueue("Updated");
        TestApp.Press(window, Key.F2);
        Assert.Equal("First\n\nUpdated\n", editor.Text);
    }

    [AvaloniaFact]
    public async Task Multiple_carets_prevent_opening_a_block_dialog_that_cannot_apply_its_result()
    {
        const string source = "First\n\nSecond\n";
        var editor = Open(source, true);
        var page = window.Active!.SidePreview!;
        await page.RenderTask;
        Dispatcher.UIThread.RunJobs();
        editor.SetSelections([Sel.At(0), Sel.At(7)]);
        Assert.True(editor.IsMulti);
        dialogs.Prompts.Enqueue("Updated");
        await page.EditBlockAsync(page.Reader!.Document.Blocks[1]);
        Assert.Single(dialogs.Prompts);
        Assert.Equal(source, editor.Text);
        Assert.Equal(2, editor.GetSelections().Count);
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
