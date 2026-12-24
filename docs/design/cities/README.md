# The cities: a compendium

One folder a city: its region, its architecture, its furniture, its materials, its people and what they care about,
its goods, its plan and zoning, its core buildings, and how its people speak. This is the one place a great city is
described, written so a person can read it top to bottom (C34, the owner's ask of 2026-11-26).

**The compendium is written first, and the code follows it.** When the two disagree, the compendium is the owner's
word and the code is brought to it, or the compendium is changed on purpose in the same commit as the code. A fact a
file takes from the code says which code at its top; what a file proposes (the people, their customs, their voice) is
marked as proposed for the owner, and a mechanic the game does not have yet is written only in that city's
`open-questions.md`.

## The nine cities

Each folder is named by the city's building kit id in the code (`City/*Kit.cs`). Three cities carry another id in
the plan's code (`CityThemes.cs`, the `city` and `regions` tools): the white grid is `grid` there, the town in the caps
`caps` and the cliff city of the birds `cliff`.

| City | Its ground (its home biome first) | Its shape | Its trade (its great building) | Done only there |
|---|---|---|---|---|
| [The chalk city](chalk/README.md) | Green downs; moor, pine fells | one street and its plots: a cross of major roads, narrow plots, a bank with gates | wool and the ship (the wool hall; the shipyard slip) | the ship is ordered here, and her frames rise on the slip |
| [The terraced cone](cone/README.md) | Smoking cone; ash garden, geode, rust | contour terraces, one row of houses each, one stair straight up | fire, stone and glass (the fire temple) | climb the stair at dawn with the fire-keepers and read tomorrow's wind from the plume |
| [The white grid](salt/README.md) | Salt pans; thorn scrub, glass dunes, risen reef | square dikes 30 m apart, courtyard houses on the high cells, pans in the low | salt (the salt store) | salt the catch, so fresh fish keeps |
| [The bone city](bone/README.md) | Whalefall; ice, risen reef | a spine street on the long axis, rib lanes bending back to the tail | whaling and oil (the rib hall) | sit a night in the rib hall and hear the ghost whale sing |
| [The city on the giant's back](giant/README.md) | Sleeping giant only | girths: great ropes across the back, a spine walk brow to tail, a floating quay, nothing cut | what the back grows and the riders' knots (the brow house) | be aboard at the giant's hour, when the whole city turns under your feet |
| [The stilt city](stilt/README.md) | Mangrove maze; palm isle, jungle, bamboo | rings of boardwalk round the quay, spokes out, houses on stilts over the mud | canoes, bark and the water market (the tide temple) | the tide makes the streets: canoe lanes at high water, mud at low |
| [The town in the caps](cap/README.md) | Mushroom wood; lantern moss, bamboo, jungle | houses round the giant caps' stems, rope bridges cap to cap, a ring road round the queen cap | spores, dyes and light (the queen cap hall) | walk the bridges at dusk and find rings of caps that were not there yesterday |
| [The cliff city of the birds](rookery/README.md) | Bird mountain; organ pipes, moor | galleries cut along the face every 8 m, a zigzag stair, rope lifts | eggs, guano and nets (the gannet hall) | ride the rope lift up the face at dusk when every bird comes home |
| [The city of lashed hulks](hulks/README.md) | any sheltered water, best a mangrove lagoon, a palm isle's or risen reef's lagoon, a crescent bay | wrecked hulls lashed in a raft round a moored flagship, bows to the swell | breaking wrecks, tar and rope (the flagship) | bring a wreck in and watch it become a street |

The two bizarre cities are the giant's back (a city on a living thing that must not be cut) and the lashed hulks (a
city that floats and works with the sea).

**Written before their code:** the city above the clouds ([people](peak/people.md), [voice](peak/voice.md)) and the town in the hollow ([people](hollow/people.md), [voice](hollow/voice.md)), each with
`"proposed": true` in its `voice.json`: no world gives them out yet (`CityVoices.Proposed`).

**Who lives in each, and what they wear** (proposed, #149): `docs/design/studies/149-nine-peoples/README.md`, the pictures, and its `wardrobes.md`, every outfit and why.

## How a world's five cities get their themes

A world has five great cities (D29). `CityThemes.Assign` gives them five of the nine, no theme twice:

1. The city on the sleeping giant is always the giant's.
2. The city of lashed hulks goes to the city whose ground fits it best, if that fit is 0.5 or more (`HulksFitLeast`).
3. The rest go by greatest fit, the nearer city to home first on a tie.

A theme's fit to an island is its biome's weight times its landform's (and, for the hulks, its reef's), the weights
written in each theme's `region.md`. A city's materials are always its own island's biome's: a chalk city on a moor
builds from the moor (`CityMaterials.For`).

## How towns take after their city: the fading rule

Every island looks to one great city (`CityRegions`): the nearest across the sea and the world's wrap, or, within
8 km of a sea lane, the nearer end of the lane; an archipelago belongs whole to the city its main island looks to.
Its **distance share** is its distance to its city over how far, on that bearing, the next city's region begins. As the
share grows the town keeps less of its city:

| Share | What the town keeps of its city |
|---|---|
| under 0.35 | the street plan, the house's shape, the roof, the colour and the mark |
| 0.35 to 0.55 | the house's shape, the roof, the colour and the mark |
| 0.55 to 0.75 | the roof, the colour and the mark |
| 0.75 to the edge | the colour and the mark |

Where the two nearest cities are within a fifth of each other, a town at the edge takes the plan of the nearer and the
roof of the farther. A town's materials are always its own biome's. The home island keeps its own look.

## How a city's main roads meet (C97)

The user (2026-11-30): "how do main roads join together and why ... the places where they join should probably be
places of commerce or markets ... think about why the roads are doing what they're doing." Every city's plan keeps to it
(`CityPlaces`, `unity/Assets/Boat/Scripts/IslandMaker/CLAUDE.md`; the study `docs/design/studies/C97/`):

- **What a main road is for.** It joins two places the city needs joined: the quay and the market, the market and the
  great building, each gate and the market, a works and the roads, and the city's own shape (the bone city's spine and
  cross). A road joined to another only because it was the nearest is not why a main road is laid.
