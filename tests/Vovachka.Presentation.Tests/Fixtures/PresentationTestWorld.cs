using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Vovachka.Presentation.Tests.Fixtures;

internal static class PresentationTestWorld
{
    internal const string WorldId = "test.presentation";
    internal const int FormatVersion = 1;

    internal static readonly SceneId Hall = new("scene.test.hall");
    internal static readonly SceneId Yard = new("scene.test.yard");
    internal static readonly ChapterId ChapterOne = new("act1");
    internal static readonly SpawnId HallStart = new("spawn.test.hall.start");
    internal static readonly SpawnId YardGate = new("spawn.test.yard.gate");

    internal static readonly HotspotId Lever = new("hotspot.test.lever");
    internal static readonly HotspotId Overlap = new("hotspot.test.overlap");
    internal static readonly HotspotId DisabledOverlap = new("hotspot.test.disabled-overlap");
    internal static readonly HotspotId UnderDisabled = new("hotspot.test.under-disabled");
    internal static readonly HotspotId HiddenHotspot = new("hotspot.test.hidden");
    internal static readonly HotspotId Hidable = new("hotspot.test.hidable");
    internal static readonly HotspotId Disablable = new("hotspot.test.disablable");
    internal static readonly HotspotId Door = new("hotspot.test.door");
    internal static readonly HotspotId GiveChest = new("hotspot.test.give");
    internal static readonly HotspotId CountChest = new("hotspot.test.count");
    internal static readonly HotspotId RemoveChest = new("hotspot.test.remove");
    internal static readonly HotspotId Workbench = new("hotspot.test.workbench");
    internal static readonly HotspotId DialogueChest = new("hotspot.test.dialogue");
    internal static readonly HotspotId RevealChest = new("hotspot.test.reveal");
    internal static readonly HotspotId EndingChest = new("hotspot.test.ending");
    internal static readonly HotspotId MoveHeroChest = new("hotspot.test.move-hero");
    internal static readonly HotspotId PlaceHeroChest = new("hotspot.test.place-hero");
    internal static readonly HotspotId HideHeroChest = new("hotspot.test.hide-hero");
    internal static readonly HotspotId Hider = new("hotspot.test.hider");
    internal static readonly HotspotId Disabler = new("hotspot.test.disabler");
    internal static readonly HotspotId TimedChest = new("hotspot.test.timed");
    internal static readonly HotspotId DialogueRestartChest = new("hotspot.test.dialogue-restart");
    internal static readonly HotspotId DialogueEndingChest = new("hotspot.test.dialogue-ending");

    internal static readonly ItemId Sausage = new("item.test.sausage");
    internal static readonly ItemId Pills = new("item.test.pills");
    internal static readonly ItemId Coin = new("item.test.coin");
    internal static readonly ItemId Key = new("item.test.key");

    internal static readonly VerbId Walk = new("verb.walk");
    internal static readonly VerbId Use = new("verb.use");
    internal static readonly VerbId Look = new("verb.look");

    internal static readonly ActorId Hero = new("actor.test.hero");
    internal static readonly DialogueId LetterDialogue = new("dialogue.test.letter");
    internal static readonly DialogueId RestartDialogue = new("dialogue.test.restart");
    internal static readonly DialogueId EndingDialogue = new("dialogue.test.ending");
    internal static readonly EndingId EndingWin = new("ending.test.win");
    internal static readonly SceneConnectionId HallToYard = new("connection.test.hall.yard");
    internal static readonly SequenceId TimedSequence = new("sequence.test.timed");

    internal static readonly FlagId Secret = new("flag.test.secret");
    internal static readonly FlagId Chosen = new("flag.test.chosen");

