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

**Round 1, second half: the taller terraces (the user, question 7).** Chalk's plan rules cut its ground in **10 m
terraces** (`CityPlanRules`' `terrace`; 4.35 m before, a twentieth of Tonos's peak). Tried on Tonos alone: 8 m gave
201 homes, 9 m 219, 10 m 232, 11 m 239, 12 m 215; with the cross street's mend below, 10 m houses all 239 and breaks the
fewest rules, so 10 m it is. Bone's plans are unchanged (`city 13 bone`, `city 1 bone`, `city 15 bone`).

The chalk long tests, 16 failing before:

| Rule | Before | Now |
|---|---|---|
| Tonos houses its people | 190 homes of 239 | mended: 239 (179 flint houses, 60 lean-to cottages), every work laid |
| Its major roads are one piece | two pieces | mended (passes with the 10 m terraces) |
| Every plot fronts a street | a flint house fronts none | the flint house mended; now the **burial ground** (laid at 10 m, absent before) fronts none: a road join (`CityJoins.Mend`) cuts Nes Street from 280 m to 50 m, ending in a hook, and no footpath, turn or new place within 120 m fits it |
| Workshops in rows | none (2 of 29) | mended: a lone workshop takes the next house's plot (`RowOnAHouse`), the house laid again on an open plot; 7 workshops, 2 in a row |
| No sharp fork off the market | Tok Street at 45 degrees | mended: the cross street leaves the market at least 60 degrees off the road to the wool hall (`CrossOffGreat`; at 10 m it ran 8 degrees beside it and forked at 30) |
| A stair comes down (three tests) | Ragos Lane's head below its foot | mended: a street is cut back at a terrace's edge only where its end falls (`AtTheTerraceEdge`) |
| No end stops short | Ragos Lane 6.3 m | mended, as above |
| No ground over a street | Tok Street, 0.18 m | not mended: one point 2 mm over Nerarin Lane (not traced) |
| The crowd: nobody in one place | two in one place | mended (passes with the 10 m terraces) |
| Wolo's shore end has a tower | none | mended (passes with the 10 m terraces) |
| Ran's yard has its way out | none | mended (passes with the 10 m terraces) |
| K37: an end steps down terraces | Tonos | restated: Tonos's ends no longer step down; Sagorith (seed 5) carries one down 2 terraces |
| C58: an inner end in a turret | Sagorith | restated: Sagorith's bank is one run now; Zer (seed 8) has two runs and its turrets |
| C52: too little landward side | seed 8 | restated: Zer has a bank now; Ran (seed 4, "no landward side") has none |

Two more samples moved with the terraces and are restated: C60's cliff-top tower (Ken, seed 11, has none now; Sal,
seed 47, has one; Lor and Peloth, seeds 24 and 30, have one whose height over the sea the test does not find, not traced),
and K37's "only an end with no other way steps down" (Sagorith now steps down, so it left the turreted list). One rule
broke that held before: **Malok (seed 10) has no land gate's way leading 20 m out from its bank** (not traced; its bank
has one gate and no land gate's lane). Fapa's windmill (seed 15) stood on its bank's line; a building other than a home
on the line now moves to a street inside or outside, or is left out and said why (Fapa's is left out: no ground near a
street off the line). After: 3 failures, 217 passed, 2 skipped.

Pictures (`dotnet run --project core/Islands -c Release -- above 6:chalk --png docs/design/studies/chalk-city tonos`
and `meets 6:chalk --png docs/design/studies/chalk-city tonos`):

| Picture | What it shows |
|---|---|
| `chalk-seed6-tonos.png` | the whole island, a cell a pixel: the city in the south-east on its 10 m terraces |
| `chalk-seed6-tonos-middle.png` | 120 m round the built ground's middle |
| `chalk-seed6-tonos-market.png` | the market |
| `chalk-seed6-tonos-gate.png` | the bank's first gate |
| `chalk-seed6-1-tonos.png`, `-2-` | the two meetings of main roads on 10 m terraces: the market and Pewalith Well |

## Round 2: a missing part draws nothing (C108)

`KitBuildings.Own(city, part)` gives the city's own part or nothing; before, a kit without one took the first kit's that
had one, which was always bone's. Bone has every part, so its plan (`city 13 bone`, `city 1 bone`, timings aside) and its
pictures are unchanged. What chalk drew of bone's, and draws now:

| Part | Before | Now |
|---|---|---|
| People's looks (`KitPeople`: skin, clothes, hair) | Tonos's people in bone's kelp | no people drawn (their town, talk and days still run); chalk's clothes come with round 4 |
| Walls' glow (`KitGlow`) | bone's side-glow heights | none (chalk's buildings have no glow parts) |
| Rooms (`KitRooms`) | bone's furnisher, which furnished no chalk type | none |
| Door stuff and door lamp | baleen's sound, bone's oil lamp | no sound, no lamp (chalk has no doorways yet) |
| Street surface (`KitGround`) | the shared stone and earth, no cobbles | the same: it was never bone's |

What Tonos still lacks of its own kit, so draws nothing of: people's looks, the night's glow, rooms and indoor
furniture, doorways and door leaves, a door lamp, the street surface (`KitGround`), the market's stalls (its `stall` street piece; its
well-heads, troughs and the inn's pieces are drawn), place things, play things, and the bank's pieces. The grey houses in C107's picture are not a borrowed part:
`CityBlocks.FromRecipe` names only bone's types, so of chalk's only the inn, the fishmonger, the workshops and the fish landing are laid from
their recipes, and every other plot (the flint houses, the lean-to cottages, the market house) is the plan's plain block in
the city's wall colour, flint's grey, with a straw roof. The market is empty for the same reason (the market house is not
laid) and because chalk has no stall piece. Both wait for rounds 6 to 10.

## Round 2, amended: a missing part draws a magenta-and-black checker (C109)

The user (2026-12-04): see at a glance what still needs a material. `KitBuildings.Own` now gives the city's own part or
a placeholder, still never bone's: people are magenta figures on today's body (`KitBuildings.People`, `MissingPeople`;
their town, talk and days run as before), and a stall, lamp post, bench, bollard, door lamp or place thing the kit has no
piece for is a magenta block of the part's size in its place (`KitBuildings.Missing`, `MissingSize`). The material is the
library's one `missing` look (`Swatches.Missing`, `MaterialLibrary.Missing`): magenta checked with black every 0.5 m,
glowing a little. A part with nothing to see (the walls' glow, rooms, a door's sound) still draws nothing, and the well-heads,
troughs and the inn's pieces keep their plain shapes in the footing (C61's, which bone draws too). Bone has every part, so
it is unchanged. Pictures: `unity/Builds/pictures/C109/` on the Mac (not in git).

## Round 3: the country settlements ask the kit (C110)

City-kind round 4. The village, fishing hamlet and farmstead layouts (`BoneVillage`, `BoneHamlet`, `BoneFarmstead`, kept
as the layouts any city uses) ask the city's own kit for every piece: the homes by their building roles (`KitBuildings.HomeOf`:
the house and the poor house), the play things the kit's own (`KitBuildings.Play`), and the rest by **settlement role**
(`SettlementRole`, `IKit.SettlementPiece`, `KitBuildings.Settlement`): landing, yard wall, crop, greens, fence, midden,
rack, drying line, tool rack, chest and boat; the field walls by the kit's own field wall (`KitCity.fieldWall`). A role the
kit has none for is `KitBuildings.Missing`'s block of the part's own size (a field wall's run a block a 2 m length on its
ground, `MissingRun`), never bone's. Bone's face names its pieces for every role, so Mawas is unchanged: its plans print the
same, its village and farmstead stills match (only the surf moves), its golden views move nothing of its own.

Chalk now lays its countryside (`Hinterland`'s chalk shares, `settlements`): Tonos has 2 villages, 9 farmsteads and 3
fishing hamlets, their homes flint houses and lean-to cottages (the plan's plain blocks, as in the city), and chalk has no
settlement role yet, so every country piece is magenta, and so is each field wall (1,713 field edges, 47 km). The inn's
tables, benches and lamp have no plain shape any more (C61's), so chalk's are magenta; bone draws its own (the
shoulder-blade table, the jawbone bench, the oil lamp). Chalk's own country pieces are round 14. Pictures:
`unity/Builds/pictures/C110/` on the Mac (not in git).

## Round 4: clothes and the night's hours as data (C111)

City-kind round 5. Clothes are the kit's data, `KitPeople.clothes` (each a look and a shade; bone's kelp at 1 and at 0.7,
as `CityPeople` drew them), read by `CityPeople`; chalk has none, so its people stay in the checker. The windows' and lamps'
hours come from the city's own day (`CityDay.lit`, 17.6 to 6.4, and `lightsOut`, 21 to 23.6: bone's numbers, written into
its day, and every city's until its own night) and their colours from its night data (`NightLook`, the one `warm-windows`
look in `CityNights`), joined by the catalog (`CityKinds.NightOf`, a `CityNight`) and handed to the city's scene by
`CityFaces.Nights`. The day planner lays a span across midnight, so a whole city may keep the night
(`PeopleTests.ANocturnalTownWorksAcrossMidnightAndSleepsByDay`: wake 17, work 19 to 3, a market at midnight). Bone is
unchanged. Chalk's own clothes and night are round 15. Pictures: `unity/Builds/pictures/C111/` on the Mac (not in git).

## Squares where the streets meet, narrow lanes, taller houses (C112)

The user (2026-12-04), on Tonos's market: the roads all collide in the middle, "pretty terrible". Lay it as European
city maps do: several streets open into one square, shops round its edge, a centrepiece in the middle; chalk taller
than bone, with narrow lanes between the squares. Built as chalk's plan rules (`CityPlanRules`: `squareArms` 3,
`squareRank` Minor, `squareArm` 3 m, `laneHalf` 1.2 m, `tallFloors` 3), never a check of the city's kind; every other
kind's rules ask for none, so bone's plans are unchanged to the byte (`city 13 bone`, `city 15 bone`, `city 1 bone`, the
cost line aside).

