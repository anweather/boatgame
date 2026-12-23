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
| `walk-film.mjs <films/a place.json> [out.mp4]` | a walk through a place filmed, 1280 x 720 at 24 a second ("A walk filmed") |
| `bench.mjs scene <place's key> <name> <folder> --eye x,up,z --at x,up,z [words]` | one picture from an eye in a place |
| `bench.mjs draw <city \| village:<key>> "<type>" <folder>` | one kind of building: four sides, a corner from 1.7 m, a sheet of its variations, a `.json` of the facts |
| `bench.mjs beside <ours.png> <kept picture> <out.png> [--part l,t,r,b] [--kept-part l,t,r,b]` | a kept picture, ours, and ours half laid over it |
| `raft.mjs <views.json> <folder> [names] [--fine 1]` | the crew's raft on her sea |
| `kind_sheet.py <folder> <picture stem> <out.jpg> "<title>"` | one kind's pictures on one sheet for the user |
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

- `--reach 400` how far things are drawn at all, in metres; `--whole 75` how far they are drawn whole, plain past it.
- `--thin` the town as it is laid light for play (`TownLight`), its triangles in sight printed. Not with `--in` or `--time`.
- `--in "a building's name"` a room: eye, `--at` and figures in the building's own frame (x along its front, up from its floor, z
  back). Several joined by `+` stand side by side, cut open. `--cut 2.3`: nothing higher over each floor.
- `--hour dawn|noon|dusk` the place's own people at that hour. `--figure x,z[,up[,turn[,pose]]]`, as often as wanted, one more; the
  poses are `poses` in `bench.mjs` (a sitter's `up` is the deck's).
- `--time seconds` the place at that moment of its own clock, where it moves by itself; the eye rides what moves, unless `--hovers`.
- `--rock degrees` what floats, heeled so far.

**The sky and the air**

