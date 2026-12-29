using Sanet.Localization;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Persistence;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests.Fixtures;

internal static class TestGameFactory
{
    internal static readonly DateTimeOffset FixedNow = new(2026, 2, 3, 4, 5, 6, TimeSpan.Zero);

    internal static ILocalizationService CreateLocalization()
    {
        var localization = Substitute.For<ILocalizationService>();
        localization.GetString(Arg.Any<string>())
            .Returns(callInfo => "loc:" + callInfo.Arg<string>());
        return localization;
    }

    internal static ILocalizationService CreateLocalization(IDictionary<string, string> strings)
    {
        var localization = Substitute.For<ILocalizationService>();
        localization.GetString(Arg.Any<string>())
            .Returns(callInfo => strings.TryGetValue(callInfo.Arg<string>(), out var value)
                ? value
                : callInfo.Arg<string>());
        return localization;
    }

    internal static GameViewModel CreateCustomGame(
        ILocalizationService? localization = null,
        ISaveStore? store = null,
        TimeProvider? timeProvider = null,
        bool bagAcquired = false,
        IApplicationExitService? applicationExit = null)
    {
        var loc = localization ?? CreateLocalization();
        var quest = new VovachkaQuest(
            PresentationTestWorld.CreateDefinition(),
            store ?? new InMemorySaveStore().Store,
            FixedNow,
            timeProvider ?? new ManualTimeProvider(FixedNow));
        if (bagAcquired)
        {
            quest.Session.State.Flags.Add(Flags.BagAcquired);
        }

        return applicationExit is null
            ? new GameViewModel(quest, loc)
            : new GameViewModel(quest, loc, applicationExit);
    }

    internal static GameViewModel CreateCustomGameWithBag(
        ILocalizationService? localization = null,
        ISaveStore? store = null,
        TimeProvider? timeProvider = null) =>
        CreateCustomGame(localization, store, timeProvider, bagAcquired: true);

    internal static GameViewModel CreateAct1Game(
        ILocalizationService? localization = null,
        ISaveStore? store = null,
        TimeProvider? timeProvider = null,
        bool dismissIntro = true,
        IApplicationExitService? applicationExit = null)
    {
        var loc = localization ?? CreateLocalization();
        var quest = new VovachkaQuest(
            store ?? new InMemorySaveStore().Store,
            FixedNow,
            timeProvider ?? new ManualTimeProvider(FixedNow));
        var game = applicationExit is null
            ? new GameViewModel(quest, loc)
            : new GameViewModel(quest, loc, applicationExit);
        if (dismissIntro)
        {
            game.AttachHandlers();
            DismissIntroDialogue(game);
        }

        return game;
    }

    internal static void DismissIntroDialogue(GameViewModel game)
    {
        if (!game.Dialogue.IsActive)
        {
            return;
        }

        if (game.Dialogue.HasText)
        {
            game.Dialogue.Continue();
        }
    }

    internal static void RaiseLanguageChanged(ILocalizationService localization) =>
        localization.LanguageChanged += Raise.Event();
}
