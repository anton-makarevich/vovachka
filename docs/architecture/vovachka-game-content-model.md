# Vovachka Game Content Model

`Vovachka.Game` is the L2 layer. It owns all Vovachka-specific content: scenes (legacy rooms), hotspots, items, verbs, rules, dialogues, flags, chapters, endings, text keys and audio cue ids. It builds or loads a `Sanet.Quest` world definition and exposes a small game facade around a `QuestSession`.

It does not render, read input, play audio, show Gum screens, use MVVM, or touch platform storage. Those belong to presentation and hosts.

This document maps the legacy game to the new content model. For the legacy implementation details see [legacy-vb6-analysis.md](legacy-vb6-analysis.md); for the engine contract see [sanet-quest-engine-design.md](sanet-quest-engine-design.md); for boundary rules see [engine-game-responsibility-split.md](engine-game-responsibility-split.md).

## 1. Responsibilities

`Vovachka.Game` should provide:

- **Content**: `QuestDefinition` with 13 scenes (legacy rooms), items, actors, rules, dialogues, chapters and endings.
- **Identity constants**: stable scene/item/hotspot/flag/variable/audio/text ids used by content and tests.
- **Game rules**: puzzle logic expressed as `QuestRule` instances or content JSON; no imperative form-style handlers.
- **Custom conditions/effects**: only when a generic engine primitive is insufficient, and always named as Vovachka concepts.
- **Game facade**: a `VovachkaQuest` type that starts a new game, loads content, exposes the session and maps high-level actions (new game, continue, save) to engine calls.
- **Content validation/tests**: reachability, item obtainability, rule coverage, walkthrough tests.
- **Content recovery mapping**: which legacy asset becomes which scene/item/audio/text key.

It should not provide:

- Rendering, click hit-testing, cursor images, animation playback.
- Message boxes, text layout, localization resolution.
- Timer loops, Windows registry access, DirectX audio.
- View models, commands or navigation.

## 2. Game identity

| Concept | Value |
| --- | --- |
| World id | `vovachka` |
| World version | `1` initially |
| Chapters | `act1`, `act2`, `act3` |
| Endings | `ending.win`, `ending.suicide`, `ending.arrested`, `ending.wrong-village`, `ending.toilet-accident`, `ending.dog-restart` |

The old `intro.score` is always zero and unused; the rebuild may keep a score field for future use, but it is not a gameplay requirement. The old `zdar` hammer counter, `scau` toilet flag and `osumk` bag flag become named flags/variables:

| Legacy | New |
| --- | --- |
| `intro.zdar` | `variable.hammer.hits` |
| `intro.scau` | `flag.toilet.done` |
| `intro.osumk` | `flag.bag.acquired` |
| `Form1.dver` | `flag.hall.wardrobe.open` |
| `Form2.mal` | `flag.bedroom.book.drawn` |
| `Form2.Image2.Visible` | `flag.bedroom.lamp.on` |
| `Form10.Kuded` | `flag.bus.correct-destination` or two flags `bus.destination.varoni` / `bus.destination.wrong` |
| `Form12.zdoh` | `flag.dog.dead` |
| `Sumk.grosh` | `variable.money` |
| `Sumk.son` | item `item.sausage.sleeping` |
| `Sumk.doc` | items `item.sausage.doctors` / `item.sausage.doctors-spiked` |

Prefer item identity over hidden booleans for item variants. The inventory UI then shows the correct name and the rules can test `HasItem(item.sausage.sleeping)` directly.

## 3. Verbs

Declare the same four input modes as the original, plus item-as-tool:

| Verb id | Display key | Legacy |
| --- | --- | --- |
| `verb.walk` | `verb.walk` | `klm = 1`, leg cursor |
| `verb.use` | `verb.use` | `klm = 2`, hand cursor |
| `verb.look` | `verb.look` | `klm = 3`, eye cursor |
| `verb.item` | n/a | `klm = item id`, inventory item cursor |

The toolbar presents walk/use/look/inventory/options. Item selection is the inventory's "use item" mode. The engine receives `Tool = item id` rather than a magic `klm`.

## 4. Scenes (legacy rooms)

