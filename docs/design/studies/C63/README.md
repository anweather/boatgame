# C63: rooms furnished, a room unlike the next

The owner, 2026-11-28: "We also need interior furniture. Variety in interior layout and choice furniture". Since C59 every
walled bone building has an empty room. Now each is furnished by the people who live or work there, and two houses of
one kind do not look the same inside. This task is the core's half, built without Unity. Unity has still to draw it.

Made by `dotnet run --project core/Islands -c Release -- rooms all docs/design/studies/C63` (about 40 s), drawn by the
core's own drawer (`KitRaster`, as the `kind` tool draws a kind's pictures; `kit.mjs` needs the Editor).

## What the player would see

Through a rib house's door: a hearth of shingle and a vertebra pot under the arches, the beds low against the kelp where
the roof comes down, a shoulder-blade table with stools by it, chests and a shelf by the walls, split fish hanging by the
door, and the household's craft (a net on its rib frame, a basket heap, a band loom, a quern) by the door if they work
there, else by the fire. A poor household has rolled rye mats and no table. A well-off one has a box bed, more chests, a
shelf and two lamps. The next house down the lane is set out another way and has other forms of the pieces. The inn has
long tables with benches, casks and beds for travellers. A trade's room holds its bench and its stock.

## The pieces, each in three forms

Every piece is made of the guide's own stuff: rib, vertebra, baleen, kelp, beach rye, grey shingle, bone sand, soot, the
split fish, and the kit's shared rope. **The brief named hide and driftwood, but the guide says the city has no wood
("There is not a board in the city") and names no hide, so neither is used.** The three forms go from plain (a) to fine
(c). A red post is 1.8 m. `pieces.md` names each form and gives its triangles.

- Home (rows 1 to 11: hearth, bed, bed for two, the children's sleeping platform, rolled sleeping mats, table, stool,
  chest, shelf, hanging store, lamp): ![home](bone-pieces-home.png)
