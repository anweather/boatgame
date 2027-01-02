# A pass through broken ledges, and steps of what lies there (brief 699)

**Since 704 it is in the game, off (`-ledges-pass`): `docs/research/looks/steps-in-game/`.** What follows is the page.

**Nobody had seen this in the game.** The rock, ground and steps come from plain C# the game can run. The page's light, colours, trees and ferns are the page's own. Nothing draws it in Unity yet.

Walk it: "A pass through the ledges", https://claude.ai/artifact/WWwWkwE4PpE79soyKoTvYW (`node tools/ledges-page/make.mjs` makes the file).

**Look first at** `1-beside-the-photograph.jpg`, `2-steps-of-what-lies-there.jpg`, `3-through-it-and-out.jpg`.

## In short

1. **A kit of steps any path can use.** Where a path climbs, it lays rough logs held by pegs, squared timbers, slabs prised from the ledge, footholds hewn in the rock, or driftwood held by stones. It chooses by the ground, or you name one. Two dials: how old, how used.
2. **The pass:** from its mouth it is some 40 m to the last step, 3.6 to 9.5 m deep where I measured it, climbing 10 m by 45 steps. It bends round a fallen block, goes under a wedged one, turns once, and nobody sees its end from its mouth.
3. **Behind it** is a bare rock high over the sea, a worn seat for two, and a boat somebody carved, under a roof of three stones, its bow to an island far out. Nothing to take.
4. **226 of the 632 wooded islands** I asked in worlds 1 to 8 have a hillside that could hold it.
5. **It is not cheap yet:** 503,000 triangles of rock as the page shows it, 54,000 at half-metre squares. Working the place out takes 16 seconds here.

## The steps

- No step is laid over the ground. Each stands where the ground has climbed by that step's own height, the earth behind it is trodden level, and its ends are dug into the banks.
- A step is 6 to 25 cm high, a tread at least 25 cm deep. Width, turn, lean and bow differ from step to step.
- Older: greyer wood, moss where no foot goes, more steps slipped. More used: hollow in the middle, bare earth. Roots cross the wooden ones.
- A way is led round a block and never cuts it (`StepsWay.Round`).
- How another place uses it, the plank walk (700) first: `steps-face.md`.

## The rock

One set of tilted beds, thick and thin, runs through both walls. Leaning joints part each bed into blocks, and a block stands or is gone as a whole. Each is a little turned, set back and rounded; then the whole is roughened and skinned on a grid. So edges are round because the shape is round, not by a trick of light. No upright columns.

## Round by round

Ten rounds of pictures (`5-round-by-round.jpg`). What was wrong, and mended:

| Round | What was wrong |
|---|---|
| 1 | stone like clay, beds too thick, murky shade |
| 2, 3 | blocks closed over the turn like a tunnel; the soil's edge showed under the lips; moss like lime |
| 4, 5 | the seat and the little roof broke up on the coarse grid; slabs lay buried in earth |
| 6, 7 | the boat and the seat floated; the high place was too pale |
| 8 | **beside the photograph:** too tan, too smooth, too clean |
| 9, 10 | black specks in the moss, green too loud |

## Onto the islands

`LedgesSpot` asks an island's own ground on a coarse grid. It wants a hillside that already climbs like the pass, a crest at least 14 m high with a clear view of the sea, and no settlement or river near. It takes the place that moves the least earth: 2 m on average round the rim, never over 4. The pass's ground is led into the island's between 19 and 33 m from the way. No dice.

| Kind of island | could hold it |
|---|---|
| moor | 52 of 95 |
| pines | 36 of 93 |
| jungle | 28 of 78 |
| palms | 35 of 102 |
| bamboo | 22 of 70 |
| downs | 35 of 112 |
| thorn | 18 of 82 |

Asked: islands of those kinds with a radius of 90 m or more, a peak of 18 m or more, and no city. An island takes 0.2 to 0.5 s on average, 3.9 s at worst. **That so many could does not mean so many should:** I would give a world one or two. `dotnet run --project tools/ledges-page/Spots -c Release -- 1 2 3` lists them with their places.

## What it costs

| Squares of the skin | Triangles of rock | To make |
|---|---|---|
| 0.17 m (the page) | 503,000 | 8.0 s |
| 0.25 m | 220,000 | 4.5 s |
| 0.35 m | 109,000 | 2.0 s |
| 0.5 m | 54,000 | 1.0 s |
| 1 m, for far off | 20,000 | 0.4 s |

The squared steps are 31,000 more, about 700 a step. The 16 seconds of planning come on top: nearly all of it goes to asking five times over whether somebody could be held, on four cores. No graphics card has timed any of it.

## What is not right, worst first

1. **It is not in the game,** only the plain C# is. The colours will differ there: the page's stone, moss and earth are its own shaders.
2. **Far too heavy as shown,** and 16 s to plan. The shape is fixed by its seed, so it wants keeping in a file and not working out again.
3. **Beside the photograph** ours has fewer thin beds, softer breaks, and moss that is paint and not a cushion. Its wood is paler in the sun.
4. **Close to the eye** (under half a metre) stone and moss go soft.
5. The trees and ferns are the page's, plainer than the game's. The hewn steps are too smooth.
6. No sounds.
7. Only I have judged it. No stranger was asked.

## Proved, and not

- **Tests:** `StepsKitTests` (30) and `LedgesPassTests` (14) pass. They hold the steps' sizes, that no two are alike, that the way is clear for a body from end to end, and that the pass is led into an island with no step.
- **Nobody is held:** asked for three seeds, on three grids a few centimetres apart, for a body that steps, jumps 1 m up and hops half a metre. A spot counts when two of the grids find it. On single grids one lone square of 15 cm still turned up in some runs. It is my own check, not the game's walker. Hollows that would keep somebody are filled as the pass is made.
- **The page:** its own body walks the whole way, 33 s, to 0.3 m from the end. All 12 shaders draw by Windows' own compiler.
- All 88 assemblies compile. The new files run in the browser as they do in .NET.
- **The lint does not end in "no errors":** ten are left, shader lines over 200 characters in `Land.shader`, `RockClose.hlsl`, `SandGrain.hlsl` and `StoneFeet.hlsl`. The same ten are on `look/great-outcrops`, where this branch was cut. I left them.
- **Not run:** the other tests of every project.

## What comes next

1. Keep the shape in a file, with coarse skins for afar, and draw it in the game by the land's rock look. `Meets` and `Steps.Under` say how the ground is cut.
2. Draw the steps: stone as the paths' stones are, wood by a look of its own.
3. Lay the kit along one path that is there already, home's hill path, and look.
4. 697's worn edges by light, on this rock's far skins.

## The photograph

"Hike the Ledges Trail", NPS / Tim Fenner: https://www.nps.gov/thingstodo/hike-the-ledges-trail.htm. It is the one 684 brought. The page states no licence beside it.
