---
name: batch-merge
description: Merge several finished tasks into u1-sailing-test as one batch, running the slow checks once for the lot and bisecting to the task at fault on a regression. Use whenever a builder (PC, Mac or a merger of cloud branches) is given more than one task, when cloud or core branches wait to be merged, or when the curator writes a brief for several tasks. The user's rule, 2026-11-18 and 2026-11-20: "merge multiple things then bisect if we regress".
---

# Batch merge, then bisect

The slow checks cost most of a task's time (the Editor's suite, the core's long set, the scripted runs, two
players). They run **once a batch**, never once a task. The full rule is in `docs/backlog/README.md`
("Merging branches built without Unity, in a batch" and "Unity tasks in a batch too").

## Each task, on its own

1. Its own commit (or its own merged branch) on top of the tip, saying what the game now does, with the
   trailers. Never squash two tasks into one commit: a later bisect must land on one task.
2. Its own proof while building: its spec's **Done when**, the tests of the classes it touches (`dotnet test
   core --filter`, the Editor's classes touched), lint, its pictures and its frame rate if it draws.
3. Its own `docs/backlog/LOG.md` entry; set it `done` only after the batch passes.

## The batch, once

1. Stack every finished task (and every waiting `claude/...` or `task/...` branch) onto a fresh tip,
   rebasing or merging each in and resolving conflicts. A batch takes no new branch once its checks start.
2. Run the slow layers on the whole, once: compile, the Editor's suite (`tests.mjs`), `dotnet test core`
   and its long set, lint, the quick and the full scripted runs, two players (`build.mjs`, `net.mjs`) when
   any task touches play, saves or the network, the guards (`node tools/guards.mjs`, T44) and the golden views
   (`node tools/golden.mjs take`, then `compare`, T43). Frame rate stays per task. A guard that failed on the tip
   before the batch (a problem not yet fixed) is no regression; one that passed and now fails is. A golden view
   that moved is named in the log with its compare picture (`unity/Builds/golden/take/compare/<view>-compare.jpg`,
   the approved, the taken and where they differ), meant or not; only the user approves a new golden picture.
3. **All pass:** push the lot (fetch and rebase first; after a rebase over another machine's merge, compile
   and the quick run again only if game code came in), set each task `done`.
4. **A regression: bisect.** Find the first task's commit where the failing check fails (`git bisect run`
   with that one check, or drop half the tasks and check again). Push the tasks before it; fix that one in
   its own commit if it takes a line or two, otherwise push its branch, mark it blocked and hand it back
   to the curator; go on with the rest. A kept hash that moved is a regression until its cause is
   understood (a rebuilt scene renumbering ids, T19, is understood; re-record it then).

## For the curator writing a brief

Give a builder several tasks in one brief, in order, and say: "each on its own commit with its own proof;
the slow checks once for the batch; bisect on a regression" and point it at this skill. Cloud branches that
touch the same files as a running Unity task wait for the next batch instead of a merge of their own.
