# Legacy VB6 Game Analysis

This document records what the 1998 Visual Basic 6 game does and how its logic is implemented. It is the source-behaviour reference for the rebuild. It is deliberately descriptive: the target design is in [sanet-quest-engine-design.md](sanet-quest-engine-design.md), the concrete game content is in [vovachka-game-content-model.md](vovachka-game-content-model.md), and the boundary decisions are in [engine-game-responsibility-split.md](engine-game-responsibility-split.md).

Terminology: the legacy game's rooms are one kind of scene in the target engine. This document uses "room" for the old VB forms; the engine and game documents use "scene" for the generic concept.

Source location: `references/Old/Vovachka` (read-only).

## 1. Source inventory

| Source | Role | Rebuild meaning |
| --- | --- | --- |
| `intro.frm` | Splash screen, DirectSound/DirectMusic bootstrap, global state holder | Startup flow, audio adapters, global session state (must be removed from a form) |
| `MAIN.FRM` | Tool window with verb buttons, inventory, options, exit | Verb toolbar and inventory entry point |
| `Form1.frm` … `Form13.frm` | 13 room screens; each is view, controller, animation player and state store | 13 target scenes (legacy rooms) |
| `Sumk.frm` | Inventory grid, item descriptions, item combinations | Inventory model and combination rules |
| `Opt.frm` | New game, save, load, exit, music/volume/speed options | Main menu, options, save/load entry points |
| `Zaho.frm`, `Zagr.frm` | Save and load slots using the Windows registry | Save/load UI behind a game-level save-store port |
| `Zagr1.frm`, `Zagr2.frm`, `Zagr3.frm` | Act I/II/III splash and form-loading gates | Chapter transitions |
| `Krama.frm` | Shopkeeper modal "dialogue" with fixed purchase buttons | Data-driven shop dialogue |
| `Aptek.frm` | Pharmacist modal "dialogue" with fixed purchase buttons | Data-driven shop dialogue |
| `PRYP.FRM` | Bus ticket destination modal "dialogue" | Data-driven choice dialogue |
| `DEDLIST.FRM` | Letter text window | Readable document |
| `MODULE1.BAS` | Empty module | No counterpart needed |
| `DATA/*.FRX` | Embedded form images and cursors | Art recovery only |
| `GRAF/` | Room backgrounds, item icons, cursors, character frames | Content recovery |
| `GUKI/` | WAV sound effects | Audio cue assets |
| `MUSIC/` | MIDI music tracks | Music cue assets |

The VB project (`ВОВАЧКА.VBP`) starts at `intro`, references DirectX 7 for Visual Basic, and loads every form listed above.

## 2. Runtime model

The old game has no layers. Every screen is a VB form that owns its background, clickable labels/images, timers, character frames and local flags. Cross-screen state lives on the `intro` form and on the `Sumk` and `Opt` forms. A "scene" is whichever form is visible; room transitions are `FormX.Show` / `Me.Hide`.

The important consequences:

- Interaction, rendering, animation, audio, persistence and puzzle rules are interleaved in form event handlers.
- State is stored in whatever is convenient: integer globals, control visibility, control picture assignments, timer enablement, registry keys.
- There is no explicit world model, no scene graph, no command/effect model and no save schema.
- All feedback is a modal `MsgBox`; gameplay stops while the message is open.
- Windows-only APIs (DirectX 7, registry, `App.Path`) are used directly.

## 3. Verb and cursor model

The active verb is the integer global `intro.klm`. The selected inventory item is `intro.klm2`.

| `klm` | Meaning | Entry point |
| --- | --- | --- |
| `0` | Unset / bug state | Occasional accidental assignment |
| `1` | Walk (`Naga` / leg cursor) | `Main.Command1` |
| `2` | Use hand / take / touch (`ruka`) | `Main.Command2` |
| `3` | Look (`Voka` / eye cursor) | `Main.Command3` |
| `4` | Use hammer | `Sumk.Image2` |
| `5` | Use key | `Sumk.Image4` |
| `6` | Use bread or baton | `Sumk.Image5` / `Sumk.Image6` |
| `7` | Use milk | `Sumk.Image7` |
| `8` | Use cola | `Sumk.Image8` |
| `9` | Use sausage | `Sumk.Image9` |
| `10` | Use moonshine | `Sumk.Image10` |
| `11` | Use vitamins | `Sumk.Image11` |
| `12` | Use aspirin | `Sumk.Image12` |
| `13` | Use sleeping pills | `Sumk.Image13` |
| `14` | Use pencil (`Сашкаў аловак`) | Old-build `Sumk.Image14`; draws in Sashka's book via `Form2.Label7` |
| `15` | Use stick with nails | `Sumk.Image15` |
| `20` | Input locked while walking or during a cutscene | Any walking sequence |

