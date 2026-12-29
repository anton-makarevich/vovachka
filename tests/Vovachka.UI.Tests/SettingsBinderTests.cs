using Sanet.Localization;
using Sanet.Vovachka.Localization;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Binding;

namespace Sanet.Vovachka.UI.Tests;

public class SettingsBinderTests
{
    [Fact]
    public void Attach_ProjectsVisibilityLabelsAndLanguageSelection()
    {
        var localization = CreateLocalization();
        var settings = new SettingsViewModel(localization);
        settings.AttachHandlers();
        var visual = Substitute.For<ISettingsVisual>();
        using var sut = new SettingsBinder(settings, visual);

        sut.Attach();

        visual.Received(1).SetVisible(false);
        visual.Received(1).SetLabels(new SettingsLabels("Опцыі", "Мова", "Закрыць"));
        visual.Received(1).SetLanguages(Arg.Is<IReadOnlyList<SettingsLanguageVisualState>>(languages =>
            languages.Count == 2 &&
            languages[0] == new SettingsLanguageVisualState("be", "Беларуская", true) &&
            languages[1] == new SettingsLanguageVisualState("en", "English", false)));
    }

    [Fact]
    public void Attach_WhenCalledTwice_ProjectsInitialStateOnlyOnce()
    {
        var localization = CreateLocalization();
        var settings = new SettingsViewModel(localization);
        var visual = Substitute.For<ISettingsVisual>();
        using var sut = new SettingsBinder(settings, visual);
        sut.Attach();
        visual.ClearReceivedCalls();

        sut.Attach();

        sut.IsAttached.ShouldBeTrue();
        visual.DidNotReceive().SetVisible(Arg.Any<bool>());
        visual.DidNotReceive().SetLabels(Arg.Any<SettingsLabels>());
        visual.DidNotReceive().SetLanguages(Arg.Any<IReadOnlyList<SettingsLanguageVisualState>>());
    }

    [Fact]
    public void SelectLanguage_AppliesImmediatelyAndRefreshesVisual()
    {
        var localization = CreateLocalization();
        var settings = new SettingsViewModel(localization);
        settings.AttachHandlers();
        var visual = Substitute.For<ISettingsVisual>();
        using var sut = new SettingsBinder(settings, visual);
        sut.Attach();
        visual.ClearReceivedCalls();

        sut.SelectLanguage(LocalizationResourcesAnchor.EnglishLanguageCode);

        localization.ActiveLanguage.Code.ShouldBe(LocalizationResourcesAnchor.EnglishLanguageCode);
        visual.Received().SetLabels(new SettingsLabels("Settings", "Language", "Close"));
        visual.Received().SetLanguages(Arg.Is<IReadOnlyList<SettingsLanguageVisualState>>(languages =>
            languages.Count == 2 &&
            languages[0] == new SettingsLanguageVisualState("be", "Беларуская", false) &&
            languages[1] == new SettingsLanguageVisualState("en", "English", true)));
    }

    [Fact]
    public void VisualEvents_OpenCloseAndSelectLanguageThroughViewModel()
    {
        var localization = CreateLocalization();
        var settings = new SettingsViewModel(localization);
        settings.AttachHandlers();
        var visual = Substitute.For<ISettingsVisual>();
        using var sut = new SettingsBinder(settings, visual);
        sut.Attach();

        sut.Open();
        settings.IsOpen.ShouldBeTrue();
        visual.LanguageSelected += Raise.Event<Action<string>>(
            LocalizationResourcesAnchor.EnglishLanguageCode);
        localization.ActiveLanguage.Code.ShouldBe(LocalizationResourcesAnchor.EnglishLanguageCode);
        visual.CloseClicked += Raise.Event<Action>();

        settings.IsOpen.ShouldBeFalse();
        visual.Received().SetVisible(true);
        visual.Received().SetVisible(false);
    }

    [Fact]
    public void Detach_StopsVisualInput()
    {
        var localization = CreateLocalization();
        var settings = new SettingsViewModel(localization);
        var visual = Substitute.For<ISettingsVisual>();
        using var sut = new SettingsBinder(settings, visual);
        sut.Attach();
        sut.Open();
        settings.IsOpen.ShouldBeTrue();
        sut.Detach();

        visual.CloseClicked += Raise.Event<Action>();
        visual.LanguageSelected += Raise.Event<Action<string>>(
            LocalizationResourcesAnchor.EnglishLanguageCode);

        settings.IsOpen.ShouldBeTrue();
        localization.ActiveLanguage.Code.ShouldBe(LocalizationResourcesAnchor.DefaultLanguageCode);
        sut.IsAttached.ShouldBeFalse();
    }

    private static ILocalizationService CreateLocalization() =>
        new LocalizationService(new VovachkaLocalizationResourcesProvider(
            typeof(LocalizationResourcesAnchor).Assembly,
            LocalizationResourcesAnchor.ResourceBaseName));
}
