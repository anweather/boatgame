# What low detail costs against 0.0.13 (#1647, brief 409)

Counted without a card, on 2026-12-24, for the PC's own measure: 2560x1440 drawn at 75% (2.07 million dots) and spread over 3.69 million. Sums are those of the branches truly taken
(`node tools/sea-bench/bench.mjs draw --count --detail 0`), at 960x540 of the same view. 0.0.13's sea is its own `Sea.shader` in the same bench, with no look on. **Nothing here is timed.**
A card's milliseconds follow the sums only roughly; the PC's 0.8 to 1.4 ms for the torn foam were some 2,860 million sums, so 1,000 million are some 0.3 to 0.5 ms there.

The three cities: [three-cities](three-cities/README.md).

## Where the difference lay

| million sums a frame | 0.0.13 | this morning | READY (`perf/the-torn-foam`) | the choice (`perf/the-torn-foam-low`) |
|---|---|---|---|---|
| the sea's dots, a fair sea | 4,840 | 4,690 | 4,050 | 3,760 |
| laying the foam, a step | 2,630 | 5,910 | 820 | 820, half as often at 60 frames a second |
| spreading the picture | about 0 | 2,650 | 2,650 | about 0 |
| **these three, a fair sea** | **7,470** | **13,250** | **7,520** | **4,580** |
| looking down | 10,680 | 16,430 | 9,900 | 6,700 |
| a gale | 6,910 | not counted whole | 9,750 | 6,690 |
| a storm | 7,150 | not counted whole | 11,510 | 7,870 |
| from a hill, 60 m up | 7,610 | not counted whole | 14,540 | 10,880 |

1. **Laying the torn foam**, not drawing it, was what `-not foam-torn` saved: the sea's dots are dearer with the older foam (4,933 sums, 52 reads) than with the torn (4,525, 39).
2. **Spreading the small picture** has no switch and is likely most of the 0.7 to 1.1 ms (by the same rate it is 0.7 to 1.3): 0.0.13 stretched it as it was handed to the screen; since the ladder of sizes it goes through URP's FSR, 619 sums and 12 reads, then 99 and 5, at every one of the
   3.69 million dots of the screen, whatever is in view.
3. The other passes 0.0.13 did not have are small: our tone curve up to 192 sums a dot under a low sun (up to 400 million) and far fewer by day, the storm's grade 49 in a storm alone (100 million). The first drawing of depth is
   already out at low detail (`ShadeByDetail`). The edge filter (FXAA), new at low too, could not be counted here.

The sky was not counted against 0.0.13; its own list is `../sky-cost/README.md`.

## Each look's price at low, so that one can choose

| what low could leave out | saves | what one sees | in the choice |
|---|---|---|---|
| the sharpening spread (FSR), for a plain one | 2,650 million a frame, always | a little softer everywhere, as 0.0.13 was | **yes, a commit of its own** |
| the light in thin crests | 270 to 290 sums a dot of every sea | a few turquoise tops less; 3 dots in 1,000 differ | **yes** |
| two of the far whitecaps' three grids | 150 in a gale, 180 in a storm, 500 to 650 from a hill | other caps, a quarter less white from a hill | **yes** |
| the lanes a storm's foam is blown along | 470 in a storm, else 0 | hardly anything | **yes** |
| the foam laid 40 times a second at most, not 75 | half of 820 million at 60 frames a second, nothing at 30 | nothing found in the sums; to be seen in motion | **yes** |
| all far whitecaps | 170 in a fair sea, 1,050 in a gale, 1,900 in a storm, 3,050 from a hill (before the last mend, which already took 300 to 1,000 of it) | a bald sea past 250 m | no |
| the net in a gale's foam ahead | 390 in a gale | the foam smears | no |
| the threads' wander in a gale | 320 in a gale | other threads, less white | no |
| the chop and the gusts' dark from a height | 490 and 350 from a hill | broad flat water | no |
| things mirrored in the water | 480 and 13 reads near the eye | no raft or shore in the water; 0.0.13 had it | no |

Clear water's second look at the bed was not priced apart. From a hill the sea stays dearer than 0.0.13's: its bent and broken waves are 4 noises and 2 turns a wave.

## The pictures

`fair.jpg`, `gale.jpg`, `storm.jpg`, `hill.jpg`, `beach.jpg`: a cut of the 2560x1440 screen at its own size, low now on the left, the choice on the right. The spread was done by hand after FSR 1's published sums, both sides without the edge
filter; the clouds are the bench's whole ones, not the light ones. The caps differ in place as they are other caps.
