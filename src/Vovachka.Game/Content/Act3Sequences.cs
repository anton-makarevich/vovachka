using Sanet.Quest.Definitions;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds all Act III sequences.</summary>
internal static class Act3Sequences
{
    internal static IReadOnlyList<SequenceDefinition> Create() =>
    [
        Act3ArrivalSequence.Create(),
        .. Act3DogChaseSequences.Create(),
        Act3EndingSequence.Create()
    ];
}
