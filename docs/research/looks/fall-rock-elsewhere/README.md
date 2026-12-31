# The fall's rock on other cliffs (654)

A trial behind `-fall-rock`, off by default; it needs `-broken-cliffs -cliffs-in-layers`, which everybody has. 2026-12-31.
**Sandstone islands: yes, it may take over, but for the last few metres. The valley: no, the newest rock (604) is better at every distance, so I stopped there.**
Drawn by the ashore bench with the game's own shaders. **Nobody has opened this in Unity, and no frame rate is measured.**

## Look at these

![](full-sandstone-15-m-noon.jpg)
![](1-sandstone-noon.jpg)
![](2-sandstone-low-sun.jpg)
![](3-valley-noon.jpg)
![](4-valley-low-sun.jpg)
![](5-a-moor-island.jpg)
![](6-what-the-strangers-changed.jpg)

Full size: `full-sandstone-60-m-low-sun.jpg`, `full-valley-15-m-low-sun.jpg` and, from the same eye, `full-valley-newest-15-m-low-sun.jpg`.
"The newest" is 636's sandstone and 604's valley, both drawn from `look/no-columns-second` (cfb5706f), which was not changed.

## What the strangers said

Six agents who knew nothing, three a round, each with eight views of three unmarked pictures in shuffled order. They are agents, not people.

| Which looks most like a real cliff | Round one | Round two |
|---|---|---|
| Sandstone, 3 m, noon | newest 3 of 3 | newest 3 of 3, two of them "slight" |
| Sandstone, 15 m, noon | newest 3; **the fall's was last, 3 of 3** | **the fall's 3 of 3** |
| Sandstone, 60 m, low sun | today's 2, newest 1; the fall's was last | **the fall's 2**, newest 1 |
| Sandstone, 300 m, noon | today's 3 of 3 | **the fall's 3 of 3**, slightly |
| Valley, four views | newest 12 of 12 | newest 12 of 12 |

- Round one called the sandstone "brickwork", "letterbox slots", "a dry-stone wall with bricks missing". That was the plain move of the fall's rock onto a cliff. Round two called it "natural sea cliff".
- In the valley today's was last every time. The fall's rock was second: "carved obelisks", "cut monuments".

## Why the fall's rock looks better at the fall

1. **Its edges.** Each bed's edge and each crack has corners of its own there, 27 cm apart. A cliff's rock is made of half-metre cubes at best.
2. **Its corners are dark and its edges broken pale**, worked out from which block stands out. That moved to the cliffs and helped most near by.
3. **Its light.** It stands in shade and is wet. Hardly any sun falls on it to show how level its courses are.
4. **It is near and small:** 13 m high. The same blocks on a 35 m wall in the sun, from 60 m, read as masonry.
5. So it is partly shape, partly light and nearness. The size of its blocks does not carry over.

## What was made

- **Beds** in packs of eight, 0.6 to 4.6 m thick, shuffled: one massive in every pack, in most packs one that crumbles. A bed is told by its height alone, so it runs round a corner.
- **Round two:** great masses parted by cracks that lean, through all the beds; a block that is gone leaves a wedge, not a box; cracks wander and die out; gullies cut the skyline; whole stretches have hardly a crack.
- **Debris:** big stones lie thickest before a stretch that has given way. On this sandstone wall that is in the sea, and I did not see it plainly in any picture.
- **Which islands:** thorn, bird mountain and rust (sandstone), the moor, and the worn valley at 1.7 times the size. The moor was drawn once and no stranger saw it.
- Off, nothing is asked for and no island's page changes; a test holds that. The paint is a word of its own (`_ROCK_FALLEN`), one form more to build.

## What it costs

Sums for each dot of the whole pass, lighting included, so they are not to be set beside the 1,970 to 2,030 of the fall's own count.

| | today's | newest | the fall's |
|---|---|---|---|
| Sandstone, 3 / 15 / 60 / 300 m | 10,548 / 8,847 / 8,241 / 7,060 | 10,069 / 9,339 / 8,689 / 7,506 | **8,054 / 7,678 / 7,550** / 7,394 |
| Valley, nearest / 15 / 60 / 300 m | not counted | 10,714 / 10,285 / 9,961 / 8,596 | **8,257 / 7,897 / 7,704 / 7,083** |
| Cliff triangles, sandstone at 60 m, thousands / draws | 167 / 228 | 140 / 215 | 160 / 226 |
| Cliff triangles, valley at 60 m, thousands / draws | not noted | 469 / 657 | 475 / 569 |

**Slower to make** than today's rock on the same branch, processor time, the least of three:

| | plan and coarse rock | 1 m pieces | half-metre pieces |
|---|---|---|---|
| Sandstone island | 980 to 1,230 ms, +26% | 400 to 500, +25% | 1,200 to 1,600, **+33%** |
| Moor island | 1,660 to 1,800, +8% | 560 to 730, +30% | 1,640 to 2,310, **+41%** |

