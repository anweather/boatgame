# C52: a city has an edge: a wall round its landward side

The owner: "Maybe we need some city walls. Something looks a little off with the way the city's just sort of there ...
maybe certain cities need walls around them that might give it a little bit more like hey, there's a boundary here.
Obviously we don't want walls at the waterfront, so it's sort of like walls that can go around the land part of the
city, if there's a land part that's kind of carved off."

Measured with the island tool (`core/Islands/WallTool.cs`; by default the 24 cities below, about two minutes):

```sh
dotnet run --project core/Islands -c Release -- walls [seed:which ...] [--before] [--png <folder> <tag>] [--parts] [--kinds]
```

Before is this branch with every theme's edge taken away (`--before`), which lays the plan of `task/C50-open-space`
but for the chalk city's old `plan.bank` (a circle at 0.97 of the radius, over the sea as well, drawn only where it
stood on land and used only for the gate signs).

## What the plan does now

`unity/Assets/Boat/Scripts/IslandMaker/CityWall.cs` (`CityWalls.Lay`), the last thing `CityLayouts.Lay` lays before
the furniture:

1. **The built ground.** Every plot, open plot, play green and square, with the wall's room round it (4 m and the
   wall's half thickness), and every street among the houses (within 14 m of a plot) or of the city's own (not an
   island path; a major road only within the city's radius of 300 m), with its half width and 1.5 m. A stretch of street
   outside that is taken in (a **stub**) unless it has an end more than 30 m from the built ground: then it is a road
   that **leaves**.
2. **The line round it.** On a 2 m grid the built ground is closed by 30 m (gaps up to 60 m between houses filled), its
   holes filled, and its outline smoothed; each part a seventh or more the size of the largest has its own line.
3. **Following the ground.** Each 2 m point looks out 20 m: to a cliff, the line stands at its edge or foot; to a
   ridge (a rise of 1 m that falls again), on its crest; smoothed along the line. Then any point nearer than the room
   to a plot or street is pushed out up to 4 m.
4. **Only on the land side.** A point stands only where nothing within 10 m lies under the sea's reach line (C41), in a
   lake or in a stream, and no water lies within 60 m outward (looking straight out and 30 degrees either side); a
   stretch of 60 m or more of such points is a **run**. So nothing stands along the waterfront, the quay, the yard or
   a beach: the line goes from shore to shore round the land side.
5. **Gates.** Wherever a street crosses a run, a gate as wide along the wall as the road needs (crossings near one
   another one gate), a pier either side; a pier at each run's end. A major road's gate carries the city's name sign.
6. **Who has none** (`CityWall.none`): a theme whose kind is open, the hulks (they float), a town (its radius under
   three quarters of a city's), a city of under 60 homes, and a city with under 200 m of landward side (its built
   ground meets the water all round, or nearly: seed 9's Woval, seed 4's Ran, seed 39's Zenowal 120 m, seed 8's Zer 97 m).
7. **Furniture** stands 1.5 m beyond the wall's outer face (`CityClear.AtTheWall`); the bone city's jaw gate leaves the
   market's way in for the wall's gates when it has any (`CityWalls.GatesAtTheWall`, read by play's `CityFurniture`).

Its data for a scene (`CityPlan.wall`): `style` (kind, height, thickness, the ditch's width and depth, the gate's
height, the pier's width, a post every so many metres), `runs` (each a line of points 2 m apart, the ground's height
at each, `closed` where it goes all round, and what it followed), `bounds` (the whole line, its seaward part
included, for `Inside`), `gates` (`at`, `along`, `outward`, `width`, the ground at it, its streets) and `piers`.

## The 24 cities

The twelve bone cities of seeds 1 to 42 and the twelve chalk cities of seeds 1 to 17. Plots within its room: nearer
than the room less 0.5 m (bone 4.0 m, chalk 5.5 m from the line). Outside: by the wall's whole line (`Inside`).

| city | kind | homes | wall m | runs | gates | gates' widths along the wall (the roads through) | m of wall within 10 m of the water (sea level, the sea's reach) | plots crossed | plots within its room | nearest plot m | street crossings not at a gate | plots and greens outside | stubs taken in | 2 m points moved to a ridge, a cliff | plan ms before | after | the wall's own ms | none because |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 3 bone Perinen | rib wall | 291 | 1496 | 3 | 0 | - | 0, 0 | 0 | 0 | 4.5 | 0 | 0 | 9 | 0, 116 | 27148 | 25539 | 369 | - |
| 9 bone Woval | rib wall | 192 | 0 | 0 | 0 | - | 0 | 0 | 0 | - | 0 | 0 | 0 | - | 2261 | 2500 | 141 | no landward side: its built ground meets the water all round |
| 13 bone Mawas | rib wall | 296 | 1823 | 1 | 2 | 2.6 m (lane), 2.6 m (lane) | 0, 0 | 0 | 0 | 4.4 | 0 | 0 | 3 | 20, 10 | 2724 | 2975 | 241 | - |
| 15 bone Nelo | rib wall | 139 | 1502 | 1 | 1 | 2.8 m (lane) | 0, 0 | 0 | 0 | 4.4 | 0 | 0 | 1 | 7, 0 | 2848 | 3381 | 265 | - |
| 18 bone Tal | rib wall | 146 | 1459 | 2 | 2 | 2.4 m (lane), 10.2 m (lane+lane) | 0, 0 | 0 | 0 | 4.4 | 0 | 0 | 2 | 6, 20 | 12039 | 11301 | 278 | - |
| 22 bone Mawas | rib wall | 174 | 656 | 1 | 0 | - | 0, 0 | 0 | 0 | 4.4 | 0 | 0 | 1 | 0, 0 | 2584 | 2620 | 164 | - |
| 26 bone Zel | rib wall | 162 | 1338 | 2 | 2 | 2.4 m (lane), 2.5 m (lane) | 0, 0 | 0 | 0 | 4.4 | 0 | 0 | 2 | 0, 0 | 1102 | 1253 | 196 | - |
| 30 bone Zehor | rib wall | 86 | 660 | 2 | 1 | 1.4 m (lane) | 0, 0 | 0 | 0 | 4.5 | 0 | 0 | 0 | 18, 138 | 8792 | 8542 | 162 | - |
| 38 bone Woho | rib wall | 246 | 497 | 2 | 2 | 2.5 m (lane), 2.5 m (lane) | 0, 0 | 0 | 0 | 4.4 | 0 | 0 | 0 | 0, 0 | 10942 | 9600 | 162 | - |
| 39 bone Zenowal | rib wall | 232 | 0 | 0 | 0 | - | 0 | 0 | 0 | - | 0 | 0 | 0 | - | 9353 | 8256 | 102 | too little landward side: 120 m |
| 40 bone Ketapak | rib wall | 244 | 1358 | 2 | 1 | 2.5 m (lane) | 0, 0 | 0 | 0 | 4.4 | 0 | 0 | 4 | 0, 24 | 4092 | 4030 | 226 | - |
| 42 bone Hari | rib wall | 150 | 744 | 1 | 2 | 2.5 m (lane), 2.5 m (lane) | 0, 0 | 0 | 0 | 4.4 | 0 | 0 | 0 | 0, 0 | 1296 | 1412 | 137 | - |
| 1 chalk Rik | bank and ditch | 224 | 2346 | 1 | 4 | 12.3 m (major), 2.5 m (lane), 2.4 m (lane), 2.4 m (lane) | 0, 0 | 0 | 0 | 5.9 | 0 | 0 | 2 | 1, 101 | 2647 | 3094 | 341 | - |
| 2 chalk Wolo | bank and ditch | 131 | 1456 | 2 | 2 | 2.6 m (lane), 2.4 m (lane) | 0, 0 | 0 | 0 | 5.9 | 0 | 0 | 0 | 0, 0 | 2069 | 2519 | 330 | - |
| 4 chalk Ran | bank and ditch | 126 | 0 | 0 | 0 | - | 0 | 0 | 0 | - | 0 | 0 | 0 | - | 2450 | 2480 | 71 | no landward side: its built ground meets the water all round |
| 5 chalk Sagorith | bank and ditch | 136 | 904 | 3 | 0 | - | 0, 0 | 0 | 0 | 5.9 | 0 | 0 | 4 | 10, 10 | 4067 | 4332 | 245 | - |
| 6 chalk Tonos | bank and ditch | 182 | 2040 | 1 | 1 | 2.5 m (lane) | 0, 0 | 0 | 0 | 5.9 | 0 | 0 | 2 | 0, 90 | 6809 | 7227 | 455 | - |
| 8 chalk Zer | bank and ditch | 187 | 0 | 0 | 0 | - | 0 | 0 | 0 | - | 0 | 0 | 0 | - | 3747 | 4140 | 110 | too little landward side: 97 m |
| 9 chalk Sus | bank and ditch | 221 | 892 | 1 | 0 | - | 0, 0 | 0 | 0 | 6.0 | 0 | 0 | 1 | 0, 0 | 2709 | 2881 | 167 | - |
| 10 chalk Malok | bank and ditch | 216 | 1282 | 1 | 2 | 2.8 m (lane), 2.4 m (lane) | 0, 0 | 0 | 0 | 5.9 | 0 | 0 | 1 | 0, 0 | 2067 | 2326 | 178 | - |
| 11 chalk Ken | bank and ditch | 110 | 1365 | 1 | 1 | 2.4 m (lane) | 0, 0 | 0 | 0 | 5.9 | 0 | 0 | 2 | 0, 164 | 2833 | 3144 | 223 | - |
| 14 chalk Sal | bank and ditch | 186 | 1944 | 1 | 2 | 2.5 m (lane), 2.5 m (lane) | 0, 0 | 0 | 0 | 5.9 | 0 | 0 | 1 | 27, 0 | 4860 | 4942 | 332 | - |
| 15 chalk Fapa | bank and ditch | 209 | 1818 | 3 | 2 | 2.6 m (lane), 2.4 m (lane) | 0, 0 | 0 | 0 | 6.0 | 0 | 0 | 1 | 9, 13 | 5043 | 5429 | 309 | - |
| 17 chalk Sus | bank and ditch | 230 | 1111 | 1 | 2 | 2.6 m (lane), 2.5 m (lane) | 0, 0 | 0 | 0 | 5.9 | 0 | 0 | 1 | 0, 0 | 3473 | 3759 | 192 | - |

Every wall: 0 m within 10 m of the water, 0 plots crossed, 0 within its room, 0 street crossings not at a gate, 0
plots or greens outside. Most gates are on island paths (2.4 to 2.8 m): the road out (C30's major road) ends among the
houses or within the radius in most of these cities, so it is inside, and the path that goes on from it is what leaves
through the gate (Rik's 12.3 m gate is its major road's). Four walled cities have no gate (Perinen, the second Mawas,
Sagorith and Sus of seed 9): their roads leave along the shore past the wall's ends.

**The plan's time:** 128.0 s for the 24 before, 127.7 s after (the run to run noise is larger than the wall); the
wall's own time is 71 to 455 ms a city, 225 ms on average (2 to 7% of a city's plan; Mawas 241 ms of 2,975).

## The ten kinds' edges, for the owner

The brief asks for ten kinds; the code has nine (`CityThemes.All`). The tenth row is the towns. Proposed, each from its
guide, for the owner to rule; only the bone and chalk cities' are laid.

| kind | its edge (proposed) | what stands | why, from its guide | laid |
|---|---|---|---|---|
| bone | a **wall**: the rib wall | three courses of vertebrae 1.2 m high, a rib stood every 2 m to 3.2 m bowed outward, baleen screens between to 2.4 m; great jaw gates (jaws tip to tip, 5.6 m high) between vertebra piers | a treeless people who build with the whale as the bones lie: a rib already bows like a ribcage, so the city that is the animal is walled by its ribs; its low houses hide from the cold wind (warmth 0.4) and the baleen breaks it; the jaw gate is already its way in | yes |
| chalk | a **bank and ditch** | a turf bank 4 m across and 1.4 m high, a quickset hawthorn hedge on top to 2.4 m, a ditch 3 m wide and 1.2 m deep outside; flint and chalk gate piers 1.2 m wide with oak field gates stood open | its guide's own "a bank round it with gates" (`chalk.plan`); the hawthorn is the bank's quickset (`materials.md`); it keeps the downs' sheep out of the kitchen gardens and apple garths | yes |
| cone (the terraced cone) | a **row of standing stones** | lava cairns every 8 m along the foot of the lowest terrace | every row of houses is already its own retaining wall, so no wall is needed; the cairns mark where the fire-keepers' ground ends and the ash fields begin | no |
| grid (the white grid) | a **bank**: the outer dike | the outermost dike raised 1 m over the rest, salt crust, all round the land side; the dike gatehouse (a low arch over a great dike's crossing, its `furniture.md`) where a road goes out | its dikes are already its streets and walls; the outer one keeps the glass dunes' sand out of the pans | no |
| giant | **open** | nothing | nothing may be cut, dug or driven into the giant, and a wall would tear at the giant's hour; the back's flanks are its edge | no |
| stilt | **open** | nothing | it stands over the water and grows ring by ring; its land side is the mangrove mud, and the forest is its edge | no |
| caps (the town in the caps) | a **row of standing stones** | tuff marker stones every 10 m, each with a bowl of glow moss | they move in rather than build, and the flesh walls burn; the lit stones show the way home out of the dark wood and where the town ends | no |
| cliff (the cliff city of the birds) | a lesser **wall**: a head dyke | a dry-stone dyke 1.2 m high along the cliff top above the galleries | the cliff is its wall below; on top a dyke keeps sheep and children from the edge and the birds' ground apart | no |
| hulks | **open** | nothing | it floats; it has no land side | no |
| the towns | **none** | nothing | a town is 220 m across and a few dozen homes; the edge is a great city's (`TownShare`) | - |

## The bone wall and its gate

`unity/Assets/Boat/Scripts/IslandMaker/City/BoneWall.cs`, in the form of the other bone recipes (`walls --parts`; the
core's kind picture tool is on `integrate/core-waiting-2026-11-29`, not on this branch, so this table stands in for its
picture). A stretch is laid along a run every 6 m (`Stretch`) at its foot's height; a gate is made at its road's
width (`BoneWall.GateFrontage`).

| part | laid at (m, along x deep) | stands (m, w x d, high) | parts | solids by look | what it is |
|---|---|---|---|---|---|
| rib wall | 6.0 x 1.0 | 6.00 x 1.01, 3.22 | 6 Beam, 3 Footing, 4 Screen | 21 bone.baleen, 6 bone.rib, 3 bone.vertebra | three courses of vertebrae, a rib stood in them every two metres bowed outward, baleen screens between the ribs |
| great jaw gate, a 4 m road | 7.2 x 1.0 | 7.20 x 1.00, 5.77 | 1 Arch, 20 Footing | 8 bone.rib, 20 bone.vertebra | whale jaws stood tip to tip as arches between two vertebra piers, a bay to every six metres of road |
| great jaw gate, a 8 m road | 12.2 x 1.0 | 12.20 x 1.00, 5.77 | 2 Arch, 30 Footing | 16 bone.rib, 30 bone.vertebra | whale jaws stood tip to tip as arches between two vertebra piers, a bay to every six metres of road |
| great jaw gate, a 12 m road | 16.2 x 1.0 | 16.20 x 1.00, 5.78 | 2 Arch, 30 Footing | 16 bone.rib, 30 bone.vertebra | whale jaws stood tip to tip as arches between two vertebra piers, a bay to every six metres of road |

The jaws are drawn in the kit's rib look: the kit has no jaw look of its own. A gate's bays: one up to 6 m of road,
two for 8 and 12 m roads (with a 1 m vertebra pier between), three over 12 m; nothing stands across a bay's middle
under 3 m (the jaw's crown is 5.6 m up).

## Pictures

From above, 1 m a pixel, as `shore` draws it, the houses grey, the open plots orange, the play greens magenta, the
market ringed white; the bone wall white edged in black, the chalk bank green with its ditch dark blue outside; the
gates yellow, the piers red.

- The bone city of seed 13, Mawas: [before](bone-seed13-before.png), [after](bone-seed13-after.png): one run of 1,823 m
  from the western spit round the inland side to the eastern beach; two gates on the paths south-east.
- The bone city of seed 15, Nelo: [before](bone-seed15-before.png), [after](bone-seed15-after.png): the houses at the
  end of its road out taken in by a tongue of wall along the road.
- The bone city of seed 18, Tal: [before](bone-seed18-before.png), [after](bone-seed18-after.png).
- The bone city of seed 40, Ketapak: [before](bone-seed40-before.png), [after](bone-seed40-after.png).
- The chalk city of seed 1, Rik: [before](chalk-seed1-before.png), [after](chalk-seed1-after.png): its bank from the
  south-west shore round to the east; its major road's gate.
- The chalk city of seed 14, Sal: [before](chalk-seed14-before.png), [after](chalk-seed14-after.png).

## What moved, and why

Nothing the plan laid before moves: the wall is laid after every plot, street, square, yard and quay, and the plan's
long tests pass as they were (`CityPlanTests` 20, `CityOpenTests`, `CityMajorsTests` and `CityHouseFormsTests` 15,
`CityShoreTests`, `CityYardTests`, `CityBuildingsTests` and `CityThemesTests` 45, `PeopleCityTests` and `TalkCityTests` 7). What changed:

- **The gate signs:** the chalk city's were at the far end of each major road past 0.85 of the radius, on the old
  circle bank (Rik had 4 by the `city` tool's count before); now one over each gate of a major road (Rik 1), and the
  bone city has them too. No test kept their count.
- **The furniture** stands clear of the wall (`StreetFurnitureStands...` asserts it now); its counts of lamps and
  benches still pass their rhythm.
- **The bone city's jaw gate** at the market's way in is laid by play only where the city has no gate in a wall.
- **`plan.bank` is gone**, replaced by `plan.wall`; the `city` tool's picture draws `|` along the wall.

## Proof

`core/Tests.Islandmaker/CityWallTests.cs`:

- Quick: `EachKindHasItsEdgeAndOnlyTheBoneAndChalkCitiesAreLaid`,
  `TheBoneWallAndItsGateAreItsOwnBoneAndTheGateLeavesItsRoadOpen`, `ATownASmallCityAndAnOpenKindHaveNoWall`.
- Long, on six cities (Mawas, Nelo, Zel; Rik, Wolo, Malok) and two without: 
  `ACityWhoseBuiltGroundMeetsTheWaterAllRoundOrHasLittleLandwardSideHasNone` (Woval, Zer),
  `TheWallStandsOnlyOnTheLandwardSideTenMetresOrMoreOffTheWater`,
  `TheWallCrossesNoPlotLeavesItsRoomEitherSideAndLetsEveryStreetThroughAtAGate`,
  `TheOpenPlotsAndPlayGreensStayInsideAndTheBoneJawGateIsAtTheWall`.
  They test code this task adds, so they cannot compile on the old plan.