Each legacy form becomes a scene with a stable id and display key. In Vovachka these scenes are single-screen rooms; the engine's scene concept also supports larger maps and regions.

| Legacy form | Scene id | Display key | Legacy save label | Role |
| --- | --- | --- | --- | --- |
| `Form1` | `scene.home.hall` | `scene.home.hall.name` | Прыхожка | Hallway, wardrobe, bag, letter, street door |
| `Form2` | `scene.home.bedroom` | `scene.home.bedroom.name` | Мой пакой | Bedroom, hammer, lamp, book |
| `Form3` | `scene.home.living` | `scene.home.living.name` | Зала | Living room, key, wallet, father, TV |
| `Form4` | `scene.home.corridor` | `scene.home.corridor.name` | Калідор | Bath, toilet, kitchen |
| `Form5` | `scene.street` | `scene.street.name` | Вуліца | Street, windows, mentor, home entrance |
| `Form6` | `scene.shop.exterior` | `scene.shop.exterior.name` | Каля крамы | Shop facade, entrance, breakable window |
| `Form7` | `scene.pharmacy.exterior` | `scene.pharmacy.exterior.name` | Каля аптэкі | Pharmacy facade, entrance, breakable window |
| `Form8` | `scene.shop.interior` | `scene.shop.interior.name` | У краме | Shop goods, cashier |
| `Form9` | `scene.pharmacy.interior` | `scene.pharmacy.interior.name` | У аптэцы | Pharmacy goods, cashier, glass cabinet |
| `Form10` | `scene.bus-stop` | `scene.bus-stop.name` | На прыпынку | Bus stop, ticket window, bus animation |
| `Form11` | `scene.village` | `scene.village.name` | У вёсцы | Village, stick, dog approach |
| `Form12` | `scene.bekish.yard` | `scene.bekish.yard.name` | Каля Бекішаў | Dog chase arena |
| `Form13` | `scene.grandfather.yard` | `scene.grandfather.yard.name` | У дзеда | Ending trigger |

Scene graph:

```text
scene.home.hall <-> scene.home.bedroom
scene.home.hall <-> scene.home.living
scene.home.hall <-> scene.home.corridor
scene.home.hall -> scene.street (key + wardrobe closed; street entry checks toilet.done)

scene.street <-> scene.shop.exterior
scene.street <-> scene.bus-stop
scene.shop.exterior <-> scene.pharmacy.exterior
scene.shop.exterior <-> scene.shop.interior
scene.pharmacy.exterior <-> scene.pharmacy.interior
scene.bus-stop -> scene.village (valid ticket)

scene.village <-> scene.bekish.yard
scene.village <-> scene.grandfather.yard
```

The old game uses walk-to-door hotspots and form transitions. The new scenes declare connections or rules with `ChangeScene`; the engine handles the transition. The exact pixel targets are content details, not engine concerns.

### Scene connections and navigation

Vovachka uses the engine's generic scene connections. Each connection declares source, target, target spawn, trigger and style. The table is the canonical navigation graph; the content loader validates every target and spawn.

