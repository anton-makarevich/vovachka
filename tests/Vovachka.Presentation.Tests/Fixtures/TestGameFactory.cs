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
        bool bagAcquired = false)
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

        return new GameViewModel(quest, loc);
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
        bool dismissIntro = true)
    {
        var loc = localization ?? CreateLocalization();
        var quest = new VovachkaQuest(
            store ?? new InMemorySaveStore().Store,
            FixedNow,
            timeProvider ?? new ManualTimeProvider(FixedNow));
        var game = new GameViewModel(quest, loc);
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