636's sandstone is 7 to 22% *quicker* than today's. This is the price that has to come down.

**Shimmer:** how far a picture asked once a dot strays from one asked many times (0 is still). At 60 m: sandstone 10.0 (newest 10.5, today's 11.8), valley 7.0 (newest 9.3). At 300 m it is level with the others: 13.7 beside 13.5 and 13.6, valley 7.6 beside 7.1. Still pictures only; no film was made.

## How it would join 636

- 636 has a place for it: a page of numbers a kind of rock (`LayerPage`). This is one more way for a layer to break, in files of its own (`FallBeds`, `StoneLayersFallen`, `RockFallen.hlsl`).
- Both change `StoneLayers`, `BrokenCliffs`, `BrokenSkin` and the cliffs' shader, so those four will clash. I have not tried the merge.
- What to take first: its quicker way of asking "rock or air", and its thin red beds within 5 m, where it still wins.

## Two faults found on the way

- **Saw teeth on ledges.** They come from a guard in `BrokenSkin` (`Bares`) that pushes the skin outward wherever stone is under three cubes thick. Without it every tooth went, and the test that sends rays at the rock still passes (1 ray of 14,376 got in, 3 are allowed). It is off for this rock only. 636 lists small saw teeth nobody could cure, and all six strangers named teeth on its sandstone: **very likely the same line, but I did not try it there.**
- **`--layers` did nothing on this branch's bench.** `lib.mjs` asked for the word twice and the second answer won, so cliffs drawn with it on this branch had no layers. Mended. Pictures of 646 that show cliffs beside the fall were drawn that way.

## What is not right, worst first

1. No frame rate, never seen in Unity.
2. The valley's crag stands in smooth upright folds. They are the ground's own 3 m grid showing through; 604 shaped the crag itself anew, this does not.
3. Up to 41% slower to make than today's.
4. At 3 m: a big plain face with an even ripple, "like stucco", and the gully beside it looks melted.
5. Small sharp chips on the face at 60 m, all of one size.
6. **Whether a player can be held in it was not asked.** The valley's list of filled clefts belongs to its other rock and is left out with this one. The new gullies are where I would look.
7. The valley's river walls stay as they are on this branch, in columns.
8. The nearest valley eye stands some 10 m from the wall, not 3: rubble fills the ground before it.
9. No photograph of a moor's cliff, and none by the same light.

## What comes next

- The user: is this the sandstone islands' rock? If so, joined to 636, with 636's thin beds close by.
- Then the question whether anybody is held, and the making as quick as today's.
- Try 636's sandstone with the guard off: one line, and its teeth may be gone.
- The valley keeps 604's rock.

## Checks

- Passed: the new rock 39, no way into the rock 15, broken cliffs 21, pieces, stream, knot and layers 119, no stone in the air and the cliffs' feet 17, cliffs raised and by a gorge 22. This rock itself is asked in the first two and in "no stone in the air": nothing hangs, and no kept place moved.
- All 87 assemblies compile as Unity would, and the cliffs' shader for Windows and the Mac in 158 forms. Lint: no errors.
- One tools test, `tool-paths`, fails for a line in `docs/research/speed/kept-on-disk/README.md` that this branch did not touch; 646 named it too.
- Not run to the end: the long tests over 20 worlds (I stopped them after some seven worlds, no failure). They ask today's rocks, not this one. No body was walked over it.

## The photographs

| | address | by |
|---|---|---|
| Pictured Rocks, three | https://www.nps.gov/piro/learn/nature/geologicformations.htm | "NPS Photo"; **the page states no licence** |
| Devils Island | https://www.nps.gov/apis/learn/nature/geologicformations.htm | "NPS photo/G M Spoto"; **no licence stated** |
| Linville Falls (quartzite) | https://www.nps.gov/npgallery/GetAsset/f7dcd8d4-c49c-45f3-886c-f5c65d60dc9e | NPS/A. Armstrong, public domain |

## To do it again

    node tools/ashore-bench/bench.mjs draw 5 535756800 <folder> --size 1920x1080 --hour 11 --plants --underfoot --cliffs --layers --played --fall-rock --eyes "@-110.9:1.9:-324.1>-102:12:-312,@-137.5:2.4:-360.4>-102:16:-312"
    node tools/ashore-bench/bench.mjs draw 1 valley <folder> --river --worn --plants --underfoot --cliffs --layers --fall-rock --eyes "124:222:1.7>123:240:9,@128:48:200>122:66:262"
    dotnet run --project core/Experiments/FallRockCosts -c Release

`--count clifffallen` counts the sums, `--hour 17.6` is the low sun, `--fine 1` asks each dot once.