- **Where main roads meet.** Only at a place: the market, a square, a well, a shrine, a gate's yard, the great building's
  yard (a gate's yard is laid inside a gate where a road leaves the wall, roads meeting there or not). Every meeting of main roads is a named place with its use, from the city's guide (its `plan.md` says which).
- **How they meet.** A meeting under about 60 degrees is a square or a market sized to the roads, out to where the two
  roads' edges part, never a wedge of road; where two roads leave the market that close, a square at its mouth.
- **Minor streets and lanes** branch off the main roads as they do now (C84's joins).
- **Not a grid, and not greedy.** The places come from what the roads join. A works road, a join between two pieces of
  main road, the road to the great building and the road out run to a place (the market, or a place already laid) or
  on from the dead end of another works road, or meet a main road near square, away from its ends and from the other
  places; never to a road's nearest point only because it is nearest (the user, seeing C97's pictures: "fix the
  cause"). So no two main roads fork under about 60 degrees and no place need be over 30 m round.

## A city's five (C120)

The user (2026-12-05, `docs/work/RULINGS.md`, "Towns by the five ingredients"): every city is designed by how a player
reads, remembers and finds the way round it, by five ingredients (`docs/design/research_notes/town-design-five-ingredients.md`):

- **Paths**, in order: the main street first, then the other major roads, the minor streets, the lanes and stairs, each
  rank plain at a glance;
- **Edges**: the lines that end one area and start another (a bank or wall, the shore, a change of level), inside the
  city too;
- **Districts**, and what sets each apart: a player dropped anywhere knows which quarter this is;
- **Nodes**: where paths meet and the player chooses (the market, the squares, the gates' yards);
- **Landmarks**: what stands out and orients, the great building first.

Each city's `plan.md` names its five in a section of that name ("The five"), each line pointing to the task or ruling
that lays it and its gaps written as gaps, never invented. **A city missing one is not done.** The proof is the
player's, not the plan's: eye-height stills from street spots show which district this is, a landmark to steer by and
which way the main street lies (C121). Chalk's is the first filled; the other cities' lines say "not yet".

## How to add a new city

1. **Copy `_template/`** to a folder named by the new city's short id (one lowercase word), and give it its name in
   words at the top of its `README.md`.
2. **Fill each file**, top to bottom, in this order: `region.md` (the ground first: a city comes from its island),
   `materials.md`, `architecture.md`, `plan.md` (its five whole: "A city's five" above), `furniture.md`, `people.md`,
   `days.md`, `goods.md`, `voice.md` and `voice.json`, `open-questions.md`, and last its `README.md`. Make it unlike the nine: its own ground, shape,
   trade, furniture and voice, and one thing done only there. Add its line to the table above.
3. **Have the owner read it.** The compendium is the owner's word once agreed.
4. **Then the code follows it:**
   - a theme in `CityThemes.cs` (`T("id", "the name in words", "home biome", CityLayout.X, "biome weights",
     "landform weights")`) with the ground it fits, its own materials from its home biome's entries, its plan, house,
     roof, colour, mark, silhouette, `onlyHere`, `majors`, `zoning`, quarter words and building types by name and size;
   - a layout rule: a `CityLayout` and its laying in `CityLayouts.cs` (the major roads' shape, the minor streets, the
     lanes, the zoning's twist);
   - its building types and furniture as building kit recipes, a `City/<Name>Kit.cs` whose `KitCity` carries the
     same name in words and the folder's id (`unity/docs/building-kit.md`);
   - its looks in `City/CityLooks.cs`, each from one entry of its biome in `Natures.cs` or `Biomes.cs`;
   - its voice: `voice.json` is what the talk reads (D50, `unity/Assets/Boat/Scripts/Talk/`): its `talk` block holds
     the frames each kind of line is made from (where I live, the way, the weather, an ask aloud, taken, refused,
     paid, what they heard), what its people call each place, the token an asker holds out, its trades by the goals
     module's jobs and the words its lines must never hold; every line at most two short sentences. Its `days` block
     (K31) holds what its people care about, each job's trades with where each works (`trade@a building's name|a place`),
     and the reasons they give for each part of their day; its hours go in `Talk/CityDays.cs`, as its `days.md` says. Its
     `murmur` block (K32) holds the numbers of the wordless murmur its people speak in (`Talk/Murmur.cs`), as its
     `voice.md` says; no two cities alike (`TalkTests`). Run
     `node tools/work/voices.mjs` to write the talk's `CityVoices.cs` from it.
5. **The checks that hold it:** `node tools/work/cities.mjs` (and its test, `node --test tools/work/cities.test.mjs`)
   fails if a theme in the code has no folder, a folder lacks a file (`days.md` too), or `voice.json` does not parse or
   lacks a key (its `murmur`, `talk` and `days` blocks whole); `node tools/work/voices.mjs --check` if the talk's voices are not the compendium's; the
   core's `TalkTests` if a line of any kind is over two sentences, names a button or a key, or says a `never` word, and
   `PeopleTests` the same of every reason;
   in the core, `CityThemesTests` (`FiveCitiesFiveThemesOnSeedsOneToTwenty`, `TownsTakeAfterTheirCityByTheFadingRule`,
   `EveryCitysMaterialsAreItsOwnBiomes`), `CityPlanTests` (long: `EveryCityKeepsItsLandingTheSiteRulesAndAQuay`,
   `EveryPlotFrontsAStreetAndIsAShortWalkFromAMajorRoadAndTheMarket`,
   `WhatNeedsTheWaterTouchesItAndWhatStinksLiesDownwindOfTheRich`, `TheSameSeedLaysTheSamePlan`) and
   `CityBuildingsTests` (`NineCitiesEachWithFiveToTenBuildingTypesAndSixOrMorePiecesOfFurniture` counts the cities:
   raise it to ten; `EveryRecipeUsesOnlyKitPartsAndItsOwnCitysLooks`, `EveryBuildingHasADoorOnTheStreetSide`,
   `AWholeCityIsReckonedForEveryCity`). Look at it with `dotnet run --project core/Islands -c Release -- themes 1 20`,
   `city <seed> <theme id>` and `buildings <kit id>`, and paste the new city's picture into its `plan.md`.

When a city changes in the code, its folder changes in the same commit.

## Where the facts come from

- The themes, their ground and their building types: `unity/Assets/Boat/Scripts/IslandMaker/CityThemes.cs`.
- The plans: `CityLayouts.cs`, `CityPlan.cs`; regions: `CityRegions.cs`; names: `CityNames.cs`.
- The buildings, furniture, looks and signs: `unity/Assets/Boat/Scripts/IslandMaker/City/` (`unity/docs/building-kit.md`).
- The field guide's data: `Natures.cs` and `Biomes.cs`.
- The pictures from above and the regions tables: `docs/design/studies/cities-C30/`.
- Why: D26, D28, D29, D30, D33, D34, D37 in `docs/design/adr/`, and the owner's rulings of 2026-11-25 and 26 in
  `docs/work/RULINGS.md` (on the old U1 line (now in `develop`)).
