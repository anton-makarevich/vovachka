using Sanet.Localization;
using Sanet.Vovachka.Localization;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class SettingsViewModelTests
{
    [Fact]
    public void Constructor_ProjectsLocalizedLabelsAndClosedState()
    {
        var settings = new SettingsViewModel(TestGameFactory.CreateLocalization());

        settings.TitleLabel.ShouldBe("loc:ui.settings.title");
        settings.LanguageLabel.ShouldBe("loc:ui.settings.language");
        settings.CloseLabel.ShouldBe("loc:ui.settings.close");
        settings.IsOpen.ShouldBeFalse();
        settings.OpenCommand.CanExecute(null).ShouldBeTrue();
        settings.CloseCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void OpenAndCloseCommands_UpdateOpenStateAndCommandAvailability()
    {
        var settings = new SettingsViewModel(TestGameFactory.CreateLocalization());

        settings.OpenCommand.Execute(null);
        settings.IsOpen.ShouldBeTrue();
        settings.OpenCommand.CanExecute(null).ShouldBeFalse();
        settings.CloseCommand.CanExecute(null).ShouldBeTrue();

        settings.CloseCommand.Execute(null);
        settings.IsOpen.ShouldBeFalse();
        settings.OpenCommand.CanExecute(null).ShouldBeTrue();
        settings.CloseCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void SelectLanguage_AppliesImmediatelyAndSharesSelectionBetweenMenus()
    {
        var localization = new LocalizationService(new VovachkaLocalizationResourcesProvider(
            typeof(LocalizationResourcesAnchor).Assembly,
            LocalizationResourcesAnchor.ResourceBaseName));
        var mainMenuSettings = new SettingsViewModel(localization);
        var gameSettings = new SettingsViewModel(localization);
        mainMenuSettings.AttachHandlers();
        gameSettings.AttachHandlers();

        mainMenuSettings.SelectLanguage(LocalizationResourcesAnchor.EnglishLanguageCode);

        localization.ActiveLanguage.Code.ShouldBe(LocalizationResourcesAnchor.EnglishLanguageCode);
        mainMenuSettings.SelectedLanguage!.Code.ShouldBe(LocalizationResourcesAnchor.EnglishLanguageCode);
        gameSettings.SelectedLanguage!.Code.ShouldBe(LocalizationResourcesAnchor.EnglishLanguageCode);
        mainMenuSettings.TitleLabel.ShouldBe("Settings");
        gameSettings.CloseLabel.ShouldBe("Close");
        localization.GetString("hall.close-wardrobe-first").ShouldBe("I need to close the wardrobe first.");
    }

    [Fact]
    public void AttachHandlers_WhenCalledTwice_RefreshesLabelSubscriptionOnce()
    {
        var translations = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ui.settings.title"] = "Title-1"
        };
        var localization = TestGameFactory.CreateLocalization(translations);
        var settings = new SettingsViewModel(localization);

        settings.AttachHandlers();
        localization.ClearReceivedCalls();
        settings.AttachHandlers();
        translations["ui.settings.title"] = "Title-2";
        TestGameFactory.RaiseLanguageChanged(localization);

        settings.TitleLabel.ShouldBe("Title-2");
        localization.Received(1).GetString("ui.settings.title");

        settings.DetachHandlers();
        translations["ui.settings.title"] = "Title-3";
        TestGameFactory.RaiseLanguageChanged(localization);
        settings.TitleLabel.ShouldBe("Title-2");
    }

    [Fact]
    public void Open_WhenCanOpenPredicateRejects_StaysClosed()
    {
        var settings = new SettingsViewModel(
            TestGameFactory.CreateLocalization(),
            canOpen: () => false);

        settings.OpenCommand.Execute(null);

        settings.IsOpen.ShouldBeFalse();
        settings.OpenCommand.CanExecute(null).ShouldBeFalse();
    }
}
