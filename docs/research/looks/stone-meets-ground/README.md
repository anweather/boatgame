# Where a stone meets the ground, and the great outcrops (brief 676)

**No Unity was here.** Every picture is the game's own shaders on the ashore bench. Nobody has seen this in the game, and no graphics card has timed it.

## In short

1. **The ground now knows a stone is there:** soil banked on the uphill side, bare earth below, leaves caught against it, long grass round it, none under what leans out, wet dark ground after rain. It is on for everybody but at low detail.
2. **Trees' feet are told the same way,** for no more a dot.
3. **The wedges and the grey posts on the forest island are gone.** They are broken masses of leaning blocks, mossed on their ledges. No pipes, no two sides alike.
4. **It costs less than before 667,** ground and rocks together, and none of 92 islands checked has more triangles.
5. **In round two three strangers chose the new picture eight times out of nine;** the ninth they could hardly tell apart. I changed a few things after that (below).
6. **No stone has moved.** The forest island's 1,342 rocks have the same places and sizes, and worlds 1 to 20 keep their prints.

**Look first at** `1-the-foot.jpg`, `2-great-outcrops.jpg`, `3-basalt-columns.jpg`. 667 is left, now is right.

## How it works

- Each rock knows the line round its own foot. As one walks, a worker lays a small map round the eye: 96 m wide, a dot every 19 cm, laid again every 6 m.
- The near ground reads it once a dot, and so does the grass's own map, so grass costs nothing more as it is drawn.
- It ends where the ground's near look ends, at 42 m.
- **The brief asked for it to go into what the ground already reads.** Those maps are too coarse (2.6 m a dot at home), so this is a new one. It pays for its look: the village's map is no longer read outside the village.
- **The game's own corner shade** alone is faint at a seam (`8-whose-shade.jpg`). It is left as it is; the soil adds its own dark. The bench now draws that shade, with the game's numbers.
- **Posts** in the village already had such a shade, and are left alone.

## The great rocks

- Outcrops 4.7 m wide and more are three blocks of unlike size, broken in 667's four ways. Smaller ones are as 667 left them.
- What stood as a column is two leaning blocks. **It is lower and wider:** at most 1.75 times its width, where some were 9 m poles. Only the forest island had any among the islands I checked.
- Lichen comes in patches on them, no longer everywhere alike. Wet rock no longer mirrors the sky as a blank pale face.
- **Close by:** the speckle comes and goes over a stone, and crusts have an edge that throws a little shade.

## What it costs

Sums a dot, ground and rocks together, by how much of the picture each fills:

| Eye | Before 667 | Now |
|---|---|---|
| 1.6 m | 5,216 | **4,652** |
| 3 m | 5,010 | **4,416** |
| 10 m | 4,906 | **4,637** |
| 40 m | 4,962 | **4,696** |
| a stone on the beach | 3,001 | **2,777** |

- **The ground alone** is dearer close to a stone: 1% at 1.6 m, 5% at 3 m, 7% on the beach. At 10 and 40 m it is a little cheaper, because sand hidden under full turf is no longer worked out.
- **Corners of triangles:** the forest island 305,412, where it was 311,022 before 667 and 300,093 after it. Home is as 667 left it. Of 92 islands (eight worlds' forest islands, the rest world 1's) none has more than before 667; the nearest is at 99%.
- **The map:** 1 MB. Laying it took 18 to 87 ms on a worker here, in the wood; the game's Mono may take two to four times that. The lines round the feet are 0.5 MB on the forest island.
- **The grass's map** is laid again after each new one, so up to twice as often as before.

## What strangers said

Three fresh readers a round, nine pairs, sides mixed, told nothing.

- **Round 1.** The new feet and the broken columns won. **Two of three great outcrops lost, by all three readers:** a knife edge, a chimney, ragged gaps under them. One reader saw the soil as a painted patch.
- **Round 2,** after mending those: new in all of pairs 1 to 8, by all three; the beach, dry grass and the smaller gains only slightly. Pair 9 (10 m) a hair or nothing.
- **After round 2** I blunted a blade at one outcrop's foot, softened the smudge on the sand and gave the soil clods, and took back some triangles, so the great faces are a little flatter. **No stranger has seen that.**

## What is not right

1. **Great rocks still meet the slope in a hard line.** The soil is there but thin beside a 6 m rock, and there is no fallen rubble. `7-beside-a-photograph.jpg` shows what is missing. There are 1,870 triangles to spare on the forest island for it.
2. **One outcrop still ends in a thin corner downhill** (`7`, bottom right), and one is a plain triangle from one side (`2`, bottom).
3. The hollow and the bank are light and colour; the ground itself is flat there.
4. At 1 m the soil is a little blotchy, and on sand the hollow is only a soft dark.
5. Side faces seen from the edge still look streaked.

## Proved, and not

- New tests: `FootMapTests` (soil above, hollow below, bare under a lean, trunks, nothing past the skirt, the same wherever one walks from) and in `RockFormTests` (no pole, few plumb sides, the forest island's triangles).
- All assemblies compile, and the shaders that share these files, for Windows and the Mac. The lint has no errors.
- **Kept table taken anew:** `IslandRocksTests`, for the rocks' own points and colours.
- **Three tests fail, and fail on 667's branch too:** `SeedOnesNearIsleIsMadeTheSame` (its print has rocks in it, so this branch changes it again) and `AnIslandReadFromItsFilesIsTheSameAndACutFileIsNone`, both forms (four files where two are expected). I left them.
- **Not run:** the long tests but the twenty worlds, and the whole of every project.

## What comes next

1. The PC: walk home's slope and beach and the forest island, watch for a stop as the map is handed over, and time a frame.
2. Rubble and a real bank at the great rocks' feet.
3. Take the near isles' prints anew once this and 667 are merged, and look at the four files.

## The photograph

"Glacial Erratic on the Forest Loop Trail", NPS Photo, as in 667: https://www.nps.gov/places/glacial-erratic-forest-loop-trail.htm. The page states no licence beside the picture.

## To draw it again

    node tools/ashore-bench/bench.mjs draw 1 home <folder> --plants --underfoot --size 1200x675 --hour 10 --eyes "stoneBoulder67:1.6:150:1.7:0,stoneBoulder762:3:110:1.7:0.2"
    node tools/ashore-bench/bench.mjs draw 1 forest <folder> --plants --underfoot --size 1200x675 --hour 11 --eyes "stoneOutcrop0:5:100,stoneColumn5:4:120"

`BENCH_NO_FEET=1` leaves the map out, `BENCH_NO_CORNERS=1` the corner shade; rain is `--set _TroddenWet=1,0.7,0,1`.
