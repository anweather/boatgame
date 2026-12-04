# The chalk city: can it be built the new way? (C106)

The user, 2026-12-04: "start figuring out can we build this city based on all the lessons we learned from building up
the bone city. Make judgments and bring the core decisions to me." Read from `origin/develop` at 111debe: the chalk
guide (`docs/design/cities/chalk/`) against bone's, the city-kind and material-library studies, the rulings, and the
code (`CityKinds`, `CityPlanRules`, `ChalkKit`, `KitBuildings`, `Hinterland`, `CityDays`, `Life`).

**In short: yes.** Its plan, voice and day are its own, and so are the shapes of all 20 of its buildings. What's
missing is everything the bone city gained after its shapes: doors, rooms and furniture, street pieces, the street's
surface, the bank and towers, the countryside's settlements, clothes, the night, and the sheep. Thanks to the
city-kind work (C102 to C104), each of these can be added as chalk's own part without touching bone.

## Where the chalk city is today

**Not in today's world.** The game's world is seed 1. When C67 turned seed 1's Rik into the bone city, seed 1 was
left with no chalk city. Its cities are Rik (bone, 21.8 km from home), Magoth (hulks, on green downs, 51.5 km), Niras
(cone, 80.6 km), Fan (cliff, 89.0 km) and Per (giant, 102.9 km). Chalk's example city is now **seed 6's Tonos**:
18.9 km from home, the nearest city in its world, 182 homes, with a bank 1,460 m long and four gates. Chalk is the
nearest city on 14 of the first 20 seeds.

## The bone city's lessons, and what each means for chalk

| Lesson (ruling) | For chalk |
|---|---|
| Streets 8, 6 and 3 m wide (C94) | The guide still says 12, 8 and 4 m. Chalk's long tests have been off since T122, so its plan was never checked at the new widths. Round 1 does that. |
| Main roads meet at places (C97) | The main street and the cross street meet at the market. Spurs and gate roads must also end at a place. |
| Stairs reach land, landings stay off cliff tops (C100, C101) | Chalk's ground is level, but a steep street climbs in steps. Each flight lands on land, and each landing sits within about 2 m of the sea. |
| The island is ten times the city (C95) | Already true for chalk. |
| The countryside and its kinds (C96) | Fields are shared code. Chalk's farmstead, village and fishing hamlet use its own pieces. Today only bone is allowed settlements. |
| A wall on the land side only, towers where it meets the water (C52 to C60) | The bank's line is laid. The tower and turret designs are approved but not built yet. |
| Night lights (F53, F55) | Flint doesn't glow. Chalk's night is lit windows plus cresset lamp posts. |
| The slip found by its own rule (C94) | The slip keeps the ship's room (`ShipNeeds`). Round 1 checks it at the new widths. |
| One kind at a time, pictures first, four blueprints mirrored (city-kind skill) | The guide gives the flint house two forms (question 2). |
| Every building entered and furnished in the island's own stuff (C59, C62, C63) | No chalk recipe has a doorway or room yet. `ChalkDoors`, `ChalkRooms` and `ChalkFurniture` go beside the kit. |
| Footings, fronts, paths, plants, open ground (C51 to C54) | Sarsen plinths carried down to the ground. Flint yard walls, hurdles and hawthorn line the streets. Wildflowers and gorse by the doors. Gardens and apple orchards on the open plots. |
| One or two people a home, at least 120 households (K34, K35) | The guide's Rik numbers are from before these rulings. Tonos's numbers replace them. |
| No city checked by name (C103) | **Trap:** chalk's kit has none of these parts yet, so the code borrows bone's: bone cobbles, kelp clothes, baleen doors, glowing walls. Round 2 stops that. |
| One material library (T146) | Chalk is built on it from the start. |

## Chalk's seven parts

