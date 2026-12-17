# Experiment #1168: binding a lashing by hand

**Verdict: needs Unity to tell, and the outside half says it is worth building.** The question (how long a good lashing takes, whether two players bind one each and call it, whether a sloppy one's failure reads as their own doing) needs players. The core can say whether the turns would matter. They would, in a way a crew can learn:
- **3 turns** of 8 break at the dock.
- **4 turns** hold at the dock, but already show red on the helm's beam strain (87%). In wind 5 they snap on every point of sail.
- **5 turns** hold in wind 5, and in wind 7 off the wind.
- **6 turns** are needed in wind 3 on a beam reach or running, where the boat goes fastest through the swell.
- Close-hauled in wind 7 the beams reach 90% of full strength, so they need all **8**.

So "bind it well before a hard beat" is a real choice, and the dock shows its warning sign before the boat leaves.

One part of the idea is not there yet. The issue speaks of "the strain sign D9 already shows", but a beam has no creak or flex today. Its strain is only the number on the helm's display (amber over 60%, red over 80%; `HelmHud.Strains`). The creaking `SeaSound` plays is for the mast alone. A hand-bound lashing would need a beam's own creak in the world (D7, D24: no number to read).

## The question

Lashing two hulls into a catamaran is now one act: let go of a spar while looking at the other hull and it lashes at once (`SailorHands`, `BoatLashing.Lash`), its strength set by the hulls and the gap alone (`LashPlan`, B340). Would binding it by hand (alternate pulls of the two hands, a turn each, up to eight; the beam as strong as its turns) be a craft players enjoy, or a chore? From "Building Better Crafting Systems" (Architect of Games); the note `docs/research/videos/notes/craft-2026-12-16-architect-of-games-crafting-systems.md`.

## What was built

`core/Experiments/E1168/` (`dotnet run -c Release --project core/Experiments/E1168 -- <folder>`, under a minute), a console program that changes nothing in the game.
- **The boat:** two village canoes `LashPlan.Gap` apart (1.20 m), lashed with two beams (fore and aft) in the core's boat (`CoreBoat.Lash`). The beam's load is worked out as `BoatLashing` bends a beam in play: the joined hull's weight, the water on it and its acceleration, times the span, over the beams.
- **Each beam at full strength:** `LashPlan.Strength(800, canoe, gap)`, 800. A lashing of n turns would hold n/8 of that.
- **The crew and sail:** a helm sits in the first canoe with the sail set, on the swell of the tour's hour (1.29 m, 101 m long).
- **The runs:** winds 0 (with no swell and the sail down), 3, 5 and 7, each at four points of sail (close-hauled, a beam reach, a broad reach, running). In each, the heading is held: 30 s to settle, then 180 s sailed.
- **What was measured:** the most load on a beam, the loads it is over 1% and under 1% of the time, and the fewest turns that would hold it, keep it out of red and keep it out of amber.

## What was measured

From `measure.txt` (the load as a share of an eight-turn beam's strength):

| wind | most load, by point of sail | turns to hold | turns out of red | 4 turns |
|---|---|---|---|---|
| 0, at rest | 43 to 44% | 4 | 5 | holds, at 87% |
| 3 | 59 to 73% | 5 to 6 | 6 to 8 | snaps |
| 5 | 52 to 58% | 5 | 6 | snaps |
| 7 | 53 to 57%; 90% close-hauled | 5; 8 close-hauled | 6; more than 8 close-hauled | snaps |

- **Most of the load is steady.** 43% of a full beam is there at rest, with the sea flat and the sail down. That is the weight the first canoe carries (the helm, the mast and the rig) shared through the beams with the second. The sea and the sail add 10 to 30% on top, more in gusts and when close-hauled.
- **Wind 3 loads the beams more than wind 5 here.** The boat sails faster in it at these headings (5.0 to 5.3 m/s close-hauled and reaching). It is the speed through the swell that loads them, not the wind level itself.
- **Not modelled:** a sail on the second hull (the core puts its sail on the first only), the beams' own share of a wave lifting one hull at the bow and the other at the stern, and grounding. Each would add load, so these are the least the beams carry.

## If taken: the Unity half

The play the issue asks for, in the boat workbench scene (`Scenes/Modules/BoatWorkbench.unity`):
1. A spar let go across two hulls lies there unlashed, held by a soft spring.
2. Alternate pulls of the two hands bind it: each pair adds a drawn turn, up to eight. The beam's strength is `LashPlan.Strength` times turns over eight.
3. A beam creaks and flexes as its strain passes 60%, a sign in the world, not only the helm's number.
4. Two players bind the fore and aft beams of two canoes, once quick (four turns) and once with care (eight), then sail into wind 5.

The numbers above say what they should find: the quick one shows red at the dock and snaps under sail; the careful one holds. How soon it snaps is for that run to measure; the core gives only the most load in three minutes. What only players can answer: how long eight turns take (the aim is under 20 s a beam), whether they share the work and call it, and whether they care.
