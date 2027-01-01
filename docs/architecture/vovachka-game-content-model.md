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
- **Game facade**: a `VovachkaQuest` type that starts a new game, loads content, exposes the session and maps high-level actions (new game, continue, save, load) to engine calls.
- **Save/load contracts**: `ISaveStore`, `SaveSlotInfo`, `SaveSlotMetadata`, write-recency and save-identity metadata, conditional deletion, `QuestLoadResult` load outcomes, slot metadata/titles derived from the snapshot plus chapter/scene, and save/load orchestration. The engine provides only the `SaveGame` snapshot and `CreateSave()`/`Restore(SaveGame)`.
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
| World version | `1` (pre-release; no save compatibility commitment yet) |
| Chapters | `act1`, `act2`, `act3` |
| Endings | `ending.win`, `ending.suicide`, `ending.arrested`, `ending.wrong-village`, `ending.toilet-accident` |

The rebuild restores the legacy player score as gameplay state. Selected progress actions declare explicit per-action values in `Vovachka.Game/Rules/ScoreValues.cs`, each scoring action is awarded at most once per playthrough, and message-only, navigation, toggle-close, rejection and failure actions do not score. The engine persists the score and awarded-action state in saves, and the presentation displays the score in the side rail between the inventory action and the menu/save buttons.

### Score values

| Rule id | Action | Score |
| --- | --- | ---: |
| `hall.wardrobe.open` | Open the hallway wardrobe | 1 |
| `hall.bag.take` | Take the bag | 10 |
| `hall.letter.take` | Take grandfather's letter | 5 |
| `hall.exit.street` | Unlock the street door with the key | 10 |
| `bedroom.hammer.take` | Take the hammer | 5 |
| `bedroom.pencil.take` | Take Sashka's pencil | 5 |
| `bedroom.book.draw` | Draw Sashka in his book with the pencil | 5 |
| `bedroom.lamp-switch.use` | Turn off the bedroom lamp | 1 |
| `living.door.open` | Open the living-room door | 1 |
| `living.key.take` | Take the key | 5 |
| `living.wallet.take` | Take the wallet | 5 |
| `corridor.toilet.use` | Open the corridor toilet | 1 |
| `corridor.toilet.seat.use` | Complete the toilet sequence | 10 |
| `pharmacy-interior.cabinet.hammer` | Break the pharmacy glass cabinet | 10 |
| `pharmacy-interior.pills.use` | Take the sleeping pills | 5 |
| `inventory.sausage.sleeping-pills` | Craft sausage with sleeping pills | 10 |
| `policeman.moonshine` | Disarm the policeman with moonshine | 10 |
| `bus-stop.fence-panel.pencil` / `bus-stop.fence-panel.pencil-second` | Draw Sashka's slogan on the right bus-stop fence panel (first side / second side) | 5 / 10 |
| `bus-stop.fence-left.pencil` / `bus-stop.fence-left.pencil-second` | Draw Sashka's slogan on the left bus-stop fence (first side / second side) | 5 / 10 |
| `bus-stop.fence-section.pencil` / `bus-stop.fence-section.pencil-second` | Draw Sashka's slogan on the left bus-stop fence section (first side / second side) | 5 / 10 |
| `village.stick.take` | Pick up the stick with nails | 5 |
| `dog.stick.kill` | Kill Bekish's dog with the stick while it sleeps | 20 |
| `grandfather.bread` | Bring bread to the grandfather's winning ending | 5 |

Dialogue purchase choices also award one-time scores through the same `flag.score.<action>` guard: bread scores 1, moonshine and sausage score 5, and the correct Varoni bus ticket scores 10. Other shop and pharmacy purchases, wrong bus destinations and exterior window hammer actions do not score. The bread ending bonus is only awarded when the optional bread line plays during the winning sequence.

Each scoring rule is wrapped with a persisted `flag.score.<rule id>` guard and `AddScore`, so repeating the same action never awards score again.

The old `zdar` hammer counter, `scau` toilet flag and `osumk` bag flag become named flags/variables:

| Legacy | New |
| --- | --- |
| `intro.zdar` | `variable.hammer.hits` |
| `intro.scau` | `flag.toilet.done` |
| `intro.osumk` | `flag.bag.acquired` |
| `Form1.dver` | `flag.hall.wardrobe.open` |
| `Form2.mal` | `flag.bedroom.book.drawn` |
| `Form2.Image2.Visible` | `flag.bedroom.lamp.on` |
| `Form2.Image4` (old build) | `hotspot.bedroom.pencil` / `item.pencil` |
| Fence drawing (new optional side quest) | `flag.bus-stop.fence.left.drawn` / `flag.bus-stop.fence.right.drawn` |
| `Form3.Picture1.Visible` | `flag.living.door.open` |
| `Form10.Kuded` | `flag.bus.correct-destination` or two flags `bus.destination.varoni` / `bus.destination.wrong` |
| `Form12.zdoh` | `flag.dog.dead` |
| `Sumk.grosh` | `variable.wallet.money` (item-scoped on `item.wallet`) |
| `Sumk.son` | `item.sausage.sleeping` (or `item.sausage.sleeping-doctors` when `doc` is also set) |
| `Sumk.doc` | `item.sausage.doctors` (or `item.sausage.sleeping-doctors` when `son` is also set) |

Prefer item identity over hidden booleans for item variants. The inventory UI then shows the correct name and the rules can test `HasItem(item.sausage.sleeping)` directly.

## 3. Verbs

Declare the three original verbs; item use is a tool, not a verb.

| Verb id | Display key | Legacy |
| --- | --- | --- |
| `verb.walk` | `verb.walk` | `klm = 1`, leg cursor |
| `verb.use` | `verb.use` | `klm = 2`, hand cursor |
| `verb.look` | `verb.look` | `klm = 3`, eye cursor |

The toolbar presents walk/use/look/inventory/options. Item selection sets `Tool = item id`; item use is not a verb.

The legacy `son` and `doc` booleans are independent: a sausage can be sleeping and doctor's at the same time. The content model uses explicit combined variants rather than hidden flags, and the "Molotov cocktail" line is a message-only rule when a second additive is used on a doctor's sausage.