`Main.Voka/Naga/ruka/Prad` set `klm`, set the cursor picture on the current form (selected by `intro.fnam`) and refocus the form. Every room form has the same `Form_KeyPress` mapping: keys `1`–`6` select look, use, walk, use item, inventory and options.

The `klm` value is overloaded: it means both "active verb" and "active item". This is why every hotspot handler contains a `Select Case intro.klm` with branches for `1`, `2`, `3`, and item numbers.

## 4. Room and object model

A room is a full-screen form with a background picture and a stack of transparent labels/images placed over it. A "hotspot" is whichever control receives the click. There is no shape list, no layers, no collision geometry and no room graph.

Object state is usually control state:

- A picked-up item is hidden on the room form and its icon is made visible in `Sumk`.
- An opened wardrobe is a hidden picture box made visible.
- An acquired key is an image hidden from a wardrobe and shown in the inventory.
- A killed dog is `Form12.zdoh = 1`.
- The lamp is `Form2.Image2.Visible`.
- A broken window is an image made visible plus a timer chain.

Movement is a click-to-walk animation, not a navigation model:

- `VovX` / `VovY` hold the target pixel.
- `Timer2` moves the hero image horizontally by 100 px per tick.
- `Timer3` moves it vertically by 60 px per tick.
- `intro.cnum` cycles 0–4 to choose one of five animation frames; horizontal and vertical movement have separate frame sets, and frame 21 is the idle pose.
- Frame 4 of each cycle plays the `krok.wav` step sound.
- `klm = 20` blocks input until arrival.
- Arrival fires a room-specific timer (`Timer4` … `Timer9`) that performs the pending action: pick up, open, transition, start a cutscene.

All rooms duplicate this code. The global `cnum` is shared by all rooms, so leaving a room mid-step can desynchronise another room's animation. The walk loop also has no walkable-area test; only each room's floor control has a `MouseDown` handler that initiates walking, while wall/ceiling/furniture controls do not set a walk target. The rebuild keeps the floor art as precise walkable polygons and rejects walk clicks outside them; it is still built from single-screen rooms.

## 5. Interaction model

A hotspot handler is a `Select Case intro.klm` followed by calls to `MsgBox`, control mutations, sound playback, timer starts or form transitions. Typical branches:

- **Look**: one or more flavour messages keyed only by the hotspot.
- **Use hand**: take an item, open/close something, or print a refusal line.
- **Walk**: set `VovX/VovY`, enable walking, then a timer performs the transition.
- **Use item**: check a specific item id, mutate state, often consume the item, sometimes start a sequence.

There is no rule table, priority, condition object or effect object. Rules are encoded in `If`/`Select Case` nests. The same item id is re-tested in many rooms, so item behaviour is scattered.

Default responses are hardcoded. For example, almost every room's self-image handles hammer use, look, hand use and key use in the same way, which is why the same suicide and "what did I unlock?" jokes recur in Forms 1–13.

## 6. Inventory and item combinations

`Sumk.frm` is both the inventory view and the item-combination engine.

- The grid contains `Image1` … `Image13`, `Image15`, and `Image16` (a cursor copy of the stick icon). `Image14` is absent.
- `curs` selects the inventory cursor: `1` = look, `2` = use item on another item, and then the selected item number.
- Selecting an item writes its use id to `intro.klm2`, copies its picture to `Main.Command7`, and sets `rech = 1` so that closing the bag activates the item cursor.
- `son`, `doc`, `time1` … `time9`, and `grosh` hold game state inside the inventory form.
- `time1` … `time9` are a workaround: when the bag opens, room timers are recorded and disabled; closing the bag restores them. This freezes animations and cutscenes while the inventory is open.

