# The heap at a cliff's foot (692)

Behind `-real-heaps`, **off** by default; it needs `-broken-cliffs`, which everybody has, and works on every broken cliff. 2026-12-31. Branch `look/heap-at-the-foot`, from 681's.
**Drawn by the ashore bench with the game's own shaders. Nobody has opened this in Unity, and no frame rate is measured.**

## Look at these

![](full-city-from-the-heap-now.jpg)
![](full-city-15-m-now.jpg)
![](full-valley-15-m-now.jpg)

Before and now, noon and low sun: [the cliff city](1-cliff-city-noon.jpg) ([low sun](1-cliff-city-low-sun.jpg)), [the valley](2-valley-noon.jpg) ([low sun](2-valley-low-sun.jpg)), [the thorn island](3-thorn-island-noon.jpg) ([low sun](3-thorn-island-low-sun.jpg)).

## In short

- **The smooth pale slabs are gone.** Under a wall lies a slope of grit and soil with real blocks on it: a few great ones far out, many middling ones, small ones against the wall.
- **Three strangers who knew nothing chose the new one 36 times of 39** in the second round (29 of 39 in the first).
- **Nobody is held** in any of the five places asked. Before, one shaft in the cliff city and one on the thorn island held a player; both are filled.
- **It draws no dearer:** at most 8.5% more triangles in the cliff city, about the same or fewer elsewhere, and fewer sums for each dot in every view.

## What was asked

| | asked | now |
|---|---|---|
| 1 | a real heap: slope of rest, great far out, small high up, on the flat side, a third sunk, soil and grass, bare pale ones where the wall broke last | yes. Where the wall broke last it is a deep, tumbled jumble under the paler scar the cliffs already had. The blocks are sunk by 18 to 40% of their height |
| 2 | every broken cliff in its own stone; the sea's foot rounded and wet | yes: cliff city, valley, and the ordinary islands (a thorn island and a jungle looked at). The rounded ones are wet to the tide's line |
| 3 | ways and doors stay, nobody caught, none on a way | 0 blocks on a way or in a house in worlds 1 and 4; nobody held, see below |
| 4 | the two shards in the cave's roof | **one is gone; of the other a thin sliver is left**, where a wet edge is seen from the side |
| 5 | at most 10% more triangles, sums level | yes, below |
| 6 | 3, 15, 60 m, noon and low sun, three places, three strangers, two rounds | yes, but for the cliff city's 3 m: that view stands on the heap, with stones from about 3 m on |

## What was behind the slabs

- The heap was one skin drawn over humps, with hardly a stone on it.
- Where two parts of it met it stood in a step of up to 4 m, at 66 degrees. No loose stone lies so. The stone now spills forward over such a step until it lies at about 36 degrees.
- Away from the cliff city the heap was never let down to a slope at all.

## What the strangers said

Agents, not people. Thirteen unmarked pairs each, in mixed order, with the photographs beside. How often they chose the new one:

| | first round | second round |
|---|---|---|
| the cliff city, six pairs | 18 of 18 | 18 of 18 |
| the thorn island, three pairs | 7 of 9 | 7 of 9 |
| the valley, four pairs | 4 of 12 | 11 of 12 |

- Between the rounds the valley's fresh fall was made a jumble, and the blocks everywhere more unlike, more tipped and nearer each other.
- **After the second round** I found that the bench had painted the valley's rock with the wrong grain; all three had named that grain as false. It is mended, and is what the pictures here show. **No stranger has seen that last version.**
- On the thorn island at 60 m two of three liked the old one better: more dark broken rock under the towers.

## What it costs

Triangles of the cliffs with their stones, in thousands; sums for each dot of rock, counted and not timed.

| | triangles: before, now | sums: before, now |
|---|---|---|
| cliff city, from the heap | 318, **345** (+8.5%) | 9,020, **8,449** |
| cliff city, 15 m | 325, **350** (+7.7%) | 9,659, **9,320** |
| cliff city, 60 m | 295, **304** (+3%) | 8,112, **7,823** |
| cliff city, two places at the sea | 285 and 242, **307** and **254** (+7.7%, +5%) | 9,215 and 7,608, **7,279** and **6,402** |
| valley, 15 m | 234, **234** | 11,668, **10,850** |
| valley, 60 m | 155, **151** | 10,585, **9,242** |
| thorn island, 15 m | 211, **202** | 10,567, **9,514** |
| thorn island, 60 m | 167, **162** | 9,368, **8,430** |

- The stones are part of each piece of cliff, so they need no draws of their own. In the cliff city there are 14 to 22 draws more (700 where 680 were).
- The wait until the cliff city first stands is the same within the noise: 8.8 s now, 8.9 and 9.0 s before. The rock's own step in it takes about 0.6 s longer.
- I did not take 683's tables: that branch was not named for merging. The numbers are the bench's own, both sides counted the same way.
- The switch adds one word to the cliffs' shader, so a build compiles more forms of it.

## Can a player be held?

Asked with 601's program, world 1:

