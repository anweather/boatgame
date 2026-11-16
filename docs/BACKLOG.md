# Backlog: the master tracker (2026-11-15)

Every task, one row. The why and the order are in `docs/ROADMAP.md`; each
task's spec is the file in `docs/backlog/` named in its row; how an agent
works through them unattended is `docs/backlog/README.md`.

**Status:** `Ready` (a spec exists and nothing is waiting on the user) ·
`Decide` (waits on a question in the roadmap) · `Doing` · `Done` ·
`Blocked` (tried; the reason is in `docs/backlog/LOG.md`) · `Later` (no spec yet).

**Size:** S an hour or two · M half a day · L a day or more.

**Whoever finishes or stops a task changes its row here in the same commit.**

## M1. The demo holds up

| ID | Task | Size | Status | Needs | Spec |
|---|---|---|---|---|---|
| B01 | The tour sails the whole first crossing and says how long it took | S | Done | | `backlog/B01-tour-the-first-crossing.md` |
| B22 | The first crossing takes about six minutes (the user's answer to Q1) | S | Done | B01 | `backlog/B22-the-first-crossing-in-six-minutes.md` |
| B02 | Two players build the raft together (a test, and what it finds) | M | Done | | `backlog/B02-two-build-the-raft.md` |
| B19 | The view is never inside your own body (and the tour can tell) | S | Done | | `backlog/B19-view-clear-of-the-body.md` |
| B27 | Two on a deck: crew weight heels the boat; nobody stands in anybody | M | Done | | `backlog/B27-crew-weight-and-room.md` |
| B04 | Getting back aboard after going over the side | S | Done | | `backlog/B04-back-aboard.md` |
| B16 | Saves you can trust: a version, a save on leaving, the crew's places | S | Done | | `backlog/B16-saves-to-trust.md` |
| B14 | Settings: sound, mouse, resolution; kept between runs | M | Done | | `backlog/B14-settings.md` |
| B15 | The menu by gamepad, the join code too | S | Done | B14 | `backlog/B15-menu-by-pad.md` |
| B08 | The ring says what a hand is about to take | S | Done | | `backlog/B08-ring-says-what.md` |
| B17 | Frame rate measured with everything in, and what it costs | S | Done | | `backlog/B17-frame-rate-again.md` |
| B20 | Housekeeping: the polar probe rerun, the glossary in order, stale docs | S | Done | | `backlog/B20-housekeeping.md` |
| B03 | Tying up at the dock | M | Done | | `backlog/B03-tying-up.md` |
| B06 | Surf that is waves: rollers by distance from the shore, and the boat feels them | L | Ready | | `backlog/B06-surf-that-is-waves.md` |
| B07 | The storm looks like a storm | M | Ready | | `backlog/B07-the-storm-looks-it.md` |
| B05 | Sound: what is missing, and levels by number | M | Ready | | `backlog/B05-sound.md` |
| B35 | The first crossing's wind: a steady breeze from the wreck island straight to the village, from building the raft to arriving; the weather's own after (the user, 2026-11-16) | S | Done | | `backlog/B35-the-first-crossings-wind.md` |
| B36 | The tiller made plain: a rudder blade seen under the stern, turning with the tiller (the user, 2026-11-16: "is it obvious which way you turn it") | S | Blocked | the longship's helm kneels with its eyes below its own stern, so no blade there can be seen from it (branch `task/B36-the-rudder-seen`; raft and canoe pass) | `backlog/B36-the-rudder-seen.md` |
| B37 | A jump puts the raft on the water where it is, not at a fixed height (found by B35: `Castaway.Put` sets 0.2 m at the village and 0.3 m in the storm, so a jump into a high sea can throw the raft out of the water in its first second; the storm stretches' 26 degree pitch at 0.5 s looks like this; the tour has `TourRunner.Afloat` for its own puts) | S | Later | a spec | `backlog/LOG.md`, B35 |
| B38 | `tools/tour.sh` marks the build made only once it was (found by B35: the stamp is touched before the build, so a build that fails to start leaves the next tour on the old build) | S | Later | a spec | `backlog/LOG.md`, B35 |
| B21 | Leaving the village under sail | M | Decide | Q3 | |
| B34 | Hanging on to the raft's side in the storm, the view goes inside its logs (42 to 44% of frames; found by B04) | S | Later | a spec | `backlog/LOG.md`, B04 |
| B33 | The raft makes no way running before a light wind once a sea has built from another quarter (found by B01: 0.15 m/s at minute 14 of the world's clock, in 1x and 8x alike) | M | Later | a spec | `backlog/LOG.md`, B01 |
| B28 | Voices heard by people; the horn by ear | S | Blocked | two people, two machines | (the user's: host online from the menu, talk, walk apart, pick up the horn) |

## M2. A reason to go and a reason to come back

| ID | Task | Size | Status | Needs | Spec |
|---|---|---|---|---|---|
| B09 | Flax: something to find and carry home (Q4 answered: flax) | M | Ready | | `backlog/B09-something-to-carry.md` |
| B10 | The village weaves it into a bigger sail, and the raft is faster for it (Q4, Q5 answered) | L | Ready | B09 | `backlog/B10-the-village-makes.md` |
| B11 | Washed up: losing the boat is not the end | M | Ready | | `backlog/B11-washed-up.md` |

## M3. Finding your way

| ID | Task | Size | Status | Needs | Spec |
|---|---|---|---|---|---|
| B13 | Smoke means a village: seen-from-afar as its own thing, for every village (Q2 answered: no beacons) | M | Later | a second village | `backlog/B13-beacons.md` |
| B31 | A volcano: a plume seen from far off, an eruption now and then | L | Decide | Q9 (the user said "maybe") | |
| B12 | A mark to hold a heading by | M | Later | D16 step 3 is not designed | |
| B23 | The first chart | L | Later | P3 on paper (Q7) | |
| B24 | A compass, found | M | Later | B12 | |

## M4. A game around it

| ID | Task | Size | Status | Needs | Spec |
|---|---|---|---|---|---|
| B25 | A start screen; a world per save | M | Later | B16 | |
| B26 | The updater (Velopack, from the 5e game: D1) | M | Later | | |
| B29 | Quality settings; the benchmark on an RTX 4070 and one weak machine | M | Later | B17, another machine | |
| B18 | A figure of our own in place of the dressed robot | M | Decide | Q6 | |
| B32 | Villagers: adults and children, men and women, pets; life in the village (the user, Q5: "eventually") | L | Later | Q6 (the figure), B10 | |

## Later, unsorted

**Effects on the cells of a boat's model** (the user, 2026-11-16): the models cut into cells, each with its own
state, the way the Punchy game's chemistry does it (wood damp, wet, burning, and an effect spreading cell to cell
over a larger boat), without the spells. Not on the sea's water, or only at a coarser grain than on the models.
Look at `Punchy-chemistry` on this machine first.


Food and water on a crossing · tiring in the water · tides over a reef ·
seasons · fog · the rogue wave · the song's verses and the special island ·
the myth islands · villagers with jobs · research · better boats (U3) · the
longship and a crew to row it · charts as items · whales, weed lines ·
bushes, rocks, paths and fresh water on islands · real caves · ropes that
are ropes.

## Done (for the record; the detail is in git and `docs/HANDOFF.md`)

The sea, the weather, the sky, day and night, islands, birds, fish, reef and
tunnels (D10 to D15) · three hulls and a raft on one physics, breaking a mast,
lashing boats (D4, D9) · first-person hands, going ashore, swimming, diving ·
multiplayer through Relay, voices, the horn · the anchor · the village's look,
its fire, smoke and dock · the wrecked beginning and the raft built from parts
(D16) · hanging on, hauling aboard, pulling a crew mate up, diving off ·
falling off a tipped deck · four jump-ahead points · the menu, save and load ·
the tour and F10 notes · Alpha 0.0.1 to 0.0.4 released.
