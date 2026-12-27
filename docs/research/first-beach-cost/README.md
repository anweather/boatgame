# What the first beach and the surf cost a weak card (#1647, brief 399)

Counted without a card, where the Mac's bench stands (`BenchPlaces`, 10:00, the first morning's veil, everything new on). **No time here is measured: the Mac has to say.**
Sums are those a dot of the whole picture pays: a shader's sums a dot, times the share of the picture it covers. Reckoned at 0.0036 ms a sum at 2560x1440 (`../beach-cost/README.md`: 0.002 at 1920x1080).

## The answer in short

- Three mends with the same picture take 850 sums a dot off the first beach and 1,370 off the surf: **reckoned about 3 ms and 5 ms.** With the sky's branch (`perf/the-skys-looks-on-a-weak-card`) some 2 to 3 ms more.
- **That does not close the gap** (31 ms and 23 ms over 0.0.13). All the new looks' sums together explain about 8 of the 31 ms at the first beach. The rest is not in what a dot works out: see "What to time".
- It is not palms, nor the wreck, nor leaves. The first beach looks out to sea: no palm and no part of the wreck is in the picture. In the surf all plants and things together cover under 2 in the hundred of it.

## Where the sums go, worst first

| sums a dot of the picture | today's older looks | everything new, before | now | how sure |
|---|---|---|---|---|
| **first beach:** the sea (38% of the picture) | 1,480 | 2,390 | **1,890** | counted |
| the clouds' march | 1,590 | 2,030 | 2,030 | counted; the sky branch's |
| the ground (41%, over three quarters of it under water) | 1,200 | 1,730 | **1,380** | counted; before partly added up |
| the sky (53%) | 850 | 1,270 | 550 with the sky's branch | counted |
| the clouds' shade, keeping, the haze | 160 | 170 | 170 | counted |
| **surf:** the sea (50%) | 1,980 | 3,360 | **2,430** | counted |
| the ground (51%, nearly all under water) | 1,610 | 2,230 | **1,800** | counted; before partly added up |
| the clouds' march | not counted | 2,020 | 2,020 | counted |
| the sky (44%) | not counted | 1,070 | 510 with the sky's branch | counted |

0.0.13's own sea was not counted; the first column is today's code with the older looks, which is the nearest. Texture reads a dot: the sea 41 to 32 at the first beach, 45 to 33 in the surf; the ground 44 to 34 and 44 to 37.

| handed to the card, thousand triangles | first beach | surf |
|---|---|---|
| home, 1.4 km off (drawn twice: its depth, then its colour) | 919, of them 546 behind a hill, 247 under two pixels, 84 seen | 297 |
| the cay and all on it | 132 | 170 |
| into the four shadow squares | 485, of them 346 the cay's ground, whole, four times | 526 |

## What was mended

1. **The sand under water** no longer asks how long ago the sea left it (eight noises, five reads, thrown away). The ground 4,600 to 4,012 sums a dot, 4,507 to 3,710 in the surf.
2. **The sea at a beach**, 6,291 to 4,979 and 6,723 to 4,861: the net of foam and the wash's lace only where foam lies, the clouds' shadow read once and not twice, the weather at the eye once a corner,
   the breeze's edge only near it, a cheaper step in the march for mirrored things.
3. **Home's sea floor.** Home is 2.4 km wide now, and its floor lies under 39 and 53 in the hundred of these two pictures, through 40 m of water and more. Most of it the cay's own bed hides. Where the water lets
   under a 250th of its light back it is no longer worked out. This should also help near home's shores, which was not counted. Only in a wind of 2 or less: stirred water shows the floor's paleness.
   Past the last shadow square the ground no longer reads the shadow sixteen times; the bench cannot show that gain.

**The pictures:** thirteen views and two off home's shore (day, low sun, night, a gale, wading, three other beaches, the older looks, a wake, the open sea). In two pictures 18 and 4 dots are 2 of 255 off, no dot more.
On a software driver only; nobody has looked on a card.

## For the user to choose: the red stain by day

![Left as it is now, right without the stain](the-red-stain-by-day.jpg)

Water thick with plankton is stained red-brown by day, as a sign that it will shine at night. How thick it is (`SeaGlow.Thickness`) was to differ from place to place, but nothing sets it, so it is at its most everywhere.
**It takes the turquoise out of the lagoon one wakes by,** left as it is now, right without. Without it the sea is also 300 sums a dot cheaper (5 to 6 in the hundred). Not done: it changes what one sees. The night's shine need not change:
only the stain's share (`SeaGlow.Stain`) would be 0 until something says where the plankton are.

## What to time

The counts leave some 20 ms at the first beach unexplained. Four runs on the Mac of `-bench-views wreck-beach,surf` would say where they are:

- `-nothing-new` at this commit: what the new parts cost, and what has come since 0.0.13 with nothing new on.
- everything new with one sample a pixel: 0.0.13 took one, the pipeline's asset now takes four.
- everything new with two shadow squares of 2048, as 0.0.13 had, for four of 4096.
- `-not home-planted home-village-made broken-cliffs`: home's 919 thousand triangles on the horizon.

## Left

- `FireLight.hlsl` asks each of its eight fires at every dot of ground, lit or not: 150 sums. All shaders share it, so it was not touched.
- The cay's ground is one mesh, sea bed and all, and goes whole into all four shadow squares.
- The tests: the sea's, the sky's, the world's, the people's and the islands' projects pass; of the island maker's only the two classes that read these tools were run (the whole ran out of memory here). Ten tools' tests fail, the same ten as at 26df7cbca.
- The march for mirrored things is 12 to 13 depth reads a dot of sea. Longer steps saved nothing and changed the picture.
