# Repo-local agent skills

`mise run install-skills` installs every skill folder in this directory to `.agents/skills`
and `.claude/skills` through the `skills.sh` CLI. The installed outputs and `skills-lock.json`
are generated and ignored.

## Vendored Gum skills

The four consumer-facing Gum skills used by `src/Vovachka.UI` live here as maintained local
copies:

- `gum-overview`
- `gum-forms-controls`
- `gum-layout`
- `gum-styling`

They are copied from the distributable `vchelaru/Gum` `gum-skills/` folder (MIT licensed), not
from the Gum repository's engine-internal `.claude/skills/` folder. Each vendored skill folder
includes the upstream `LICENSE` notice so installed copies retain the MIT copyright and
permission notice. The pinned upstream revision is recorded in each skill's `metadata.source`.
The upstream files are vendored because `skills@1.11.0` rejects their unquoted frontmatter
descriptions containing `: `; keep the `description` values quoted when refreshing the copies.
Local adaptations for Vovachka's code-only mode and explicit asset copy procedure are marked in
the skill text.

`gum-file-format`, `gumcli`, and `gum-theming` are intentionally not vendored: this repository
uses Gum in code-only mode with no Gum project files or theme packages.
