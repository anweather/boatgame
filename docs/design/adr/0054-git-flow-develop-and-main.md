# D54. Git flow: develop is the development line, main holds releases (2026-12-03)

**Status:** Accepted (the user, 2026-12-03, `docs/work/RULINGS.md`, "Git flow"; built by T137). Numbered D54: D53 is the
stand-ins at distance.

The user: "let's get to a standard git flow model here we have main ... a development branch ... new branches that we cut
are prefixed with feature or bug fix ... main stays clean and when we do a release, we merge to main and then tag it ...
hot fix branches directly to main ... bump a minor version or patch version ... standard flow." Before it, the work had
two development lines at once (the U1 line and an integration line for the core's batches), each tool named its own
default, and a task's branch was `task/<id>-<name>` or `claude/<id>-<name>` whoever built it.

- **Decision:**
  - **`main`** holds releases only. A release merges `develop` (or its `release/<version>` branch) into `main` and tags
    the merge `vX.Y.Z-alpha` (`v0.0.14-alpha` next; a minor bump for a release with new play, a patch bump for fixes).
    Nothing else reaches `main`.
  - **`develop`** is the one development line, made from the integration line of 2026-11-29 with the U1 line merged in
    (a86ab0cc). Every task comes back to it.
  - **`feature/<id>-<name>`** and **`bugfix/<id>-<name>`** are cut from `develop` and come back by a merge
    (`--no-ff`, so a task is one merge on `develop`'s first-parent line and a bisect over a batch lands on a task). A
    task is a **bugfix** when its name ends "(found by ...)": a fault the PC, the Mac, a check, another task or the
    user's playtest found; every other task is a **feature**. The name is the task's first six words.
  - **`chore/<id>-<name>`** (the user, 2026-12-03, `docs/work/RULINGS.md`, "chore/ branches"; built by T142) is cut from
    `develop` and comes back the same way, for work that adds no capability to the game or its tools: docs,
    measurements and baselines, tool upkeep, renames, dependency and workflow upkeep. A task is a **chore** when its
    issue is labelled `kind:chore` (the curator sets it when filing, `backlog.mjs add --chore`); a fault found stays a
    bugfix. feature/ is kept for new game or tooling capability.
  - **`hotfix/<name>`** is cut from `main` for a fault in a released build, merged into `main` (tagged, a patch bump) and
    back into `develop`.
  - **`release/<version>`** is optional: cut from `develop` for a release's last fixes, merged into `main` and back.
  - **Who merges what:** the curator decides what lands in `develop` after its checks pass; the builder (one task) or the
    batch's merger (several, the batch-merge skill) makes the merge at the curator's brief. Only the user releases to
    `main` and tags. Nobody force-pushes `develop` or `main`.
  - **Named once:** the tools read the development line, the release line and the prefixes from
    `tools/lib/branches.mjs`; `backlog.mjs take` and `show` print a task's branch (`branchFor`). The lint's `branch` rule
    (`tools/work/rules/branchnames.mjs`) fails a retired development line named anywhere but the history
    (`docs/work/RULINGS.md`, `docs/design/studies/`).
- **Why:** one line to build on and one to ship from, as the user asked; a player's copy and a tag always match `main`;
  the prefix says what a branch is for at a glance; a tool can no longer measure against a line nobody works on.
- **Not decided here:** deleting the old branches (`task/*`, `claude/*`, `scratch/*`, `pictures/*`, the retired
  lines): the user's.
- **Reopen if:** two development lines are needed again (a long-lived experiment would be a `feature/` branch instead),
  or the found-by rule sorts tasks the curator would sort otherwise; then the rule moves to a label on the issue, as the
  chore's already is.