Combination rules are hardcoded in `Sumk.ImageX_Click`:

- Sleeping pills (`13`) + sausage (`9`) -> sleeping sausage (`son = 1`).
- Vitamins (`11`) or aspirin (`12`) + sausage (`9`) -> "doctor's sausage" (`doc = 1`).
- `son` and `doc` are independent booleans, so a sausage can be both sleeping and doctor's. The look text prefers the sleeping name. Adding vitamins/aspirin after `doc = 1` prints the "Molotov cocktail" joke but does not create a new item.
- Key (`4`) used on the letter (`1`) prints a joke but does not change state.
- Bread/baton used on itself or another item prints a refusal.

There is no item ownership abstraction: an item is "owned" if its inventory image is visible. Consuming an item hides the image and often clears the cursor manually.

## 7. Global and per-room state

### Cross-game globals on `intro`

| Field | Meaning |
| --- | --- |
| `klm` | Active verb/item id |
| `klm2` | Active inventory item id |
| `fnam` | Current room form number (1–13) |
| `cnum` | Walk animation frame counter |
| `zdar` | Number of times the hero hit himself with the hammer |
| `score` | Score; persisted by saves and reset to zero on a new game, but never incremented in the recovered legacy source or binaries |
| `scau` | Toilet completed |
| `osumk` | Bag acquired |
| `Timer2` | Music restart/stop timer |

### Room-local state

| Room | State |
| --- | --- |
| `Form1` | `dver` (wardrobe open), `VovX`/`VovY`, item images |
| `Form2` | `mal` (drew in a book), lamp image; old build also has `Image4` pencil pickup and `Timer6` |
| `Form3` | Door overlay and item images |
| `Form4` | Toilet sequence, `scau` |
| `Form5`–`Form10` | Alarm/policeman timers and images, window images, shop goods, bus animation |
| `Form10` | `Kuded` bus destination |
| `Form11`/`Form12` | Dog chase state, `Form12.zdoh` (dog killed), smoke animation |
| `Form13` | Ending trigger based on `Form12.zdoh` |

### Inventory form state

| Field | Meaning |
| --- | --- |
| `curs` | Inventory cursor mode / selected item |
| `son` | Sausage contains sleeping pills |
| `doc` | Sausage contains vitamins/aspirin |
| `grosh` | Money |
| `time1` … `time9` | Saved room-timer enablement while the bag is open |

## 8. Act and scene flow

| Act | Entry | Available forms | Contents |
| --- | --- | --- | --- |
| Act I | `Zagr1` -> `Form1` | 1–4 | Flat: hallway, bedroom, living room, corridor/bath/toilet/kitchen |
| Act II | `Zagr2` -> `Form5` | 5–10 + shop/pharmacy/bus modals | Street, shop and pharmacy exteriors/interiors, bus stop |
| Act III | `Zagr3` -> `Form11` | 11–13 | Village, Bekish yard, grandfather's yard |

Flow details:

1. **New game**: `Opt.Command1` resets progress, unloads leftover forms, shows `Zagr1`, then `Zagr1.Form_Unload` loads Forms 1–4, `Main` and `Sumk`, and shows `Form1`.
2. **Act I -> Act II**: use the key on the hallway street door. It walks to the door, then `Form1.Timer9` loads `Zagr2`, which unloads Act I forms, hides the key icon (`Sumk.Image4`), and loads Forms 5–10 plus `Krama`, `Aptek` and `Pryp`. The later street timer joke refers to the key left in the lock.
3. **Act II -> Act III**: buy a bus ticket in `Pryp`, watch the bus animation in `Form10`, then `Zagr3` loads Forms 11–13. The destination flag decides whether the player reaches the village or dies.
4. **Endings**: `Opt.Unall`, `Opt.Unall2` and `Opt.Unall3` unload the forms of the current act and show `Opt` with `Ispl = 0`.
5. **Dog death/restart**: if the dog catches the player in Act III, `Form11`/`Form12` shows "gatou" and reloads `Zagr3`, restarting the act rather than ending the game.

### Legacy room connectivity

The forms connect as follows. Every transition is triggered by a click/walk hotspot, and several require a bag or key.

