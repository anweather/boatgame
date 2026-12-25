# What a storm near costs a weak card (#1647, brief 398)

Counted without a card, at the bench's `storm-near` (15:30, a storm of 0.75 at 14 km, high veils). Sums and texture reads by the branches truly taken: `sky-bench/bench.mjs draw --sums`, `sea-bench/bench.mjs draw --count`.
**No millisecond here is timed or reckoned.** A sum in the clouds' march costs a card more than one on the sand (its rays differ from dot to dot and wait for their reads), so the beach's 0.002 ms a sum does not hold for it. The Mac has to say.

## Where it goes, for one dot of the screen, worst first

| | 0.0.13 | everything new, before | now | how sure |
|---|---|---|---|---|
| **the clouds' march, full clouds** | 1,948 (49 reads) | 6,486 (79) | **4,705 (73)** | counted; sure |
| **the clouds' march, light clouds** | 0.0.13 had none | 1,067 (14) | **767 (12)** | counted; sure |
| the sky | 3,240 (51) | 1,775 (23) | 939 (15), brief 388's mend | counted; sure |
| the sea, 28% of the picture | not counted; today's old look 1,226 (17) | 1,407 (12) | the same | counted; the sea of 0.0.13 itself was not |
| the clouds' shade on the sea | 93 (2) | 165 (2) | 115 (2) | counted; sure |
| laying the clouds together | 76 (6) | 70 (3) | the same | counted; sure |

One ray of the march: 67,699 sums before, 48,701 now; with full clouds 103,018 and 74,729; 30,943 in 0.0.13.

**Which clouds did the Mac's 81.2 have?** With the light ones, which a Mac takes by itself unless a detail is given on the command line, the sky and sea of today take fewer sums than 0.0.13's, and the count does not explain twice the time.
With the full ones the march alone took 4,500 sums a dot more than 0.0.13's, which fits better; it is a guess until timed, for a card also waits for reads, which no count here shows. So look at that first: `-clouds-light` against none, at `storm-near`.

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

The islands' clouds and the first question about rain were mended at the same hour by `perf/the-skys-looks-on-a-weak-card` (brief 388); its lines are taken here as they stand and mine for the same are out. With them alone a ray near the storm is at 63,807.

| what a ray no longer does beside a storm | |
|---|---|
| work out a fair heap by the storm's long way (decks, towers, rain sheets) and throw that away | `FairFound` |
| work out a storm's body twice at a look, and its trunks, its shelf and its foot where none can reach | `StormBodyAt` |
| sum towers, rain sheets and trunks for the overcast where none stands | `tallHere` |
| read the weather's map eleven times for rain at each step, where the stretch may hold rain and the step cannot | `RainMayLand` |
| ask for four storms when there is one | `StormKept`, `StormMarched` |

It helps every sky, for the march is one. Before is without either branch, now is with both:

| sums a ray, light clouds | before | now | most a dot of the picture moved, of 255 |
|---|---|---|---|
| storm at 14 km | 67,699 | 48,701 | 1 |
| the same, full clouds | 103,018 | 74,729 | 1 |
| the same at night | 65,432 | 42,524 | 1 |
| a great storm at 12 km | 44,765 | 38,738 | 2, at eight dots |
| a storm at 5 km | 36,377 | 31,923 | 1 |
| a storm at sunset | 45,549 | 37,996 | 1 |
| under a storm | 41,317 | 36,802 | 0 |
| a seed's own weather | 71,176 | 63,001 | 1 |
| near home, fair | 27,871 | 22,046 | 0 |
| fair sea | 28,270 | 23,283 | 0 |
| over the clouds at sunset | 63,376 | 53,436 | 0 |
| every look off, storm at 14 km | 23,910 | 18,664 | 0 |

Also the same: with lightning, and as the sea's reflection marches it (0 at both). 640x360, 16 frames, before and after beside each other on this machine's software driver.

**Unity's older compiler** (under Wine) takes the trace's form with every look in 106 s here, 105 before: this machine is slow, and by `look-clouds-compile-fast` the PC takes about two fifths of that. A storm's measures kept from one look to the next would save a ray up to 5,000 sums more, but took that compiler a fifth longer, so it is out.
The sky's branch must come in with its 7096558ee: a041fbfb3 without it does not build for Windows. Both are here.

## The clouds that do not wait

`look/1647-together-again` marches several places at once, so a ray at 14 km from a storm waits 129 times for 575, but reads 1,419 for 820. It is **not in the game**: it was taken out again on 2026-12-24 (fba7276ea), and five of its six forms still take the older compiler over a minute on the machine that timed them.
So this began from the game's march. The mends are in what both marches share or in what that one wrote anew: if it comes in, the fair heaps, the storm's body and the rain's question have to be laid into `HeapsTogether.hlsl` too, and the two branches will conflict in `SkyCommon.hlsl`, `StormAfar.hlsl`, `StormBody.hlsl` and `StormRain.hlsl`.

## Left

- The overcast before the storm is now the dearest: 80,000 sums a ray where it is thickest, for every look asks the density again at up to six places toward the sun. Stopping early where the light is all gone moved dots by up to 21 of 255 near home, so it was not done.
- Light clouds for a weak card are already the middle detail there; whether the storm looks well enough with them is the user's to see.
