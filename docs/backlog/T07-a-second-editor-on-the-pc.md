# T07. A second Editor on the PC, so two builders work there at once

**Size:** S · **Group:** process

## Goal

The user, 2026-11-17: "It would be nice to run a second unity editor on
the PC so we can evaluate more."

The PC (Ryzen 7 7700X, 8 cores; 31 GB; RTX 4080 Super; 142 GB free) runs
one Editor at about 3.5 GB and is idle most of the time a builder thinks.
Unity opens a project folder only once, but a second clone of the
repository is a second project, with its own Editor, `Library` and build
folder; the `unity` command finds the Editor by the folder it is run in.

What two builders on one machine would share, and must not trip over: the
graphics card (the frame-rate check, films and pictures measure it), the
desktop's focus (a build's window), and the backlog's lane.

## Build

1. **A second clone:** `C:\Users\Andrew\Development\boatgame-2`, on
   `u1-sailing-test`, its Editor opened once to import (`unity open`).
   Say how long the first import took and its `Library`'s size.
2. **One graphics measurement at a time:** a machine-wide lock (a file in
   the user's temp folder, with the holder's folder and start time, freed
   on exit and on a crash after a stale time) taken by every tool that
   measures time or pictures: `bench.mjs`, `film.mjs`, `shots.mjs`,
   `sky.mjs`, `water.mjs`, `surf.mjs shots`, `storm.mjs`, the pictures in
   `pace.mjs`, and the slowest-frame lines of `tour.mjs` (the rest of the
   scripted run is on a fixed step and needs no lock). A tool waiting for
   it says so and waits.
3. **Lanes:** `tools/backlog.mjs` knows `pc2`. A `pc` task can be taken by
   `pc` or `pc2` (the same machine), marked by which took it; `take pc2`
   takes the first startable `pc` task not in hand.
4. **Expected numbers:** the two PC clones are the same machine, so they
   share the PC's kept files; say whether the scripted run's hash is the
   same from both clones on the same commit (it should be).
5. `docs/backlog/README.md` ("Two builders, two machines") says how a
   second PC builder works; `unity/CLAUDE.md` names the lock.

## Done when

- Both Editors answer (`unity command eval "1+1" --result-only` → 2 in
  each folder) with both open.
- The quick scripted run from both clones on the same commit: the same
  hash.
- Two `bench.mjs` started together, one in each clone: the second waits
  for the first (their logs' times), and each's numbers are within the 7%
  rule of a run alone.
- `node --test "tools/**/*.test.mjs"` (with a test for the lock and for
  `take pc2`); lint clean.
- Free memory with both Editors open and a scripted run in each: stated.
