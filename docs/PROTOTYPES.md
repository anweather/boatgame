# Prototypes

Paper first. Each prototype answers one question, cheaply, before anything is
built in Unity. Keep the questions apart: "is sailing fun", "is risk fun",
"is mapping fun" and "does the water feel real" are four questions.

| # | Prototype | Answers | Rules |
|---|---|---|---|
| P1 | Sailing board | Is working the wind fun, or a chore? Do boats feel different? | `paper/P1-sailing-board.md` |
| P2 | The crossing | Is "my boat isn't good enough" tension, or frustration? Do signs make hidden danger fair? | `paper/P2-crossing.md` |
| P3 | Charting | Is making a map fun as a main goal? | `paper/P3-charting.md` |
| P4 | Two web toys | Does the hull model feel right? (side view: buoyancy, tipping, water sloshing in the hull; top view: sailing with keel and drag) | skipped: U1 answers it in Unity |
| U1 | The sailing test | Is driving a boat fun? The water and boats for real | below; started |
| U2 | Building boats | Is gathering on an island and building a boat from it fun? | below; not started |
| U3 | Better boats | Does a new resource make a boat you can feel is better (and different)? | below; not started |
| P5 | The village | Does coming home to a village that worked while you were away pull you back out? Are jobs without micromanaging enough to care about? (D6) | not written |

P1 to P3 need: hex paper (or squared paper), pencils, a few tokens, a screen
(a book standing up) for the keeper, and the boat cards in `paper/boats.md`.
**No dice, no shuffled cards** (D2).

P2 and P3 chain: the chart you make in P3 is the one you sail with in P2.
That's the loop we most want to feel.

## What we write down after each play

- Time played, and whether anyone wanted to play again.
- The moment people leaned in, and the moment they checked out.
- Each rule that got argued about.
- What we'd change, as a list, and which change goes into the next play.

Notes go in `docs/playtests/` (one file per session, dated).

## U1: the sailing test

Started 2026-11-14, ahead of P1 and P2: the core of the game is water that
feels real and boats that feel good to drive with friends, and paper can't
answer how a boat *feels*. P4's question (does the hull model feel right)
moved here. The scene is `unity/Assets/Boat/Scenes/SailingTest.unity`
(**Boat > Build Sailing Test**); how to drive it is in `unity/CLAUDE.md`.

1. **The sea on a shared clock.** Done for one machine: `SeaWaves` is one
   function of position, time, seed and weather (wind sea plus a swell), the
   shader and the CPU use the same numbers, and `SeaClock` is the hook for the
   network's time (D3).
2. **Three hulls** (raft, canoe, longship) with per-triangle buoyancy and
   drag (Kerner), wave-making drag, a sail, oars and a rudder. Done; the
   numbers are in `playtests/2026-11-14-U1-probe.md`. A test island with a
   reef, a gap, a lagoon and rocks shows draft: the longship grounds on the
   reef, the canoe crosses it.
3. **Water in the hull** as sloshing mass, and bailing. Done (`Bilge`): water
   comes over any stretch of gunwale under the sea and through leaky seams,
   adds its weight, runs to the low side of the hull and sloshes; a full
   hull floats awash (swamped); the raft's logs let it run through. Hold B
   to bail (until hands, step 4). The hulls are drawn open, with the water
   in them.
4. **Two players on one deck**, online: one steers, one trims or rows, with
   bodies and two hands each (D7). **Aboard with two hands: done, for one
   player** (`Sailor`, `Handle`): you kneel in the boat with the horizon
   level, and the left and right mouse buttons take hold of what you look
   at: the tiller (A/D steers), an oar (W/S rows; one in each hand, A/D
   turns), the sheet (W eases, S hauls in), the halyard (W raises, S lowers)
   or the bucket (W/S bails; carry it about). Each hand on an oar is one
   rower, so one player barely moves the longship. The helm keys are still
   there on F1. **Next: online** (Netcode, D1), each player sending what
   their hands do.
5. **The updater** wired up from the start.
6. **Probes:** `tools/polar.sh` (each boat's polar) is the first. Still to
   write: two machines put the same boat on the same wave. `polar.sh
   --sail 0.5` sails reefed and reports the most water each boat shipped.

**What U1 has to show:** someone who has never sailed gets the canoe across
the lagoon and out through the gap, and wants to try the longship. Play it
and write it up in `playtests/`.

## U2: building boats (after U1 is fun)

Gather on a small island (wood, resin, fibre), then build one of the boats
from `paper/boats.md`'s "What a boat needs to build". Each resource sets a
number in the boat's design (D4), so what you built from is what you sail.
A paper pass first is cheap: is the gather-and-build list a chore or a goal?
With D6, villagers make the parts (rope, pitch, cloth) from what you bring
back, and the players build the boat itself in the boatyard.

## U3: better boats (after U2)

New resources, found further out, change a design: better wood (a lighter,
stiffer hull), pitch (no leaks), sail cloth (more sail, stronger in a gale),
a keel timber (less leeway, but more draft). Bigger boats have pros and cons
that come out of the physics: faster, steadier, more cargo and crew, but they
draw more (the reef keeps them out of the shallows), need a crew to row and
turn slowly. No motors: oars and sails only.
