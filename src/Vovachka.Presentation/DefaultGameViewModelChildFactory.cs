using Sanet.Localization;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal sealed class DefaultGameViewModelChildFactory : IGameViewModelChildFactory
{
    internal static DefaultGameViewModelChildFactory Instance { get; } = new();

    private DefaultGameViewModelChildFactory()
    {
    }

    public ToolbarViewModel CreateToolbar(
        IGameSessionHost host,
        ILocalizationService localization) =>
        new(host, localization);

    public SceneViewModel CreateScene(
        IGameSessionHost host,
        ILocalizationService localization) =>
        new(host, localization);

    public InventoryViewModel CreateInventory(
        IGameSessionHost host,
        ILocalizationService localization) =>
        new(host, localization);

    public MessageLogViewModel CreateMessageLog(ILocalizationService localization) =>
        new(localization);

    public DialogueViewModel CreateDialogue(
        IGameSessionHost host,
        ILocalizationService localization) =>
        new(host, localization);

    public SaveLoadViewModel CreateSaveLoad(
        IGameSessionHost host,
        ILocalizationService localization) =>
        new(host, localization);

    public MenuViewModel CreateMenu(IGameSessionHost host) => new(host);

    public SettingsViewModel CreateSettings(
        IGameSessionHost host,
        ILocalizationService localization) =>
        new(localization, host.OnSettingsStateChanged, () => host.CanOpenSettings);

    public GameOverViewModel CreateGameOver(
        IGameSessionHost host,
        ILocalizationService localization) =>
        new(host, localization);
}
