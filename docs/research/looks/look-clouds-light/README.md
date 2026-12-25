# Clouds light enough for a Mac (#1647)

Each step is one commit on `look/clouds-light` that can be measured by itself. Nothing here was timed: there is no Mac and no graphics card where it was
made. What is given is the work a ray does, counted by the sky bench (`tools/sky-bench/light.mjs`), and how far each picture moved.

The sheets hold before, after and the difference eight times over, at 1280x720, for ten views: the eight asked for, and sunset with every look off and a
storm with every look on.

## Step 1: each look a compiled variant

A look that is off is no longer skipped by a number; the compiler leaves it out. Nine variants, one keyword at a time: none, the fluff alone, a low sun's
light (gold and rim) alone, the sea of cloud alone, the combed wisps alone, the afterglow alone, the heaps (fluff, gold and rim), any mix over whole fluff,
any other mix. The trace, the haze line and the sky each have the nine, the clouds' shadow six, the pass that lays the clouds over the sea four.

Never used together: the sea of cloud's own cloud shapes and whole fluff (the fluff shapes every cloud then), so the variant for all looks leaves those
shapes out. In a mix, a look not asked for is still skipped by its number, so measure a single look, the heaps, all, or none.

The compiled trace with every look off is 13,911 instructions and 318 texture reads against 25,925 and 480 before; with all on 25,478 and 472.

The picture: the same to the byte in eight of the ten views; at noon and at sunset with every look off 2 pixels of 921,600 differ by 1 of 255, rounding as
the compiler orders the sums anew. Sheet: `step1-variants.jpg`.

## Step 2: fewer steps through empty air

Before, only a ray over every cloud of its place was let go on without a look, and the thin sheet at 5,000 m held that roof up over every sky: a noon ray
asked for the whole density all the way from the low clouds' tops at 3,000 m to 5,000. Now a step asks nothing of the clouds

- over the low clouds' tops and out of the thin sheet's 350 m (the ceilings map has a third channel, the low tops alone);
- past the highest cloud anywhere, where the ray simply ends (`_CloudRoof`);
- between the heaps, where a new map says none can stand in air as damp as it is there, or none so high (`CloudNeeds.cs`, made once on a worker in about a
  second from the clouds' own noise; the ceilings' fourth channel is the dampest air near). One read clears up to 420 m with the looks off, 940 with the fluff;
- over a whole overcast, which ends 1,260 m up.

The steps stay exactly where they were, so the same cloud is met at the same places: only steps that are sure to find nothing are taken without a read.
"Steps" below counts those that read something. The march already stopped once 1 per cent of the light was left, and still does.

Rays under a storm or thick rain gain nothing: there the map stays silent, and such rays are short but for those along the horizon.

| view | steps a ray, mean (worst) | looks at the cloud, mean (worst) | texture reads of the march, mean (worst) |
|---|---|---|---|
| all-noon | 108 (220) to 72 (219) | 107 (220) to 54 (207) | 1172 (3477) to 777 (3048) |
| all-sunset | 93 (220) to 70 (215) | 92 (220) to 59 (209) | 1324 (5043) to 1106 (4592) |
| all-overcast | 33 (220) to 26 (136) | 32 (220) to 23 (94) | 516 (1610) to 509 (1512) |
| all-above | 148 (220) to 70 (162) | 148 (220) to 51 (153) | 1968 (4702) to 1172 (4209) |
| storm | 20 (220) to 20 (220) | 19 (220) to 19 (220) | 940 (5804) to 940 (5804) |
| noon-off | 109 (220) to 42 (110) | 64 (177) to 30 (79) | 1474 (3985) to 757 (1998) |
| night-off | 86 (220) to 35 (121) | 51 (184) to 28 (93) | 1294 (4171) to 795 (2414) |
| dusk | 94 (220) to 71 (215) | 93 (220) to 59 (207) | 1290 (4779) to 1066 (4569) |
| sunset-off | 89 (220) to 36 (114) | 53 (183) to 28 (93) | 1361 (4196) to 861 (2617) |
| storm-all | 19 (193) to 19 (193) | 19 (192) to 19 (192) | 1351 (7181) to 1351 (7181) |

(Reads of the whole trace, with the air, rain and sun rays, are 220 to 1,150 more a ray; the sun's rays at a low sun are the most of
it, and step 3 cuts them.)

The picture: no pixel of any view moves by more than 1 of 255. Sheet: `step2-clear-air.jpg`.

