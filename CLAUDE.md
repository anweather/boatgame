# CLAUDE.md

A co-op exploring and sailing game in Unity (see `README.md`). We are in the
prototype phase (paper, and the U1 sailing test in `unity/`): before building
something, check `docs/PROTOTYPES.md` for whether a paper prototype should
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
- **Words:** use the words in `docs/GLOSSARY.md`; add one there before
  naming a new idea.
- **Decisions are ADRs:** `docs/DECISIONS.md` is the index, one file per
  decision in `docs/adr/`.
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
  (`node tools/work/lint-install.mjs`, once a clone).
- **The backlog is `docs/backlog/tasks.json`**: every task, its status and
  what it needs. `node tools/work/backlog.mjs next` says what can be started;
  `set <id> <status>` changes a task and rewrites `docs/BACKLOG.md`, which
  is made from the file and never edited by hand.
- **Say it plainly to the user:** a task by what it does, not its number
  alone; what the player would see, not the project's coined words.
- Line endings are LF.

## Where to look

- `unity/CLAUDE.md`: the Unity project's map, its rules and top gotchas, and
  which topic file in `unity/docs/` has the detail for each part of the game.
- `docs/backlog/README.md`: how a task is taken, built, proved and merged.
- `docs/HANDOFF.md`: where the work stands, and what is built.
- `docs/GLOSSARY.md` (and `docs/backlog/L01-agreed-words.md`): the words.
- `docs/DECISIONS.md` and `docs/adr/`: why things are as they are.
- `docs/backlog/tree.json` and GitHub's issues: the open tasks by theme, epic and feature, and the ideas
  waiting to be groomed (`node tools/work/issues.mjs`; `docs/backlog/README.md` says how).
- `docs/MODULES.md`: the modular approach on one page (D22), and where it stands.
