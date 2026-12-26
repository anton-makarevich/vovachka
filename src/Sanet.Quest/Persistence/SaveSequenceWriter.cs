using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Maps active sequences into snapshot entries.</summary>
internal static class SaveSequenceWriter
{
    internal static List<SaveActiveSequence> ToSave(QuestState state) =>
    [
        .. state.ActiveSequences.Values
            .OrderBy(sequence => sequence.StartOrder)
            .Select(sequence => new SaveActiveSequence(
                sequence.Id,
                sequence.StepIndex,
                sequence.Scope,
                sequence.OriginScene,
                sequence.StepElapsed,
                sequence.StartOrder,
                sequence.WaitingForDialogue))
    ];
}