| From | To | Legacy trigger |
| --- | --- | --- |
| `Form1` hallway | `Form2` bedroom | `Label7` walk to door, `Timer8` -> `Form2.Show` |
| `Form1` hallway | `Form3` living room | `Label6` walk to door, `Timer5` -> `Form3.Show` |
| `Form1` hallway | `Form4` corridor | `Label5` walk to door, `Timer4` -> `Form4.Show` |
| `Form1` hallway | `Form5` street (Act II) | `Label4` with key (`klm = 5`), `Timer9` -> `Zagr2` -> `Form5` |
| `Form2` bedroom | `Form1` hallway | `Label5` walk to door, `Timer4` -> `Form1.Show` |
| `Form3` living room | `Form1` hallway | `Label1` walk to door, `Timer1` -> `Form1.Show` |
| `Form4` corridor | `Form1` hallway | `Label1` walk to door, `Timer1` -> `Form1.Show` |
| `Form5` street | `Form6` shop exterior | `Label11` walk right, `Timer6` -> `Form6.Show` |
| `Form5` street | `Form10` bus stop | `Label12` walk left, `Timer7` -> `Form10.Show` |
| `Form6` shop exterior | `Form5` street | `Label3` walk left, `Timer1` -> `Form5.Show` |
| `Form6` shop exterior | `Form7` pharmacy exterior | `Label11` walk right, `Timer6` -> `Form7.Show` |
| `Form6` shop exterior | `Form8` shop interior | `Label9` walk to entrance, `Timer7` -> `Form8.Show` |
| `Form7` pharmacy exterior | `Form6` shop exterior | `Label6` walk left, `Timer1` -> `Form6.Show` |
| `Form7` pharmacy exterior | `Form9` pharmacy interior | `Label3` walk to entrance, `Timer6` -> `Form9.Show` |
| `Form8` shop interior | `Form6` shop exterior | `Label6` walk to exit, `Timer1` -> `Form6.Show` |
| `Form9` pharmacy interior | `Form7` pharmacy exterior | `Label2` walk to exit, `Timer1` -> `Form7.Show` |
| `Form10` bus stop | `Form5` street | `Label6` walk right, `Timer1` -> `Form5.Show` |
| `Form11` village | `Form12` Bekish yard | `Label2` walk right, `Timer9` -> `Form12.Show` |
| `Form11` village | `Form13` grandfather yard | `Label3` walk left, `Timer11` -> `Form13.Show` |
| `Form12` Bekish yard | `Form11` village | `Label9` walk left, `Timer1` -> `Form11.Show` |
| `Form13` grandfather yard | `Form11` village | `Label16` walk right, `Timer1` -> `Form11.Show` |

`Form3.Label8`/`Label9` open and close a door overlay inside the living room; they are not a scene transition. `Form4`'s bath, toilet and kitchen are local hotspots, not separate scenes.

## 9. Puzzle and hazard catalogue

### Act I

| Puzzle/state | Implementation |
| --- | --- |
| Take the bag | Hallway bag is inside the wardrobe; using it immediately sets `osumk = 1`, enables the inventory button and hides it |
| Take the letter | Hallway letter; requires bag and closed wardrobe; walking then `Timer6` gives the letter; reading it opens `Dedlist` |
| Open/close wardrobe | Hallway label toggles `dver` and the wardrobe overlay; while open, most movement exits refuse with "close the wardrobe first" |
| Get the hammer | Bedroom hammer; requires bag (`intro.osumk`); walking then `Timer1` adds it |
| Get the key | Living-room door; requires bag (`Form3.Image1_Click` checks `intro.osumk`); walking then `Timer5` adds it |
| Get the wallet/money | Living-room wallet; requires bag (`Form3.Image2_Click` checks `intro.osumk`); walking then `Timer6` adds it and sets `grosh = 150` |
| Light the lamp | Bedroom switch; a timed walk turns on a lamp image and prints a joke |
| Use the toilet | Corridor toilet; a door-walk sequence sets `scau = 1` and prints "now I can go" |
| Leave for the street | Hallway street door needs the key (`klm = 5`); entering the street starts Act II |
| Read the letter | `Dedlist` text window |
| Hit yourself with the hammer | Self hotspot with hammer: first two hits increment `zdar`, third triggers the suicide ending |
| Pencil side quest (old build) | `ВОВАЧКА_old.EXE` still contains `Form2.Image4` (look: "Аловак заваліўся за стол", missing-bag refusal, walk to `VovX=1200, VovY=4320` then `Timer6` adds `Sumk.Image14`), `Sumk.Image14` ("Сашкаў аловак") and the `Form2.Label7` `klm = 14` book-drawing branch. The final source removed the controls and commented out `Timer6`. |
| Draw in the book | Old-build pencil (`klm = 14`) on `Form2.Label7`: first use prints "Я намаляваў Сашку у яго ж кніжцы, гы-гы-гы" and sets `mal = 1`; repeated use prints "Хопіць займацца ерундой". Restored in the rebuild as optional side content (`flag.bedroom.book.drawn`). |

