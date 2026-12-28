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
    private bool _isActiveTool;

    /// <summary>Creates an inventory item view model from its definition and count.</summary>
    public InventoryItemViewModel(
        ItemDefinition definition,
        int count,
        bool isActiveTool,
        ILocalizationService localization,
        IReadOnlyList<int>? descriptionArguments = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(localization);
        Id = definition.Id;
        NameKey = definition.Name;
        DescriptionKey = definition.Description;
        IconKey = definition.IconKey;
        _count = count;
        _isActiveTool = isActiveTool;
        _name = LocalizationHelper.Resolve(localization, NameKey);
        _description = LocalizationHelper.Resolve(localization, DescriptionKey, descriptionArguments);
    }

    /// <summary>Stable item identifier.</summary>
    public ItemId Id { get; }

    /// <summary>String form of the stable item identifier for UI bindings.</summary>
    public string IdValue => Id.Value;

    /// <summary>Localization key for the item name.</summary>
    public TextKey NameKey { get; }

    /// <summary>Localization key for the item description.</summary>
    public TextKey DescriptionKey { get; }

    /// <summary>Optional icon asset key.</summary>
    public string? IconKey { get; }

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

    /// <summary>Whether this item is the active tool cursor.</summary>
    public bool IsActiveTool
    {
        get => _isActiveTool;
        internal set => SetProperty(ref _isActiveTool, value);
    }

    internal void RefreshLocalization(
        ILocalizationService localization,
        IReadOnlyList<int>? descriptionArguments = null)
    {
        Name = LocalizationHelper.Resolve(localization, NameKey);
        Description = LocalizationHelper.Resolve(localization, DescriptionKey, descriptionArguments);
    }
}
