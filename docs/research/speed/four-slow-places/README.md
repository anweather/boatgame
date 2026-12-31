# The four slow places (brief 582)

**No Unity was here and no frame was timed.** What is said to be counted was worked out by running the game's own code and shaders; every "frames a second" is the PC's.
None of this has been seen in Unity, and **I cannot say whether home now reaches 120**. The five minutes at the end answer it.

![How often each dot is worked out, before and now](how-often-a-dot-is-worked-out.jpg)

## In short

1. **The game worked out many dots that a wall then covered.** Now what hides is laid first. In the great hall 5.1 million dots are worked out and not 12.3, in the middle of the village 4.1 and not 5.8. By the count the picture has the same thing at every one of its points.
2. **Every dot of a house looked in the sun's shadow twice and threw one answer away.** Now it looks once: 16 looks in full sun and not 32.
3. **The castle town throws its shade in 79 draws at the market and not 594**, and keeps 159 MB of its shapes in memory and not 433.
4. **Which piece took home from under 8 ms to 16 is not proved.** The old number was measured from the dock and never in the middle of the village by day, so it may not be a loss at all. The best suspect for the castle's fall is the dark places: they cost next to nothing by my count, yet each slow place lies beside one.
5. **Two things that held the game's own thread are gone.** The long stops themselves are likely the graphics driver meeting new things for the first time, and only the PC can cure that.

## 1. What the picture costs, and what of it is new

Middle of home's village, 10:30, 2560x1440, the triangles handed over:

| | develop, 24 December | develop today | this build before my work |
|---|---|---|---|
| houses, thousand triangles | 558 | 515 | 515 |
| houses, draws | 37, twice over | the same | the same |
| the sun's shadow, thousand triangles | 1,081 | 1,027 | 1,027 (124 draws) |
| dots of houses worked out, thousand | 6,096 | not counted | 5,797 |

- **The shapes did not grow.** With all the start file's switches on, nothing in this table changes. They were counted all together, not one by one: all together they change nothing here, so none of them can have added triangles.
- **The older "under 8 ms"** is of two other views: the dock's head by day (7.2 ms) and this place at night (159 frames).
- **The castle did get slower.** The same PC gave the market 155 frames on 29 December and 78 a day later, and the bay 187 and then 113. The castle island's village, with no dark place beside it, kept 209 with the same switches.
- **The dark places** (`-dark-places`) switch every house's shader to another form within some 25 m of a dark room: all of home, the market (the inn), the bay (the ship's own hold). By count that form costs 0.6% more. Either the card feels something no count shows, or the cause is elsewhere. One start without the switch tells.
- **The sea with `-find-the-way`** costs 43% more a dot near a current, by count. That holds at home's shore but not at the castle's bay, so it does not explain the bay.
- **Below 72 frames the clouds cost some 2.9 ms more**, for they are then worked out more often. Getting past 72 gives that back as well.

| Proved by counting | Only the PC can say |
|---|---|
| triangles, draws, dots worked out, looks in the shadow | how many ms each is worth |
| the picture's points show the same thing | that Unity draws it without a flaw |
| the switches add no triangles at home | whether the dark places cost more than they count |
| the bay's extra is not the currents' sea | what the bay's extra is |

## 2 and 3. What was mended

| Place | dots worked out, thousand | shadow draws | besides |
|---|---|---|---|
| Home, toward the dock | 5,797 to 4,113 | as before | one look in the sun's shadow and not two |
| Home, looking back | 6,407 to 3,824 | as before | the same |
| The market | 4,618 to 3,534 | 594 to 79 | the same |
| The great hall | 12,330 to 5,062 | 290 to 65 | where the dark lets no sun in, no look in its shadow at all |
| The bay | 517 to 422 | | the town is only 4% of this picture, so little is won here |

**What the hall asked of the card:** its walls, panels, tables and straw were painted over each other three times and more, and each time the sun's shadow was asked for in a room no sun reaches.

**The same picture:** home by the bench at 2560x1440, before and now. At noon two dots differ by more than 1 of 255, the worst by 2. In a low sun 35 do, the worst by 4. No person, flame or plant was taken away.

![Home by the fire at noon, before and now](home-by-the-fire-at-noon.jpg)
![Home by the dock in a low sun, before and now](home-by-the-dock-in-a-low-sun.jpg)