The bag check (`intro.osumk`) is present in the key, wallet, hammer, letter and old-build pencil handlers; the bag itself is taken immediately. This is easy to miss because the key and wallet handlers look like ordinary pickups.

### Act II

| Puzzle/state | Implementation |
| --- | --- |
| Shop purchases | `Krama` buttons check `Sumk.grosh`, subtract price, hide the shop image, show the inventory icon, disable the button |
| Shop price mismatches | `Krama.Command5` (moonshine) displays "38р." but charges 30; `Aptek.Command2` (aspirin) displays "48р." but charges 38 |
| Pharmacy purchases | `Aptek` buttons do the same for vitamins and aspirin; sleeping pills are "prescription only" |
| Sleeping pills | Break the pharmacy glass with the hammer; alarm starts, pharmacist shouts, policeman arrives; after walking away, `Timer7` adds the pills |
| Break a window | Hammer on street/shop/pharmacy windows; alarm, policeman spawn, chase; some windows set room-specific images |
| Deal with the policeman | Use moonshine on the policeman -> he leaves; if he reaches the player -> 15-day arrest ending |
| Pencil on the clean bus-stop fence | The old build's pencil item can be carried to Act II; the rebuild maps its optional fence-drawing behaviour to both sides of the clean bus-stop fence (`Form10.Image2` on the right and `Form10.Image4`/left fence sections on the left), showing `GRAF/NADPIS.GIF` as the fence drawing overlays (`flag.bus-stop.fence.left.drawn` / `flag.bus-stop.fence.right.drawn`) and awarding 5 points for the first side and 10 for the second regardless of order. The street's narrow fence already carries Vasya's baked-in inscription, so it is not the drawing target. |
| Milk/cola red herrings | Using milk or cola on yourself on the street destroys the item with a joke |
| Buy a bus ticket | `Pryp` offers Savichi (56), Varoni (54), Poci (52); only Varoni reaches Act III |
| Wrong destination | `Kuded = 2` triggers the "unknown village until 2064" death after the bus ride |
| Toilet gate | `Form5.Timer1` fires on street entry; if `scau = 0`, the "you wet yourself" ending occurs; otherwise a joke about leaving the key in the lock |

### Act III

| Puzzle/state | Implementation |
| --- | --- |
| Pick up the stick | `Form11.Image2` -> `Sumk.Image15`; the stick is the dog-killing weapon |
| Village navigation | `Form11` connects to `Form12` (Bekish) and `Form13` (grandfather) |
| Dog chase | `Form12` starts the dog approaching from the right; `Form11` can also show the dog; reaching the player reloads Act III |
| Sausage strategy | Use sleeping sausage (`9`, `son = 1`) on the dog -> it sleeps temporarily, then wakes after a timer (`Timer14` in `Form11`, `Timer8` in `Form12`) |
| Stick strategy | Use the stick (`15`) when the dog is close (`Timer8`/`Timer14` window) -> dog dies, `zdoh = 1` |
| Hammer strategy | Use the hammer (`4`) on the dog -> it retreats and the hammer is consumed |
| Ending | Enter `Form13` with `Form12.zdoh = 1`; `Timer4` shows the grandparents and the win message |

## 10. Save/load implementation

`Zaho` and `Zagr` use `SaveSetting` / `GetSetting` under `App.Title`, with keys `slot1`, `slot2`, `slot3`, and an `Auto` group.

