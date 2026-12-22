---
name: batch-merge
description: Merge several finished tasks into develop as one batch, running the slow checks once for the lot and bisecting to the task at fault on a regression. Use whenever a builder (PC, Mac or a merger of cloud branches) is given more than one task, when cloud or core branches wait to be merged, or when the curator writes a brief for several tasks. The user's rule, 2026-11-18 and 2026-11-20: "merge multiple things then bisect if we regress".
---

# Batch merge, then bisect

The slow checks cost most of a task's time (the Editor's suite, the core's long set, the scripted runs, two
players). They run **once a batch**, never once a task. The full rule is in `docs/work/how-we-work.md`
("Merging branches built without Unity, in a batch" and "Unity tasks in a batch too").

The branches are git flow's (D54, `docs/work/how-we-work.md`, "The branches"): each task on its own
`feature/<id>-<name>`, `bugfix/<id>-<name>` or `chore/<id>-<name>` cut from `develop` (`node tools/work/backlog.mjs take` prints it), the
batch merged into `develop` and pushed. A batch never touches `main`, tags or force-pushes: a release is the user's.

## Each task, on its own

1. Its own commit (or its own merged branch) on top of the tip of `develop`, saying what the game now does, with the
   trailers. Never squash two tasks into one commit: a later bisect must land on one task.
2. Its own proof while building: its spec's **Done when**, the tests of the classes it touches (`dotnet test
   core --filter`, the Editor's classes touched), lint, its pictures and its frame rate if it draws.
3. Its own report on its issue (`node tools/work/backlog.mjs report <id> <file>`, `docs/work/how-we-work.md`, "The
   report"); set it `done` (`node tools/work/backlog.mjs set <id> done`) only after the batch passes.

## The batch, once

1. Stack every finished task (and every waiting `feature/...`, `bugfix/...`, `chore/...`, or older `claude/...` or `task/...` branch)
   onto a fresh tip of `develop`,
   rebasing or merging each in and resolving conflicts. A batch takes no new branch once its checks start.
2. Run **the batch's regression test** on the whole, once, about 15 minutes (`docs/work/how-we-work.md`, "The
   batch's regression test"; the user, 2026-11-22): always lint, compile, the Editor's tests, the tools' tests,
   `dotnet test core` (not its long set), the long seeds test (`dotnet test core/Tests.Landplan --filter
   "FullyQualifiedName~IslandSeedsTests"`, the islands' twenty kept fingerprints, about 2 min, T149) and the quick scripted run; then only what the batch's layers call for
   (`node tools/work/layers.mjs <base>`): far or sky, the horizon set and its rules and one round of the sea views' frame
   rate; middle, the golden views; near, the `body` and `hands` guards; the network, saves, startup or the scene,
   build and two players; and the long tests that read what the batch changed (`node tools/check/picked.mjs <base> --long --run`,
   T122: of the picked projects only the long classes reading a changed module; the city tests on bone cities only). **Not** the whole long set, every
   guard, the full scripted run or three rounds of frame rate: those run after the merge in the nightly's clone,
   and a failure there is bisected over the batch. A guard listed as failing on the tip is no regression; a check
   that fails at random is named in the report and not run again. A golden view that moved is named in the report with
   its compare picture, a note, not a failure (T159); one off the rails (black, blank, far past its limits, or most of the
   take moved at once) fails the batch and is bisected. The builder whose task meant to move a view re-takes it
   (`check/golden.mjs approve`, the before and after named in the commit); the user sees them once a release
   (`check/golden.mjs release-sheet <tag>`).
   **The check pass's own times go in the batch's report** (#1542): each slow check, the build and the merge's gates add
   a line to `unity/Builds/steps.log` (`tools/lib/steps.mjs`); `node tools/work/rounds.mjs --checks` gives the merge's
   checks by whether they need Unity with their seconds; put those and the log's lines since the batch began (each tool,
   its seconds) in the report. Keep `steps.log` when tidying `unity/Builds/`.
3. **All pass:** merge the lot into `develop` and push it (fetch and rebase first; after a rebase over another machine's merge, compile
   and the quick run again only if game code came in), set each task `done`.
4. **A regression: bisect.** Find the first task's commit where the failing check fails (`git bisect run`
   with that one check, or drop half the tasks and check again). Push the tasks before it; fix that one in
   its own commit if it takes a line or two, otherwise push its branch, mark it blocked and hand it back
   to the curator; go on with the rest. A kept hash that moved is a regression until its cause is
   understood (a rebuilt scene renumbering ids, T19, is understood; re-record it then).

## A prototype line in a batch (#1542, `docs/work/prototype-mode.md`)

A `look/<issue>-<name>` branch merges like any other, under the full lint (`tools/work/merge.mjs` passes `--full`): its
structure findings must be among the known ones or fixed, its switch off by default and its line in
`tools/work/prototypes.txt` (its switch, its experiment, its tidy-up's issue, the day it began). Never take a line out of
that file in a batch but by the tidy-up's own task.

## For the curator writing a brief

Give a builder several tasks in one brief, in order, and say: "each on its own commit with its own proof;
the batch's regression test once for the batch (about 15 minutes, by its layers); bisect on a regression" and point it at this skill. Cloud branches that
touch the same files as a running Unity task wait for the next batch instead of a merge of their own.

## Leave `unity/Builds/` tidy (the user, 2026-11-29: "Be sure we clean up the old builds too")

At the end of a batch, delete what the batch made and no longer needs. Remove:
- its working build folders (`batch*`, before/after copies, net and guard runs);
- crash dumps (`*.dmp`);
- every play zip but the newest two.

Keep:
- `Windows/`;
- the newest release folder;
- `golden/`, `pictures/`, `reports/`, `logs/`, `docs/`, `saves/` and `editor-saves/`;
- each task's small evidence (text, csv, jpg).

Never touch `saves-kept-0304/`. The PC's drive was 98% full on 2026-11-29: 38 GB of it was one task's crash dumps.
