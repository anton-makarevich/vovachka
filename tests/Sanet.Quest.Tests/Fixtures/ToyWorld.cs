using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;

namespace Sanet.Quest.Tests.Fixtures;

public static class ToyWorld
{
    public const string WorldId = "toy.world";
    public const int FormatVersion = 1;

    public static readonly SceneId Hall = new("scene.toy.hall");
    public static readonly SceneId Yard = new("scene.toy.yard");
    public static readonly SceneId Cellar = new("scene.toy.cellar");

    public static readonly ChapterId ChapterOne = new("chapter.toy.one");
    public static readonly ChapterId ChapterTwo = new("chapter.toy.two");

    public static readonly SpawnId HallStart = new("spawn.toy.hall.start");
    public static readonly SpawnId HallDoor = new("spawn.toy.hall.door");
    public static readonly SpawnId YardGate = new("spawn.toy.yard.gate");
    public static readonly SpawnId YardTree = new("spawn.toy.yard.tree");
    public static readonly SpawnId CellarEntry = new("spawn.toy.cellar.entry");

    public static readonly HotspotId Chest = new("hotspot.toy.hall.chest");
    public static readonly HotspotId Door = new("hotspot.toy.hall.door");
    public static readonly HotspotId Sign = new("hotspot.toy.hall.sign");
    public static readonly HotspotId Lever = new("hotspot.toy.hall.lever");
    public static readonly HotspotId Bell = new("hotspot.toy.hall.bell");
    public static readonly HotspotId Hidden = new("hotspot.toy.hall.hidden");
    public static readonly HotspotId Disabled = new("hotspot.toy.hall.disabled");
    public static readonly HotspotId Box = new("hotspot.toy.hall.box");
    public static readonly HotspotId MusicBox = new("hotspot.toy.hall.musicbox");
    public static readonly HotspotId Tree = new("hotspot.toy.yard.tree");
    public static readonly HotspotId River = new("hotspot.toy.yard.river");

    public static readonly ItemId Key = new("item.toy.key");
    public static readonly ItemId Coin = new("item.toy.coin");
    public static readonly ItemId Letter = new("item.toy.letter");
    public static readonly ItemId RawSausage = new("item.toy.sausage.raw");
    public static readonly ItemId CookedSausage = new("item.toy.sausage.cooked");

    public static readonly VerbId Look = new("verb.toy.look");
    public static readonly VerbId Use = new("verb.toy.use");
    public static readonly VerbId Walk = new("verb.toy.walk");
    public static readonly VerbId Talk = new("verb.toy.talk");

    public static readonly ActorId Hero = new("actor.toy.hero");
    public static readonly ActorId Merchant = new("actor.toy.merchant");
    public static readonly ActorId Guide = new("actor.toy.guide");
    public static readonly ActorId Cat = new("actor.toy.cat");

    public static readonly DialogueId ShopDialogue = new("dialogue.toy.shop");
    public static readonly DialogueId GateDialogue = new("dialogue.toy.gate");

    public static readonly SequenceId IntroSequence = new("sequence.toy.intro");
    public static readonly SequenceId GlobalTravelSequence = new("sequence.toy.global_travel");
    public static readonly SequenceId EventSequence = new("sequence.toy.event");

    public static readonly EndingId SuccessEnding = new("ending.toy.success");
    public static readonly EndingId FailureEnding = new("ending.toy.failure");

    public static readonly SceneConnectionId HallToYard = new("connection.toy.hall.yard");
    public static readonly SceneConnectionId HallToCellar = new("connection.toy.hall.cellar");
    public static readonly SceneConnectionId YardToHall = new("connection.toy.yard.hall");
    public static readonly SceneConnectionId CellarToHall = new("connection.toy.cellar.hall");

