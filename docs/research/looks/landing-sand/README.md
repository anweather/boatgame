# The sand one lands on (brief 635)

The sand of every beach is drawn anew: forking ripples, a weed line in loose pieces, small gullies, crabs' holes, a gull's prints, and real shingle where an island has it. It costs less than today at every eye counted.
**There is no `-landing-sand` switch: on this branch the new sand takes the old one's place.** Whether that stands is the curator's choice (see below).

**Look first at** `1-the-dry-sand.jpg` (top row), `4-shingle.jpg`, `5-the-river-mouth.jpg`.

| Picture | What it shows, today left, new right |
|---|---|
| `1-the-dry-sand.jpg` | dry pale sand, 0.5 and 2 m up |
| `2-the-wet-pale-sand.jpg` | the same beach at the water, 0.5, 2, 10 and 40 m up |
| `3-dark-lava-sand.jpg` | black sand, the four heights |
| `4-shingle.jpg` | a pine island's shingle, the four heights |
| `5-the-river-mouth.jpg` | the place of 628's picture, 1 and 2.6 m up, at noon |
| `6-the-first-islands-beach.jpg` | the home island, 0.5 and 2 m up |

All but 5 are at noon and at a low sun. The footprints in them are the game's own.

## Where the corduroy came from

It was three things, not one:

1. **628's picture was drawn without `-beach`**, which every player has. The bench left it out. It is on there now.
2. **With `-beach` the dry sand had it worst**: at a low sun, even stripes from edge to edge (picture 1, top left).
3. **The river's water painted its own**, every 12 cm in one fixed direction, over whatever sand lay below. By the sea it no longer does; inland it reads the new ripples, laid along the river.

## What was done

- **One picture, made once** (`Look/LandingSand.cs`, plain C#, about 2.5 s on workers here): six squares that repeat without a seam. The shader reads most of them twice, at unlike scales or turned.
- **Ripples** lie across the water's way, in patches, only where the beach is gentle and below the swash line. The dry sand has none; where the last wave ran it is flat and shines.
- **Shingle** on the three kinds of island whose beach is already named shingle or pebbles: pine fells, ice-bound skerry, organ pipes. They were drawn as sand.
- **Beach grass** and vines keep off sand a river or brook wets. A test holds it on the Valley Island. The sea's own wet sand had none before.
- Still pools are gone from the black sand: strangers took them for brass or spilt milk.

## What strangers said

Sixteen fresh readers, two a round, saw pairs without being told which was which. The early rounds went against the new sand on weed and black sand, and it was changed after each. The last round, on the sand as it is now:

| Pair | One | The other |
|---|---|---|
| dry sand, low sun | new | new |
| pale beach with weed, noon | new | new |
| black sand, low sun | new | today |
| black sand, noon | new | today |
| river mouth | new | today |

Shingle was put to four in earlier rounds; all chose the new. The home island and the views from 10 and 40 m were last asked three rounds before the end, and both chose the new; only the ripples changed after that.
So: plainly better for dry sand, weed and shingle; **not settled for wet ripples**.

## What it costs

Sums and texture reads at a dot of ground, by the branches truly taken. Counts, not frames.

| Beach | Eye | Sums today | Sums now | Reads today | Reads now |
|---|---|---|---|---|---|
| home | 0.5 / 2 / 10 / 40 m | 4,028 / 4,153 / 3,720 / 3,164 | 3,345 / 3,220 / 3,091 / 2,742 | 40.5 / 39.6 / 36.2 / 30.1 | 44.5 / 43.7 / 39.6 / 32.9 |
| pale | 0.5 / 2 m | 4,376 / 5,228 | 3,969 / 4,012 | 45.8 / 42.7 | 48.5 / 47.7 |
| black | 0.5 / 2 / 10 / 40 m | 5,121 / 4,568 / 4,278 / 3,993 | 4,427 / 4,007 / 3,732 / 3,436 | 47.2 / 45.3 / 41.2 / 35.0 | 49.5 / 48.1 / 44.5 / 38.5 |
| shingle | 0.5 / 2 / 10 / 40 m | 6,291 / 6,032 / 5,589 / 4,109 | 4,892 / 4,736 / 4,607 / 3,614 | 16.7 / 16.4 / 15.4 / 6.9 | 22.3 / 20.2 / 19.0 / 9.9 |

- 9 to 23 in 100 fewer sums; 2 to 6 more reads. (Most of the reads on the first three beaches are the bench's soft shadow.)
- The river's water: 4,080 sums for 4,332.
- No shader form more: 987 for the land and all it shares files with, before and after.
- **Memory: 33.5 MB** on the graphics card for the picture, whole and uncompressed.

## The choice

The brief asks for a switch that is not compiled in when off, and for no form more. Both cannot be had: such a word takes the land's own shader from 144 forms to 264.
So the old sand was replaced. To keep today's, do not merge; to have a switch, say so, and it is that word in `Land.shader` round two files.

## What is not right yet

1. **Not seen in Unity, nor timed.** All pictures are the benches'. The code and the shaders compile as Unity does it.
2. **Wet ripples at 1 to 2 m split the strangers.** Some see wood grain or a fingerprint. Wet sand by a low sun is also too dull: it should throw back the sky.
3. The weed changes from crisp pieces to a softer smear a few metres off.
4. Old faults the strangers named, untouched here: footprints like stamped ovals with a torn rim; sand grains as small squares at 0.5 m; the rings round dune grass; the pasted wash tongue on black sand.
5. On shingle the footsteps' sound and prints are not looked at, and grass still grows out of the stones.
6. Until the picture is made, some seconds after the start, a beach shows smooth sand.

## The photographs

All on Wikimedia Commons, whose robots file allows a file's own page; opened, not copied here. No licence or author could be read off the pages by the program, so none is given.
`Beach ripple marks (GeoDIL number - 2155).jpg` (patches, and dry sand without any), `Low Tide-1013695, Dingle Peninsula, Co. Kerry, Ireland.jpg` (gullies, the shine),
`Juist April 2010 PD 62.JPG` (crests that fork and end), `Interference waves mark.jpg`, `Bird tracks in sand.jpg`. None of a strand line, a crab's hole or shingle: those are from knowledge.

## Checked

Tests: `LandingSandTests`, `BeachSandsTests`, `RiverMouthTests`, `BeachPlantTests`, those of brooks, rivers and biomes, and `RaisedTheSameTests` with `IslandMouthsTests` (66). All 87 assemblies and the 24 shaders sharing these files compile, by the older compiler Unity uses too (467 s for the 482 variants here). The lint ends "no errors".

Draw them again: `node tools/sea-bench/bench.mjs draw --beach coral|black|home --set _BeachLook=1 ...` and `node tools/ashore-bench/bench.mjs draw 1 537067584 ...` (shingle), `draw 1 valley ... --river` (the mouth).
