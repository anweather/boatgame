# Seven great cities show the houses made for them (brief 494, #1785)

**With `-city-houses-whole` (off) every building of the stilt, cap, cone, cliff, giant, hulk and salt cities is drawn from its own recipe.** Seen on the kit
bench only (the game's own kit shader, no Unity); the code compiles as Unity compiles it. **No build has been seen or timed.** The chalk city is brief 493's and keeps
its own switch.

One sheet a city, before beside now: `stilt.jpg`, `caps.jpg`, `cone.jpg`, `cliff.jpg`, `giant.jpg`, `hulks.jpg`, `grid.jpg`. Taken again by `node tools/kit-bench/scenes.mjs docs/research/looks/seven-cities-houses/views.json <folder>`, then
`python3 tools/kit-bench/cities_sheet.py`. The bench's ground is plain colours; people, stalls of the street, trees and signs are left out.

## What was done for all seven

- **The switch:** `KitCity.waiting` names what waits, `KitBuildings.FlagOf` the switch it waits for.
- **Nothing hangs in the air in a recipe** (`KitBraces`): a sign, a rack's pole or a string of goods that touched nothing gets one short arm to the nearest part that
  stands. This is in the recipes themselves, so the workshops, inns, fishmongers and landings drawn today get their arms too, switch or no switch.
- **On its ground** (`KitDoorstep`): a floor is lifted clear of the ground under it and before its door; where that leaves a drop of more than 30 cm, steps go down
  from the door to the ground, in the stuff the door stands on. A house whose own street runs on a bank up to 3.5 m over it is lifted to the street and joined to it by a
  short causeway; one door in ten of the giant, cliff and cap cities lay under its street.
- **Seen into:** the stalls of a market and the goods of an open shop were in the recipes but never drawn in a city; now they are.
- **On the water** (`CityAfloat`): below, with the hulks.

## The counts, ten cities of each kind

`dotnet run --project core/Islands -c Release -- houses-counted <city> 10 worst`. "Before" is the switch on and nothing mended; without the switch most are plain boxes.

| City | buildings | plain boxes without the switch | faults before | faults now | left, and why |
|---|---|---|---|---|---|
| stilt | 2308 | 2115 | 1476 (1 posts only, 7 ground through the floor, 1 door in the ground, 1462 door over the ground, 4 street over the door, 1 over a street) | 2 (1 over a street, 1 in the sea) | a corner 0.4 m over a lane once; a raft hut whose raft lies in 0.8 m of water, as a raft may |
| cap | 2039 | 1858 | 1436 (74 ground through the floor, 11 door in the ground, 1213 door over the ground, 138 street over the door) | 8 (2 door in the ground, 1 door over the ground, 5 street over the door) | 2 fish landings under banks over 3 m high, dug in at the door; 5 houses under streets more than 3.5 m over them; 1 step of 1 m |
| cone | 1315 | 1171 | 146 (16 door in the ground, 38 door over the ground, 92 street over the door) | 16 (3 door in the ground, 1 door over the ground, 12 street over the door) | 12 houses whose street is a causeway more than 3.5 m over them, 3 doors sunk 40 to 50 cm (two in slips, whose floor is the ship's), 1 step of 2 m |
| cliff | 2107 | 1912 | 379 (24 ground through the floor, 31 door in the ground, 96 door over the ground, 228 street over the door) | 23 (2 door in the ground, 21 street over the door) | 21 houses under streets more than 3.5 m over them, 2 doors sunk 20 to 50 cm |
| giant | 2612 | 2329 | 1060 (10 posts only, 971 door over the ground, 79 street over the door) | 0 |  |
| hulks | 1995 | 1995 | 1995 (1995 posts only) | 0 |  |
| salt (white grid) | 956 | 766 | 74 (19 door in the ground, 35 door over the ground, 20 street over the door) | 5 (2 ground through the floor, 3 door in the ground) | 2 salting houses with up to 40 cm of ground through the floor and 3 doors sunk 20 to 45 cm |

A fault is one of: a plain box or a bare roof on posts, a foot more than 5 cm off the ground, ground more than 15 cm through a floor, a door more than 20 cm in the ground
or with a step of more than 40 cm on the way out of it (most of the "door over the ground": the floor stood 30 cm over the street, on top of its own sill), its own street more than 60 cm over its door, a building in its neighbour, over a street or in the sea. Apart from these, about 2 in 100 doors have no street straight before them within 20 m;
that is the plan's, the same with plain boxes, and is left. Rope bridges of the cap city pass over 1 house in 10 by its plan; they are not counted.

## Weight, one whole city each, beside the bone city's

| City (seed) | kits | corners near | middle (150 m) | far, plain blocks (600 m) | materials near |
|---|---|---|---|---|---|
| **bone, Rik (1)** | 256 | 2,448,058 | 794,026 | 8,280 | 32 |
| stilt, Kes (5) | 245 | 640,272 | 414,928 | 14,384 | 10 |
| cap, Kath (3) | 184 | 200,472 | 135,568 | 29,516 | 15 |
| cone, Niras (1) | 232 | 400,914 | 294,922 | 13,244 | 11 |
| cliff, Fan (1) | 253 | 552,460 | 278,284 | 21,540 | 13 |
| giant, Per (1) | 340 | 768,028 | 267,892 | 52,672 | 8 |
| hulks, Magoth (1) | 2,885 | 1,129,984 | 1,005,752 | 76,372 | 8 |
| salt (white grid), Magoth (8) | 27 | 86,348 | 60,596 | 1,394 | 11 |

## City by city, as a stranger sees it

**The stilt city** (`stilt.jpg`). Best: a hill of peaked thatch on red legs, the tide temple's roof alone on the top; nobody could take it for another place, even at 1.5 km. Worst: the walls are one flat grey-brown, and the poor's yellow huts on their log rafts lie on dry ground far up the slope, where no tide comes (the plan's).

**The town in the caps** (`caps.jpg`). Best: the queen cap hall's great brown cap over everything and the market of mushrooms you walk under. Worst: the market's floor is a hard-edged lilac slab, and the walls are one flat buff, the same as before; from 1.5 km only the hall says whose city it is.

**The terraced cone** (`cone.jpg`). Best: the row of black market stalls with the fire temple's white pillars behind it. Worst: the houses are near-black boxes with flat roofs, so the street still looks like a street of boxes, and from the sea the mountain swallows the town: only the white watchtowers show.

**The cliff city of the birds** (`cliff.jpg`). Best: tall white houses with black corners and nest shelves, a whole white wall of them under the crag. Worst: each was drawn to stand against rock, and on flat ground they are blind white blocks from behind and the side (their open sides are closed now).

**The city on the giant's back** (`giant.jpg`). Best: rows of green huts with pale curved shell roofs, all alike and all roped to the same lines, like nothing else. Worst: the market is a few bare poles with stalls and no roof, and the street's bank runs straight through it; from 1.5 km the long hall no longer stands out as its box did.

**The city of lashed hulks** (`hulks.jpg`). Best: you walk on planks from ship to ship, and the market lies under the flagship's masts; before, it was bare roofs on posts in the open sea. Worst: the walkways are wide, straight and all alike and there is a lot of empty water between the hulls, so from 300 m one sees docks before ships.

**The white grid of the salt pans** (`grid.jpg`). Best: white walls, white towers and pink awnings, with the stepped salt store over all of it even from 1.5 km. Worst: in the shade the white goes flat grey, and the town is spread so thin that the street has gaps of bare ground between its houses.

## More than twice the bone city's

- **Near and in the middle: nothing.** The hulks come closest: 1.13 million corners near, of which the walkways are 430,000; 1.01 million in the middle against 0.79.
- **Past 600 m:** the hulks 9 times, the giant's 6 times, the caps 3.6 times and the cliff city 2.6 times hers. All are under 80,000 corners, in one draw a tile; the hulks'
  are the walkways' pieces, one box each.
- **Materials: nothing;** at most 15 near against her 32.

## Not known

- How long a city takes to lay, and what a frame costs: neither can be measured without a build. The walkways can be stood on by their shape's own collider, but nobody has
  walked a city: walk the hulks first.
- The hulks' street furniture (lamps, benches, signs) asks the ground where it stands, which there is the sea bed; it was so before and is not mended here.
- The giant's market stands on the ground while a street's bank crosses it; every market is laid at its plan's place, and only the bench has shown them.

## Found on the way

- **The walls are flat colour, no material to be seen,** in all seven, on the bench: left, as asked. **For brief 493, the likely cause:** since #480 the game draws a
  wall without its paint's picture, in the look's even colour, wherever the recipe does not say where on the picture the wall lies (`KitEven.Is`, `EvenDrawn`), and none of
  these cities' walls says it. Drawn alone on the bench (`bench.mjs draw rookery "gallery house"`), without that rule, the same wall shows its rock.
- `ChalkHousesTests` of the branch this was cut from stood in no test list (`core/Tests.props`), so it had never run; it is listed now and passes.
- The chalk city's market house is on neither list: with `-chalk-houses` its market is still not drawn. It stands in the new test's list of what is left, for brief 493.
- The kit bench did not start on this branch (three things it reads had been renamed or moved); mended in `tools/kit-bench`.
- `CommandLine.cs` was at its limit of lines; `CommandSwitch` is a file of its own now.
