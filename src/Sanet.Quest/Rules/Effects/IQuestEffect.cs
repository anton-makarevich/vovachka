namespace Sanet.Quest.Rules.Effects;

/// <summary>Extension point for composable effects that mutate state or emit events.</summary>
public interface IQuestEffect
{
    /// <summary>Applies this effect to the supplied context.</summary>
    void Apply(QuestEffectContext context);
}
