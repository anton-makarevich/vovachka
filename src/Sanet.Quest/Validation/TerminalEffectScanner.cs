using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Validation;

/// <summary>Detects effects that can terminate a chapter or the game.</summary>
internal static class TerminalEffectScanner
{
    internal static bool HasTerminalEffect(QuestDefinition definition)
    {
        return HasChapterTerminalEffect(definition) ||
               HasRuleTerminalEffect(definition) ||
               HasSceneTerminalEffect(definition) ||
               HasDialogueTerminalEffect(definition) ||
               HasSequenceTerminalEffect(definition);
    }

    private static bool HasChapterTerminalEffect(QuestDefinition definition)
    {
        foreach (var chapter in definition.Chapters)
        {
            if (ContainsTerminalEffect(chapter.StartEffects))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasRuleTerminalEffect(QuestDefinition definition)
    {
        foreach (var rule in AllRules(definition))
        {
            if (ContainsTerminalEffect(rule.Effects))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasSceneTerminalEffect(QuestDefinition definition)
    {
        foreach (var scene in definition.Scenes)
        {
            if (scene.Connections.Any(connection => ContainsTerminalEffect(connection.Effects)) ||
                scene.Events.Any(sceneEvent => ContainsTerminalEffect(sceneEvent.Effects)))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasDialogueTerminalEffect(QuestDefinition definition)
    {
        foreach (var dialogue in definition.Dialogues)
        {
            if (ContainsDialogueTerminalEffect(dialogue))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasSequenceTerminalEffect(QuestDefinition definition)
    {
        foreach (var sequence in definition.Sequences)
        {
            if (ContainsSequenceTerminalEffect(sequence))
            {
                return true;
            }
        }

        return false;
    }

    private static IEnumerable<QuestRule> AllRules(QuestDefinition definition)
    {
        foreach (var rule in definition.Rules)
        {
            yield return rule;
        }

        foreach (var scene in definition.Scenes)
        {
            foreach (var hotspot in scene.Hotspots)
            {
                if (hotspot.DefaultRules is null)
                {
                    continue;
                }

                foreach (var rule in hotspot.DefaultRules)
                {
                    yield return rule;
                }
            }
        }
    }

    private static bool ContainsTerminalEffect(IReadOnlyList<IQuestEffect>? effects)
    {
        if (effects is null)
        {
            return false;
        }

        foreach (var effect in effects)
        {
            if (effect is EndGame or EndChapter or RestartChapter or StartChapter)
            {
                return true;
            }

            if (effect is Conditional conditional &&
                (ContainsTerminalEffect(conditional.ThenEffects) || ContainsTerminalEffect(conditional.ElseEffects)))
            {
                return true;
            }
        }

        return false;
    }

    private static bool ContainsDialogueTerminalEffect(DialogueDefinition dialogue)
    {
        foreach (var node in dialogue.Nodes)
        {
            if (node is ChoiceNode choice &&
                choice.Options.Any(option => ContainsTerminalEffect(option.Effects)))
            {
                return true;
            }

            if (node is EffectsNode effects && ContainsTerminalEffect(effects.Effects))
            {
                return true;
            }
        }

        return false;
    }

    private static bool ContainsSequenceTerminalEffect(SequenceDefinition sequence)
    {
        foreach (var step in sequence.Steps)
        {
            if (step is EndChapterStep or EndGameStep or RestartChapterStep or StartChapterStep)
            {
                return true;
            }

            if (step is ApplyEffectsStep apply && ContainsTerminalEffect(apply.Effects))
            {
                return true;
            }
        }

        return false;
    }
}
