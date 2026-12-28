namespace Sanet.Quest.Core;

/// <summary>Identifies an integer story variable or an item-scoped variable.</summary>
/// <param name="Variable">Variable identifier.</param>
/// <param name="Item">Owning inventory item when the variable belongs to an item.</param>
public readonly record struct VariableReference(VariableId Variable, ItemId? Item = null);
