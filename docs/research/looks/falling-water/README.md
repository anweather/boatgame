# Falling water that breaks up (620)

Behind `-torn-falls`, off by default. 2026-12-30. Eleven rounds beside a photograph.
**Nobody has opened this in Unity, and no frame rate is measured.** The water moves on the page `falling-water`, drawn by the game's own shader: https://claude.ai/artifact/9d7VEJCvuiE5p2g1zFanSj (private).

## Look at these

![](1-beside-the-photograph.jpg)
![](3-in-the-games-own-valley.jpg)
![](4-near-far-and-light.jpg)
![](2-the-rounds.jpg)

## What it is now

- **Lumps, threads and drops**, where there were streaks. They ride down with the water and are torn anew about every 0.4 seconds, so nothing is pulled long.
- **Curtains unlike each other**: a heavy one, thin ones, near gaps with a few drops. Each drifts to the side and thickens or thins on its way down.
- **The lip** is clear and dark in places and broken white in others. The foot goes into mist.
- **Colour**: cream where it is thin, amber where it is thick, on islands with peat (moor most, then mangrove and pines, then jungle). Clear on ice, rock and the Valley Isle.

## Measured

How many times longer than wide the bright shapes are, from the picture's own correlation down and across. All rounds in the photograph's light, the same box of water.

| | 5 cm | 20 cm | 80 cm | light in single dots |
|---|---|---|---|---|
| **The photograph** | 1.4 | 1.1 | 1.5 | 40% |
| Before | 0.5 | 0.6 | 0.8 | 57% |
| 612 | 10.7 | 6.9 | 6.9 | 34% |
| Round 1 | 1.0 | 1.3 | 1.7 | 39% |
| Round 2 | 1.0 | 1.2 | 6.8 | 28% |
| Round 3 | 1.1 | 1.2 | 6.4 | 40% |
| Round 4 | 1.1 | 1.3 | 6.5 | 41% |
| Round 5 | 1.3 | 1.5 | 2.9 | 33% |
| Round 6 | 1.2 | 1.5 | 6.4 | 38% |
| Round 7 | 1.2 | 1.4 | 6.2 | 35% |
| Round 8 | 1.3 | 1.6 | 7.2 | 35% |
| Round 9 | 1.3 | 1.5 | 6.6 | 50% |
| Round 10 | 1.3 | 1.6 | 5.8 | 47% |
| **Round 11** | 1.3 | 1.3 | 5.2 | 47% |

- At 80 cm the number sees whole curtains, which run from lip to foot. The photograph's own parts, taken one at a time, give 2.5 to 19 there, so it says little.
- **In motion** (24 frames at 1/60 s, the 5 m fall): the shapes go 3.5 m/s at 0.6 m down and 13 at 4.4 m, faster at every step. The lower ones read some 40% over a stone's fall, most of it because the water there is nearer the eye. 612's slowed to 3.5 at the foot.
  Not looked for by eye over two seconds: pulses, and a pattern that repeats.

## The strangers

Two a round for rounds 4, 6, 9, 10 and 11, one for 7 and 8, each shown the drawn water and the photograph, unmarked. Two more saw the drawn fall alone, at rounds 7 and 8, and gave it 5 of 10.
- Of 612: "smooth, stringy, white painted **streaks**".
- Of round 11 neither says streaks: "torn white paper, speckled", "blotchy, speckled, flat, spongy".
- **All of them still know the photograph**, 90 sure at round 11, 95 at round 4.

## What it costs

Counted, not timed, before the tall narrow fall of the valley. Sums and picture reads for every dot of the picture.

| From | Before | 612 | Now |
|---|---|---|---|
| 3 m | 298 and 4.0 | 469 and 4.4 | 422 and 8.8 |
| 5 m | 119 and 1.6 | 183 and 1.7 | 166 and 3.5 |
| 10 m | 33 and 0.4 | 48 and 0.5 | 44 and 0.9 |
| 40 m | 2.3 and 0.03 | 2.1 and 0.03 | 2.6 and 0.05 |

- **At 5 m a tenth fewer sums than 612, but twice the reads.** 1.4 times the sums of before.
- **From 40 m on it is not less, as was asked, but a little more**: 2.6 against 2.1. At that size it is hardly anything.
- The picture is 256 by 256 and takes about 160 ms to make, once, on a worker. Until it is there, a fall is faint.
- With the switch off nothing of it is made or compiled in.

## What is not right, worst first

1. No frame rate, and never seen in Unity. The doubled reads are the thing to look at.
2. One grain everywhere: the photograph has long ropes, lace, single drops and haze side by side; ours is mostly one net of lumps and holes. Every stranger puts this first or second.
3. The heavy curtain is a flat strip with rather straight sides. It has no folds or shadow, and throws no strands off its edge.
4. Too few half-tones: cream or dark, with little see-through water between.
5. The amber is weaker than the photograph's.
6. The thin fall's clear lip is a hand too deep and reads as a grey cap on the page.
7. A narrow fall still hangs a little over the rock at its sides.
8. The page's rock, grass and pool are stand-ins, and at 40 and 150 m its hill shows an edge. Judge only the water there.
9. From the lip of the highest fall one looks along the water and sees it as a flat skin.

## What comes next

- The PC: `-river-to-follow -worn-valley -torn-falls`; the frame rate 5 m from the falls at 112:158 and 0:-1018.
- If the reads are too dear: leave the small lumps out from 10 m on, which saves two reads a dot.
- Then the ropes: a few real strands of their own along the heavy curtain's edge, for faults 2 and 3 together.

## The photographs

- "Sgwd yr Eira waterfall, Brecon Beacons National Park", Tomrobsonphoto, Wikimedia Commons, CC BY-SA 4.0, cropped. `1-beside-the-photograph.jpg` is under the same licence. It is the copy from 597's picture, 960 dots wide; Commons turned the search for the original away (too many requests).
- Burney Falls, California, and Sioux Falls, South Dakota, Carol M. Highsmith, Library of Congress, no known restrictions, cropped. They are on the page; they were not measured.
- No film of a real fall was found or looked for beyond these.

## Checks

Passed on the last state: torn falls 11, the river to follow and island rivers with them. All 87 assemblies compile, and the shader for Direct3D 11 and Metal. All 17 shaders of the page draw by Windows' own compiler under Wine. Lint: no errors.

## To do it again

    node tools/falling-water/make.mjs --with-now            the page with what stands in unity/ as one more round (--page: the shader alone)
    node tools/falling-water/shot.mjs <folder> now/wide/photo/soft
    python3 tools/falling-water/measure.py 33 <folder>/now-wide-photo-soft.png:190,90,590,430
    node tools/falling-water/make.mjs --keep r12            keeps it as a round (name it in rounds/order.json)
    node tools/falling-water/windows.mjs                    needs tools/walk-page/windows.mjs of feature/walk-page-third
