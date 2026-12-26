using Sanet.Quest.Core;
using Sanet.Quest.Runtime;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Emits a message event.</summary>
public sealed record ShowMessage(TextKey Text, TextKey? Speaker = null) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.Emit(new ShowMessageEvent(Text, Speaker));
}
