namespace Sanet.Vovachka.Localization;

/// <summary>Anchors the embedded localization resources to the Vovachka.Localization assembly.</summary>
public static class LocalizationResourcesAnchor
{
    /// <summary>Base name of the embedded default-language resource set.</summary>
    public const string ResourceBaseName = "Sanet.Vovachka.Localization.Strings";

    /// <summary>Language code exposed for the neutral (default) resource set.</summary>
    public const string DefaultLanguageCode = "be";

    /// <summary>Language code for the selectable English resource set.</summary>
    public const string EnglishLanguageCode = "en";

    /// <summary>Default language code assumed by the pinned Sanet.Localization provider.</summary>
    public const string InnerDefaultLanguageCode = "en";
}
