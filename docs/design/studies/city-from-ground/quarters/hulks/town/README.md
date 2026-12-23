# The city of lashed ships, as a town

The landing quarter (`../README.md`) held to `town.md` of the make-a-place method (branch `chore/T162-video-research`), first as it was, then mended.
**Look first at `key-map.png`, then `walks.png`, then `hawser-street-night.jpg`.** In every map the left or upper half is before, the other now.

| | Before | Now |
|---|---|---|
| Homes, people | 33; 55 grown, 35 children | 38; 63 grown, 43 children |
| Fresh water, the walk | median 217 m, worst 278 m (the island's spring) | median 32 m, worst 56 m |
| A children's green | none | three; median 58 m, worst 97 m |
| The market | median 105 m, worst 153 m | median 91 m, worst 157 m |
| Work | median 105 m, worst 184 m | median 92 m, worst 186 m |
| The landing | median 74 m, worst 172 m | median 88 m, worst 174 m (the new homes lie farther out) |
| The busiest gangway | 181 people in an hour, on the only one, 2.1 m wide | 122, and 89 on the second |
| The main street lit (within 7.5 m of a lamp) | all | all |
| Every other way (within 12.5 m) | 99% | all |
| The flagship's mark sail seen from | 87% of the streets | 81% (the poor lane closed in) |

## What it lacked, and what was done

- **Water.** Nothing to drink nearer than the island. Now six **scuttlebutts**: a tun under a funnel of sail that catches rain, a dipper, a bench. One at each meeting of ways.
- **Children.** Nowhere to play. Now the **grass ship** (a hulk filled with island earth, one crooked tree, swings, a boat to climb) on the berth the pump
  mender's hull had; the **captains' green** (a boat full of water for toy boats, a seesaw, a ship's wheel); the **net green** (cargo nets slung over the water).
- **Works.** The wreck was being broken upwind, beside the rich. It is now in the south-east on the mud bank, downwind, with a float for its timber and a 2.4 m way to the quay.
- **Squares.** The market was the only place to stop. Hawser Street now arrives at the **Crossing**, with water, a cook's fire and benches; the inn has tables and a fire basket on the quay.
- **The way to the market.** Everybody climbed one gangway. There is a second on the west.
- **Loops.** Three rows ended in open water in the west. The **Windward Walk** joins them, past gardens grown in old boats.
- **The edge.** The city is open, as ruled. It has a **watch** of lashed spars with a bell and a fire basket at the landing, and a **lifting plank** on the way to the island.
- **The poor lane** was open water. Six more half hulls, seven lean-tos, and washing and nets over it now make it a lane.

## What is still weak

- The market is over 100 m from 16 homes and the landing from 15: the quarter is 170 m long.
- The upper Squeeze, a lane 1.8 m wide, carries about as many feet as the upper main street: it is the straight way from the west rows to the new gangway.
- Smoke, wind and flow are this study's own sums: two trips for water at dawn, one at noon, everyone to the market at dusk, 14 loads a works a day.

## To take it again

- Numbers: `dotnet run --project core/Islands -c Release -- hulk-town <folder>`; maps: `node tools/kit-bench/lashed-maps.mjs before now .` in this folder's paths.
- Pictures: `node tools/kit-bench/scenes.mjs views.json <folder> [--only name]` (`FINE=1` before it for a quick draft).
- Code: the plan `IslandMaker/City/Villages/HulkLanding.cs`, the walks `Villages/HulkTown.cs`, the new things `City/HulkLandingTown.cs`. Held by `HulkTownTests`.
