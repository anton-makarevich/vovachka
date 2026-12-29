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

    [Fact]
    public void Languages_WhenServiceProvidesLanguages_ReturnsThem()
    {
        var languages = new List<Language>
        {
            new(LocalizationResourcesAnchor.DefaultLanguageCode, true, "Беларуская"),
            new(LocalizationResourcesAnchor.EnglishLanguageCode, false, "English")
        };
        var localization = Substitute.For<ILocalizationService>();
        localization.Languages.Returns(languages);
        var settings = new SettingsViewModel(localization);

        settings.Languages.ShouldBe(languages);
    }

    [Fact]
    public void LanguagesAndLanguageOptions_WhenServiceHasNoLanguages_AreEmpty()
    {
        var localization = Substitute.For<ILocalizationService>();
        var settings = new SettingsViewModel(localization);

        settings.Languages.ShouldBeEmpty();
        settings.LanguageOptions.ShouldBeEmpty();
    }

    [Fact]
    public void LanguageOptions_ProjectsDisplayNamesSelectionAndNameFallback()
    {
        var selected = new Language("en", false, "English");
        var unnamed = new Language("xx", false, null);
        var localization = Substitute.For<ILocalizationService>();
        localization.Languages.Returns([selected, unnamed]);
        localization.ActiveLanguage.Returns(selected);
        var settings = new SettingsViewModel(localization);

        var options = settings.LanguageOptions;

        options.ShouldBe(
        [
            new SettingsLanguageOption("en", "English", true),
            new SettingsLanguageOption("xx", "xx", false)
        ]);
    }

    [Fact]
    public void SelectLanguage_WhenCodeIsUnknown_LeavesActiveLanguageUnchanged()
    {
        var localization = CreateRealLocalization();
        var settings = new SettingsViewModel(localization);

        settings.SelectLanguage("unknown");

        localization.ActiveLanguage.Code.ShouldBe(LocalizationResourcesAnchor.DefaultLanguageCode);
    }

    [Fact]
    public void SelectLanguageCommand_WhenCodeIsAvailable_AppliesLanguage()
    {
        var localization = CreateRealLocalization();
        var settings = new SettingsViewModel(localization);

        settings.SelectLanguageCommand.CanExecute(
            LocalizationResourcesAnchor.EnglishLanguageCode).ShouldBeTrue();
        settings.SelectLanguageCommand.Execute(LocalizationResourcesAnchor.EnglishLanguageCode);

        localization.ActiveLanguage.Code.ShouldBe(LocalizationResourcesAnchor.EnglishLanguageCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("unknown")]
    public void SelectLanguageCommand_WithUnavailableCode_CannotExecute(string languageCode)
    {
        var localization = CreateRealLocalization();
        var settings = new SettingsViewModel(localization);

        settings.SelectLanguageCommand.CanExecute(languageCode).ShouldBeFalse();
    }

    private static LocalizationService CreateRealLocalization() =>
        new(new VovachkaLocalizationResourcesProvider(
            typeof(LocalizationResourcesAnchor).Assembly,
            LocalizationResourcesAnchor.ResourceBaseName));
}
