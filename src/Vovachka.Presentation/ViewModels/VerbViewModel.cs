using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>One selectable verb in the interaction toolbar.</summary>
public sealed class VerbViewModel : BindableBase
{
    private string _name;
    private bool _isSelected;

    /// <summary>Creates a verb view model from its definition and localized name.</summary>
    public VerbViewModel(VerbDefinition definition, ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(localization);
        Id = definition.Id;
        NameKey = definition.Name;
        CursorKey = definition.CursorKey;
        AcceptsScenePosition = definition.AcceptsScenePosition;
        AcceptsTarget = definition.AcceptsTarget;
        DefaultApproach = definition.DefaultApproach;
        _name = LocalizationHelper.Resolve(localization, definition.Name);
    }

    /// <summary>Stable verb identifier.</summary>
    public VerbId Id { get; }

    /// <summary>String form of the stable verb identifier for UI bindings.</summary>
    public string IdValue => Id.Value;

    /// <summary>Localization key for the verb name.</summary>
    public TextKey NameKey { get; }

    /// <summary>Localized verb name.</summary>
    public string Name
    {
        get => _name;
        private set => SetProperty(ref _name, value);
    }

    /// <summary>Optional cursor asset key declared by content.</summary>
    public string? CursorKey { get; }

    /// <summary>Whether the verb accepts scene-space positions.</summary>
    public bool AcceptsScenePosition { get; }

    /// <summary>Whether the verb accepts interaction targets.</summary>
    public bool AcceptsTarget { get; }

    /// <summary>Default approach declared by content.</summary>
    public InteractionApproach DefaultApproach { get; }

    /// <summary>Whether this verb is the active toolbar selection.</summary>
    public bool IsSelected
    {
        get => _isSelected;
        internal set => SetProperty(ref _isSelected, value);
    }

    internal void RefreshLocalization(ILocalizationService localization) =>
        Name = LocalizationHelper.Resolve(localization, NameKey);
}
