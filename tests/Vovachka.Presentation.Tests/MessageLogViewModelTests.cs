using Sanet.Quest.Core;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class MessageLogViewModelTests
{
    [Fact]
    public void ProcessEvent_ShowMessage_AddsNewestHighlightedEntry()
    {
        var localization = TestGameFactory.CreateLocalization();
        var log = new MessageLogViewModel(localization);

        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverUse, PresentationTestWorld.TextSpeaker));

        log.HasEntries.ShouldBeTrue();
        var entry = log.Entries.ShouldHaveSingleItem();
        entry.Text.ShouldBe("loc:text.test.lever.use");
        entry.Speaker.ShouldBe("loc:text.test.speaker");
        entry.IsNewest.ShouldBeTrue();
        entry.AgeSeconds.ShouldBe(0d);
        entry.Opacity.ShouldBe(1f);
        entry.VerticalOffset.ShouldBe(0f);
        entry.IsExpired.ShouldBeFalse();
    }

    [Fact]
    public void ProcessEvent_MultipleMessages_OrdersNewestFirstAndHighlightsOnlyNewest()
    {
        var localization = TestGameFactory.CreateLocalization();
        var log = new MessageLogViewModel(localization);

        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverUse, PresentationTestWorld.TextSpeaker));

        log.Entries.Count.ShouldBe(2);
        log.Entries[0].Text.ShouldBe("loc:text.test.lever.use");
        log.Entries[0].Speaker.ShouldBe("loc:text.test.speaker");
        log.Entries[0].IsNewest.ShouldBeTrue();
        log.Entries[1].Text.ShouldBe("loc:text.test.lever.look");
        log.Entries[1].IsNewest.ShouldBeFalse();
    }

    [Fact]
    public void Update_ReachingFadeWindow_AgesOpacityAndSlideOffset()
    {
        var localization = TestGameFactory.CreateLocalization();
        var log = new MessageLogViewModel(localization);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        var entry = log.Entries[0];
        var steadySeconds = MessageLogViewModel.EntryLifetimeSeconds - MessageLogViewModel.FadeDurationSeconds;

        log.Update(TimeSpan.FromSeconds(steadySeconds));
        entry.Opacity.ShouldBe(1f);
        entry.VerticalOffset.ShouldBe(0f);

        log.Update(TimeSpan.FromSeconds(MessageLogViewModel.FadeDurationSeconds / 2d));

        entry.AgeSeconds.ShouldBeGreaterThan(steadySeconds);
        entry.Opacity.ShouldBeLessThan(1f);
        entry.Opacity.ShouldBeGreaterThan(0f);
        entry.VerticalOffset.ShouldBeGreaterThan(0f);
        log.HasEntries.ShouldBeTrue();
    }

    [Fact]
    public void Update_WhenEntryReachesLifetime_RemovesAndDisposesEntry()
    {
        var localization = TestGameFactory.CreateLocalization();
        var log = new MessageLogViewModel(localization);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        var entry = log.Entries[0];

        log.Update(TimeSpan.FromSeconds(MessageLogViewModel.EntryLifetimeSeconds));

        log.Entries.ShouldBeEmpty();
        log.HasEntries.ShouldBeFalse();
        entry.IsDisposed.ShouldBeTrue();
    }

    [Fact]
    public void ProcessEvent_BeyondMaxVisibleEntries_DropsAndDisposesOldestWithNoHistoryGrowth()
    {
        var localization = TestGameFactory.CreateLocalization();
        var log = new MessageLogViewModel(localization);
        for (var index = 0; index < MessageLogViewModel.MaxVisibleEntries; index++)
        {
            log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        }

        var oldest = log.Entries[^1];
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverUse));

        log.Entries.Count.ShouldBe(MessageLogViewModel.MaxVisibleEntries);
        log.Entries[0].Text.ShouldBe("loc:text.test.lever.use");
        log.Entries.ShouldNotContain(entry => ReferenceEquals(entry, oldest));
        oldest.IsDisposed.ShouldBeTrue();
    }

    [Fact]
    public void Clear_RemovesAndDisposesVisibleEntries()
    {
        var localization = TestGameFactory.CreateLocalization();
        var log = new MessageLogViewModel(localization);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverUse));
        var entries = log.Entries.ToList();

        log.Clear();

        log.HasEntries.ShouldBeFalse();
        log.Entries.ShouldBeEmpty();
        entries.ShouldAllBe(entry => entry.IsDisposed);
    }

    [Fact]
    public void Update_WhenNegative_Throws()
    {
        var localization = TestGameFactory.CreateLocalization();
        var log = new MessageLogViewModel(localization);

        Should.Throw<ArgumentOutOfRangeException>(() => log.Update(TimeSpan.FromSeconds(-1)));
    }

    [Fact]
    public void LanguageChanged_WhenAttached_ReResolvesVisibleEntriesText()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.lever.look"] = "Look-1",
            ["text.test.speaker"] = "Speaker-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var log = new MessageLogViewModel(localization);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook, PresentationTestWorld.TextSpeaker));

        log.AttachHandlers();
        translations["text.test.lever.look"] = "Look-2";
        translations["text.test.speaker"] = "Speaker-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        log.Entries.Single().Text.ShouldBe("Look-2");
        log.Entries.Single().Speaker.ShouldBe("Speaker-2");
        log.DetachHandlers();
        translations["text.test.lever.look"] = "Look-3";
        TestGameFactory.RaiseLanguageChanged(localization);
        log.Entries.Single().Text.ShouldBe("Look-2");
    }

    [Fact]
    public void AttachHandlers_WhenLanguageChangedWhileDetached_RefreshesVisibleEntries()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.lever.look"] = "Look-1",
            ["text.test.speaker"] = "Speaker-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var log = new MessageLogViewModel(localization);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook, PresentationTestWorld.TextSpeaker));
        translations["text.test.lever.look"] = "Look-2";
        translations["text.test.speaker"] = "Speaker-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        log.Entries.Single().Text.ShouldBe("Look-1");

        log.AttachHandlers();

        log.Entries.Single().Text.ShouldBe("Look-2");
        log.Entries.Single().Speaker.ShouldBe("Speaker-2");
        log.DetachHandlers();
    }

    [Fact]
    public void AttachHandlers_WhenCalledTwice_DetachesLanguageSubscriptionOnce()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.lever.look"] = "Look-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var log = new MessageLogViewModel(localization);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        log.AttachHandlers();
        translations["text.test.lever.look"] = "Look-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        log.Entries.Single().Text.ShouldBe("Look-2");

        log.AttachHandlers();
        log.DetachHandlers();
        translations["text.test.lever.look"] = "Look-3";
        TestGameFactory.RaiseLanguageChanged(localization);

        log.Entries.Single().Text.ShouldBe("Look-2");
    }

    [Fact]
    public void SessionMessage_WhenShown_IsNonBlockingAndExpiresWithGameClock()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);

        game.Scene.ClickHotspot(PresentationTestWorld.Lever);

        game.MessageLog.Entries[0].Text.ShouldBe("loc:text.test.lever.look");
        game.MessageLog.HasEntries.ShouldBeTrue();
        game.Session.IsPaused.ShouldBeFalse();
        game.Dialogue.IsActive.ShouldBeFalse();
        game.CanAcceptGameplayInput.ShouldBeTrue();

        game.Update(TimeSpan.FromSeconds(MessageLogViewModel.EntryLifetimeSeconds));

        game.MessageLog.Entries.ShouldBeEmpty();
        game.Session.IsPaused.ShouldBeFalse();
        game.CanAcceptGameplayInput.ShouldBeTrue();
    }

    [Fact]
    public void SessionMessage_WhileMenuPaused_DoesNotAgeOrExpireFeedEntries()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);
        game.Scene.ClickHotspot(PresentationTestWorld.Lever);
        var entry = game.MessageLog.Entries.Single();

        game.OpenMenu();
        game.Update(TimeSpan.FromSeconds(MessageLogViewModel.EntryLifetimeSeconds));

        game.MessageLog.Entries.ShouldHaveSingleItem().ShouldBeSameAs(entry);
        entry.AgeSeconds.ShouldBe(0d);

        game.CloseMenu();
        game.Update(TimeSpan.FromSeconds(MessageLogViewModel.EntryLifetimeSeconds));

        game.MessageLog.Entries.ShouldBeEmpty();
        entry.IsDisposed.ShouldBeTrue();
    }

    [Fact]
    public void SessionMessage_WhenGameEnded_DoesNotAgeOrExpireFeedEntries()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Use);
        game.Scene.ClickHotspot(PresentationTestWorld.EndingChest);
        var entry = game.MessageLog.Entries.ShouldHaveSingleItem();

        game.Update(TimeSpan.FromSeconds(MessageLogViewModel.EntryLifetimeSeconds));

        game.Status.ShouldBe(QuestStatus.Ended);
        game.MessageLog.Entries.ShouldHaveSingleItem().ShouldBeSameAs(entry);
        entry.AgeSeconds.ShouldBe(0d);
    }

    [Fact]
    public void ProcessEvent_ShowMessageWithArguments_FormatsTemplateAndRefreshesOnLanguageChange()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.lever.look"] = "Money: {0}"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var log = new MessageLogViewModel(localization);
        log.AttachHandlers();

        log.ProcessEvent(new ShowMessageEvent(
            PresentationTestWorld.TextLeverLook,
            Arguments: [42]));

        log.Entries.Single().Text.ShouldBe("Money: 42");
        translations["text.test.lever.look"] = "Cash: {0}";
        TestGameFactory.RaiseLanguageChanged(localization);
        log.Entries.Single().Text.ShouldBe("Cash: 42");
        log.DetachHandlers();
    }
}
