# Sanet.Quest Engine Design

`Sanet.Quest` is the L1 reusable quest/adventure engine. It replaces the working name `Sanet.PointAndClick`. The rename reflects the scope: the reusable part is a quest world, interaction rules, state, inventory, dialogue and state snapshot/restore, not a specific point-and-click presentation or a renderer.

The engine has no knowledge of Vovachka, content such as a wardrobe, MonoGame, Gum, Avalonia, MVVM, Windows, DirectX or files on disk. Concrete content and platform behaviour are supplied by outer layers.

## 1. Goals and non-goals

### Goals

- Model a small story-driven adventure as data plus a deterministic runtime.
- Make interactions (verb/tool + target) explicit, inspectable and testable.
- Keep all mutable game state in one serialisable snapshot.
- Support scenes, hotspots, walkable areas, items, inventory, item combinations, dialogues, cutscenes, chapters, endings and state snapshot/restore.
- Emit presentation-neutral outcomes instead of showing UI directly.
- Allow the same engine to drive MonoGame, Avalonia, tests or a future host.
- Make content validation possible before a game is run.

### Non-goals

- Rendering, sprites, Gum layout, input devices, audio playback.
- Asset loading/streaming and scene activation policy; the engine emits activation hints/events and the host implements them.
- Localized string storage or culture handling.
- Platform storage, registry, file dialogs or process lifetime.
- A visual editor or scripting language (a later tool may emit the same content model).
- Vovachka-specific rules, item ids, flag names or text.

## 2. Design principles

1. **Definitions are immutable; session state is mutable.** Content describes what can happen. A save snapshot records what has happened.
2. **Rules are data, not switch statements.** A target/verb/tool combination resolves through ordered rules with conditions and effects.
3. **Effects describe intent, not platform calls.** `ShowMessage(TextKey)`, `PlaySound(CueId)`, `ChangeScene(SceneId)` are domain outcomes; the host performs them.
4. **Time is an engine input.** `Update(delta)` advances movement and sequences. VB timers become deterministic sequence steps.
5. **Text is a key.** The engine never contains user-facing prose.
6. **One state snapshot is the truth.** Do not infer state from view visibility, timer enablement or the currently selected cursor.
7. **Fail loudly in content validation.** Unknown ids, missing text keys and unsatisfiable rules are build/test errors.
8. **Content-specific behaviour stays in the game layer.** When a generic effect is not enough, add a named extension in `Vovachka.Game`, not a special case in the engine.

## 3. Conceptual model

```text
QuestDefinition
├── World identity and version
├── Verbs
├── Items and item combinations
├── Actors
├── Chapters
├── Scenes
│   ├── Background / ambience ids
│   ├── Walkable areas
│   ├── Spawn points
│   ├── Hotspots
│   ├── Initial actor placements
│   ├── Scene events (enter/exit)
│   └── Connections to other scenes
├── Scene graph (navigation model)
├── Rules (target + verb/tool -> conditions -> effects)
├── Dialogues
└── Endings

QuestSession
├── QuestState (flags, variables, inventory, positions, chapter, scene)
├── InteractionResolver
├── InventoryService
├── MovementService
├── SceneNavigationService
├── DialogueRunner
├── SequenceRunner
└── Event/Outcome stream
```

### Identity types

Use strongly typed, string-backed ids so unrelated ids cannot be mixed:

```csharp
public readonly record struct SceneId(string Value);
public readonly record struct SceneConnectionId(string Value);
public readonly record struct SceneRegionId(string Value);
public readonly record struct SceneEventId(string Value);
public readonly record struct HotspotId(string Value);
public readonly record struct ItemId(string Value);
public readonly record struct ActorId(string Value);
public readonly record struct VerbId(string Value);
public readonly record struct ChapterId(string Value);
public readonly record struct FlagId(string Value);
public readonly record struct VariableId(string Value);
public readonly record struct DialogueId(string Value);
public readonly record struct RuleId(string Value);
public readonly record struct SequenceId(string Value);
public readonly record struct AnimationCueId(string Value);
public readonly record struct TextKey(string Value);
public readonly record struct AudioCueId(string Value);
public readonly record struct EndingId(string Value);
public readonly record struct SpawnId(string Value);
```

Ids are stable, human-readable and namespaced by content (`scene.home.hall`, `hotspot.home.hall.wardrobe`, `item.hammer`, `verb.look`). They are not form names or numeric indexes.

## 4. Definition model

### World and chapters

