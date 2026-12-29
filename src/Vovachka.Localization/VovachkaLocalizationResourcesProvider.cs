using System.Reflection;
using Sanet.Localization;
using Sanet.Localization.Providers;

namespace Sanet.Vovachka.Localization;

/// <summary>
/// Adapts <see cref="EmbeddedResourcesProvider"/> so the neutral resource set is exposed as
/// Belarusian (<c>be</c>) while additional resources, including English (<c>en</c>), remain
/// selectable. Sanet.Localization 0.3.0 hard-codes the default language code as <c>en</c>.
/// </summary>
public sealed class VovachkaLocalizationResourcesProvider : ILocalizationResourcesProvider
{
    private readonly EmbeddedResourcesProvider _inner;
    private readonly List<Language> _languages;

    /// <summary>Creates the provider for embedded resources with the supplied base name.</summary>
    public VovachkaLocalizationResourcesProvider(Assembly resourceAssembly, string resourceBaseName)
    {
        ArgumentNullException.ThrowIfNull(resourceAssembly);
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceBaseName);
        _inner = new EmbeddedResourcesProvider(resourceAssembly, resourceBaseName);
        _languages =
        [
            .. _inner.GetAvailableLanguages()
                .Select(language => language.IsDefault
                    ? new Language(LocalizationResourcesAnchor.DefaultLanguageCode, true, language.Name)
                    : new Language(language.Code, false, language.Name))
        ];
    }

    /// <inheritdoc />
    public List<Language> GetAvailableLanguages() => [.. _languages];

    /// <inheritdoc />
    public Dictionary<string, string> GetStrings(Language language)
    {
        ArgumentNullException.ThrowIfNull(language);
        var innerLanguage = language.IsDefault
            ? new Language(
                LocalizationResourcesAnchor.InnerDefaultLanguageCode,
                true,
                language.Name)
            : language;
        return _inner.GetStrings(innerLanguage);
    }
}
