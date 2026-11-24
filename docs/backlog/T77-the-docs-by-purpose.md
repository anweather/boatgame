# T77. The docs folder is sorted, and a reader finds a thing in two steps

**Size:** S · **Milestone:** M1 · **Needs:** T72 · **The user, 2026-11-24**

## Goal

The user: "the docs folder, everything is sort of super messy and not organized." After the backlog has gone to
GitHub's issues (T72) what is left is sorted: the design, the way of working, where the work stands.

## Build

1. Say the layout first as a table of old and new places, then move with `git mv`. The curator's start: `docs/design/`
   (the glossary, the decisions' index and `adr/`, the prototypes and `paper/`, the modules page, `studies/`, and the
   root's `reports/` and `research_notes/` folded in), `docs/work/` (how a task is taken, built, proved and merged; the
   handoff; the roadmap), `docs/play/` (playtests, ideas that are not issues). `docs/README.md` is the map: one line a
   file or folder.
2. Every link and path follows: `CLAUDE.md` files, the skills, the tools, `unity/docs/`, the ADRs' links to each other.
3. The handoff is cut to where the work stands today, under 150 lines; what it loses is in the issues or the ADRs.
4. A guard in the tools' tests: a link or a path to a doc that is not a file fails.

## Done when

- The table of moves; the map; no doc at `docs/` top level but the map.
- The guard passes, and fails with one link spoiled; lint and the tools' tests pass.
- `reports/` and `research_notes/` gone from the root.
- The check layers the change touches.

## Not in this task

- Rewriting an ADR or a study. `unity/docs/` (its own map is `unity/CLAUDE.md`).
