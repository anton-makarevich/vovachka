# Vovachka.UI Agent Guidance

Scope: `src/Vovachka.UI` (Gum UI layer). Root repository rules in `AGENTS.md` and the
architecture boundaries in `README.md` still apply.

## Gum skills

Use the repo-local Gum skills when adding or changing Gum controls, layout, or styling:

- `gum-overview` — start here for Forms vs raw visuals and code-only usage.
- `gum-forms-controls` — Forms controls, `AddChild`/`RemoveChild`, `IsVisible`, states/categories,
  and WPF-convention pitfalls.
- `gum-layout` — `X`/`Y`/`Width`/`Height` units, origins, `Anchor`/`Dock`, and stacking.
- `gum-styling` — state/category concepts and general Gum styling guidance. Its
  `Gum.Forms.DefaultVisuals.V3`, `Styling.ActiveStyle`, and cast `*Visual` examples require
  renderer packages that are not in `Vovachka.UI`'s dependency closure; in this project style
  through local constants in `Styles/UiStyles.cs` and `Styles/UiPalette.cs` instead.

The skills are vendored in `skills/gum-*` and installed into `.agents/skills` and
`.claude/skills` by `mise run install-skills`.

## Code-only Gum mode

`Vovachka.UI` builds all UI in C# with Gum Forms controls (`Panel`, `Label`, `Button`,
`ToggleButton`, `StackPanel`, `Image`, Gum `DataTypes` units, `Anchor`, stacks). There are no
`.gumx`/`.gusx`/`.gucx`/`.gutx` files and no Gum theme package; styling is local constants in
`Styles/UiStyles.cs` and `Styles/UiPalette.cs`.

The following upstream Gum skills do **not** apply here and are intentionally not installed:

- `gum-file-format` — no Gum XML project or element files.
- `gumcli` — no `.gumx` project for `gumcli` to drive.
- `gum-theming` — no Gum theme packages; use the game's own palette/styles.

## Layer reminders

Keep this project to Gum layout, components, screens, and bindings only: screens derive from
`Sanet.MVVM.Views.Gum` `BaseView<TViewModel>` with explicit `IGumViewLifecycle` attach/detach,
and game rules/engine mutation stay in lower layers. Consult the `sanet-mvvm` skill before
changing bindings, view-model wiring, or navigation.
