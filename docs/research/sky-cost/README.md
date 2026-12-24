# What the sky costs a weak card (#1647, brief 388)

Counted without a card, before at 425fef304 and after this branch: `node tools/sky-bench/bench.mjs draw --sums --light --frames 3 --size 320x180`, middle detail, light clouds, the clouds marched a step at a time as develop has them.
Sums and texture reads are those of the branches truly taken. **Nothing here is timed:** the Mac has to say.
The places: the bench's fair sea (15.5 h) and sunset (18.1 h), dusk from the same place (18.5 h), noon under a grey sky (overcast 0.6).

## Before and now

For one dot of a 1920x1080 screen, all of the sky's passes together; what each pass costs in it below.

| sums | fair sea | sunset | dusk | grey noon |
|---|---|---|---|---|
| every look, before | 1,630 | 2,308 | 1,896 | 1,537 |
| **every look, now** | **896** | **1,414** | **1,173** | **800** |
| no look, before | 1,311 | 1,726 | 1,393 | 1,340 |
| no look, now | 720 | 1,035 | 837 | 937 |

| a dot of the pass: sums (reads) | drawn for a dot of the screen | fair sea | sunset | dusk | grey noon |
|---|---|---|---|---|---|
| the skybox, before | 1 where there is sky | 1,678 (25) | 2,783 (41) | 2,372 (32) | 1,687 (25) |
| now | | **663 (14)** | **1,466 (31)** | **1,322 (22)** | **722 (13)** |
| the clouds' trace, before | 1 in 64 | 28,663 (384) | 24,645 (257) | 24,639 (258) | 22,895 (350) |
| now | | **23,065 (379)** | **18,595 (252)** | **18,576 (253)** | **15,019 (235)** |

The rest, sums a dot of the screen: laying the trace into the kept picture 70 to 86, a low sun's rays 157 at sunset, the clouds' shade on the ground about 40, the haze's ring 3.

## Which look, worst first

Before the mends, sums a dot of the screen.

| look | fair sea | sunset | dusk | grey noon | where |
|---|---|---|---|---|---|
| the fluffy heaps (alone, over no look) | 284 | 398 | 275 | 155 | fair sea: half in the trace, half over the whole sky; else mostly the whole sky |
| the afterglow (every look, less it) | 0 | 154 | 152 | 0 | the whole sky, its colours |
| the sea of cloud | 2 | 0 | 0 | 2 | the trace |
| gold, rim, moon's silver, sunset's blue, the fog's drifts | 0 | 0 | 0 | 0 | already skipped where they do not show |
| the combed cirrus | -24 | -23 | -23 | -24 | less than the cirrus it replaces |

**The sums do not explain the Mac's 15 ms.** By its own rate on the beach (0.002 ms a sum) the looks are 0.6 ms of the fair sea, and all that was cut here about 1.5 ms (1.8 at sunset). So most of the 15 is something a count does not see, and the trace is the likeliest place:
the Mac gained 16 ms on the fair sea when the trace became a job of the card and not a drawing, which changed no sum. Its few long rays wait for one read after another, and 32 rays wait for the longest of them. With the fluff a ray reads twice as often as without (384 to 172 on the fair sea).
Those waits are what `look/1647-together-again` goes at.

## What was mended

1. **The skybox** works out only what shows. It had worked out high veils, a rain curtain, the far haze, the low sun's disc and the moon's colours at every dot of every sky, and the sky behind clouds that hide it.
2. **The islands' own clouds**: each step of the march asked all four islands twice, a fifth of the march. Where a ray can meet one is now worked out once.
3. **The rain's march** is left out where the weather map has none for kilometres: under a grey sky 118 reads of 353.
4. **A heap's height** is worked out only where the heap is (3 in the hundred).

**The pictures** are the same to the bit in sixteen skies at 640x360 on the software driver: fair, sunset, dusk, grey, moonlit, starlit, high veils, rain, under a storm, storms 9 and 20 km off, toward the home island, over the clouds, the seed's own weather, and with every look off, fair and with a storm.

## What light detail could leave out

`fewer-looks.jpg`: the fair sea at 1920x1080, a ray of the light clouds looking into cloud at most 56 times (as now), 40 and 28 (`StepsMost` in `CloudsLight.cs`). **Not done: it changes what one sees, so it is the curator's to judge.**

| | fair sea | sunset | grey noon | what one sees |
|---|---|---|---|---|
| 40 looks | 19,352 (320) | 15,267 (211) | 14,864 (234) | the crowns a little thinner and more ragged; beside each other one sees it, alone I would not |
| 28 looks | 14,300 (238) | 11,349 (161) | 14,419 (227) | holes in the crowns, a small cloud gone; too much |
| 4 places toward the sun, not 6, but under an overcast | 21,688 (342) | 18,471 (249) | the same | small shifts of the shade; too little gained |

## Where the clouds are going

This branch is cut from develop and not from `look/1647-together-again`, for that march is not in develop and five of its six forms still take Unity's older compiler over a minute. It is where the clouds go: it goes at the waits, which these mends do not.
The skybox's mends serve both. The islands' clouds and the rain are written anew in that march and need the same two mends there; its bench files clash with develop's.

## Unity's older compiler

Under Wine on the cloud machine, seconds of one processor, whose pace swings by a fifth. No form fails.

| form, every look | develop | this branch |
|---|---|---|
| the trace, a step at a time | 104 | 100 |
| a low sun's rays | 35 | 36 |
| the skybox marching by itself (the reflection) | 138 | 144 |
| the skybox with the kept clouds | 2.7 | 2.8 |

Its rule that no form may take over a minute is broken by develop's march already; these mends neither help nor hurt it.