The castle has no such pair: its faces are now kept with rounded numbers, and that they look the same is by the rounding and the count, not by a picture.

## 4. Memory

| | Before | Now |
|---|---|---|
| the castle town's shapes, kept (`CastlePieces`, now `CastleFacesKept`) | 433 MB | 159 MB |
| the same, at its most while it is made | 684 MB | 411 MB |
| home's joined rocks, ground and village: second copies of meshes | most of the 587 MB | gone, if the card passes a try at the start |
| home, while it is made (from `perf/memory-at-start`, joined here) | 424 MB | 304 MB |

- Of the castle's 159 MB, some 40 (`laidBy`) serve only to light its rooms again if one comes back. The rest is each face once.
- **The 2.5 GB was partly rubbish not yet cleared:** making that island throws away some 2.2 GB. The bench now says what is held and what only waits to be cleared.
- **Still kept:** the castle town's island itself, 131 MB raised (loose things underfoot 19, holes in the ground 19, rocks 16).

## 5. The long stops

| Where, how long | What was found |
|---|---|
| any place one is carried away from | when home was let go, the game stood still until the workers had finished all they still had in hand of it. **Mended:** it is put out of sight and goes when they are done |
| above the clouds, 1.7 s | the town's colours were each averaged from a whole painting, in one frame: 0.3 to 0.4 s here, longer in Unity. **Mended:** they are written down, and a test holds them. All 53 took 4 s |
| the river's mouth, 2.8 s | nothing of the river's own is over 6 ms on the game's thread; its chemistry world takes 15 ms once. Letting home go (above) may be part of it |
| the cave, 3.3 s | nothing over 30 ms found in what could be run here |

**So the rest is likely the graphics driver.** It makes each shader's form the first time it is drawn, and earlier stops of 1 to 3 s were that. The PC has no recording of these forms at all, and the Mac's knows no river, castle or cave. The log's `STOP` lines say it outright: `render` large means the driver, `update` large means us.

## What is right, what is not, what comes next

**Right:** all 87 assemblies compile; the changed shaders pass Unity's newer compiler. The tests of what was touched pass (not the whole set), a changed shader takes the older compiler no longer than before, and the lint ends "no errors".

**Not right, worst first**
1. Never seen in Unity. The new laying of depth, the castle's joined shade and the lists written on the card can each fail in a way no count shows.
2. Whether home reaches 120 is open.
3. The bay is hardly helped.
4. Unity's older compiler refuses one form of the houses' shader (`X4510`, too many textures), the one with every kind of texture on at once. It refused the same one before my work, and I left it.
5. The cave's stop is not explained.

**Next:** the five minutes below; then a recording of the shaders' forms on the PC; then, if the dark places are guilty, a form of the houses' shader for standing beside one and not in it.

## For the PC: five minutes

Build first. `SW` is the start file's switches: `-land-first -life-first -gravel-streams -river-to-follow -worn-valley -old-land -castle-town -castle-isle -dark-places -city-clothes -leading-marks -between-two -find-the-way -asks-that-send -sea-lion -high-clouds -clear-evening -no-stripes`.

| | Command | Before | Look at |
|---|---|---|---|
| 1 | `node tools/measure/land/home-try.mjs tools/measure/land/tries/four-slow-home.isle.txt out/home -- SW` | 55 | `FPS village`, and the card's ms on that line |
| 2 | `node tools/measure/land/home-try.mjs four-slow-castle.isle.txt out/castle -- SW` (the file is among the tries of the play build's branch alone, as the castle is) | market 78, after dark 103, hall 66, bay 113 | the four `FPS` lines and their pictures |
| 3 | 1 again, `SW` without `-dark-places` | | if the card falls by much more than a tenth, the dark places are guilty |

- If 2 says the town "does NOT stand near", take its place from the log's line `CASTLE world 1: the castle town at ...` and write it in the file's second line.
- With a minute left: 1 again with `-no-depth-first` added says what laying depth first is worth.
- In the log: `JOINED meshes keep no copy in main memory`, or that they stay readable; `CASTLE laid ... MB of faces kept`; every `STOP`.
- By eye: holes or flicker in walls, home's far rocks and ground, the castle's shadows.
