# An island cut in two: a street of water between two walls

Brief 421, 2026-12-24. The user, of the eight islands one knows from afar: "Seems like a new island type for these?" This is the second of them, "The Rift", made in earnest.
A kind of the island maker's own, from a seed. Behind `-cut-isles`, **off. Nothing here has been seen in Unity**: the shape, the rock, the wind and the tests are the game's own C#, which compiles for the Editor, Windows and the Mac; the pictures are the sea bench's.

![From 8 km, 3 km and 1 km, the moment it opens, the landing, half way, the one spot, looking back; by day and at evening](sheet.jpg)

## What it is

A table of red sandstone, its layers all dipping five degrees to the east, so that one end is a cliff of 270 to 380 m and the other goes down to the sea in steps. One cut goes through it from top to water.

| What a crew meets | How it is made |
|---|---|
| **From home's side it is one whole island.** | The cut is turned 58 degrees from the way home |
| **Sailing by, it opens**: daylight through the whole island, a stone hanging in it, and it closes again | High up the cut is wide enough for one straight look, over 6 to 10 degrees; at the water it never is |
| **In the cut, half way, neither end is to be seen** | It bends once, more at the water than aloft, so the walls lean over on one side and away on the other |
| **The same bands of rock on both walls** | One sum lays the layers through the whole island (`StoneLayers`, from the layered cliffs) |
| **A stone as big as a house, wedged some 140 to 180 m over the water** | It is the one spot: one can stand on it |
| **A beach of three rafts' length half way**, under an overhang | From it a ravine climbs behind the wall, a side cleft leads out onto the stone, and on to the top |
| **A landing outside** | A wooded valley at the low end, with a beach |

**The way is walked**, not only drawn: the walker the other islands are proved with goes from the beach in the cut to the stone and to the top, on four seeds.
**Two seeds, two islands:** the outline, the height, two or three valleys, the way the cut runs and bends, the stacks before the shore and the colour (red to honey) are the seed's.

![Another seed: from 3 km, where it opens, and between its walls](another-seed.jpg)

## The water between the walls

Dark green and still, clear only over the shingle, and **the red walls stand on their heads in it**: one strip of sky down the middle. It is the game's own sea: near such an island its shader follows each mirrored ray up between the walls (`Sea/Shaders/SeaWalls.hlsl`, told by `CutWallsPacked`), and finds the rock's bands in the sun or in the shade.
Anywhere else, and with the switch off, the sea asks one number and no more (`SEA_MET`, `_SeaWallsBy`). It compiles for Windows and the Mac; what it costs a frame has not been measured. It adds one keyword to the sea, so a build has twice as many forms of that shader to make.

At the walls' foot the tide has cut a notch, with weed in it, and blocks as big as a raft have fallen, some half under.

## The wind, a danger one can read

`CutWind`, plain C#, eight tests. It asks for a chasm (`IChasm`: which way, how long, how wide where) and not for this island, so the gaps between needles (brief 427) can use the same rule.

| The wind blows | In the cut | One sees it beforehand by |
|---|---|---|
| along it | runs through, up to 1.55 times as strong where it is narrow, and out of the far mouth as a tongue of 300 m | cat's paws at the mouth it leaves by; the grass on the rim lies along the cut; birds hang at the upwind end |
| across it | still, a tenth of the wind; now and then a single gust falls over the edge | a dark patch on the water four seconds before it is felt |

- A raft sails through with it. Against it, a raft under oars that has got 60 m in is put out again and not lost. In a still cut one rows through.
- The swell goes in with the wind and is gone at the bend.
- One's own oars come back later and stronger toward the middle.
- It lies over the game's wind shadow and changes nothing outside the cut and its mouths. The sea asks for it only with the switch on.

**In the game now:** the wind itself (sails, drift, gusts). **Only as rules with tests, not yet shown or heard:** the paws on the water, the grass, the birds, the swell that dies, the echo.

## Raising it in Unity

`-cut-isles`: two a world, 28 to 58 km from home, one to the north and one to the south; the log says where (`CUT world ...`). It stands beside `-spire-isles` or alone. Every copy in a crew must be started alike.

Look at first: does the far shape give way to the near one without a jump (at some 1.5 to 2 km); is anything see-through where the turf meets the bare rim; does one stand on the wedged stone; does a sail fill in the mouth.

## Cost

