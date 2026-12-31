# The same sea for fewer sums (brief 624)

**No Unity was here and no frame was timed.** Every number was counted by running the game's own shader on the sea bench, or is marked as reckoned. Nothing of this has been seen in Unity.

![Open sea at noon: before, now, and the difference eight times as strong](open-sea-at-noon.jpg)

## In short

1. **A dot of sea costs 34 to 46% fewer sums at seven of the nine places I counted.** The beach falls by 29%, short of the third asked for. Under water nothing was saved.
2. **The picture is the same.** At noon in open sea 558 of 3.7 million dots differ by more than 1 of 255, in a storm none.
3. **One thing does lie elsewhere:** in many places a far whitecap, a wave group or a night spark stands in another spot than before. There are as many of them, and section 3 shows why.
4. **From the masthead and the hill the reads double,** from 31 to 60 a dot. The sums saved there are worth more, but the PC must say by how much.
5. **No form of a shader more, and none fewer.** This needs no new recording by name; the sea's text changed, so the driver makes its forms once anew.

## 1. Where the sums go

For each dot of water, at 1280x720. The bench's own soft shadow is taken out, for the game reads its shadow once.

| Place | Sums before | Sums now | Fewer | Reads before | Reads now |
|---|---|---|---|---|---|
| open sea at noon | 3,151 | **1,926** | 39% | 30 | 23 |
| a beach, from the sand | 3,514 | **2,484** | 29% | 34 | 27 |
| the bay of home | 3,091 | **2,013** | 35% | 34 | 27 |
| down the raft's side | 2,661 | **1,750** | 34% | 22 | 15 |
| night with a moon | 4,431 | **2,707** | 39% | 35 | 35 |
| a storm 6 km off | 4,433 | **2,739** | 38% | 28 | 21 |
| from the masthead, 10 m up | 8,588 | **4,642** | 46% | 31 | 60 |
| from a hill, 40 m up | 8,656 | **4,976** | 43% | 32 | 62 |
| under water, looking up | 926 | 927 | 0 | 14 | 14 |

What each part costs, before and now:

| Part | Noon | Beach | Storm | Night | Masthead |
|---|---|---|---|---|---|
| the water's own colour | 834, **394** | 833, **514** | 862, **524** | 1,001, **569** | 857, **413** |
| foam | 498, **436** | 576, **528** | 892, **797** | 804, **743** | 415, **369** |
| near things mirrored | 494, **352** | 557, **396** | 419, **300** | 487, **348** | 258, **190** |
| wind, weather, shade of clouds | 404, **81** | 316, **84** | 917, **360** | 403, **82** | 409, **108** |
| the sky thrown back | 266, **227** | 278, **239** | 268, **229** | 303, **264** | 252, **213** |
| the waves' slopes | 171, **145** | 171, **146** | 177, **152** | 171, **145** | 2,458, **2,270** |
| noise | 36, **21** | 44, **31** | 348, **33** | 763, **235** | 3,516, **689** |
| the air before it | 166, **20** | 169, **27** | 252, **79** | 204, **59** | 124, **124** |
| what lies below | 104, **83** | 105, **84** | 118, **99** | 104, **83** | 104, **83** |
| surf, and where the sand is wet | 60, **44** | 346, **312** | 60, **44** | 68, **52** | 76, **60** |
| glitter of the sun | 110 | 110 | 110 | 111 | 110 |

**What was worked out and not seen:**

- The colours of sunset, at noon. The day's glitter, by night.
- The colour of murky water, in deep water that then took another colour whole.
- Gusts, cloud and weather anew at each dot, though they change over tens of metres.
- The haze before water so near that there is none to see.
- **At each corner of the sea's mesh, 64 waves, of which 24 on average are drawn there.** There are 182 thousand corners, all worked out each frame. This is not in the tables above.

## 2. What was done

- **What changes slowly is worked out at the mesh's corners** and read between them, only where the corners stand close enough. Farther off each dot works it out as before, and over some metres the one goes over into the other.
- **Noise is read from one picture made once,** 256 by 256 numbers, 128 KB. This is what the web's sea did (611). It is why reads rise from a height, where each of some 13 waves asks for noise twice.
- **What the hour does not show is stepped over.**
- **The mirror of near things** asks for the same places on the screen with half the sums a step, and leaves out steps shorter than a dot and a half.
- **A corner leaves out the waves too short for the mesh there.** By reckoning this spares some 3,000 sums a corner, about 150 for each dot of the whole picture.

**Why the beach is not a third cheaper:** its foam, its surf and the raft's mirror are half of what is left, and each is seen. I found nothing more in them to leave out without changing the picture.

**Why under water nothing fell:** what can be seen is the surface from below, and it already costs half of what open sea at noon costs now.

## 3. The same to the eye

