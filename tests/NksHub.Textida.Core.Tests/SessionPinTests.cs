using NksHub.Textida.Core.Journal;

namespace NksHub.Textida.Core.Tests;

public sealed class SessionPinTests
{
    [Fact]
    public void Pins_belong_to_views_and_a_session_without_the_trailing_flags_still_reads()
    {
        var tab = new SessionTab(Guid.NewGuid(), "one", 0, []);
        var group = new SessionGroup([tab], tab.DocId);
        var old = new SessionModel([group, group], 1);
        var pinned = new SessionModel([new SessionGroup([tab with { Pinned = true }], tab.DocId), group], 1);
        byte[] before = JournalRecords.Encode(old);
        byte[] after = JournalRecords.Encode(pinned);
        Assert.Equal(before, after[..^2]);
        Assert.All(JournalRecords.DecodeSession(before).AllTabs, t => Assert.False(t.Pinned));
        Assert.Equal(new[] { true, false }, JournalRecords.DecodeSession(after).AllTabs.Select(t => t.Pinned));
    }
}
