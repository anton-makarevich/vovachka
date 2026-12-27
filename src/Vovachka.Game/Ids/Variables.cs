using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable story variable identifiers.</summary>
public static class Variables
{
    /// <summary>Number of times the hero hit himself with the hammer.</summary>
    public static readonly VariableId HammerHits = new("variable.hammer.hits");

    /// <summary>Money in the wallet.</summary>
    public static readonly VariableId Money = new("variable.money");
}
