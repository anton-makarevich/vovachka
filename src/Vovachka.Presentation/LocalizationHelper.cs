using Sanet.Localization;
using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation;

internal static class LocalizationHelper
{
    internal static string Resolve(ILocalizationService localization, TextKey key)
    {
        ArgumentNullException.ThrowIfNull(localization);
        return localization.GetString(key.Value);
    }

    internal static string? ResolveNullable(ILocalizationService localization, TextKey? key) =>
        key is null ? null : Resolve(localization, key.Value);
}