## Step 3: fewer reads a look

A look at a fair sky's cloud read its textures 19 times before it knew whether anything stood there; now 9 times. Without moving a cloud:

- the slices of the noise it asked for in pairs (how the weather and the sheets are pulled about, the push of the lumps, the kind of cloud, how heavy a
  deck is) lie side by side in two textures of 64 by 64 (`CloudBakes.hlsl`, drawn once by `CloudFields`), one flat read for two in the volume;
- the storm's, the rain sheet's and the towers' numbers are asked only where the ceilings map holds any of them within 11 km;
- the whole map's mean is read only past the map's edge (three or four reads a look, everywhere, for nothing);
- a gathered heap (the fluff) is asked where the heaps stand before how damp the air is, so an empty place costs 3 reads, not 8;
- the rain's march reads one texture a step where the map holds no rain, not nine, and the sun's rays use step 2's test.

Tried and left out: all the wide numbers in one large picture, as `CloudFields` holds the fluff's, 7 reads and not 9. With every look off it moved
0.7 per cent of the noon picture and 1.2 of the sunset by more than 4 of 255, some edges by 90, because the pulls add up. The two small textures hold the noise's own texels and are read with
its own easing, so they are exact.

| view | steps a ray, mean (worst) | looks at the cloud, mean (worst) | texture reads of the march, mean (worst) | of the whole trace |
|---|---|---|---|---|
| all-noon | 72 (219) to 72 (219) | 54 (207) to 54 (207) | 777 (3048) to 614 (2696) | 999 (3274) to 644 (2726) |
| all-sunset | 70 (215) to 70 (215) | 59 (209) to 59 (209) | 1106 (4592) to 963 (4371) | 1716 (5194) to 1330 (4728) |
| all-overcast | 26 (136) to 26 (136) | 23 (94) to 23 (94) | 509 (1512) to 506 (1483) | 731 (1736) to 680 (1659) |
| all-above | 70 (162) to 70 (162) | 51 (153) to 51 (153) | 1172 (4209) to 1013 (3789) | 1292 (4211) to 1050 (3791) |
| storm | 20 (220) to 20 (220) | 19 (220) to 19 (220) | 940 (5804) to 680 (4024) | 1186 (6052) to 878 (4224) |
| noon-off | 42 (110) to 42 (110) | 30 (79) to 30 (79) | 757 (1998) to 439 (1214) | 979 (2220) to 469 (1244) |
| night-off | 35 (121) to 35 (121) | 28 (93) to 28 (93) | 795 (2414) to 453 (1373) | 1017 (2640) to 483 (1407) |
| dusk | 71 (215) to 71 (215) | 59 (207) to 59 (207) | 1066 (4569) to 929 (4354) | 1533 (5030) to 1193 (4611) |
| sunset-off | 36 (114) to 36 (114) | 28 (93) to 28 (93) | 861 (2617) to 503 (1523) | 2005 (3740) to 821 (1822) |
| storm-all | 19 (193) to 19 (193) | 19 (192) to 19 (192) | 1351 (7181) to 1099 (5795) | 1597 (7423) to 1298 (5989) |

The picture: no pixel of any view moves by more than 1 of 255, against step 2 and against the start. Sheet: `step3-baked.jpg`.

## Step 4: the haze line's four marches side by side

The far haze is the sky just over the sea on 256 bearings, each the mean of four marches one after another in one texel. It is now drawn 256 by 4, a march a
texel, and the four are averaged once read back (`FarHaze.DrawnSideBySide`). The work is the same but for the sky behind the clouds, drawn four times and not once; a
texel's depth is a quarter. The sum that lays clouds over the sky is straight in the clouds, so the mean may be taken after it.

The colour of every bearing, in four views: at most 0.0000001 of the light apart. The haze is not in the bench's pictures, so its sheet is the ring itself: `step4-haze-line.png`.

## Step 5: light clouds for weaker machines

On at the menu's low detail, or with `-clouds-light` at any (`CloudsLight.cs`). Unlike steps 1 to 4 it changes the picture.

- A frame traces one pixel in sixteen of the clouds' half-size picture, not one in four: a quarter of the rays. The picture kept stays half size, and is
  gathered over sixteen frames, not four.
- The steps are 1.4 times as long, and a ray looks at the clouds at most 56 times (140 with the eye above them; since 25 December 96 and 240, for the stripes, [broken-clouds](../broken-clouds/README.md)); its steps lengthen past the 28th look, and one that
  runs out inside a cloud takes the rest of it for whole.