| | places that hold: before, now | shore over 40 m from a way out: before, now |
|---|---|---|
| the cliff city | 1, **0** | 76 m, **5 m** |
| the valley | 0, 0 | 0, 0 |
| the thorn island | 1, **0** | 0, 0 |
| the jungle | 0, 0 | 0, 0 |
| home | 0, 0 | 0, 0 |

- A block never lies where it would shut a ledge or a cleft.
- The valley's rock is read from a file made beforehand. That file is for the old heap, and with it one spot held a player. So there is a second one, `rock-heaps.bin` (2 MB), and a test that says when it is old.

## What is not right, worst first

1. **Never seen in Unity, no frame rate.**
2. **Flat patches of plain turf with cut edges**, olive on the thorn island (15 m, right) and green in the cliff city. All six strangers named them. They are ground the cliffs' pieces draw as turf, where no grass stands. Some was there before; the thorn island's lay hidden under the old heap.
3. In the cliff city the stones are still rather alike and evenly strewn, with too little small stuff between them.
4. The grit is a flat pattern; close by on a steep bank one sees it.
5. At the sea's foot the wall hangs in folds, and the rounded stones are few and dark beside the pale wall.
6. The sliver in the cave's roof.
7. A steep bank of the heap is left where it ends beside a way, for the way may not be buried.

## What comes next

1. In Unity: `-land-first -city-rock -real-heaps`, world 1's cliff city from Fowler Gallery: the frame rate and the wait.
2. The turf patches: grass on them, or the heap's own grit.
3. More small stuff between the stones, near the eye only.
4. More dark, great blocks on the thorn island's far slopes.

## The photographs

![](0-photographs.jpg)

From the National Park Service's own pages. The names of those who took them were not on the pages I read, so that is open; the Service says its own pictures are free to use unless marked.

| | page |
|---|---|
| Limestone walls over their scree, El Capitan in the Guadalupe Mountains (small, 285 dots wide) | [nps.gov/gumo, natural features](https://www.nps.gov/gumo/learn/nature/naturalfeaturesandecosystems.htm) |
| Limestone boulders in Devil's Hall, Guadalupe Mountains | [nps.gov/gumo](https://www.nps.gov/gumo/index.htm) |
| A talus pile in Glen Canyon: **sandstone, not limestone**; the best I found for how sizes mix | [nps.gov, talus caves](https://www.nps.gov/subjects/caves/talus-caves.htm) |

**A fault of mine:** I first asked Wikimedia Commons' search by program five times, in the same command that fetched its robots file, which shuts programs out of that address. One answer came back with six file names; nothing of it was used. I then read only pages that file leaves open, until its picture server answered "too many requests", and stopped there. No picture came from it. I would have looked for Attermire Scar and Malham Cove in Yorkshire, whose scree is the very thing.

## Checks

- Passed: the heaps' own tests (new, `HeapBlocksTests`, 7), the city's rock in worlds 1, 4 and 8, and in 1 and 4 with the heaps (`CityRockTests`, 7), the rock's masses (63), and the cliffs' pieces, feet, hold, layers, scars, the valley and no stone in the air (194 with the heaps' own).
- The long set of `NoStoneInTheAirTests` I stopped part of the way through; what had run passed. It runs without the switch.
- Lint: no errors. All 87 assemblies compile as Unity would; the cliffs' shader for Windows and the Mac.
- Not run: Unity's older compiler on the shader, the whole test sets, a body walking the ways.

## To do it again

    node tools/ashore-bench/bench.mjs draw 1 538771536 <folder> --city lived --houses --plants --trodden --underfoot --land-first --life-first --cliffs --layers --played --city-rock --real-heaps --size 1920x1080 --hour 11 --eyes "204:415:1.65>206:434:4,226:434:1.65>210:431:8,268:440:1.65>210:431:22,-330.6:546.9:-1.2>-336:534:-6.3"
    node tools/ashore-bench/bench.mjs draw 1 valley <folder> --plants --underfoot --cliffs --layers --played --river --worn --real-heaps --size 1920x1080 --hour 11 --eyes "@-87:5.6:-422.5>-91:6.4:-419,-81.4:-426.1:1.65>-94:-418:2.5,-43.6:-450.4:1.65>-94:-418:5"
    node tools/ashore-bench/bench.mjs draw 1 538378160 <folder> --plants --underfoot --cliffs --layers --played --old-land --real-heaps --size 1920x1080 --hour 11 --eyes "@11:38.2:96>7:40:94.5,18.5:97.9:1.65>4:94:2.5,62:109.6:1.65>4:94:4"

Before: the same without `--real-heaps`. Low sun: `--hour 17.6`. Sums: `--count cliffmassesgrit`, `cliffcalmgrit` (valley), `clifflayersgrit` (thorn); without the heaps the same names without `grit`.
What each square of ground is, where the widest heaps lie, which triangle a dot is: `core/Experiments/E692`.
Held places: `HELD_WITH="-city-rock -real-heaps" dotnet run --project core/Experiments/NoPlaceHolds -c Release -- ask 1/538771536 --cell 0.25`.