| From | To | Trigger | Target spawn | Style | Condition |
| --- | --- | --- | --- | --- | --- |
| `scene.home.hall` | `scene.home.bedroom` | Hotspot | `spawn.home.bedroom.from-hall` | `WalkThrough` | wardrobe closed |
| `scene.home.bedroom` | `scene.home.hall` | Hotspot | `spawn.home.hall.from-bedroom` | `WalkThrough` | — |
| `scene.home.hall` | `scene.home.living` | Hotspot | `spawn.home.living.from-hall` | `WalkThrough` | wardrobe closed |
| `scene.home.living` | `scene.home.hall` | Hotspot | `spawn.home.hall.from-living` | `WalkThrough` | — |
| `scene.home.hall` | `scene.home.corridor` | Hotspot | `spawn.home.corridor.from-hall` | `WalkThrough` | wardrobe closed |
| `scene.home.corridor` | `scene.home.hall` | Hotspot | `spawn.home.hall.from-corridor` | `WalkThrough` | — |
| `scene.home.hall` | `scene.street` | Hotspot | `spawn.street.from-hall` | `Fade` | key + wardrobe closed |
| `scene.street` | `scene.shop.exterior` | MapEdge | `spawn.shop.exterior.from-street` | `WalkThrough` | — |
| `scene.street` | `scene.bus-stop` | MapEdge | `spawn.bus-stop.from-street` | `WalkThrough` | — |
| `scene.shop.exterior` | `scene.street` | MapEdge | `spawn.street.from-shop` | `WalkThrough` | — |
| `scene.shop.exterior` | `scene.pharmacy.exterior` | MapEdge | `spawn.pharmacy.exterior.from-shop` | `WalkThrough` | — |
| `scene.shop.exterior` | `scene.shop.interior` | Hotspot | `spawn.shop.interior.from-street` | `Fade` | — |
| `scene.shop.interior` | `scene.shop.exterior` | Hotspot | `spawn.shop.exterior.from-interior` | `Fade` | — |
| `scene.pharmacy.exterior` | `scene.shop.exterior` | MapEdge | `spawn.shop.exterior.from-pharmacy` | `WalkThrough` | — |
| `scene.pharmacy.exterior` | `scene.pharmacy.interior` | Hotspot | `spawn.pharmacy.interior.from-street` | `Fade` | — |
| `scene.pharmacy.interior` | `scene.pharmacy.exterior` | Hotspot | `spawn.pharmacy.exterior.from-interior` | `Fade` | — |
| `scene.bus-stop` | `scene.street` | MapEdge | `spawn.street.from-bus-stop` | `WalkThrough` | — |
| `scene.bus-stop` | `scene.village` | TravelNode | `spawn.village.from-bus` | `Travel` | ticket paid + correct destination |
| `scene.village` | `scene.bekish.yard` | MapEdge | `spawn.bekish.yard.from-village` | `WalkThrough` | — |
| `scene.village` | `scene.grandfather.yard` | MapEdge | `spawn.grandfather.yard.from-village` | `WalkThrough` | — |
| `scene.bekish.yard` | `scene.village` | MapEdge | `spawn.village.from-bekish` | `WalkThrough` | — |
| `scene.grandfather.yard` | `scene.village` | MapEdge | `spawn.village.from-grandfather` | `WalkThrough` | — |

Navigation notes:

- `scene.home.hall -> scene.street` is the Act I/II chapter gate. The legacy toilet check is an explicit street-entry rule; the key is consumed into the door.
- `scene.bus-stop -> scene.village` is a scripted/travel transition, not a walk-through. The wrong destination uses `NavigateTo`/`EndGame` with `ending.wrong-village` instead.
- `scene.village -> scene.grandfather.yard` is walkable once the route is open; the win condition is `flag.dog.dead` plus the scene-entry rule.
- The dog chase does not add a scene connection; it is an actor hazard inside `scene.village` and `scene.bekish.yard`.
- The legacy act transitions (`Zagr1/2/3`) are chapter transitions, not ordinary scene connections.

### Scene entry/exit notes

- `scene.home.hall`: the wardrobe must be closed before some exits and before taking the letter. This is a game condition on those hotspots/exits, not a global movement block.
- `scene.home.bedroom`: lamp switch is a state toggle with a timed joke message. The hammer is inside the scene and requires the bag.
- `scene.home.living`: key and wallet are found here. `scene.home.living` has a cabinet overlay; model it as a hotspot/door state, not a nested form.
- `scene.home.corridor`: the toilet sequence sets `flag.toilet.done`; the kitchen/bath are mostly flavour.
- `scene.street`: entering without `flag.toilet.done` triggers the accident ending (in the legacy game via a 500 ms timer). Model this as an explicit street-entry rule/sequence, not a hidden timer.
- `scene.shop.exterior` / `scene.pharmacy.exterior`: breakable windows set the alarm state and spawn the mentor.
- `scene.shop.interior` / `scene.pharmacy.interior`: shop stock and cashier dialogues.
- `scene.bus-stop`: bus ticket choice and departure sequence.
- `scene.village` / `scene.bekish.yard`: dog hazard; `scene.grandfather.yard` ends the game when the dog is dead.