A save captures:

- Current room number (`fnam`), hero position (`Vx`, `Vy`).
- Active verb/item (`klm`, `klm2`).
- Global flags (`sumk`, `scau`, `zdar`, `score`).
- Money (`grosh`), music/volume/speed settings.
- Per-room flags and item visibility: wardrobe (`dver`), lamp, letter, hammer, wallet, key, windows, policeman, goods, purchases, etc.

It does not capture:

- A schema or version.
- `Form12.zdoh`, so the Act III dog-kill state cannot round-trip.
- Complete per-room state for every room; the save code is repeated per current room and only records the subset relevant to that case.
- Shop button enablement directly; it is inferred from item visibility on load.
- Any validation of slot data or corruption.

Known defects worth preserving as "do not copy":

- Slot labels are swapped: clicking label 1 saves `slot2`, clicking label 2 saves `slot1`.
- Wardrobe state is read from `Form3.Picture1` while the actual hallway wardrobe is `Form1.Picture1`; the saved `dver` value is therefore unreliable.
- Act III save/load uses a reduced common routine and does not restore dog state.
- Save data is a bag of strings in the registry, with no migration path between versions.
- `LoadCommon2` restores some goods by inference; a missing icon can mean "not bought" or "not implemented".

## 11. Audio and presentation

- MIDI tracks: `1.mid` in the hallway, `2.mid` on the street, `3.mid` in the village, `5.mid` for death/endings. `4.mid` is not referenced by the forms.
- WAV cues: `bol` (hit), `dver` (door), `krok` (step), `item` (pickup), `tual` (toilet), `ment` (policeman shout), `akno` (glass), `mkrok` (policeman step), `alarm` (looping alarm), `aede` (bus engine), `astop` (bus stop), `suka`/`sukaa`/`sukaz`/`sukar` (dog).
- Music is restarted/stopped by `intro.Timer2`; volume comes from `Opt.Slider2`.
- Graphics are room backgrounds (`GRAF/FORM*.JPG`), item icons (`GRAF/*.ICO`), character frames embedded in the forms, and cursors.
- Text is hardcoded Belarusian/Russian in the form handlers. The 2015 prototype already had English/Russian/Belarusian text, so the rebuild must treat text as localized keys from day one.

## 12. Behaviour to preserve, and behaviour to drop

Preserve:

- First-person, deadpan narrator responses and the joke tone.
- The four input modes: walk, hand/use, look, use inventory item.
- Inventory item cursor, item-on-world and item-on-item interactions.
- The 13 rooms, their connectivity, puzzles, shops, bus destination choice, dog encounter and endings.
- Act structure and the three splash transitions.
- Sound cues, music per act and the alarm/policeman and dog hazards.
- Save slots and the ability to resume mid-act.

Drop or redesign:

- Forms as scenes, `intro` as a global object, `klm` as an overloaded verb/item integer, and `fnam` as a room id.
- Control visibility as domain state and timers as game logic.
- Per-room duplicated walk code, `cnum` as a global animation counter, and pixel targets.
- Modal `MsgBox` as the only feedback channel.
- Windows registry saves, DirectX 7, `App.Path`, and form load/unload order as lifecycle.
- The broken save assumptions and dead branches listed above.

## 13. What the rebuild must make explicit

The legacy game has implicit concepts that the new architecture must name:

| Implicit legacy concept | Explicit rebuild concept |
| --- | --- |
| "I am in Form7" | Current room id in quest state |
| "The wardrobe is open" | A named flag or variable |
| "The letter image is hidden" | Inventory/ownership and world object state |
| "The hammer is selected" | Active tool (`ItemId`) in the interaction request |
| "This is a look click" | `VerbId`/interaction request |
| "This message is shown" | Message outcome with a text key |
| "Wait for the walk timer" | Movement completion event/sequence step |
| "The alarm is on" | A hazard/pursuit sequence in game state |
| "The dog is dead" | A named flag and an ending condition |
| "slot2 contains the game" | Versioned engine save snapshot behind game-level `ISaveStore` |
| "Act II forms were loaded" | Chapter definition and chapter transition |

These mappings are the basis of the split described in the next documents.
