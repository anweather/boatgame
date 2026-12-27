# Seven great cities show the houses made for them (brief 494, #1785)

**With `-city-houses-whole` (off) every building of the stilt, cap, cone, cliff, giant, hulk and salt cities is drawn from its own recipe.** Seen on the kit
bench only (the game's own kit shader, no Unity); the code compiles as Unity compiles it. **No build has been seen or timed.** The chalk city is brief 493's and keeps
its own switch.

One sheet a city, before beside now: `stilt.jpg`, `caps.jpg`. Taken again by `node tools/kit-bench/scenes.mjs docs/research/looks/seven-cities-houses/views.json <folder>`, then
`python3 tools/kit-bench/cities_sheet.py`. The bench's ground is plain colours; people, stalls of the street, trees and signs are left out.

## What was done for all seven

- **The switch:** `KitCity.waiting` names what waits, `KitBuildings.FlagOf` the switch it waits for.
- **Nothing hangs in the air in a recipe** (`KitBraces`): a sign, a rack's pole or a string of goods that touched nothing gets one short arm to the nearest part that
  stands. This is in the recipes themselves, so the workshops, inns, fishmongers and landings drawn today get their arms too, switch or no switch.
- **On its ground** (`KitDoorstep`): a floor is lifted clear of the ground under it and before its door; where that leaves a drop of more than 30 cm, steps go down
  from the door to the ground, in the stuff the door stands on.
- **Seen into:** the stalls of a market and the goods of an open shop were in the recipes but never drawn in a city; now they are.
- **On the water** (`CityAfloat`): below, with the hulks.

## The counts, ten cities of each kind

`dotnet run --project core/Islands -c Release -- houses-counted <city> 10 worst`. "Before" is the switch on and nothing mended; without the switch most are plain boxes.

| City | buildings | plain boxes without the switch | faults before | faults now | left, and why |
|---|---|---|---|---|---|
| stilt | 2308 | 2115 | 1472 (1 posts only, 7 ground through the floor, 1 door in the ground, 1462 door over the ground, 1 over a street) | 2 (1 over a street, 1 in the sea) | a corner 0.4 m over a lane once; a raft hut whose raft lies in 0.8 m of water, as a raft may |
| cap | 2039 | 1858 | 1298 (74 ground through the floor, 11 door in the ground, 1213 door over the ground) | 3 (2 door in the ground, 1 in a neighbour) | 2 fish landings under banks over 3 m high, dug in at the door (a jetty as high as the bank would be no landing); a flight of steps that reaches 1.1 m into the next plot, once |

A fault is one of: a plain box or a bare roof on posts, a foot more than 5 cm off the ground, ground more than 15 cm through a floor, a door more than 20 cm in the ground
or with a step of more than 40 cm on the way out of it (most of the "door over the ground": the floor stood 30 cm over the street, on top of its own sill), a building in its neighbour, over a street or in the sea. Apart from these, about 2 in 100 doors have no street straight before them within 20 m;
that is the plan's, the same with plain boxes, and is left. Rope bridges of the cap city pass over 1 house in 10 by its plan; they are not counted.

## Weight, one whole city each, beside the bone city's

| City (seed) | kits | corners near | middle (150 m) | far (600 m) | materials near |
|---|---|---|---|---|---|
| **bone, Rik (1)** | 256 | 2,448,058 | 794,026 | 8,280 | 32 |
| stilt, Kes (5) | 245 | 640,152 | 414,808 | 14,384 | 10 |
| cap, Kath (3) | 184 | 195,480 | 130,576 | 29,516 | 15 |

## City by city, as a stranger sees it

**The stilt city** (`stilt.jpg`). Best: a hill of peaked thatch on red legs, the tide temple's roof alone on the top; nobody could take it for another place, even at 1.5 km. Worst: the walls are one flat grey-brown, and the poor's yellow huts on their log rafts lie on dry ground far up the slope, where no tide comes (the plan's).

**The town in the caps** (`caps.jpg`). Best: the queen cap hall's great brown cap over everything and the market of mushrooms you walk under. Worst: the market's floor is a hard-edged lilac slab, and the walls are one flat buff, the same as before; from 1.5 km only the hall says whose city it is.

## Found on the way

- **The walls are flat colour, no material to be seen,** in all seven, on the bench: written down and left, brief 493 looks for the cause for all.
- `ChalkHousesTests` of the branch this was cut from stood in no test list (`core/Tests.props`), so it had never run; it is listed now and passes.
- The chalk city's market house is on neither list: with `-chalk-houses` its market is still not drawn. It stands in the new test's list of what is left, for brief 493.
- The kit bench did not start on this branch (three things it reads had been renamed or moved); mended in `tools/kit-bench`.
- `CommandLine.cs` was at its limit of lines; `CommandSwitch` is a file of its own now.
