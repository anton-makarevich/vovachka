# Engine / Game Responsibility Split

This document is the decision record for what belongs in `Sanet.Quest` (L1) and what belongs in `Vovachka.Game` (L2). It also defines the boundary with presentation, UI and hosts.

The short rule:

> `Sanet.Quest` knows **how adventure games work**. `Vovachka.Game` knows **what happens in Vovachka**. Everything outside those two knows **how to show and operate it**.

## 1. Dependency context

```text
Hosts -> UI -> Presentation -> Vovachka.Game -> Sanet.Quest
```

- `Sanet.Quest` references no Vovachka project and no platform/UI framework.
- `Vovachka.Game` references `Sanet.Quest` and approved leaf projects (localization, etc); it does not reference UI, Gum, MonoGame, Avalonia or MVVM.
- `Vovachka.Presentation` calls the game facade/session and turns engine outcomes into view-model state; screen navigation uses `INavigationService` (`Sanet.MVVM.Core`).
- `Vovachka.UI` binds Gum screens (`BaseView<TViewModel>` from `Sanet.MVVM.Views.Gum` with explicit lifecycle) to view models; game overlays remain state-bound components.
- Hosts implement platform ports (save store, audio, input, content location) and Gum navigation hosting (`IGumNavigationHost` + `GumNavigationService` from `Sanet.MVVM.Navigation.Gum`), and compose the graph.

## 2. Decision matrix

| Legacy concern | `Sanet.Quest` | `Vovachka.Game` | Presentation / UI / Host |
| --- | --- | --- | --- |
| Scene definition | Scene, hotspot, walk-area, scene-connection/navigation model | The 13 actual scenes (legacy rooms), shapes, display keys and connections | Draw background, hit-test clicks, animate |
| Scene navigation | Scene graph, connection conditions, atomic transition and spawn placement | Which scenes connect, target spawns, transition conditions/styles and chapter gates | Fade/loading screen, scene or map activation |
| Hotspot click | Target resolution and rule lookup | Which hotspot, which verb, which effects | Translate Gum click to request |
| Verbs | Verb definition and request pipeline | Declares walk/use/look/item and their text keys | Toolbar rendering and cursor feedback |
| Interaction rules | `QuestRule`, conditions, effects, specificity | Every Vovachka rule and fallback line | Show resulting messages/events |
| "Wardrobe is open" | Generic flag/variable state | Flag name and rules that set/clear it | Nothing; UI may reflect state if needed |
| "Bag acquired" | Generic flag state | `flag.bag.acquired` and the acquisition rule | Inventory/container UI |
| Item combination | Combination contract and item transformation | Sausage/pills/vitamins/aspirin recipes | Inventory UI and cursor |
| Item on world | `Tool` in interaction request | Which item works on which hotspot | Item cursor and click target |
| Walking | Movement service, walkable areas, arrival | Scene walk areas and target points | Walk animation, sprite movement |
| Walk animation frames | Movement state/facing only | Optional animation cue ids | Frame playback and timing |
| "Walk then pick up" | Sequence step and arrival event | Concrete sequence for each pickup | Play animation/sound while sequence runs |
| Cutscene timers | Deterministic `Update(delta)` sequences | Alarm, policeman, dog, bus, smoke sequences | Present animation and audio |
| NPC chase | Actor movement/path primitives | Policeman/dog behaviour and catch condition | Render actor and effects |
| Messages | `ShowMessage(TextKey)` outcome | Text keys and authoring | Resolve localization, display, advance |
| Dialogue/shop | Dialogue graph and runner | Shop stock, prices, conditions, bus choices, letter | Dialogue UI |
| Text/localization | Text key type only | Keys and default meanings | `Vovachka.Localization` resolution |
| Audio | Audio cue outcome | Cue ids and when to play | Load/play WAV/MIDI/OGG |
| Save data | Versioned `SaveGame` snapshot, validation, `CreateSave`/`Restore` | `ISaveStore`/`SaveSlotInfo` contracts, save/load facade, game-specific flags/items/chapter | File picker/slot UI, storage adapter, serializer |
| Save slots | Never | `SaveSlotInfo` contract and slot title from chapter/scene | Save/load screen |
| Chapters/acts | Chapter transition mechanics | Act I/II/III content and conditions | Splash screens |
| Endings | `EndGame(EndingId)` outcome and status | Ending ids, conditions, sequences | Ending screen / return to menu |
| Score/journal | Generic score/journal state | Whether to award score or journal entries | Display |
| Options (music/speed) | Not engine state | Not game rules unless they affect gameplay | Settings service owned by host/presentation |
| Windows registry | Never | Never | Replaced by game-level `ISaveStore` implemented by the host |
| DirectX 7 audio | Never | Never | Host audio adapter |
| Form load/unload | Never | Never | Scene loading/activation via presentation/host |
| Input devices | Never | Never | Host input adapter |
| Rendering | Never | Never | MonoGame/Gum/Avalonia |