## 5. Items

Legacy inventory images map to stable item ids.

| Legacy `Sumk` image | Item id | Display key | Source / notes |
| --- | --- | --- | --- |
| `Image1` | `item.letter` | `item.letter.name` | Hallway letter; readable document |
| `Image2` | `item.hammer` | `item.hammer.name` | Bedroom; break windows, scare dog, self-harm |
| `Image3` | `item.wallet` | `item.wallet.name` | Living room; adds 150 money |
| `Image4` | `item.key` | `item.key.name` | Living room cabinet; opens street door |
| `Image5` | `item.bread` | `item.bread.name` | Shop, 19 |
| `Image6` | `item.baton` | `item.baton.name` | Shop, 27 |
| `Image7` | `item.milk` | `item.milk.name` | Shop, 29; red herring |
| `Image8` | `item.cola` | `item.cola.name` | Shop, 34; red herring |
| `Image9` | `item.sausage` | `item.sausage.name` | Shop, 45; base for variants |
| `Image10` | `item.moonshine` | `item.moonshine.name` | Shop, secret personal bottle, 30 |
| `Image11` | `item.vitamins` | `item.vitamins.name` | Pharmacy, 38 |
| `Image12` | `item.aspirin` | `item.aspirin.name` | Pharmacy, label 48 but legacy charges 38 |
| `Image13` | `item.sleeping-pills` | `item.sleeping-pills.name` | Pharmacy glass break; prescription is refused |
| `Image14` | — | — | Unused |
| `Image15` | `item.stick-nails` | `item.stick-nails.name` | Village; dog weapon |
| `Image16` | — | — | Cursor copy of the stick icon, not an item |

Variant items:

| Item id | Created from | Effect |
| --- | --- | --- |
| `item.sausage.sleeping` | `item.sausage` + `item.sleeping-pills` | Dog falls asleep temporarily |
| `item.sausage.doctors` | `item.sausage` + `item.vitamins` or `item.aspirin` | Joke item; legacy calls it "doctor's sausage" |
| `item.sausage.doctors-spiked` | `item.sausage.doctors` + `item.vitamins`/`item.aspirin` | Legacy "Molotov cocktail" joke |

The old game also lets the key be used on the letter for a joke. That becomes a rule with a message and no state change.

Money is `variable.money`; the wallet adds 150 once. Shops check affordability and subtract price. The legacy aspirin button displays 48 but subtracts 38; the rebuild should choose one price and keep the UI/data consistent. Recommended: 48, matching the label, unless preserving the bug is intentional.

## 6. Shops and dialogues

### Food shop (`Krama`)

Convert the fixed button form into a `DialogueDefinition` with one `Choice` node and conditional options:

| Option key | Price | Item |
| --- | --- | --- |
| `shop.bread` | 19 | `item.bread` |
| `shop.baton` | 27 | `item.baton` |
| `shop.milk` | 29 | `item.milk` |
| `shop.cola` | 34 | `item.cola` |
| `shop.moonshine` | 30 | `item.moonshine` |
| `shop.sausage` | 45 | `item.sausage` |
| `shop.leave` | 0 | ends dialogue |

Each purchase option has conditions `variable.money >= price` and `not HasItem(item)`, effects `AddVariable(money, -price)`, `GiveItem(item)`, `HideShopStock(item)`. The legacy "not enough money" message becomes a condition fallback or a separate declined option.

### Pharmacy (`Aptek`)

| Option key | Price | Item / outcome |
| --- | --- | --- |
| `pharmacy.vitamins` | 38 | `item.vitamins` |
| `pharmacy.aspirin` | 48 | `item.aspirin` |
| `pharmacy.sleeping-pills` | — | "prescription only" message |
| `pharmacy.leave` | 0 | ends dialogue |

Sleeping pills are only obtainable by breaking the glass cabinet with the hammer.

### Bus ticket (`Pryp`)

| Option key | Price | Destination | Result |
| --- | --- | --- | --- |
| `bus.savichi` | 56 | Savichi | wrong destination ending |
| `bus.varoni` | 54 | Varoni | Act III |
| `bus.poci` | 52 | Poci | wrong destination ending |
| `bus.leave` | 0 | — | ends dialogue |

