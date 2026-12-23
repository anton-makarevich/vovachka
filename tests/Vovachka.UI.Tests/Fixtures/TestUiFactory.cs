using Sanet.Localization;
using Sanet.MVVM.Core.Services;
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
        TimeProvider? timeProvider = null)
    {
        var quest = new VovachkaQuest(
            store ?? new InMemorySaveStore().Store,
            FixedNow,
            timeProvider ?? new ManualTimeProvider(FixedNow));
        return new GameViewModel(quest, localization ?? CreateLocalization());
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