## 3. The split in one sentence per legacy concept

- **Forms 1–13** become `Vovachka.Game` scene definitions; the engine provides the scene/hotspot/connection model.
- **`intro.klm`** becomes an `InteractionRequest` with `VerbId` or `Tool`; the engine resolves it.
- **`intro.fnam`** becomes `QuestState.CurrentScene`; the engine owns it.
- **`intro.cnum`** disappears; the presentation derives walk frames from movement/facing.
- **`VovX/VovY` and Timer2/Timer3** become engine movement and presentation animation; the game supplies walk areas and targets.
- **Timer4–Timer9 pickup/transition chains** become game sequences or rules with `WaitUntilArrived`/effects.
- **`If intro.klm = ...` nests** become game rules.
- **`MsgBox` strings** become game text keys; presentation displays them.
- **Image visibility state** becomes flags, inventory and hotspot visibility conditions.
- **`Sumk` item combination** becomes engine inventory/combination with game recipes.
- **`Krama`/`Aptek`/`Pryp`** become game dialogue graphs; engine provides the runner.
- **`Zaho`/`Zagr` registry code** becomes engine save snapshots plus a game-level `ISaveStore` implemented by the host.
- **`Zagr1/2/3` act splash/loading** becomes engine chapter transitions plus presentation splash screens.
- **`Opt.Unall*`** becomes explicit chapter/session lifecycle; no form unloading.
- **MIDI/WAV/DirectSound** becomes audio cue ids in game outcomes; host plays them.
- **Hardcoded Belarusian/Russian text** becomes localization keys.

## 4. Worked example: the hallway wardrobe

This example shows how one legacy handler is divided.

### Engine

- `SceneDefinition` supports hotspots with shapes, visibility conditions, enabled conditions and rules.
- `QuestRule` supports `VerbId`/`Tool`, conditions and effects.
- `SetFlag`, `EnableHotspot`, `ChangeScene`, `ShowMessage`, `PlaySound` exist.
- The engine does not know "wardrobe", "hall" or "close the wardrobe first".

### Vovachka.Game

```csharp
new HotspotDefinition(
    id: Hotspots.HallWardrobe,
    scene: Scenes.HomeHall,
    shape: Polygon(...),
    visibleWhen: Always,
    enabledWhen: Always);

rules.Add(new QuestRule(
    id: "hall.wardrobe.look",
    match: RuleMatch.ForHotspot(Hotspots.HallWardrobe, Verbs.Look),
    effects: [new ShowMessage(Text.HallWardrobeLook)]));

rules.Add(new QuestRule(
    id: "hall.wardrobe.open",
    match: RuleMatch.ForHotspot(Hotspots.HallWardrobe, Verbs.Use),
    conditions: [new FlagClear(Flags.HallWardrobeOpen)],
    effects:
    [
        new SetFlag(Flags.HallWardrobeOpen),
        new EnableHotspot(Hotspots.HallWardrobeInterior),
        new PlaySound(AudioCues.Door)
    ]));

rules.Add(new QuestRule(
    id: "hall.exit.bedroom.blocked",
    match: RuleMatch.ForHotspot(Hotspots.HallExitBedroom, Verbs.Walk),
    conditions: [new FlagSet(Flags.HallWardrobeOpen)],
    effects: [new ShowMessage(Text.CloseWardrobeFirst)]));
```

### Presentation / UI

- A click in the scene maps to `Hotspots.HallWardrobe` (hit-testing can be in presentation/content helper).
- The view model calls `session.Interact(new InteractionRequest(Verb: Verbs.Use, Target: Hotspot(...)))`.
- The result contains `ShowMessage` and `PlaySound` events; the view model adds transient entries to the side-rail event feed and asks the host to play the cue.
- The wardrobe visual is a scene prop whose visible state is driven by `Flags.HallWardrobeOpen`; it never decides the rule.

### Result

- The wardrobe rule is testable without Gum.
- The hallway exit rule is testable without a form.
- The text can be translated without touching the rule.
- A different game can reuse the same engine without inheriting "wardrobe" logic.

## 5. Interaction flow end to end

```text
Gum click
  -> presentation hit-test/selection
  -> QuestSession.Interact(InteractionRequest)
      -> resolver validates target/conditions
      -> movement/sequence if needed
      -> effects applied to QuestState
      -> InteractionOutcome events
  -> presentation consumes events
      -> messages, dialogue, sounds, animations, scene change
  -> UI updates from view models
```

