using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game;

internal sealed class QuestAssetReferenceWalker
{
    private readonly QuestDefinition _definition;
    private readonly ChapterAssetIndexCollector _collector;
    private readonly QuestEffectReferenceWalker _effects;
    private readonly HashSet<(ChapterId? Chapter, RuleId Rule, QuestRule Definition)> _visitedRules = [];
    private readonly HashSet<(ChapterId? Chapter, SequenceId Id)> _visitedSequences = [];
    private readonly HashSet<(ChapterId? Chapter, DialogueId Id)> _visitedDialogues = [];
    private readonly HashSet<(ChapterId? Chapter, EndingId Id)> _visitedEndings = [];
    private readonly HashSet<(ChapterId? Chapter, SceneConnectionId Id)> _visitedConnections = [];

    internal QuestAssetReferenceWalker(
        QuestDefinition definition,
        ChapterAssetIndexCollector collector)
    {
        _definition = definition;
        _collector = collector;
        _effects = new QuestEffectReferenceWalker(this, collector);
    }

    internal void VisitGlobal(IReadOnlyList<QuestRule> rules)
    {
        foreach (var item in _definition.Items)
        {
            _collector.AddTexture(item.IconKey, null);
        }

        foreach (var verb in _definition.Verbs)
        {
            _collector.AddTexture(verb.CursorKey, null);
        }

        _collector.AddTexture(Assets.MenuIcon, null);
        _collector.AddTexture(Assets.SaveIcon, null);
        _collector.AddAudio(AudioCues.Step, null);
        foreach (var rule in rules)
        {
            VisitRule(rule, null);
        }
    }

    internal void VisitChapter(
        ChapterId chapter,
        IReadOnlyList<SceneDefinition> scenes,
        IReadOnlyList<QuestRule> rules,
        IReadOnlyList<SequenceDefinition> sequences,
        IReadOnlyList<DialogueDefinition> dialogues,
        IReadOnlyList<ActorDefinition> actors,
        IReadOnlyList<EndingDefinition> endings)
    {
        var chapterDefinition = _definition.FindChapter(chapter);
        if (chapterDefinition is not null)
        {
            if (chapterDefinition.AmbienceCue is { } ambience)
            {
                _collector.AddAudio(ambience, chapter);
            }

            _effects.VisitEffects(chapterDefinition.StartEffects, chapter);
        }

        foreach (var scene in scenes)
        {
            VisitScene(scene, chapter);
        }

        foreach (var rule in rules)
        {
            VisitRule(rule, chapter);
        }

        foreach (var sequence in sequences)
        {
            VisitSequenceDefinition(sequence, chapter);
        }

        foreach (var dialogue in dialogues)
        {
            VisitDialogueDefinition(dialogue, chapter);
        }

        foreach (var actor in actors)
        {
            VisitActor(actor, chapter);
        }

        foreach (var ending in endings)
        {
            VisitEnding(ending, chapter);
        }
    }

    internal void VisitRuleById(RuleId id, ChapterId? chapter)
    {
        if (_definition.FindRule(id) is { } rule)
        {
            VisitRule(rule, chapter);
        }
    }

    internal void VisitSequenceById(SequenceId id, ChapterId? chapter)
    {
        if (!_visitedSequences.Contains((chapter, id)) &&
            _definition.FindSequence(id) is { } sequence)
        {
            VisitSequenceDefinition(sequence, chapter);
        }
    }

    internal void VisitDialogueById(DialogueId id, ChapterId? chapter)
    {
        if (!_visitedDialogues.Contains((chapter, id)) &&
            _definition.FindDialogue(id) is { } dialogue)
        {
            VisitDialogueDefinition(dialogue, chapter);
        }
    }

    internal void VisitEndingById(EndingId id, ChapterId? chapter)
    {
        if (!_visitedEndings.Contains((chapter, id)) &&
            _definition.FindEnding(id) is { } ending)
        {
            VisitEnding(ending, chapter);
        }
    }

    internal void VisitConnectionById(SceneConnectionId id, ChapterId? chapter)
    {
        if (!_visitedConnections.Add((chapter, id)))
        {
            return;
        }

        if (_definition.FindConnection(id) is { } connection)
        {
            _effects.VisitEffects(connection.Effects, chapter);
        }
    }

    private void VisitScene(SceneDefinition scene, ChapterId chapter)
    {
        _collector.AddTexture(scene.BackgroundKey, chapter);
        if (scene.AmbienceCue is { } ambience)
        {
            _collector.AddAudio(ambience, chapter);
        }

        VisitSprites(scene.Sprites, chapter);
        VisitHotspots(scene.Hotspots, chapter);
        foreach (var connection in scene.Connections)
        {
            _effects.VisitEffects(connection.Effects, chapter);
        }

        foreach (var sceneEvent in scene.Events)
        {
            _effects.VisitEffects(sceneEvent.Effects, chapter);
            if (sceneEvent.Sequence is { } sequence)
            {
                VisitSequenceById(sequence, chapter);
            }
        }
    }

    private void VisitSprites(IReadOnlyList<SceneSpriteDefinition>? sprites, ChapterId chapter)
    {
        if (sprites is null)
        {
            return;
        }

        foreach (var sprite in sprites)
        {
            _collector.AddTexture(sprite.AssetKey, chapter);
            if (sprite.FrameKeys is null)
            {
                continue;
            }

            foreach (var frameKey in sprite.FrameKeys)
            {
                _collector.AddTexture(frameKey, chapter);
            }
        }
    }

    private void VisitHotspots(IReadOnlyList<HotspotDefinition> hotspots, ChapterId chapter)
    {
        foreach (var hotspot in hotspots)
        {
            _collector.AddTexture(hotspot.CursorKey, chapter);
            if (hotspot.DefaultRules is null)
            {
                continue;
            }

            foreach (var rule in hotspot.DefaultRules)
            {
                VisitRule(rule, chapter);
            }
        }
    }

    private void VisitActor(ActorDefinition actor, ChapterId chapter)
    {
        ChapterId? scope = actor.IsHero || actor.Scope == ActorScope.Global ? null : chapter;
        foreach (var frame in ActorAssetFrames.GetFramesFor(actor.Id))
        {
            _collector.AddTexture(frame, scope);
        }
    }

    private void VisitRule(QuestRule rule, ChapterId? chapter)
    {
        if (!_visitedRules.Add((chapter, rule.Id, rule)))
        {
            return;
        }

        _effects.VisitEffects(rule.Effects, chapter);
    }

    private void VisitSequenceDefinition(SequenceDefinition sequence, ChapterId? chapter)
    {
        if (!_visitedSequences.Add((chapter, sequence.Id)))
        {
            return;
        }

        _effects.VisitSteps(sequence.Steps, chapter);
    }

    private void VisitDialogueDefinition(DialogueDefinition dialogue, ChapterId? chapter)
    {
        if (!_visitedDialogues.Add((chapter, dialogue.Id)))
        {
            return;
        }

        _effects.VisitNodes(dialogue.Nodes, chapter);
    }

    private void VisitEnding(EndingDefinition ending, ChapterId? chapter)
    {
        if (!_visitedEndings.Add((chapter, ending.Id)))
        {
            return;
        }

        if (ending.SequenceId is { } sequence)
        {
            VisitSequenceById(sequence, chapter);
        }
    }
}
