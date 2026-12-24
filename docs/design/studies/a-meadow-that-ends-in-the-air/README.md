# A meadow that ends in the air: the tilted island

Brief 441, 2026-12-24. The user, of the eight islands one knows from afar: "Seems like a new island type for these?" This is "The Tilt", made in earnest: a kind of the island maker's own, from a seed.
Behind `-tilt-isles`, **off. Nothing here has been seen in Unity**: the shape, the rock, the wind and the tests are the game's own C#, which compiles for the Editor, Windows and the Mac; the pictures are the sea bench's.

![From 8 km, 3 km, 1 km, the landing, half way, the one spot, looking back; by day on the left, at evening on the right](sheet.jpg)

## What it is

One block of old land, tilted. From home's side it is a green hill with a beach. One walks up it for a mile, and it ends.

| What a crew meets | How it is made |
|---|---|
| **A long easy meadow**, 1,500 to 1,850 m from the beach to the edge | It never climbs steeper than 24 degrees; near the edge nothing stands before the sky |
| **The edge**, 195 to 201 m over the sea at the one spot on the four seeds tried | Two or three headlands; the whole edge runs up to 20 degrees off north |
| **The cliff shows every layer**, pale hard ones standing out, dark soft ones crept back | The layered cliffs' own sum (`StoneLayers`), dipping five degrees to the east |
| **One stack that has parted**, a low one beyond it, blocks up to some 18 m long at the foot | |
| **A fold with a stream** that runs away from the edge to the sea by the landing | In the game it is a fold only: no water is laid in it yet |
| **Thorn only low down**, short grass above | Highest bush at 44 m on seed 441 |

**The way is walked** by the walker the other islands are proved with, from the beach to the lip and into the fold.

![The last steps, along the edge, and the crack behind loose turf](the-edge.jpg)
![Another seed: from 3 km, 1 km and the edge](another-seed.jpg)

## The wind at the edge

`LipWind`, plain C#, with tests. It asks for an edge (`ILip`), not for this island, so any cliff can use it. Speeds are for a wind straight from the sea.

| | |
|---|---|
| Over the meadow | stronger with every step, one and a half times at the lip |
| Lying down two steps behind the lip | next to still |
| Before the edge | air rises at up to 0.7 of the wind's speed, in a band as wide as the cliff is high |
| From the land, or along the edge | none of it |

