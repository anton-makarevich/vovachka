using System.Globalization;
using Sanet.Localization;
using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation;

internal static class LocalizationHelper
{
    internal static string Resolve(ILocalizationService localization, TextKey key) =>
        Resolve(localization, key, arguments: null);

    internal static string Resolve(
        ILocalizationService localization,
        TextKey key,
        IReadOnlyList<int>? arguments)
    {
        ArgumentNullException.ThrowIfNull(localization);
        var template = localization.GetString(key.Value);
        if (arguments is null || arguments.Count == 0)
        {
            return template;
        }

        try
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                template,
                arguments.Select(value => (object)value).ToArray());
        }
        catch (FormatException)
        {
            return template;
        }
    }

    internal static string? ResolveNullable(ILocalizationService localization, TextKey? key) =>
        key is null ? null : Resolve(localization, key.Value);
}