## 4. Scenes (legacy rooms)

Each legacy form becomes a scene with a stable id and display key. In Vovachka these scenes are single-screen rooms; the engine's scene concept also supports larger maps and regions.

| Legacy form | Scene id | Display key | Legacy save label | Role |
| --- | --- | --- | --- | --- |
| `Form1` | `scene.home.hall` | `scene.home.hall.name` | Прыхожка | Hallway, wardrobe, bag, letter, street door |
| `Form2` | `scene.home.bedroom` | `scene.home.bedroom.name` | Мой пакой | Bedroom, hammer, lamp, book |
| `Form3` | `scene.home.living` | `scene.home.living.name` | Зала | Living room, key, wallet, father, TV |
| `Form4` | `scene.home.corridor` | `scene.home.corridor.name` | Калідор | Bath, toilet, kitchen |
| `Form5` | `scene.street` | `scene.street.name` | Вуліца | Street, windows, policeman, home entrance |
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

The old game uses walk-to-door hotspots and form transitions. The new scenes declare connections and rules that call `NavigateScene(connectionId)`; scripted travel uses `ChangeScene`/`NavigateTo`. The engine handles the transition; exact pixel targets are content details.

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
| `scene.home.hall` | `scene.street` | Hotspot | `spawn.street.from-hall` | `Fade` | wardrobe closed; key via rule |
| `scene.street` | `scene.shop.exterior` | Hotspot | `spawn.shop.exterior.from-street` | `WalkThrough` | — |
| `scene.street` | `scene.bus-stop` | Hotspot | `spawn.bus-stop.from-street` | `WalkThrough` | — |
| `scene.shop.exterior` | `scene.street` | Hotspot | `spawn.street.from-shop` | `WalkThrough` | — |
| `scene.shop.exterior` | `scene.pharmacy.exterior` | Hotspot | `spawn.pharmacy.exterior.from-shop` | `WalkThrough` | — |
| `scene.shop.exterior` | `scene.shop.interior` | Hotspot | `spawn.shop.interior.from-street` | `Fade` | — |
| `scene.shop.interior` | `scene.shop.exterior` | Hotspot | `spawn.shop.exterior.from-interior` | `Fade` | — |
| `scene.pharmacy.exterior` | `scene.shop.exterior` | Hotspot | `spawn.shop.exterior.from-pharmacy` | `WalkThrough` | — |
| `scene.pharmacy.exterior` | `scene.pharmacy.interior` | Hotspot | `spawn.pharmacy.interior.from-street` | `Fade` | — |
| `scene.pharmacy.interior` | `scene.pharmacy.exterior` | Hotspot | `spawn.pharmacy.exterior.from-interior` | `Fade` | — |
| `scene.bus-stop` | `scene.street` | Hotspot | `spawn.street.from-bus-stop` | `WalkThrough` | — |
| `scene.bus-stop` | `scene.village` | TravelNode | `spawn.village.from-bus` | `Travel` | ticket paid + correct destination |
| `scene.village` | `scene.bekish.yard` | Hotspot | `spawn.bekish.yard.from-village` | `WalkThrough` | — |
| `scene.village` | `scene.grandfather.yard` | Hotspot | `spawn.grandfather.yard.from-village` | `WalkThrough` | — |
| `scene.bekish.yard` | `scene.village` | Hotspot | `spawn.village.from-bekish` | `WalkThrough` | — |
| `scene.grandfather.yard` | `scene.village` | Hotspot | `spawn.village.from-grandfather` | `WalkThrough` | — |

Navigation notes:

- Connection ids follow `connection.<from>.<to>`; the table above is the canonical topology. Rules gate connections and call `NavigateScene(connectionId)`; they do not repeat target/spawn.
- Act I room exits keep the legacy action mapping: hallway to living room/corridor and living room/corridor back to the hallway use walk; hallway to bedroom and bedroom back to the hallway use the use-hand verb; the street door requires the key tool. Other verbs and inventory tools never trigger a room transition.
- `scene.home.hall -> scene.street` is the Act I/II chapter gate. The connection is the graph edge; the Act II start is an arrival effect (`StartChapter(act2)`), not a second edge. The legacy toilet check is an explicit street-entry event; the key is consumed into the door.
- `scene.bus-stop -> scene.village` is a scripted/travel transition, not a walk-through. The connection is the graph edge; the Act III start is an arrival effect. The wrong destination uses `NavigateTo`/`EndGame` with `ending.wrong-village` instead.
- `scene.village -> scene.grandfather.yard` is walkable once the route is open; the win condition is `flag.dog.dead` plus the scene-entry event.
- The dog chase does not add a scene connection; it is an actor hazard inside `scene.village` and `scene.bekish.yard`.
- The legacy act transitions (`Zagr1/2/3`) are chapter transitions, not ordinary scene connections; the graph validator counts the connection edge and treats chapter effects as attached to arrival.

### Scene entry/exit notes

- `scene.home.hall`: the wardrobe must be closed before some exits and before taking the letter. This is a game condition on those hotspots/exits, not a global movement block.
- `scene.home.bedroom`: the lamp switch is a one-way legacy switch with a timed joke message; looking at the lamp and hammering it are separate responses. The hammer and the old-build pencil behind the table are inside the scene and require the bag; using the pencil on the book restores the optional book-drawing branch.
- `scene.home.living`: key and wallet are found here. `scene.home.living` has a door overlay; model it as a hotspot/door state, not a nested form. The foreground floor strips are non-walkable look/use controls that answer the walk verb with a joke.
- `scene.home.corridor`: the toilet is a two-stage state (`flag.corridor.toilet.open`): opening the closed door shows the recovered overlay and enables the door/seat controls; using the seat walks inside, faces up toward the toilet and holds the recovered up-facing still frame (`intro.Image13` / `actor.hero.walk.up.3`) while waiting 5 seconds, walks back out, plays the door sound, sets `flag.toilet.done` and clears the open flag. The kitchen/bath are mostly flavour.
- `scene.street`: entering without `flag.toilet.done` triggers the accident ending (in the legacy game via a 500 ms timer). Model this as an explicit street-entry rule/sequence, not a hidden timer.
- `scene.shop.exterior` / `scene.pharmacy.exterior`: breakable windows set the alarm state and spawn the policeman.
- `scene.shop.interior` / `scene.pharmacy.interior`: shop stock and cashier dialogues.
- `scene.bus-stop`: bus ticket choice and departure sequence. Using the optional pencil on either side of the clean bus-stop fence (`hotspot.bus-stop.fence-panel` on the right, `hotspot.bus-stop.fence-left` or `hotspot.bus-stop.fence-section` on the left) draws `scene.bus-stop.fence-drawing` (`GRAF/NADPIS.GIF`) on that side, sets its side flag and awards optional points: 5 for the first side drawn and 10 for the second regardless of order; this is the recovered fence location because the street's narrow fence is already inscribed in the background.
- `scene.village` / `scene.bekish.yard`: dog hazard; `scene.grandfather.yard` ends the game when the dog is dead.

