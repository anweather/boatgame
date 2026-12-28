# Seven great cities show the houses made for them, in their own stuff (briefs 494 and 496, #1785)

**With `-city-houses-whole` (still off) the walls and roofs of the stilt, cap, cone, cliff, giant, hulk and salt cities show what they are made of, and every door and window is closed.** Seen on the
test bench only (the game's own kit shader, no Unity); the code compiles as Unity compiles it. **No build has been seen or timed: the frame rate and the wait for a city are for the PC to say.**
The chalk city keeps its own switch (`-chalk-houses`).

One sheet a city, before (brief 494) beside now: a house from 5 m at noon and at night, its corner, a street, the market, the city from 300 m. Look first at `hulks.jpg`, `cliff.jpg` and `stilt.jpg`.

## What a stranger sees now (496)

| City | Walls and roofs | Doors and windows | The named faults |
|---|---|---|---|
| `caps.jpg` | pale daub over upright stalks that show where it has fallen off; cap's skin in fine rays; tuff in rough courses; shelf fungus sawn to boards | a board door or a plaited mat; panes of scraped skin | the market's lilac slab is trodden earth with a worn bank round it |
| `cone.jpg` | black, rust or grey stone in courses, pale pumice above | board doors in pumice frames | thatch: a pitched roof where nobody walks on the roof, a skirt of it round the flat ones |
| `cliff.jpg` | whitewash over rubble, bare stones where it wore off, black corner stones, turf on top | board doors, shutters | windows on both sides and the back of the walled houses |
| `giant.jpg` | hides sewn edge to edge, roofs of lapped scales, laid cord | a hide or a mat hung in the door; a flap over the window | the market has a roof of scales, and stands 28 m off, clear of the raised street |
| `stilt.jpg` | split palm bound with withies, leaf in rows, red posts | a mat in the door; a flap over the window | see below |
| `grid.jpg` | salt blocks in courses, or salt plaster with a few flakes off | palm doors, small panes | none was named |
| `hulks.jpg` | tarred strakes, bare planks, patched sails | board doors, panes of scraped skin | masts, stays, sails and raised sterns on the hulls; walkways 1.2 to 2.5 m wide that bend; about 1,100 empty hulls moored in the open water |

- **Streets differ, houses a little:** each street has one of three tones, one house in five or so is a tone off, and a roof goes by its own age.
- **The poor's raft huts** now lie only where the ground is within 1.7 m of the sea, whoever's plot that is (14 in Kes). The 40 poor plots farther up keep their hut, on low stilts instead of a raft. No plot moved, so
  nobody's home did.
- **Lit windows** shine through the panes as in the other cities. The stilt and giant houses had no window at all; each has one on a side now.
- **Raised streets' walls** are in each city's stone.

## Would one know the stuff without being told?

- **Yes:** the hulks' planks and sails, the stilt city's palm and leaf, the giant's sewn hide and scales, the cliff's whitewash, the caps' tuff.
- **Nearly:** the caps' roofs could be taken for rust, the cone's rusty streets for brick, the salt plaster for old lime.
- **From the sea the cone is still faint.** Its thatch shows as a few bright roofs, but the mountain is far larger than the town and hides much of it.
- **The salt houses' street walls are still blank:** its courtyard houses look inward, as the guide has it.
- A painting repeats every 2.6 to 5 m, which one sees on the salt city's longest walls.

## Weight, one whole city each

"Before" is brief 494's. The bone city is the measure: 2,448,058 corners and 32 materials near.

| City (seed) | corners near, before | now | middle, before | now | far, before | now | materials near, before | now |
|---|---|---|---|---|---|---|---|---|
| stilt, Kes (5) | 640,272 | 715,878 | 414,928 | 430,228 | 14,384 | 14,312 | 10 | 16 |
| cap, Kath (3) | 200,472 | 256,320 | 135,568 | 160,504 | 29,516 | 29,516 | 15 | 19 |
| cone, Niras (1) | 400,914 | 533,906 | 294,922 | 352,954 | 13,244 | 16,808 | 11 | 17 |
| cliff, Fan (1) | 552,460 | 852,750 | 278,284 | 376,396 | 21,540 | 25,620 | 13 | 20 |
| giant, Per (1) | 768,028 | 919,364 | 267,892 | 299,668 | 52,672 | 52,690 | 8 | 12 |
| hulks, Magoth (1) | 1,129,984 | 1,845,540 | 1,005,752 | 1,553,376 | 76,372 | 78,772 | 8 | 12 |
| salt, Magoth (8) | 86,348 | 106,460 | 60,596 | 68,252 | 1,394 | 1,394 | 11 | 16 |

**None is over the bone city near. In the middle distance (150 to 600 m) the hulks are about twice hers** (794,026). `CityAfloat.MooredShare` and `MooredMost` say how many hulls are moored.
No new shader and no new form of one. The new paintings are made by code. Off, none of it is made.

## How it is done

`CityDress` lays a city's stuff on a finished building and closes its openings (`KitHole`, which the chalk city uses too). `SevenCitiesDress` says what each city is made of. `CityDressParts` has the thatch and
the windows for blind walls, `HulkCityRigs` the masts and the empty hulls, `TownStuffPaint` the paintings.

## For whoever looks on the PC

- Walk the hulks' walkways where they bend, and the boards out to the hulls' doors: five of Magoth's 196 buildings lie too far from a walkway for one.
- Whether the courses and the whitewash shimmer from 30 to 80 m as one walks.
- The seconds until a city stands, and frames in the hulks and the cliff city.
- The bench's ground and streets are plain colours; people, signs and trees are left out. "Night" there still has a red sun low on some walls.

## What was proved

- `SevenCitiesDressTests`: no wall or roof is drawn in one even colour but for a list with reasons (glow moss, lanterns, black glass, sulphur, wax, panes, pearls, eggs, soot-dark straps); every opening
  is closed; streets differ; off, nothing is made; each named fault stays mended.
- All of `Tests.Kit` (213) and `Tests.Materials` (36); in `Tests.Islandmaker` the seven cities', the chalk houses', the city blocks', buildings', colours' and kit mesh classes (106); the lint ("no errors"); Unity's compilers.
  The long city plan tests and the rest of the core set were not run.
- `houses-counted`, fewer cities than in the table below: the first stilt and giant cities (983 and 1,225 buildings) have none of its faults but doors with no street straight before them (8 and 31), as before.
- Pictures again: `BENCH_SWITCHES=-city-houses-whole node tools/kit-bench/scenes.mjs docs/research/looks/seven-cities-houses/views.json <folder>`, then `python3 tools/kit-bench/cities_sheet.py <before> <now> ...`. "Before" needs the commit before `CITY caps`.
  The hulks' close views before show the sea bed: the bench drew no water there then.

# The shapes (brief 494)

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

## Not known

- How long a city takes to lay, and what a frame costs: neither can be measured without a build. The walkways can be stood on by their shape's own collider, but nobody has
  walked a city: walk the hulks first.
- The hulks' street furniture (lamps, benches, signs) asks the ground where it stands, which there is the sea bed; it was so before and is not mended here.

## Found on the way

- `ChalkHousesTests` of the branch this was cut from stood in no test list (`core/Tests.props`), so it had never run; it is listed now and passes.
- The chalk city's market house is on neither list: with `-chalk-houses` its market is still not drawn. It stands in the new test's list of what is left, for brief 493.
- The kit bench did not start on this branch (three things it reads had been renamed or moved); mended in `tools/kit-bench`.
- `CommandLine.cs` was at its limit of lines; `CommandSwitch` is a file of its own now.
