# T72. The backlog lives in GitHub's issues, and its file leaves the source

**Size:** M · **Milestone:** process · **Needs:** nothing · **The user, 2026-11-23**

## Goal

The user: "we should eventually cut over to GH issues fully and get backlog out of source". Since 2026-11-23 the issues
mirror `tasks.json` (`tools/issues.mjs`). This task makes the issues the one backlog.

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