    public static readonly FlagId ChapterOneStarted = new("flag.toy.chapter.one.started");
    public static readonly FlagId ChapterTwoStarted = new("flag.toy.chapter.two.started");
    public static readonly FlagId CellarUnlocked = new("flag.toy.cellar.unlocked");
    public static readonly FlagId BoxOpen = new("flag.toy.box.open");
    public static readonly FlagId Secret = new("flag.toy.secret");
    public static readonly FlagId Power = new("flag.toy.power");
    public static readonly FlagId EventsActive = new("flag.toy.events.active");
    public static readonly FlagId HallEntered = new("flag.toy.hall.entered");
    public static readonly FlagId YardEvents = new("flag.toy.yard.events");
    public static readonly FlagId YardEventEffectRan = new("flag.toy.yard.event.effect");
    public static readonly FlagId EventSequenceRan = new("flag.toy.event.sequence.ran");
    public static readonly FlagId SequenceDone = new("flag.toy.sequence.done");
    public static readonly FlagId GuideMoved = new("flag.toy.guide.moved");
    public static readonly FlagId RiverDanger = new("flag.toy.river.danger");
    public static readonly FlagId Bought = new("flag.toy.bought");
    public static readonly FlagId Member = new("flag.toy.member");
    public static readonly FlagId ChapterOneDone = new("flag.toy.chapter.one.done");

    public static readonly VariableId Money = new("variable.toy.money");

    public static readonly RuleId RuleWorldDefault = new("rule.toy.world.default");
    public static readonly RuleId RuleHallDefault = new("rule.toy.hall.default");
    public static readonly RuleId RuleHallLook = new("rule.toy.hall.look");
    public static readonly RuleId RuleHallCoin = new("rule.toy.hall.coin");
    public static readonly RuleId RuleChestUnlock = new("rule.toy.chest.unlock");
    public static readonly RuleId RuleChestLook = new("rule.toy.chest.look");
    public static readonly RuleId RuleChestDefault = new("rule.toy.chest.default");
    public static readonly RuleId RuleLeverHigh = new("rule.toy.lever.high");
    public static readonly RuleId RuleLeverLow = new("rule.toy.lever.low");
    public static readonly RuleId RuleBellFirst = new("rule.toy.bell.first");
    public static readonly RuleId RuleBellSecond = new("rule.toy.bell.second");
    public static readonly RuleId RuleBoxClosed = new("rule.toy.box.closed");
    public static readonly RuleId RuleBoxOpen = new("rule.toy.box.open");
    public static readonly RuleId RuleMusicBoxStart = new("rule.toy.musicbox.start");
    public static readonly RuleId RuleMerchantTalk = new("rule.toy.merchant.talk");
    public static readonly RuleId RuleCatLook = new("rule.toy.cat.look");
    public static readonly RuleId RuleCatTalk = new("rule.toy.cat.talk");
    public static readonly RuleId RuleLetterLook = new("rule.toy.letter.look");
    public static readonly RuleId RuleLetterCoin = new("rule.toy.letter.coin");
    public static readonly RuleId RuleYardTreeUse = new("rule.toy.yard.tree.use");
    public static readonly RuleId RuleYardRiverUse = new("rule.toy.yard.river.use");

    public static readonly SceneEventId HallEnterFirst = new("event.toy.hall.enter.first");
    public static readonly SceneEventId HallEnterSecond = new("event.toy.hall.enter.second");
    public static readonly SceneEventId HallExit = new("event.toy.hall.exit");
    public static readonly SceneEventId YardEnterSequence = new("event.toy.yard.enter.sequence");

    public static readonly SceneRegionId HallFloorRegion = new("region.toy.hall.floor");