### Scene geometry and legacy coordinate mapping

Act I home scenes and the street scene use a logical `1100x800` scene coordinate space. The recovered source backgrounds remain `550x400` pixel assets and the hero frames remain `43x85` source pixels (`42x85` for the five left-walk frames); the renderer stretches/fits that source art into logical scene units independently of its source pixel dimensions. Scene content always stays in logical `1100x800` units; the `1280x800` widescreen shell renders the logical scene 1:1 in the `1100x800` left scene viewport and places the vertical toolbox in the `180x800` side rail on the right. `SceneViewportProjection.Fit` aspect-fits the scene into the active scene canvas (1:1 on the base shell), and non-base windows letterbox the design shell while preserving scene aspect ratio and pointer mapping. Logical geometry is derived at `2` units per legacy source pixel: legacy VB6 form coordinates use `15` twips per source pixel (`96` dpi), so controls map to logical units by converting twips to source pixels and doubling (then clamping to `[0, 1100] x [0, 800]`). For example, the hallway living-room strip and bedroom hallway door extend one or two source pixels past the form edge.

Hotspot polygons come from the clickable form controls in logical units; approach points are the legacy walk targets (`VovX`/`VovY`) converted to logical units. Hotspot interaction ranges are doubled from their legacy source-pixel value (`20` source-pixel units -> `40` logical units) to preserve the same reach. Legacy `VovX`/`VovY` is the hero anchor compared against `Image3.Left + 0.5 * Width` and `Image3.Top + 0.9 * Height`, so hero spawn/standing points are expressed as that same anchor: horizontal center and 90% height. Default entry spawns use the target form's initial `Image3` control converted to that anchor; returning to the hallway uses the doorway walk target where the hallway hero was left. When a legacy control only implements an immediate action (no walk target), the approach point is the floor point in front of the control, or the wardrobe front for the bag/interior and close-door controls. The logical `86x170` hero frame geometry and `0.9` foot anchor live once in presentation-side `HeroFrameGeometry` (2x the recovered `43x85` source frames, with `42x85` left-walk frames); the Gum scene view renders that frame through `HeroSpriteLayout`, and scene hit-testing uses the same frame bounds to target the visible hero.

