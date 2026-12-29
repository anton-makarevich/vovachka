using Sanet.Localization;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

/// <summary>Creates the default child view models composed by the main menu.</summary>
public sealed class DefaultMainMenuViewModelChildFactory : IMainMenuViewModelChildFactory
{
    /// <summary>Shared stateless instance used for default main-menu construction.</summary>
    public static DefaultMainMenuViewModelChildFactory Instance { get; } = new();

    private DefaultMainMenuViewModelChildFactory()
    {
    }

    /// <inheritdoc />
    public SettingsViewModel CreateSettings(ILocalizationService localization, Func<bool> canOpen) =>
        new(localization, canOpen: canOpen);
}