- **Squares:** wherever three or more arms of Tonos's major roads and minor streets meet off the market a **sarsen
  square** opens (`CitySquares`; the glossary's word): 3 m of radius an arm, at least what its roads ask, at most 24 m, so
  the market (30 m) stays the greatest. Tonos has 20 of them, 8.7 to 24 m round, each named "... Stone" (Pewalith Well,
  C97's place, is now Pewalith Stone). A meeting the cuts leave is squared too, so on the final plan every meeting of
  three or more streets is a square.
- **No street through a square:** every street that ran into a square or into the market ends on its edge (88 ends on
  the 21 discs); the lanes that ran across the market to its middle stop at its rim. **Not yet:** the island's own main
  street from the landing (Kerul Street, laid by the island before the city) is left whole, so it still runs through
  Towa Stone and into the market's middle to its sarsen; cutting it too broke the shore's, the small squares' and the
  crossings' rules (question 2). The square joins them as the market
  does (the network, the major roads' groups, an end's join).
- **The sarsen:** a tall rough standing stone at the middle of every square and of the market (the market's well-head
  moved 12 m off the middle; Pewalith Well's well-head and trough are gone with the well), benches facing it in the wide gaps between the streets; drawn magenta (1.4 x 3.6 x 0.9 m)
  until chalk's round draws it.
- **Frontage:** a home on a square's edge trades its plot with the nearest workshop off every square: 7 of the
  19 plots on the squares' edges are workshops, every workshop Tonos has but the 2 in a row (kept together). The rest
  stay homes: the plan lays only 9 workshops of the 29 it wants, and turning more homes into shops would cost homes (question 1).
- **Narrow lanes:** 2.4 m (3 m before). **Taller houses:** a flint house whose plot holds the whole house stands three
  floors; on Tonos every flint house's plot does (180 of 180), so all are three floors (question 3).
- **Homes:** 240 of 239 wanted (180 flint houses, 60 lean-to cottages; 239 before): the squares took houses, the houses were laid
  again on the open plots and round the squares reserved before the houses were laid.

- **Checked (on 8453768, a 4-core cloud machine with .NET 8, no Unity):** `city 13 bone`, `city 15 bone` and `city 1
  bone` the same to the byte but the cost line; the island maker's whole long set 227 passed, 2 skipped, 0 failed
  (`develop` before: 220, 2, 0; seven new tests in `CitySquaresTests`); the core's whole plain set (`check/picked.mjs
  origin/develop --all --run`, 29 projects) and the tools' tests passed (335, 22 skipped, 0 failed); the lint, no errors.
- **What else moved:** laying Tonos's plan takes about 9.6 s of processor time (5.5 s before). The other chalk samples
  house fewer (Sagorith 195 to 188, Sus 246 to 228, Lor 122 to 115, all short before too); Fapa (seed 15) has no
  houses outside its bank now, so Wolo (seed 2, 31 outside) is the wall tests' chalk sample of them. Two faults the
  changed plans showed are mended for every kind (bone's plans unchanged): a house built late on an open plot keeps
  clear of a lamp post at its door, and a cliff-top tower a street bed's cut face crowds is set again (Lor's).

Pictures (`dotnet run --project core/Islands -c Release -- above 6:chalk --png docs/design/studies/chalk-city <tag> --at 0,0
--at 76,-30 --at 113,101`, before from `origin/develop`, after from this branch; 120 m across, the sarsens magenta dots):

| Before | After | What it shows |
|---|---|---|
| `chalk-seed6-c112-before-at0_0.png` | `chalk-seed6-c112-after-at0_0.png` | the market: lanes ran to its middle; now they end on its rim, its sarsen in the middle |
| `chalk-seed6-c112-before-at76_-30.png` | `chalk-seed6-c112-after-at76_-30.png` | Towa Stone, where Kerul Street, Haril Street and Logopas Street crossed and joined |
| `chalk-seed6-c112-before-at113_101.png` | `chalk-seed6-c112-after-at113_101.png` | Pewalith Stone, C97's Pewalith Well |

## Chalk's hamlets land on its fish landing; its inn fire, well-heads and troughs magenta (C113)

The user (2026-12-04, `docs/work/RULINGS.md`, "Chalk's countryside while its pieces are made"), on C110's questions 2
and 3. Chalk's kit names its own fish landing for `SettlementRole.Landing` (`ChalkKit.City`'s `settlementPieces`): the oak
stage on posts from the shore out over the beach, its steps, gutting table, baskets, capstan and net rack, the building
type the city's waterfront already lays. A fishing hamlet finds it among chalk's building types and lays it as the city
lays its plots (`CityHamlets`), so Tonos's three hamlets' landings are no longer magenta. Every other settlement role is
still the checker (round 14).

The inn's fire, the market's well-head and its troughs are drawn as a plain shape in the kit's footing only where the
kit says so (`KitCity.plain`, `KitBuildings.DrawsPlain`): every kit keeps them (`KitCity.PlainKinds`) but chalk's, which
has none until it designs its own, so they are the missing look's blocks of their plain shapes' sizes (`MissingSize`:
1.4 x 0.8 x 1.4 m, 1.6 x 0.6 x 0.6 m and 1 x 0.3 x 1 m). The inn fire's light and flame (`CityLamps`) are unchanged.
Bone keeps its plain shapes, so its plans print the same (`city 13 bone`, `city 1 bone`, `hinterland 13:bone 1:bone
6:chalk`). Pictures: `unity/Builds/pictures/C113/` on the Mac (not in git).

## Squares that read as squares, lanes as corridors (C114)

The user (2026-12-04), on C112's stills: the squares hardly read as squares, Towa's and Pewalith's paving patchy on the
slope with grass through it, and the three-floor houses standing back behind grass banks instead of fronting the lane
("narrow corridors between tall buildings"). Built as chalk's plan rules (`CityPlanRules`: `edgeTrades`,
`mostHouseholds` 2, `tallDepth` 16 m with `tallMiddleOnly`, `buildingLine` 2 m, `doorStep` 0.5 m, `squareRise` 2 m,
`squareStep` 0.5 m), never a check of the city's kind; every other kind's rules ask for none, so bone's plans are
unchanged to the byte (`city 13 bone`, `city 15 bone`, `city 1 bone`, the cost line aside).

- **Square-edge shops:** every home still on a square's edge after C112's trades is made the kit's workshop: all 18 plots
  on Tonos's squares' edges are workshops (7 before), 20 workshops in all (9 before), and every workplace has its workers.
- **Households:** the homes lost are made up by two households to a home, the three-floor houses first: 239 households
  of 239 wanted in 220 homes, 19 of them holding two (240 homes of one before); 370 people (373).
- **The floor mix:** a flint house stands three floors only on a plot at least 16 m deep and of middle standing: 78
  of three floors and 82 of two (56 on a shallow plot, 37 in the high quarter); the poor's 60 lean-to cottages one
  (180 of three before).
- **Fronting the lane:** every home's front stands 0.5 to 1.7 m off the edge of its street or square (the building
  line 2 m; before, 22 stood 3.5 to 9.5 m back, most on a lane the plan had since taken away), its floor -0.28 to 0.50 m
  off the street at its door (before, 133 of 240 more than 0.5 m off it, from 3.7 m under to 5.7 m over): 27 houses
  housed again on the line, 129 set down to their street on a plot bed, 34 raised to it (play carries a floor down to
  the ground). The lanes stay 2.4 m.
- **Levelled squares:** a square is no wider than keeps its ground within 2 m (Tari Stone 12 to 8 m, Sano 18 to 16 m and
  others; down to what its roads ask, so Towa and Pewalith stay 24 m). Its ground is one level surface at its top (the
  height of the streets ending on its edge that most of the others lie within 3 m of, else the height most of its ground
  lies within 2 m of; never under the shore's line), cut and filled level where the ground stood within 2 m of it,
  stepped 0.5 m a step where it stood farther off, and banked down only where a street lower than it comes in; the
  streets ending on it within 3 m of its top are brought to it, and no street ending on it is cut back to a terrace
  stair. 6 of the 20 squares are level whole (Karun, Kelirith, Sulith, Torumul, Tose and Zeliwar Stones; Pegok Stone lies
  all within the island's main street's reach); the rest are level over 6% (Sanek Stone, astride a terrace's bank) to
  90% (Tamehor Stone) of their ground and
  stepped or banked over the rest (`CityCorridorsTests` prints each). **Not yet:** the island's main street from the
  landing still runs through Towa Stone and Pegok Stone (C115).

- **Checked (on fbef4f7, a 4-core cloud machine with .NET 8, no Unity):** `city 13 bone`, `city 15 bone` and `city 1
  bone` the same to the byte but the cost line; the island maker's whole long set 233 passed, 2 skipped, 0 failed
  (C112's report: 227, 2, 0; six new tests in `CityCorridorsTests`); the core's whole plain set (`check/picked.mjs
  origin/develop --all --run`, 29 of 29 projects) and the tools' tests (357: 335 passed, 22 skipped, 0 failed); the
  lint, no errors.
- **What else moved:** settling Tonos with its island takes about 11.8 s here (11.5 s on `develop`). a street that ends on a square's
  edge is no longer cut back to a terrace stair there (Wogor Street on Tomen Stone reaches it by its own steps).

Pictures (`dotnet run --project core/Islands -c Release -- above 6:chalk --png docs/design/studies/chalk-city <tag> --at 0,0
--at 76,-30 --at 113,101`, before from `origin/develop`, after from this branch; 120 m across, houses brown, the squares
pale blue, the sarsens magenta dots). They show the plan from above: the squares' new levels and the houses' fronts
at their street's height show only at street height, in the Mac's stills.

| Before | After | What it shows |
|---|---|---|
| `chalk-seed6-c114-before-at0_0.png` | `chalk-seed6-c114-after-at0_0.png` | the market and the squares by it |
| `chalk-seed6-c114-before-at76_-30.png` | `chalk-seed6-c114-after-at76_-30.png` | Towa Stone and Pegok Stone, the island's main street through them |
| `chalk-seed6-c114-before-at113_101.png` | `chalk-seed6-c114-after-at113_101.png` | Pewalith Stone, Tari Stone (narrower) and Tomen Stone |

## The main street from the landing ends at the squares' edges (C115)

The user (2026-12-04, C112's question 2): the main street from the landing ends on a square's edge as the others do.
`CitySquares.Cut` now cuts the island's own main street too (Kerul Street on Tonos); bone has no squares, so its plans
are unchanged to the byte (`city 13 bone`, `city 15 bone`, `city 1 bone`, the cost line aside).

- **What is left of Kerul Street:** two pieces between the squares, 28 m (Pegok Stone to the market) and 8 m (Towa Stone
  to Pegok Stone); it no longer runs through Towa Stone, Pegok Stone or into the market's middle. The island's way stays
  in the ground whole, raised with its pieces where the waterfront raises them, and to the shore's line within a square
  (`CitySquares.Raised`; `StreetBeds.Hold`, which `Undo` puts back), so the ground under the city's streets keeps over
  the sea's reach (C108's shore rule, which broke on Wolo, seed 2, when the way was left at its old heights).
- **Crossings the cut leaves:** at the landing the main street's switchback crossed Lodus Street outside any square; a
  crossing of two streets the cut leaves outside a square is squared there (`CitySquares.Crossed`): **Fapath Stone**,
  24 m round, at the landing beside Towa Stone. A small square whose middle a square covers, or that stands on no street
  once the cuts are done, is taken up (`Covered`). The island's own way's pieces are never dropped as lying on one
  another (`Apart`): its switchbacks lie by one another as they are.
- **The quay:** the main street's landing end now lies inside Towa Stone, 11 m from the quay's middle; the plan's rule
  "a major road at the quay" is restated for a city with squares as "a major road, or a square a major road reaches,
  at the quay" (`CityPlanTests`). Question for the user below.
- **Tonos:** 21 squares (20 before), 239 households in 219 homes (220), every plot on a square's edge a workshop.
- **Checked (on 5c33c00, the same code as this branch's tip, a 4-core cloud machine with .NET 8, no Unity):** `city 13
  bone`, `city 15 bone` and `city 1 bone` the same to the byte but the cost line; the island maker's whole long set 233
  passed, 2 skipped, 0 failed (C112's two squares tests now hold the main street too); the core's whole plain set
  (`check/picked.mjs origin/develop --all --run`, 29 of 29 projects) and the tools' tests (357: 335 passed, 22 skipped, 0
  failed); the lint, no errors.

Pictures (as C114's, before from C114's branch, after from this one; 120 m across):

| Before | After | What it shows |
|---|---|---|
| `chalk-seed6-c115-before-at0_0.png` | `chalk-seed6-c115-after-at0_0.png` | the market: Kerul Street no longer runs to its middle |
| `chalk-seed6-c115-before-at76_-30.png` | `chalk-seed6-c115-after-at76_-30.png` | Towa Stone and the landing: the main street cut at its edge, Fapath Stone at the landing |
| `chalk-seed6-c115-before-at48_-48.png` | `chalk-seed6-c115-after-at48_-48.png` | Pegok Stone, between Towa Stone and the market |

## Chalk's wells are its sarsen well-head (C117)

The user (2026-12-04, `docs/work/RULINGS.md`, "Chalk's street and market wells use its sarsen well-head"). Chalk's kit
names its own piece for the plan's `well-head` (`ChalkKit.City`'s `streetPieces`: its "well-head", a sarsen ring with an
oak windlass and its rope, the piece its inn's yard already holds), so the market's well and every street well are drawn
as it, where they were the checker. Its troughs and the inn's fire stay the checker (its `plain` still empty), bone's
plans print the same. Tonos has only its market well since C114 (its squares hold a sarsen, not a well), so the street
well pictured is Ran's (`chalk:4`, 113 m from its market). Pictures: `unity/Builds/pictures/C117/` on the Mac (not in
git).

## The town core laid in blocks (C118)

The user (2026-12-04, `docs/work/RULINGS.md`, "Chalk's town core is terraced rows"), on C114's stills: the lanes still
don't read as corridors, a house every 15 m across open grass; in the core houses join wall to wall along the lane, yards
behind, fronts at the lane; detached houses only on the outskirts. The first round built the measure (`CityRows`, the
`rows` tool) and found the core's lanes 10 to 20 m apart, too close for rows (6% of 1,146 m of the lanes' sides within
10 m of the market's or a square's edge fronted). The user's answer ("Lay blocks first", 2026-12-04): lay the core's
streets before its houses, lanes about 35 m apart, cross lanes at the blocks' ends, then rows on both sides.

**What is built** (`TownCore`, all of it chalk's plan rules' data: `rowCore` 80 m, `blockEvery` 35 m, `blockLong` 110 m;
every other kind names none and lays as before, bone's plans the same to the byte):

1. The core is the ground within `rowCore` of the market's edge (before: 10 m of the market's or a square's edge). Once the
   major roads are laid, lanes run along the cross street `blockEvery` apart (a row, its yards, the next row's yards and
   its row) and cross lanes square to them `blockLong` apart, each clipped to the core and kept off the market; Chalk's
   cross streets every 90 m and its back lanes along the major roads are no longer laid inside the core.
2. The core is then closed: no later minor street or lane (the joins, the cross lanes through rows, the knits, the
   back lanes and side streets of the infill) is laid inside it, but one within 12 m of a building that is not a home
   (its way to the street) and a building's own footpath.
3. Once the works have their ground, rows of the flint house (7 m, side wall to side wall, each plot exactly the house's
   width) are laid along both sides of the core's lanes, cross lanes and major roads, fronts at the building line, as
   deep as half a block (14.3 m), sliding a metre at a time past a crossing so the next row starts at its corner. A row's
   plot is never left open, made a play green or moved by a cross lane, and the poor houses are taken from the other
   homes first (a lean-to cottage is 2 m narrower than a row's plot).

**What Tonos measures** (`rows 6:chalk`, the core within 80 m of the market's edge):

| | Core lanes | Over 80% fronted | No gap over a lane's mouth | Their sides fronted | Buildings in rows |
|---|---|---|---|---|---|
| develop (its core, 10 m of the market's or a square's edge) | 54 | 14 | 43 | 6% of 1,146 m | none |
| this branch | 61 | 17 | 26 | 17% of 1,942 m | 51 |

Tonos houses its 239 households in 234 homes (5 holding two; 219 homes on develop). **Not met:** every core lane over
80%. Why, from the misses counted while building (rows tried a metre at a time): the island's own main street from the
landing winds through the core (no row stands across it), the terrace banks east and west of the market's terrace (a
row's plot on a bank is a cliff), the quay's works and the market's own ground, and the crossings. The core is mostly one
10 m terrace round the market, so the rest is the plan's order: the works, spurs and places laid before the rows keep
their ground. Tries, the share of the core's lanes' sides fronted: core 60 m 30% (5 lanes over 80%), 80 m with blocks
72 m long 27% (9), 100 m 19% (5), 80 m with 110 m blocks 25% (13); rows laid before the works 24% but they took the fish
landing's ground and the inn's place by the quay.

Pictures (`above 6:chalk --png <folder> <tag> --at 0,0 --at 0,60 --at -60,0`, develop's plan before, this branch's after;
and the core 260 m across, cut from `meets 6:chalk --png <folder> <tag> --whole`):

| Before | After | What it shows |
|---|---|---|
| `chalk-seed6-c118-before-core.png` | `chalk-seed6-c118-after-core.png` | the core, 260 m round the market (rows drawn as one long building) |
| `chalk-seed6-c118-before-at0_0.png` | `chalk-seed6-c118-after-at0_0.png` | the market and its lanes, 120 m |
| `chalk-seed6-c118-before-at0_60.png` | `chalk-seed6-c118-after-at0_60.png` | the blocks inland of the market |
| `chalk-seed6-c118-before-at-60_0.png` | `chalk-seed6-c118-after-at-60_0.png` | the blocks along the cross street |

### Round 3: the blocks along the market's own terrace (C118)

The user's answers (2026-12-05, `docs/work/RULINGS.md`, "Chalk round 3 answers"): lay the blocks along the market's own
terrace, lanes on its contour, cross lanes down the banks as stairs; the core's rows go before the works, but the quay's
fish landing and inn keep their ground by rule; fewer households, not shop-as-home.

**What changed** (`TownCore`, chalk's plan rules only; bone's plans the same to the byte but the cost line):

1. The lanes run square to the hill's fall (`TownCore.Fall`: a plane fitted to the island's own ground over the core),
   so along the terraces' contour, 35 m apart, and only on the market's own terrace (within 2 m of the market's height
   and flat). Tried first: lanes traced along the level lines of the island's own ground; on Tonos the market stands on
   the city's levelled platform, where those lines curl round small rises and run off, so 5 of 12 were laid; not kept.
2. The cross lanes run down the fall line 110 m apart, cut at each bank into a piece on each terrace, with a terrace
   stair (C100's, `plan.bankStairs`, put in the plan by `StreetBeds.Lay`) from the upper piece's end to the lower's start.
3. The rows are laid before the works, never on the quay's ground (within 40 m of the quay or 16 m of the sea); the inn
   is never taken from a row house (it lost its tables before its door); the works a spur is re-laid away from are
   served again after it (`Ensure` again, chalk's only: the fish landing lost its street to `CityPlaces.Unfork`).
4. Where a city with blocks would house everyone and leave no plot open, homes on the outskirts are left open plots and
   its households are sized to the homes left (`HouseholdsSized`, at least 4); on Tonos today it is not needed: 5 plots
   stay open with 239 households in 239 homes.

**Tonos now** (`rows 6:chalk`): 41 core streets, 6 over 80% fronted, 11 with no gap over a lane's mouth, 25% of 1,519 m of
their sides fronted, 54 buildings in rows (round 2: 61, 17, 26, 17% of 1,942 m, 51). The market's terrace reaches about
70 m either way down the fall from the market, so it holds 4 lanes; the core's other lanes are the outskirts' own,
on other terraces, with detached houses. One cross lane crosses a bank in the core (Falol Lane, east of the market):
its stair does not fit (its second flight 0.46 m under the ground, the terrace's edge blocked by the lane itself both
ways), so it is cut back with none. **Not met:** every core lane over 80%.

Pictures (this round's plan, `above 6:chalk --png ... --at 0,0 --at 0,60 --at -60,0` and `meets ... --whole`):
`chalk-seed6-c118-r3-at0_0.png`, `-at0_60.png`, `-at-60_0.png`, `chalk-seed6-c118-r3-whole.png`; round 2's
`chalk-seed6-c118-after-*.png` are its before.

### Round 4: the market's terrace's lanes fronted (C118)

The user's answers (2026-12-05, `docs/work/RULINGS.md`, "Chalk round 4 answers"): the 80% of a lane fronted wall to wall
is the market's terrace's lanes' only, and the other terraces keep detached houses; a street run straight down a terrace
bank becomes a stair in its own task (C130), so C118 lands with `StreetBedsCityTests` (6, chalk) failing.

**What changed** (chalk's only; bone's three plans the same to the byte but the cost line):

1. The lines of the lanes laid on the market's terrace are kept (`CityPlan.terraceLanes`), and the plan's lanes along
   them at the end are its terrace's lanes (`CityRows.TerraceLanes`): a laid lane is cut and renamed later, so the 5
   contour lanes and 2 cross pieces laid are 9 lanes at the end.
2. Their gaps are filled last, before the street beds (`CityLayouts.RowsFilled`): rows laid again along each with the
   late plan's checks, from 7 m down to 4.5 m wide and down to about a third of the house's depth at a corner, an end
   house's yard given up to the house facing the lane beside it, never a home on a square's edge; as many outskirts
   homes are left open as houses laid (the houses first, then the lean-to cottages), those past it are the kit's
   workshops up to the workshops wanted, and the rest are taken up again where they front least, so the 239 households
   keep 239 homes.
3. A home built again on an open plot after the plots are set down on their beds is set down to its door too (the fill
   moved which outskirts plots stand open, and one flint house 382 m west of the market stood 1.3 m over its street).

**What Tonos measures** (`rows 6:chalk --terrace`):

| | Lanes | Over 80% fronted | No gap over a lane's mouth | Their sides fronted |
|---|---|---|---|---|
| round 3 | 9 | 1 | 0 | 49% of 640 m |
| this round | 9 | 4 | 3 | 78% of 640 m |

26 row buildings laid in the gaps (23 houses, 23 outskirts homes opened, 3 workshops; 6 more fitted and taken up
again); 79 buildings in the core's rows (54). The core's 41 lanes in all: 39% of 1,519 m fronted (25%). **Not met:**
every one of the terrace's lanes over 80%. What stands in the gaps left (`rows 6:chalk --terrace --gaps`, and the
refusals counted while building): Talin Lane runs along the market's rim, where its stalls, trough and small squares
stand (73%); Talin's and Falol's short pieces end where a plot would lie across the next street (63% and 48%); on Pol
Lane two blocks' end houses stand 3 and 5 m off the lane where it bends (63%, a 17 m gap); Pol's short piece 74%. Falol
Lane (81%) and Mok Lane (86%) are over 80% with one gap of 8 m each.

Pictures (`above 6:chalk --png ... --at 0,0 --at 0,60 --at -60,0` and `meets ... --whole`):
`chalk-seed6-c118-r4-at0_0.png`, `-at0_60.png`, `-at-60_0.png`, `chalk-seed6-c118-r4-whole.png`; round 3's are its before.

## Chalk's squares whole (C119)

The user (2026-12-04, `docs/work/RULINGS.md`, "Chalk's town core is terraced rows, and its squares are whole"), on
C115's stills: Towa, Fapath and Pegok Stones ran together into one torn paved field at the landing. Built in
`CitySquares.Square` (chalk's only, through its plan rules' squares; bone's plans unchanged to the byte):

- **Overlapping squares merge:** a square whose disc would overlap another's is merged into it, one disc holding both
  meetings 3 m inside its edge, with one sarsen and one ring of shops (the older's name), at most the squares' greatest
  (24 m; the harbour square's 28.5 m); where that is too great it is laid beside it, as wide as the room between or its
  least just outside, else not at all. A merged or grown square also keeps inside it the street ends already cut on the
  old square's edge.
- **The harbour square holds the quay:** the first square laid within 60 m of the quay holds the quay on its edge, moved
  from its meeting toward the quay only as far as that asks; a square merges into it only where the merged square still
  holds the quay clear of every building's room.
- **Off a bank where it can be:** a square whose ground at its meeting is not flat within 2 m at any radius down to its
  roads' ask is moved, its meeting kept inside, to the nearest flat disc on the terrace most of its streets reach, else
  on any, else stays.

| Tonos | Before (C118, the plan as C115 left it) | After |
|---|---|---|
| Squares | 21 | 21 |
| Overlapping another or the market | 2 (Towa and Fapath by 16.9 m, Towa and Pegok by 1.1 m) | 0 |
| The quay off the harbour square's edge | 11.6 m (Towa Stone) | inside it, 0.5 m (Towa Stone, moved 12 m) |
| Level whole (`CityCorridorsTests`) | 6 | 7 |
| Households, homes | 239 in 219 | 239 in 222 |
| Merged | | 0 (each overlap laid beside) |
| Slivers under 60 degrees (`above`) | 0 | 0 (a small square at a square's edge is kept unless the square covers it whole) |

At the landing Towa Stone now holds the quay, Pegok Stone (the meeting of Maru, Los and Kerul Streets, 16.6 m) and
Fapath Stone (the crossing of the main street's switchback and Lodus Street, 3 m) stand beside it, not over it: merged
with it they would be too great or lose the quay (Pegok's to the fish landing's room). No pair of Tonos's squares merges
within the size a square may have while keeping its streets' ends and the quay; the rule is there for a city where one
can.

**Not done: none across a bank, each flat.** 14 of 21 squares are still not level whole. While building, the ground
under those at their meetings spanned 6 to 19 m (a 10 m terrace's bank under most): no flat disc holds the meeting, and a
square moved off it would leave the streets meeting outside it (question 1).

**Second round, on C118's blocks (the user's answers, 2026-12-04: "Square on one terrace", "Judge on stills first").**
With the core laid in blocks (C118) the streets that met by the landing are gone: on C118's branch Tonos has 15 squares,
none within 60 m of the quay (the nearest, Zeliwar Stone, about 100 m off it), none overlapping, 6 level whole. Built:

- **A harbour square at the quay** (`CitySquares.AtTheQuay`): where no meeting lays a square within 60 m of the quay,
  one is laid through `Square` at the point of the street nearest the quay, so it holds the quay on its edge. Haho Stone
  (12 m) now holds Tonos's quay 0.2 m inside its edge. The landing is not moved and no harbour square is grown.
- **Square on one terrace: tried, not kept.** Each square levelled whole at the height most of its streets' ends reach,
  and a stair (C100's flights, `TerraceStairFit`) from each street that ends on its edge from another terrace: 9 such
  streets on Tonos (onto Pewalith, Nera, Tadugok, Perak and Karun Stones, 3 to 19 m up or down), and a stair fits only
  1 of them (Toth Street onto Karun Stone, 5 m): the others' first flight stands 7 to 12 m over the square's floor along
  its edge, or its treads 0.2 to 0.7 m under the street's own cut where it runs off the edge down the street. Kept, it
  would have left 8 streets ending at a 3 to 12 m wall at a square's edge, with no stair play could lay, so it is not in
  this branch (question 1).

| Tonos | C118's branch | After |
|---|---|---|
| Squares | 15 | 15 |
| Overlapping another or the market | 0 | 0 |
| The quay off the harbour square's edge | no square within 60 m (about 100 m) | inside it, 0.2 m (Haho Stone) |
| Level whole (`CityCorridorsTests`) | 6 | 5 |
| Households, homes | 239 in 234 | 239 in 232 |

Pictures (`above 6:chalk --png docs/design/studies/chalk-city <tag> --at 76,-30 --at 48,-48 --at 113,101`, before from
C118's final branch, after from this one; 120 m across):

| Before | After | What it shows |
|---|---|---|
| `chalk-seed6-c119-before-at76_-30.png` | `chalk-seed6-c119-after-at76_-30.png` | the landing: after, Haho Stone holding the quay |
| `chalk-seed6-c119-before-at48_-48.png` | `chalk-seed6-c119-after-at48_-48.png` | between the landing and the market |
| `chalk-seed6-c119-before-at113_101.png` | `chalk-seed6-c119-after-at113_101.png` | Pewalith Stone and Karun Stone |

### Round 3: a square's streets from another terrace (C119)

The user's answer (2026-12-05, "Chalk round 3 answers"): a street from another terrace stops at its own terrace's edge
and runs along it to where a stair fits; a square is levelled whole only where every such street has its stair, otherwise
it stays stepped.

**Built** (`SquareStairs`, in `StreetBeds.Lay`; chalk's only, bone's plans the same to the byte but the cost line): each
square is levelled whole first; each street ending on its edge from more than 3 m (`MeetMost`) higher is cut back to its
terrace's edge with a C100 stair down to the square, fitted on the levelled ground, else carried along the edge
(`TerraceAlong`); not where a lane ends on the piece the cut would take. Only where all of a square's such streets have
their stair is it kept whole; else every one is put back and the square stepped. A stair lost later on the ground as
laid sends its square back to stepped and the beds are laid once more.

**Tonos:** 29 streets reach a square from another terrace: 14 from a lower terrace (a terrace stair is laid down from its
street, so none), 12 with no stair that fits or with a lane ending on the piece the cut would take, and 3 whose stair
fits (Ragos and Vik Streets onto Zeliwar Stone, before a lane on each) on squares that another street keeps stepped. So
no square with such a street is levelled whole; 1 of 15 is levelled whole by the rule (it has none) and 4 of 15 stand
level whole on the ground. Tries on the way: fitted before the square was levelled, 3 stairs stood on a 10 m cut (Pok
Street's, Satak Lane's onto Pewalith Stone); with lanes ending on the cut piece allowed, Sulith Stone was whole with Wogor
Street's and Niruk Lane's stairs, but Kawal and Rava Lanes were left 6.3 m short of any street.

Pictures (`above 6:chalk --png ... c119-r3 --at 113,99 --at -204,170 --at -163,190`): `chalk-seed6-c119-r3-at113_99.png`
(Pewalith Stone), `-at-204_170.png` (Sulith Stone), `-at-163_190.png` (Zeliwar Stone).

### Round 4: a square's own stair, lanes cut back to the stair's head (C119)

The user's answers (2026-12-05, `docs/work/RULINGS.md`, "Chalk round 4 answers"): a square gets its own stair from its
edge down to a lower street's end; a lane ending on ground the cut removes is cut back to the stair's head.

**Built** (`SquareStairs`; chalk's only, bone's plans the same to the byte but the cost line): a street from a lower
terrace is cut back where it leaves its own terrace going up, and a stair runs from the square's edge down to its new end
(`CityStair.square`); a cut is tried a point further back at a time, up to 20 m, until its stair fits; a lane ending on
the piece a cut takes is cut back to the stair's head (`ToTheHead`). The rest as round 3: a square whole only where every
such street has its stair.

**Tonos** (on C118's round 4 plan): 3 of 15 squares levelled whole (round 3: 1): Sulith Stone (Wogor Street's and Niruk
Lane's stairs), Zeliwar Stone (Ragos and Vik Streets') and the one with no such street; 4 lanes cut back to a stair's
head. What keeps the rest stepped, street by street:

| Square | Street | From | Its stair |
|---|---|---|---|
| Towa | Riru Street | below | fits |
| Towa | Ravath Street | below | a tread 0.42 m under the ground (off the edge, flight 2) |
| Pewalith | Pok Street, Satak Lane | above | fit |
| Pewalith | Tometh Street | above | a street, not a lane, ends on every cut |
| Tari | Los Street | above | fits |
| Tari | Sal Street | below | a tread 3.87 m under the ground |
| Kegok | Pemur Street | above | fits |
| Kegok | Woho Street | above and below | its foot 1.1 m off the ground; a tread 0.38 m under |
| Tadugok | Pes Street | above | fits; the square still not whole (not traced) |
| Hak | Pes Street | below | a tread 0.31 m under the ground |
| Sano | Toth Street | below | a tread 0.27 m under the ground |
| Karun | Pok Street; Toth Street | below; above | its foot 3.9 m off the ground; a building or street in its way |
| Nera | Nevath Street; Zekimuk Lane | below; above | treads 6.2 and 6.1 m over the ground |
| Perak | Nevath Street; Los Street | below; above | treads 8.2 to 8.7 and 6.7 m over the ground |
| Famegol | Tor Street | below | a street, not a lane, ends on every cut |
| Haho | Kerul Street | above | no rise to cut at (the harbour square, 1.5 m, below the 6.1 m street's terrace) |
| Nera | Havar Lane | below | no rise to cut at |

Two lanes cut back to one stair's head (Kawal and Rava Lanes, Wogor Street's onto Sulith Stone) first lay on each other
and on the street's end (3 m2 of street on street); a small square is now laid at a stair's head where lanes are cut back
to it, each lane ending on its edge (`SquareStairs.TakeUp` takes these up with the beds). Most stairs from below bury
their first treads where the square's own bank meets the lower street's ground.

**The crowd at 21:00 (round 3's CrowdTests failure):** two people sat 0.49 m apart on and beside a bench 348 m north of
the market. A bench seat held only the 0.5 m cell its point falls in, and the next person was stood at the middle of the
cell beside it (`CityCrowd.Seat`, `Claim`), which can lie under 0.5 m from the seat: the crowd's, exposed by C119's
square moving that bench. Fixed here: a seat holds every cell whose middle lies within a cell's width of it (`Around`).

Pictures (`above 6:chalk --png ... c119-r4 --at -204,170 --at -163,190 --at 113,99`): `chalk-seed6-c119-r4-at-204_170.png`
(Sulith Stone), `-at-163_190.png` (Zeliwar Stone), `-at113_99.png` (Pewalith Stone).

## Eye-height read by the five, 2026-12-05 (C121)

The user (2026-12-05): design towns by the five ingredients (`docs/design/research_notes/town-design-five-ingredients.md`),
and test it the player's way: from a street spot at eye height, can you tell which quarter this is, is there a landmark
to steer by, and which way the main street lies. A fourth read from the same day's note
(`docs/design/research_notes/exploration-closest-unexplored.md`): is there a corner or a gap in the skyline that
promises somewhere unseen. This is the first read, on `develop` at aefd2a9, before the blocks along the market's
terrace and the whole squares (C118, C119) land.

**How the stills were taken.** Tonos (seed 6) in the city's own scene in the PC's Editor, as `tools/measure/city/city.mjs`
lays it (`BOAT_CITY_AT=chalk:6`, Play mode, the player flown and looking, `editor.capture`), driven by a script in
the session's scratchpad with its own spots (no change to the tool or the game). At 10:00 in the morning, fair weather held
(`CityWalk.HoldFair`). The eye 1.6 m over the street's own laid height (or the ground, where higher), looking 40 m
along the street. The spots come from the plan, so the seed fixes them: two on the major roads leaving the market,
two at the quay, two on the lane through the bank's one gate, two in Halil Rows, the poor quarter. Each still's
facts (the nearest plot's quarter; the wool hall's and the market sarsen's bearing and whether a straight line from
the eye reaches them; the nearest major road) were measured in the scene; the four reads are by eye.

| Still | Where (plan m) | Quarter? | Landmark? | Main street? | A corner or gap that promises more? |
|---|---|---|---|---|---|
| `chalk-seed6-c121-market-1.png` | Sur Street, 30 m north of the market, looking down at it (330,-316) | **No.** Two plain grey flint houses, the same as every other street's. The plan puts this in the works quarter, Nimemeth Yards, but nothing shows it. Only a cluster of magenta stall blocks far ahead hints at a market. | **No.** The wool hall is behind (131 m, out of sight over the crest). The market's sarsen is straight ahead in a clear line, but it is a thin magenta post. | **Yes, by width.** You stand on a major road, wide and straight, running down to the market. Nothing but its width sets it apart. | **Yes.** The street drops over a crest with the sea beyond, and a street sign shows a corner ahead. |
| `chalk-seed6-c121-market-2.png` | the market's rim, looking out down Riru Street (320,-394) | **Partly.** Magenta stalls, the well-head, people and a lean-to porch say "market", but only through placeholders. The houses are the town's usual ones. | **No.** The sarsen is a magenta post beside you. The wool hall is behind (201 m) and hidden behind a building. | **Unclear.** Riru Street is a major road, but it looks no different from Sur Street, and nothing says which one is *the* main street. | **Yes.** The road bends round a tall house and climbs out of sight, with houses on the hill's skyline. |
| `chalk-seed6-c121-quay-1.png` | the harbour square, Towa Stone, 12 m in from the quay, looking toward the market (445,-407) | **No.** Bare, rough grey-and-sand ground, magenta people and a toppled magenta block. The sea is behind you. Nothing says harbour. | **No.** Towa Stone's sarsen is a checked post. The wool hall (270 m) and the market's sarsen are both behind the rise. | **No.** No paving can be seen, and nothing shows a road leaving the square for the market. | **Weakly.** A rise ahead hides everything, and a few roofs show at its ends. |
| `chalk-seed6-c121-quay-2.png` | Tos Lane at the fish landing, looking west along the shore (426,-455) | **No.** A lane over sand dunes. The fish landing is behind you, and the houses climbing the slope are the same as everywhere else. | **No.** Neither the wool hall nor the market can be seen. | **No.** The main street lies 34 m off to the right, out of sight. | **Yes.** The lane curves round a grassy hill, with houses up on the rise. |
| `chalk-seed6-c121-gate-1.png` | Mon Lane, just inside the bank's gate, looking into town (5,-319) | **No.** The whole town lies below you as rows of the same grey house and brown roof. Magenta field walls lie to the left. | **No.** The wool hall is almost straight ahead (5 degrees off), but it is 293 m away, a low plain block, and hidden behind houses at 108 m. | **No.** The gate's road is a lane. The nearest major road is 243 m away. | **Yes,** a sure thing in view more than a gap: the town spread out below, with lanes winding down into it. |
| `chalk-seed6-c121-gate-2.png` | Mon Lane, 66 m in from the gate, looking into town (54,-311) | **No.** Three-floor houses on a grass bank. The plan's fields quarter, Tahon Fields, looks like any other. | **No.** The wool hall is 21 degrees off, hidden by a house 17 m away. | **No.** As at gate-1. | **Yes.** The lane drops and curves right out of sight toward the sea. |
| `chalk-seed6-c121-poor-1.png` | Satak Street in Halil Rows, the poor quarter, looking uphill (449,-177) | **No.** The two houses in view are the same three-floor flint houses as in the market and on the hill. The poor's one-floor cottages, which make up half the quarter, are out of the frame. | **No.** The wool hall (178 m) and the market are out of sight behind the ground. | **No.** The nearest major road is behind you. | **Yes.** A gap in the skyline between two houses at the crest, exactly as the exploration note describes. |
| `chalk-seed6-c121-poor-2.png` | Newa Lane in Halil Rows, looking along the slope (471,-169) | **No.** Mostly grass, a street's cut bank, and one cottage high up. | **No.** The wool hall is behind you (148 degrees off). | **No.** The main street is out of sight. | **Yes.** The lane runs round the hillside toward a crest. |

**In short:** quarter 0 of 8 (1 partly, only through placeholders), landmark 0 of 8, main street 1 of 8 (1 unclear),
a corner or gap 7 of 8 (1 weak). Tonos's hills and bending lanes already pull a player on. But nothing at eye height
says where you are or which way the middle of town lies. Every quarter is built of the same grey flint house. The
wool hall, the great building, is a plain block about 3 m high (the plan's block, until its own round draws it) and
can't be seen from any spot. The market's and squares' sarsens are thin magenta posts. A major road differs from a
lane only by its width.

**Measured, not just seen:** the quarters of the nearest plots, the bearings, and the straight lines from each eye to
the wool hall (blocked at all 8) and to the market's sarsen (reached from market-1, market-2 and poor-2 only). The
wool hall's height (a 3 m block over its 42 m ground). Tonos's bank has one gate, on Mon Lane, a lane, where this
study's opening said four. Satak Street rides up to 7 m over the ground beneath it where it leaves Halil Rows (laid
22.0 m over ground at 14.7 m). Not traced. **Seen by eye:** the four reads in the table.

### Proposed tasks (for the curator to file)

1. **One main street, unmistakable:** from the quay a wide, paved street climbs through the harbour square to the
   market and on to the wool hall. It is paved in flint, lined with shop fronts and lamp posts, and wider than any
   other. Minor streets are narrower and packed chalk. Lanes are chalk tracks (question 3 above, the streets'
   surfaces).
2. **The wool hall stands over the roofs:** the wool hall built at its full height, so its roof shows over the houses
   from the market, the quay and the gate (C122 keeps the sight lines open; this is the building itself, round 8).
3. **Quarters that look different:** in Halil Rows, low one-floor cottages packed close on narrow lanes. On Ralidul
   Hill, tall houses standing apart with gardens. In Nimemeth Yards, yards, sheds and smoke. At Sata Quay, fish
   racks, nets and boats. Each is told at a glance, where today every street shows the same grey house.
4. **Edges between quarters:** a flint yard wall, a hedge or a terrace step that you cross where the harbour, the
   market, the works and the poor quarter begin, so you feel you have entered somewhere else.
5. **The harbour square as a landing:** stepping off the boat, a level, paved square with the main street plainly
   leaving it uphill, not rough bare ground (partly C119's).
6. **Squares as places:** the market and the squares are seen from the streets that enter them, by their stalls, their
   sarsen standing stone and people at work. Today these are magenta blocks (chalk's stall and sarsen pieces).
7. **A gate on a main road:** the bank's gate stands where a major road leaves the town, with its flint piers seen
   from inside and out. Today the only gate is on a lane, 240 m from any major road, and draws nothing.
8. **A second landmark on the far side:** a tall thing (the windmill by the gate, a beacon or a great tree) seen from
   the poor quarter and the gate, so a player on the town's edge has something to steer by.

## The wool hall at its full height, 2026-12-05 (C124)

The wool hall is now drawn from its recipe in Tonos (`CityBlocks.FromRecipe`), not as the plan's 3 m block. Its recipe
was held to the guide (`docs/design/cities/chalk/architecture.md`): a chalk band every 1.6 m up on all four walls (only
the back had them), the white horse over its door (chalk on an oak board), tall windows down both sides, its thatch as
steep as the guide's roof line (0.75 + 0.08 x the roof's age of its width; 0.6 before) and a broader oak louvre. It stands
18.2 to 21.4 m by the roof's age (15.6 before); Tonos's is 18.8 m (its parts from 41.4 to 60.2 m up, on ground at 42 m).
The four variations, from the core: `chalk-c124-wool-hall.png`.

**From C121's 8 spots,** the same eye (1.6 m over the street) and place, at 10:00 in fair weather. The roof was measured,
not only seen: a second still with the hall's thatch and louvre drawn over in flat cyan, its pixels counted.

| Spot | Looking as C121 did | Turned to face the hall | The hall's top over the eye, how far |
|---|---|---|---|
| market-1 | behind (169 degrees off) | hidden by the terrace and its houses | 44.8 m, 131 m |
| market-2 | behind (164 degrees off) | **shows**: its gold thatch and louvre over the roofs at the head of the stair (1,648 px), `chalk-seed6-c124-market-2-toward.png` | 46.6 m, 201 m |
| quay-1 | 74 degrees off, out of the frame | **shows** over the houses beside one in front (652 px), `chalk-seed6-c124-quay-1-toward.png` | 49.7 m, 271 m |
| quay-2 | 57 degrees off, out of the frame | hidden by the slope | 57.1 m, 299 m |
| gate-1 | **a sliver** of the ridge and louvre between houses (71 px) | the same (78 px) | -6.7 m, 293 m |
| gate-2 | hidden by a house 17 m off | hidden | 5.2 m, 246 m |
| poor-1 | 51 degrees off, out of the frame | hidden by the ground | 34.2 m, 178 m |
| poor-2 | behind (149 degrees off) | hidden by the ground | 39.2 m, 201 m |

So its roof shows from 3 of the 8 spots (market-2 and quay-1 when the player turns to it, gate-1 barely), where C121 found
it from none. Most of the spots face away from it, and from the rest the terraces' banks and the houses nearest the eye
hide it: keeping those views open is C122's. Its thatch reads light gold against the blocks' olive roofs.

## A second landmark: the windmills, 2026-12-05 (C129)

The guide settles which: its silhouette is "windmills on the skyline" (`architecture.md`), and the plan's landmarks
already named the post mill on the summit as the candidate "if it stands there". It did not: Tonos's one mill stood on
the summit by the bank's gate (-8,-302), on the gate's side of the wool hall, a 9.3 m mill with sails 3.2 m long drawn as
the plan's block. So the windmill was drawn bigger from its recipe and a second laid on the far side.

- **The post mill** (`ChalkKit`, its plot 12 x 12, was 7 x 7, so its sails can be a mill's): four sarsen piers and
  crossed oak sills under a trestle and a 0.6 m post, the oak body 3.2 x 4.6 m from 5 m up under a curved roof, a ladder
  up to its door on the street side and the four sails, 5.6 m long, on the side away from it (as a post mill's ladder
  and tail are behind and its sails before). 13.4 to 14.0 m high; the sails stand at the roof's age's turn (10 to 85
  degrees), two furled to their bars on a mill with its `extra`, a trestle 0.8 m taller with `tall`. The four from the
  core: `chalk-c129-windmill.png`. Kept: an oak body on a trestle and sarsen piers, four cloth sails. Chosen where the
  guide is silent: the ladder, the furled pair, the sails' size. Not kept: no door leaf, no millstones inside (shut
  rooms, as the wool hall's).
- **Two in a town** (`CityLayouts.Works`): the miller on the summit, and a second on the highest free ground within the
  town's radius across its middle from the first and 150 m or more from the great building (inside the radius since
  seed 5's, on the rim, kept its bank's end from the beach). Tonos's first stands at (-39,-326), 14.8 m on
  ground at 65 m over the gate; its second at (392,-108) on the hill over Halil Rows, its top 66.5 m up, 151 m from the
  wool hall. Laying the bigger plot moved Tonos's plan: the first mill 38 m along the summit, three major spurs to works
  (one before), 230 of 239 houses laid (225 before), and some streets renamed (C121's poor-1 is now on Mavan Street).

**Seen from where, measured:** a ray from 1.6 m over every street point of each quarter to each mill's top (and its
middle), against everything solid:

| Quarter | Street points | The far (east) mill's top, its middle | The summit (west) mill's top, its middle |
|---|---|---|---|
| Halil Rows (poor) | 904 | 338, 198 | 130, 22 |
| Tahon Fields (the gate's) | 462 | 146, 101 | 55, 4 |
| Ralidul Hill | 927 | 474, 405 | 243, 179 |
| Nimemeth Yards | 1,017 | 415, 308 | 329, 84 |
| Zehos Market | 1,093 | 494, 432 | 115, 97 |
| Sata Quay | 149 | 87, 66 | 7, 3 |

**From C121's 8 spots,** at 10:00 in fair weather, the mills drawn over in flat cyan and counted (pixels at 1280 x 720):

| Spot | As C121 looked: east, west | Turned to the east mill | Turned to the west mill |
|---|---|---|---|
| market-1 | 0, 0 | 0 (217 m, the terrace) | 0 |
| market-2 | 0, 0 | 7 | 0 |
| quay-1 | 0, 46 | 173 | 30 |
| quay-2 | 0, 0 | 3 | 0 |
| gate-1 | **84** (straight down the lane, 441 m), 0 | 77 | **9,806** (44 m), `chalk-seed6-c129-gate-1-toward-west.png` |
| gate-2 | 0, 0 | 0 | 587 |
| poor-1 | 0, 0 | 0 (90 m, the street's cut banks) | 0 |
| poor-2 | 0, 0 | 0 | 0 |

So from the gate a mill stands over you and the far one shows down the lane across the town (`chalk-seed6-c129-gate-1.png`).
C121's two poor spots lie in sunken streets and see neither; from Sar Street in the Rows the far mill stands on the
skyline (3,079 px, `chalk-seed6-c129-poor-5-toward-east.png`), and from Ragos Street at the Rows' foot (149 px). Pictures:
`unity/Builds/pictures/C129/windmill/` and `.../city/after`.

## Rows and whole squares on the two windmills, 2026-12-05 (C118, C119 round 5)

Develop's two windmills (C129) merged into rows and whole squares (C118, C119 round 4) broke four long tests that pass
on each side alone. The causes, each where the mills' bigger plot and second road met the rows' and squares' rules:

- **Tonos's Riru Street had 1 sign of 2, and its major roads fell apart.** The far mill's works road makes a meeting on
  the summit, Karun Stone, which C119 levels whole with its own stair down to Riru Street (a major road from the
  terrace below). The stair moved the street's corner sign to its head on the square, but the street now ends at its
  foot; and the major roads' grouping counted a square only by distance, not by its stair. Now the sign goes to the
  street's new end, and a street a square's stair serves reaches that square (`SquareStairs.Serves`).
- **Sagorith's wall ended inland at an 11 m sea cliff (seed 5).** The great building's link road, laid after the core's
  rows, was cut by the rows into a loose piece, so the major roads stood in two groups; every works road after it was
  refused, and Sagorith lost its far mill, which had held the town's east edge out. `Link` now keeps a try only where
  the major roads stay joined. Sagorith: both mills, its wall at the water at both ends (the east one down 2 terraces).
- **Kara's wall has a tower at one flank of 2 (seed 51): not mended.** Kara's mill on its 12 x 12 plot needs a 160 m
  works road of its own (the 7 x 7 one fronted a road). With the rows that road gives the houses enough frontage that
  Kara skips its back-lane round (183 streets, 321 before), so its north-east outskirts are never laid and its wall's
  east end stops inland at a cliff, which the wall's rules allow. The second mill plays no part (without it the same).
  It is the plot shift the user kept for C129; the test's sample (seed 51 among `CliffTopped`) is the curator's to pick
  again or keep.
- **Sulith and Zeliwar Stones** are the same two squares, level, with the same four stairs: the mills' two new squares
  come first in the naming, so they are Haho and Wolo Stones now.

Tonos: 239 homes of 239; the market's terrace's 9 lanes 76% fronted of 640 m (3 over 80%, 3 with no gap over a lane's
mouth: the merge's shift, 78% and 4 before it); 5 of 17 squares level whole with 5 stairs (Karun Stone's Riru Street,
Haho Stone's Ragos and Tomus Streets, Wolo Stone's Wogor Street and Rava Lane), Famegol Stone (by the far mill) and Sano
Stone level with none needed. Bone's plans byte for byte. Seeds 4 and 9 retaken.

## One main street, gates on the main roads, the terrace's lanes to their ends, 2026-12-07 (C123, C128, C135)

From C121's eye-height read and the user's town design by the five. Built in the core's plan (cloud); the stills are the
PC's. Measured with `mainstreet 6:chalk --pieces` (new) and `rows 6:chalk --terrace --all`, on `develop` at 944ed37 before.
Bone's three plans (`city 13 bone`, `city 1 bone`, `city 15 bone`) print the same to the byte, the cost line aside.

**The street order as data (C123).** Chalk's plan rules carry its order (`CityStreetOrder`): the *main street* 10 m wide,
flint set in chalk, fronted by shops; a *street* (the other major roads and the minor streets) by its rank's width (8 or
6 m), packed chalk, fronted by homes; a *lane* 2.4 m, a chalk track, fronted by homes. The main street from the landing
to the market and on to the wool hall is laid at its width; late in the plan, before the wall, the walk from the quay to
the wool hall's door (by the streets and squares, the narrower ranks dearer) is marked the main street and widened where
no plot stands; its gaps are filled with rows of workshops, the street's own, and its homes traded for workshops; every
street is given its order's floor, which play draws (the main street paved and kerbed, the packed chalk streets and the
chalk tracks trodden, until chalk's own street surface is drawn).

| Tonos's main street | before | after |
|---|---|---|
| the walk, quay to market to wool hall | 327 m | 326 m |
| on the main street | none marked (the island's Kerul Street 121 m, its 6 m piece, Sur Street 180 m, Zehor Street 20 m) | 94%: Kerul Street 127 m and Sur Street 180 m; the last 19 m on Zehor Street, a 6 m minor street, to the hall's door |
| width | 10 m on the island's piece, 8 m on Sur Street, 6 m at the door | 10 m on all of Kerul and Sur Streets; the widest other street 8 m |
| floor | paved as every major and minor street | flint set in chalk; every other street packed chalk, every lane a chalk track |
| fronted at the building line | 11% of 348 m | 32% of 366 m |
| of that, shops and works | 0% | 71% (11 row workshops laid along it, 4 workshops traded plots with its houses) |

Tonos has 40 workshops, 29 the households want and 11 the main street's own (question 1 below). What still stands in the
main street's gaps: the terraces' banks Sur Street climbs and the island's main street's switchback at the landing,
where no plot fits (`rows 6:chalk --main --gaps`).

**Gates on the main roads (C128).** Since the windmills' works roads (C129), Tonos's bank had 7 gates: 6 on three major
roads that go out through one gate and come back in by another (Riru, Nilonen and Hamu Streets, each twice) and one on
Mon Lane, the island's path west, 4.4 m wide, 51 m from Hamu Street's gate. A lane's crossing on no major road, a major
road's gate within 160 m, is now led round outside the bank to the major road (`CityWalls.ToTheMainRoads`): Mon Lane is
cut back inside to where it meets Hamu Street, and the island's path outside (Suneth Lane) is joined to Hamu Street
outside its gate by a 27 m lane, so arriving overland from the west leads in through Hamu Street's gate at (-325,105).
Now 6 gates, every one on a major road; no major road crosses the bank without one (`CityWallTests`).

**The terrace's lanes to their ends (C135).** The measure leaves out a lane's metres beside the market's stalls and
troughs (within 12 m of its edge) and beside a small square, where no house stands by design. The row filler then draws
an end house standing back off a gap at a bend or a crossing up to 6 m forward to the building line, and fills each gap
left with row plots as wide as it holds. Pol Lane's bend (Rino Lane today, its 50 m piece): the two end houses brought
to the lane, 63% to 77%, its widest gap 17 m to 6 m.

| The market's terrace's lanes, by the changed measure | before | after |
|---|---|---|
| Woho Lane (the market's rim, Talin's), 73 m | 82% | 80% |
| Woho Lane, 20 m | 67% | 66% |
| Vik Lane (Falol's), 64 m | 76% | 83% |
| Rino Lane, 82 m | 81% | 81% |
| Wovak Lane, 36 m | 86% | 86% |
| Rino Lane (Pol Lane's bend), 50 m | 63% | 77% |
| Kas Lane, 45 m | 92% | 92% |
| Vik Lane, 17 m | 48% | 48% |
| Rino Lane, 22 m | 74% | 74% |
| Vik Lane, 6 m (a new piece, nothing measured) | - | - |
| in all | 77.8% of 627 m, 4 over 80% | **80.4% of 624 m, 5 over 80%** |

By the old measure the same lanes were 76% of 640 m before (C118 round 5). Still short: the short pieces of Woho and
Vik Lanes at their crossings (66% and 48%), where a plot would lie across the next street or over a terrace's edge.

## Roads leave by one gate each, 2026-12-07 (C138)

The user, on C128's round: Tonos's 6 gates stood on 3 major roads that each went out through one gate and came back in
by another; take those loops inside the wall, three gates at most. Read on the plan (`planexport 6 chalk`), they are not
the windmills' works roads alone:

- **Riru Street** is the chalk plan's cross street, laid from the market south-west at its grade across the 10 m
  terraces; the way finder took it out 190 m past the houses, round to (-405,-218) and back through a square outside the
  bank at (-355,-171), where Hamu Street (the summit mill's works road, since C129) and a second piece of Riru Street
  meet it. Three gates opened on that one network: (-212,-227), (-296,-220) and (-367,-144).
- **Nilonen Street** runs from Polis Road's meeting north-east out through (235,230), up a hairpin and west past the
  lean-to cottages outside the bank (23 homes), back in through (98,395) to its end at (-79,380).
- **Hamu Street**'s other gate, (-325,105), is its way out to the summit mill (-386,49) and the island's path west
  (C128's lane to Suneth Lane): one gate, one way out.

**The rule (`CityWalls.OutAndBackIn`, `TakeIn`, in `Lay`):** the city's streets outside the bank's line, joined where
one ends on another or on a square or place outside, with every branch that ends outside taken off; a network left
that reaches the line at two places or more (one on the bank itself) and runs over 60 m outside (C98's corner rule
mends the shorter ones inside) has the line laid again round it, the outlying houses within 30 m of it taken in with
it, kept only where the streets then cross the line fewer times. Laid on every walled city; only Tonos moves.

| Tonos (`mainstreet 6:chalk`, `walls 6:chalk`) | before | after |
|---|---|---|
| gates | 6: Riru Street at (-212,-227) and (-296,-220), Nilonen Street at (235,230) and (98,395), Hamu Street at (-367,-144) and (-325,105) | 1: Hamu Street at (-325,105) |
| roads out of one gate and back in by another | 3 | 0 |
| the bank | 1,829 m | 1,673 m |
| homes outside the bank (plots, areas) | 23 (24, 3) | 1 (2, 1) |
| the main street | 326 m, 94% on it, fronted 32%, 71% of that shops and works | the same |

Seed 24's chalk city has one such loop (Fari and Zelith Streets, gates at (310,315) and (266,206)); laid round it the
line crossed the island's lanes three times more (Tos and Mome Lanes), so it is left as it was. The other chalk cities of
the wall tests (seeds 2, 4, 5, 8, 9, 10, 15, 25, 30, 39) and bone's (13, 1, 15) lay byte for byte as before.

The plan from above, before and after (streets red for the major roads, orange minor, grey lanes; the bank green, its
gates ringed; drawn from `planexport 6 chalk`'s plan.json): `chalk-seed6-c138-plan-before.png`,
`chalk-seed6-c138-plan-after.png`.

Questions for the user (C138):

1. **Tonos has one gate now**, Hamu Street's on the west, where the summit mill's road and the island's path west go
   out; arriving from any other side walks round to it. *Recommended:* keep one: no main road leaves the town
   elsewhere, and a gate on no road would be C128's fault again. The other choice: a task that runs a main road out
   through the bank on the east (Nilonen Street on toward the hinterland) for a second gate.
2. **Seed 24's chalk city keeps its loop** (Fari and Zelith Streets out of one gate and back in by another), because the
   bank laid round it crossed three of the island's lanes. *Recommended:* leave it until seed 24's city is played; the
   other choice is to take it in anyway and lead those lanes round to a main road's gate, as C128 does.

## Each quarter looks its own, 2026-12-08 (C125)

C121's eye-height read told the quarter at 0 of 8 spots: every quarter was the same grey flint house. The plan's rules
now hold each quarter's look as chalk's data (`CityPlanRules.quarters`, `CityQuarterLook`): its flint houses' floors,
how far apart its homes stand and what fills the room between, its lanes' width, and the things that dress its streets
by its own work. Tonos is laid by it (`CityQuarterLooks`: `Pack` and `Lanes` before the street beds, `Gardens` and
`Dress` once the households are sized). Edges between the quarters are C126's.

| Tonos (`quarters 6:chalk`) | before | after |
|---|---|---|
| **Halil Rows** (poor): floors | 1.53 on average (42 of 1, 10 of 2, 12 of 3) | 1.34 (42 of 1, 22 of 2, none of 3) |
| its houses apart at the middle | 7.9 m, 2% within 1 m | 3.6 m, 20% within 1 m (23 homes slid toward their neighbour) |
| its lanes | 2.4 m wide | 2.2 m on average (20 lanes at 2.0 m; the rest kept 2.4 where another street ends on them) |
| its dressing | none | water butts 54, washing lines 53 |
| **Ralidul Hill** (high): floors | 2.24 (29 of 2, 9 of 3) | 2.56 (15 of 2, 19 of 3: every deep plot that holds the house) |
| its houses apart at the middle | 6.5 m | 11.0 m (4 homes left as apple garths, their households two to a tall home) |
| its lanes | 2.4 m | 2.4 m |
| **Hal Yards** (works): dressing | none | sheds 37, woodpiles 19, handcarts 18, each within 30 m of a works |
| **Math Quay** (harbour): dressing | none | fish racks 7, net racks 6, boats drawn up 6, each within 40 m of the waterfront |
| house size (footprint, every quarter) | poor 52 m2, hill 84, works 84, quay 51 | the same |
| homes, households | 239 homes, 239 households | 235 homes, 239 households (4 homes of two) |

The dressing is magenta in play (`KitBuildings.MissingSize`, the user's rule for what chalk has not drawn yet) until
chalk draws its pieces. Bone's plans and every other city kind are as before (no looks in their rules). The other chalk
cities move as Tonos does by their own quarters (seeds 4 and 9 retaken).

**Stills for the PC (C121's eight, as C121 took them, `BOAT_CITY_AT=chalk:6`, 10:00, fair):** `market-1`, `market-2`,
`quay-1`, `quay-2`, `gate-1`, `gate-2`, `poor-1`, `poor-2`, each read again for "which quarter?". The spots come from the
plan, so they may have moved with C123, C138 and this; where one now falls on no street, the nearest street point.

Questions for the user (C125):

1. **The poor quarter's flint houses stay two floors among its one-floor cottages.** The plan lays a quarter of its
   homes poor (60 cottages), and the quarter is drawn round them, so 22 flint houses of the middling stand in it.
   *Recommended:* keep them, at two floors, so the rows read low; the other choice is more cottages than a quarter of
   the homes, where the poor quarter lies.
2. **The hill's gardens are few (4).** Most hill homes already stood 6 m or more apart; the look asks 9 m. *Recommended:*
   keep 9 m and judge on the stills; the other choice is a hill house every other plot (about 15 gardens), its
   households two to a home.
3. **The dressing's pieces.** Fish racks, net racks and boats drawn up on the quay; sheds, woodpiles and handcarts in the
   works; water butts and washing lines in the poor quarter. *Recommended:* draw them in chalk's round (the city-kind
   skill, one kind at a time); smoke over the works is the smoky works' own (tannery, tar shed, smithy), not dressing.

## Edges between the quarters, 2026-12-08 (C126)

C121's eye-height read: crossing from one quarter to the next nothing said so ("Edges between quarters: a flint yard
wall, a hedge or a terrace step that you cross where the harbour, the market, the works and the poor quarter begin").
Each quarter's look now names its edge piece and its rank (`CityQuarterLook.edge`, `edgeRank`), and chalk's rules the
piece where the ground steps (`edgeStep`); the plan lays them last (`CityQuarterEdges`):

| Quarter | Its edge piece (kit, drawn magenta until C139a) | Rank |
|---|---|---|
| Math Quay (harbour) | flint yard wall, 2 x 1.6 x 0.5 m a piece | 4 |
| Hal Yards (works) | flint yard wall | 3 |
| Zehos Market | chalk step, 2 x 0.4 x 0.6 m (the market's terrace a step up) | 2 |
| Halil Rows (poor) | quickset hedge (hawthorn), 2 x 1.5 x 0.9 m | 1 |
| Ralidul Hill (high) | quickset hedge | 0 |
| Tahon Fields | none (its neighbour's) | |

Where two quarters meet (the divide, the line where both middles are nearest: the plan's own `QuarterAt`), among the
houses and off every street, square, doorway, building, the bank and the furniture, on dry ground that is no cliff, a
piece every 2 m: the higher-ranked quarter's; a chalk step where the ground rises a metre or more across 4 m; none
where it rises over 2.5 m (a terrace's bank already stands there: 71 m of divide on Tonos). Where a street crosses a
divide that is built over at the street, a stub of two pieces stands square to it at its mouth.

Tonos (`quarters 6:chalk`; the market at 346,-374, places below from it): **348 pieces, 696 m** in 72 runs (10 of
them stubs at a street's mouth, 4 m each). The divides and what stands on them:

| Divide | Edge |
|---|---|
| Market and Quay | flint yard wall 40 m in 6 runs and 2 stubs (Kerul Street, Rino Lane), a chalk step 6 m where the ground steps |
| Market and Rows | chalk step 32 m in 2 runs (Pemur Lane) |
| Market and Hill | chalk step 136 m in 9 runs down the market's west side and 3 stubs (Mon Lane, Ravath Lane either side) |
| Market and Yards | flint yard wall 36 m in 3 runs and a stub (Sur Street), chalk step 64 m in 5 where the ground steps |
| Quay and Rows | flint yard wall 4 m and a stub (Rinek Street) |
| Rows and Yards | flint yard wall 60 m in 8 runs and a stub (Nirimu Street), chalk step 60 m in 6 where the ground steps |
| Hill and Yards | flint yard wall 6 m |
| Hill and Fields | quickset hedge 100 m in 7 runs and a stub (Sar Street), chalk step 12 m in 2 where the ground steps |
| Yards and Fields | flint yard wall 100 m in 11 runs and a stub (Lodus Lane) |

**Crossings:** 33 of the 34 streets that cross a divide inside the town pass an edge within 8 m of their side (24
before the stubs at the mouths), every major road's among them; the one bare is Mon Lane from the Hill into the Fields
(the divide there runs into a square and the lane's other side is the furniture's). Picture:
`chalk-seed6-c126-quarter-edges.png` (each building in its quarter's colour: the market orange, the quay blue, the Rows
brown, the Hill green, the Yards violet, the Fields pale; each quarter's middle a black ring; the edges a bar a piece,
the flint yard wall red, the quickset hedge green, the chalk step white; each crossing a yellow ring, red without an
edge). Bone's plans byte for byte (no edges in their rules); seeds 4 and 9 (chalk) retaken.

**Stills for the PC** (`BOAT_CITY_AT=chalk:6`, 10:00, fair, the eye 1.6 m over the street, as C121's), two crossings
and two more, each looking along the street across the divide:

1. `c126-quay-market`: Kerul Street where it crosses from Math Quay into the market, at (393,-417) plan m; the eye 15
   m back on the quay's side, looking along the street toward the market: the quay's flint yard wall stub at its mouth.
2. `c126-market-yards`: Mon Lane where it crosses from the market into Hal Yards, at (299,-324); the eye 15 m back on
   the market's side, looking into the Yards: the flint yard wall along the divide, 1.8 m off the lane's side.
3. `c126-hill-fields`: Keho Lane from Ralidul Hill into Tahon Fields, at (204,-352): the quickset hedge.
4. `c126-market-rows`: Pemur Lane from the market into Halil Rows, at (377,-284): the market's chalk step.

Each with the nearest plot's quarter either side, read for "did I just cross into somewhere else?".

Questions for the user (C126):

1. **The divides are straight lines between the quarters' middles**, so an edge cuts across yards and gardens at any
   angle and meets the streets wherever the line falls. *Recommended:* keep them for now and judge on the stills; the
   other choice is a task that draws each quarter's outline along its own plots' backs and the streets, so an edge
   follows the yards.
2. **The market's edge is a chalk step** (0.4 m), its terrace kept a step up from the quarters round it; on flat ground
   it is a kerb with nothing behind it. *Recommended:* keep it, it is the guide's terrace step; the other choice is a low
   flint wall (0.8 m) like the yards' but lower.
3. **A stub at a street's mouth** stands where the divide is built over: two pieces square to the street (Kerul, Sur,
   Rinek Streets). *Recommended:* keep them, so every major road's crossing shows an edge; the other choice is an edge
   only on the divide itself, 24 of 34 crossings.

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

**C119's**:

1. *Answered* (the user, 2026-12-04): a square sits on the terrace most of its streets reach, the other terrace's
   streets reach its edge by a stair. Tried (above): of the 9 streets on Tonos that reach a square from another
   terrace, a C100 stair fits 1. **Next question:** *Recommended:* let such a street stop at its own terrace's edge and
   be carried along that edge to where a stair fits (as C100's `TerraceAlong` does for a rib), the square levelled whole
   only where every such street has its stair, else stepped as now. The other choice: a square on a bank laid as two
   squares, one on each terrace, joined by one broad stair between them. *Answered* (the user, 2026-12-05): as
   recommended; built in round 3 (above): no square on Tonos with such a street gets all its stairs. **Next
   question:** 14 of the 29 come up from a lower terrace, which a terrace stair (laid down from its street) cannot serve.
   *Recommended:* let a square's stair run up from a lower street's end to the square's edge (a stair belonging to the
   square), and let a lane that ends on a piece a cut would take be cut back with it to the stair's head. The other
   choice: the two-squares-and-a-stair plan above, for squares on a bank.
2. *Answered* (the user, 2026-12-04): judge the landing on the Mac's eye-height stills first. Since the blocks, the
   landing has one square, Haho Stone at the quay; the stills of it are the Mac's.

**C118's**:

1. *Answered* (the user, 2026-12-04): lay the core's blocks first. Built (above); 17 of 61 core lanes over 80%, 17% of
   their sides fronted. **Next question:** the island's main street from the landing and the terrace banks keep rows
   off most of the core. *Recommended:* lay the blocks along the terrace the market stands on (lanes along its contour,
   cross lanes down the banks as stairs) and let the core's rows be laid before the works but the quay's (the fish
   landing and the inn by the quay keep their ground by rule, not by order). The other choice: judge the core on the Mac's
   eye-height stills of the market's terrace first, where the rows stand. *Answered* (the user, 2026-12-05): as
   recommended; built in round 3 (above): 25% fronted, 6 of 41 core lanes over 80%. **Next question:** the market's
   terrace holds only 4 lanes; most core lanes stand on other terraces. *Recommended:* measure the core as the market's
   terrace (the rows' ground) and let the outskirts' terraces keep detached houses; or lay blocks on every terrace in the
   core, each along its own contour.

**C112's** (the numbering below is C106's):

1. **Should more of a square's edge be shops and works, at the cost of homes?** Only 7 of its 19 edge plots are (every
   workshop Tonos lays but a pair in a row); turning the other 12 homes into workshops (the plan wants 29 and lays 9)
   would leave Tonos 12 homes short unless more are found. *Recommended:* yes, as workshops, with the homes found by
   letting a chalk home hold two households, as K35 does.
2. **Should the island's main street from the landing end on the squares' edges too?** It still runs through Towa Stone
   and into the market's middle to its sarsen. *Recommended:* yes, in a task of its own that cuts the city's piece of it
   and keeps the island's way in the ground, mending the shore's and the crossings' rules that broke when tried here.
3. **"Three floors where the plot allows":** every flint house plot on Tonos holds the whole house, so all 180 are three
   floors. *Recommended:* keep it, or say what should keep a house at two (a shallow plot, the high quarter, the poor).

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
   *Answered* (the user, 2026-12-04): taller terraces; chalk's are 10 m and Tonos houses 239 (Round 1, second half).
