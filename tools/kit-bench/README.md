# The kit bench: pictures of buildings and places without Unity

What the building kit makes, from its recipe by the game's own plain code, drawn by the kit's own shader on a software Vulkan
driver (Mesa's lavapipe), through the sky bench's host (`../sky-bench/host.c`). There is one bench: every place is drawn by it, each
thing it can do has one word, and a place's own lights, people and movement are said by the place (`PlaceList`), never by the bench.
What it can and cannot judge, held against Unity: `docs/research/kit-bench/README.md`. Set up the machine as
`tools/sky-bench/README.md` says (lavapipe, the Vulkan headers, dxc, spirv-cross, .NET 8).

## The commands

| Command | What it draws |
|---|---|
| `scenes.mjs <views.json> <folder> [--only name,name] [--size 960x540] [--fine 1] [--thin]` | a place's whole set of views, three at a time; the usual way |
| `film.mjs <views.json> <folder> [--only name,name] [--still frame]` | the list's `films`: a place that moves, as an animated GIF |
| `bench.mjs scene <place's key> <name> <folder> --eye x,up,z --at x,up,z [words]` | one picture from an eye in a place |
| `bench.mjs draw <city \| village:<key>> "<type>" <folder>` | one kind of building: four sides, a corner from 1.7 m, a sheet of its variations, a `.json` of the facts |
| `bench.mjs beside <ours.png> <kept picture> <out.png> [--part l,t,r,b] [--kept-part l,t,r,b]` | a kept picture, ours, and ours half laid over it |
| `dotnet run --project tools/kit-bench/Bodies -- <out.png> <pixels> <columns> "<kind> field=number ...\|from,high,metres" ...` | the animals' bodies alone, any pose from any side, in a second, no driver |
| `raft.mjs <views.json> <folder> [names] [--fine 1]` | the crew's raft on her sea |
| `levels.mjs <home \| bone \| city=kind,kind:form \| city=all \| bone=street> <folder> [--line] [--only "round house 0,..."]` | how alike a building's levels are whole, plain and block at their lines, half and twice as far: outline, each side's colour, a sheet a building (`levels.py`; `home-before`, `bone-before` as they were; `levels.py <now> --beside <before> <out.png> 2` lays all three side by side) |
| `kind_sheet.py <folder> <picture stem> <out.jpg> "<title>"` | one kind's pictures on one sheet for the user |
| `painted_sheet.py <views.json> <out folder> "<title>=<folder>" ... [--pair <view>-<light>]` | a view on one sheet, before beside after, a row a light; with `--pair` two folders' picture of one light at full size |
| `places_sheet.py <views.json> <folder of its pictures> <out.jpg>` | a list's pictures with their titles on one sheet: every place's |
| `town-maps.mjs`, `lashed-maps.mjs`, `giant-maps.mjs` | how a town works: its key map, its flow by the hour, every home's walks |

```sh
node tools/kit-bench/scenes.mjs docs/design/studies/city-from-ground/quarters/cap/town/views.json out/ --only market --fine 1
node tools/kit-bench/bench.mjs scene fjord-town street out/ --eye 375.6,1.7,739 --at 373.6,2.9,800 --fov 62 --sun 34,150
node tools/kit-bench/bench.mjs draw village:coastal-village house out/ --count 9
```

A place's or a kind's wrong name prints the names there are; `core/Islands`'s `places [key ...]` prints every place's counts.

## A scene, word by word

x and z are the ground's metres; `up` is from the ground, the water or a boardwalk, whichever is highest. In a list of views each word
is a key without its dashes (`"haze": "800,20"`, `"hovers": true`).

**What is drawn**

- `--storm -300[,600]` the home village so many seconds before a storm's first gust (over 0: after it began), its boats, sail, roofs and doors in
  that moment's state, and with `--hour` its people at their deeds (`HomeStorm`, #1153).
- `--weather shower,<seconds>|fog|dry` with `--hour`, the home village: its people living that weather (`VillageDay`), so many seconds since it rains in earnest
  (`shower,-12` the first drops), its mats, washing and lid as they then are. The sky, the drops and the wetness stay `--rain`, `--rained` and the light's.
- `--behind <picture.png>`: the sky bench's picture of the same eye, way and size, laid where nothing of the scene stands.
- A place with rock of its own (the peak) has it drawn by the game's `BrokenCliff.shader`, lit by the town's lamps, in the finenesses that eye would be shown; its eyes are then given in the place's own height.
- `BENCH_SHOWER=45` (and `BENCH_SHOWER_ENDS=60`) with `BENCH_CLOTHES=1`: so many seconds since the first drop, its people running, waiting or on their way back (`TownMoment`), its supper fire beaten down (#595). The drops and the wetness stay `--rain` and `--rained`. It prints a `COST` line. A ground that is slow to ask (the tundra) is painted coarser, and says so.
- `BENCH_CLOTHES=1` before the command: a place's people in their wardrobe's own clothes, as with `-city-clothes` (#578).
- `--rain now[,x,z]`, `--rained seconds,rain[,dry seconds[,sun,wind]]`, `--clock`, `--lamp-air`, `--wet-lamps`: rain falling and what it has wet
  (#1110, `docs/design/studies/towns-in-the-rain/`); `node tools/kit-bench/shower.mjs` films a shower coming on.
- `--reach 400` how far things are drawn at all, in metres; `--whole 75` how far they are drawn whole; `--plain 520` how far plain, their far shapes past
  that (`--whole 0` shows the plain shapes close by, `--whole 0 --plain 0` the far ones).
- `--shade-light` the shadows thrown by the light shapes the game lays for that eye (`ShadeCells`, #1647), the things themselves as ever.
  `BENCH_SHADE_SUN=x,y,z,<hours after 6>` throws only what the sun meets first (brief 602), at the angle worst for it. The bench's one shadow map has a far coarser bias than the game's near squares: give a view `bias` 0.35, or thin things lose a little shade there.
  `BENCH_SHADE_FIRE=whole|first` lights the place by its nearest gathering fire with its own shadows, thrown by all of the village or by what the fire meets first (brief 614).
- `BENCH_OCCLUSION=full|half` works out the shade in corners by URP's own sums, at the picture's size or at half of it as the game has it since brief 602; without it the bench's older stand-in.
- `--thin` the town as it is laid light for play (`TownLight`), its triangles in sight printed, each painting by itself, as a kept town is drawn; `BENCH_SHEET=1` draws it from its one sheet (up to a gigabyte a picture). `scenes.mjs` lays the town once for the whole list. Not with `--in` or `--time`.
- `--in "a building's name"` a room: eye, `--at` and figures in the building's own frame (x along its front, up from its floor, z
  back). Several joined by `+` stand side by side, cut open. `--cut 2.3`: nothing higher over each floor.
- `--hour dawn|noon|dusk` (7.3, 12 and 19 on the clock) or an hour such as 18.6: the place's own people then. In the home village they are its real
  ones as they live by the clock (`HomeVillageAlive`, `Meshes/FolkLaid.cs`), near the eye in their near bodies with
  `BENCH_PEOPLE=unity/Assets/Boat/People/Whole`; elsewhere stand-ins at the nearest of the place's three hours (`MadePlace.folk`).
  `BENCH_SONG=4,13.2,0` has them sing the old song (`FireSung`; from 18.6 on the clock): the lines the village has, the second of the
  song, and the days since their singers came, who are laid too with what they brought; its lines' seconds are printed by the meshes' program.
  `BENCH_STORM=300` puts the hour at so many seconds after the great storm struck home, its people in the lee of the hill (`HomeStormLife`); the village as it left it
  is the places `home-village-eye` and `home-village-after`, whose people come down at first light unless told otherwise.
  `--film frames,a second,from` draws the real ones moving, so many pictures from so many seconds after the hour
  (`docs/design/studies/149-villages-alive/film.mjs` joins them).
- `--beasts 1` with `--hour`: the home village's animals too (#99), with `sail`, `known`, `rain<hour>`, `wind<hour>`, `fish:u:v`, `hold`, `pet<hands>`, `hens:<file>` or `alone` joined by `+`; `lamp:x:up:z[:size]` a lit lamp in the air there, `boat:<file>` in place of the animals the last boat (`-last-boat`): old Neth's canoe with him in it, his wife on the shore and the white water on the reef, a moment written by `first-hour 0 boat-at <kind> <words of the moment> <seconds after> <file>`. The file is a moment of the first evening
  (`-first-evening`), written by `first-hour <world> hens-at <kind> <words of the moment> <seconds after> <file>`, which prints where everybody is.
- `--brought rack:156.8/4.04/93.1/180:3+hands:156.5/4.04/91.5/0:fish,fish` what a crew brought to a far town and a player's own two hands with a thing in each, at x/up/z/turn in the place's own height
  (`core/Islands/FarTowns/BroughtPictured.cs`; the dark bench takes the same words as a view's `brought`, the deep bench a file named by `BENCH_BROUGHT`).
- `BENCH_WALL=bare|<how many>|<kind:x/up[:way[:look]]+...>` the crew's wall (`-our-shelf`, `Meshes/WallScene.cs`) and what hangs there, put by the game's own rule: in the home village; in `home-village-after` its wreck, each thing where the storm laid it, and home's people saving some;
  in `new-village:door:<day>@<hour>` the mat at the camp or the new wall. `BENCH_WALL_HOUR=<the view's hour>` has the people do at that hour what the rules say, `BENCH_WALL_DAY=<n>` on another day, `BENCH_WALL_DAYS=<n>` that many days of feet on the ground before it (at the new home 1 or more:
  what was brought hangs already). `BENCH_LIES=<file>` is told where all of it is and who stands there when.
- `BENCH_COLD=1` lays a blanket over every sleeper of the home village (after 19:00 and before 6:00 its people go in to bed, as `HomeNights` has it).
- `--figure x,z[,up[,turn[,pose]]]`, as often as wanted, one more; the
  poses are `poses` in `bench.mjs` (a sitter's `up` is the deck's).
- `--time seconds` the place at that moment of its own clock, where it moves by itself; the eye rides what moves, unless `--hovers`.
- `--afar` what lies past the place's own sea (`MadePlace.afar`): the near isle's view of home.
- `--rock degrees` what floats, heeled so far.
- `scene new-village:<seed>:<days since the landing>[:<crew>] ...` the new village on its island (`core/Islands/NewVillageScene.cs`), 15 to 40 s
  a picture; an eye 14 m up or more is taken as looking from above. `new-village:door:14@20.2` is the Evening Door as the game holds it, with its rock, the ship and the game's own people at that day and hour (`3.4@11`: raised as at day 3.4). `new-village:landing:<seconds>@<hour>` is so many seconds after (less than nought: before) the people who came in the ship are the new home's, with her, the rope and everybody (`--film` moves them; `they-land/film.mjs`). `new-village marks <seed>` (0 the Door; core/Islands) says where things stand. Its
  huts, palms and people are plain stand-ins. `python3 tools/kit-bench/new_village_sheet.py <folder> <out.jpg>` makes the user's sheet.

**The sky and the air**

- `--sun high,from` degrees up, and from north; `--sun-strength 1.6`; `--sun-colour r,g,b`.
- `--sky`, `--side`, `--ground` the light from over, beside and under. `--high`, `--low`, `--glow` the sky as it is seen: overhead, at its
  edge, round the sun. (Colours are 0 to 1 as Unity's inspector shows them.)
- `--clouds share,size,x,z`, `--stars much,moon`, `--haze metres[,from]`, `--mist high,metres` (lying low), `--smoke 1` and
  `--wind x,z` (how thick its hearths smoke and the way it blows; 0 for none).

**Lamps, fires and shade**

- `--lit 1` the lamps' light on what stands round them (the 160 nearest), and what glows. `--lamps 1` the flames themselves, with a bloom.
- `--set _BenchPlayAt=x,y,z,range,...`, `--set _BenchPlayOf=r,g,b,0,...` (linear, times the brightness) and `--set _BenchPlayHow=<how many, to 8>,1,0,0`: fires as the
  game's own point lights light the kit (no shadows of theirs; y is from the sea); 0 for the 1: without `LampHeld`, as they burnt before (459). Then `--lit 0 --lamps 0`.
- `--skies 48[,gain[,metres[,share]]]` the sky cut into that many lights, each with its own shadows (`skylight.hlsl`): a court, a narrow lane or a
  doorway is as dark as it is; the share is what of it reaches into rooms, none without. `--bounce r,g,b,share` what the ground throws back, and
  its share where no sky is seen. For a white city. The game has nothing like it: judge shapes and shade by it, and how play will look without it.
  About 10 s more a picture.
- `--shade 0.22` the least of the sky's light left under a broad cap (`KitRecipe.canopies`).
- `--indoors fire,lamp,windows,small` how bright each burns in a room: by day 0.9,0,1,0.7; at night 2.4,3.6,0,1. `--sun-in` lets the sun on
  indoor faces, which the game keeps off them.

**The ground and the water**

- `--snow 0.8` lies where the sun falls (set it overhead, `--sun 86,205`) and falls, but not with `--in`.
- `--underfoot` what lies on the ground near the eye, as `-ground-underfoot` draws it in a town (`Look/Shaders/Underfoot.hlsl`'s `FloorTown`).
- `--trodden` the ground as `-trodden-ground` draws it (the game's `TroddenGround.hlsl` over the painting, and the loose bits).
- `--wet 0.8` after rain. `--ripple 1` small waves on water laid flat. `--sea r,g,b,r,g,b,metres` its colour shallow, deep, and how far
  down it clears. The swell, the shut water, and still water
  that is not the sea (a pan of brine, a cistern: a mirror at the sea's level, the sky above it) are the place's own (`MadePlace.swell`, `shut`, `still`), and so are the lines where the sea breaks white (`surf`).

**The picture**

- `--size 1280x720`, `--fov`, `--fine 1` (a quick draft; 2 as usual), `--bias 1` (the shadow's; more for thin cloth), `--set _Name=a,b,c`
  (any global of the shader), `--no-occlusion`, `--keep`.

With `draw` as well: `--count 4`, `--variants a,b,c`, `--seed 13`, `--which 3` (the one the big pictures show), `--furniture`, `--views
street,right,back,left,corner`, `--no-sheet`, `--no-figure`, `--sunk 1` (the ground's height up the building), `--smooth` (more shadow
bias, for grown skins), `--behind r,g,b`, and `--eye`, `--at` in the plot's metres.

Cloth lets the sun through by its look: one table, `through` in `bench.mjs`, which `raft.mjs` reads too.
- `walks/<town>.json`: a town's first walk, its `takes` of `places` (`name`, `at` x and z, `up`, `level` when `up` is from the sea and not the floor, `home` when both are in a
  building's own frame, `stay` seconds, `say`) and `looks` (from place `from`, the eyes rest on `to`); `dotnet run --project core/Islands -c Release -- route <file>` proves every leg.

## Adding a place

1. The place's own file says itself: `public static readonly MadePlace[] Places` (its key, its plan, its ground, its `PlaceKit`, and what it
   has of `people`, `folk`, `ways` (named, its squares and yards too: the walk goes over them), `glows`, `stands`, `swell`, `shut`, `still`,
   `alive`, `column` (a mountain's smoke), `ship` (the crew's own, on a slip, and how far she is built), `groundFine` (how far the ground is drawn
   to the metre), `sheer` (far cliffs painted a colour a face)). A person dresses as the place says: light, a tunic, a long robe or a hooded coat (`MadePlace.dress`).
2. One line in `PlaceList.All` (`unity/Assets/Boat/Scripts/IslandMaker/City/Grounds/PlaceList.cs`): `<Its file's class>.Places`.
3. New looks go in `CityLooks`, once each; a tool of its own in `core/Islands` takes `[PlaceTool("word")]`.
4. A `views.json` in its study: `size`, `key`, `lights` by name, `views` (and `films`), in the words above.
5. `node tools/check/test-projects.mjs --write`; then `PlaceListTests` and `TownLightTests` hold it, with its own tests.

Nothing shared may name a place: `PlaceListTests` reads the grounds, the kinds and this bench for one.

## Every place's list of views

| Place | List, under `docs/design/studies/` |
|---|---|
| the home village | `home-village-made/views.json` |
| the near isle and its village | `near-village-made/views.json` |
| the city in the caps | `city-from-ground/quarters/cap/town/views.json`, `cap/inside/views.json` |
| the stilt city | `city-from-ground/quarters/stilt/views.json`, `stilt/town/views.json`, `stilt/inside/views.json` |
| the city of lashed ships | `city-from-ground/quarters/hulks/town/views.json`, `hulks/inside/views.json` |
| the town on the giant's back | `city-from-ground/quarters/giant/views.json` (with its films), `giant/inside/views.json` |
| the cliff city | `city-from-ground/quarters/rookery/views.json` |
| the city on the smoking cone | `city-from-ground/quarters/cone/views.json` |
| the chalk city's harbour | `city-from-ground/quarters/chalk/views.json` |
| the salt city | `city-from-ground/quarters/salt/views.json` |
| the bone city | `city-from-ground/quarters/bone/views.json` |
| three streets of any great city as the game lays it (`city-<theme>-<1 to 3>`, or `far` or `sea` for the whole town from 600 m or 1.8 km off; `-home` after it for its home ground), and a wall of each substance over its swatch (`city-walls`): both choose their own eye | `../../research/looks/city-walls-true-colours/views.json` |
| the ordinary islands' farmsteads, hamlets and villages | `island-homes/views.json`, written by `islands homes-laid views`; `BENCH_CAST=<folder of .cast files>` gives their people their clothes |
| the crew's ship | `ship-made/views.json` (keys `ship-...`: `Meshes/ShipScene.cs`) |
| the village's people aboard the ship | `everybody-aboard/views.json` (a ship's key with `aboard` and a moment: `Meshes/AboardScene.cs`; its films by its own `film.mjs`) |
| the village landing at its new home, and the first night | `they-land/film.mjs` |
| the crew's ship on the slip and her launch | `ship-on-the-slip/views.json` (keys `slip-<keel, ribs, planks, deck, whole>-<eighths done>`, `slip-launch` with `--time`: `Meshes/SlipScene.cs`) and its `film.mjs` |
| the crew's raft | `raft-made/views.json`, for `raft.mjs`: its own form, a view its steps, sea, light and who is aboard |
| every place, a picture each | `city-from-ground/all-places.json` |

The fjord town, the six villages and the fishing quarter have no list of their own but that last one.

## What is the game's own, read as it stands

| Part | From |
|---|---|
| the forward and shadow passes | `Materials/Shaders/Kit.shader` with `KitPatches`, `KitSunShadow`, `KitGround`, `KitBent`, `KitIndoors`, `Air` |
| the building | `KitBuildings`, `KitBlueprints`, `BoneWall`, `TestGroundVillages`, `QuarterPieces`, `KitMesh` (core) |
| each look's gloss and painting | `MaterialLibraryPart.cs`, `Materials/*.mat`, `Textures/*.png`; the plait and the checker by `Paint.cs`; a painted look by its own function (`KitPaintings`) |
| the sun, sky, camera, pad and figure | `Kit/Editor/WorkbenchPart.cs` |
| the tone curve | `ToneCurve.shader`, `ToneCurve.cs` |

## What stands in

- In a scene, what the game draws by its own shaders: the ground is a painting of the core's looks and palette (`Scene.Picture`), its
  stones are boxes, its trees a trunk and cards of leaves (a mangrove on its prop roots), its people turned shapes (`Meshes/People.cs`) but for
  the home village's, which are the game's own bodies. The
  water mirrors the scene drawn upside down, and the sky, the haze and the lamps' bloom are our own sums (`water.hlsl`). The caps' shade and the lamps' light are the bench's own sums: the game has neither yet. Judge the buildings, the street's shape and what stands where; never the ground, the trees or the water.
- `include/`: the parts of URP the passes call (its BRDF, main light, shadow bias), written small from URP's own sums. A
  shiny face mirrors the sky's fill light, not a picture of the sky.
- `occlusion.hlsl`: URP's shade in corners, by its sum and the game's settings, with our own taps and blur.
- The sky's three colours are folded into a smooth light by our own sum; Unity's is not published.
- One 4096 shadow map round the building (8192 round a scene) in place of four cascades; each pixel drawn 2 x 2 in place of 4x MSAA.
- `Meshes/Program.cs` and `Straw.cs` say again the few lines of Unity's half that cannot build here: `KitDrawn`'s rendering
  layers and texture coordinates, and `TestGroundScattered`'s straw colours. Change them together.

The tests: `node --test tools/kit-bench/lib.test.mjs` (with the tools' tests; no GPU, compiler or Unity).