| Scene | Hotspot | Legacy control(s) | Logical shape `(x, y, w, h)` | Logical approach `(x, y)` |
| --- | --- | --- | --- | --- |
| `scene.home.hall` | `hotspot.hall.wardrobe` | `Form1.Label8` | `(512, 208, 306, 306)` | `(600, 512)` from `VovX=4500, VovY=3840` |
| `scene.home.hall` | `hotspot.hall.wardrobe.door` | `Form1.Picture1` with the `Form1.Label9`/`Label10` door leaves plus a 2-unit top rail; the interior `(530, 210, 302, 304)` is excluded | U-shaped `(384, 208, 594, 306)` | `(600, 512)` wardrobe front |
| `scene.home.hall` | `hotspot.hall.wardrobe.interior` | `Form1.Picture1.Image1` (bag) | `(656, 448, 64, 64)` | `(600, 512)` wardrobe front |
| `scene.home.hall` | `hotspot.hall.letter` | `Form1.Image2` | `(672, 576, 64, 64)` | `(654, 626)` from `VovX=4900, VovY=4700` |
| `scene.home.hall` | `hotspot.hall.exit.bedroom` | `Form1.Label7` | `(0, 208, 98, 530)` | `(126, 734)` from `VovX=940, VovY=5500` |
| `scene.home.hall` | `hotspot.hall.exit.living` | `Form1.Label6` | `(0, 768, 290, 32)` | `(174, 768)` from `VovX=1300, VovY=5760` |
| `scene.home.hall` | `hotspot.hall.exit.corridor` | `Form1.Label5` | `(176, 208, 338, 306)` | `(334, 512)` from `VovX=2500, VovY=3840` |
| `scene.home.hall` | `hotspot.hall.exit.street` | `Form1.Label4` | `(992, 160, 98, 386)` | `(978, 666)` from `VovX=7340, VovY=5000` |
| `scene.home.bedroom` | `hotspot.bedroom.pencil` | old-build `Form2.Image4` | `(96, 496, 64, 64)` | `(160, 576)` from `VovX=1200, VovY=4320` |
| `scene.home.bedroom` | `hotspot.bedroom.hammer` | `Form2.Image1` | `(320, 496, 64, 64)` | `(386, 576)` from `VovX=2900, VovY=4320` |
| `scene.home.bedroom` | `hotspot.bedroom.lamp` | `Form2.Label3` (lamp); mapped overlay key `scene.home.bedroom.lamp-on` | `(64, 192, 66, 98)` | `(146, 576)` from `VovX=1100, VovY=4320` |
| `scene.home.bedroom` | `hotspot.bedroom.lamp.switch` | `Form2.Label6` (lamp switch) | `(128, 288, 34, 34)` | `(146, 576)` from `VovX=1100, VovY=4320` |
| `scene.home.bedroom` | `hotspot.bedroom.exit.hall` | `Form2.Label5` | `(1008, 208, 92, 434)` clamped from `7560+735` twips | `(1004, 734)` from `VovX=7535, VovY=5500` |
| `scene.home.living` | `hotspot.living.door` | `Form3.Label8` | `(960, 48, 98, 450)` | `(856, 498)` from `VovX=6420, VovY=3740` |
| `scene.home.living` | `hotspot.living.door.close` | `Form3.Picture1.Label9`; mapped overlay key `scene.home.living.door-open` | `(746, 76, 226, 386)` | `(856, 498)` from `VovX=6420, VovY=3740` |
| `scene.home.living` | `hotspot.living.key` | `Form3.Picture1.Image1` | `(970, 444, 64, 64)` | `(950, 498)` from `VovX=7120, VovY=3740` |
| `scene.home.living` | `hotspot.living.wallet` | `Form3.Image2` | `(400, 592, 64, 64)` | `(456, 600)` from `VovX=3420, VovY=4500` |
| `scene.home.living` | `hotspot.living.exit.hall` | `Form3.Label1` | `(768, 96, 178, 402)` | `(856, 494)` from `VovX=6420, VovY=3700` |
| `scene.home.corridor` | `hotspot.corridor.toilet` | `FORM4.Label3` | `(160, 160, 210, 402)` | `(352, 576)` from `VovX=2640, VovY=4320` |
| `scene.home.corridor` | `hotspot.corridor.bath` | `FORM4.Label2` | `(576, 160, 210, 402)` | `(680, 600)` floor in front of the bath door |
| `scene.home.corridor` | `hotspot.corridor.kitchen` | `FORM4.Label4` | `(0, 144, 114, 450)` | `(110, 600)` floor in front of the kitchen doorway |
| `scene.home.corridor` | `hotspot.corridor.exit.hall` | `FORM4.Label1` | `(704, 768, 370, 32)` | `(894, 766)` from `VovX=6700, VovY=5740` |
| `scene.home.hall` | `hotspot.hall.wardrobe.panel` | `Form1.Label2` (closed right panel; visible while closed) | `(816, 208, 162, 306)` | `(856, 540)` floor in front |
| `scene.home.hall` | `hotspot.hall.shelf` | `Form1.Label3` | `(160, 48, 818, 162)` | `(600, 512)` wardrobe front |
| `scene.home.hall` | `hotspot.hall.floor` | `Form1.Label1` | `(128, 512, 866, 258)` | `(588, 646)` floor center |
| `scene.home.hall` | `hotspot.hall.wardrobe.hanger` | `Form1.Picture1.Label11` (visible while open) | `(688, 256, 82, 50)` | `(600, 512)` wardrobe front |
| `scene.home.hall` | `hotspot.hall.wardrobe.mirror` | `Form1.Picture1.Image4` (visible while open; self handler) | `(560, 368, 86, 166)` | `(600, 512)` wardrobe front |
| `scene.home.bedroom` | `hotspot.bedroom.wardrobe` | `Form2.Label1` | `(496, 96, 466, 482)` | `(600, 590)` floor in front |
| `scene.home.bedroom` | `hotspot.bedroom.table` | `Form2.Label2` | `(160, 336, 290, 178)` | `(386, 576)` floor in front |
| `scene.home.bedroom` | `hotspot.bedroom.book` | `Form2.Label7` (priority over table) | `(288, 336, 98, 50)` | `(430, 590)` floor in front |
| `scene.home.bedroom` | `hotspot.bedroom.floor` | `Form2.Label4` (height clamped to extent) | `(32, 576, 978, 224)` | `(550, 650)` floor center |
| `scene.home.living` | `hotspot.living.portrait` | `Form3.Label2` | `(608, 144, 98, 130)` | `(656, 500)` floor in front |
| `scene.home.living` | `hotspot.living.clock` | `Form3.Label3` | `(320, 64, 98, 98)` | `(368, 520)` floor in front |
| `scene.home.living` | `hotspot.living.tv` | `Form3.Label4` | `(0, 240, 130, 130)` | `(80, 540)` floor in front |
| `scene.home.living` | `hotspot.living.table` | `Form3.Label6` (foreground table) | `(384, 624, 226, 98)` | `(500, 600)` floor in front |
| `scene.home.living` | `hotspot.living.table-book` | `Form3.Label7` | `(368, 304, 258, 178)` | `(500, 520)` floor in front |
| `scene.home.living` | `hotspot.living.floor` | `Form3.Label5` | `(16, 496, 1074, 114)` | `(550, 560)` floor center |
| `scene.home.living` | `hotspot.living.foreground.left` | `Form3.Label10` (non-walkable foreground) | `(0, 608, 178, 192)` | `(80, 600)` floor in front |
| `scene.home.living` | `hotspot.living.foreground.right` | `Form3.Label11` (non-walkable foreground) | `(816, 608, 242, 192)` | `(900, 600)` floor in front |
| `scene.home.living` | `hotspot.living.door.mirror` | `Form3.Picture1.Image4` (visible while open; self handler) | `(815, 348, 86, 166)` | `(856, 498)` from `VovX=6420, VovY=3740` |
| `scene.home.corridor` | `hotspot.corridor.toilet` | `FORM4.Label3` (closed toilet; visible while closed) | `(160, 160, 210, 402)` | `(352, 576)` from `VovX=2640, VovY=4320` |
| `scene.home.corridor` | `hotspot.corridor.toilet.door` | `FORM4.Label6` (open door; visible while open) | `(112, 144, 66, 466)` | `(352, 576)` from `VovX=2640, VovY=4320` |
| `scene.home.corridor` | `hotspot.corridor.toilet.seat` | `FORM4.Label8` (open seat; visible while open; hover cursor `cursor.pipe`) | `(240, 400, 82, 34)` | `(267, 507)` from `VovX=2000, VovY=3800` |
| `scene.home.corridor` | `hotspot.corridor.light-switch` | `FORM4.Label7` | `(448, 256, 50, 82)` | `(473, 600)` floor in front |
| `scene.home.corridor` | `hotspot.corridor.floor` | `FORM4.Label5` | `(64, 576, 930, 194)` | `(500, 650)` floor center |

