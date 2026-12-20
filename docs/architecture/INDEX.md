# Architecture Documentation Index

Architectural decisions for the Vovachka rebuild: what the legacy game does, how the reusable engine should model it, how the game-specific content is organised, and where each responsibility belongs.

## Legacy analysis

| Document | Summary |
|----------|---------|
| [legacy-vb6-analysis.md](legacy-vb6-analysis.md) | Source-level review of the 1998 VB6 game: forms, globals, verbs, walking, interaction handlers, inventory, shops, saves, audio, act flow, puzzles, hazards, and the behaviours to preserve or drop |

## Game content

| Document | Summary |
|----------|---------|
| [vovachka-game-content-model.md](vovachka-game-content-model.md) | Concrete mapping of the legacy game to `Vovachka.Game`: scenes (legacy rooms), scene connections and navigation, items, shops, dialogues, flags, chapters, endings, rule catalogue, content layout, asset recovery, and intentional changes |

## Engine and boundaries

| Document | Summary |
|----------|---------|
| [sanet-quest-engine-design.md](sanet-quest-engine-design.md) | Design of the reusable `Sanet.Quest` engine (formerly `Sanet.PointAndClick`): generic scene definitions, scene graph/navigation, scene events, state, interaction rules, conditions/effects, walk-then-act and input lock, pause, inventory, movement, scoped sequences, dialogue, chapters/checkpoints, state snapshots, presentation contract, extension points, and testing |
| [engine-game-responsibility-split.md](engine-game-responsibility-split.md) | Decision matrix and worked examples for splitting legacy behaviour between `Sanet.Quest` and `Vovachka.Game`, including scene navigation, state ownership, localization, audio, save/load, chapter transitions, architecture tests, and migration order |
