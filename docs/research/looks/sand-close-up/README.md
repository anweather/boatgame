# The sand close up (brief 642)

On top of 635: the grain is round and of unlike size, the wet ripples no longer meet in two fans, and black sand is brown-grey, lighter dry and shining wet. It costs no more sums a dot than 635 and no more memory.
**The grain and the river from standing height are settled. The wet bank seen from 1 m and the black sand's colour are not:** strangers leaned to 635 on the first and were split on the second.

**Look first at** `1-the-grain.jpg` (top row), `3-wet-ripples.jpg` (bottom row), `2-black-sand.jpg`.

| Picture | What it shows |
|---|---|
| `1-the-grain.jpg` | dry pale sand from 0.25 and 0.5 m, 635 left, now right |
| `2-black-sand.jpg` | black sand from 0.25 to 2 m, 635 left, now right |
| `3-wet-ripples.jpg` | the river's mouth: the sand before 635, 635, now |
| `4-half-the-memory.jpg` | the sand's picture at 33.5 MB and at half |

## What was done

- **Grain.** The squares were cells of 3.8 mm, each with one tone. The grain is now 635's own picture of shingle, read some 24 and 10 times smaller, so every grain has a stone's outline. It fades into the plain colour of the same brightness; a test holds that. The weed no longer has squares printed on it.
- **Wet ripples.** The two fans met where the sand is level, for there the way down turns about. Ripples now keep off level sand, and are lower and fewer, with smooth wet sand between.
- **Black sand.** A lighter, browner colour, soft light and dark patches, and a wet edge that mirrors the sky without the camouflage patches it had. Wet pale sand shines more too.

## What strangers said

Six fresh readers, two a round, three rounds; none was told which was which. The sand was changed after each round.

| Sheet | For the new sand | For 635 |
|---|---|---|
| river mouth from 2 m | 6 | 0 |
| river mouth from 1 m | 1 | 5, mostly "narrowly" |
| pale grain, 0.25 m | 2 | 0 |
| black grain, 0.25 m | 2 | 0 |
| black beach from 2 m | 2 | 2 |

- The sand before 635 was put last on all twelve sheets that held it: "corduroy".
- From 1 m, 635's ripples were liked for being crisper, with more grain in them.
- On black sand, two missed the blackness: "more mud than lava". **After the last round I made it a little less brown and the mirror cheaper; no stranger has seen that.**

## What it costs

Sums and texture reads at a dot of ground, by the branches truly taken. Counts, not frames.

| Place | Eye | Sums 635 | Sums now | Reads 635 | Reads now |
|---|---|---|---|---|---|
| pale beach | 0.5 / 2 / 10 m | 4,263 / 3,844 / 3,202 | 4,213 / 3,758 / 3,146 | 48.9 / 46.9 / 40.7 | 49.7 / 46.9 / 40.7 |
| black beach | 0.5 / 2 / 10 m | 4,523 / 4,124 / 3,669 | 4,421 / 4,029 / 3,603 | 49.8 / 48.4 / 44.6 | 50.2 / 48.3 / 44.6 |
| river mouth | 2 / 1 m | 4,092 / 3,983 | 4,070 / 3,985 | 18.0 / 18.4 | 18.0 / 18.3 |
| shingle | landing | 3,965 | 3,943 | 13.8 | 13.8 |

One eye is 2 sums over. Reads rise by up to 0.8 at 0.5 m, where the grain shows. No shader word was added, so no form more.

**Half the memory (16.8 MB)** is each of the six squares at 724 dots a side in place of 1,024. Sand, grain and dents look the same. The thinnest weed stalks break into dots at 0.25 m, and small shells soften. I would take it; it is not done here, for it needs the picture drawn at a side that is no power of two, which its waves are not made for.

## What is not right yet

1. **Not seen in Unity, nor timed.** All pictures are the benches'.
2. The wet bank from 1 m: still soft, and its ripples even.
3. Black sand has no sparkle, and under a low sun it is nearly black.
4. The grain is still coarse for sand (1 to 3 mm) and has blended away some 1.5 m off.
5. Old faults at the river's mouth, seen by every stranger and untouched: a straight blurred edge between river and bank, a hard line where the wet sand ends, and three pale flat chips of sand on that line (in 635 and before it too).
6. Footprints are still stamped ovals.

## The photographs

**There is none beside the black sand, which the brief asked for.** Wikimedia Commons let its pages be read, but its picture server answered the program with a refusal (429, too many requests), so I stopped. The colour is from knowledge, not from a photograph. To set beside `2-black-sand.jpg` by hand:

- [Black sand in Waihi Beach Reserve 01](https://commons.wikimedia.org/wiki/File:Black_sand_in_Waihi_Beach_Reserve_01.jpg), Krzysztof Golik, CC BY-SA 4.0
- [Close-up of black sand, Punaluʻu](https://commons.wikimedia.org/wiki/File:2021-10-09_16_56_23_Close-up_view_of_black_sand_on_Punalu%CA%BBu_Black_Sand_Beach_in_Punalu%CA%BBu,_Hawaii_County,_Hawaii.jpg), Famartin, CC BY-SA 4.0
- [Playa El Bollullo 1](https://commons.wikimedia.org/wiki/File:Playa_El_Bollullo_1.jpg), TenSob, CC BY 4.0

## Checked

`LandingSandTests`, `BeachSandsTests` and the other test classes that read these shaders; all 24 shaders that share these files compile as Unity does it; the full lint ends "no errors".

Draw them again: `node tools/sea-bench/bench.mjs draw --look noon --beach coral --along 0 --inland 9 --up 0.25 --face 90 --pitch -45 --fov 60 --set _BeachLook=1` (black: `--beach black --along -10 --inland 6 --face 62`), and `node tools/ashore-bench/bench.mjs draw 1 valley out/ --river --plants --underfoot --eyes "r1:205:3:2>1:222:0:0,r1:212:-5:1>1:225:-7:0"`.

## Next

1. The curator or the user sets a photograph beside the black sand and says: this brown, or blacker.
2. The river's edge and the pale chips at its mouth: they now spoil that view more than the sand does.
3. The picture at half its memory.
