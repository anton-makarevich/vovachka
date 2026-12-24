using Sanet.Quest;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class MessageLogEntryTests
{
    [Fact]
    public void ProcessEvent_MultipleMessages_AssignsDistinctPositiveIds()
    {
        var log = new MessageLogViewModel(TestGameFactory.CreateLocalization());
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverUse));

        var entries = log.Entries.ToList();

        entries.Count.ShouldBe(2);
        entries.ShouldAllBe(entry => entry.Id > 0);
        entries[0].Id.ShouldNotBe(entries[1].Id);
    }

    [Fact]
    public void Dispose_WhenCalledTwice_KeepsEntryDisposed()
    {
        var log = new MessageLogViewModel(TestGameFactory.CreateLocalization());
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        var entry = log.Entries.Single();

        entry.Dispose();
        entry.Dispose();

        entry.IsDisposed.ShouldBeTrue();
    }
}