    internal static readonly TextKey TextHallLabel = new("text.test.scene.hall.label");
    internal static readonly TextKey TextHallName = new("text.test.scene.hall");
    internal static readonly TextKey TextYardName = new("text.test.scene.yard");
    internal static readonly TextKey TextLeverName = new("text.test.hotspot.lever");
    internal static readonly TextKey TextVerbWalk = new("verb.test.walk.name");
    internal static readonly TextKey TextVerbUse = new("verb.test.use.name");
    internal static readonly TextKey TextVerbLook = new("verb.test.look.name");
    internal static readonly TextKey TextWorldDefault = new("text.test.default");
    internal static readonly TextKey TextLeverLook = new("text.test.lever.look");
    internal static readonly TextKey TextLeverUse = new("text.test.lever.use");
    internal static readonly TextKey TextSpeaker = new("text.test.speaker");
    internal static readonly TextKey TextSausageName = new("text.test.sausage.name");
    internal static readonly TextKey TextSausageDescription = new("text.test.sausage.description");
    internal static readonly TextKey TextSausageLook = new("text.test.sausage.look");
    internal static readonly TextKey TextSausageUse = new("text.test.sausage.use");
    internal static readonly TextKey TextPillsName = new("text.test.pills.name");
    internal static readonly TextKey TextPillsDescription = new("text.test.pills.description");
    internal static readonly TextKey TextCoinName = new("text.test.coin.name");
    internal static readonly TextKey TextCoinDescription = new("text.test.coin.description");
    internal static readonly TextKey TextCoinLook = new("text.test.coin.look");
    internal static readonly TextKey TextKeyName = new("text.test.key.name");
    internal static readonly TextKey TextKeyDescription = new("text.test.key.description");
    internal static readonly TextKey TextKeyLook = new("text.test.key.look");
    internal static readonly TextKey TextCombined = new("text.test.combined");
    internal static readonly TextKey TextDialogueLine = new("text.test.dialogue.line");
    internal static readonly TextKey TextDialogueClose = new("text.test.dialogue.close");
    internal static readonly TextKey TextDialogueSecret = new("text.test.dialogue.secret");
    internal static readonly TextKey TextDialogueRestart = new("text.test.dialogue.restart");
    internal static readonly TextKey TextDialogueFinish = new("text.test.dialogue.finish");
    internal static readonly TextKey TextEnding = new("text.test.ending");

    internal static readonly AudioCueId SoundCue = new("sfx.test.sound");
    internal static readonly AudioCueId MusicCue = new("music.test.theme");
    internal static readonly AnimationCueId AnimationCue = new("anim.test.wave");