Rules for this flow:

1. Presentation never sets flags or inventory directly.
2. Game rules never call UI or host APIs.
3. The engine never blocks on a message box or waits for a real timer.
4. A scene change is an engine effect plus a presentation transition; the host does not unload/reload arbitrary forms.
5. A cutscene is a sequence; the host can render it but cannot change its outcome.

## 6. State ownership

| State | Owner | Saved |
| --- | --- | --- |
| Current chapter | Engine (`QuestState`) | Yes |
| Current scene/spawn | Engine | Yes |
| Hero position/facing | Engine | Yes |
| Actor positions/visibility | Engine | Yes for chapter/global; scene runtime for scene-bound |
| Scene runtime/hotspot state | Engine | Yes |
| Flags/variables | Engine | Yes |
| Inventory and item variants | Engine | Yes |
| Visited scenes/hotspots | Engine | Optional/yes |
| Score/journal | Engine | Yes |
| Active sequence/dialogue state | Engine | Yes (id/step/scope) |
| Chapter-start checkpoint | Engine | Yes |
| Active verb/cursor | Presentation | No |
| Message history/scroll position | Presentation | No |
| Music/sound volume | Host/settings | Separate settings |
| Gameplay speed multiplier | Host (multiplies `delta`) | No |
| Window size/theme/input bindings | Host | Separate settings |
| Save slot display metadata | Game derives from snapshot | In snapshot |

Mid-sequence saves are supported from the start: sequences are deterministic, so the snapshot stores sequence id, step and scope. The old game's save is effectively scene-based, but the policeman and dog hazards make "save only when idle" unacceptable. Pause is runtime state, not save state.

## 7. Content and localization split

- `Sanet.Quest` emits `TextKey` values.
- `Vovachka.Game` declares keys and uses them in rules/dialogues.
- `Vovachka.Localization` stores the actual `.resx` resources.
- `Vovachka.Presentation` resolves keys through `ILocalizationService` and re-resolves on `LanguageChanged`.
- `Vovachka.UI` renders the resolved text.

No layer below presentation should contain a user-facing literal. The engine must not reference `Sanet.Localization`. The game may reference the `Vovachka.Localization` leaf for key constants if needed, but it does not resolve UI text.

## 8. Audio split

- `Sanet.Quest` can emit `AudioCueId` and `PlaySound`/`PlayMusic`/`StopMusic` events.
- `Vovachka.Game` names cues (`sfx.door`, `sfx.glass`, `music.hall`) and decides when they play.
- The host owns an audio device and asset loading.
- The old global DirectSound buffers and `intro.PlayMidi` become a host audio service, optionally with a music state machine (menu/act/scene/death).
- Volume/mute are settings, not quest state.

## 9. Save/load split

- `Sanet.Quest` defines the serialisable `SaveGame` snapshot, version fields, validation and `CreateSave()`/`Restore(SaveGame)`. It defines no storage or slot contracts and performs no I/O.
- `Vovachka.Game` owns `ISaveStore`, `SaveSlotInfo`, slot metadata/titles, write recency and save identity, conditional deletion, load outcomes, save/load facade orchestration and game-level validation, and decides which flags/variables are game-relevant.
- The snapshot includes active sequence id/step and a chapter-start checkpoint, so saves during the policeman/dog hazards work.
- The host implements `ISaveStore` for the file system or platform storage and chooses the serializer.
- Presentation provides save/load screens and confirmation dialogs.
- Do not port `SaveSetting`/`GetSetting`, the registry, `slot1`/`slot2`/`slot3` string bags, or the label-swap bug.
- A one-time legacy importer is optional and belongs to the host/game tooling, not the engine.

## 10. Chapter/act split

- `Sanet.Quest` knows chapters as a generic concept: start scene, entry effects, completion/transition, ending, and a chapter-start checkpoint restored by `RestartChapter`.
- `Vovachka.Game` defines Act I/II/III, their start scenes, allowed scene sets and transition conditions. Chapter gates are arrival effects on scene connections, not extra graph edges.
- Presentation shows the act splash screens and chapter title.
- Hosts do not decide when Act II starts; they only render the transition.

Legacy act gates to map:

| Legacy gate | New owner |
| --- | --- |
| `Zagr1` -> forms 1–4 | Game chapter `act1`, presentation splash |
| Street door with key -> `Zagr2` | Game rule -> `EndChapter`/`StartChapter(act2)` |
| Bus with `Kuded = 1` -> `Zagr3` | Game rule/dialogue -> `StartChapter(act3)` |
| `Opt.Unall*` | Engine session end + presentation menu |
| Dog catch -> `Zagr3` | Game `EndGame(ending.dog-catch)` failure ending |

