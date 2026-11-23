# B260. The ship's plan: a hull of three levels that floats and sails, in the core

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **The user, 2026-11-22** (D21)

## Goal

The user's ship (D21): a pirate-ship style hull with a lower deck for the oars, a main deck with three masts, a wheel deck at the back and a fore deck over a cabin at the front. This task is its plan and its numbers, without Unity. The look the user showed (a photo of a small tourist pirate ship; not kept in the repo): a dark planked hull about four times as long as it is wide, low in the middle and stepped up at each end; a raised deck at the back with the wheel and windows in the flat stern under it; a raised deck at the front with a railing and a long pole out over the bow; three masts, the middle one tallest, each with cross yards and the sails rolled up along them; rope ladders from the rails up to a small platform high on the middle mast; turned railings all round; flags at the mast tops.

## Now

`BoatDesign.Ship` (B247) is 20 m by 5.5 m, 1.25 m deep, 14 t, three masts 6 m apart, 300 m2 of square sail, the sail's physics one `Sail` at the middle mast; B256 gave each mast its own sail, sheet and halyard; B257 saves it; B259 (not yet built; B261 needs it) makes the sails only for speed. `HullPlan` and `HullShape` are the pattern of a plan and its Unity part; `core/World/QuickRun.cs` and `tools/sailing.mjs` sail a boat without Unity.

## Build

1. `ShipPlan` in the core: the hull's lines (about 28 m long, 7 m wide; say the numbers chosen and why), and each level as plain shapes: the lower deck's floor and headroom, the main deck, the wheel deck, the fore deck, the cabin under it, the stern's windows, stairs at each end, the hatch and ladder down, the rails, the three masts' feet and heights (the middle tallest), the yards, the crow's nest, the pole over the bow, the oar ports along each side, the rowing place, the wheel's place, the rope ladders' feet and heads.
2. Rules the plan holds, as tests: at least 1.95 m of headroom wherever a player can walk on the lower deck and in the cabin; every level reached from every other on foot (stairs or the ladder); no walkway under 0.9 m wide; from the wheel a standing player's eyes see over the rails and past the masts' feet to the sea ahead; the oar ports above the waterline when she floats level and loaded.
3. `BoatDesign.Ship` takes its hull, weight and masts from the plan: she floats upright on the core's sea, rights herself from 40 degrees, and sails as B247's ship did.
4. A plan drawing from the numbers (side, top and each level; `tools/`, an SVG or PNG) for the user.

## Done when

- `dotnet test core`: the plan's rules above, each a test.
- Speeds in the core's quick run in a fresh wind across, broad and running, against B247's 7.0 to 9.3 knots: within 15%, or the difference said and why.
- She floats: her waterline, how far the oar ports stand over it, and her roll back from 40 degrees (the numbers).
- The plan drawing in `docs/backlog/pictures/B260/`, for the user to judge against the look.
- The check layers the change touches.

## Not in this task

- Anything drawn or walked in Unity (B261). The wheel, oars and rigging working (B262 to B264).
