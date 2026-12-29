using Sanet.Localization;
using Sanet.MVVM.Core.Services;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal sealed class GameSessionHost : IGameSessionHost
{
    private readonly IApplicationExitService _applicationExit;
    private ToolbarViewModel? _toolbar;
    private GameViewModel? _game;

    internal GameSessionHost(
        VovachkaQuest quest,
        ILocalizationService localization,
        IApplicationExitService applicationExit)
    {
        Quest = quest;
        Localization = localization;
        _applicationExit = applicationExit;
    }

    public VovachkaQuest Quest { get; }

    public ILocalizationService Localization { get; }

    public ToolbarViewModel Toolbar =>
        _toolbar ?? throw new InvalidOperationException("The toolbar view model is not attached.");

    public bool InputLocked => Game.InputLocked;

    public bool CanAcceptGameplayInput => Game.CanAcceptGameplayInput;

    public bool CanInteractWithInventory => Game.CanInteractWithInventory;

    public bool CanOpenInventory => Game.CanOpenInventory;

    public bool CanOpenMenu => Game.CanOpenMenu;

    public bool CanOpenSaveLoad => Game.CanOpenSaveLoad;

    public bool IsSettingsOpen => Game.IsSettingsOpen;

    public bool CanOpenSettings => Game.CanOpenSettings;

    public void OnOperationStateChanged() => Game.OnOperationStateChanged();

    public InteractionOutcome Execute(Func<QuestSession, InteractionOutcome> command) =>
        Game.Execute(command);

    public void OnToolSelectionChanged() => Game.OnToolSelectionChanged();

    public void OnSessionReplaced() => Game.OnSessionReplaced();

    public void OnOverlayStateChanged() => Game.OnOverlayStateChanged();

    public void OnSettingsStateChanged() => Game.OnSettingsStateChanged();

    public InteractionOutcome RejectInput() => Game.RejectInput();

    public void OpenSaveLoad() => Game.SaveLoad.OpenLoadOnly();

    public async Task NavigateToMainMenuAsync()
    {
        INavigationService navigation;
        try
        {
            navigation = Game.NavigationService;
        }
        catch (ArgumentNullException)
        {
            return;
        }

        try
        {
            if (navigation.HasViewModel<MainMenuViewModel>())
            {
                await navigation.NavigateToRootAsync();
                return;
            }

            var mainMenu = await navigation.GetNewViewModelAsync<MainMenuViewModel>();
            if (mainMenu is null)
            {
                return;
            }

            await navigation.NavigateToViewModelAsync(mainMenu);
        }
        catch (InvalidOperationException)
        {
            // Navigation failures keep the Game Over screen open for another action.
        }
    }

    public void RequestExit() => _applicationExit.RequestExit();

    internal void AttachToolbar(ToolbarViewModel toolbar) => _toolbar = toolbar;

    internal void AttachGame(GameViewModel game) => _game = game;

    private GameViewModel Game =>
        _game ?? throw new InvalidOperationException("The game view model is not attached.");
}
