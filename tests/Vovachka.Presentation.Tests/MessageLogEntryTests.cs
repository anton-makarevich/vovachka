using Sanet.Quest.Runtime;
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

    [Fact]
    public void Update_WhenStaleDisposedEntryIsStillInEntries_DoesNotAdvanceIt()
    {
        var localization = TestGameFactory.CreateLocalization();
        var log = new MessageLogViewModel(localization);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        var disposedEntry = log.Entries.Single();
        log.Clear();
        log.Entries.Add(disposedEntry);

        log.Update(TimeSpan.FromSeconds(MessageLogViewModel.EntryLifetimeSeconds));

        disposedEntry.AgeSeconds.ShouldBe(0d);
        disposedEntry.Opacity.ShouldBe(1f);
        disposedEntry.VerticalOffset.ShouldBe(0f);
        disposedEntry.IsExpired.ShouldBeFalse();
    }

    [Fact]
    public void LanguageChanged_WhenStaleDisposedEntryIsStillInEntries_DoesNotRefreshIt()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.lever.look"] = "Look-1",
            ["text.test.speaker"] = "Speaker-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var log = new MessageLogViewModel(localization);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook, PresentationTestWorld.TextSpeaker));
        var disposedEntry = log.Entries.Single();
        log.Clear();
        log.Entries.Add(disposedEntry);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook, PresentationTestWorld.TextSpeaker));
        var liveEntry = log.Entries.Single(entry => !ReferenceEquals(entry, disposedEntry));
        log.AttachHandlers();

        translations["text.test.lever.look"] = "Look-2";
        translations["text.test.speaker"] = "Speaker-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        disposedEntry.Text.ShouldBe("Look-1");
        disposedEntry.Speaker.ShouldBe("Speaker-1");
        liveEntry.Text.ShouldBe("Look-2");
        liveEntry.Speaker.ShouldBe("Speaker-2");
        log.DetachHandlers();
    }
}