- **One reads it** by the grass, which lies flat toward the land, and by the birds in one line along the edge (45 at 8 m/s).
- **What is light comes back.** Let go below the lip in 8 m/s, a leaf falls 1.7 m, stops, comes up 5 m over the hand and lies 41 m inland after 9 seconds. A feather and a scrap of cloth do the same, from 5 to 13 m/s.
- **A stone** takes about 7 seconds to the water.
- **The wing of sailcloth holds its height along the edge from 4 m/s on** (the game's light wind, level 1), flown for two minutes; in 2 it sinks 108 m, in 3 the test's pilot loses it. From about 8 m/s one must pull the bar in or be blown back over the meadow. The wing's own rule, `ClothWing`, is copied from `stack/three-cities-in-the-game`, less two lines nothing here asks (`DropsRun`, `RibbonTo`): **when the branches meet, take that branch's file.**

## The danger and its sign

In about four places the wall is eaten in under the turf: one sees it from the sea, and above it a crack runs through the grass some three metres behind the lip.
In front of the crack the turf sinks a hand within 1.4 seconds and goes at 4.2; lying down one has about three times as long. Below lies open water, not stone (a test), so whoever falls washes up as the game does it. The one spot is never such a place.

## What one sees up there and not from the mast

| | From a mast, 8 m | From the edge |
|---|---|---|
| Horizon | 10 km | 50 km |
| Islands that reach over it, in world 1 | 7 | 93 |
| The bottom through the water, looking down 15 degrees or more | 30 m off | some 700 m off |

By geometry only: haze and what the game draws at that distance are not in it. So a crew would climb it to **choose the next island**, to see **which way a squall goes**, and to read **the ways through a reef**. The current's line needs something drawn on the water that shows from a height.

## What works in the game and what is a rule only

- **Works with the switch on:** the island, its rock, its plants, its far shape, and the wind along the ground and the water.
- **Rules with tests, not yet shown or heard:** the rising air for the wing (`TiltWinds.Up`), the birds, the flat grass, what is thrown, the turf that gives way, the wind in the ears by which way the head is turned, and the surf that is heard only once the head is over the edge.

## Raising it in Unity

`-tilt-isles`: two a world, asked for 24 to 52 km out, west of home; the log says where (`TILT world ...`). It stands beside `-spire-isles` and `-cut-isles` or alone. Every copy in a crew must be started alike.
Look at first: is anything see-through some 20 m behind the lip, where the ground hands over to the rock; does one stand safely at the lip; does the far shape give way without a jump.

## Cost, seed 441

The whole rock at 4 m: 0.17 million triangles. Kept for near by, at 2 m: 0.70 million, of which only what is within some 420 m is drawn. In the picture at the edge ground and rock together are about 0.94 million, close under the limit of 1.0. From afar 0.08 million, a far shape to the horizon. No frame has been measured in Unity.

## Beside the real ones

| | Height | |
|---|---|---|
| Cliffs of Moher | [214 m at most, 120 m at the southern end](https://en.wikipedia.org/wiki/Cliffs_of_Moher) | the nearest: near-vertical, banded; its stack stands [67 m](https://www.go-to-ireland.com/what-to-see/branaunmore/) |
| Slieve League | [some 590 to 601 m](https://geolsoc.org.uk/GeositesSlieveLeague) | steep slopes more than a wall |
| Cape Enniberg | [754 m](https://en.wikipedia.org/wiki/Cape_Enniberg); [about 700](https://visitfaroeislands.com/en/about-vfi/nature/geography) by another | |
| Dakhla | [some 50 m](https://datazone.birdlife.org/site/factsheet/baie-dad-dakhla-iba-morocco/text) | cliffs along the bay, with desert behind |
| **Ours** | 195 to 201 m at the spot | one can walk to it from the sea |

- **Like Moher:** the height, flat bands, ledges with grass, a stack before a headland, and [walls undermined from below](https://en.wikipedia.org/wiki/Cliffs_of_Moher). People [crawl to the edge there to look over](https://en.wikipedia.org/wiki/Cliffs_of_Moher), which is discouraged.
- **Unlike it:** our stack is twice as high for its cliff, our bands are more even, there is no white under the birds' ledges, and hardly any surf.
- The figures are search results' summaries, not read at their source. **Compared in words and numbers only: no photographs were looked at.** Nothing was found on the heights at Suduroy and Vagar, on slopes in degrees, or on things blown back over an edge; that last is the brief's word and the rule's own sum.

## What strangers said

Three (AI readers, not people), shown six pictures, told nothing.

| | |
|---|---|
| First words | "wedge island" (2 of 3), "big cliff", "easy landing" or "dull hill", and at the edge "dizzy drop", "whoa, drop", "long drop!" |
| Did somebody build it? | No, all three. The path made them think somebody walks there |
| Where would you go? | All three: land on the green side, walk up, look over. Then through the gap behind the stack |
| What frightens? | The edge, and the boulders under the cliff on a raft |
| How high? | 120, 120 and 100 m. **It is 196** |
| Would you leave your course? | The one asked: yes, from 8 km, for the stack; the landing alone would not turn them |

They called fake: no white water at the cliff's foot ("worst fault"), the bird at the edge, square green patches on the cliff, bands too even, a bare hill half way, a low stack like a mushroom. The bird was smoothed and the low stack mended after; the rest stands.

## What is weak

- **No surf at the cliff's foot,** though the bed is shallow round the blocks. This is what I would do next.
- **Taken for half its height,** like the others before it.
- **Half way up is dull.** It wants the game's own grass, sheep and stones; the bench has stand-ins for all of them, and for the raft, the people and the birds.
- The friend on the raft waves, but from 196 m is two or three dots high.
- **Not in every picture:** no raft can be seen from half way, from the last steps or looking back, for the meadow hides the beach.
- The crack is drawn wider than a crack would be: the rock's finest cell is half a metre.
- Seen from a kilometre the bands dip as little as the rock's painter allows (0.09); the meadow is a little steeper than its layers.
- Most of the sheet was drawn just before the crack was set 0.8 m further back and the low stack mended; only the pictures at the edge on seed 441 and the crack are of the last state.

## Made again

`node tools/peak-bench/tilt.mjs <folder> [--only a.spot.day,b.3] [--part 0/3] [--size 1600x900]` (`tilt.json`: seeds, lights, eyes); `dotnet run --project core/Experiments/CloudPeak -c Release -- tilt <seed>` prints an island's numbers, `tilt-plan <file.pgm> <seed>` draws it from above.
The numbers to turn are in `MadeIslands/TiltIsles/TiltIsleLand.cs`; how it hangs together: `unity/Assets/Boat/Scripts/MadeIslands/CLAUDE.md`.
