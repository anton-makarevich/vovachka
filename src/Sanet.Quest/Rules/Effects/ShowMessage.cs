using Sanet.Quest.Core;
using Sanet.Quest.Runtime;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Emits a message event, optionally formatting it with current story or item variable values.</summary>
public sealed record ShowMessage(
    TextKey Text,
    TextKey? Speaker = null,
    IReadOnlyList<VariableReference>? Arguments = null) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        var values = Arguments is null or { Count: 0 }
            ? null
            : Arguments.Select(argument => context.State.GetVariable(argument)).ToArray();
        context.Emit(new ShowMessageEvent(Text, Speaker, Arguments: values));
    }
}
