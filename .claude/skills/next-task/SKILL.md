---
name: next-task
description: Take the next task off the boat game's backlog. Use when asked what is next, to start the next task, to add a task or a dependency, or to hand a task to a builder. The curating session (Fable) runs this; builders are Opus agents it starts one at a time.
---

# Next task

The backlog is GitHub's issues (T72): one issue a task, its write-up the body, its status, size, who and machine
labels, its milestone, what it needs and its place in the order in the body's head. The script is
`tools/work/backlog.mjs`; how an issue is laid out is `docs/work/how-we-work.md`, "The backlog is GitHub's issues".

## What is next

1. `node tools/work/backlog.mjs check`, then `node tools/work/backlog.mjs next`. It lists what is in hand, what can
   be started (status `ready`, everything it needs `done`) in the order of work, and what waits on the user.
2. Tell the user in plain words: each task by what it does, with its id after, never the id alone.

## Adding or changing a task

Write the write-up in a file (outside the repository, or under `unity/Builds/`), then
`node tools/work/backlog.mjs add <id> "<name>" --size S --who builder --group M1 --feature <the feature's issue>
[--lane pc] [--needs A,B] [--after <id>] [--status ready|later|decide] [--waits "<what>"] [--chore] --spec <the file>`
(`--chore` for work that adds no capability: docs, measurements and baselines, tool upkeep, renames, dependency and
workflow upkeep; it labels the issue `kind:chore`, and its branch is `chore/`, D54)
(`node tools/work/backlog.mjs tree` gives the features' numbers; a new feature is an issue labelled `type:feature`
and `theme:<its theme>`, made a sub-issue of its epic on GitHub). A dependency: `node tools/work/backlog.mjs need <id> <ids>`.
A status: `set <id> <status>`. A write-up changed: edit the issue's body on GitHub between `<!-- write-up -->` and
`<!-- /write-up -->`, keeping the head. A task for a builder is `later` until it has a write-up with a "Done when"
made of numbers and scripts; then `ready`. A question only the user can answer is a task with status `decide`.
Then `node tools/work/backlog.mjs check`. A ruling that belongs to no task: a line with its date in
`docs/work/RULINGS.md`.

## Writing a spec short (the user, 2026-11-17)

- **Goal** (the user's words if they asked for it), **Build** (numbered, what not how), **Done when** (at most
  six lines, each a number, a table or a picture the user will judge), **Not in this task**. A "Now" section
  only when the builder would otherwise have to find it again.
- The last "Done when" line is "The check layers the change touches" (`docs/work/how-we-work.md`, "The checks,
  in layers"); never list the standard checks again.
- `node tools/work/backlog.mjs check` fails on a ready builder task of size L or a spec with more than six "Done
  when" lines.

## Splitting a big spec (a split node)

A task too big for one builder in one go (size L, more than six "Done when" lines, or two kinds of work: the
numbers and the look, say) is split before it is ready:

1. Add a curator task "Split <id>" (status `doing`) that the big task needs, so nothing takes it meanwhile.
2. Cut it into parts that each prove themselves: typically the numbers (in the core without Unity, T08, where
   they can be), then what is drawn, then what is heard or played. Each part a task with its own short spec,
   the later ones needing the earlier.
3. **Normalize:** look across the parts and the other ready tasks for the same piece of work done twice (the
   same settings plumbing, the same tool, the same measurement). Make that its own task and make each that
   uses it need it. Calm and fog (D02) share W01 this way.
4. Set the split task `done`, the parts `ready`, and say in each part's Goal what it was split from.

## Handing a task to a builder

Several tasks for one builder are merged as a batch, the slow checks once for the lot and a bisect on a
regression: the `batch-merge` skill (the user, 2026-11-20).

One builder a Unity Editor at a time: the PC's (`take pc`, `boatgame`), the Mac's (`take mac`), and the
PC's second clone (`take pc2`, `boatgame-2`) only for light work, since two Editors with full checks run the
PC's 31 GB out (2026-11-17).

1. The repository is on `develop`, clean, pushed; `unity status` answers.
2. Start one agent on Opus (the Agent tool, `model: opus`) with: the task's id and plain name; its spec's
   issue (`node tools/work/backlog.mjs show <id>`); its branch (`show` prints it: `feature/<id>-<name>` from
   `origin/develop`, `bugfix/<id>-<name>` for a fault someone found, or `chore/<id>-<name>` for a chore; D54); the order to read `CLAUDE.md`, `unity/CLAUDE.md`, `docs/work/how-we-work.md`, then the write-up and the
   topic files in `unity/docs/` it touches; what is
   already known that it need not find again; the commit trailers; the rule that it changes no task but
   its own and never pushes to `main` or `develop` by force; and what to report (done or blocked, the number or file behind each "Done when" line, what it
   found on the way, questions for the user, checked apart from inferred).
3. When it reports: read its report on the task's issue and `git diff` against the write-up, run
   `node tools/work/lint.mjs --base <the commit before the task>`, and check the status it set. Turn what
   it found into tasks. Then tell the user what was proved, what was not, and what waits on them.

The curating session does not build. It may change the docs, the issues and this tooling,
from a working copy of its own when a builder is using the repository's folder.
