# A castle town, land first (`Boat.CastleTown`, #1824)

A lord's castle over the ocean, his road down to the ships, and the walled town along it, laid from a recipe (`Resources/CastleRecipes/castle.json`). It has a planner of its own beside `../FreshCity/`, as the city of ships has: two walls, moats, a road that must climb and alleys under the houses are its form, and that planner knows none of them.

| Step | File | Gives |
|---|---|---|
| the recipe | `CastleRecipe` | every value with its default, what it is (`Held`) and its bounds |
| 1 the island | `CastleLand` | the pine island before anybody came: cliff, climb, bay, stream |
| 2 the plan | `CastlePlan` | walls, gates, streets, squares; `CastleLine` is a line on the ground |
| 3 the ground | `CastleGround` | streets, squares and ward levelled, moats and basin dug, the stream led |
| 4 the plots | `CastlePlots` | every building's place; a house over an alley's mouth has a passage |
| 5 the shapes | `CastleTown` | runs them all into one `CastleMason` (faces of a `CastleStuff`), and fills the plan's lists: people, lamps, smokes, bushes, what turns |
| the castle | `CastleHouse*`, `CastleWalls*`, `CastleGatehouse`, `CastleWard` | roof, towers, stair, rooms; both walls with hoardings and ivy; court, stables, range |
| the town | `CastleHomes*`, `CastleFront`, `CastleGoods` | houses, shops, rooms, a face with its doors and their steps (`Threshold`), what is sold |
| the rooms | `CastleHouseOpen`, `CastleRoomHall`, `Kitchen`, `Chapel`, `Arms`, `Maps`, `Books`, `Lord`, `Nursery` (each `CastleRoom...`), `CastleHouseFound` | which quarters one may enter (eight rooms, a store and a passage by each; the rest shut, with nothing behind); each room by itself; the two things to find |
| the town's rooms | `CastleRoomInn`, `CastleRoomSmithy`, `CastleRoomBakery`, `CastleRoomNoble` | the four one walks into, each laid by its house (`CastleHomes*`), its doors said by `Way` so that the test walks them |
| what a room is fitted with | `CastleFit`, `CastleFitWalls`, `CastleFitThings`, `CastleFitSmall`, `CastlePictures`, `CastleStitch` | panels, hangings, ceilings, windows with seats, fires, furniture, dishes and tools in the room's own frame; the woven pictures from letters |
| a room | `CastleRoom` | where it lies, from where one may look in (past that nothing in it is drawn), its panes and flames |
| the docks | `CastleDocks`, `CastleShips` | quay, jetties, basin, water gate, cogs |
| what lives | `CastleLife*`, `CastleFolk`, `CastleBeasts`, `CastleFields`, `CastleTrees`, `CastleThings` | people (told, not drawn: `Lived/` and the page draw them), beasts, crops and mill, trees, small things |
| the cliff | `CastleRock` | the land plan's broken cliffs laid on this island, by its own page of layers |
| walls afar and behind | `CastleMasonPanels`, `CastleBacks`, `CastleLimes` | a great wall in weathered panels for the far distance; what stands on the alleys' blank walls; the avenue's pollarded limes |
| the ways | `CastleErrands`, `CastleKept` | each person's way from their door to their place, over the floors `CastleWalk` reached; kept in `Resources/CastleFolk/ways.bytes` |
| what moves | `CastleBridges`, `CastlePosed` | the drawbridges' one state and its rule, its text for friends and the save; how a leaf, a chain, a windlass, a sail and an arrow stand at a moment |
| the sums | `CastleWalk`, `CastleWeight` | what is reached on foot; what it costs to draw |

- **Its frame:** x is east, z is north, y is up, metres; the cliff is west, the bay east. A `Vector2` is east and north.
- **May reference:** `Boat.World`, `Boat.FreshCity` (the recipe's text), `Boat.LandPlan` (the broken cliffs). No scene, no Unity component, any thread. **Shaders:** none. **Its faces:** none; `InWorld/` (`Boat.CastleInWorld`) puts it into the game with `-castle-town`, `Lived/` (`Boat.CastleLived`) lives in it.
- **See it:** `node tools/castle-town/make.mjs`; the rooms: `rooms.mjs` beside it. **Prove a change:** `core/Tests.Castletown`.
- **Gotcha:** what is laid through `CastleFit` is of that room (`CastleSeen.Room`; `Day` and `Night` only then); a wall's finish must leave its doors free (`gaps`), or the door is walled up and only a test says so.
- **Gotcha:** laying the town fills the plan's lists afresh, so one plan is laid by one worker at a time.
- **Gotcha:** after a change to who stands where or to a house, write the ways again (`dotnet core/Experiments/E1824/bin/Release/net8.0/e1824.dll folk unity/Assets/Resources/CastleFolk`), or a test says they are old.
- **Doc:** `docs/research/looks/the-castle-town/README.md`; the rooms: `rooms/README.md` beside it.
