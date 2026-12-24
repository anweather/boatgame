# What a storm near costs a weak card (#1647, brief 398)

Counted without a card, at the bench's `storm-near` (15:30, a storm of 0.75 at 14 km, high veils). Sums and texture reads by the branches truly taken: `sky-bench/bench.mjs draw --sums`, `sea-bench/bench.mjs draw --count`.
**No millisecond here is timed or reckoned.** A sum in the clouds' march costs a card more than one on the sand (its rays differ from dot to dot and wait for their reads), so the beach's 0.002 ms a sum does not hold for it. The Mac has to say.

## Where it goes, for one dot of the screen, worst first

| | 0.0.13 | everything new, before | now | how sure |
|---|---|---|---|---|
| **the clouds' march, full clouds** | 1,948 (49 reads) | 6,486 (79) | **4,805 (73)** | counted; sure |
| **the clouds' march, light clouds** | 0.0.13 had none | 1,067 (14) | **780 (12)** | counted; sure |
| the sky | 3,240 (51) | 1,775 (23) | 939 (15), brief 388's mend | counted; sure |
| the sea, 28% of the picture | not counted; today's old look 1,226 (17) | 1,407 (12) | the same | counted; the sea of 0.0.13 itself was not |
| the clouds' shade on the sea | 93 (2) | 165 (2) | 116 (2) | counted; sure |
| laying the clouds together | 76 (6) | 70 (3) | the same | counted; sure |

One ray of the march: 67,699 sums before, 49,535 now; with full clouds 103,018 and 76,320; 30,943 in 0.0.13.

**Which clouds did the Mac's 81.2 have?** With the light ones, which a Mac takes by itself unless a detail is given on the command line, the sky and sea of today take fewer sums than 0.0.13's, and the count does not explain twice the time.
With the full ones the march alone takes 4,500 sums a dot more than 0.0.13's, and does. So look at that first: `-clouds-light` against none, at `storm-near`.

Read in the code, not counted:

- Passes over the whole screen: the storm's grade and the tone curve. 0.0.13 had both.
- Sun's shadow squares: four of 4096 where 0.0.13 had two of 2048 (from the beach's report); this view is open sea, so little stands in them.
- Triangles and draws were not counted: nothing of a land is near.

## The first suspicions

| | |
|---|---|
| lightning asked for when there is none | no: it is compiled in only while it can show |
| the overcast and the storm both marched | yes, but each where it is: the storm's own body hides nothing of the overcast before it |
| spray and foam in a gale | no: this view's wind is 2 |
| rain | yes: 24 steps a ray asked for it, also where none can land. Mended |
| the storm's march | yes, but not in the storm: **the clear sky beside it cost as much a ray as the thick overcast**, and the storm's dark middle the least |

## What was mended

| what a ray no longer does | sums a ray after it |
|---|---|
| ask at each step for the clouds of four islands when none can be met on its way, and for four storms when there is one | 62,217 |
| work out a fair heap beside a storm by the storm's long way (decks, towers, rain sheets) and throw that away | 55,254 |
| ask for the islands one by one | 54,415 |
| work out a storm's own measures at each look, its body twice, its shelf where none hangs | 53,119 |
| look for rain where the weather's map has none within reach | 50,789 |
| go through the rest of a storm's sums where its body is out of reach | 49,535 |

It helps every sky, for the march is one:

| sums a ray, light clouds | before | now | most a dot of the picture moved, of 255 |
|---|---|---|---|
| storm at 14 km | 67,699 | 49,535 | 1 |
| the same at night | 65,432 | 42,863 | 1 |
| a great storm at 12 km | 44,765 | 33,634 | 2, at eight dots |
| a storm at 5 km | 36,377 | 29,393 | 1 |
| a storm at sunset | 45,549 | 35,320 | 1 |
| under a storm | 41,317 | 37,164 | 0 |
| a seed's own weather | 71,176 | 62,800 | 1 |
| near home, fair | 27,871 | 22,806 | 0 |
| fair sea | 28,270 | 24,046 | 0 |
| over the clouds at sunset | 63,376 | 53,987 | 0 |
| every look off, storm at 14 km | 23,910 | 19,833 | 0 |

Also the same: with lightning, and as the sea's reflection marches it (0 at both). 640x360, 16 frames, before and after beside each other on this machine's software driver.

## The clouds that do not wait

`look/1647-together-again` marches several places at once, so a ray at 14 km from a storm waits 129 times for 575, but reads 1,419 for 820. It is **not in the game**: it was taken out again on 2026-12-24 (fba7276ea), and five of its six forms still take the older compiler over a minute on the machine that timed them.
So this began from the game's march. The mends are in what both marches share or in what that one wrote anew: if it comes in, the islands, the fair heaps, the storm's measures and the rain's question have to be laid into `HeapsTogether.hlsl` too, and the two branches will conflict in `SkyCommon.hlsl`, `StormAfar.hlsl`, `StormBody.hlsl` and `StormRain.hlsl`.

## Left

- The overcast before the storm is now the dearest: 91,000 sums a ray where it is thickest, for every look asks the density again at up to six places toward the sun. Stopping early where the light is all gone moved dots by up to 21 of 255 near home, so it was not done.
- Light clouds for a weak card are already the middle detail there; whether the storm looks well enough with them is the user's to see.