    public static readonly TextKey TextWorldDefault = new("text.toy.world.default");
    public static readonly TextKey TextHallDefault = new("text.toy.hall.default");
    public static readonly TextKey TextHallLook = new("text.toy.hall.look");
    public static readonly TextKey TextHallCoin = new("text.toy.hall.coin");
    public static readonly TextKey TextChestUnlock = new("text.toy.chest.unlock");
    public static readonly TextKey TextChestLook = new("text.toy.chest.look");
    public static readonly TextKey TextChestDefault = new("text.toy.chest.default");
    public static readonly TextKey TextLeverHigh = new("text.toy.lever.high");
    public static readonly TextKey TextLeverLow = new("text.toy.lever.low");
    public static readonly TextKey TextBellFirst = new("text.toy.bell.first");
    public static readonly TextKey TextBellSecond = new("text.toy.bell.second");
    public static readonly TextKey TextBoxClosed = new("text.toy.box.closed");
    public static readonly TextKey TextBoxOpen = new("text.toy.box.open");
    public static readonly TextKey TextCatLook = new("text.toy.cat.look");
    public static readonly TextKey TextLetterLook = new("text.toy.letter.look");
    public static readonly TextKey TextLetterCoin = new("text.toy.letter.coin");
    public static readonly TextKey TextSeqHello = new("text.toy.sequence.hello");
    public static readonly TextKey TextStartup = new("text.toy.startup");
    public static readonly TextKey TextGuideArrived = new("text.toy.guide.arrived");
    public static readonly TextKey TextEventSequence = new("text.toy.event.sequence");
    public static readonly TextKey TextShopGreeting = new("text.toy.shop.greeting");
    public static readonly TextKey TextShopBuy = new("text.toy.shop.buy");
    public static readonly TextKey TextShopLeave = new("text.toy.shop.leave");
    public static readonly TextKey TextShopBought = new("text.toy.shop.bought");
    public static readonly TextKey TextMemberHello = new("text.toy.member.hello");
    public static readonly TextKey TextGuestHello = new("text.toy.guest.hello");
    public static readonly TextKey TextEndingSuccess = new("text.toy.ending.success");
    public static readonly TextKey TextEndingFailure = new("text.toy.ending.failure");
    public static readonly TextKey TextSpeakerShop = new("text.toy.speaker.shop");
    public static readonly TextKey TextHallName = new("text.toy.scene.hall");
    public static readonly TextKey TextYardName = new("text.toy.scene.yard");
    public static readonly TextKey TextCellarName = new("text.toy.scene.cellar");
    public static readonly TextKey TextChestName = new("text.toy.hotspot.chest");
    public static readonly TextKey TextHeroName = new("text.toy.actor.hero");
    public static readonly TextKey TextMerchantName = new("text.toy.actor.merchant");
    public static readonly TextKey TextGuideName = new("text.toy.actor.guide");
    public static readonly TextKey TextCatName = new("text.toy.actor.cat");

    public static readonly AudioCueId SoundChime = new("audio.toy.chime");
    public static readonly AudioCueId MusicTheme = new("audio.toy.theme");
    public static readonly AnimationCueId AnimationWave = new("animation.toy.wave");