Walkable geometry is authored as precise `ScenePolygon` walk areas traced to the recovered backgrounds' actual floor and sidewalk art in logical `1100x800` coordinates, not as full-extent rectangles. The hallway polygon follows the floor, corridor doorway alcove and right-floor diagonal; the bedroom polygon covers the floor below the furniture; the living-room band covers the floor between the wall furniture and foreground seating with the table notch and open doorway threshold; the corridor has a main floor polygon plus a doorway/fixture polygon covering the open-toilet interior target `(267, 507)`; and the street polygon covers the sidewalk with a doorstep notch around the spawn `(796, 534)`. The legacy floor control rectangles are kept only as coarse compatibility bounds, not as walkable geometry. Clicking outside the authored walkable polygons with the walk verb (walls, ceiling, furniture or building facade) is rejected with no movement rather than clipped to the polygon edge; clicking a floor hotspot with the walk verb still walks to the clicked floor position. Spawns, hotspot approach points and scripted walk targets must all lie inside a walkable polygon.

| Spawn | Legacy source | Logical scene position `(x, y)` |
| --- | --- | --- |
| `spawn.home.hall.start` | `Form1.Image3` anchor `(4080 + 645/2, 3720 + 0.9*1245)` twips | `(588, 646)` |
| `spawn.home.hall.from-bedroom` | `Form1.Label7` walk target `VovX=940, VovY=5500` | `(126, 734)` |
| `spawn.home.hall.from-living` | `Form1.Label6` walk target `VovX=1300, VovY=5760` | `(174, 768)` |
| `spawn.home.hall.from-corridor` | `Form1.Label5` walk target `VovX=2500, VovY=3840` | `(334, 512)` |
| `spawn.home.bedroom.from-hall` | `Form2.Image3` anchor `(7200 + 645/2, 4320 + 0.9*1245)` twips | `(1004, 726)` |
| `spawn.home.living.from-hall` | `Form3.Image3` anchor `(6105 + 645/2, 2595 + 0.9*1245)` twips | `(858, 496)` |
| `spawn.home.corridor.from-hall` | `FORM4.Image3` anchor `(6240 + 645/2, 4560 + 0.9*1245)` twips | `(876, 758)` |
| `spawn.street.from-hall` | `FORM5.Image3` anchor `(5640 + 645/2, 2880 + 0.9*1245)` twips | `(796, 534)` |

The recovered overlay and in-room pickup asset keys from the asset recovery pass stay unchanged, map onto these logical rectangles (2 logical units per recovered source pixel), and are rendered at runtime as scene sprites through `SceneDefinition.Sprites` (see below): `scene.home.hall.wardrobe-open` covers the hallway open-wardrobe polygon, `scene.home.bedroom.lamp-on` covers the lamp control, `scene.home.living.door-open` covers the living-room door overlay control, `scene.home.corridor.toilet-open` covers `FORM4.Image1` at `(115, 141, 254, 468)`, and the `item.*.icon` keys are the mapped in-room pickup sprites for the bag, letter, hammer, wallet and key controls. Recovered source overlay and icon files keep their original pixel dimensions (`294x149`, `42x49`, `158x232`, `127x234`, `32x32`) and are stretched/fitted into their logical scene rectangles; runtime sizes are not derived from source image pixel dimensions. The presentation layer projects sprite visibility from the existing flags and hotspot visibility, and the Gum scene view renders the visible sprite rectangles above the background and below the hero.

#### Runtime scene sprites, animation and audio

`SceneDefinition.Sprites` declares generic scene-space overlays and pickup sprites (`SceneSpriteDefinition`: asset key, top-left position, width/height in logical scene units, optional `VisibleWhen` conditions, and an optional linked hotspot whose evaluated visibility also controls rendering). Act I uses this to bind the doubled logical placements:

| Scene | Sprite key | Logical placement `(x, y, w, h)` | Visibility |
| --- | --- | --- | --- |
| `scene.home.hall` | `scene.home.hall.wardrobe-open` | `(384, 208, 594, 306)` | `flag.hall.wardrobe.open` |
| `scene.home.hall` | `item.bag.icon` | `(656, 448, 64, 64)` | wardrobe open and `flag.bag.acquired` clear |
| `scene.home.hall` | `item.letter.icon` | `(672, 576, 64, 64)` | linked to `hotspot.hall.letter` visibility (hidden after take) |
| `scene.home.bedroom` | `scene.home.bedroom.lamp-on` | `(62, 188, 84, 98)` | `flag.bedroom.lamp.on` |
| `scene.home.bedroom` | `item.pencil.icon` | `(96, 496, 64, 64)` | linked to `hotspot.bedroom.pencil` visibility |
| `scene.home.bedroom` | `item.hammer.icon` | `(320, 496, 64, 64)` | linked to `hotspot.bedroom.hammer` visibility |
| `scene.home.living` | `scene.home.living.door-open` | `(746, 44, 316, 464)` | `flag.living.door.open` |
| `scene.home.living` | `item.wallet.icon` | `(400, 592, 64, 64)` | linked to `hotspot.living.wallet` visibility |
| `scene.home.living` | `item.key.icon` | `(970, 444, 64, 64)` | linked to `hotspot.living.key` visibility |
| `scene.home.corridor` | `scene.home.corridor.toilet-open` | `(115, 141, 254, 468)` | `flag.corridor.toilet.open` |
| `scene.bus-stop` | `scene.bus-stop.fence-drawing` | `(123, 278, 140, 214)` / `(811, 278, 140, 214)` | `flag.bus-stop.fence.left.drawn` / `flag.bus-stop.fence.right.drawn` |

