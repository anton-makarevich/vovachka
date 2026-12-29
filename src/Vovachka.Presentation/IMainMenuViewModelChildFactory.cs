using Sanet.Localization;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

/// <summary>Creates child view models composed by the main menu.</summary>
public interface IMainMenuViewModelChildFactory
{
    /// <summary>Creates the main-menu settings view model.</summary>
    SettingsViewModel CreateSettings(ILocalizationService localization, Func<bool> canOpen);
}