    public static QuestDefinition Create()
    {
        var hall = new SceneDefinition(
            Hall,
            TextHallName,
            new SceneExtent(800, 600),
            [
                new SpawnPointDefinition(HallStart, new ScenePoint(100, 100), Facing.Down),
                new SpawnPointDefinition(HallDoor, new ScenePoint(700, 500), Facing.Right)
            ],
            [
                Hotspot(Chest, Hall, 200, 200, 100, 100, new ScenePoint(250, 340), 15, TextChestName),
                Hotspot(Door, Hall, 650, 450, 100, 100, new ScenePoint(680, 480), 15),
                Hotspot(Sign, Hall, 320, 100, 40, 40, new ScenePoint(340, 160), 10),
                Hotspot(Lever, Hall, 100, 300, 40, 40, new ScenePoint(120, 360), 10),
                Hotspot(Bell, Hall, 100, 400, 40, 40, new ScenePoint(120, 460), 10),
                new HotspotDefinition(
                    Hidden,
                    Hall,
                    Rect(50, 500, 40, 40),
                    new ScenePoint(70, 550),
                    10,
                    [new FlagSet(Secret)]),
                new HotspotDefinition(
                    Disabled,
                    Hall,
                    Rect(50, 550, 40, 40),
                    new ScenePoint(70, 520),
                    10,
                    EnabledWhen: [new FlagSet(Power)]),
                Hotspot(Box, Hall, 150, 200, 40, 40, new ScenePoint(170, 250), 10),
                Hotspot(MusicBox, Hall, 550, 100, 40, 40, new ScenePoint(570, 160), 10)
            ],
            [
                new WalkAreaDefinition(
                    Rect(0, 0, 800, 600),
                    [Rect(300, 400, 120, 120)])
            ],
            [
                new SceneConnectionDefinition(
                    HallToYard,
                    Hall,
                    Yard,
                    YardGate,
                    SceneConnectionTrigger.Hotspot,
                    SceneTransitionStyle.WalkThrough,
                    Effects: [new StartChapter(ChapterTwo)],
                    TriggerHotspot: Door),
                new SceneConnectionDefinition(
                    HallToCellar,
                    Hall,
                    Cellar,
                    CellarEntry,
                    SceneConnectionTrigger.Portal,
                    SceneTransitionStyle.Fade,
                    Conditions: [new FlagSet(CellarUnlocked)],
                    TriggerArea: Rect(700, 200, 80, 80))
            ],
            [
                new SceneEventDefinition(
                    HallEnterFirst,
                    SceneEventKind.Enter,
                    [new FlagSet(EventsActive)],
                    [new SetFlag(HallEntered), new ShowMessage(TextEventSequence)]),
                new SceneEventDefinition(
                    HallEnterSecond,
                    SceneEventKind.Enter,
                    [new FlagSet(EventsActive)],
                    [new AddScore(1), new ShowMessage(TextWorldDefault)]),
                new SceneEventDefinition(
                    HallExit,
                    SceneEventKind.Exit,
                    [new FlagSet(EventsActive)],
                    [new ShowMessage(TextHallLook)])
            ],
            SceneLoadHint.WholeScene,
            [new SceneRegionDefinition(HallFloorRegion, Rect(0, 0, 400, 300), TextHallName)],
            [new ActorPlacementDefinition(Cat, Position: new ScenePoint(610, 510), Facing: Facing.Left)]);

        var yard = new SceneDefinition(
            Yard,
            TextYardName,
            new SceneExtent(900, 600),
            [
                new SpawnPointDefinition(YardGate, new ScenePoint(100, 100), Facing.Down),
                new SpawnPointDefinition(YardTree, new ScenePoint(650, 450), Facing.Down)
            ],
            [
                Hotspot(Tree, Yard, 600, 300, 100, 100, new ScenePoint(650, 420), 15),
                Hotspot(River, Yard, 750, 100, 100, 100, new ScenePoint(800, 220), 15)
            ],
            [new WalkAreaDefinition(Rect(0, 0, 900, 600))],
            [
                new SceneConnectionDefinition(
                    YardToHall,
                    Yard,
                    Hall,
                    HallStart,
                    SceneConnectionTrigger.Portal,
                    SceneTransitionStyle.Fade,
                    TriggerArea: Rect(0, 0, 100, 100))
            ],
            [
                new SceneEventDefinition(
                    YardEnterSequence,
                    SceneEventKind.Enter,
                    [new FlagSet(YardEvents)],
                    [new SetFlag(YardEventEffectRan)],
                    EventSequence)
            ]);

        var cellar = new SceneDefinition(
            Cellar,
            TextCellarName,
            new SceneExtent(600, 400),
            [new SpawnPointDefinition(CellarEntry, new ScenePoint(100, 100), Facing.Up)],
            [],
            [new WalkAreaDefinition(Rect(0, 0, 600, 400))],
            [
                new SceneConnectionDefinition(
                    CellarToHall,
                    Cellar,
                    Hall,
                    HallStart,
                    SceneConnectionTrigger.Portal,
                    SceneTransitionStyle.Fade,
                    TriggerArea: Rect(0, 0, 100, 100))
            ],
            []);

        return new QuestDefinition
        {
            WorldId = WorldId,
            FormatVersion = FormatVersion,
            Chapters =
            [
                new ChapterDefinition(
                    ChapterOne,
                    Hall,
                    [new SetFlag(ChapterOneStarted)],
                    new FlagSet(ChapterOneDone),
                    ChapterTwo,
                    HallStart),
                new ChapterDefinition(
                    ChapterTwo,
                    Yard,
                    [new SetFlag(ChapterTwoStarted)],
                    StartSpawn: YardGate)
            ],
            Scenes = [hall, yard, cellar],
            Verbs =
            [
                new VerbDefinition(Look, TextHallLook, DefaultApproach: InteractionApproach.Immediate),
                new VerbDefinition(Use, TextHallDefault, DefaultApproach: InteractionApproach.WalkThenApply),
                new VerbDefinition(Walk, TextWorldDefault, AcceptsScenePosition: true, AcceptsTarget: false, DefaultApproach: InteractionApproach.WalkThenApply),
                new VerbDefinition(Talk, TextHallCoin, DefaultApproach: InteractionApproach.Immediate)
            ],
            Items =
            [
                Item(Key, "key", false, TextChestLook, TextChestUnlock),
                Item(Coin, "coin", true, TextHallCoin, TextHallCoin),
                Item(Letter, "letter", false, TextLetterLook, TextLetterCoin),
                Item(RawSausage, "raw", false, TextShopGreeting, TextShopBuy),
                Item(CookedSausage, "cooked", false, TextShopBought, TextShopBought)
            ],
            Actors =
            [
                new ActorDefinition(Hero, TextHeroName, ActorScope.Global, Hall, HallStart, SpeedUnitsPerSecond: 200, IsHero: true),
                new ActorDefinition(Merchant, TextMerchantName, ActorScope.Scene, Hall, DefaultPosition: new ScenePoint(650, 150), InteractionPoint: new ScenePoint(650, 220), InteractionRange: 25, SpeedUnitsPerSecond: 150),
                new ActorDefinition(Guide, TextGuideName, ActorScope.Chapter, Yard, DefaultPosition: new ScenePoint(350, 200), InteractionPoint: new ScenePoint(350, 250), InteractionRange: 30, SpeedUnitsPerSecond: 150),
                new ActorDefinition(Cat, TextCatName, ActorScope.Scene, Hall, DefaultPosition: new ScenePoint(600, 500), InteractionPoint: new ScenePoint(600, 480), InteractionRange: 20, SpeedUnitsPerSecond: 150)
            ],
            Rules =
            [
                new QuestRule(RuleWorldDefault, RuleMatch.WorldDefault(), Effects: [new ShowMessage(TextWorldDefault)]),
                new QuestRule(RuleHallDefault, RuleMatch.ForScene(Hall), Effects: [new ShowMessage(TextHallDefault)]),
                new QuestRule(RuleHallLook, RuleMatch.ForScene(Hall, verb: Look), Effects: [new ShowMessage(TextHallLook)]),
                new QuestRule(RuleHallCoin, RuleMatch.ForScene(Hall, tool: Coin), Effects: [new ShowMessage(TextHallCoin)]),
                new QuestRule(RuleChestUnlock, RuleMatch.ForHotspot(Chest, tool: Key), Effects: [new RemoveItem(Key), new SetFlag(CellarUnlocked), new ShowMessage(TextChestUnlock)]),
                new QuestRule(RuleChestLook, RuleMatch.ForHotspot(Chest, verb: Look), Effects: [new ShowMessage(TextChestLook)]),
                new QuestRule(RuleChestDefault, RuleMatch.ForHotspot(Chest), Effects: [new GiveItem(Key), new AddVariable(Money, 15), new ShowMessage(TextChestDefault)]),
                new QuestRule(RuleLeverHigh, RuleMatch.ForHotspot(Lever, verb: Use), Effects: [new ShowMessage(TextLeverHigh)], Priority: 10),
                new QuestRule(RuleLeverLow, RuleMatch.ForHotspot(Lever, verb: Use), Effects: [new ShowMessage(TextLeverLow)], Priority: 0),
                new QuestRule(RuleBellFirst, RuleMatch.ForHotspot(Bell, verb: Use), Effects: [new ShowMessage(TextBellFirst)]),
                new QuestRule(RuleBellSecond, RuleMatch.ForHotspot(Bell, verb: Use), Effects: [new ShowMessage(TextBellSecond)]),
                new QuestRule(RuleBoxClosed, RuleMatch.ForHotspot(Box, verb: Use), Conditions: [new FlagClear(BoxOpen)], Effects: [new SetFlag(BoxOpen), new ShowMessage(TextBoxClosed)]),
                new QuestRule(RuleBoxOpen, RuleMatch.ForHotspot(Box, verb: Use), Conditions: [new FlagSet(BoxOpen)], Effects: [new ShowMessage(TextBoxOpen)]),
                new QuestRule(RuleMusicBoxStart, RuleMatch.ForHotspot(MusicBox, verb: Use), Effects: [new StartSequence(IntroSequence)], Approach: InteractionApproach.Immediate),
                new QuestRule(RuleMerchantTalk, RuleMatch.ForActor(Merchant, verb: Talk), Effects: [new StartDialogue(ShopDialogue)], Approach: InteractionApproach.Immediate),
                new QuestRule(RuleCatLook, RuleMatch.ForActor(Cat, verb: Look), Effects: [new ShowMessage(TextCatLook)], Approach: InteractionApproach.Immediate),
                new QuestRule(RuleCatTalk, RuleMatch.ForActor(Cat, verb: Talk), Effects: [new StartSequence(GlobalTravelSequence)], Approach: InteractionApproach.Immediate),
                new QuestRule(RuleLetterLook, RuleMatch.ForInventoryItem(Letter, verb: Look), Effects: [new ShowMessage(TextLetterLook)]),
                new QuestRule(RuleLetterCoin, RuleMatch.ForInventoryItem(Letter, tool: Coin), Effects: [new ShowMessage(TextLetterCoin)]),
                new QuestRule(RuleYardTreeUse, RuleMatch.ForHotspot(Tree, verb: Use), Effects: [new EndGame(SuccessEnding)], Approach: InteractionApproach.Immediate),
                new QuestRule(RuleYardRiverUse, RuleMatch.ForHotspot(River, verb: Use), Conditions: [new FlagSet(RiverDanger)], Effects: [new EndGame(FailureEnding)], Approach: InteractionApproach.Immediate)
            ],
            Dialogues =
            [
                new DialogueDefinition(
                    ShopDialogue,
                    "start",
                    [
                        new SayNode("start", TextShopGreeting, TextSpeakerShop, "menu"),
                        new ChoiceNode(
                            "menu",
                            [
                                new DialogueChoice(
                                    "buy",
                                    TextShopBuy,
                                    [new VariableAtLeast(Money, 10), new NotCondition(new HasItem(RawSausage))],
                                    [new AddVariable(Money, -10), new GiveItem(RawSausage), new SetFlag(Bought)],
                                    "bought"),
                                new DialogueChoice("leave", TextShopLeave, Next: "end")
                            ]),
                        new SayNode("bought", TextShopBought, TextSpeakerShop, "end"),
                        new EndNode("end")
                    ]),
                new DialogueDefinition(
                    GateDialogue,
                    "check",
                    [
                        new ConditionNode("check", new FlagSet(Member), "member", "guest"),
                        new EffectsNode("member", [new AddScore(2)], "memberSay"),
                        new SayNode("memberSay", TextMemberHello, Next: "end"),
                        new SayNode("guest", TextGuestHello, Next: "end"),
                        new EndNode("end")
                    ])
            ],
            Sequences =
            [
                new SequenceDefinition(
                    IntroSequence,
                    SequenceScope.Scene,
                    [
                        new ShowMessageStep(TextSeqHello),
                        new PlaySoundStep(SoundChime),
                        new WaitStep(TimeSpan.FromSeconds(2)),
                        new ApplyEffectsStep([new SetFlag(SequenceDone), new AddScore(5)]),
                        new PlayMusicStep(MusicTheme),
                        new PlayAnimationStep(Hero, AnimationWave)
                    ]),
                new SequenceDefinition(
                    GlobalTravelSequence,
                    SequenceScope.Global,
                    [
                        new WaitStep(TimeSpan.FromSeconds(1)),
                        new PlaceActorStep(Guide, Yard, new ScenePoint(400, 300), Facing.Left, true),
                        new SetActorVisibleStep(Guide, true),
                        new MoveActorStep(Guide, new ScenePoint(500, 300)),
                        new WaitUntilArrivedStep(Guide),
                        new ApplyEffectsStep([new SetFlag(GuideMoved)]),
                        new ShowMessageStep(TextGuideArrived)
                    ]),
                new SequenceDefinition(
                    EventSequence,
                    SequenceScope.Global,
                    [
                        new ShowMessageStep(TextEventSequence),
                        new ApplyEffectsStep([new SetFlag(EventSequenceRan)])
                    ])
            ],
            Endings =
            [
                new EndingDefinition(SuccessEnding, EndingKind.Success, [TextEndingSuccess]),
                new EndingDefinition(FailureEnding, EndingKind.Failure, [TextEndingFailure])
            ]
        };
    }

