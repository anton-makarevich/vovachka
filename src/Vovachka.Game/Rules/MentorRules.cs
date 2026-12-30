using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds interactions with the Act II pursuing policeman.</summary>
internal static class MentorRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        new(
            Act2Rules.Id("mentor.look"),
            RuleMatch.ForActor(Actors.Mentor, Verbs.Look),
            Effects: [new ShowMessage(Texts.MentorLook)],
            Approach: InteractionApproach.Immediate),
        new(
            Act2Rules.Id("mentor.use"),
            RuleMatch.ForActor(Actors.Mentor, Verbs.Use),
            Effects: [new ShowMessage(Texts.MentorUse)],
            Approach: InteractionApproach.Immediate),
        new(
            Act2Rules.Id("mentor.moonshine"),
            RuleMatch.ForActor(Actors.Mentor, tool: Items.Moonshine),
            Conditions: [new FlagSet(Flags.AlarmActive)],
            Effects:
            [
                new StopAllSequences(),
                new StopSound(AudioCues.Alarm),
                new StopSound(AudioCues.MentorStep),
                new ClearFlag(Flags.AlarmActive),
                new RemoveItem(Items.Moonshine),
                new SetActorVisible(Actors.Mentor, false),
                new ShowMessage(Texts.MentorMoonshine, Speaker: Texts.SpeakerMentor)
            ],
            Approach: InteractionApproach.Immediate)
    ];
}
