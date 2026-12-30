using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds ShopInterior scene events.</summary>
internal static class ShopInteriorEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
            new SceneEventDefinition(
                SceneEvents.ShopInteriorAlarm,
                SceneEventKind.Enter,
                Conditions: [new FlagSet(Flags.AlarmActive)],
                Effects: [new StartSequence(Sequences.PolicemanChaseShopInterior)])
        ];
}