- `QuestDefinition` owns the world id, format version, the scene graph, definitions and validation entry point.
- `ChapterDefinition` has an id, start scene, start effects, optional completion condition, next chapter and an optional chapter-level ambience cue. Vovachka's three acts are chapters, but the engine treats them generically; scene-level `SceneDefinition.AmbienceCue` can override the chapter bed for a specific room.
- `EndingDefinition` has an id, optional text sequence and a semantic kind (success, failure, restart). The host decides how to present "game over" and whether to offer restart.

### Scenes

`SceneDefinition` contains:

- `SceneId`, display `TextKey`, scene-level visual/ambience metadata (background(s), lighting, audio bed).
- `IReadOnlyList<HotspotDefinition>`.
- `IReadOnlyList<WalkAreaDefinition>` or a single walkable polygon set.
- `IReadOnlyList<SceneConnectionDefinition>` / spawn points.
- Initial actor placements.
- Scene events (enter/exit) with conditions, effects and optional sequences.

`HotspotDefinition` contains:

- `HotspotId`, `SceneId`.
- Hit shape in scene-space coordinates (a polygon or rectangle; the engine's own geometry primitives, not MonoGame types).
- Optional approach point and interaction range for walk-then-act.
- Look/use cursor or interaction hints (optional).
- Visibility condition and enabled condition.
- Optional priority/order for overlapping hotspots.
- Optional default rule set.

`SceneEventDefinition` describes enter/exit behaviour:

```csharp
public sealed record SceneEventDefinition(
    SceneEventId Id,
    SceneEventKind Kind,                  // Enter | Exit
    IReadOnlyList<IQuestCondition> Conditions,
    IReadOnlyList<IQuestEffect> Effects,
    SequenceId? Sequence = null);
```

Scene events run through the same condition/effect pipeline as rules. They run in declaration order; all matching events run unless one ends the game or starts another transition. This is how the game expresses `scene.street.enter` (toilet gate) and `scene.grandfather.yard.enter` (win trigger) without inventing a hotspot. Scene enter/exit is intentionally not overloaded onto `RuleMatch`; it is a first-class scene event.

`SceneConnectionDefinition` describes a directed link to another scene: target scene, target spawn, trigger (door, map edge, travel node, hotspot or scripted), conditions and optional transition effects. A player-triggered connection is what the legacy game calls an exit.

### Scene graph and navigation

A scene is the generic unit of navigable world content. It may be a single room, a floor, an outdoor map, a region of an open world, a vehicle interior, or a cutscene location. The engine never assumes one screen, a fixed camera, or a size limit.

The definition describes each scene as a node and each connection as a directed edge:

```csharp
public sealed record SceneDefinition(
    SceneId Id,
    TextKey Name,
    SceneExtent Extent,
    IReadOnlyList<SpawnPointDefinition> SpawnPoints,
    IReadOnlyList<HotspotDefinition> Hotspots,
    IReadOnlyList<WalkAreaDefinition> WalkAreas,
    IReadOnlyList<SceneConnectionDefinition> Connections,
    IReadOnlyList<SceneEventDefinition> Events,
    SceneLoadHint LoadHint = SceneLoadHint.WholeScene);

public sealed record SpawnPointDefinition(
    SpawnId Id,
    ScenePoint Position,
    Facing Facing = Facing.Down,
    IReadOnlyList<IQuestCondition>? Conditions = null);

public sealed record SceneConnectionDefinition(
    SceneConnectionId Id,
    SceneId From,
    SceneId To,
    SpawnId TargetSpawn,
    SceneConnectionTrigger Trigger,
    SceneTransitionStyle Style = SceneTransitionStyle.WalkThrough,
    IReadOnlyList<IQuestCondition>? Conditions = null,
    IReadOnlyList<IQuestEffect>? Effects = null,
    bool IsBidirectional = false,
    SceneConnectionId? Reverse = null);
```

`SceneExtent` is content-defined coordinate bounds and does not imply a single screen. A room scene is small; an open-world map scene can be very large.

`SceneConnectionTrigger` covers the ways navigation can start:

- `Portal(shape)` — a door, gate, cave mouth, stair, or map transition zone.
- `MapEdge(edge)` — walking off the loaded map boundary into the next region.
- `TravelNode(point, kind)` — bus stop, boat, elevator, teleport pad, world-map marker.
- `Hotspot(HotspotId)` — a clickable door/exit that uses the normal interaction pipeline.
- `Scripted` — no player trigger; navigation is caused by a dialogue, sequence, chapter transition or game service.

`SceneTransitionStyle` is presentation metadata, not engine behaviour: `WalkThrough`, `Fade`, `LoadingScreen`, `Travel`, `Cutscene`, `Instant`. The host decides whether to fade, show a loading screen, play a vehicle animation, or stream the next region.

A connection with a `Hotspot` or `Portal` trigger gets an implicit default interaction rule for untooled interactions; tool requests never trigger it by accident. A tool-gated exit adds a more specific rule that calls `NavigateScene(connectionId)`; first-match ordering makes the tool rule win. The connection remains the only owner of target scene and spawn.

`SceneLoadHint` is also a hint: `WholeScene`, `StreamRegions`, `PreloadAdjacent`. The engine does not own assets. The host/game content adapter implements activation/streaming and reports when a scene is ready.

A large scene can declare `SceneRegionDefinition` partitions (navigation cells, map chunks, sub-areas) for streaming and for scoping local hotspots/actors. Regions are content metadata; the engine still treats the scene as one navigation node, so walking inside a region never triggers a scene change. A transition between regions is a host streaming concern; a transition between scenes uses the scene graph.

#### Navigation runtime

`SceneNavigationService` owns the navigation rules; current scene and spawn live in `QuestState`.

```csharp
public interface ISceneNavigationService
{
    SceneId CurrentScene { get; }
    SpawnId CurrentSpawn { get; }

    IReadOnlyList<SceneConnectionId> AvailableConnections { get; }
    bool CanNavigate(SceneConnectionId connection);

    InteractionOutcome Navigate(SceneConnectionId connection);
    InteractionOutcome NavigateTo(
        SceneId scene,
        SpawnId spawn,
        SceneTransitionStyle style = SceneTransitionStyle.Fade,
        SceneNavigationCause cause = SceneNavigationCause.Scripted);

    InteractionOutcome EnterScene(
        SceneId scene,
        SpawnId spawn,
        SceneNavigationCause cause);
}
```

Runtime rules:

- `AvailableConnections` returns connections whose conditions pass; the UI can show locked doors and map exits without duplicating rule logic.
- `Navigate` evaluates the connection conditions, runs exit events/departure effects, updates current scene/spawn, emits `SceneChanged`, then runs enter events/arrival effects (including chapter transitions). If validation fails, nothing changes.
- `NavigateTo` is for scripted travel (bus, boat, elevator, dream sequence, chapter transition) and does not require a scene connection.
- `SceneNavigationCause` is `PlayerExit`, `Scripted`, `Dialogue`, `ChapterTransition`, `Respawn`, `Restart`, `Debug`. It lets the host choose loading behaviour and lets tests assert why a transition happened.
- A transition is atomic from the state perspective: either the new scene state and spawn are committed, or the old state remains.
- `SceneChanged` carries `FromScene`, `ToScene`, `Spawn`, `Style`, `Cause`. The host/presentation handles loading, fades and scene/map activation.
- `GoBack()` and a navigation history stack are optional helpers for menus/world maps; they must not be used to silently undo story transitions.

Use a `SceneConnectionDefinition` for a persistent exit, portal, map edge or travel point. Use the `ChangeScene` effect inside a rule or sequence for a one-off transition caused by an interaction or cutscene (for example, a teleport item or a chapter-ending script). Both go through the same navigation service; a connection is discoverable by `SceneGraph` and `AvailableConnections`, while a scripted change is not.

#### Scene-scoped state

`QuestState` keeps `CurrentScene`/`CurrentSpawn`, `VisitedScenes`, and a `SceneRuntimeState` entry per scene for state that belongs to the place rather than the whole game:

- actor positions/visibility/temporary movement,
- scene-local props and hotspots whose state is not a global flag,
- optional visit count/last arrival.

Global flags, variables, inventory and chapter progress remain global. When a scene is re-entered, content decides whether to restore its runtime state or reset it. This allows a large map with persistent NPCs while a small room can simply reset.

#### Scene graph validation

`SceneGraph` is built from `SceneDefinition.Connections` and validated:

- every `To` scene and `TargetSpawn` exists,
- every connection id is unique and every reverse connection is consistent,
- each chapter start scene is reachable from the previous chapter's exit,
- every scene is reachable from at least one chapter start unless explicitly marked as unused,
- every scene connection is reachable under some state (no permanent condition deadlock),
- one-way connections are explicit and do not create unintentional soft locks,
- cycles are allowed (open worlds and hub maps need them), but any cycle must have an exit or a chapter-terminating path.

`SceneGraph` also answers neighbour/reachable queries for world maps, journal/objectives and tests. A minimal API is `Neighbours(SceneId)`, `ReachableFrom(SceneId, QuestState)` and `FindRoute(from, to, QuestState)`. It is not actor pathfinding inside a scene; that belongs to `MovementService`.

### Items

`ItemDefinition` contains:

- `ItemId`, name key, description key, icon/asset key.
- Stackable/count behaviour (Vovachka needs one of each, but the engine supports counts).
- Default look/use text keys.
- Optional tags for game queries.

Item combinations are `Tool` + `InventoryItem` rules, not `ItemDefinition` data. There is one combination mechanism, not two.

Item state must not be represented by "which icon is visible". An item is owned if it is in `InventoryState`; a world item is a hotspot/prop whose visibility condition is based on inventory or a flag.

### Actors

`ActorDefinition` contains:

- `ActorId`, name key, interaction point and optional interaction range.
- `ActorScope`: `Scene`, `Chapter` or `Global`.
- Default scene/spawn/position and visibility condition.
- Optional movement capabilities and animation cue ids.

`ActorState` records the actor's current scene, position, facing, visibility and optional movement target. A chapter/global actor (the dog, the policeman) can be placed in different scenes by a chapter/global sequence; rules can target it without a scene filter. A scene-scoped actor exists only in its scene.

This is how one `actor.dog` rule set covers both `scene.village` and `scene.bekish.yard`, and how the policeman follows the player across Act II scenes without duplicating rules per scene.

### Verbs

`VerbDefinition` contains:

- `VerbId`, display name key, cursor/asset key.
- Whether the verb accepts a scene position (walk), a target (look/use) or both.
- Default rule behaviour and ordering.

The engine ships no hard-coded `look`/`use`/`walk` ids beyond optional well-known constants; a game declares its verbs. Vovachka will declare `walk`, `use` and `look`, plus item-as-tool, matching the original four input modes.

## 5. Interaction model

### Request

An interaction request names the tool, the verb and the target:

```csharp
public sealed record InteractionRequest(
    VerbId? Verb,
    ItemId? Tool,
    InteractionTarget Target,
    ScenePoint? Position = null,
    InteractionApproach Approach = InteractionApproach.Auto);

public enum InteractionApproach
{
    Auto,
    Immediate,
    WalkThenApply,
    WalkOnly
}

public abstract record InteractionTarget
{
    public sealed record Hotspot(HotspotId Id) : InteractionTarget;
    public sealed record Scene(ScenePoint Point) : InteractionTarget;
    public sealed record Actor(ActorId Id) : InteractionTarget;
    public sealed record InventoryItem(ItemId Id) : InteractionTarget;
}
```

- `Verb = walk` with a scene position means "walk there".
- `Verb = look/use` with a hotspot means the normal verb click.
- `Tool = item` with a hotspot/actor means item use in the world.
- `Tool = item` with `InventoryItem` means item combination.

`InteractionApproach.Auto` chooses walk-then-apply for use/tool interactions on scene or actor targets and immediate for look and inventory/dialogue targets; content can override per request or rule. `WalkOnly` is for pure movement, `Immediate` for actions such as a bag pickup or a look response. An explicit request approach overrides the rule; `Auto` defers to the rule.

### Rule

```csharp
public sealed record QuestRule(
    RuleId Id,
    RuleMatch Match,
    IReadOnlyList<IQuestCondition> Conditions,
    IReadOnlyList<IQuestEffect> Effects,
    int Priority = 0,
    InteractionApproach Approach = InteractionApproach.Auto);

public sealed record RuleMatch(
    SceneId? Scene = null,
    HotspotId? Hotspot = null,
    ActorId? Actor = null,
    ItemId? InventoryItem = null,
    VerbId? Verb = null,
    ItemId? Tool = null,
    bool IncludeDescendants = false);
```

Rules can target a specific hotspot, an actor, an inventory item, or an entire scene (a "default scene rule"). The resolver picks the most specific applicable rule:

1. Exact hotspot/actor/inventory item + exact tool.
2. Exact hotspot/actor/inventory item + exact verb.
3. Exact hotspot/actor/inventory item default.
4. Scene + exact tool.
5. Scene + exact verb.
6. Scene default.
7. World default (fallback "nothing happens" response).

Rules are **first-match-wins**. Ordering key: specificity, then `Priority`, then declaration order. A rule with an exact verb and no tool matches only hand-verb requests, not requests that carry a tool. Conditions are not analysed for mutual exclusivity; paired rules such as "wardrobe open" and "wardrobe closed" are allowed and the first true rule wins. Provide fallback rules for each target/verb. Validation checks duplicate ids, missing targets/fallbacks and broken references, not logical exclusivity.

### Resolution pipeline

```text
Resolve(request):
  1. Validate ids, target visibility/enabled state and input lock.
  2. Find the first applicable rule by the ordering key above.
  3. If the rule/request approach is WalkThenApply and the hero is out of range:
       enqueue a pending interaction (MoveActor -> apply effects)
       set InputLocked / IsBusy
       return Started/Busy outcome
  4. Otherwise apply effects now.
  5. Effects may start sequences/dialogues; emit the outcome/events.
```

For `WalkThenApply`, state changes happen on arrival, not when the click is accepted. This is the engine equivalent of the legacy "walk, then TimerN does the action" pattern. `Interact` rejects new input while `InputLocked`; the presentation can still show the current walk/animation.

A pure `walk` request with a scene position is handled by `MovementService` directly: the hero walks to the point, input is locked, and arrival clears the lock. It does not need a rule unless the content wants a custom response.

### Conditions

Composable conditions:

- `FlagSet(FlagId)`, `FlagClear(FlagId)`.
- `VariableEquals/AtLeast/AtMost(VariableId, int)` and item-scoped `ItemVariableEquals/AtLeast/AtMost(ItemId, VariableId, int)`.
- `HasItem(ItemId, minCount)`.
- `SceneIs(SceneId)`, `ChapterIs(ChapterId)`, `Visited(SceneId/HotspotId)`.
- `AllOf`, `AnyOf`, `Not`.
- Game-defined conditions via an extension interface (see section 12).

Conditions are content. A game can build them in code or deserialize them from JSON. The engine provides the common set; game-specific predicates are named and live in `Vovachka.Game`.

### Effects

Composable effects:

- State: `SetFlag`, `ClearFlag`, `SetVariable`, `AddVariable`, `AddScore`.
- Inventory: `GiveItem`, `RemoveItem`, `SetItemCount`, `TransformItem`, `SetItemVariable`, `AddItemVariable`.
- World: `ShowHotspot`, `HideHotspot`, `EnableHotspot`, `DisableHotspot`, `SetActorVisible`, `MoveActor`, `PlaceActor(ActorId, SceneId, ScenePoint)`.
- Presentation: `ShowMessage(TextKey, speakerKey?, arguments?)`, `PlaySound(AudioCueId, loop)`, `PlayMusic(AudioCueId)`, `StopMusic`, `PlayAnimation(AnimationCueId)`, `ShakeScreen`.
- Control: `Conditional(condition, thenEffects, elseEffects)`.
- Flow: `NavigateScene(SceneConnectionId)`, `ChangeScene(SceneId, SpawnId)`, `StartDialogue(DialogueId)`, `StartSequence(SequenceId)`, `StartChapter(ChapterId)`, `EndChapter`, `EndGame(EndingId)`, `RestartChapter`.
- Rules: `RunRule` / `RunRules` for composition.

Effects are applied in order. `Conditional` covers the "if X then EndGame" cases without a new rule; `NavigateScene` uses the canonical connection topology, while `ChangeScene` is for scripted travel without a connection. `GiveItem` is idempotent for non-stackable items; `TransformItem` handles item variants without encoding item names in the engine. `ShowMessage` accepts optional `VariableReference` arguments resolved when the effect runs; the emitted `ShowMessageEvent` captures their numeric values, and presentation formats the localized template with those values.

## 6. State model

```csharp
public sealed class QuestState
{
    public string WorldId { get; init; }
    public int WorldVersion { get; init; }
    public ChapterId Chapter { get; set; }
    public SceneId CurrentScene { get; set; }
    public SpawnId CurrentSpawn { get; set; }
    public ActorId Hero { get; init; }
    public ActorState HeroState => Actors[Hero];
    public HashSet<FlagId> Flags { get; }
    public Dictionary<VariableId, int> Variables { get; }
    public InventoryState Inventory { get; }
    public Dictionary<ActorId, ActorState> Actors { get; }
    public Dictionary<SceneId, SceneRuntimeState> Scenes { get; }
    public Dictionary<SequenceId, ActiveSequenceState> ActiveSequences { get; }
    public ChapterCheckpoint? ChapterStart { get; set; }
    public HashSet<SceneId> VisitedScenes { get; }
    public HashSet<HotspotId> VisitedHotspots { get; }
    public int Score { get; set; }
    public JournalState Journal { get; }
}
```

`ActorState` holds the current scene, position, facing, visibility and optional movement target. The current scene is part of state; there is no form-based "current form" global. The hero is `Actors[Hero]`, not a special-case field.

`SceneRuntimeState` holds per-scene actor placements, local prop/hotspot state and optional visit metadata. It is serialisable; global story state stays in flags and variables.

`ActiveSequenceState` records sequence id, step index, scope and origin scene. `ChapterCheckpoint` is a compact snapshot of mutable state captured after chapter entry effects; `RestartChapter` restores it. Both are serialised so mid-sequence saves and chapter restarts work.

`QuestState` must not contain control references, timers, delegates or platform objects. It is the object that save/load serialises.

### Inventory state

```csharp
public sealed class InventoryState
{
    Dictionary<ItemId, int> _items;
    Dictionary<ItemId, Dictionary<VariableId, int>> _itemVariables;
    public int Count(ItemId id);
    public bool Contains(ItemId id);
    public void Add(ItemId id, int count = 1);
    public bool Remove(ItemId id, int count = 1);
    public int GetVariable(ItemId id, VariableId variable);
    public void SetVariable(ItemId id, VariableId variable, int value);
    public void AddVariable(ItemId id, VariableId variable, int delta);
}
```

Item-scoped variables belong to the owned item instance (for example, a wallet owns its money) and are removed when the item leaves the inventory. Global story variables remain in `QuestState.Variables`.

Item transformations (sausage variants) should normally be modelled as distinct `ItemId`s plus `TransformItem`, not as hidden booleans. This makes the state explicit and the inventory UI can show the correct name.

## 7. Movement and time

The engine owns scene-space movement, not sprite animation:

- `ScenePoint`/`ScenePolygon` are simple engine value types in content-defined units, not screen pixels.
- `WalkAreaDefinition` describes allowed polygons and optionally blocked zones.
- `MovementService.MoveActorTo(actor, point)` computes a path (initially a straight line clipped to walkable areas; later a polygon pathfinder).
- `QuestSession.Update(TimeSpan delta)` advances movement by `SpeedUnitsPerSecond`.
- Arrival raises `ActorArrived` and completes the current interaction sequence step.
- `Facing` is a discrete direction; the presentation chooses walk frames from it.
- Gameplay speed is a host-side multiplier on `delta`; the engine remains deterministic and does not store the old speed slider.

The old per-scene `VovX`, `VovY`, `Timer2`, `Timer3`, `cnum` loops become one movement service plus presentation animation. The old "walk then TimerN does the action" pattern becomes a sequence:

```csharp
new Sequence()
    .MoveActor(hero, target)
    .WaitUntilArrived()
    .GiveItem("item.hammer")
    .PlaySound("sfx.pickup")
    .ShowMessage("hall.hammer.taken");
```

### Sequences and cutscenes

`SequenceDefinition` is an ordered list of steps:

- `MoveActor`, `PlaceActor`, `Wait(TimeSpan)`, `WaitUntilArrived`.
- `ShowMessage`, `PlaySound`, `PlayMusic`.
- `ApplyEffects`, `RunDialogue`.
- `NavigateScene`, `ChangeScene`, `StartChapter`, `EndChapter`, `EndGame`, `RestartChapter`.
- `SetActorVisible`, `PlayAnimation`.

Every sequence has a `SequenceScope`: `Scene`, `Chapter` or `Global`. A scene change cancels scene-bound sequences only; chapter/global sequences (policeman alarm, dog chase) survive and may place their actor in the new scene. Active sequences are recorded in `QuestState` with id/step so a mid-sequence save can resume.

Sequences are advanced by `Update(delta)`. They are deterministic and testable with a fake clock. This replaces the alarm/policeman, dog, bus and smoke timer chains with named content.

`QuestSession.Pause(PauseReason)` stops movement and sequence advancement (but keeps the current state) until `Resume`. Inventory, dialogue and menus use this instead of the legacy `time1..9` timer freeze. `PauseReason` values (`Inventory`, `Dialogue`, `Menu`, `Cutscene`) can stack; `Resume` removes one reason.

## 8. Dialogue

The old game has no branching conversation system, but it has modal shops, a bus destination choice and a readable letter. The engine provides a small dialogue model:

```text
DialogueDefinition
└── Nodes
    ├── Say(speaker, textKey, next, continueText?)
    ├── Choice(options[textKey, condition, effects, next])
    ├── Condition(condition, thenNode, elseNode)
    ├── Effects(effects, next)
    └── End
```

`DialogueRunner` advances one node at a time and emits `ShowMessage`/`ShowChoices` outcomes. A `Say` node may carry an optional continue-button label (used by the single-click `Dedlist` letter close). Presentation calls `Choose(optionId)` and `Continue()`. Shops are dialogues whose options use `ItemVariableAtLeast(item.wallet, variable.wallet.money, price)` and `HasItem` conditions with `GiveItem`/`AddItemVariable(item.wallet, variable.wallet.money, -price)` effects. This turns `Krama`, `Aptek`, `Pryp` and `Dedlist` into content rather than forms.

## 9. Chapters and endings

- A chapter has a start scene, entry effects and a completion condition.
- `EndChapter`/`StartChapter` are effects, not graph edges. A chapter gate is a scene connection (or scripted `NavigateTo`) whose arrival effects start the next chapter. The scene graph validator counts the connection, not the chapter effect.
- `StartChapter` captures a `ChapterCheckpoint` after entry effects; `RestartChapter` restores it and cancels active sequences. This is the legacy Act III reload model and avoids trying to infer chapter-scoped fields.
- Endings are effects: `EndGame(EndingId)`. The outcome includes the ending id and an optional message/sequence. A dog catch is the game-level `ending.dog-catch` failure ending.
- The engine exposes `QuestStatus` (`Running`, `Ended`, `Restarting`) to the host.

Vovachka's three acts map to three chapters. The bus destination, dog kill and toilet gate are game rules/conditions, not engine concepts.

## 10. State Snapshot and Restore

`SaveGame` is a versioned snapshot of engine state:

```json
{
  "formatVersion": 1,
  "worldId": "vovachka",
  "worldVersion": 1,
  "savedAtUtc": "2026-12-06T12:00:00Z",
  "chapter": "act1",
  "scene": "scene.home.hall",
  "spawn": "spawn.default",
  "hero": { "actor": "actor.hero", "scene": "scene.home.hall", "x": 480, "y": 430, "facing": "right" },
  "flags": ["flag.hall.wardrobe.open", "flag.toilet.done"],
  "variables": { "variable.hammer.hits": 0 },
  "inventory": [
    { "id": "item.letter", "count": 1 },
    { "id": "item.wallet", "count": 1, "variables": { "variable.wallet.money": 150 } }
  ],
  "actors": { "actor.policeman": { "scene": "scene.street", "visible": false, "x": 0, "y": 0 } },
  "sceneRuntime": { "scene.home.hall": { "hotspots": { "hotspot.hall.wardrobe": { "enabled": true } } } },
  "activeSequences": [{ "id": "sequence.policeman-arrives", "step": 3, "scope": "Chapter" }],
  "chapterCheckpoint": { "chapter": "act1", "scene": "scene.home.hall", "spawn": "spawn.default" },
  "journal": [],
  "visitedScenes": ["scene.home.hall"],
  "score": 0
}
```

Rules:

- The engine owns the serialisable `SaveGame` snapshot, its version fields and validation, and `QuestSession.CreateSave()`/`Restore(SaveGame)`. It defines no storage or slot contracts and performs no I/O.
- `ISaveStore`, `SaveSlotInfo`, slot metadata and save/load orchestration live in the game layer (`Vovachka.Game`); the host implements the store (file system, cloud, in-memory tests) and chooses the serializer, and presentation provides the save/load screens.
- The engine never uses the Windows registry.
- Slot metadata (display name, timestamp, chapter title) is derived by the game layer from the snapshot plus game content.
- The snapshot includes hero and actor state, scene runtime/hotspot state, journal, active sequence id/step and the chapter checkpoint. Saving during a sequence is supported because sequences are deterministic and resumable.
- `chapterCheckpoint` is abbreviated in the example; it contains the mutable state needed to restore the chapter start (flags, variables, inventory, actor placements, scene state, score and journal).
- Loading validates `worldId`, `worldVersion` and `formatVersion`; unsupported versions fail with a typed error, not a crash.
- The old registry keys are not a compatibility target; a one-time importer can be written later if desired.

## 11. Presentation contract

The engine does not reference presentation, but it exposes a narrow contract.

### Session API

```csharp
public sealed class QuestSession
{
    public QuestState State { get; }
    public QuestStatus Status { get; }
    public bool IsBusy { get; }
    public bool InputLocked { get; }
    public bool IsPaused { get; }

    public InteractionOutcome Interact(InteractionRequest request);
    public InteractionOutcome WalkTo(ScenePoint point);
    public InteractionOutcome ChooseDialogueOption(string optionId);
    public InteractionOutcome ContinueDialogue();
    public InteractionOutcome EnterScene(SceneId scene, SpawnId spawn);
    public InteractionOutcome Pause(PauseReason reason);
    public InteractionOutcome Resume(PauseReason reason);
    public IReadOnlyList<QuestEvent> Update(TimeSpan delta);

    public SaveGame CreateSave();
    public void Restore(SaveGame save);
}
```

`Update` advances movement and sequences and returns any events produced by timed steps. While paused, it does not advance movement or sequences. The host calls it once per frame; tests call it with a fixed delta.

### Presentation port

```csharp
public interface IQuestPresenter
{
    void Present(InteractionOutcome outcome);
    void Present(QuestEvent evt);
}

public sealed record InteractionOutcome(
    IReadOnlyList<QuestEvent> Events,
    QuestStatus Status,
    bool InputLocked,
    SequenceId? PendingSequence);
```

Typical events:

- `ShowMessage(TextKey text, TextKey? speaker, IReadOnlyList<int>? arguments)`
- `PlaySound(AudioCueId cue, bool loop)`
- `PlayMusic(AudioCueId cue)`
- `SceneChanged(from, to, spawn, style, cause)`
- `StartDialogue(DialogueId dialogue)`
- `ShowChoices(IReadOnlyList<ChoiceOption> options)`
- `MoveActor(ActorId actor, ScenePoint target)`
- `PlaceActor(ActorId actor, SceneId scene, ScenePoint point)`
- `SetActorVisible(ActorId actor, bool visible)`
- `EndGame(EndingId ending)`
- `SnapshotChanged()`

The presentation layer translates a Gum click into `InteractionRequest`, sends it to `QuestSession`, and presents the returned events. It never mutates `QuestState`.

## 12. Extension points

The engine should be complete enough for Vovachka, but not closed to other games.

- **Game-defined conditions/effects**: `IQuestCondition` and `IQuestEffect` can be implemented in the game layer and registered with the resolver. They receive a read-only context and return semantic events.
- **Custom movement**: `IPathFinder`/`IMovementService` can be replaced.
- **Custom text resolution**: the engine emits `TextKey`; resolution happens outside.
- **Custom content source**: the engine accepts a built `QuestDefinition`; format and loading are the game's concern.
- **Custom save serialization**: the engine provides the DTO; the game layer or host chooses the serializer.

Avoid extension points that leak platform types. A condition must not receive a Gum widget or a MonoGame `Rectangle`.

## 13. Suggested project layout

```text
src/Sanet.Quest/
├── Sanet.Quest.csproj
├── Core/
│   ├── Identifiers.cs
│   ├── ScenePoint.cs
│   ├── TextKey.cs
│   └── AudioCueId.cs
├── Definitions/
│   ├── QuestDefinition.cs
│   ├── ChapterDefinition.cs
│   ├── SceneDefinition.cs
│   ├── SceneRegionDefinition.cs
│   ├── SceneConnectionDefinition.cs
│   ├── SceneEventDefinition.cs
│   ├── SpawnPointDefinition.cs
│   ├── SceneGraph.cs
│   ├── HotspotDefinition.cs
│   ├── ItemDefinition.cs
│   ├── VerbDefinition.cs
│   ├── ActorDefinition.cs
│   ├── DialogueDefinition.cs
│   └── SequenceDefinition.cs
├── Rules/
│   ├── QuestRule.cs
│   ├── Conditions/
│   ├── Effects/
│   └── InteractionResolver.cs
├── State/
│   ├── QuestState.cs
│   ├── InventoryState.cs
│   ├── ActorState.cs
│   ├── SceneRuntimeState.cs
│   ├── ActiveSequenceState.cs
│   ├── ChapterCheckpoint.cs
│   └── JournalState.cs
├── Runtime/
│   ├── QuestSession.cs
│   ├── MovementService.cs
│   ├── SceneNavigationService.cs
│   ├── DialogueRunner.cs
│   ├── SequenceRunner.cs
│   └── QuestClock.cs
├── Persistence/
│   └── SaveGame.cs
└── Validation/
    └── QuestDefinitionValidator.cs
```

No folder in this project may reference `Vovachka.*`, `MonoGame.*`, `Gum.*`, `Avalonia.*`, `Sanet.MVVM.*`, or a platform storage/audio API.

## 14. Testing strategy

- **Resolver tests**: specificity, conditions, first-match order, fallback rules, walk-then-act, input lock.
- **State tests**: flags, variables, inventory counts, item transformation, chapter transitions, chapter checkpoint/restart.
- **Movement tests**: path, arrival, interruption, blocked polygons.
- **Pause tests**: inventory/dialogue pause stops `Update`; resume restores exact movement/sequence position.
- **Scene navigation tests**: available/locked connections, atomic transitions, spawn placement, cause/style metadata, chapter reachability, one-way links, cycles with exits.
- **Scene event tests**: enter/exit conditions, effects and sequence order.
- **Scene graph validation tests**: missing target scene/spawn, duplicate connection id, inconsistent reverse link, unreachable scene, permanent condition deadlock.
- **Sequence tests**: deterministic advancement with a fake clock, event order, scene-bound cancellation, chapter/global survival across scene changes.
- **Busy tests**: `Interact` rejects input while `InputLocked`; the pending interaction applies effects only on arrival.
- **Save snapshot tests** (engine): round-trip equality, version rejection, mid-sequence id/step restore, active hazard restore.
- **Dialogue tests**: choice conditions, effects, end nodes, shop affordability.
- **Save store tests** (game/host): `ISaveStore` contract, slot metadata/title derivation, game-level save orchestration.
- **Content tests** (in `Vovachka.Game`): every scene reachable, every item obtainable, every rule references known ids, every text key exists, every ending reachable.
- **Architecture tests**: engine references only the base class library (plus explicitly approved leaf packages).

The engine is considered healthy when a full Vovachka walkthrough can run headless, producing only text keys and events, with no renderer or host.