    public static QuestDefinition ReplaceScene(QuestDefinition world, SceneDefinition scene) =>
        world with
        {
            Scenes = world.Scenes.Select(candidate => candidate.Id == scene.Id ? scene : candidate).ToList()
        };

    public static QuestDefinition ReplaceConnection(
        QuestDefinition world,
        SceneId sceneId,
        SceneConnectionId connectionId,
        SceneConnectionDefinition replacement)
    {
        var scene = world.FindScene(sceneId)!;
        var connections = scene.Connections
            .Select(connection => connection.Id == connectionId ? replacement : connection)
            .ToList();
        return ReplaceScene(world, scene with { Connections = connections });
    }

    public static QuestDefinition ReplaceRule(QuestDefinition world, RuleId ruleId, QuestRule replacement) =>
        world with
        {
            Rules = world.Rules.Select(rule => rule.Id == ruleId ? replacement : rule).ToList()
        };

    public static QuestSession CreateSessionWithEffects(
        IReadOnlyList<IQuestEffect> effects,
        DateTimeOffset? now = null)
    {
        var rule = new QuestRule(
            new RuleId("rule.test.effects"),
            RuleMatch.ForInventoryItem(Letter, verb: Talk),
            Effects: effects,
            Approach: InteractionApproach.Immediate);
        var world = Create() with { Rules = [.. Create().Rules, rule] };
        return new QuestSession(
            world,
            new QuestClock(now ?? new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
    }

    public static QuestSession CreateSession(DateTimeOffset? now = null, IQuestPresenter? presenter = null) =>
        new(Create(), new QuestClock(now ?? new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)), presenter);

    private static HotspotDefinition Hotspot(
        HotspotId id,
        SceneId scene,
        double x,
        double y,
        double width,
        double height,
        ScenePoint approach,
        double range,
        TextKey? name = null) =>
        new(id, scene, Rect(x, y, width, height), approach, range, Name: name);

    private static ItemDefinition Item(
        ItemId id,
        string key,
        bool stackable,
        TextKey look,
        TextKey use) =>
        new(id, new TextKey($"text.toy.item.{key}.name"), new TextKey($"text.toy.item.{key}.desc"), Stackable: stackable, LookText: look, UseText: use);

    private static ScenePolygon Rect(double x, double y, double width, double height) =>
        new(
        [
            new ScenePoint(x, y),
            new ScenePoint(x + width, y),
            new ScenePoint(x + width, y + height),
            new ScenePoint(x, y + height)
        ]);
}