| Part | Shared, built | Chalk's own, built | Not built yet |
|---|---|---|---|
| Plan | `StreetAndPlots`; plan rules (8/6/3, the bank's line, the inn's fire); places; zoning by wind; named street network | Its buildings' sizes and roles (C104) | Its tests at the new widths; an up-to-date guide page |
| Kit | Recipes, blueprints, mesh, doors and rooms code, the `kind` picture tool | `ChalkKit`: 20 building shapes and 15 pieces (settle, box bed, cresset, hearth, well-head, wool stall, loom, cider press...) | Blueprints, doors, rooms, indoor furniture; street pieces and play things; bank, gate, tower and turret; its ground, clothes and glow |
| Ground | Level ground, street levels, earthworks, the shore | none | Steps, the ditch, the white horse on the hill |
| Hinterland | Land uses, fields, roads, oak woods | Fields 40%, pasture 30%, woods 12%, quarry 2% | Gardens and orchards; farmstead, village, hamlet; sheep |
| People | Talk, crowds, door hours, `CityDays` | Its day (up 5:30, market 9:30 to 12, bed 21:00); `people.md`, `days.md` | Clothes |
| Night | Lit windows and lamps (F53, F55) | none | Its lamp post and night look |
| Voice | `voice.json` turned into code | Chalk's voice | Nothing |

## The material library first

Chalk needs three of the library's six rounds before its first building. Each round must leave the golden views and
`kit-shots` pictures unchanged.

1. **Library round 1, plain data** (cloud): swatches, families with kinds, the lint rule.
2. **Library round 2, Unity** (PC): the library makes today's materials, through its face.
3. **Chalk's materials as kinds** (cloud, then PC): flint, chalk and sarsen as stone; oak and ash as wood; wheat
   straw; wool; hawthorn. Bone keeps its own looks until library round 4.

Library round 5, where the ground reads stone, can come after the houses (question 5).

## The build, in rounds

**Every round's proof:** `city 13 bone` and `city 1 bone` print the same to the byte, `CityKindsTests` passes, and
any Unity round leaves bone's pictures and the golden views unchanged. Chalk's pictures go to the user one kind at a
time, the city-kind skill's way.

**Lanes.** The **cloud** does core work: plans, shapes, rooms, data and tests. The **PC** does Unity work: looks,
scenes, frame times and merges. The **Mac** stays on the 5e project (the 2026-11-27 ruling); when lent, it takes the
shader looks (thatch, flint, street surface, the white horse).

| # | Round | Lane | Proof besides bone |
|---|---|---|---|
| 1 | Tonos's long tests on at 8/6/3; plan fixes; slip, stairs and road joins checked; guide updated | cloud | Tests pass; plan pictures |
| 2 | Missing parts draw nothing, never bone's | cloud | A test |
| 3 | City-kind round 4: country settlements ask the kit | cloud, PC | Mawas's countryside unchanged |
| 4 | City-kind round 5: clothes as data; light hours from the city's day | cloud, PC | Bone's people and night unchanged |
| 5 | Library rounds 1 and 2, and chalk's kinds | cloud, PC | As above |
| 6 | Flint house: four blueprints, entered, furnished | cloud, PC | User sees |
| 7 | Lean-to cottage | cloud, PC | User sees |
| 8 | Wool hall, market house, inn, the slip with its rising frames | cloud, PC | User sees each |
| 9 | Shops, works and stores, commonest first | cloud, PC | User sees each |
| 10 | Street pieces, fronts, plants, paths | cloud, PC | User sees |
| 11 | Street surface and steps | PC or Mac | User sees |
| 12 | Bank, gates, tower, turret | cloud, PC | User sees |
| 13 | Open plots and play greens | cloud, PC | User sees |
| 14 | Countryside: gardens, farmstead, village, hamlet, sheep | cloud, PC | User sees each |
| 15 | Clothes and night | cloud, PC | User sees |
| 16 | Tonos sailed to and walked in a PC build | PC | User walks it |

Rounds 1 and 2 can start now, side by side. Round 6 waits for 5, and rounds 3 and 4 come before 14 and 15.

## Round 1: what the long tests found (C107)