## 11. Scene navigation split

- **Engine**: `SceneDefinition`, `SceneConnectionDefinition`, `SpawnPointDefinition`, `SceneGraph`, `SceneNavigationService`, `NavigateScene`/`NavigateTo`, atomic transitions, connection conditions, departure/arrival effects, `SceneChanged` events and navigation causes/styles.
- **Vovachka.Game**: the real graph (doors, map edges, shop/pharmacy entrances, bus travel), target spawns, conditions (key, wardrobe, ticket, dog death), transition styles and chapter gates. Tool-gated exits are rules that call `NavigateScene(connectionId)`; they do not repeat target/spawn.
- **Presentation**: reacts to `SceneChanged` with fades, loading screens, vehicle animations or map transitions; it never decides whether a connection is available.
- **Host**: activates/deactivates scene visuals and assets, streams regions of a large scene, reports readiness. Streaming a region inside one open-world map is not a scene change.
- **Do not**: encode adjacency in the UI, unload arbitrary forms, use a scene change to hide a state mutation, or make presentation own the "door is locked" rule.

## 12. Anti-corruption rules

Add these to code review and architecture tests:

- `Sanet.Quest` production code must not contain Vovachka domain nouns such as `Vovachka`, `wardrobe`, `dog`, `policeman`, `Krama`, `Form1`, or legacy flag names.
- `Vovachka.Game` must not reference `MonoGame.*`, `Gum.*`, `Avalonia.*`, `Sanet.MVVM.*`, `Microsoft.Xna.*`, or platform UI/storage/audio types.
- Presentation must not write to `QuestState`, `InventoryState` or actor positions directly; it calls session commands.
- Hosts must not contain puzzle rules, scene transitions or save-schema logic.
- Content JSON must not contain executable code, platform paths or localized prose (only text keys and ids).
- A rule must not be reachable only through a UI control's visibility; visibility derives from state, never the reverse.

## 13. Migration plan

1. **Scaffold** `Sanet.Quest`, `Vovachka.Game` and their test projects. Add architecture tests for the allowed references.
2. **Engine core**: ids, definitions, state, conditions/effects, rules, resolver, inventory, movement, sequences, save DTO. Test with toy content.
3. **Content loader**: `Vovachka.Game` builds `vovachka` world from code/JSON. Add validators, `ISaveStore`/`SaveSlotInfo`, slot metadata and the save/load facade.
4. **Act I vertical slice**: `scene.home.hall`, `scene.home.bedroom`, `scene.home.living`, `scene.home.corridor`; bag, letter, hammer, key, wallet, toilet, wardrobe, suicide, street transition. Headless walkthrough + save/load.
5. **Act II**: street, shops, pharmacy, policeman/alarm, bus, wrong-destination ending. Test shop affordability and alarm sequence.
6. **Act III**: village, Bekish, grandfather; stick, dog variants, restart, win ending. Test each dog strategy.
7. **Presentation**: view models for scene/room, inventory, dialogue, side-rail event feed, save slots; Gum UI; MonoGame host. Keep logic in game/engine.
8. **Recovery**: import art/audio/text, replace placeholders, localize, add language switching.
9. **Optional**: Avalonia host, legacy save importer, content editor.

## 14. Definition of done for a legacy feature

A legacy feature is correctly split when:

- Its domain behaviour is covered by a headless engine/game test.
- Its text is a localization key with a default resource.
- Its state is in the snapshot or explicitly presentation-only.
- Its audio is a cue id played by the host.
- Its navigation is a declared scene connection or an intentional scripted transition, not UI logic.
- It has no `Form`, `Timer`, `MsgBox`, `SaveSetting`, or `intro.*` reference.
- It can run in a test with no renderer, no window and no registry.

## 15. Open decisions

These are intentionally left for implementation sessions:

- JSON-only rules vs C# builders vs both. Recommendation: both, with JSON for data-shaped rules.
- Scene granularity: a scene is a navigable content unit; use one scene per legacy room and per large map/region, with `SceneRegionDefinition` partitions inside huge scenes.
- Scene transitions: explicit connections plus `NavigateTo` for scripted travel; add async activation acknowledgement if streaming needs it.
- Pathfinding complexity: straight-line clipping first, polygon pathfinding later if needed.
- Whether to keep score/journal at all for Vovachka. Recommendation: keep the engine capability, do not require it in content.
- The wallet is an inventory item that owns its money as an item-scoped variable (`variable.wallet.money`); picking it up initialises 150 money on the wallet itself.
- Whether to preserve the aspirin price bug. Recommendation: fix to 48.