- Home crafts (rows 1 to 7: net frame, basket heap, band loom, treenail block, cord twister, quern, carving block; one
  for each of K35's crafts): ![crafts](bone-pieces-home-craft.png)
- Trades (rows 1 to 12: the carver's bench and bone heap, the oil seller's jars, the baleen maker's comb bench and plate
  rack, the workshop's tool rack and work block, the inn's long table, bench and cask, the screen-house's splitting horse
  and plate stack): ![trades](bone-pieces-trade.png)

## Four furnished rooms of each kind

In each sheet the top row is from above with the kelp, the roof and everything over 1.3 m taken off, and the bottom row
is from just inside the door. A red square marks the floor spot a person walks to in order to use a piece. A blue one
marks where they then sit, lie or kneel. The four rooms use four households and the layouts in turn, every second one
the other hand. `rooms.md` lists each room's layout, household, pieces, anything left out and the triangles it adds.

| Kind | Sheet |
|---|---|
| rib house, low end-on | ![](bone-rooms-rib-house-low.png) |
| rib house, loft | ![](bone-rooms-rib-house-loft.png) |
| rib house, side-on | ![](bone-rooms-rib-house-side-on.png) |
| rib house, double | ![](bone-rooms-rib-house-double.png) |
| kelp hut | ![](bone-rooms-kelp-hut.png) |
| kelp hut, the pair | ![](bone-rooms-kelp-hut-pair.png) |
| workshop | ![](bone-rooms-workshop.png) |
| bone carver's workroom | ![](bone-rooms-bone-carver.png) |
| oil seller | ![](bone-rooms-oil-seller.png) |
| baleen maker | ![](bone-rooms-baleen-maker.png) |
| baleen screen-house | ![](bone-rooms-screen-house.png) |
| inn | ![](bone-rooms-inn.png) |

The open kinds (the rib hall, the market, the try-works, the fishmonger) and the shut ones are not furnished: they have
no walled room. Their pieces are already their recipes'.

## How it is laid (the core: `IslandMaker/City/KitRoomPlan.cs`, `BoneRooms.cs`, `BoneFurniture.cs`)

- **The floor and its headroom.** A grid of 10 cm cells covers the recipe's floor (its shingle floor within 1.1 m of a
  walled room). For each cell it records how high a thing may stand before it meets the drawn building (the kelp comes
  down to the ground at the sides, the loft's slats lie overhead). A piece stands only where its whole height fits. A
  hearth also needs 1 m clear, because it burns under kelp.
- **Kept clear.** Nothing stands in a threshold, or in the door's keep: the door's width, from the doorway's face 1.1 m
  in (C62's leaf swings 0.9 m, plus 0.2 m to spare).
- **Walking room.** A floor cell can be walked on if it lies in a room or threshold and is 0.24 m clear of every piece.
  A piece is laid only if (1) every place a person uses a piece from, its own and every earlier one, still has a
  walkable cell reached from the door within 0.25 m of it, (2) no walkable floor is cut off from the door, and (3) at
  least 40% of the bare room's walking floor is still reached. It goes in the spot nearest its layout's zone that keeps
  all of that (any of four turns; a stored or slept-on piece gets its back to the wall where it can). Otherwise it is
  tried in every zone if it is a must, then given up and listed.
- **Layouts.** Each kind has its own list of where things go: four for the rib house ("hearth in the middle", "hearth at
  the back", "beds across the back", "a sleeping side") and three for every other walled kind. Each is laid either hand.
  The seed picks the layout and the hand.
- **What the household wants** (`BoneRooms.HomeWants`):
  - **Sleeping.** A couple shares a bed for two, any other grown person gets a bed, two or more children a platform and
    one child a bed. A poor household sleeps on rolled rye mats, one pair for every two people. Where no bed fits,
    rolled mats are laid instead.
  - **The hearth.** Always laid, but a kelp hut lays its sleeping mats first: its room is about a metre across.
  - **By how well off.** "How well off" is the plot's `standing` (low, middle, high), and a kelp hut is poor. It sets
    the table (two people or more, or well off), stools (none, two, three), chests (0, 1, 2; one more for three people or
    more), a shelf (well off, or middling with three or more) and lamps (0, 1, 2).
  - **The hanging store.** One, and a second for three people or more.
  - **The home craft.** The thing for the household's craft (from the first grown member's job, `Townsfolk.HomeCraftOf`)
    goes by the door if anyone works at their door (`Person.atDoor`), else by the hearth.
  - **Forms.** The poor take a or b, the middling any form, the well off b or c, by the seed.
- **A trade** (`BoneRooms.TradeWants`) takes its bench and things, their number from the seed: two to four oil jars,
  two or three inn tables each with two benches, two to four casks and one to three beds.
- **The recipe's own placed pieces.** Some recipes already set pieces indoors (the inn's benches, beds and table, the
  screen-house's, the carver's, the oil seller's table). They are left for the furnishing to lay in their place
  (`KitRecipe.placedInside`, `KitFurnished.dropped`), except the inn's try-pot hearth under its smoke stack.
- **The places at a piece** (`KitUse`, for the people's rules later). Each piece has one or more: where a person is (on
  the bed, on the stool, kneeling at the hearth, standing at the bench), facing which way, in which pose (stand, sit,
  kneel, lie), and the floor point they walk to it from.

## Twenty rib houses of Mawas (bone, seed 13)

These are the twenty rib houses nearest the market, each as the city lays it: its form and hand from the plan, its seed
from its place by `CityBlocks.Recipe`'s rule, and its household from the townsfolk who live there. **Of the 190 pairs,
none is the same room.** The full table is in `mawas.md`. In brief:

| # | house | household | layout | pieces (a, b, c the form) |
|---|---|---|---|---|
| 1 | low end-on | 1, middling, quern | a sleeping side | bed a, chest b, hanging store c, hearth c, lamp c, stool c; the quern left out (no room left by the door or the hearth) |
| 2 | loft | 2, middling, quern | a sleeping side | bed for two c, chest c, hanging store a, hearth c, lamp a, quern a, 2 stools, table a |
| 7 | loft | 3 (1 child), middling, basket | beds across the back, other hand | basket heap b, bed a, bed for two a, 2 chests, 2 hanging stores, hearth a, shelf a, 2 stools, table a |
| 13 | loft | 3 grown (1 old), middling, net | beds across the back | bed c, bed for two a, 2 chests b, 2 hanging stores, hearth c, net frame a, shelf c, 2 stools, table b |
| 19 | loft, mirrored | 2 (1 child), middling, band loom | beds across the back, other hand | band loom a, bed b, bed c, chest c, hanging store b, hearth b, lamp c, 2 stools, table c |

The twenty nearest the market are all of middle standing: Mawas has 60 high and 162 middle rib houses and 74 kelp huts
(low), and 45 children among its 454 people. So most houses show a single person or a couple, and a children's
platform is rare.

## Triangles, and a proposed budget

A furnished room adds these, sampled over the four households and six seeds of every form (`rooms.md`):

| kind | triangles added: least, mean, most |
|---|---|
| rib house | 1,120, 2,241, 5,110 |
| kelp hut | 168, 829, 1,538 |
| workshop | 628, 1,057, 1,786 |
| bone carver | 1,662, 2,336, 3,390 |
| baleen maker | 1,262, 1,959, 2,688 |
| baleen screen-house | 1,258, 2,075, 2,726 |
| oil seller | 2,368, 4,144, 6,590 |
| inn | 4,216, 6,187, 10,312 |

**Mawas with every room drawn:** 322 rooms (222 rib houses, 74 kelp huts, 21 workshops, the inn and four shops) add
**676,224 triangles**: about 2,100 a room and 591,226 of them in the rib houses. That would take the city from about
**4.90 M to 5.58 M** (+14%). The table is in `mawas.md`.

The proposed budget, for the owner:

- **A piece** at most 1,300 triangles (the dearest now is the oil jars' 1,256). A furnished home at most 4,000 (now
  5,110 at the most, a well-off loft: its lamps and shelf would be the first to go plain). The inn at most 8,000.
- **Drawn only near.** A room's furnishing is drawn only while its building is within 24 m of the eye, the distance at
  which one sees through a door. In Mawas's densest lanes that is about 20 to 30 rooms at once, so **at most 80,000
  furnishing triangles in view**, against the 676,000 if every room were drawn. Past 24 m nothing indoors is drawn, as
  the floors already are (C59's `within`, near only).
- **Plain bones** for the furnishings drawn past 10 m (`KitMesh.plainBones`): a rib or vertebra as its box.

## Tests (`core/Tests.Islandmaker/KitFurnishTests.cs`, in the island maker's project)

- `EveryIndoorPieceHasThreeFormsOfTheCitysOwnStuffThatDifferInShape`: three forms of each piece, of the city's looks
  only, within their footprint, under 1.9 m, no two alike in shape.
- `EveryHomeCraftAndEveryFurnishedKindHasItsThings`: a piece for each of K35's home crafts; every walled kind furnished;
  three layouts or more each.
- `AFurnishedRoomKeepsAWayFromTheDoorToEveryPieceAPersonUsesAndItsDoorsSwingClear` (the walking room): 84 rooms across
  every walled kind and form. Each is read back from its final state (`KitRoomPlan.Faults`): every place at a piece is
  reached from the door, nothing is in a doorway or its keep, nothing overlaps, and nothing pokes into the building.
- `AHomeHasItsHearthAndSomewhereForEachOfItsPeopleToSleep`: a hearth in every rib house and sleeping places for
  everyone; a kelp hut has somewhere to sleep.
- `NoTwoOfTwentyRibHousesAreAlike` (the variety), and `NoTwoOfTwentyRoomsOfAKindAreAlike` for every kind (long).
- `TheSameHouseholdInTheSameHouseIsTheSameRoomAndAnotherSeedAnother`: the same room from the same seed, solid for solid.
- `TheWalkInRuleStillHoldsOfEveryKindFurnished`: C59's own checks (`KitRoomTests`) run again, and no furnishing stands
  in a threshold.

## What the Unity half must do

1. Fill a `KitHousehold` for each household of a walled home from the city's people (`HouseholdOf` in
   `core/Islands/RoomsTool.cs` shows how: people, children, old, the home craft, at the door, the plot's standing, seed
   `KitHousehold.SeedOf(recipe seed, flat)`), and call `BoneRooms.Furnish(recipe, household)` on the city's worker when
   the city is laid. A trade's room needs only the plot's standing and the seed.
2. Draw each room with `KitFurnished.AddRoom` (the recipe without the pieces it dropped) and the furnishing's `solids`
   into the near tiles only, within the budget above (24 m), in the kit's looks; plain bones past 10 m.
3. No colliders for the pieces: the shell already holds a walker in the rooms, and the pieces stand where the floor is
   not walked or within reach of it. Decide whether a bed or table should stop a walker (the owner's question below).
4. Hand each room's `uses` to the people (`TownGround.indoors` beside the rooms) for when people go indoors.
5. A home of several households (K35's many-household homes): today a building is furnished for one household. Lay the
   others on its upper storeys when the guide draws them.
6. Picture it in the Editor: `kit.mjs` with the furnishing, and `city.mjs --walk-in`, to confirm the walk in still
   reaches every room's middle with the pieces drawn.

## What was found on the way

- **The kelp hut is too small to live in.** Its room is 0.8 to 1 m across under the heap, so a hut holds a household's
  rolled mats and either a small hearth or its craft, rarely both. The smallest single hut of three people (seed 13 in
  the sheet) has room for one pair of mats only. This is for the owner (below).
- **The recipes' own placed pieces stood in their rooms unseen by the walk-in test.** The inn's benches and beds, the
  screen-house's table and the carver's chest are in `KitRecipe.inside`, which `KitRoomTests` does not read. They are
  now the furnishing's to lay.
- **The core's drawer lost every triangle with a corner behind the eye.** From inside a house the roof's facets
  vanished and the sky showed through. `KitRaster` now clips a triangle at the near plane, which helps every kind's
  inside pictures.
- **Mawas's houses near the market are all of middle standing.** The wealth shows in the city's high houses
  further out (60 of the 222).
- **The band loom reads thin.** From the door it is a rope warp on a stick; a second look is due when it is drawn up
  close in Unity.

## Questions for the owner

1. The guide has no wood and no hide, and the brief named both. Should the bone city's furniture keep to bone, baleen,
   kelp, rye and shingle, or does it trade for driftwood and hides (a line for `materials.md`)?
2. The kelp hut's room is about a metre across: should a hut household cook at the street's fire (the people's days
   already have one at dusk), or should the hut grow to 5 x 7 m so a hearth and two sleeping places fit?
3. Should beds, tables and benches stop a walker (colliders), or stay walk-through as the street furniture is?
4. The proposed budget: furnishings drawn within 24 m only, at most 80,000 triangles in view. Is that the right reach?

## Checks run (cloud, .NET 8, no Unity)

- `node tools/check/picked.mjs d4634c04 --run`: every test project (the module map changed with the three new files,
  so the whole set): 21 of 21 passed, no failures; the tools' tests 269 passed, 0 failed, 20 skipped; 4 min 10 s on 4 cores.
- The long `KitFurnishTests.NoTwoOfTwentyRoomsOfAKindAreAlike` (20 rooms of every walled kind): passed, 19 s.
- `node tools/work/lint.mjs`: no errors.
