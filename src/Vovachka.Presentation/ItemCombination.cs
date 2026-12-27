using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation;

/// <summary>Identifies the tool and target inventory items of a combination request.</summary>
/// <param name="Tool">Item used as a tool.</param>
/// <param name="Target">Inventory item targeted by the tool.</param>
public sealed record ItemCombination(ItemId Tool, ItemId Target);
