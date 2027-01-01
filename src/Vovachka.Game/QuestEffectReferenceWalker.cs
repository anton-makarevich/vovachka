using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Vovachka.Game;

internal sealed class QuestEffectReferenceWalker
{
    private readonly QuestAssetReferenceWalker _walker;
    private readonly ChapterAssetIndexCollector _collector;

    internal QuestEffectReferenceWalker(
        QuestAssetReferenceWalker walker,
        ChapterAssetIndexCollector collector)
    {
        _walker = walker;
        _collector = collector;
    }

    internal void VisitEffects(IReadOnlyList<IQuestEffect>? effects, ChapterId? chapter)
    {
        if (effects is null)
        {
            return;
        }

        foreach (var effect in effects)
        {
            VisitEffect(effect, chapter);
        }
    }

    internal void VisitSteps(IReadOnlyList<SequenceStep> steps, ChapterId? chapter)
    {
        foreach (var step in steps)
        {
            switch (step)
            {
                case ApplyEffectsStep apply:
                    VisitEffects(apply.Effects, chapter);
                    break;
                case PlaySoundStep sound:
                    _collector.AddAudio(sound.Cue, chapter);
                    break;
                case PlayMusicStep music:
                    _collector.AddAudio(music.Cue, chapter);
                    break;
                case MoveSceneSpriteStep move:
                    _collector.AddTexture(move.AssetKey, chapter);
                    break;
                case PursueActorStep pursue:
                    VisitEffects(pursue.CaptureEffects, chapter);
                    break;
                case RunDialogueStep dialogue:
                    _walker.VisitDialogueById(dialogue.Dialogue, chapter);
                    break;
                case NavigateSceneStep navigate:
                    _walker.VisitConnectionById(navigate.Connection, chapter);
                    break;
                case EndGameStep ending:
                    _walker.VisitEndingById(ending.Ending, chapter);
                    break;
            }
        }
    }

    internal void VisitNodes(IReadOnlyList<DialogueNode> nodes, ChapterId? chapter)
    {
        foreach (var node in nodes)
        {
            switch (node)
            {
                case EffectsNode effects:
                    VisitEffects(effects.Effects, chapter);
                    break;
                case ChoiceNode choice:
                    foreach (var option in choice.Options)
                    {
                        VisitEffects(option.Effects, chapter);
                    }

                    break;
            }
        }
    }

    private void VisitEffect(IQuestEffect effect, ChapterId? chapter)
    {
        switch (effect)
        {
            case PlaySound sound:
                _collector.AddAudio(sound.Cue, chapter);
                break;
            case StopSound { Cue: { } cue }:
                _collector.AddAudio(cue, chapter);
                break;
            case PlayMusic music:
                _collector.AddAudio(music.Cue, chapter);
                break;
            case Conditional conditional:
                VisitEffects(conditional.ThenEffects, chapter);
                VisitEffects(conditional.ElseEffects, chapter);
                break;
            case StartSequence startSequence:
                _walker.VisitSequenceById(startSequence.Sequence, chapter);
                break;
            case StartDialogue startDialogue:
                _walker.VisitDialogueById(startDialogue.Dialogue, chapter);
                break;
            case RunRule runRule:
                _walker.VisitRuleById(runRule.Rule, chapter);
                break;
            case RunRules runRules:
                foreach (var ruleId in runRules.Rules)
                {
                    _walker.VisitRuleById(ruleId, chapter);
                }

                break;
            case EndGame endGame:
                _walker.VisitEndingById(endGame.Ending, chapter);
                break;
            case NavigateScene navigateScene:
                _walker.VisitConnectionById(navigateScene.Connection, chapter);
                break;
        }
    }
}
