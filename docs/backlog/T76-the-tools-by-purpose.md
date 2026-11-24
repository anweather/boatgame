# T76. The tools folder is sorted by what a tool is for

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **The user, 2026-11-24**

## Goal

The user: "The tools folder is just a folder of like 1000 different JS files... let's organize this." `tools/` holds 296
files flat: 178 scripts, 62 lists of views and known lines, 8 logs, with seven small folders beside them.

## Build

1. Say the layout first, in the LOG, as a table of every file's old and new place, then move with `git mv`. The
   curator's start, to better where the files say otherwise: `tools/work/` (the backlog, issues, layers, modules, lint),
   `tools/make/` (build, compile, release, nightly, two players), `tools/check/` (the guards, golden, horizon, body and
   hands, with their known-lines files), `tools/views/` (every `*-views.txt` and what takes and films views),
   `tools/measure/` (the bench and each measurer of the sea, the boats, the land), `tools/lib/`. A test sits beside what
   it tests. No folder over 40 files; no file left at the top but a `README.md` that says in a line a folder what is in
   it.
2. Every caller follows: the tools' own imports and paths, `CLAUDE.md`, `unity/CLAUDE.md`, `unity/docs/`, the skills in
   `.claude/skills/`, `docs/backlog/README.md`, the nightly's installed task, the pre-commit hook, the open specs, and
   the C# that names a tool's path.
3. Logs and other made files leave the tree and are ignored. A tool nobody has called since 2026-11-18 (by `git log`
   and by search) is listed for the curator, not deleted.
4. A guard: a tool's path named anywhere in the repository that is not a file fails the tools' tests.

## Done when

- The table of moves; `tools/` top level holds only folders and the README.
- The tools' tests, lint, `backlog.mjs check`, `issues.mjs check`, `layers.mjs` and `modules.mjs` pass from their new
  places; the new guard passes, and fails with one path spoiled.
- One Unity run on the PC: compile, the quick scripted run (fingerprint unchanged), one golden view taken, the nightly's
  quick set.
- The list of unused tools.
- The check layers the change touches.

## Not in this task

- Rewriting a tool. `unity/` and `core/`.