    internal static QuestDefinition CreateDefinition(
        IReadOnlyList<IQuestEffect>? startEffects = null,
        AudioCueId? chapterAmbience = null,
        AudioCueId? hallAmbience = null)
    {
        var hall = new SceneDefinition(
            Hall,
            TextHallName,
            new SceneExtent(800, 600),
            [new SpawnPointDefinition(HallStart, new ScenePoint(100, 100), Facing.Down)],
            [
                Hotspot(Lever, 200, 200, 100, 100, 5, name: TextLeverName),
                Hotspot(Overlap, 200, 200, 50, 50, 10),
                new HotspotDefinition(
                    DisabledOverlap,
                    Hall,
                    Rect(300, 300, 100, 100),
                    new ScenePoint(350, 420),
                    20,
                    EnabledWhen: [new FlagSet(Secret)]),
                Hotspot(UnderDisabled, 300, 300, 100, 100, 1),
                new HotspotDefinition(
                    HiddenHotspot,
                    Hall,
                    Rect(600, 100, 50, 50),
                    new ScenePoint(620, 200),
                    10,
                    VisibleWhen: [new FlagSet(Secret)]),
                Hotspot(Hidable, 50, 50, 40, 40, 5),
                Hotspot(Disablable, 100, 50, 40, 40, 5),
                Hotspot(Door, 650, 450, 100, 100, 10),
                Hotspot(GiveChest, 0, 0, 10, 10, 1),
                Hotspot(CountChest, 10, 0, 10, 10, 1),
                Hotspot(RemoveChest, 20, 0, 10, 10, 1),
                Hotspot(Workbench, 30, 0, 10, 10, 1),
                Hotspot(DialogueChest, 40, 0, 10, 10, 1),
                Hotspot(RevealChest, 50, 0, 10, 10, 1),
                Hotspot(EndingChest, 60, 0, 10, 10, 1),
                Hotspot(MoveHeroChest, 70, 0, 10, 10, 1),
                Hotspot(PlaceHeroChest, 80, 0, 10, 10, 1),
                Hotspot(HideHeroChest, 90, 0, 10, 10, 1),
                Hotspot(Hider, 110, 0, 10, 10, 1),
                Hotspot(Disabler, 120, 0, 10, 10, 1),
                Hotspot(TimedChest, 130, 0, 10, 10, 1),
                Hotspot(DialogueRestartChest, 140, 0, 10, 10, 1),
                Hotspot(DialogueEndingChest, 150, 0, 10, 10, 1)
            ],
            [new WalkAreaDefinition(Rect(0, 0, 800, 600))],
            [
                new SceneConnectionDefinition(
                    HallToYard,
                    Hall,
                    Yard,
                    YardGate,
                    SceneConnectionTrigger.Hotspot,
                    SceneTransitionStyle.Fade,
                    TriggerHotspot: Door)
            ],
            [],
            BackgroundKey: "bg.test.hall",
            AmbienceCue: hallAmbience,
            Labels: [new SceneLabelDefinition(TextHallLabel, new ScenePoint(40, 20), 140, 30)]);
        var yard = new SceneDefinition(
            Yard,
            TextYardName,
            new SceneExtent(600, 400),
            [new SpawnPointDefinition(YardGate, new ScenePoint(100, 100), Facing.Right)],
            [],
            [new WalkAreaDefinition(Rect(0, 0, 600, 400))],
            [],
            [],
            BackgroundKey: "bg.test.yard");
        return new QuestDefinition
        {
            WorldId = WorldId,
            FormatVersion = FormatVersion,
            Chapters = [new ChapterDefinition(ChapterOne, Hall, startEffects, AmbienceCue: chapterAmbience)],
            Scenes = [hall, yard],
            Verbs =
            [
                new VerbDefinition(
                    Walk,
                    TextVerbWalk,
                    "cursor.test.walk",
                    AcceptsScenePosition: true,
                    DefaultApproach: InteractionApproach.WalkThenApply),
                new VerbDefinition(
                    Use,
                    TextVerbUse,
                    "cursor.test.use",
                    DefaultApproach: InteractionApproach.WalkThenApply),
                new VerbDefinition(
                    Look,
                    TextVerbLook,
                    "cursor.test.look",
                    DefaultApproach: InteractionApproach.Immediate)
            ],
            Items =
            [
                new ItemDefinition(
                    Sausage,
                    TextSausageName,
                    TextSausageDescription,
                    "icon.test.sausage",
                    LookText: TextSausageLook,
                    UseText: TextSausageUse),
                new ItemDefinition(
                    Pills,
                    TextPillsName,
                    TextPillsDescription,
                    "icon.test.pills"),
                new ItemDefinition(
                    Coin,
                    TextCoinName,
                    TextCoinDescription,
                    "icon.test.coin",
                    Stackable: true,
                    LookText: TextCoinLook),
                new ItemDefinition(
                    Key,
                    TextKeyName,
                    TextKeyDescription,
                    "icon.test.key",
                    LookText: TextKeyLook)
            ],
            Actors =
            [
                new ActorDefinition(
                    Hero,
                    TextSpeaker,
                    ActorScope.Global,
                    Hall,
                    HallStart,
                    SpeedUnitsPerSecond: 200,
                    IsHero: true)
            ],
            Rules =
            [
                new QuestRule(
                    new RuleId("rule.test.default"),
                    RuleMatch.WorldDefault(),
                    Effects: [new ShowMessage(TextWorldDefault)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.lever.look"),
                    RuleMatch.ForHotspot(Lever, Look),
                    Effects: [new ShowMessage(TextLeverLook)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.lever.use"),
                    RuleMatch.ForHotspot(Lever, Use),
                    Effects:
                    [
                        new PlaySound(SoundCue),
                        new PlayMusic(MusicCue),
                        new PlayAnimation(AnimationCue, Hero),
                        new ShakeScreen(0.5),
                        new ShowMessage(TextLeverUse, TextSpeaker)
                    ],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.door.use"),
                    RuleMatch.ForHotspot(Door, Use),
                    Effects: [new NavigateScene(HallToYard)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.give"),
                    RuleMatch.ForHotspot(GiveChest, Use),
                    Effects: [new GiveItem(Coin, 3)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.count"),
                    RuleMatch.ForHotspot(CountChest, Use),
                    Effects: [new SetItemCount(Coin, 5)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.remove"),
                    RuleMatch.ForHotspot(RemoveChest, Use),
                    Effects: [new RemoveItem(Coin, 1)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.transform"),
                    RuleMatch.ForHotspot(Workbench, Use),
                    Effects: [new GiveItem(Sausage), new TransformItem(Sausage, Pills, 1, 2)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.dialogue"),
                    RuleMatch.ForHotspot(DialogueChest, Use),
                    Effects: [new StartDialogue(LetterDialogue)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.reveal"),
                    RuleMatch.ForHotspot(RevealChest, Use),
                    Effects: [new SetFlag(Secret)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.ending"),
                    RuleMatch.ForHotspot(EndingChest, Use),
                    Effects: [new EndGame(EndingWin)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.move-hero"),
                    RuleMatch.ForHotspot(MoveHeroChest, Use),
                    Effects: [new MoveActor(Hero, new ScenePoint(300, 300))],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.place-hero"),
                    RuleMatch.ForHotspot(PlaceHeroChest, Use),
                    Effects: [new PlaceActor(Hero, Hall, new ScenePoint(400, 400), Facing.Left)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.hide-hero"),
                    RuleMatch.ForHotspot(HideHeroChest, Use),
                    Effects: [new SetActorVisible(Hero, false)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.hider"),
                    RuleMatch.ForHotspot(Hider, Use),
                    Effects: [new HideHotspot(Hidable)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.disabler"),
                    RuleMatch.ForHotspot(Disabler, Use),
                    Effects: [new DisableHotspot(Disablable)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.timed"),
                    RuleMatch.ForHotspot(TimedChest, Use),
                    Effects: [new StartSequence(TimedSequence)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.dialogue.restart"),
                    RuleMatch.ForHotspot(DialogueRestartChest, Use),
                    Effects: [new StartDialogue(RestartDialogue)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.dialogue.ending"),
                    RuleMatch.ForHotspot(DialogueEndingChest, Use),
                    Effects: [new StartDialogue(EndingDialogue)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.coin.look"),
                    RuleMatch.ForInventoryItem(Coin, Look),
                    Effects: [new ShowMessage(TextCoinLook)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.key.look"),
                    RuleMatch.ForInventoryItem(Key, Look),
                    Effects: [new ShowMessage(TextKeyLook)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.pills.look.dialogue"),
                    RuleMatch.ForInventoryItem(Pills, Look),
                    Effects: [new StartDialogue(LetterDialogue)],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.combine"),
                    RuleMatch.ForInventoryItem(Pills, tool: Coin),
                    Effects:
                    [
                        new RemoveItem(Coin, 3),
                        new SetItemCount(Pills, 2),
                        new ShowMessage(TextCombined)
                    ],
                    Approach: InteractionApproach.Immediate),
                new QuestRule(
                    new RuleId("rule.test.combine.dialogue"),
                    RuleMatch.ForInventoryItem(Coin, tool: Pills),
                    Effects: [new StartDialogue(LetterDialogue)],
                    Approach: InteractionApproach.Immediate)
            ],
            Dialogues =
            [
                new DialogueDefinition(
                    LetterDialogue,
                    "line",
                    [
                        new SayNode("line", TextDialogueLine, TextSpeaker, "choices"),
                        new ChoiceNode(
                            "choices",
                            [
                                new DialogueChoice(
                                    "secret",
                                    TextDialogueSecret,
                                    Conditions: [new FlagSet(Secret)],
                                    Effects: [new SetFlag(Chosen)],
                                    Next: "end"),
                                new DialogueChoice("close", TextDialogueClose, Next: "end")
                            ]),
                        new EndNode("end")
                    ]),
                new DialogueDefinition(
                    RestartDialogue,
                    "line",
                    [
                        new SayNode("line", TextDialogueLine, TextSpeaker, "choices"),
                        new ChoiceNode(
                            "choices",
                            [
                                new DialogueChoice(
                                    "restart",
                                    TextDialogueRestart,
                                    Effects: [new RestartChapter()])
                            ])
                    ]),
                new DialogueDefinition(
                    EndingDialogue,
                    "line",
                    [
                        new SayNode("line", TextDialogueLine, TextSpeaker, "choices"),
                        new ChoiceNode(
                            "choices",
                            [
                                new DialogueChoice(
                                    "finish",
                                    TextDialogueFinish,
                                    Effects: [new EndGame(EndingWin)])
                            ])
                    ])
            ],
            Sequences =
            [
                new SequenceDefinition(
                    TimedSequence,
                    SequenceScope.Global,
                    [
                        new WaitStep(TimeSpan.FromSeconds(1)),
                        new ApplyEffectsStep([new GiveItem(Key), new ShowMessage(TextKeyLook)])
                    ])
            ],
            Endings =
            [
                new EndingDefinition(EndingWin, EndingKind.Success, [TextEnding])
            ]
        };
    }

    private static HotspotDefinition Hotspot(
        HotspotId id,
        double x,
        double y,
        double width,
        double height,
        int priority,
        TextKey? name = null) =>
        new(
            id,
            Hall,
            Rect(x, y, width, height),
            new ScenePoint(x + (width / 2), y + height + 20),
            10,
            Priority: priority,
            Name: name);

    private static ScenePolygon Rect(double x, double y, double width, double height) =>
        new(
        [
            new ScenePoint(x, y),
            new ScenePoint(x + width, y),
            new ScenePoint(x + width, y + height),
            new ScenePoint(x, y + height)
        ]);
}