The legacy code sets `Kuded = 1` only for Varoni and `Kuded = 2` for the other two. Model this as `flag.bus.correct-destination` plus a departure sequence.

### Letter (`Dedlist`)

A readable document dialogue with one text page and a close option. The text itself lives in `Vovachka.Localization`, keyed by `document.grandfather-letter`.

## 7. Chapters and progression

### Act I — "Непрыемныя навіны" (Unpleasant news)

- Start scene: `scene.home.hall`.
- Start state: no bag, no key, no money, `flag.toilet.done = false`.
- Core objectives:
  - Acquire the bag (`flag.bag.acquired`), which is required before taking the key and hammer.
  - Acquire the key (required to leave) and the wallet/money (required for Act II purchases).
  - Use the toilet (`flag.toilet.done = true`); the street entry rule depends on it.
  - Optionally take the hammer, take the letter and read it.
- Exit condition: hero enters `scene.street` with the key and toilet done. The legacy timed "forgot key/toilet" checks become explicit entry rules.
- False endings: hammer self-harm (`ending.suicide`).

### Act II — "Апошнія прыгатаванні" (Final preparations)

- Start scene: `scene.street`.
- Available: street, shop exterior/interior, pharmacy exterior/interior, bus stop.
- Core objectives:
  - Buy or obtain items: sausage and sleeping pills for the dog, optionally bread (an extra ending line), vitamins/aspirin/moonshine, and the bus ticket.
  - Deal with the mentor if the alarm was triggered.
  - Buy a ticket to Varoni.
- Exit condition: board the correct bus. Wrong destination -> `ending.wrong-village`; mentor catch -> `ending.arrested`.
- The legacy toilet gate on street entry belongs here as an Act I/II boundary rule.

### Act III — "Смярцельная бітва" (Deadly battle)

- Start scene: `scene.village`.
- Available: village, Bekish yard, grandfather yard.
- Core objectives:
  - Pick up `item.stick-nails`.
  - Manage the dog: sleep it with `item.sausage.sleeping` or scare it with the hammer, then kill it with `item.stick-nails` when close.
  - Enter `scene.grandfather.yard` with `flag.dog.dead = true`.
- Exit condition: win ending. If the dog catches the hero, `ending.dog-restart` restarts Act III.

## 8. Rule catalogue

The following examples show how legacy handlers become data. They are illustrative, not final content.

### Hallway wardrobe

```text
Rule hall.wardrobe.look
  match: scene.home.hall, hotspot.hall.wardrobe, verb.look
  effects: ShowMessage("hall.wardrobe.look")

Rule hall.wardrobe.open
  match: scene.home.hall, hotspot.hall.wardrobe, verb.use
  when: flag.hall.wardrobe.open == false
  effects:
    SetFlag("flag.hall.wardrobe.open")
    EnableHotspot("hotspot.hall.wardrobe.interior")
    PlaySound("sfx.door")

Rule hall.wardrobe.close
  match: scene.home.hall, hotspot.hall.wardrobe.door, verb.use
  when: flag.hall.wardrobe.open == true
  effects:
    ClearFlag("flag.hall.wardrobe.open")
    DisableHotspot("hotspot.hall.wardrobe.interior")
    PlaySound("sfx.door")

Rule hall.letter.take
  match: scene.home.hall, hotspot.hall.letter, verb.use
  when: FlagSet(Flags.BagAcquired) and FlagClear(Flags.HallWardrobeOpen)
  effects:
    GiveItem("item.letter")
    HideHotspot("hotspot.hall.letter")
    PlaySound("sfx.item")
    ShowMessage("hall.letter.taken")
```

If the bag is missing or the wardrobe is open, the game layer defines fallback rules with the legacy refusal lines. The engine never needs to know what a wardrobe is.

### Hallway exits

```text
Rule hall.exit.bedroom
  match: scene.home.hall, hotspot.hall.exit.bedroom, verb.walk
  when: FlagClear(Flags.HallWardrobeOpen)
  effects: ChangeScene("scene.home.bedroom", "spawn.home.bedroom.from-hall")

Rule hall.exit.street
  match: scene.home.hall, hotspot.hall.exit.street, tool.item.key
  when: FlagClear(Flags.HallWardrobeOpen)
  effects: ChangeScene("scene.street", "spawn.street.from-hall")
```