Work a ray, step 4 to light; the rays are a quarter as many besides:

| view | steps a ray, mean (worst) | looks at the cloud, mean (worst) | texture reads of the march, mean (worst) | of the whole trace |
|---|---|---|---|---|
| all-noon | 72 (219) to 48 (94) | 54 (207) to 33 (56) | 614 (2696) to 373 (1249) | 644 (2726) to 403 (1281) |
| all-sunset | 70 (215) to 42 (73) | 59 (209) to 35 (56) | 963 (4371) to 608 (2332) | 1330 (4728) to 973 (2695) |
| all-overcast | 26 (136) to 19 (77) | 23 (94) to 16 (45) | 506 (1483) to 360 (927) | 680 (1659) to 534 (1103) |
| all-above | 70 (162) to 59 (153) | 51 (153) to 38 (116) | 1013 (3789) to 770 (2728) | 1050 (3791) to 807 (2730) |
| storm | 20 (220) to 14 (57) | 19 (220) to 13 (56) | 680 (4024) to 489 (1858) | 878 (4224) to 688 (2052) |
| noon-off | 42 (110) to 33 (75) | 30 (79) to 23 (43) | 439 (1214) to 334 (811) | 469 (1244) to 364 (841) |
| night-off | 35 (121) to 28 (69) | 28 (93) to 21 (45) | 453 (1373) to 340 (994) | 483 (1407) to 369 (1024) |
| dusk | 71 (215) to 42 (74) | 59 (207) to 35 (56) | 929 (4354) to 572 (2207) | 1193 (4611) to 836 (2457) |
| sunset-off | 36 (114) to 28 (72) | 28 (93) to 21 (46) | 503 (1523) to 377 (1246) | 821 (1822) to 694 (1558) |
| storm-all | 19 (193) to 13 (57) | 19 (192) to 12 (56) | 1099 (5795) to 768 (2808) | 1298 (5989) to 966 (3002) |

How far the pictures move, of 255 (128 frames gathered, against 48 of the full clouds):

- all-noon: mean 0.781, 99th 13, most 109, over 4 of 255 5.32%
- all-sunset: mean 0.851, 99th 14, most 125, over 4 of 255 7.83%
- all-overcast: mean 0.972, 99th 10, most 33, over 4 of 255 7.39%
- all-above: mean 3.407, 99th 80, most 166, over 4 of 255 15.92%
- storm: mean 0.159, 99th 3, most 33, over 4 of 255 0.61%
- noon-off: mean 1.254, 99th 13, most 51, over 4 of 255 15.22%
- night-off: mean 0.273, 99th 3, most 28, over 4 of 255 0.42%
- dusk: mean 0.612, 99th 12, most 90, over 4 of 255 3.95%
- sunset-off: mean 2.003, 99th 25, most 156, over 4 of 255 19.01%
- storm-all: mean 0.317, 99th 6, most 59, over 4 of 255 1.42%

What the eye sees (`step5-light.jpg`):

- edges are softer and a little speckled at full size, the smallest far puffs fainter;
- a thin place in a storm's cloud can turn grainy (at the top of the storm with every look on);
- from above, a bank of far cloud stands on the skyline that the full clouds do not show. The full march gives out there at its 220th step, today as before this
  work, and the longer steps reach on. It is a fault of the full clouds that light mode happens to miss, and is left as it is.

Not tried, because the bench's eye holds still: how the clouds smear or flicker as the view turns or flies. A new or uncovered cloud takes about a second longer to
settle at 30 frames a second. The Mac should look at that before anyone relies on the setting.

## What to measure first

1. Step 3 with every look off, at sunset and noon: it holds steps 1 and 2 and is where most of the gain should be. If it is under 25 ms, the rest is a bonus.
2. Step 1 alone against the start: it should give back the 22 ms of row t. If it does not, the keyword is not set: look for `SKY_` in the frame debugger.
3. Step 3 with every look on, then 2560x1440, small sizes first.
4. Step 4 at sunset with every look off, where the haze line cost 5 ms.
5. `-clouds-light` last.

## Not checked

Nothing here has been compiled by Unity: no Unity was at hand. The shaders were compiled by dxc only, not by Unity's own compiler nor for Metal, and `Sky.cs`, `CloudFeature.cs`,
`CloudFields.cs` and `SettingsApplied.cs` not at all. Compile first, and see that the clouds come out.
