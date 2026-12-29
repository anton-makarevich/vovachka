using Sanet.Localization;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

/// <summary>Creates a <see cref="GameViewModel"/> and wires its child view models.</summary>
public sealed class GameViewModelFactory
{
    private readonly IGameViewModelChildFactory _childFactory;

    /// <summary>Creates a factory using the default child view models.</summary>
    public GameViewModelFactory()
        : this(DefaultGameViewModelChildFactory.Instance)
    {
    }

    /// <summary>Creates a factory using the supplied child view model factory.</summary>
    public GameViewModelFactory(IGameViewModelChildFactory childFactory)
    {
        ArgumentNullException.ThrowIfNull(childFactory);
        _childFactory = childFactory;
    }

    /// <summary>Creates and wires a root game view model for the supplied quest and localization.</summary>
    public GameViewModel Create(
        VovachkaQuest quest,
        ILocalizationService localization,
        IApplicationExitService? applicationExit = null)
    {
        ArgumentNullException.ThrowIfNull(quest);
        ArgumentNullException.ThrowIfNull(localization);
        return new GameViewModel(CreateComponents(
            quest,
            localization,
            _childFactory,
            applicationExit ?? NullApplicationExitService.Instance));
    }

    internal static GameViewModelComponents CreateDefaultComponents(
        VovachkaQuest quest,
        ILocalizationService localization,
        IApplicationExitService? applicationExit = null) =>
        CreateComponents(
            quest,
            localization,
            DefaultGameViewModelChildFactory.Instance,
            applicationExit ?? NullApplicationExitService.Instance);

    private static GameViewModelComponents CreateComponents(
        VovachkaQuest quest,
        ILocalizationService localization,
        IGameViewModelChildFactory childFactory,
        IApplicationExitService applicationExit)
    {
        ArgumentNullException.ThrowIfNull(quest);
        ArgumentNullException.ThrowIfNull(localization);
        ArgumentNullException.ThrowIfNull(childFactory);
        ArgumentNullException.ThrowIfNull(applicationExit);
        var host = new GameSessionHost(quest, localization, applicationExit);
        var toolbar = childFactory.CreateToolbar(host, localization);
        host.AttachToolbar(toolbar);
        var scene = childFactory.CreateScene(host, localization);
        var inventory = childFactory.CreateInventory(host, localization);
        var messageLog = childFactory.CreateMessageLog(localization);
        var dialogue = childFactory.CreateDialogue(host, localization);
        var saveLoad = childFactory.CreateSaveLoad(host, localization);
        var menu = childFactory.CreateMenu(host);
        var settings = childFactory.CreateSettings(host, localization);
        var gameOver = childFactory.CreateGameOver(host, localization);
        return new GameViewModelComponents(
            host,
            toolbar,
            scene,
            inventory,
            messageLog,
            dialogue,
            saveLoad,
            menu,
            settings,
            gameOver);
    }
}
