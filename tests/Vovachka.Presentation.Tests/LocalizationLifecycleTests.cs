using System.Reflection;
using Sanet.Localization.Providers;
using Sanet.Quest.Core;
using Sanet.Vovachka.Localization;

namespace Sanet.Vovachka.Presentation.Tests;

public class LocalizationLifecycleTests
{
    [Fact]
    public void Resources_DefaultLanguage_ContainsEveryPresentationTextKey()
    {
        var assembly = typeof(LocalizationResourcesAnchor).Assembly;
        var provider = new EmbeddedResourcesProvider(assembly, LocalizationResourcesAnchor.ResourceBaseName);
        var defaultLanguage = provider.GetAvailableLanguages().Single(language => language.IsDefault);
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
}
