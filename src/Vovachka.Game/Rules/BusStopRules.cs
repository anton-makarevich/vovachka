using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds bus stop interaction rules.</summary>
internal static class BusStopRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        Act2Rules.Message("bus-stop.sidewalk.look", Hotspots.BusStopSidewalk, Verbs.Look, Texts.StreetSidewalkLook),
        Act2Rules.Message("bus-stop.sidewalk.use", Hotspots.BusStopSidewalk, Verbs.Use, Texts.StreetSidewalkUse),
        StreetRules.ExitRule("bus-stop.exit.street.walk", Hotspots.BusStopExitStreet, Verbs.Walk, Connections.BusStopToStreet),
        Act2Rules.Message("bus-stop.exit.street.look", Hotspots.BusStopExitStreet, Verbs.Look, Texts.StreetSidewalkLook),
        Act2Rules.Message("bus-stop.exit.street.use", Hotspots.BusStopExitStreet, Verbs.Use, Texts.StreetSidewalkUse),
        Act2Rules.Message("bus-stop.ticket.look", Hotspots.BusStopTicketWindow, Verbs.Look, Texts.BusStopTicketLook),
        new(
            Act2Rules.Id("bus-stop.ticket.use"),
            RuleMatch.ForHotspot(Hotspots.BusStopTicketWindow, Verbs.Use),
            Effects: [new StartDialogue(Dialogues.BusTicket)],
            Approach: InteractionApproach.WalkThenApply),
        Act2Rules.NoOp("bus-stop.ticket.walk", Hotspots.BusStopTicketWindow, Verbs.Walk),
        Act2Rules.Message("bus-stop.sign.look", Hotspots.BusStopSign, Verbs.Look, Texts.BusStopSignLook),
        Act2Rules.Message("bus-stop.sign.use", Hotspots.BusStopSign, Verbs.Use, Texts.BusStopSignUse),
        Act2Rules.Message("bus-stop.schedule.look", Hotspots.BusStopSchedule, Verbs.Look, Texts.BusStopScheduleLook),
        Act2Rules.NoOp("bus-stop.schedule.use", Hotspots.BusStopSchedule, Verbs.Use),
        Act2Rules.Message("bus-stop.information.look", Hotspots.BusStopInformation, Verbs.Look, Texts.BusStopInformationLook),
        Act2Rules.NoOp("bus-stop.information.use", Hotspots.BusStopInformation, Verbs.Use),
        Act2Rules.Message("bus-stop.suburban-label.look", Hotspots.BusStopSuburbanLabel, Verbs.Look, Texts.BusStopTicketLook),
        Act2Rules.NoOp("bus-stop.suburban-label.use", Hotspots.BusStopSuburbanLabel, Verbs.Use),
        Act2Rules.Message("bus-stop.ticket-label.look", Hotspots.BusStopTicketLabel, Verbs.Look, Texts.BusStopTicketLook),
        Act2Rules.NoOp("bus-stop.ticket-label.use", Hotspots.BusStopTicketLabel, Verbs.Use),
        Act2Rules.Message("bus-stop.fence-inscription.look", Hotspots.BusStopFenceInscription, Verbs.Look, Texts.BusStopFenceInscriptionLook),
        Act2Rules.Message("bus-stop.fence-inscription.use", Hotspots.BusStopFenceInscription, Verbs.Use, Texts.BusStopFenceInscriptionUse),
        Act2Rules.Message("bus-stop.fence-left.look", Hotspots.BusStopFenceLeft, Verbs.Look, Texts.BusStopFenceLook),
        Act2Rules.Message("bus-stop.fence-left.use", Hotspots.BusStopFenceLeft, Verbs.Use, Texts.BusStopFenceUse),
        Act2Rules.Message("bus-stop.fence-panel.look", Hotspots.BusStopFencePanel, Verbs.Look, Texts.BusStopFenceLook),
        Act2Rules.Message("bus-stop.fence-panel.use", Hotspots.BusStopFencePanel, Verbs.Use, Texts.BusStopFenceUse),
        .. FencePencilRules(
            RuleIds.BusStopFencePanelPencil,
            RuleIds.BusStopFencePanelPencilSecond,
            RuleIds.BusStopFencePanelPencilAlready,
            Hotspots.BusStopFencePanel,
            Flags.BusStopFenceRightDrawn,
            Flags.BusStopFenceLeftDrawn),
        Act2Rules.Message("bus-stop.fence-section.look", Hotspots.BusStopFenceSection, Verbs.Look, Texts.BusStopFenceLook),
        Act2Rules.Message("bus-stop.fence-section.use", Hotspots.BusStopFenceSection, Verbs.Use, Texts.BusStopFenceSectionUse),
        .. FencePencilRules(
            RuleIds.BusStopFenceLeftPencil,
            RuleIds.BusStopFenceLeftPencilSecond,
            RuleIds.BusStopFenceLeftPencilAlready,
            Hotspots.BusStopFenceLeft,
            Flags.BusStopFenceLeftDrawn,
            Flags.BusStopFenceRightDrawn),
        .. FencePencilRules(
            RuleIds.BusStopFenceSectionPencil,
            RuleIds.BusStopFenceSectionPencilSecond,
            RuleIds.BusStopFenceSectionPencilAlready,
            Hotspots.BusStopFenceSection,
            Flags.BusStopFenceLeftDrawn,
            Flags.BusStopFenceRightDrawn)
    ];

    private static IEnumerable<QuestRule> FencePencilRules(
        RuleId firstRule,
        RuleId secondRule,
        RuleId alreadyRule,
        HotspotId hotspot,
        FlagId sideFlag,
        FlagId otherFlag)
    {
        yield return new(
            firstRule,
            RuleMatch.ForHotspot(hotspot, tool: Items.Pencil),
            Conditions: [new FlagClear(sideFlag), new FlagClear(otherFlag)],
            Effects:
            [
                new SetFlag(sideFlag),
                new ShowMessage(Texts.BusStopFenceDrawn)
            ],
            Approach: InteractionApproach.WalkThenApply);
        yield return new(
            secondRule,
            RuleMatch.ForHotspot(hotspot, tool: Items.Pencil),
            Conditions: [new FlagClear(sideFlag), new FlagSet(otherFlag)],
            Effects:
            [
                new SetFlag(sideFlag),
                new ShowMessage(Texts.BusStopFenceDrawn)
            ],
            Approach: InteractionApproach.WalkThenApply);
        yield return new(
            alreadyRule,
            RuleMatch.ForHotspot(hotspot, tool: Items.Pencil),
            Conditions: [new FlagSet(sideFlag)],
            Effects: [new ShowMessage(Texts.BusStopFenceDrawAlready)],
            Approach: InteractionApproach.Immediate);
    }
}
