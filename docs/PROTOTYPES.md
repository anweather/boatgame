# Prototypes

Paper first. Each prototype answers one question, cheaply, before anything is
built in Unity. Keep the questions apart: "is sailing fun", "is risk fun",
"is mapping fun" and "does the water feel real" are four questions.

| # | Prototype | Answers | Rules |
|---|---|---|---|
| P1 | Sailing board | Is working the wind fun, or a chore? Do boats feel different? | `paper/P1-sailing-board.md` |
| P2 | The crossing | Is "my boat isn't good enough" tension, or frustration? Do signs make hidden danger fair? | `paper/P2-crossing.md` |
| P3 | Charting | Is making a map fun as a main goal? | `paper/P3-charting.md` |
| P4 | Two web toys | Does the hull model feel right? (side view: buoyancy, tipping, water sloshing in the hull; top view: sailing with keel and drag) | not written yet |
| C1 | The water and boat core | Do the sea and the hull model make the boats differ the way the cards say, with risk from the physics? | Built: `docs/design/water-and-boats.md`, `core/Sea/` |
| U1 | First Unity test | The water and boats for real | below |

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

## U1: the first Unity test

Only after P1 and P2 say the sailing and the risk are worth it:

1. **The sea on a shared clock:** `Ocean.cs` and its shader, copied from the
   5e game, changed to draw `rules/sea.json`'s waves (the same sum as
   `core/Sea/Waves.cs`) on the network's time, with foam from the same
   Jacobian.
2. **The boats from the core** (C1): Unity draws `core/Sea`'s boats and feeds
   it input; the hull model, foils, sail and bilge are already built and tested.
3. **Two players on one deck**, online.
4. **The updater** wired up from the start.
5. **Probes** (scripted pass or fail scenarios, from the 5e game's
   `tools/probe.sh`) that replay the core's scenarios in the scene, for
   example: the dugout swamps lying beam on to a strong sea and the longship
   doesn't; the raft can't make ground upwind; two machines put the same boat
   on the same wave.
