using System.Reflection;
using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Vovachka.Game.Tests;

public class QuestAssetReferenceWalkerTests
{
    private static readonly Assembly GameAssembly = typeof(ChapterAssetIndex).Assembly;
    private static readonly Type CollectorType = GameAssembly.GetType(
        "Sanet.Vovachka.Game.ChapterAssetIndexCollector",
        throwOnError: true)!;
    private static readonly Type WalkerType = GameAssembly.GetType(
        "Sanet.Vovachka.Game.QuestAssetReferenceWalker",
        throwOnError: true)!;
    private static readonly MethodInfo VisitChapterMethod = WalkerType.GetMethod(
        "VisitChapter",
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!;
    private static readonly MethodInfo BuildIndexMethod = CollectorType.GetMethod(
        "Build",
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!;

    private static readonly ChapterId FirstChapter = new("test.chapter.one");
    private static readonly ChapterId SecondChapter = new("test.chapter.two");

    [Fact]
    public void VisitChapter_PlayMusicStepInSequence_AssignsMusicCueToSequenceChapter()
    {
        var musicCue = new AudioCueId("music.test.sequence-step");
        var sequence = new SequenceDefinition(
            new SequenceId("sequence.test.music"),
            SequenceScope.Scene,
            [new PlayMusicStep(musicCue)]);
        var definition = CreateDefinition();

        var index = WalkChapter(definition, FirstChapter, sequences: [sequence]);

        index.GetAudioChapters(musicCue).ShouldBe([FirstChapter]);
        index.IsGlobalAudioCue(musicCue).ShouldBeFalse();
        index.GetReleasableAudioCues(FirstChapter).ShouldNotContain(musicCue);
        index.GetReleasableAudioCues(SecondChapter).ShouldContain(musicCue);
    }

    [Fact]
    public void VisitChapter_RunDialogueStepInSequence_IndexesDialogueEffectsAudioInChapter()
    {
        var dialogueId = new DialogueId("dialogue.test.from-step");
        var dialogueCue = new AudioCueId("sfx.test.dialogue-step");
        var dialogue = new DialogueDefinition(
            dialogueId,
            "start",
            [new EffectsNode("start", [new PlaySound(dialogueCue)])]);
        var sequence = new SequenceDefinition(
            new SequenceId("sequence.test.dialogue"),
            SequenceScope.Scene,
            [new RunDialogueStep(dialogueId)]);
        var definition = CreateDefinition(dialogues: [dialogue]);

        var index = WalkChapter(definition, FirstChapter, sequences: [sequence]);

        index.GetAudioChapters(dialogueCue).ShouldBe([FirstChapter]);
        index.IsGlobalAudioCue(dialogueCue).ShouldBeFalse();
    }

    [Fact]
    public void VisitChapter_RunRuleEffect_IndexesReferencedRuleAudioInChapter()
    {
        var targetCue = new AudioCueId("sfx.test.run-rule-target");
        var targetRuleId = new RuleId("rule.test.target");
        var targetRule = new QuestRule(
            targetRuleId,
            RuleMatch.WorldDefault(),
            Effects: [new PlaySound(targetCue)]);
        var triggerRule = new QuestRule(
            new RuleId("rule.test.trigger"),
            RuleMatch.WorldDefault(),
            Effects: [new RunRule(targetRuleId)]);
        var definition = CreateDefinition(rules: [targetRule]);

        var index = WalkChapter(definition, FirstChapter, rules: [triggerRule]);

        index.GetAudioChapters(targetCue).ShouldBe([FirstChapter]);
        index.IsGlobalAudioCue(targetCue).ShouldBeFalse();
        index.GetReleasableAudioCues(SecondChapter).ShouldContain(targetCue);
    }

    [Fact]
    public void VisitChapter_RunRulesEffect_IndexesAllKnownReferencedRulesAudio()
    {
        var firstCue = new AudioCueId("sfx.test.run-rules-first");
        var secondCue = new AudioCueId("sfx.test.run-rules-second");
        var firstRuleId = new RuleId("rule.test.first");
        var secondRuleId = new RuleId("rule.test.second");
        var firstRule = new QuestRule(firstRuleId, RuleMatch.WorldDefault(), Effects: [new PlaySound(firstCue)]);
        var secondRule = new QuestRule(secondRuleId, RuleMatch.WorldDefault(), Effects: [new PlaySound(secondCue)]);
        var triggerRule = new QuestRule(
            new RuleId("rule.test.trigger-many"),
            RuleMatch.WorldDefault(),
            Effects: [new RunRules([firstRuleId, new RuleId("rule.test.unknown"), secondRuleId])]);
        var definition = CreateDefinition(rules: [firstRule, secondRule]);

        var index = WalkChapter(definition, FirstChapter, rules: [triggerRule]);

        index.GetAudioChapters(firstCue).ShouldBe([FirstChapter]);
        index.GetAudioChapters(secondCue).ShouldBe([FirstChapter]);
        index.IsGlobalAudioCue(firstCue).ShouldBeFalse();
        index.IsGlobalAudioCue(secondCue).ShouldBeFalse();
    }

    [Fact]
    public void VisitChapter_CyclicRunRuleReferences_TerminateAndIndexBothRulesAudio()
    {
        var firstCue = new AudioCueId("sfx.test.cyclic-rule-first");
        var secondCue = new AudioCueId("sfx.test.cyclic-rule-second");
        var firstRuleId = new RuleId("rule.test.cycle-a");
        var secondRuleId = new RuleId("rule.test.cycle-b");
        var firstRule = new QuestRule(
            firstRuleId,
            RuleMatch.WorldDefault(),
            Effects: [new PlaySound(firstCue), new RunRule(secondRuleId)]);
        var secondRule = new QuestRule(
            secondRuleId,
            RuleMatch.WorldDefault(),
            Effects: [new PlaySound(secondCue), new RunRule(firstRuleId)]);
        var definition = CreateDefinition(rules: [firstRule, secondRule]);

        var index = WalkChapter(definition, FirstChapter, rules: [firstRule]);

        index.GetAudioChapters(firstCue).ShouldBe([FirstChapter]);
        index.GetAudioChapters(secondCue).ShouldBe([FirstChapter]);
    }

    [Fact]
    public void VisitChapter_CyclicConnectionNavigation_TerminatesAndIndexesConnectionEffects()
    {
        var firstCue = new AudioCueId("sfx.test.connection-first");
        var secondCue = new AudioCueId("sfx.test.connection-second");
        var firstConnectionId = new SceneConnectionId("connection.test.first");
        var secondConnectionId = new SceneConnectionId("connection.test.second");
        var firstConnection = new SceneConnectionDefinition(
            firstConnectionId,
            new SceneId("scene.test.one"),
            new SceneId("scene.test.two"),
            new SpawnId("spawn.test.two"),
            SceneConnectionTrigger.Portal,
            Effects: [new PlaySound(firstCue), new NavigateScene(secondConnectionId)]);
        var secondConnection = new SceneConnectionDefinition(
            secondConnectionId,
            new SceneId("scene.test.two"),
            new SceneId("scene.test.one"),
            new SpawnId("spawn.test.one"),
            SceneConnectionTrigger.Portal,
            Effects: [new PlaySound(secondCue), new NavigateScene(firstConnectionId)]);
        var scene = CreateScene(connections: [firstConnection, secondConnection]);
        var triggerRule = new QuestRule(
            new RuleId("rule.test.navigate"),
            RuleMatch.WorldDefault(),
            Effects: [new NavigateScene(firstConnectionId)]);
        var definition = CreateDefinition(scenes: [scene]);

        var index = WalkChapter(definition, FirstChapter, rules: [triggerRule]);

        index.GetAudioChapters(firstCue).ShouldBe([FirstChapter]);
        index.GetAudioChapters(secondCue).ShouldBe([FirstChapter]);
        index.IsGlobalAudioCue(firstCue).ShouldBeFalse();
        index.IsGlobalAudioCue(secondCue).ShouldBeFalse();
    }

    [Fact]
    public void VisitChapter_SceneAmbienceCue_IsScopedAndReleasedWithItsChapter()
    {
        var ambienceCue = new AudioCueId("ambience.test.scene");
        var scene = CreateScene(ambienceCue: ambienceCue);
        var definition = CreateDefinition();

        var index = WalkChapter(definition, FirstChapter, scenes: [scene]);

        index.GetAudioChapters(ambienceCue).ShouldBe([FirstChapter]);
        index.IsGlobalAudioCue(ambienceCue).ShouldBeFalse();
        index.GetReleasableAudioCues(FirstChapter).ShouldNotContain(ambienceCue);
        index.GetReleasableAudioCues(SecondChapter).ShouldContain(ambienceCue);
    }

    [Fact]
    public void VisitChapter_SceneWithoutSprites_StillIndexesSceneBackgroundTexture()
    {
        const string backgroundKey = "scene.test.without-sprites";
        var scene = CreateScene(backgroundKey: backgroundKey);
        var definition = CreateDefinition();

        var index = WalkChapter(definition, FirstChapter, scenes: [scene]);

        index.GetTextureChapters(backgroundKey).ShouldBe([FirstChapter]);
        index.IsGlobalTexture(backgroundKey).ShouldBeFalse();
        index.GetReleasableTextures(SecondChapter).ShouldContain(backgroundKey);
    }

    [Fact]
    public void VisitChapter_SceneEventWithSequence_IndexesSequenceAudioInSceneChapter()
    {
        var sequenceCue = new AudioCueId("sfx.test.scene-event-sequence");
        var sequenceId = new SequenceId("sequence.test.scene-event");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Scene,
            [new PlaySoundStep(sequenceCue)]);
        var scene = CreateScene(events:
        [
            new SceneEventDefinition(
                new SceneEventId("event.test.enter"),
                SceneEventKind.Enter,
                Sequence: sequenceId)
        ]);
        var definition = CreateDefinition(sequences: [sequence]);

        var index = WalkChapter(definition, FirstChapter, scenes: [scene]);

        index.GetAudioChapters(sequenceCue).ShouldBe([FirstChapter]);
        index.IsGlobalAudioCue(sequenceCue).ShouldBeFalse();
        index.GetReleasableAudioCues(SecondChapter).ShouldContain(sequenceCue);
    }

    [Fact]
    public void VisitChapter_HotspotDefaultRules_IndexesAllDefaultRulesAudioInChapter()
    {
        var firstCue = new AudioCueId("sfx.test.default-rule-first");
        var secondCue = new AudioCueId("sfx.test.default-rule-second");
        var firstRule = new QuestRule(
            new RuleId("rule.test.default-first"),
            RuleMatch.WorldDefault(),
            Effects: [new PlaySound(firstCue)]);
        var secondRule = new QuestRule(
            new RuleId("rule.test.default-second"),
            RuleMatch.WorldDefault(),
            Effects: [new PlaySound(secondCue)]);
        var hotspot = new HotspotDefinition(
            new HotspotId("hotspot.test.defaults"),
            new SceneId("scene.test"),
            new ScenePolygon([new ScenePoint(0, 0), new ScenePoint(10, 0), new ScenePoint(0, 10)]),
            DefaultRules: [firstRule, secondRule]);
        var scene = CreateScene(hotspots: [hotspot]);
        var definition = CreateDefinition();

        var index = WalkChapter(definition, FirstChapter, scenes: [scene]);

        index.GetAudioChapters(firstCue).ShouldBe([FirstChapter]);
        index.GetAudioChapters(secondCue).ShouldBe([FirstChapter]);
        index.IsGlobalAudioCue(firstCue).ShouldBeFalse();
        index.IsGlobalAudioCue(secondCue).ShouldBeFalse();
    }

    [Fact]
    public void VisitChapter_EndingWithSequence_IndexesEndingSequenceMusicInChapter()
    {
        var endingId = new EndingId("ending.test.with-sequence");
        var sequenceId = new SequenceId("sequence.test.ending");
        var endingMusicCue = new AudioCueId("music.test.ending-sequence");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Chapter,
            [new PlayMusicStep(endingMusicCue)]);
        var ending = new EndingDefinition(endingId, SequenceId: sequenceId);
        var triggerRule = new QuestRule(
            new RuleId("rule.test.end-game"),
            RuleMatch.WorldDefault(),
            Effects: [new EndGame(endingId)]);
        var definition = CreateDefinition(sequences: [sequence], endings: [ending]);

        var index = WalkChapter(definition, FirstChapter, rules: [triggerRule]);

        index.GetAudioChapters(endingMusicCue).ShouldBe([FirstChapter]);
        index.IsGlobalAudioCue(endingMusicCue).ShouldBeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void VisitChapter_BlankAudioCueInRuleEffect_DoesNotIndexBlankCue(string blankCueValue)
    {
        var validCue = new AudioCueId("sfx.test.valid");
        var rule = new QuestRule(
            new RuleId("rule.test.blank-cue"),
            RuleMatch.WorldDefault(),
            Effects: [new PlaySound(new AudioCueId(blankCueValue)), new PlaySound(validCue)]);
        var definition = CreateDefinition();

        var index = WalkChapter(definition, FirstChapter, rules: [rule]);

        index.GetAudioChapters(new AudioCueId(blankCueValue)).ShouldBeEmpty();
        index.ChapterScopedAudioCues.ShouldBe([validCue]);
        index.GetAudioChapters(validCue).ShouldBe([FirstChapter]);
    }
  
    [Fact]
    public void VisitChapter_NavigateSceneStepInSequence_IndexesConnectionEffectsAudioInChapter()
    {
        var cue = new AudioCueId("sfx.test.navigate-step-connection");
        var connectionId = new SceneConnectionId("connection.test.navigate-step");
        var connection = new SceneConnectionDefinition(
            connectionId,
            new SceneId("scene.test.one"),
            new SceneId("scene.test.two"),
            new SpawnId("spawn.test.two"),
            SceneConnectionTrigger.Portal,
            Effects: [new PlaySound(cue)]);
        var sequence = new SequenceDefinition(
            new SequenceId("sequence.test.navigate-step"),
            SequenceScope.Scene,
            [new NavigateSceneStep(connectionId)]);
        var scene = CreateScene(connections: [connection]);
        var definition = CreateDefinition(scenes: [scene]);

        var index = WalkChapter(definition, FirstChapter, sequences: [sequence]);

        index.GetAudioChapters(cue).ShouldBe([FirstChapter]);
        index.IsGlobalAudioCue(cue).ShouldBeFalse();
        index.GetReleasableAudioCues(SecondChapter).ShouldContain(cue);
    }

    private static QuestDefinition CreateDefinition(
        IReadOnlyList<SceneDefinition>? scenes = null,
        IReadOnlyList<QuestRule>? rules = null,
        IReadOnlyList<SequenceDefinition>? sequences = null,
        IReadOnlyList<DialogueDefinition>? dialogues = null,
        IReadOnlyList<EndingDefinition>? endings = null) =>
        new()
        {
            WorldId = "test-world",
            FormatVersion = 1,
            Chapters =
            [
                new ChapterDefinition(FirstChapter, new SceneId("scene.test.one")),
                new ChapterDefinition(SecondChapter, new SceneId("scene.test.two"))
            ],
            Scenes = scenes ?? [],
            Rules = rules ?? [],
            Sequences = sequences ?? [],
            Dialogues = dialogues ?? [],
            Endings = endings ?? []
        };

    private static SceneDefinition CreateScene(
        string backgroundKey = "scene.test.background",
        AudioCueId? ambienceCue = null,
        IReadOnlyList<HotspotDefinition>? hotspots = null,
        IReadOnlyList<SceneEventDefinition>? events = null,
        IReadOnlyList<SceneConnectionDefinition>? connections = null) =>
        new(
            new SceneId("scene.test"),
            new TextKey("text.scene.test"),
            new SceneExtent(100, 100),
            [],
            hotspots ?? [],
            [],
            connections ?? [],
            events ?? [],
            BackgroundKey: backgroundKey,
            AmbienceCue: ambienceCue);

    private static ChapterAssetIndex WalkChapter(
        QuestDefinition definition,
        ChapterId chapter,
        IReadOnlyList<SceneDefinition>? scenes = null,
        IReadOnlyList<QuestRule>? rules = null,
        IReadOnlyList<SequenceDefinition>? sequences = null)
    {
        const BindingFlags instanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var collector = Activator.CreateInstance(CollectorType, instanceFlags, null, [definition], null)!;
        var walker = Activator.CreateInstance(WalkerType, instanceFlags, null, [definition, collector], null)!;

        VisitChapterMethod.Invoke(walker, new object?[]
        {
            chapter,
            scenes ?? Array.Empty<SceneDefinition>(),
            rules ?? Array.Empty<QuestRule>(),
            sequences ?? Array.Empty<SequenceDefinition>(),
            Array.Empty<DialogueDefinition>(),
            Array.Empty<ActorDefinition>(),
            Array.Empty<EndingDefinition>()
        });

        return (ChapterAssetIndex)BuildIndexMethod.Invoke(collector, null)!;
    }
}
