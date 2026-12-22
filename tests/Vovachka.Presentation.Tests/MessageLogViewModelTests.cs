using Sanet.Quest;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class MessageLogViewModelTests
{
    [Fact]
    public void ProcessEvent_ShowMessage_ResolvesTextSpeakerAndAddsHistory()
    {
        var localization = TestGameFactory.CreateLocalization();
        var log = new MessageLogViewModel(localization);

        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverUse, PresentationTestWorld.TextSpeaker));

        log.HasMessage.ShouldBeTrue();
        log.CurrentText.ShouldBe("loc:text.test.lever.use");
        log.CurrentSpeaker.ShouldBe("loc:text.test.speaker");
        log.History.ShouldHaveSingleItem().Text.ShouldBe("loc:text.test.lever.use");
        log.AdvanceCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void ProcessEvent_MultipleMessages_QueuesUntilAdvanced()
    {
        var localization = TestGameFactory.CreateLocalization();
        var log = new MessageLogViewModel(localization);

        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverUse, PresentationTestWorld.TextSpeaker));

        log.CurrentText.ShouldBe("loc:text.test.lever.look");
        log.History.Count.ShouldBe(2);
        log.Advance();
        log.CurrentText.ShouldBe("loc:text.test.lever.use");
        log.CurrentSpeaker.ShouldBe("loc:text.test.speaker");
        log.Advance();
        log.HasMessage.ShouldBeFalse();
        log.CurrentMessage.ShouldBeNull();
        log.History.Count.ShouldBe(2);
    }

    [Fact]
    public void AdvanceAndContinueCommands_WhenExecuted_AdvanceQueue()
    {
        var localization = TestGameFactory.CreateLocalization();
        var log = new MessageLogViewModel(localization);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverUse));

        log.AdvanceCommand.Execute(null);
        log.CurrentText.ShouldBe("loc:text.test.lever.use");
        log.ContinueCommand.Execute(null);
        log.HasMessage.ShouldBeFalse();
    }

    [Fact]
    public void SkipCommand_WhenExecuted_ClearsCurrentAndQueuedMessages()
    {
        var localization = TestGameFactory.CreateLocalization();
        var log = new MessageLogViewModel(localization);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverUse));

        log.SkipCommand.Execute(null);

        log.HasMessage.ShouldBeFalse();
        log.CurrentText.ShouldBeNull();
        log.History.Count.ShouldBe(2);
        log.AdvanceCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void Clear_WhenCalled_RemovesHistoryQueueAndCurrentMessage()
    {
        var localization = TestGameFactory.CreateLocalization();
        var log = new MessageLogViewModel(localization);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverUse));

        log.Clear();

        log.HasMessage.ShouldBeFalse();
        log.History.ShouldBeEmpty();
        log.SkipCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void LanguageChanged_WhenAttached_ReResolvesCurrentAndHistoryText()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.lever.look"] = "Look-1",
            ["text.test.speaker"] = "Speaker-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var log = new MessageLogViewModel(localization);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook, PresentationTestWorld.TextSpeaker));
        var changed = new List<string?>();
        log.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        log.AttachHandlers();
        translations["text.test.lever.look"] = "Look-2";
        translations["text.test.speaker"] = "Speaker-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        log.CurrentText.ShouldBe("Look-2");
        log.CurrentSpeaker.ShouldBe("Speaker-2");
        log.History.Single().Text.ShouldBe("Look-2");
        changed.ShouldContain(nameof(log.CurrentText));
        log.DetachHandlers();
        translations["text.test.lever.look"] = "Look-3";
        TestGameFactory.RaiseLanguageChanged(localization);
        log.CurrentText.ShouldBe("Look-2");
    }

    [Fact]
    public void AttachHandlers_WhenLanguageChangedWhileDetached_RefreshesCurrentQueuedAndHistory()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["text.test.lever.look"] = "Look-1",
            ["text.test.lever.use"] = "Use-1",
            ["text.test.speaker"] = "Speaker-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var log = new MessageLogViewModel(localization);
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverLook));
        log.ProcessEvent(new ShowMessageEvent(PresentationTestWorld.TextLeverUse, PresentationTestWorld.TextSpeaker));
        translations["text.test.lever.look"] = "Look-2";
        translations["text.test.lever.use"] = "Use-2";
        translations["text.test.speaker"] = "Speaker-2";
        TestGameFactory.RaiseLanguageChanged(localization);
        log.CurrentText.ShouldBe("Look-1");
        log.History[1].Text.ShouldBe("Use-1");

        log.AttachHandlers();

        log.CurrentText.ShouldBe("Look-2");
        log.History[1].Text.ShouldBe("Use-2");
        log.History[1].Speaker.ShouldBe("Speaker-2");
        log.DetachHandlers();
        translations["text.test.lever.look"] = "Look-3";
        TestGameFactory.RaiseLanguageChanged(localization);
        log.CurrentText.ShouldBe("Look-2");
    }

    [Fact]
    public void SessionMessage_WhenShown_IsNonBlockingAndPresentationCanAdvanceIt()
    {
        var game = TestGameFactory.CreateCustomGame();
        game.Toolbar.SelectVerb(PresentationTestWorld.Look);

        game.Scene.ClickHotspot(PresentationTestWorld.Lever);

        game.MessageLog.CurrentText.ShouldBe("loc:text.test.lever.look");
        game.Session.IsPaused.ShouldBeFalse();
        game.Dialogue.IsActive.ShouldBeFalse();
        game.MessageLog.AdvanceCommand.Execute(null);
        game.MessageLog.HasMessage.ShouldBeFalse();
        game.Session.IsPaused.ShouldBeFalse();
    }
}
