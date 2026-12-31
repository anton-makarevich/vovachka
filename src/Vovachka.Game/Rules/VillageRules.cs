using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds Act III village interaction rules.</summary>
internal static class VillageRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        Act3Rules.Message("village.stick.look", Hotspots.VillageStick, Verbs.Look, Texts.VillageStickLook),
        new(
            Act3Rules.Id("village.stick.take"),
            RuleMatch.ForHotspot(Hotspots.VillageStick, Verbs.Use),
            Effects:
            [
                new GiveItem(Items.StickNails),
                new HideHotspot(Hotspots.VillageStick),
                new PlaySound(AudioCues.Item),
                new ShowMessage(Texts.VillageStickTaken)
            ],
            Approach: InteractionApproach.WalkThenApply),
        Act3Rules.Message("village.road.look", Hotspots.VillageRoad, Verbs.Look, Texts.VillagePathLook),
        Act3Rules.Message("village.road.use", Hotspots.VillageRoad, Verbs.Use, Texts.VillageRoadUse),
        .. ExitRules("village.exit.bekish", Hotspots.VillageExitBekish, Connections.VillageToBekishYard),
        .. ExitRules("village.exit.grandfather", Hotspots.VillageExitGrandfather, Connections.VillageToGrandfatherYard),
        Act3Rules.Message("village.fence.look", Hotspots.VillageFence, Verbs.Look, Texts.VillageFenceLook),
        Act3Rules.Message("village.fence.use", Hotspots.VillageFence, Verbs.Use, Texts.VillageFenceUse),
        .. FieldRules("village.field", Hotspots.VillageField),
        .. FieldRules("village.field-edge", Hotspots.VillageFieldEdge),
        .. BushesRules("village.bushes", Hotspots.VillageBushes),
        Act3Rules.Message("village.tower.look", Hotspots.VillageTower, Verbs.Look, Texts.VillageTowerLook),
        Act3Rules.Message("village.tower.use", Hotspots.VillageTower, Verbs.Use, Texts.VillageTowerUse),
        .. ForestRules(),
        Act3Rules.Message("village.pear.look", Hotspots.VillagePear, Verbs.Look, Texts.VillagePearLook),
        Act3Rules.Message("village.pear.use", Hotspots.VillagePear, Verbs.Use, Texts.VillagePearUse),
        Act3Rules.Message("village.pole.look", Hotspots.VillagePole, Verbs.Look, Texts.VillagePoleLook),
        Act3Rules.Message("village.pole.use", Hotspots.VillagePole, Verbs.Use, Texts.VillagePoleUse),
        Act3Rules.Message("village.sign.varoni.look", Hotspots.VillageSignVaroni, Verbs.Look, Texts.VillageSignVaroniLook),
        Act3Rules.NoOp("village.sign.varoni.use", Hotspots.VillageSignVaroni, Verbs.Use),
        Act3Rules.Message("village.sign.bekish.look", Hotspots.VillageSignBekish, Verbs.Look, Texts.VillageSignBekishLook),
        Act3Rules.NoOp("village.sign.bekish.use", Hotspots.VillageSignBekish, Verbs.Use),
        Act3Rules.Message("village.sign.grandfather.look", Hotspots.VillageSignGrandfather, Verbs.Look, Texts.VillageSignGrandfatherLook),
        Act3Rules.NoOp("village.sign.grandfather.use", Hotspots.VillageSignGrandfather, Verbs.Use)
    ];

    private static IEnumerable<QuestRule> ExitRules(string prefix, HotspotId hotspot, SceneConnectionId connection)
    {
        yield return Act3Rules.Message($"{prefix}.look", hotspot, Verbs.Look, Texts.VillagePathLook);
        yield return Act3Rules.Message($"{prefix}.use", hotspot, Verbs.Use, Texts.VillagePathUse);
        yield return new QuestRule(
            Act3Rules.Id($"{prefix}.walk"),
            RuleMatch.ForHotspot(hotspot, Verbs.Walk),
            Effects: [new NavigateScene(connection)],
            Approach: InteractionApproach.WalkThenApply);
    }

    private static IEnumerable<QuestRule> FieldRules(string prefix, HotspotId hotspot)
    {
        yield return Act3Rules.Message($"{prefix}.look", hotspot, Verbs.Look, Texts.VillageFieldLook);
        yield return Act3Rules.NoOp($"{prefix}.use", hotspot, Verbs.Use);
        yield return Act3Rules.Message($"{prefix}.walk", hotspot, Verbs.Walk, Texts.VillageFieldWalk);
    }

    private static IEnumerable<QuestRule> BushesRules(string prefix, HotspotId hotspot)
    {
        yield return Act3Rules.Message($"{prefix}.look", hotspot, Verbs.Look, Texts.VillageBushesLook);
        yield return Act3Rules.NoOp($"{prefix}.use", hotspot, Verbs.Use);
        yield return Act3Rules.Message($"{prefix}.walk", hotspot, Verbs.Walk, Texts.VillageBushesWalk);
    }

    private static IEnumerable<QuestRule> ForestRules()
    {
        const string prefix = "village.forest";
        yield return Act3Rules.Message($"{prefix}.look", Hotspots.VillageForest, Verbs.Look, Texts.VillageForestLook);
        yield return Act3Rules.NoOp($"{prefix}.use", Hotspots.VillageForest, Verbs.Use);
        yield return Act3Rules.Message($"{prefix}.walk", Hotspots.VillageForest, Verbs.Walk, Texts.VillageForestWalk);
    }
}
