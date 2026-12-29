using System.Reflection;
using Sanet.Quest.Core;
using Sanet.Vovachka.Localization;

namespace Sanet.Vovachka.Presentation.Tests;

public class LocalizationLifecycleTests
{
    [Fact]
    public void Resources_DefaultLanguage_ContainsEveryPresentationTextKey()
    {
        var assembly = typeof(LocalizationResourcesAnchor).Assembly;
        var provider = new VovachkaLocalizationResourcesProvider(
            assembly,
            LocalizationResourcesAnchor.ResourceBaseName);
        var defaultLanguage = provider.GetAvailableLanguages().Single(language => language.IsDefault);
        defaultLanguage.Code.ShouldBe(LocalizationResourcesAnchor.DefaultLanguageCode);
        var strings = provider.GetStrings(defaultLanguage);
        var keys = typeof(PresentationTexts)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.FieldType == typeof(TextKey))
            .Select(field => ((TextKey)field.GetValue(null)!).Value)
            .ToList();

        keys.ShouldNotBeEmpty();
        foreach (var key in keys)
        {
            strings.ContainsKey(key).ShouldBeTrue($"Missing presentation resource key '{key}'.");
            strings[key].ShouldNotBeNullOrWhiteSpace();
        }
    }

    [Fact]
    public void Resources_EnglishLanguage_ContainsEveryPresentationTextKey()
    {
        var provider = new VovachkaLocalizationResourcesProvider(
            typeof(LocalizationResourcesAnchor).Assembly,
            LocalizationResourcesAnchor.ResourceBaseName);
        var english = provider.GetAvailableLanguages().Single(language =>
            language.Code == LocalizationResourcesAnchor.EnglishLanguageCode);
        var strings = provider.GetStrings(english);
        var keys = typeof(PresentationTexts)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.FieldType == typeof(TextKey))
            .Select(field => ((TextKey)field.GetValue(null)!).Value)
            .ToList();

        foreach (var key in keys)
        {
            strings.ContainsKey(key).ShouldBeTrue($"Missing English presentation resource key '{key}'.");
            strings[key].ShouldNotBeNullOrWhiteSpace();
        }
    }
}
