---
name: gum-overview
description: "What Gum is and how a Gum project is wired — file types, Forms vs raw visuals, the three usage modes, project setup, and the content-copy rule. Start here. Triggers: adding Gum, GumService, .gumx, \"how do I use Gum\"."
metadata:
  upstream: vchelaru/Gum
  source: https://github.com/vchelaru/Gum/blob/9ede3c8d00470fdb766978663c29af9da4f9e29e/gum-skills/gum-overview/SKILL.md
  license: MIT
  license_file: LICENSE
---

# Gum Overview

> **Vovachka local copy:** this repository uses Gum in code-only mode (no `.gumx`/
> `.gusx`/`.gucx`/`.gutx` files). The upstream companion skills `gum-file-format`,
> `gumcli`, and `gum-theming` are not installed here; file-based workflows below are
> context only. Runtime assets use explicit `Content` items, not wildcard globs: see
> `docs/development/assets.md`.

Gum is a UI framework and WYSIWYG editor for C# games. The **tool** (a desktop
editor) authors UI; the **runtime** libraries load and render it at game time on
MonoGame, KNI, FNA, raylib, and SkiaSharp. This skill is the entry point the
other `gum-*` skills assume. Full docs: <https://docs.flatredball.com/gum>.

## Two visual layers: Forms vs raw visuals

- **Forms** — WPF-like interactive controls (`Button`, `TextBox`, `ListBox`,
  `CheckBox`, `StackPanel`, …). Use these for anything the player interacts with.
  See **gum-forms-controls**.
- **Raw visuals** — the drawing primitives Forms are built from
  (`TextRuntime`, `ColoredRectangleRuntime`, `SpriteRuntime`, `NineSliceRuntime`,
  `ContainerRuntime`). Use these for non-interactive HUD/decoration.

Both are laid out by the same unit system — see **gum-layout**.

## Project file types

| Extension | Contains |
|-----------|----------|
| `.gumx` | The project. Lists references to the elements below; loaded first. |
| `.gusx` | A **Screen** (a top-level UI page). |
| `.gucx` | A **Component** (a reusable element, e.g. a custom button). |
| `.gutx` | A **Standard element** (project defaults for `Text`, `Sprite`, `Container`, …). |
| `.behx` | A **Behavior** (a contract components can implement). |

These are XML. To read or hand-edit them safely, use the upstream `gum-file-format`
skill (not installed in this repository; Vovachka uses code-only mode).

## Three usage modes

Pick one up front — it shapes how code references UI:

1. **Code-only** — no `.gumx`. Build UI entirely in C# (`new Button()`, etc.).
   Simplest to start; no editor.
2. **Project + dynamic** — load a `.gumx` at runtime and find elements by string
   name (`GetGraphicalUiElementByName("Title")`). Visual editing, no codegen.
3. **Project + codegen** — load a `.gumx` **and** generate strongly-typed C#
   classes for each screen/component (via `gumcli codegen`), so UI is referenced
   by property instead of magic string. Recommended for larger projects. The
   upstream `gumcli` skill is not installed in this repository.

## Wiring Gum into a game (MonoGame)

Install the runtime NuGet package for your platform — `Gum.MonoGame`,
`Gum.KNI`, or `Gum.FNA` — then drive the service each frame:

```csharp
using Gum;
using Gum.Forms;
using Gum.Forms.Controls;

GumService GumUI => GumService.Default;

// Initialize(): code-only. Initialize(this, "GumProject/GumProject.gumx"): loads a project.
protected override void Initialize()      { GumUI.Initialize(this); base.Initialize(); }
protected override void Update(GameTime t){ GumUI.Update(t); base.Update(t); }
protected override void Draw(GameTime t)  { GumUI.Draw(); base.Draw(t); }
```

Exact package IDs, other platforms, and optional add-ons (shapes, dynamic fonts,
expressions) are in the setup docs:
<https://docs.flatredball.com/gum/code/getting-started/setup>.

## Content-copy rule (do not use the MonoGame Content Pipeline)

Gum content files (`.gumx`, `.gusx`, `.gucx`, `.gutx`, `.png`, `.fnt`) are
plain files loaded from disk and are *not* added to `Content.mgcb` / the MGCB
pipeline. A Gum project copies its content to the output directory with explicit
`None` or `Content` items (or a wildcard in a dedicated Gum content folder).

Vovachka has no Gum content files. Its recovered runtime textures, audio, and
manifest are NOT Gum content files: they are copied by explicit `Content` items
in `src/Vovachka.Monogame/Vovachka.Monogame/Vovachka.Monogame.csproj` (one item
per manifest-declared file) and are intentionally not globbed. When adding a
runtime asset, update `assets/manifest.json` and add its explicit `Content` item
following `docs/development/assets.md`:

```xml
<ItemGroup>
  <Content Include="..\..\..\assets\Textures\example.png" Link="Content\Textures\%(Filename)%(Extension)" CopyToOutputDirectory="PreserveNewest" CopyToPublishDirectory="PreserveNewest" />
</ItemGroup>
```

AI assistants default to `Content.mgcb` because that is the dominant MonoGame
pattern — for Gum content and Vovachka assets it is **wrong** and the project
will fail to find its UI or assets at runtime. Details:
<https://docs.flatredball.com/gum/code/files-and-fonts/file-loading> and
`docs/development/assets.md`.

## States and categories (brief)

Elements can define named **states** grouped into **categories** (e.g. a
`ButtonCategory` with `Enabled`/`Highlighted`/`Pushed` states). Applying a state
sets a batch of variables at once; Forms controls switch states automatically on
interaction. You do not need to build these from scratch to use Gum — recognize
them when you see them. See **gum-forms-controls** for how controls use them, and
<https://docs.flatredball.com/gum/gum-tool/gum-elements/states>.
