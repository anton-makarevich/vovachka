using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds ShopExterior scene events.</summary>
internal static class ShopExteriorEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
            new SceneEventDefinition(
                SceneEvents.ShopExteriorAlarm,
                SceneEventKind.Enter,
                Conditions: [new FlagSet(Flags.AlarmActive)],
                Effects: [new StartSequence(Sequences.PolicemanChaseShopExterior)])
        ];
}
