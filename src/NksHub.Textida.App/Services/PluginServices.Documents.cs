using NksHub.Textida.App.Editing;
using NksHub.Textida.App.Shell;
using NksHub.Textida.Core.Documents;

namespace NksHub.Textida.App.Services;

internal sealed partial class PluginServices
{
    // Commands, outlines and agent shares can overlap on the same document. All acquire and release on the UI thread.
    private readonly Dictionary<Guid, int> _documentUsers = [];

    internal void RetainDocument(OpenDocument open)
    {
        var document = open.Doc;
        if (!_documentUsers.TryGetValue(document.Id, out int users))
        {
            if (Documents.IsExposed(document.Id)) return; // the provider owns a virtual document until it closes
            Documents.Expose(document, () => open.Doc == document ? CurrentView(open)?.ByteSelections() : null);
        }
        _documentUsers[document.Id] = users + 1;
    }

    /// <summary>The view a plugin works in: the one the user ran the command in, else the one used last. A command may open a tab of its own meanwhile, so the active tab does not tell.</summary>
    private DocTab? CurrentView(OpenDocument open) =>
        _running.TryGetValue(open.Doc.Id, out var run) && !run.Background && open.Views.Contains(run.Tab) ? run.Tab : open.LastView;

    internal void ReleaseDocument(Document document, bool closed = false)
    {
        if (!_documentUsers.TryGetValue(document.Id, out int users))
        {
            if (closed) Documents.Withdraw(document);
            return;
        }
        if (users > 1)
        {
            _documentUsers[document.Id] = users - 1;
            return;
        }
        _documentUsers.Remove(document.Id);
        Documents.Withdraw(document);
    }
}