| | Seed 421 |
|---|---|
| The whole rock from far enough off to see all of it, at 4 m | 0.47 million triangles (the great island of spires: 1.0), 7 MB |
| Kept for near by, at 2 m | 26 MB; only what is within some 380 m is drawn |
| From past the near view, one shape | 0.10 million triangles; from 2 km to the horizon |

What the graphics card draws in one frame between the walls has not been measured, nor any frame in Unity.

## Beside the real ones

| | Walls | Width at the water | |
|---|---|---|---|
| Kicker Rock, Galápagos | 114 to 153 m, by the source | [some 19 m](https://www.greengotravel.com/?p=27115); others say more, or far less | the nearest thing to it in the world; a tenth of our island's length |
| The Corinth Canal | [up to 79 m](https://corinthcanal.com/the-canal/specifications/?lang=en) | 24.6 m | dug, and dead straight: from one end one sees the other |
| The Trollfjord, Lofoten | peaks of 600 to 1,100 m | [100 m at its mouth](https://en.wikipedia.org/wiki/Trollfjord) | a dead end |
| **Ours** | up to 380 m | 15 to 28 m at the narrowest | bent, and open at both ends |

- **Like them:** walls that lean and are never parallel; flat beds one can follow from wall to wall; a black wet band at the tide; skirts of fallen rock outside and none in the cut, where the water takes it.
- **Unlike them:** the real ones have white bird streaks under every ledge, and far more broken rock at the foot. Ours is four times as high for its width as the canal. Our beds are drawn more evenly than weathered sandstone's.
- The figures are search results' summaries, not read at their source; they disagree with one another.

## What strangers said

Three (AI readers, not people), shown six pictures, told nothing.

| | All three |
|---|---|
| First words | "wedge" from 8 km, "split" when it opens, "whoa" or "wow" between the walls, "drop" from the stone |
| Did somebody build it? | No. The stone in the gap made each of them wonder for a moment |
| Where would you go? | Through the split first, to get under the stone; then the beach and the gully, to find a way onto it |
| What frightens? | "No room to turn", the stone overhead, the edge |
| Would you leave your course? | For the moment it opens: **yes, at once** ("a gap with something in it is a question"). From home's side: maybe, "you'd never know it was there" |
| How high? | about 150, 150 and 200 m. **It is 322** |

They called fake: orange slivers on the ledges and green boxes among the stand-in trees (both mended since, all but a sliver or two), rock lines like wood grain, no surf at the cliff's foot, dark square patches where two joints cross.

## What is weak

- **Its height was guessed at half,** and has not been asked again. Birds are true to size (1.3 m) and so too small to see from the sea. The trees are 5 to 15 m high; on a windy rim they ought to be 3 to 8 and lean. That rule is made (`WindPruned`, `look/1745-true-to-size`) and the game's planter there asks it for every island, so ours has it when the two branches meet.
- The cairn on the wedged stone, to measure by, is in the pictures and on the page, not in the game.
- **From 1 km on home's side it is only a handsome cliff.** Nothing there tells of the cut. The wind's paws at its mouth and the birds over it would.
- **The rock is drawn by the city mountain's painter,** with lines too even and too alike. The sandstone of `look/1660-every-cliff-in-flows` has its own painter; that branch changes a dozen shared files and is not merged here. Its layers (`StoneLayers`) are taken, but for two names nothing here asks.
- No surf at the walls' foot. The red light that sunlit water throws up the walls is on the page to sail, not in the game's rock yet; the strip of sun is there at evening, how long it lasts has not been measured.
- The pictures' trees, birds and raft are stand-ins; the haze is the game's of today, not one that lies low.

## A page to sail it

`tools/cut-page` (its README), on the branch `pages/island-cut-in-two`: past the island and through it on a raft, ashore half way, up to the wedged stone; both islands; the wind turned by hand.

## Made again

`node tools/peak-bench/cut.mjs <folder> [--only a.half.day,b.3] [--part 0/3] [--size 1600x900]` (`cut.json`: seeds, lights, eyes); `dotnet run --project core/Experiments/CloudPeak -c Release -- cut <seed> <bearing>` prints an island's numbers, `cut-plan <file.pgm> <seed> <bearing>` draws it from above.
The numbers to turn are in `MadeIslands/CutIsles/CutIsleWalls.cs`; how it hangs together: `unity/Assets/Boat/Scripts/MadeIslands/CLAUDE.md`.