The "close the wardrobe first" refusal is a fallback rule for the same hotspot. The old game repeats this message in many handlers; the new game can define it once per scene or per connection.

### Hammer on self

```text
Rule self.hammer
  match: any scene, hotspot.self, tool.item.hammer
  effects:
    AddVariable("variable.hammer.hits", 1)
    PlaySound("sfx.hit")
    ShowMessage("self.hammer.hit")
    If variable.hammer.hits >= 3 then EndGame("ending.suicide")
```

A conditional effect/sequence expresses the three-hit ending. The exact message sequence can be a `SequenceDefinition`.

### Street toilet gate

```text
Rule street.enter
  match: scene.street, scene.enter
  when: FlagClear(Flags.ToiletDone)
  effects: StartSequence("sequence.toilet-accident")

Rule street.forgot-key
  match: scene.street, scene.enter
  when: FlagSet(Flags.ToiletDone) and not HasItem(Items.Key)
  effects: ShowMessage("street.forgot-key")
```

The legacy game uses a 500 ms timer on street entry. The rebuild should make the rule explicit and testable; if a short delay is desired for comic effect, put it in the sequence, not in the domain rule.

### Pharmacy glass and sleeping pills

```text
Rule pharmacy.glass.break
  match: scene.pharmacy.interior, hotspot.pharmacy.glass, tool.item.hammer
  effects:
    SetFlag("flag.pharmacy.glass.broken")
    SetFlag("flag.pharmacy.alarm")
    PlaySound("sfx.glass")
    ShowMessage("pharmacy.alarm")
    StartSequence("sequence.mentor-arrives")

Rule pharmacy.pills.take
  match: scene.pharmacy.interior, hotspot.pharmacy.pills, verb.use
  when: FlagSet(Flags.PharmacyGlassBroken)
  effects:
    GiveItem("item.sleeping-pills")
    HideHotspot("hotspot.pharmacy.pills")
    ShowMessage("pharmacy.pills.taken")
```

The legacy code starts the alarm and lets the player grab the pills while the mentor approaches. Keep that timing in a game sequence, not in the engine.

### Dog encounter

```text
Rule dog.sausage
  match: scene.bekish.yard, actor.dog, tool.item.sausage.sleeping
  effects:
    RemoveItem("item.sausage.sleeping")
    StartSequence("sequence.dog-sleeps")

Rule dog.stick
  match: scene.bekish.yard, actor.dog, tool.item.stick-nails
  when: dog is close             # a game-specific condition/sequence flag
  effects:
    SetFlag("flag.dog.dead")
    PlaySound("sfx.dog-hit")
    ShowMessage("dog.dead")
    StartSequence("sequence.dog-death")

Rule dog.hammer
  match: scene.bekish.yard, actor.dog, tool.item.hammer
  effects:
    RemoveItem("item.hammer")
    ShowMessage("dog.hammer")
    StartSequence("sequence.dog-retreat")
```

"Dog is close" is a game-specific condition driven by the dog approach sequence, or the sequence itself can enable a temporary rule/hotspot. Do not put dog timers in the engine.

### Grandfather ending

```text
Rule grandfather.enter
  match: scene.grandfather.yard, scene.enter
  when: flag.dog.dead
  effects: StartSequence("sequence.ending-win")
```

The legacy `Form13.Form_Paint` starts `Timer4` if `Form12.zdoh = 1`; the rebuild uses an explicit scene-entry rule and sequence.

## 9. Content layout

Suggested structure:

