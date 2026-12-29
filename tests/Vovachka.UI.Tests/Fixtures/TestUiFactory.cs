using Sanet.Localization;
using Sanet.MVVM.Core.Services;
using Sanet.Quest.Rules;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Persistence;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Tests.Fixtures;

internal static class TestUiFactory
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

    internal static GameViewModel CreateGame(
        ILocalizationService? localization = null,
        ISaveStore? store = null,
        TimeProvider? timeProvider = null,
        Sanet.Vovachka.Presentation.IApplicationExitService? applicationExit = null)
    {
        var loc = localization ?? CreateLocalization();
        var quest = new VovachkaQuest(
            store ?? new InMemorySaveStore().Store,
            FixedNow,
            timeProvider ?? new ManualTimeProvider(FixedNow));
        var game = applicationExit is null
            ? new GameViewModel(quest, loc)
            : new GameViewModel(quest, loc, applicationExit);
        game.AttachHandlers();
        DismissIntroDialogue(game);
        game.DetachHandlers();
        return game;
    }

    internal static void EndWithSuicide(GameViewModel game)
    {
        game.Update(TimeSpan.Zero);
        game.Session.State.Inventory.Add(Items.Hammer);
        game.Session.State.Variables[Sanet.Vovachka.Game.Ids.Variables.HammerHits] = 2;
        game.Execute(session => session.Interact(new InteractionRequest(
            Verbs.Use,
            Items.Hammer,
            new InteractionTarget.Actor(Actors.Hero))));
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

    internal static MainMenuViewModel CreateMainMenu(
        ILocalizationService? localization = null,
        ISaveStore? store = null,
        INavigationService? navigation = null)
    {
        var quest = new VovachkaQuest(
            store ?? new InMemorySaveStore().Store,
            FixedNow,
            new ManualTimeProvider(FixedNow));
        var menu = new MainMenuViewModel(quest, localization ?? CreateLocalization());
        if (navigation is not null)
        {
            menu.SetNavigationService(navigation);
        }

        return menu;
    }

    internal static void RaiseLanguageChanged(ILocalizationService localization) =>
        localization.LanguageChanged += Raise.Event();

    internal static void TakeHallBag(GameViewModel game)
    {
        game.Toolbar.SelectVerb(Verbs.Use);
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        game.Update(TimeSpan.FromSeconds(5));
        game.Scene.ClickHotspot(Hotspots.HallWardrobeInterior);
    }

    internal static void TakeHallLetterAndCloseWardrobe(GameViewModel game)
    {
        TakeHallBag(game);
        game.Scene.ClickHotspot(Hotspots.HallWardrobeDoor);
        game.Scene.ClickHotspot(Hotspots.HallLetter);
        game.Update(TimeSpan.FromSeconds(5));
    }
}