Chalk's long tests are on again: `CityPlanTests.ThemesInPlay` is `bone` and `chalk`, `CityPlanTests` lays Tonos
(seed 6) beside the bone samples, and Tonos is in the slip (`CityYardTests`, through `CityShoreTests`' four chalk
seeds), stairs (`TerraceFlightsCityTests`, `TerraceStairFitCityTests`, `StreetBedsCityTests`), road-join
(`CityJoinsTests`) and places (`CityPlacesTests`) checks. `CityPlacesTests`' shrine test now asks a shrine only of a
kind whose plan rules make one (`wellShrine`, the bone city's), and asks the others to make none: it held a bone rule
against every city it was given.

**No plan fix is made in this round.** The first fault, Tonos's homes, needs the user's word (question 7, below), and
the others were traced but not mended. Bone's plans are unchanged (`city 13 bone`, `city 1 bone`).

What breaks at 8, 6 and 3 m:

| Where | Rule | What the test says | Cause, as far as traced |
|---|---|---|---|
| Tonos | every city houses its people | 190 homes of 239 | Its hillside's terraces (below) |
| Tonos | the major roads are one piece | two pieces | not traced |
| Tonos | every plot fronts a street | a flint house at (181.9, -480.7) fronts none | not traced |
| Tonos | workshops in rows among the houses | none in a row (2 of 29 wanted) | the few homes leave little frontage |
| Tonos | no sharp fork off the market | Tok Street meets itself and Suneth Street at 45 degrees (Pewalith Well) | not traced |
| Tonos | a stair comes down (three tests: `TerraceFlightsCityTests`, `TerraceStairFitCityTests`, `StreetBedsCityTests`) | Ragos Lane's head 17.8 m, its foot 22.2 m | the street bed lays the lane's end below the foot it was cut back to; taking the stair out leaves a cut end that still climbs |
| Tonos | no end stops short | Ragos Lane 6.3 m short | the same cut end |
| Tonos | no ground above a street | Tok Street, 3 points, 0.18 m; Matas Lane, 1 point, 0.01 m | not traced |
| Tonos | the bank's end carried down the terraces (K37) | no tower down its terraces | the plan's bank changed since K37; Tonos was its only example |
| Tonos | the crowd: nobody in one place | two in one place | not traced |
| Wolo (seed 2) | each shore end ends in a coastal tower | no tower | not traced |
| Sagorith (seed 5) | an inner end at the water in a turret (C58's example) | no inner end at the water | its bank changed since C58 |
| Ran (seed 4) | the yard's foot has a way out of her draught | none | not traced |
| seed 8's chalk city | too little landward side for a bank (C52's example) | it has one now | its plan changed since C52 |

**Why Tonos lacks homes.** Its island is steep (peak 87 m on a 643 m island), and the city's level earthwork
(`IslandMaker`'s `Level`) cuts its ground in terraces a twentieth of the peak high, 4.35 m, each rising over the last
fifth of its run, so the banks are cliffs. A chalk plot is 9 by 26 m (`PlotFront`, `PlotDeep`), square to the street,
and the major roads climb along the hillside: of the 803 places tried along them in the first rows, 33 took a house
(of the 770 refused at both depths, 232 for a cliff between two points of the plot, 66 for the building's ground rising
over 1.5 m, 37 for low ground, water or the plot's rise, 435 for ground already taken). The first rows lay 157, the infill 216, and the beds take 11 more; at 12, 8 and 4 m it was much
the same (C67's 182 homes). Tried and taken back: terraces of 6 m (163 homes) and 9 m (219); a third, shallower plot
depth, the house's own 12 m and a metre (201). None reaches 239.

**The three examples that moved** (Sagorith's turret, seed 8's open city, Tonos's terraced tower) each hold a sample
of an old plan. They are not restated here: each needs a search of the chalk cities for one that still shows the rule,
and that waits on the plan fixes, which change the banks again.

Pictures (`dotnet run --project core/Islands -c Release -- above 6:chalk --png docs/design/studies/chalk-city tonos`
and `meets 6:chalk --png docs/design/studies/chalk-city tonos`):

| Picture | What it shows |
|---|---|
| `chalk-seed6-tonos.png` | the whole island, a cell a pixel: the city in the south-east, its streets with few houses on them |
| `chalk-seed6-tonos-middle.png` | 120 m round the built ground's middle: long stretches of major road with no house either side |
| `chalk-seed6-tonos-market.png` | the market |
| `chalk-seed6-tonos-gate.png` | the bank's first gate |
| `chalk-seed6-1-tonos.png`, `-2-`, `-3-` | the three meetings of main roads: the market, Pewalith Well (the 45 degree fork) and Towa Well |

## Decisions made

- **Tonos is the working chalk city**, as Mawas was bone's. The game's world stays as it is (question 1).
- **Chalk's long tests are back on**, for Tonos. T122 kept them off "until that theme goes into the game", and chalk
  is going in.
- **A missing part draws nothing, not bone's**, and a test holds that.
- **The guide's open questions:**
  - Ship orders: any shipbuilding city takes them (D34). Chalk's way is the frames rising on the slip.
  - The walk from quay to wool hall stays about 600 m.
  - The market keeps 9:30 to 12.
  - The people's own words are spoken, never put on signs.
  - Pressing cider, carrying a cresset and lying in a box bed each get a task of their own later.
  - Fire stays only something the people fear.
  - Scouring the white horse waits until the world has a year.
- **The bank is built from kit pieces**, as bone's wall is: a turf bank with a hawthorn hedge on top, following the
  ground. The ditch is dug into the ground. Gates hang open between flint piers. No watchtowers.
- **The white horse is chalk showing through stripped turf**, about 100 m long, on the hill facing the sea. It's
  painted on the ground, not built.
- **The night:** no glowing walls, cresset lamp posts under thatched hoods along the major roads.
- **Gardens and apple orchards take 8% of the countryside**, from the fields.
- **Indoors uses only the island's own stuff.** The smithy's iron is the one thing bought.
- **Each round updates chalk's guide in the same commit.**

## Questions for the user

1. **Where will the player meet a chalk city?** Today's world has none. *Recommended:* build it on seed 6's Tonos
   and decide about the game's world once chalk is done. The other choice is turning seed 1's Magoth (green downs,
   51.5 km) into chalk, but that loses the hulks, the world's one trading city.
2. **The flint house's four blueprints.** The guide gives two: two floors, and the rich's one floor taller.
   *Recommended:* each with or without a one-floor back kitchen. The cottage gets a single form and a pair, as the
   kelp hut has.
3. **What are chalk's streets made of?** The guide doesn't say. *Recommended:* main streets of small dark flints set
   in white chalk, side streets of packed chalk, lanes of chalk track with grass down the middle, and steps of chalk
   blocks.
4. **Should sheep be the world's first land animals?** The countryside is 30% pasture and the city lives on wool.
   Today only birds and fish are alive. *Recommended:* yes, flocks grazing with a shepherd, penned at night, moving
   away when a crew comes close. Hares and the fox come later. It's a task of its own.
5. **Is the island's ground in the material library?** (The library study's open question.) *Recommended:* yes, its
   colours only, so the white cliffs, the chalk track and the chalk walls are one chalk.
6. **What do chalk's people wear?** The guide doesn't say. *Recommended:* undyed cream and grey wool and linen, with
   gorse yellow as the one colour of the well-off, as red-brown is bone's.
7. **How does Tonos house its people?** (C107) It lays 190 homes of 239 on its terraced hillside. *Recommended:*
   chalk's plots follow the terraces: on ground cut in terraces a chalk plot takes the tread's depth (12 to 26 m, never
   across a bank), and the side streets run along the terraces, not square off the majors. The other choices: taller
   terraces for chalk (fewer, higher banks: 9 m gave 219 homes and makes cliffs that need stairs), or a chalk city that
   cannot hold its houses lets its homes hold more households, as K35 does under 120 homes.