Presentation projects only currently visible sprites, semantic hero animation state (`actor.hero.idle`, `actor.hero.walk.{left,right,up,down}`, or `actor.hero.idle.up` while an active sequence holds the hero idle facing up, rendered with the recovered back-to-viewer up frame `actor.hero.walk.up.3`) together with the ordered recovered frame keys (`actor.hero.idle` / `actor.hero.walk.<direction>.1..5`), Act/chapter ambience (`AudioCues.MusicHall` for Act I, `AudioCues.MusicStreet` for Act II), optional scene-level ambience overrides, the `AudioCues.MusicFailure` failure-ending cue, and the `AudioCues.Step` (`sfx.krok`) walking footstep cue. Chapter definitions own the Act soundtrack (`ChapterDefinition.AmbienceCue`); Act I home rooms inherit `music.hall` so walking between hall, bedroom, living room and corridor keeps the same track playing, and entering the street switches to Act II's `music.street`. `Vovachka.UI` remains renderer-neutral: it renders generic sprite rectangles at logical scene-space coordinates mapped 1:1 into the `1100x800` scene viewport on the base shell, cycles provided hero frames, lays out the logical `86x170` hero through `HeroSpriteLayout`, shows recovered icons on inventory items and toolbar verbs, and renders no debug hotspot labels. `ShellLayoutProjection` computes the letterboxed `1280x800` shell, `1100x800` scene viewport, `180x800` side rail, scene fit scale (1 on the base shell), and pointer mapping for non-base windows. Its transparent hotspot regions remain non-interactive/input-blocked so all scene clicks route through the background hit region to `SceneBinder.ClickViewport` and `SceneViewModel.ClickScenePoint` hit-testing, which resolves the visible hero actor before polygon-aware `FindHotspotAt` selection for target verbs/tools, while pure-walk selections fall through to hotspots and scene points (preserving the wardrobe U-shaped cutout and overlapping hotspot priority; hovering the hero with a target verb/tool suppresses the underlying hotspot cursor and refreshes when the hero moves or becomes hidden). The MonoGame host owns texture/audio file loading, renders the active cursor texture from the toolbar cursor key (overridden by a hovered hotspot's `CursorKey`, such as `cursor.pipe` on the open toilet seat) with a logical `64x64` footprint scaled by scene/shell scale and letterbox mapping, shows the standard system arrow when a blocking overlay/menu is open or the pointer is outside the scene viewport, loops music, and treats audio-device failures gracefully. Missing recovered textures are surfaced instead of falling back to generated placeholder art.

## 5. Items

Legacy inventory images map to stable item ids.

| Legacy `Sumk` image | Item id | Display key | Source / notes |
| --- | --- | --- | --- |
| `Image1` | `item.letter` | `item.letter.name` | Hallway letter; readable document |
| `Image2` | `item.hammer` | `item.hammer.name` | Bedroom; break windows, scare dog, self-harm |
| `Image3` | `item.wallet` | `item.wallet.name` | Living room; wallet starts with 150 money |
| `Image4` | `item.key` | `item.key.name` | Living room door; opens street door |
| `Image14` (old build) | `item.pencil` | `item.pencil.name` | Bedroom behind table; optional book and fence drawing |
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
| `item.sausage.sleeping-doctors` | `item.sausage.sleeping` + vitamins/aspirin, or `item.sausage.doctors` + sleeping pills | Both legacy booleans set; display prefers the sleeping name |

The legacy "Molotov cocktail" is a message-only rule when vitamins/aspirin are used on an already-doctor's sausage; it does not create a new item. Combinations are `Tool` + `InventoryItem` rules, not `ItemDefinition` data.

The old game also lets the key be used on the letter for a joke. That becomes a rule with a message and no state change.

Money is the wallet's item-scoped variable `variable.wallet.money`; the wallet starts with 150 once. Shops check affordability and subtract price from the wallet's item variable. The legacy aspirin button displays 48 but subtracts 38 (`Aptek.Command2_Click`); the rebuild should choose one price and keep the UI/data consistent. Recommended: 48, matching the label, unless preserving the bug is intentional.

### Actors

| Actor id | Scope | Notes |
| --- | --- | --- |
| `actor.hero` | Global | The player-controlled hero; always present in the current scene. |
| `actor.dog` | Chapter (`act3`) | Appears in `scene.village` and `scene.bekish.yard`; the same rules must work in both scenes. |
| `actor.policeman` | Chapter (`act2`) | Appears in street/shop/pharmacy scenes after an alarm; catch ends the game. |

Actors have an `ActorScope` and a scene placement. A chapter-scoped actor can be moved between scenes by a chapter/global sequence (`PlaceActor`/`MoveActor`), and rules can target `actor.dog` without naming a scene. Scene-bound actors are active only in their scene. This is how the legacy `Form11`/`Form12` dog and the `Form5`–`Form10` policeman are modelled without duplicating rules per scene.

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

Each purchase option has conditions `ItemVariableAtLeast(item.wallet, variable.wallet.money, price)` and `not HasItem(item)`; effects are `AddItemVariable(item.wallet, variable.wallet.money, -price)` and `GiveItem(item)`. Shop stock visibility derives from `not HasItem`. The legacy "not enough money" message becomes a condition fallback or a separate declined option.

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

A readable document dialogue with one text page and a single close button labelled by `document.grandfather-letter.close`; clicking that button ends the dialogue in one interaction. The text itself lives in `Vovachka.Localization`, keyed by `document.grandfather-letter`.

## 7. Chapters and progression

### Act I — "Непрыемныя навіны" (Unpleasant news)

- Start scene: `scene.home.hall`.
- Start state: no bag, no key, no wallet or wallet money, `flag.toilet.done = false`. A fresh Act I session starts with the grandfather-letter dialogue active (Act I chapter `StartEffects`); restored sessions clear startup events so loading a save never replays the letter.
- Core objectives:
  - Acquire the bag (`flag.bag.acquired`), which is required before taking the key, wallet, hammer and letter. The bag itself is taken immediately; the other pickups check it.
  - Acquire the key (required to leave) and the wallet with its 150 money (required for Act II purchases).
  - Use the toilet (`flag.toilet.done = true`); the street entry rule depends on it.
  - Optionally take the hammer, take the letter and read it.
- Exit condition: hero enters `scene.street` with the key and toilet done. The legacy timed "forgot key/toilet" checks become explicit entry rules.
- False endings: hammer self-harm (`ending.suicide`).

### Act II — "Апошнія прыгатаванні" (Final preparations)

