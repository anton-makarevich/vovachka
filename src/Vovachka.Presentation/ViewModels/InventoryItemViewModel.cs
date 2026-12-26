using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Presentation projection of one owned inventory stack.</summary>
public sealed class InventoryItemViewModel : BindableBase
{
    private int _count;
    private string _name;
    private string _description;
    private string? _lookText;
    private string? _useText;
    private bool _isActiveTool;

    /// <summary>Creates an inventory item view model from its definition and count.</summary>
    public InventoryItemViewModel(
        ItemDefinition definition,
        int count,
        bool isActiveTool,
        ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(localization);
        Id = definition.Id;
        NameKey = definition.Name;
        DescriptionKey = definition.Description;
        LookKey = definition.LookText;
        UseKey = definition.UseText;
        IconKey = definition.IconKey;
        Stackable = definition.Stackable;
        _count = count;
        _isActiveTool = isActiveTool;
        _name = LocalizationHelper.Resolve(localization, NameKey);
        _description = LocalizationHelper.Resolve(localization, DescriptionKey);
        _lookText = LocalizationHelper.ResolveNullable(localization, LookKey);
        _useText = LocalizationHelper.ResolveNullable(localization, UseKey);
    }

    /// <summary>Stable item identifier.</summary>
    public ItemId Id { get; }

    /// <summary>String form of the stable item identifier for UI bindings.</summary>
    public string IdValue => Id.Value;

    /// <summary>Localization key for the item name.</summary>
    public TextKey NameKey { get; }

    /// <summary>Localization key for the item description.</summary>
    public TextKey DescriptionKey { get; }

    /// <summary>Optional localization key for the look response.</summary>
    public TextKey? LookKey { get; }

    /// <summary>Optional localization key for the use response.</summary>
    public TextKey? UseKey { get; }

    /// <summary>Optional icon asset key.</summary>
    public string? IconKey { get; }

    /// <summary>Whether the item can stack in inventory.</summary>
    public bool Stackable { get; }

    /// <summary>Number of items in the stack.</summary>
    public int Count
    {
        get => _count;
        internal set => SetProperty(ref _count, value);
    }

    /// <summary>Localized item name.</summary>
    public string Name
    {
        get => _name;
        private set => SetProperty(ref _name, value);
    }

    /// <summary>Localized item description.</summary>
    public string Description
    {
        get => _description;
        private set => SetProperty(ref _description, value);
    }

    /// <summary>Localized look response, when content declares one.</summary>
    public string? LookText
    {
        get => _lookText;
        private set => SetProperty(ref _lookText, value);
    }

    /// <summary>Localized use response, when content declares one.</summary>
    public string? UseText
    {
        get => _useText;
        private set => SetProperty(ref _useText, value);
    }

    /// <summary>Whether this item is the active tool cursor.</summary>
    public bool IsActiveTool
    {
        get => _isActiveTool;
        internal set => SetProperty(ref _isActiveTool, value);
    }

    internal void RefreshLocalization(ILocalizationService localization)
    {
        Name = LocalizationHelper.Resolve(localization, NameKey);
        Description = LocalizationHelper.Resolve(localization, DescriptionKey);
        LookText = LocalizationHelper.ResolveNullable(localization, LookKey);
        UseText = LocalizationHelper.ResolveNullable(localization, UseKey);
    }
}
