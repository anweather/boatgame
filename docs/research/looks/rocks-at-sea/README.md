# Rocks at sea, second round, and a real fisher

Brief 583, 30 December 2026, branch `feature/rocks-at-sea-second`, on `feature/rocks-at-sea`. Everything is behind `-sea-on-the-way`, off. The first round's report is [first-round.md](first-round.md).
**No Unity was here.** The pictures are the sea bench's, with the game's own shaders; nobody has seen this in the game, and no frame is measured.

**In short.** The arch is one mass of rock the sea has cut through. Close by, the stone has cracks and grain and no lids on top. The low shelf now shows from 190 m: the swell heaps up over it and breaks white, and gulls stand on it.
The fisher is one of the game's people, turns to a crew that comes near, and answers a voice as well as a raised hand.

## Before beside after

Each picture is 1920x1080, two side by side.

| | |
|---|---|
| The arch | [30 m, noon](second/1-arch-30-noon.jpg), [110 m, noon](second/2-arch-110-noon.jpg), [30 m, dusk](second/3-arch-30-dusk.jpg), [110 m, dusk](second/4-arch-110-dusk.jpg) |
| Four rocks, their stone some 10 m off | [sandstone](second/5-tooth-sandstone.jpg), [granite](second/6-loaf-granite.jpg), [basalt](second/7-anvil-basalt.jpg), [chalk](second/8-stair-chalk.jpg) |
| The shelf | [190 m](second/9-shelf-190.jpg), [60 m](second/10-shelf-60.jpg), [60 m by night](second/11-shelf-60-night.jpg), [190 m through the swell and in a near calm](second/16-shelf-through-the-swell.jpg) |
| The fisher at 15 m | [by day](second/12-fisher-day.jpg), [by night](second/13-fisher-night.jpg), [answering a hail](second/14-fisher-answers.jpg) |
| The birds | [over a rock at 30 m](second/15-birds.jpg) |

The pictures at 110 m, of the shelf and of the fisher are through a lens of 36 degrees; the others, and the shelf through the swell, are at the game's 60. The fisher by day is for the eye only: in the game the boat is out from dusk to dawn.

## What was asked, and what came of it

1. **The arch.** Thick shoulders, a round underside, one leg at least 1.4 times as wide as the other, and beds that run from leg to roof. It is 11 to 13 m high, 9.6 to 11.5 before. The clear way of 5.2 by 5.6 m is kept and its test passes. **No photograph was looked at:** Wikimedia Commons refused both searches as too busy, so I shaped it from what I know of sea arches. I would have looked for free pictures of natural sea arches in bedded sandstone.
2. **Close by.** The top metre or so of a rock now belongs to one bed, so no thin slab lies on it. The stone has the good cliffs' own cracks, chips and fine grain. The wet edge is sharper, and the notch at the water is shallower.
3. **The shelf's sign.** The swell heaps up to about a metre and a half and breaks, spray stands to 2.7 m, the water beside it is pale, and nine gulls stand on it. They fly up as a boat comes within 46 to 24 m, and come back. By night the broken water glows blue, and its surf is heard as before.
4. **The fisher.** The game's own fisher figure, three people by the seed, in a straw hat, with a line over the side and a lamp on a staff. The head and chest turn to a crew within 70 m. A hail is a raised hand within 170 m, a voice within 70 m or a shout within 140 m. The answer is a call, and the staff lifted twice.
5. **The birds.** The white darts were the bench's stand-ins, not the game's. The game drew a plain bird of 26 flat triangles, also poor close by, so I made a gull: a round body, arched wings with black tips, a lean into its turns, and legs to stand on. The bench now draws that same gull. The gulls over a shoal of fish wear it too.
6. **The white water.** Counted for an average rock at wind 2.6, as waves summed for all its corners:

| Distance | Before | Now | Height of the waves left out |
|---|---|---|---|
| 30 m | 38,000 | 31,000 | 2 cm |
| 110 m | 38,000 | 9,000 | 2 cm |
| 190 m | 38,000 | 7,000 | 4 cm |
| 400 m | 38,000 | 2,000 | 9 cm |
| 800 m | 38,000 | 1,000 | 18 cm |

Each wave costs less too, for the slopes are no longer worked out. Close by little is saved.

## Cost

- The fullest place within 1,500 m: 21, 17 and 25 draws in worlds 1 to 3 (21, 17 and 22 last round), 8,300, 9,100 and 22,600 triangles (10,900, 11,900 and 18,800). World 3 has a fisher there. Birds, shadows and the sea are not counted.
- The fisher is 7,500 triangles within 60 m and 1,900 past it. A moment takes 1.2 ms near and 0.3 ms far, on a worker, measured here in .NET; Unity's Mono will be slower. The game's thread only hands the corners to the card.
- The stone's new detail costs more a pixel close by. **It is not counted.**
- `Resources/Sea fisher.bytes` adds 350 KB to the build.

## Checked

All 223 tests of the crossing (120 of them the rocks'), 134 of the people, 358 of the sounds, 615 of the boats, two of the island maker's that read the people's files (its other village and crowd tests ran out of time and are not judged), the lint, all 87 assemblies and the three shaders for Windows and Mac. Not tried: Unity's older shader compiler. One tools test (`doc-paths`) fails on five old links, on the last round's branch too.

Two repairs on the way: the test projects' own check failed 172 times on the last round's branch because of one shared name, and passes now; the people's figures and moves are read in a way that also runs in the browser.

## Not right, worst first

1. Nobody has seen it in Unity. The heaped water and the fisher's moving body are new kinds of drawing there.
2. Close by, the spray on the shelf can stand up as a thin single jet.
3. The voice was tried by its rule alone, never with a microphone. The level that counts as speaking (0.12) is a guess.
4. The rocks still narrow to a waist at the water, most of all the anvil and the tooth.
5. The fisher is a man in all three variants, for the game has only that fisher figure. The mouth does not move with the call.
6. The first round's sounds are still judged by numbers only.

## Next

The PC sails past an arch and a shelf with `-sea-on-the-way -dark-nights`, hails the fisher by voice, and measures a frame 10 m from a rock and beside the fisher.

To draw again: `node second/views.mjs > views.json`, then `tools/sea-bench/crossing.mjs views.json <folder>`. To count: `core/Experiments/SeaOnTheWay`, `white 1` and `cost`.