- Start scene: `scene.street`.
- Available: street, shop exterior/interior, pharmacy exterior/interior, bus stop.
- Core objectives:
  - Buy or obtain items: sausage and sleeping pills for the dog, optionally bread (an extra ending line), vitamins/aspirin/moonshine, and the bus ticket.
  - Deal with the policeman if the alarm was triggered.
  - Buy a ticket to Varoni.
- Exit condition: board the correct bus. Wrong destination -> `ending.wrong-village`; policeman catch -> `ending.arrested`.
- The legacy toilet gate on street entry belongs here as an Act I/II boundary rule.
- Implementation status: Act II is rebuilt with the street, shop exterior/interior, pharmacy exterior/interior and bus stop scenes, shop/pharmacy/bus dialogues, hammer-breakable windows, alarm and policeman pursuit with moonshine disarm, the pharmacy glass/pills pickup, inventory variants (sleeping/doctor's/Molotov sausage) and the bus departure sequence. The shared renderer also draws the chapter-scoped non-hero actor (policeman) with recovered `actor.policeman.walk.*` frames and actor hit-testing.

### Act III — "Смярцельная бітва" (Deadly battle)

- Start scene: `scene.village`.
- Available: village, Bekish yard, grandfather yard.
- Core objectives:
  - Pick up `item.stick-nails`.
  - Manage the dog: sleep it with `item.sausage.sleeping` or scare it with the hammer, then kill it with `item.stick-nails` when close.
  - Enter `scene.grandfather.yard` with `flag.dog.dead = true`.
- Exit condition: win ending. If the dog catches the hero, the game ends with the `ending.dog-catch` failure ending and Game Over reason.
- Implementation status: Act III is rebuilt with the village, Bekish yard and grandfather yard scenes, the village bus arrival sequence (the hero stays hidden while the bus arrives and stops, appears on the road, then watches the bus leave), stick pickup, chapter-scoped dog visible in Bekish yard and pursuing across village/Bekish scenes after a 10-second delay, dog catch ending in the `ending.dog-catch` failure Game Over, sleeping-sausage and hammer dog responses with village 10-second / Bekish 20-second wake timers, stick kill while asleep, shared dog rules across both scenes, and the grandfather win sequence with the optional bread line. The Bekish yard chimney smoke cycles through the recovered `scene.bekish.yard.smoke.1..3` frames with the legacy blank frame on a 250 ms interval. The shared renderer draws the chapter-scoped dog with recovered `actor.dog.idle`, `actor.dog.approach.*` and `actor.dog.run.*` frames and actor hit-testing.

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

The scene connection table is the canonical topology. A connection owns source, target and spawn; a rule can gate it (for example with a tool) and call `NavigateScene(connectionId)`. Rules must not repeat the target/spawn. Scripted travel that has no connection uses `ChangeScene`/`NavigateTo`.

```text
Rule hall.exit.street
  match: scene.home.hall, hotspot.hall.exit.street, tool.item.key
  when: FlagClear(Flags.HallWardrobeOpen)
  effects: NavigateScene("connection.hall.street")
```

Simple doors use the connection's default interaction rule. Only exits that need a tool or extra condition get an explicit rule like `hall.exit.street`. Connection ids are namespaced as `connection.<from>.<to>` (for example `connection.hall.bedroom`). The "close the wardrobe first" refusal is a fallback rule for the same hotspot. The old game repeats this message in many handlers; the new game can define it once per scene or per connection.

### Hammer on self

```text
Rule self.hammer.hit1
  match: any scene, actor.hero, tool.item.hammer
  when: variable.hammer.hits == 0
  approach: Immediate
  effects:
    AddVariable("variable.hammer.hits", 1)
    PlaySound("sfx.hit")
    ShowMessage("self.hammer.hit1")

Rule self.hammer.hit2
  match: any scene, actor.hero, tool.item.hammer
  when: variable.hammer.hits == 1
  approach: Immediate
  effects:
    AddVariable("variable.hammer.hits", 1)
    PlaySound("sfx.hit")
    ShowMessage("self.hammer.hit2")

Rule self.hammer.hit3
  match: any scene, actor.hero, tool.item.hammer
  when: variable.hammer.hits == 2
  approach: Immediate
  effects:
    SetVariable("variable.hammer.hits", 3)
    PlaySound("sfx.hit")
    ShowMessage("self.hammer.death")
    EndGame("ending.suicide")
```

The three ordered rules replace the legacy `zdar` switch and keep its three distinct lines. A conditional effect can express the same thing, but ordered rules are simpler to read and test.

### Street toilet gate

Scene entry is a scene event, not a normal hotspot rule.

```text
SceneEvent street.enter
  scene: scene.street
  kind: Enter
  effects:
    Conditional(
      condition: FlagClear(Flags.ToiletDone),
      then: StartSequence("sequence.toilet-accident"),
      else: Conditional(
        condition: not HasItem(Items.Key),
        then: ShowMessage("street.forgot-key")))
```

The legacy game uses a 500 ms timer on street entry. The rebuild makes the entry event explicit and testable; if a short delay is desired for comic effect, put it in the sequence, not in the domain rule.

### Pharmacy glass and sleeping pills

```text
Rule pharmacy.glass.break
  match: scene.pharmacy.interior, hotspot.pharmacy.glass, tool.item.hammer
  approach: Immediate
  effects:
    SetFlag("flag.pharmacy.glass.broken")
    SetFlag("flag.pharmacy.alarm")
    PlaySound("sfx.glass")
    ShowMessage("pharmacy.alarm")
    StartSequence("sequence.policeman-arrives")

Rule pharmacy.pills.take
  match: scene.pharmacy.interior, hotspot.pharmacy.pills, verb.use
  when: FlagSet(Flags.PharmacyGlassBroken)
  approach: WalkThenApply
  effects:
    GiveItem("item.sleeping-pills")
    HideHotspot("hotspot.pharmacy.pills")
    ShowMessage("pharmacy.pills.taken")
```

This is deliberate: the legacy handler walks to the cabinet and only adds the pills on arrival (`Form9.Timer7`). The engine models that as `WalkThenApply`, not as a hand use that gives the item instantly. The alarm/policeman sequence is game content.

### Dog encounter

```text
Rule dog.sausage
  match: any scene, actor.dog, tool.item.sausage.sleeping
  approach: Immediate
  effects:
    RemoveItem("item.sausage.sleeping")
    StartSequence("sequence.dog-sleeps")

Rule dog.stick
  match: any scene, actor.dog, tool.item.stick-nails
  when: dog is close             # a game-specific condition/sequence flag
  approach: WalkThenApply
  effects:
    SetFlag("flag.dog.dead")
    PlaySound("sfx.dog-hit")
    ShowMessage("dog.dead")
    StartSequence("sequence.dog-death")

Rule dog.hammer
  match: any scene, actor.dog, tool.item.hammer
  approach: Immediate
  effects:
    RemoveItem("item.hammer")
    ShowMessage("dog.hammer")
    StartSequence("sequence.dog-retreat")
```

The dog is a chapter-scoped actor, so the same rules cover `scene.village` (`Form11.Timer14`) and `scene.bekish.yard` (`Form12.Timer8`). "Dog is close" is a game-specific condition driven by the dog approach sequence, or the sequence can enable a temporary rule/hotspot. Do not put dog timers in the engine. If the dog catches the hero, the game calls `EndGame(ending.dog-catch)`, like the other failure endings.

### Grandfather ending

```text
SceneEvent grandfather.enter
  scene: scene.grandfather.yard
  kind: Enter
  when: FlagSet(Flags.DogDead)
  effects: StartSequence("sequence.ending-win")
```

The legacy `Form13.Form_Paint` starts `Timer4` if `Form12.zdoh = 1`; the rebuild uses an explicit scene-entry event and sequence.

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
│   │   ├── policeman-arrives.json
│   │   ├── dog-chase.json
│   │   ├── bus-ride.json
│   │   └── ending-win.json
│   └── chapters/
│       ├── act1.json
│       ├── act2.json
│       └── act3.json
├── Persistence/
│   ├── ISaveStore.cs
│   ├── QuestLoadResult.cs
│   ├── SaveSlotInfo.cs
│   └── SaveSlotMetadata.cs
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
| Form-embedded FRX character frames | Hero/policeman/dog animation assets |
| `GUKI/*.WAV` | Audio cue ids (`sfx.door`, `sfx.glass`, `sfx.dog`, etc.) |
| `MUSIC/*.MID` | Music cue ids (`music.hall`, `music.street`, `music.village`, `music.death`) |
| Hardcoded `MsgBox` strings | Localization keys in `Vovachka.Localization` |
| `DEDLIST` text | `document.grandfather-letter` |
| `Krama`/`Aptek`/`Pryp` captions | Dialogue option text keys |
| Form positions and sizes | Scene-space hotspot shapes and walk areas |

Do not copy old form code or FRX layout data mechanically. Use the art and the behaviour, and author clean content.

## 11. Intentional changes from the original

These are gameplay/quality decisions, not accidental deviations:

- Replace modal `MsgBox` with a non-blocking inline side-rail event feed whose transient entries expire automatically.
- Replace the 500 ms street toilet timer with an explicit scene-entry event/sequence.
- Replace "icon visibility" with inventory and flags.
- Replace the global `zdar` counter with `variable.hammer.hits` and three ordered self-hammer rules with distinct lines.
- Replace `Kuded` with a named destination flag and a chapter transition.
- Replace `Sumk.time1..9` timer freezing with a paused game clock while inventory/dialogue is open.
- End the game with the `ending.dog-catch` failure ending on a dog catch, matching the other Game Over reasons instead of reloading Act III.
- Save active sequence id/step so mid-sequence saves work; do not disable saving during the policeman/dog hazards.
- Treat the old speed slider as a host-side `delta` multiplier; the engine remains deterministic.
- Fix the swapped save-slot labels and the wrong wardrobe control reference.
- Decide the aspirin price once: 48, matching the visible price and charge.
- Decide the moonshine price once: 30, matching the shopkeeper's personal-bottle offer and label.
- Act II hazard sequences (alarm delay and pursuit) are non-blocking sequences (`LocksInput = false`) so the hero can keep moving and use moonshine while they run; all other sequences remain input-blocking. Pursuit uses straight-line movement clipped to walkable geometry (no pathfinding), so a pursuer blocked by geometry waits in place while the sequence stays active until capture, cancellation, or alarm disarm.
- Restore the `Form2.Label7` `klm = 14` book-drawing branch with the recovered old-build pencil item (`item.pencil`); it is optional side content and does not gate Act I progression, and the fence drawing uses both sides of the bus-stop fence with `GRAF/NADPIS.GIF`.
- Keep the 2015 prototype's localization intent, not its architecture.

## 12. Tests

`Vovachka.Game` should have content-level tests:

- **Reachability**: all 13 scenes (legacy rooms) reachable from `act1` start; each chapter has a path to the next.
- **Scene graph**: every connection target scene and spawn exists, every connection is intentional, one-way links are explicit, and no scene is orphaned.
- **Navigation**: locked doors/map exits return the expected fallback; the bus travel transition reaches Act III or the wrong-destination ending as appropriate.
- **Item coverage**: every item has at least one source and a use or a documented red-herring status; every combination rule produces an existing item.
- **Rule coverage**: every hotspot has look/use fallbacks; every exit has a target and spawn; no rule references an unknown id.
- **Walkthroughs**: a headless Act I/II/III scripted walkthrough reaches the win ending; each failure ending is reachable intentionally.
- **Save round-trip**: save at representative points in each act, including during a chapter/global sequence; load and complete.
- **Save slots/store**: `SaveSlotInfo` metadata/titles derived from the snapshot and chapter/scene; `ISaveStore` contract with an in-memory double.
- **Sequence scope**: scene-bound sequences cancel on scene change; chapter/global hazards (policeman, dog) survive; the dog rules work in both village scenes.
- **Localization**: every text key emitted by rules/dialogues exists in `Vovachka.Localization`.
- **Architecture**: `Vovachka.Game` references only `Sanet.Quest` (and the approved localization leaf if needed), never UI, MonoGame, Gum, Avalonia or MVVM.
