using Sanet.Localization;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal sealed class GameSessionHost : IGameSessionHost
{
    private ToolbarViewModel? _toolbar;
    private GameViewModel? _game;

    internal GameSessionHost(VovachkaQuest quest, ILocalizationService localization)
    {
        Quest = quest;
        Localization = localization;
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

    public void OnOperationStateChanged() => Game.OnOperationStateChanged();

    public InteractionOutcome Execute(Func<QuestSession, InteractionOutcome> command) =>
        Game.Execute(command);

    public void OnToolSelectionChanged() => Game.OnToolSelectionChanged();

    public void OnSessionReplaced() => Game.OnSessionReplaced();

    public void OnOverlayStateChanged() => Game.OnOverlayStateChanged();

    public InteractionOutcome RejectInput() => Game.RejectInput();

    internal void AttachToolbar(ToolbarViewModel toolbar) => _toolbar = toolbar;

    internal void AttachGame(GameViewModel game) => _game = game;

    private GameViewModel Game =>
        _game ?? throw new InvalidOperationException("The game view model is not attached.");
}
