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
