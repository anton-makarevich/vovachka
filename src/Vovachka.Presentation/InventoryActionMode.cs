namespace Sanet.Vovachka.Presentation;

/// <summary>Action performed when an inventory item is clicked.</summary>
public enum InventoryActionMode
{
    /// <summary>Selects the item as the active tool, or combines it with the active tool.</summary>
    Select,

    /// <summary>Looks at the item using the look verb.</summary>
    Look
}