```text
src/Vovachka.Game/
├── Vovachka.Game.csproj
├── VovachkaWorld.cs              # builds/loads QuestDefinition
├── VovachkaQuest.cs              # game facade around QuestSession
├── Ids/
│   ├── Scenes.cs
│   ├── Items.cs
│   ├── Hotspots.cs
│   ├── Flags.cs
│   ├── Variables.cs
│   └── AudioCues.cs
├── Content/
│   ├── world.json
│   ├── scenes/
│   │   ├── home.hall.json
│   │   ├── home.bedroom.json
│   │   └── ...
│   ├── items.json
│   ├── verbs.json
│   ├── dialogues/
│   │   ├── shop.json
│   │   ├── pharmacy.json
│   │   ├── bus.json
│   │   └── letter.json
│   ├── sequences/
│   │   ├── toilet-accident.json
│   │   ├── mentor-arrives.json
│   │   ├── dog-chase.json
│   │   ├── bus-ride.json
│   │   └── ending-win.json
│   └── chapters/
│       ├── act1.json
│       ├── act2.json
│       └── act3.json
└── Rules/
    ├── Act1Rules.cs
    ├── Act2Rules.cs
    ├── Act3Rules.cs
    └── DogConditions.cs
```

Rules can be authored in JSON or in C# builders. Prefer JSON for data-shaped rules and C# for game-specific conditions/effects that need type safety. The world builder validates both.

## 10. Content recovery

| Legacy asset | New content |
| --- | --- |
| `GRAF/FORM*.JPG` | Scene background id (`scene.home.hall.background`, etc.) |
| `GRAF/*.ICO` | Item icon ids (`item.hammer.icon`, etc.) |
| Form-embedded FRX character frames | Hero/mentor/dog animation assets |
| `GUKI/*.WAV` | Audio cue ids (`sfx.door`, `sfx.glass`, `sfx.dog`, etc.) |
| `MUSIC/*.MID` | Music cue ids (`music.hall`, `music.street`, `music.village`, `music.death`) |
| Hardcoded `MsgBox` strings | Localization keys in `Vovachka.Localization` |
| `DEDLIST` text | `document.grandfather-letter` |
| `Krama`/`Aptek`/`Pryp` captions | Dialogue option text keys |
| Form positions and sizes | Scene-space hotspot shapes and walk areas |

Do not copy old form code or FRX layout data mechanically. Use the art and the behaviour, and author clean content.

## 11. Intentional changes from the original

These are gameplay/quality decisions, not accidental deviations:

- Replace modal `MsgBox` with a message log/overlay that can be advanced and skipped.
- Replace the 500 ms street toilet timer with an explicit rule/sequence.
- Replace "icon visibility" with inventory and flags.
- Replace the global `zdar` counter with `variable.hammer.hits` saved in state.
- Replace `Kuded` with a named destination flag and a chapter transition.
- Replace `Sumk.time1..9` timer freezing with a paused game clock while inventory/dialogue is open.
- Fix the swapped save-slot labels and the wrong wardrobe control reference.
- Decide the aspirin price once (recommended 48, matching the visible price).
- Decide the moonshine price once (the legacy button says 38 but charges 30; recommended 30 to match the shopkeeper's personal-bottle offer).
- Keep the dead `Form2.Label7` book-drawing branch out unless a pencil item is added.
- Keep the 2015 prototype's localization intent, not its architecture.

## 12. Tests

`Vovachka.Game` should have content-level tests:

- **Reachability**: all 13 scenes (legacy rooms) reachable from `act1` start; each chapter has a path to the next.
- **Scene graph**: every connection target scene and spawn exists, every connection is intentional, one-way links are explicit, and no scene is orphaned.
- **Navigation**: locked doors/map exits return the expected fallback; the bus travel transition reaches Act III or the wrong-destination ending as appropriate.
- **Item coverage**: every item has at least one source and a use or a documented red-herring status; every combination rule produces an existing item.
- **Rule coverage**: every hotspot has look/use fallbacks; every exit has a target and spawn; no rule references an unknown id.
- **Walkthroughs**: a headless Act I/II/III scripted walkthrough reaches the win ending; each failure ending is reachable intentionally.
- **Save round-trip**: save at representative points in each act, load, and complete.
- **Localization**: every text key emitted by rules/dialogues exists in `Vovachka.Localization`.
- **Architecture**: `Vovachka.Game` references only `Sanet.Quest` (and the approved localization leaf if needed), never UI, MonoGame, Gum, Avalonia or MVVM.