Dots of 3.7 million that differ, at 2560x1440:

| Place | by more than 1 of 255 | by more than 16 | the worst |
|---|---|---|---|
| [open sea at noon](open-sea-at-noon.jpg) | 558 | 37 | 57 |
| [a beach, from the sand](beach-from-the-sand.jpg) | 918 | 155 | 116 |
| [the bay of home](bay-of-home.jpg) | 731 | 367 | 122 |
| [down the raft's side](down-the-rafts-side.jpg) | 370 | 109 | 97 |
| [night with a moon](night-with-moon.jpg) | 25,011 | 474 | 49 |
| [a storm](storm.jpg) | 0 | 0 | 1 |
| [from the masthead](from-the-masthead.jpg) | 2,890 | 319 | 160 |
| [from the hill](from-the-hill.jpg) | 1,225,212 | 14,840 | 168 |
| [under water](under-water.jpg) | 0 | 0 | 0 |

A low sun, a grey sky and a calm were drawn at 1280x720: at most 147 of 921,600 dots differ by more than 1.

**Nearly all of these differences are noise that lies elsewhere.** The picture of noise begins again after 256 cells, so beyond its first square, and west or south of the world's middle, other numbers come up. To prove it I drew the old sea with its noise beginning again in the same way, at 1280x720:

| Dots of 921,600 by more than 1 of 255 | Hill | Beach | Bay | Night | Low sun from 40 m |
|---|---|---|---|---|---|
| against the old sea | 295,242 | 156 | 121 | 7,328 | 196,719 |
| against the old sea with the same noise | 935 | 10 | 9 | 3 | 92 |

Over 400,000 places the old noise and the new have the same mean, spread and share of foam to within a hundredth.

**Does it repeat?** By reckoning, the shortest wave's groups begin again after some 4.7 km, and this pattern has faded out by 4.5 km. I saw no repeat in the pictures from the mast and the hill.

**In motion,** two seconds at 12 pictures a second, sailing ahead, before on the left and now on the right. What the new sea moves that the old one does not:

| | the whole picture changes by, a frame | of that, new | dots by more than 4 of 255 |
|---|---|---|---|
| [open sea](sailing.mp4) | 5.06 of 255 | 0.002 | none in any frame |
| [from the mast](sailing-seen-from-the-mast.mp4) | 7.21 | 0.033 | 36 of 921,600; a whitecap or two |
| [into the bay of home](into-the-bay.mp4) | 6.27 | 0.004 | 72 of 921,600 |

So nothing crawls, and nothing swims where near goes over to far. Not filmed: the storm, the night, the beach, the raft's side and under water.

## 4. For 621, who counts the forms

- **No keyword was added or taken away** in `Sea.shader`. None of your files was touched.
- `Sea.shader` hands on 12 values from corner to dot and had 9; with `SEA_MET` it is 15.
- One picture is new to it, `_SeaNoise`. It uses a sampler that was there.

## What is right, what is not, what comes next

**Right:** all 87 assemblies compile, and the sea's shaders in every pair of keywords. Windows' older compiler takes the everyday form, the fullest one with a storm from a height, and the corners' part. The sea's tests pass with three new ones, and so do the sky's storm and lee tests. The lint ends "no errors".

**Not right, worst first**

1. Never seen in Unity, and no frame was timed.
2. From a height the reads double. If the card is slow at reads and not at sums, the gain there is smaller than 43 to 46%.
3. The beach falls by 29% and not by a third.
4. Under water costs what it did. The haze laid over the whole picture there was not counted.
5. The fullest form takes the older compiler 137 s for Windows here, under Wine. I could not time the old one beside it.

**Next**

| | What it would give |
|---|---|
| 1. To know, before a dot is worked out, that nothing solid stands near: no search for a mirror in open sea | some 300 sums and 14 reads a dot of open sea |
| 2. The two noises of a wave from one read, which moves the wave groups about | 13 of 60 reads from a height |
| 3. Fewer corners in the sea's mesh far off | not counted; needs an eye on the horizon |

## For the PC: five minutes

`SW` is the start file's switches, as in [an earlier report](../home-and-bay/README.md). Build first.

`node tools/measure/land/home-try.mjs tools/measure/land/tries/the-sea.isle.txt out/sea -- SW`

- **Read:** the seven `FPS` lines (open, mast, side, bay, aloft, night, below) and the card's ms on each.
- **For a before:** the same with `--build <the Boat.exe of brief 614>` ahead of `--`, into `out/sea-before`.
- **I could not try these seven places without the game.** If one looks at land or stands in it, move it in the file; each line is an eye and what it looks at.
- **By eye:** climb the mast and look along the horizon for whitecaps in rows. Sail out of the bay and watch the water some 100 to 150 m off for an edge that goes along with the raft.
