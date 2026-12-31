# The same grass for a quarter of the sums (brief 605)

**No Unity was here and no frame was timed.** The game's own shader was run on the bench and its work counted. Milliseconds below are the PC's, or reckoned from its numbers and called so.

![Close by, today above and now below](close.jpg)

## In short

1. **97 of every 100 dots worked out for the grass were thrown away.** The cost was looking for blades, not lighting them: at each dot of all eight layers the shader worked out anew how tall and thick the grass is there.
2. **Now that is laid once in a map of the ground** round the eye, made again every six metres walked. The grass reads it.
3. **Four layers are drawn and not eight,** each looking through two depths. Half the triangles, half the draws, half the dots.
4. **In the PC's own view: 27% of the sums and 44% of the reads.** The aim was a third of both: the sums are there, the reads are not.
5. **By eye it is the same grass,** at four hours, on home, a moor and green downs, and in a slow walk of thirty pictures.
6. `-no-grass-map` is today's way. On the bench it is the same to the dot as before this work.

## 1. What it cost

Home's village looking up the path, 10:00, 2560x1440. All numbers are for one dot of the whole picture; the grass lies over 41% of it.

| | times worked out | times kept | sums | reads |
|---|---|---|---|---|
| before the last mend (what the PC measured, 7.7 ms) | 2.62 | 0.18 | 8,729 | 11 |
| `stack/faster-islands` today | 2.62 | 0.18 | 6,578 | 10 |
| **now** | **1.37** | 0.18 | **1,803** | **4.6** |

**The last mend should have won a quarter:** by these counts, some 1.9 of the 7.7 ms. If time follows the sums, the grass costs about 1.6 to 1.8 ms now, some 6 less than the PC measured. That is reckoned, not timed.

By layer, before (8 is the top):

| Layer | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|---|
| worked out | 0.19 | 0.25 | 0.30 | 0.34 | 0.36 | 0.38 | 0.40 | 0.41 |
| kept | 0.04 | 0.05 | 0.04 | 0.03 | 0.02 | 0.01 | 0.00 | 0.00 |
| sums | 768 | 984 | 1,136 | 1,114 | 946 | 745 | 531 | 353 |

By distance:

| | 0 to 4 m | 4 to 10 m | 10 to 24 m |
|---|---|---|---|
| sums before | 2,843 | 3,569 | 167 |
| sums now | 653 | 1,083 | 66 |

So fewer layers far off could win almost nothing: beyond 10 m lies 3% of the cost.

Other places (1280x720, but for the first two rows):

| Place | sums before | now | reads before | now |
|---|---|---|---|---|
| village, looking down | 14,120 | 3,455 | 20 | 7.9 |
| village, across | 2,943 | 984 | 3.8 | 2.1 |
| home's wood | 7,350 | 1,956 | 12 | 6.1 |
| home's hill | 8,302 | 2,033 | 13 | 6.5 |
| moor, 60 m in | 9,237 | 2,340 | 17 | 7.6 |
| moor, 200 m in | 4,161 | 2,071 | 11 | 7.1 |
| green downs, 40 m in | 7,550 | 2,728 | 14 | 8.3 |
| green downs, 200 m in | 7,237 | 2,772 | 11 | 6.9 |

The moor 200 m in gains least: half. Much of its cost is lighting the blades one sees.

## 2. What was tried

Four views at home, the mean of their sums, against 7,703 before:

| Way | sums | Verdict |
|---|---|---|
| the map, eight layers | 1,971 | very near today's picture |
| **the map, four layers of two depths** | **1,924** | **taken**; half the dots and triangles |
| the map, two layers of four depths | 1,909 | wins no more, and the picture drifts |
| the map, and one walk down through all eight within 9 m | 1,948 | wins no more, needs a seam at 9 m |

The other ways of the brief:

- **Depth laid first:** nothing to win. Finding the blade is the cost, and that is what a depth pass would do.
- **From the top down:** already handed over so.
- **Fewer layers far off:** 3% of the cost lies there.
- **Upper layers only where blades are:** the map does it: a dot of the top layer asks one thing and is gone.
- **No grass under what hides it:** the grass is drawn after the huts and rocks, so hidden dots are not worked out.

**Two faults the bench showed, mended:** light in stripes on a steep bank, and grass from behind a stone drawn before it. The lower depth now has its own place for light and for what hides it.

## 3. Is it the same picture

![10 h: today, now, the difference](village-10.jpg)
![The moor, the downs, home's hill and wood](moor-meadow-hill.jpg)

The other hours: [7 h](village-7.jpg), [17 h](village-17.jpg), [22 h](village-22.jpg).

- **Brightness is the same** to 0.1 of 255 in the views at home.
- **Single blades do differ:** in the village ahead 7% of the dots by more than 8 of 255, on the downs up to 18%. The blades stand by a rule so fine that any change to the shader's text moves some of them by a hair. With the rounding held the same in both, the map alone differs at 0.3 to 0.8% of the dots.
- **Walking:** thirty steps of 8 cm. From one picture to the next the grass changes as much as today's (13.14 against 13.09 of 255). No band, no swimming seen. ![The walk](slow-walk.jpg)
- **The map's own dots stay in place** when it is made again, so no blade should change then. A test holds the place, not the picture.
- Strong wind, a fire by night, trodden and burnt ground were each drawn both ways and look the same. The trodden and burnt ground were weak stand-ins. **Rain on the grass was not drawn;** its sums were not touched.
- Low detail (four layers) goes by the map too: 2 draws, 30 to 36% of its sums.

## 4. The other grasses

`TownGrass`, `CapTownGrass` and `TestGroundGrass` are blades of three triangles each with another shader. They do not have this cost, and nothing was changed.

## 5. What is right, what is not, what comes next

**Right:** all 79 assemblies compile, and every form of the shader the game asks for, by both of Unity's compilers. The grass's 16 tests and the 38 of the switches pass; the lint ends "no errors".

**Not right, worst first**
1. Never seen in Unity. The map is drawn there by a path the bench does not have: if it came out upside down, grass would stand on paths and be missing beside them.
2. The reads are at 44%, not a third.
3. The map costs one drawing of 2,048 by 2,048 dots every six metres walked: reckoned at about a millisecond in one frame, not measured. It takes 16 MB for each island one stands on.
4. The grass now writes its own depth. How much a card minds is not known here.
5. The new forms are not in the recording of shaders made ready ahead, so the first sight of grass may stop a little.

**Next:** the five minutes below. If the reads weigh, the sun's shadow on the blades is the next to look at.

## For the PC: five minutes

```
node tools/measure/land/grass-both.mjs out/grass -- SW
```

`SW` is the start file's switches, as in `../four-slow-places/README.md`. It starts the build twice, now and with `-no-grass-map`, and prints a table of frames and the card's ms at the village (twice; the second is the steadier), the wood, the hill and the moor. Pictures lie in `out/grass/now` and `out/grass/before`.

- **Look first** at the path's edges in `now/village.png`: grass where `before` has it, none on the path.
- Then walk ten metres through grass and watch for a jump every six.
