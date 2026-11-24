# T72. The backlog lives in GitHub's issues, and its file leaves the source

**Size:** M · **Milestone:** process · **Needs:** nothing · **The user, 2026-11-23**

## Goal

The user: "we should eventually cut over to GH issues fully and get backlog out of source". Since 2026-11-23 the issues
mirror `tasks.json` (`tools/work/issues.mjs`). This task makes the issues the one backlog.

## Build

1. Not before the batches in hand and the world-design branch have merged, and one batch has run with the mirror beside it.
2. The issue is the task: its body the spec, open or closed and its labels the status, GitHub's blocked-by links the needs, a
   Project the order of work. The builder's report is a closing comment that names the merge commit; `LOG.md` is frozen.
3. `backlog.mjs next` and `check` read the issues (a kept copy for a builder with no network, made by one command); the
   builders' instructions (`docs/backlog/README.md`, the skills, the briefs) say issues.
4. `tasks.json`, `docs/BACKLOG.md`, `tree.json`, `issues.json` and the spec files of open tasks taken out of the source; done
   tasks' specs and the log stay as history. Decisions, the glossary, studies and proof pictures stay in the repository.
5. Every machine a builder runs on can read and write issues: the PC, the Mac, the cloud sessions. Say which cannot.

## Done when

- Every open task is an issue with its spec, its needs as links and its place under a feature; the count before and after.
- `backlog.mjs next` from the issues lists what the file's listed the commit before.
- One task taken, built and closed by a builder with no backlog file in the source.
- The files named above gone from the tip.
- The check layers the change touches.

## Not in this task

- Moving decisions (ADRs) or the glossary out of the repository.

## The user on finished tasks (2026-11-24)

Asked what becomes of the 341 finished tasks' write-ups, the 925 pictures (139 MB) and the 12,000-line log: "Issues only, delete from the repo". So the cutover also:

- puts every finished task's write-up in its closed issue (made if it has none), and its LOG entry as a comment on it, with the commit that last held its pictures named there;
- puts every open task's write-up and LOG entries in its issue; rulings that belong to no task go, each as a line with its date, in one short file in the docs;
- then deletes `docs/backlog/`'s write-ups, pictures, `LOG.md`, `tasks.json` and `BACKLOG.md` from the tree (history keeps them), and `tools/work/backlog.mjs` reads and writes the issues; pictures for the user from then on are made under an ignored folder and sent, not committed;
- is proved by counts: tasks before against issues after by status, and ten issues read against their write-ups by hand.