- `--sun high,from` degrees up, and from north; `--sun-strength 1.6`; `--sun-colour r,g,b`.
- `--sky`, `--side`, `--ground` the light from over, beside and under. `--high`, `--low`, `--glow` the sky as it is seen: overhead, at its
  edge, round the sun. (Colours are 0 to 1 as Unity's inspector shows them.)
- `--clouds share,size,x,z`, `--stars much,moon`, `--haze metres[,from]`, `--mist high,metres` (lying low), `--smoke 1` and
  `--wind x,z` (how thick its hearths smoke and the way it blows; 0 for none).

**Lamps, fires and shade**

- `--lit 1` the lamps' light on what stands round them (the 160 nearest), and what glows. `--lamps 1` the flames themselves, with a bloom.
- `--skies 48[,gain[,metres[,share]]]` the sky cut into that many lights, each with its own shadows (`skylight.hlsl`): a court, a narrow lane or a
  doorway is as dark as it is; the share is what of it reaches into rooms, none without. `--bounce r,g,b,share` what the ground throws back, and
  its share where no sky is seen. For a white city. The game has nothing like it: judge shapes and shade by it, and how play will look without it.
  About 10 s more a picture.
- `--shade 0.22` the least of the sky's light left under a broad cap (`KitRecipe.canopies`).
- `--indoors fire,lamp,windows,small` how bright each burns in a room: by day 0.9,0,1,0.7; at night 2.4,3.6,0,1. `--sun-in` lets the sun on
  indoor faces, which the game keeps off them.

**The ground and the water**

- `--snow 0.8` lies where the sun falls (set it overhead, `--sun 86,205`) and falls, but not with `--in`.
- `--wet 0.8` after rain. `--ripple 1` small waves on water laid flat. `--sea r,g,b,r,g,b,metres` its colour shallow, deep, and how far
  down it clears. The swell, the shut water, and still water
  that is not the sea (a pan of brine, a cistern: a mirror at the sea's level, the sky above it) are the place's own (`MadePlace.swell`, `shut`, `still`).

**The picture**

- `--size 1280x720`, `--fov`, `--fine 1` (a quick draft; 2 as usual), `--bias 1` (the shadow's; more for thin cloth), `--set _Name=a,b,c`
  (any global of the shader), `--no-occlusion`, `--keep`.

With `draw` as well: `--count 4`, `--variants a,b,c`, `--seed 13`, `--which 3` (the one the big pictures show), `--furniture`, `--views
street,right,back,left,corner`, `--no-sheet`, `--no-figure`, `--sunk 1` (the ground's height up the building), `--smooth` (more shadow
bias, for grown skins), `--behind r,g,b`, and `--eye`, `--at` in the plot's metres.

Cloth lets the sun through by its look: one table, `through` in `bench.mjs`, which `raft.mjs` reads too.

## A walk filmed

`node tools/kit-bench/walk-film.mjs tools/kit-bench/films/ships.json out.mp4`, needing ffmpeg besides what the bench needs. Each take is made once
(`Meshes/Film.cs`, about 20 s, kept in `build/film-<name>-<take>/`) and stays in memory: a frame is 1.6 s on four cores where a picture is 20. A worker a core,
each 1.5 to 2.5 GB: draw nothing big beside it on a machine of 16 GB, or draw from another worktree and give the other `--workers 1`.

- `--check` finds each take's way and checks it, drawing nothing: a body 0.3 m wide at every frame, a step under its feet, the head no faster than 40 degrees a
  second. A FAULT names the second, the place and what is touched; `near` is only close to the eye. `--unchecked` leaves that out.
- `--size 640x360 --every 4` is a rough cut (six a second); `--stills 3,7.5` pictures at those seconds of a take; `--takes 0,2` some takes; `--go-on` draws only
  the frames a stopped run left; `--crf` the size of the file (24 MB at 22 to 27: a sky full of birds wants the most).

A film's file (`films/`), all places as in a view: `at` `[x, z]`, `up` from the floor (`level`: from the datum), or `home` and `at` in that building's own frame.

| Key | What |
|---|---|
| `key`, `reach`, `whole`, `without`, `hour` | the place, how far it is drawn, how far whole, pieces left out by type, the hour of its own people |
| `lights` | the light at named moments (`lightsOf` has what is left out); `kindled` is the share of its lamps that burn, the low ones first, then those over 9 m in a wave |
| `wind`, `sea` | which way cloth, grass and smoke go; the sea's colours |
| `takes` | each a walk without a cut; a plain cut between two |
| a take's `places`, `pace`, `rolling`, `standing`, `stature` | the way, `stay` seconds at a place; does not stop at its end; starts still; the eye's height |
| `looks` | from place `from` (2.5: half way from the third to the fourth), `after` seconds, the eyes rest on `to`; `null`: ahead |
| a take's `lights` | `[[share of the take, name], ...]`; the shadows are cast from the first's sun |
| `walkers` | people who walk: `places`, `pace`, `start` (seconds; below 0, already on their way), `number` (who), `pose` `walk` or `carry`. They step aside for the eye |
| `folk` | people in their places: a place with `turn`, `pose` (`poses` in `bench.mjs`), `number`, `old`. They breathe, look about, talk with a hand, and look at you |
| `birds` | flocks: `count`, `home`, `round`, `high`, `size`; with `from` they come home from there, without they wheel |
| `free`, `mirror`, `clock`, `within`, `pad` | drawn straight between its places (a boat); the water mirrors the place; the place's own clock at the start (`PlaceMoment`); its people are lit as indoors; how far round the way the sun casts shadows |

What stands still: hulls, boats and the ground (a giant's breath lifts nothing), a hearth's flames but for their light. The sun keeps its place within a take. The people are
the bench's stand-ins. A way the drawn triangles do not give is taken from `TownWalked`'s proved one, which may go a long way round: look at the metres it prints.

## Adding a place

1. The place's own file says itself: `public static readonly MadePlace[] Places` (its key, its plan, its ground, its `PlaceKit`, and what it
   has of `people`, `folk`, `ways` (named, its squares and yards too: the walk goes over them), `glows`, `stands`, `swell`, `shut`, `still`,
   `alive`, `column` (a mountain's smoke), `ship` (the crew's own, on a slip, and how far she is built), `groundFine` (how far the ground is drawn
   to the metre), `sheer` (far cliffs painted a colour a face)). A person dresses as the place says: light, a long robe or a hooded coat (`PersonDress`).
2. One line in `PlaceList.All` (`unity/Assets/Boat/Scripts/IslandMaker/City/Grounds/PlaceList.cs`): `<Its file's class>.Places`.
3. New looks go in `CityLooks`, once each; a tool of its own in `core/Islands` takes `[PlaceTool("word")]`.
4. A `views.json` in its study: `size`, `key`, `lights` by name, `views` (and `films`), in the words above.
5. `node tools/check/test-projects.mjs --write`; then `PlaceListTests` and `TownLightTests` hold it, with its own tests.

Nothing shared may name a place: `PlaceListTests` reads the grounds, the kinds and this bench for one.

## Every place's list of views

| Place | List, under `docs/design/studies/` |
|---|---|
| the home village | `home-village-made/views.json` |
| the city in the caps | `city-from-ground/quarters/cap/town/views.json`, `cap/inside/views.json` |
| the stilt city | `city-from-ground/quarters/stilt/views.json`, `stilt/town/views.json`, `stilt/inside/views.json` |
| the city of lashed ships | `city-from-ground/quarters/hulks/town/views.json`, `hulks/inside/views.json` |
| the town on the giant's back | `city-from-ground/quarters/giant/views.json` (with its films), `giant/inside/views.json` |
| the cliff city | `city-from-ground/quarters/rookery/views.json` |
| the city on the smoking cone | `city-from-ground/quarters/cone/views.json` |
| the chalk city's harbour | `city-from-ground/quarters/chalk/views.json` |
| the salt city | `city-from-ground/quarters/salt/views.json` |
| the bone city | `city-from-ground/quarters/bone/views.json` |
| the crew's ship | `ship-made/views.json` (keys `ship-...`: `Meshes/ShipScene.cs`) |
| the crew's raft | `raft-made/views.json`, for `raft.mjs`: its own form, a view its steps, sea, light and who is aboard |
| every place, a picture each | `city-from-ground/all-places.json` |

The fjord town, the six villages and the fishing quarter have no list of their own but that last one.

## What is the game's own, read as it stands

| Part | From |
|---|---|
| the forward and shadow passes | `Materials/Shaders/Kit.shader` with `KitPatches`, `KitSunShadow`, `KitGround`, `KitBent`, `KitIndoors`, `Air` |
| the building | `KitBuildings`, `KitBlueprints`, `BoneWall`, `TestGroundVillages`, `QuarterPieces`, `KitMesh` (core) |
| each look's gloss and painting | `MaterialLibraryPart.cs`, `Materials/*.mat`, `Textures/*.png`; the plait and the checker by `Paint.cs` |
| the sun, sky, camera, pad and figure | `Kit/Editor/WorkbenchPart.cs` |
| the tone curve | `ToneCurve.shader`, `ToneCurve.cs` |

## What stands in

- In a scene, what the game draws by its own shaders: the ground is a painting of the core's looks and palette (`Scene.GroundPainting`), its
  stones are boxes, its trees a trunk and cards of leaves (a mangrove on its prop roots), its people turned shapes 1.8 m tall. The
  water mirrors the scene drawn upside down, and the sky, the haze and the lamps' bloom are our own sums (`water.hlsl`). The caps' shade and the lamps' light are the bench's own sums: the game has neither yet. Judge the buildings, the street's shape and what stands where; never the ground, the trees or the water.
- `include/`: the parts of URP the passes call (its BRDF, main light, shadow bias), written small from URP's own sums. A
  shiny face mirrors the sky's fill light, not a picture of the sky.
- `occlusion.hlsl`: URP's shade in corners, by its sum and the game's settings, with our own taps and blur.
- The sky's three colours are folded into a smooth light by our own sum; Unity's is not published.
- One 4096 shadow map round the building in place of four cascades; each pixel drawn 2 x 2 in place of 4x MSAA.
- `Meshes/Program.cs` and `Straw.cs` say again the few lines of Unity's half that cannot build here: `KitDrawn`'s rendering
  layers and texture coordinates, and `TestGroundScattered`'s straw colours. Change them together.

The tests: `node --test tools/kit-bench/lib.test.mjs` (with the tools' tests; no GPU, compiler or Unity).
