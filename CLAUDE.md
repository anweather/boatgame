# CLAUDE.md

A co-op exploring and sailing game in Unity (see `README.md`). We are in the
prototype phase (paper, and the U1 sailing test in `unity/`): before building
something, check `docs/design/PROTOTYPES.md` for whether a paper prototype should
answer the question first.

- **Almost no chance** (D2, amended by D23): no dice, no shuffled decks, no
  rolls out of sight. Anything unknown is fixed by the map or the world's
  seed and only *hidden*. Every danger has a warning sign the player can
  learn to read. The rare exception is a **chance moment** (D23): seen while
  undecided, readable odds, never a whole loss, about one in ten minutes.
- **Combat is physical** (D24, replacing D5's no combat; D27, the user's choice of creatures and boats): a weapon
  is a thing a hand holds (a thrown spear or harpoon, a torch, an oar), creatures hunt and are hunted, boats ram
  and board; harm shows on the body and the boat, never a health bar or a roll; a beaten crew washes up, no
  killing. Avoiding a danger stays the better answer most of the time.
- **Few actions** (D7): move, look, jump and two hands; what a hand holds
  decides what it does. Don't add a button for a new job.
- **Words:** use the words in `docs/design/GLOSSARY.md`; add one there before
  naming a new idea.
- **Decisions are ADRs:** `docs/design/DECISIONS.md` is the index, one file per
  decision in `docs/design/adr/`.
- **Unity infrastructure comes from `anweather/5e-compatible-game`** (D1):
  multiplayer, voice, the Velopack updater, the release tooling, the sea
  shader, the measurers (probes) and scene builders. It's a starting point,
  not a rule: copy what's good for this game, rework or replace what isn't,
  and don't add a dependency on that repo.
- **No comments in code** (the user, 2026-11-16), but for one at the top
  of a file, above its first type, saying what the file is. None on methods,
  fields or lines, and no `///` summaries, in C# or shader code you add or
  change. A comment goes stale, costs every later change, and can excuse
  code that does the wrong thing. Say it with names and tests; a decision
  goes in an ADR, how to use a thing goes in its topic file in `unity/docs/`.
  `node tools/work/lint.mjs` checks it: a comment already in the code is a
  warning (they are being taken out, task C02), one on a new or changed
  line is an error and fails the task and the commit
  (`node tools/work/lint-install.mjs`, once a clone; it also puts each commit's cost on it, T103).
- **The backlog is GitHub's issues** (T72): one issue a task, its write-up
  the body, its status a label; no backlog file is in the repository.
  `node tools/work/backlog.mjs next` says what can be started, `take pc`
  takes one, `show <id>` prints its write-up, `set <id> <status>` changes it,
  `report <id> <file>` puts the builder's report on its issue, `add` makes a
  new task (the curator).
- **Git flow** (D54, the user, 2026-12-03): `develop` is the development line; `main` holds releases
  only, tagged `vX.Y.Z-alpha`, and only the user releases. A task is built on `feature/<id>-<name>`,
  `bugfix/<id>-<name>` for a fault someone found, or `chore/<id>-<name>` for a chore (label `kind:chore`), cut from `develop` and merged back after its checks
  (`backlog.mjs take` prints the name); `hotfix/<name>` from `main`, back to both. The base is named once,
  in `tools/lib/branches.mjs`; never push to `main` or force-push to `develop`.
- **Say it plainly to the user:** a task by what it does, not its number
  alone; what the player would see, not the project's coined words.
- Line endings are LF.

## Where to look

- `docs/README.md`: the map of the docs, a line a file or folder (design, work, play).
- `unity/CLAUDE.md`: the Unity project's map, its rules and top gotchas, and
  which topic file in `unity/docs/` has the detail for each part of the game.
- `docs/work/how-we-work.md`: how a task is taken, built, proved and merged.
- `docs/work/HANDOFF.md`: where the work stands, and what is built.
- `docs/design/GLOSSARY.md` (and L01's issue, https://github.com/anweather/boatgame/issues/521): the words.
- `docs/design/DECISIONS.md` and `docs/design/adr/`: why things are as they are.
- GitHub's issues: the tasks by theme, epic and feature (`node tools/work/backlog.mjs tree`), and the ideas
  waiting to be groomed (`node tools/work/issues.mjs ideas`; `docs/work/how-we-work.md` says how).
- `docs/work/RULINGS.md`: the curator's rulings and the user's answers that belong to no task.
- `docs/design/MODULES.md`: the modular approach on one page (D22), and where it stands.
