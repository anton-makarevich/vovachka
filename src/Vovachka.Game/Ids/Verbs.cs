using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable verb identifiers.</summary>
public static class Verbs
{
    /// <summary>Walk to a point or exit.</summary>
    public static readonly VerbId Walk = new("verb.walk");

    /// <summary>Use a hand or tool.</summary>
    public static readonly VerbId Use = new("verb.use");

    /// <summary>Look at something.</summary>
    public static readonly VerbId Look = new("verb.look");
}
