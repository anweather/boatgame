---
name: next-task
description: Take the next task off the boat game's backlog. Use when asked what is next, to start the next task, to add a task or a dependency, or to hand a task to a builder. The curating session (Fable) runs this; builders are Opus agents it starts one at a time.
---

# Next task

The backlog is `docs/backlog/tasks.json`: every task, its status, who does it and what it needs.
`docs/BACKLOG.md` is made from it. The script is `tools/backlog.mjs`.

## What is next

1. `node tools/backlog.mjs check`, then `node tools/backlog.mjs next`. It lists what is in hand, what can
   be started (status `ready`, everything it needs `done`) in the order of work, and what waits on the user.
2. Tell the user in plain words: each task by what it does, with its id after, never the id alone.

## Adding or changing a task

Edit `docs/backlog/tasks.json` (one task a line; its place in the list is its place in the order), then
`node tools/backlog.mjs check` and `node tools/backlog.mjs render`. A task for a builder is `later` until
it has a spec in `docs/backlog/` with a "Done when" made of numbers and scripts; then `ready`. A question
only the user can answer is a task with status `decide`.

## Handing a task to a builder

Only one builder at a time: there is one Unity Editor and one build folder. Not while a task with who
`builder` is `doing`.

1. The repository is on `u1-sailing-test`, clean, pushed; `unity status` answers.
2. Start one agent on Opus (the Agent tool, `model: opus`) with: the task's id and plain name; its spec's
   path; the order to read `CLAUDE.md`, `unity/CLAUDE.md`, `docs/backlog/README.md`, then the spec; what is
   already known that it need not find again; the commit trailers; the rule that it changes no task but
   its own; and what to report (done or blocked, the number or file behind each "Done when" line, what it
   found on the way, questions for the user, checked apart from inferred).
3. When it reports: read its entry in `docs/backlog/LOG.md` and `git diff` against the spec, run
   `node tools/backlog.mjs comments <the commit before the task>`, and check the status it set. Turn what
   it found into tasks. Then tell the user what was proved, what was not, and what waits on them.

The curating session does not build. It may change the docs, the specs, `tasks.json` and this tooling,
from a working copy of its own when a builder is using the repository's folder.
