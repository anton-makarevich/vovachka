using Sanet.Quest.Definitions;
using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

internal static class BlockingSequenceEvaluator
{
    internal static bool HasBlockingSequence(QuestDefinition definition, QuestState state)
    {
        foreach (var entry in state.ActiveSequences)
        {
            var sequence = definition.FindSequence(entry.Key);
            if (sequence?.LocksInput ?? true)
            {
                return true;
            }
        }

        return false;
    }
}
