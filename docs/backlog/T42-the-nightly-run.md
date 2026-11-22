# T42. The nightly run: a build of the tip played through its problem areas, filmed

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **The user, 2026-11-22**

## Goal

The user, after the 0.0.10 playtest found ten problems: "Figure out how to get some guardrails in place so we
don't regress gameplay and visuals too much. Maybe a nightly playthrough of problem areas? Videos of issues?"

Every task is proved once, by its own tool (`tools/hands.mjs`, `hut.mjs`, `jump.mjs`, `fog.mjs`, `gust.mjs` and
some sixty more), and never run again. The scripted runs catch a change in the sailing's numbers but not a body
inside the mast, a muddy horizon or a flickering raft. Most of 0.0.10's problems were things that once worked.

## Build

1. `tools/nightly.mjs`: on the PC, unattended, from a clean clone of `origin/u1-sailing-test` (its own folder,
   never the builders' clone): build, then run in turn
   - the guards (T44) against the build, each pass or fail with its number;
   - the playthrough: a fixed route through the problem areas in the build, filmed in first person and from
     outside the body (walk the village and up the hill, into a hut, onto the dock, take a moored raft, row,
     raise the sail, steer, jump off at the dock and in deep water, swim under the raft, sail toward the forest
     island, a sunset and a night at sea, a storm's edge), a short film for each stop;
   - the golden views (T43);
   - two players (`net.mjs` plain, moored, hands) and the frame rate (`bench.mjs`, one round);
   - errors and exceptions in the build's log, each counted.
2. A report folder per night outside the repo (`C:\Users\Andrew\Nightly\<date>\`) with an `index.html`: what
   failed first, then each stop's film beside last night's, the golden views that moved, the numbers against last
   night's, the commits since last night. A one-line summary appended to `C:\Users\Andrew\Nightly\summary.md`.
3. Started by Windows Task Scheduler at 03:00 (a `tools/nightly-install.mjs` to add and remove the task). It takes
   the graphics lock, waits for builders' work to end (or skips the night and says so), and never leaves anything
   running. A run takes under two hours.
4. The curating session reads the summary each morning, makes a task of each failure, and sends the user the
   failing stops' films.

## Done when

- One full night run, started by the scheduler, its report and films; a second run the next night compared with
  the first.
- `tools/CLAUDE.md` and `docs/backlog/README.md` say how it runs and what to do with a failure.
