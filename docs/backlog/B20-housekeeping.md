# B20. Housekeeping

**Size:** S · **Milestone:** M1 · **Needs:** nothing

## Goal

The checks that have not been run since things changed under them are run,
and the documents say what is true.

## Build, each its own small commit

1. **The boat speed tables.** `tools/polar.sh Raft`, `Canoe` and `Longship` (and
   `--outrigger`) have not been run since: every boat's inertia was found to
   be wrong and put right (`Boat.SetUpBody`); the raft got a bigger sail
   (6 to 9 m2), less drag (`BoatDesign.slips` 0.35) and stronger oars. Run
   them, put the tables in `docs/playtests/` beside the first
   (`2026-11-14-U1-probe.md`) as a new dated file, and say in it what
   changed: speeds, heel, sideways drift, water shipped. If a boat other than the
   raft now flips over or will not sail, that is a finding for the log and a
   tracker row, not something to tune here.
2. **`tools/fast.sh`** (the motor canoe at full throttle): the same. Its
   numbers were taken with the wrong inertia.
3. **The other tools still run:** `tools/shots.sh`, `sky.sh`, `water.sh`,
   `film.sh` each once, to the end, without an error. Several of them hide
   the debug panel and the frame meter, which are now hidden by default, and
   some place the player at the old start: fix what is stale. Do not judge
   their pictures.
4. **The glossary** (`docs/GLOSSARY.md`) is in alphabetical order but for
   entries added in a hurry (Anchor, the start, Dock, Horn). Put it in order.
   Add what the game now has and the glossary lacks: frame (the raft's),
   breaking wave, skip point (a way past the beginning), playtest note
   (F10), scripted run, menu, starting island. One or two lines each, in
   the glossary's plain style.
5. **`unity/CLAUDE.md`'s table** has one row for `Scripts/Land/` and a
   second "(more)" row: make it one. Its `Scripts/Play/` row has grown to a
   paragraph of history: say what is there now, shortly.
6. **`README.md`** still says "We are in the prototype phase: paper
   prototypes, and a first Unity sailing test". Say what there is (an alpha
   that begins wrecked and can be played by two), and point at
   `docs/ROADMAP.md`. Its table lacks the roadmap and the backlog folder.
7. **D1 to D16's "As built"**: read each ADR's status line against the code
   and correct any that is out of date (D9, boats are made of parts: the raft
   is now built from parts on the beach; D6, the village: its look exists;
   D7: running and a jump were added, which are not new jobs but are new
   inputs: say so).
8. **`docs/PROTOTYPES.md`**: U1's and U2's state.

## Done when

- A new file in `docs/playtests/` with the boat speed tables and what changed.
- Each tool in step 3 ran to its end (its last line of output in the log).
- `grep -n "^\*\*" docs/GLOSSARY.md` is in order.
- Nothing in `README.md`, `unity/CLAUDE.md` or an ADR's status line
  contradicts the code (the agent lists what it corrected).

## Not in this task

- Tuning any boat. Rewriting `docs/IDEAS.md`. New decisions.
