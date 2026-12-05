# References

Historical material kept for behaviour, content, and asset recovery. Nothing in this folder is part of the rebuild's build.

## `Old/`

The original 1998 Visual Basic 6 game.

- `Vovachka/` — VB6 forms, modules, and project files
- `Vovachka/DATA/` — form definitions and data
- `Vovachka/GRAF/` — images and cursors
- `Vovachka/GUKI/` — sound effects
- `Vovachka/MUSIC/` — music
- `gad/` — cursor images

Treat this as a read-only archaeology site: do not build it, refactor it, or add it to the solution.

## `MG/`

The 2015 XNA/MonoGame rewrite attempt.

It contains a small playable slice, scene XML, localized strings, source code, and source art. Compiled output (`bin/`, `obj/`, `.xnb`) and IDE/user state have been removed. It may be useful as a source of recovered assets and data, but it is not an architectural model for the rebuild.

This folder may be dropped once its useful content has been recovered. Until then, leave it untouched.

## Rules

- Do not modify, build, or solution-add anything under `references/`.
- Extract content into new locations instead of editing the originals.
- Keep recovered assets and data traceable to their source.
