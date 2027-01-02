# Steps of what lies there on the game's paths, and the pass (704)

**Nobody has opened this in Unity, and no frame rate is measured.** The pictures are the test bench's: the game's own shaders on the game's own islands, from eye height. Both parts are off: `-steps-of-what-lies` for the steps, `-ledges-pass` for the pass.

![](1-beside-the-photograph.jpg)
![](2-home-before-and-now.jpg)

## In short

1. **Where a path is steep it now climbs by steps set into the ground.** They are on home's hill path, on every made island's paths and on the great fall's way out. The logs and grey slabs that lay on top are gone while the switch is on.
2. **The ground chooses the stuff.** Rock underfoot gives footholds, ledges near by give slabs, wood gives squared timbers or rough logs (each path keeps to one), sand by the beach gives drift wood.
3. **Nothing under the houses moves.** Home's heights are the same to the bit with the steps and without. Only the drawn ground under the steps is lower, and a test holds that no house stands there.
4. **The pass stands on two islands of a world,** with its seat, its carved boat and its steps. The player's body walks it up and back.

## Beside the photograph

| Asked | Now |
|---|---|
| two or three pieces a step | one to three, each its own length, height and turn |
| dark, wet | dark brown and grey, darker in patches, a little gloss on top; darker still in rain |
| sunk at an end | each piece tips and sinks by itself, its ends dug into the bank |
| leaves and earth on the treads | earth spills over the back of a step, leaves lie mostly there |

Still not the photograph: the earth is browner in the sun than its grey-purple mould, and its moss is a cushion where ours is paint.

## The great fall's way out

![](3-the-great-falls-way-out.jpg)

Slabs of the gorge's own stone in place of the mud ledges. The body walks it there and back in worlds 1, 2 and 8. It is easier than before: no step over 25 cm where some were 90, so two no longer need to help each other there.

## The islands' own paths

![](4-the-islands-own-paths.jpg)

A flight is 6 to 13 m long at most, then comes a bare landing of 3 to 5 m. A hairpin is a landing too. A path steeper than about 95 in 100 gets none. Loose rocks now keep 4.5 m off the steps, so **with the switch on some rocks by a path stand elsewhere or not at all.**

## The pass

![](5-the-pass-on-two-islands.jpg)

- Its shape is read from a file of 1.4 MB. `node tools/ledges-page/keep.mjs` writes it anew in 20 seconds.
- Wooded islands and moors are asked in the world's own order; the first two that fit have it. That takes 3 to 8 s once a world, on a worker.
- Worlds 1, 2 and 3 have two each, 43 to 102 km from home.
- The rock is drawn as the island's own loose rock: grey on the moor, green in the jungle.

## What it costs

Counted, not timed. "Dearest" is all round the eye at the worst flight, so about a third of it is in the picture at once.

| Island of world 1 | Paths | Steps | Flights | Dearest, triangles | Draws | Ground's fine skin, triangles |
|---|---|---|---|---|---|---|
| home | 864 m | 69 | 7 | 10,440 | 8 | 2,236 to 5,508 |
| the great fall's | 2,152 m | 87 | 10 | 28,170 | 8 | 111,712 to 114,832 |
| pines | 2,598 m | 453 | 44 | 51,790 | 33 | 29,422 to 56,950 |
| jungle | 997 m | 166 | 15 | 30,022 | 24 | 0 to 8,976 |
| palms | 375 m | 118 | 8 | 39,110 | 16 | 0 to 3,520 |

- The pine island's row is counted with broken cliffs, as a player has them.
- A dot of a step costs 2,956 sums; the ground it covers costs about 5,600. So a step is cheaper to paint than the earth it replaces.
- A flight is drawn whole within 22 m, plainer to 190 m, its stone and wood to 85 m.
- The pass: 100,600 triangles within 34 m, 26,800 to 130 m, 5,900 beyond; four quarters, so four draws. Its ground and steps come on top.
- Making the steps adds up to half a second an island, on a worker. Switched off, nothing is looked for, cut or drawn.

**The PC must say whether 120 frames a second holds,** first in the pass and on the pine island.

## What is not right, worst first

1. **Unseen in Unity.** The raising, the colliders and the new material compile as Unity compiles them, and no more is known.
2. **The rock of the pass is coarse** at 35 cm: sharp corners on the lips, and a thin loose-looking loop of stone high on the right after the turn.
3. **From the hill below the pass looks like a rubble wall,** and at its right end some brown steps of the bare ground show.
4. **No path leads to the pass.** One has to come upon it.
5. The people who walk the paths ask the old ground, so a foot can be some centimetres in or over a step.
6. The village's way over the beach gets a flight of logs beside the canoes. Is that wanted?
7. Home has seven flights and not a stair all the way: most of its hill path climbs gently.
8. On the moor a heather plant grows under the little roof, in front of the carved boat.
9. No stranger was asked. Only I have judged it.

## Proved, and not

| | |
|---|---|
| The body walks the great fall's way out by slabs, both ways, worlds 1, 2, 8 | passed |
| The body walks the pass up and back, worlds 1 and 2 | passed |
| Nobody is held among the ledges, world 2 | none found |
| Home's ground the same but under the steps; what is dug out is covered, near and afar | passed |
| The path kit's tests, and the land's plan where it touches paths, rivers, rock and planting | 74 and 346 passed, 4 skipped |
| All 88 assemblies as Unity compiles them, the new shader for Windows and Mac, by the older compiler too | compile |
| The lint | no errors |

- **One test fails, and failed before this branch:** `SplitAcrossTheCoresTests.PlacedSplitIsPlacedOnOneThread(False)`, "the rocks". It fails the same on `feature/ledges-pass`.
- **Not run:** two players together, the other projects' tests.
- **The whole of the islands' tests did not end** in 25 minutes and says nothing more. The 82 of them that touch raised ground, planting, broken cliffs, kept files and big islands were run by themselves on the last code and passed.

`look/great-fall-in-game` is merged in here, for its way out is one of the paths asked for.

## What comes next

1. The PC: home's hill path and the pass, with both switches, for the look and the frames.
2. A trail from the landing to the pass's mouth.
3. A finer skin for the few metres of the pass nearest the eye.
4. People's feet on the steps.

## How to see it

```sh
dotnet tools/ashore-bench/build/laid/ashorelaid.dll path-steps 1 home --plants     # every flight, its cost, an eye before each
dotnet tools/ashore-bench/build/laid/ashorelaid.dll ledges 1 2 3                   # who has the pass, and eyes in it
node tools/ashore-bench/bench.mjs draw 1 home out --plants --underfoot --path-steps --eyes "<an eye>"
node tools/ashore-bench/bench.mjs draw 2 537329792 out --plants --underfoot --cliffs --layers --path-steps --ledges-pass --eyes "<an eye>"
```

The photograph: "Hike the Ledges Trail", NPS / Tim Fenner, https://www.nps.gov/thingstodo/hike-the-ledges-trail.htm. The page states no licence beside it.
