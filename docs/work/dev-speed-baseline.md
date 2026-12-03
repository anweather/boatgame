# How fast tasks land: the baseline before the module work (T103, 2026-11-27)

The module work (D22, `docs/design/MODULES.md`) is meant to make a feature land as fast as at the start. This is the
"before" it is to be judged against: what git's history already holds, taken at the old U1 line (now in `develop`) `89b1e86a`
(2026-11-26, T100), and the checks' times as `docs/work/HANDOFF.md`, `docs/work/test-costs.md`, `tools/CLAUDE.md` and
the tasks' reports give them. From T103 on every commit carries its cost (`docs/work/how-we-work.md`, "What a task
costs"), so the "after" can be read from the trailers as well as from git.

## Per week, from git alone

`node tools/telemetry/dev-speed.mjs --since 2026-10-01 --until 2026-11-26`. A task is the first task id in a commit's
subject (`T100: ...`, `Merge T97: ...`, a `task/B259-...` branch's merge; D, U, P, M, E, S and X numbers are decisions,
prototypes and milestones, not tasks); it counts in the week of its last commit. Code lines leave out docs, Markdown,
text, data, pictures, scenes and assets; merges are left out of the commits and the lines (their branches' commits
are counted).

| Week from | Commits | Tasks finished | Median commits a task | Median code lines a task | Median hours, first commit to last |
|---|---|---|---|---|---|
| 2026-09-28 to 2026-11-02 | 0 | 0 | - | - | - |
| 2026-11-09 | 75 | 1 | 1 | 318 | 0.0 |
| 2026-11-16 | 1005 | 263 | 3 | 125 | 1.4 |
| 2026-11-23 | 492 | 150 | 2 | 165 | 0.7 |

## Per week, from the cost trailers the host already wrote

The PC's hook (`Host-*`, the earlier `tools/telemetry/install.mjs`) has written trailers since 2026-11-20 18:20 (521
commits to 2026-11-26). `node tools/telemetry/task-costs.mjs --ref 89b1e86a`: ite is input-token equivalents (new input
+ 1.25 x cache write + 0.1 x cache read + 5 x output).

| Week from | Tasks costed | Median minutes | Median cost (ite) | Median ite a code line | Merging | Checks |
|---|---|---|---|---|---|---|
| 2026-11-16 (from 11-20) | 106 | 14 | 1.21M | 11k | 0% | not measured |
| 2026-11-23 | 120 | 20 | 2.12M | 13k | 4% | not measured |

The merging share counts only merge and batch commits' own minutes, as the old trailers had no `Host-Merging`; the
checks' share needs `Host-Checks`, new in T103, so it starts at zero commits.

## The checks' times, as they were measured

| When | Check | Time | Where it is said |
|---|---|---|---|
| 2026-11-17 | every check on every task | half of each task's time | `docs/work/how-we-work.md`, "The checks, in layers" |
| 2026-11-20, PC | the Editor's tests | 12.2 min all in one call; 0.6 min the default after T21, 12.6 `--all` | `tools/CLAUDE.md`, "The tests" |
| 2026-11-20, PC | the core's long set | 19 min (40 tests) | `tools/CLAUDE.md`, "Without Unity" |
| 2026-11-21, Mac | `dotnet test core` | 7 min 20 s before T39, about 4 min after | `tools/CLAUDE.md`, "Without Unity" |
| 2026-11-22 | a batch's checks | over an hour, then about 15 min as the batch's regression test | `docs/work/how-we-work.md`, "The batch's regression test" |
| 2026-11-19 to 26 | the core's tests a landing | 13.4 min whole; 8.7 min picked by module where core code changed (1,949 min against 11,733 over 877 landings) | `docs/work/test-costs.md` |
| 2026-11-26, PC | `dotnet test core` | 12 min 26 s before T100, 4 min 53 s after | T100's commit, `tools/CLAUDE.md` |
| 2026-11-26, PC | the core's long set | did not end in 135 min (stopped) | `docs/work/HANDOFF.md` |
| standing | the quick scripted run; the guards; the nightly | under 2 min on the PC; about 25 min; about 75 min | `tools/CLAUDE.md` |

## Taking the "after"

Once the module work's last step has landed and a week of ordinary feature work has followed:

```sh
node tools/telemetry/dev-speed.mjs --since <the week after it landed>
node tools/telemetry/task-costs.mjs --since <the same date> [--price <$ a million input tokens>] --out after.md
```

Set each week's row beside the rows above: tasks finished, median commits, code lines and hours a task from git; median
minutes, cost and cost a code line, and the shares spent merging and on checks from the trailers. A week's
`Commits that said "not had"` column says how many of its commits had no cost to give; more than a few in a week make
its medians a part of the work, not the whole. The checks' times: run each check named above on the tip and set its
time beside the table's.

## Caveats

- **The history is short.** The old U1 line (now in `develop`) begins on 2026-11-13: the weeks from 2026-10-01 asked for hold nothing,
  and the baseline is two full weeks and a half. The work before was in the 5e game's repository.
- **A task id in a subject is not a finished task.** Docs commits that name a task (`docs: B07 done`, its log) count as
  its commits, so a task's span runs to its last mention; a commit naming two tasks counts for the first. "Tasks
  finished" is tasks whose last commit fell in that week, not tasks closed on GitHub.
- **Hours first to last are wall time** across machines and nights, and a task taken back up a day later spans the
  gap. The medians are steadier than the means for that reason.
- **The trailers' minutes are a session's wall time between commits**, waiting included; a cloud session's own
  commits are costed from 2026-11-27 (T103), and a subagent's work shows in its parent's transcript, so in the commit
  the parent makes.
- **The mix of work changes the numbers by itself**: the week of 2026-11-16 held many small playtest fixes, the next
  more tools and island-maker work. Cost a code line is the steadier measure; compare like weeks with like.
