# What the sixth build costs a frame (brief 683)

**No Unity was here and no frame was timed.** Everything is counted by running the game's own code and shaders. Nothing of this has been seen in Unity.

## In short

1. **The sixth build costs what the fifth did, nearly.** At the views counted it hands the card the same triangles and draws. What it adds is small: a denser forest island far off, and some 5% more sums on the valley's cliffs.
2. **The real waste was older than the sixth build, and most of it is gone on this branch:**

| | Before | Now |
|---|---|---|
| Sums for a dot of the valley's cliff | 9,643 | **6,751** |
| Sums for a dot of cliff on two other islands, 20 to 300 m off | 7,768 to 9,506 | **4,225 to 8,260** |
| Sums for a dot of the valley's bank | 6,460 | **4,452** |
| Sums for a dot of ground at home's middle | 5,858 | **5,103** |
| Triangles the valley throws into the sun's shadow | 1.02 to 1.54 million | **0.19 to 0.68 million** |
| Triangles of islands far off, looking back at home | 588 thousand | **83 thousand** |

3. **The picture is the same.** 32 pictures were drawn with the old shaders and the new, by day, in rain and at night. None has more than four dots over 2 of 255; one single dot in the rain is off by 44. The far islands are the exception, and section 2 says by how much.
4. **What I expect:** the valley gains most, about half to one millisecond where a cliff fills the view. Home and the castle town stay about where they were.

## 1. The fifth build beside the sixth

I found no list that names the eight views, so I took nine from the PC's tour and its test files. Thousands of triangles; "picture" is drawn twice, once for depth. Boats, people and animals are not in it.

| View | Picture, 5th | 6th | now | Shadow, 5th and 6th | now | Draws, 5th and 6th | now |
|---|---|---|---|---|---|---|---|
| home, to the dock | 1,362 | 1,351 | 1,351 | 502 | 502 | 743 | 743 |
| home, looking back | 605 | 605 | 605 | 355 | 355 | 313 | 313 |
| home, 21 h | 1,362 | 1,351 | 1,351 | 536 | 535 | 758 | 758 |
| valley, the mouth | 913 | 913 | **794** | 1,144 | **340** | 611 | 650 |
| valley, the lake | 839 | 839 | **701** | 1,018 | **192** | 381 | 419 |
| valley, the falls | 810 | 810 | **598** | 1,537 | **679** | 862 | 871 |
| castle, the market | 712 | 712 | 712 | 533 | 533 | 1,081 | 1,081 |
| castle, the hall | 500 | 499 | 499 | 591 | 591 | 943 | 943 |
| castle, the bay | 762 | 764 | 764 | 42 | 42 | 784 | 784 |

Islands far off, not in the table above:

| Looking from | 5th | 6th | now |
|---|---|---|---|
| home, back | 588 | 588 | **83** |
| the castle's hall | 934 | 990 | **549** |
| the valley's mouth | 127 | 127 | 127 |
| the valley's falls, lake | 55, 32 | 55, 32 | 37, 14 |

**Which piece costs what:**

| Piece | Each frame |
|---|---|
| 656, rock without columns | **+464 sums a dot of the valley's cliff** (9,540 to 10,004), more than won back here. Triangles the same to 2 thousand |
| 660, less held | no more draws; the castle town's faces hold 61 MB where they held 119 |
| 662 and 670, the cliff city's rock | not in these views, **not counted** |
| 665, a city that stands sooner | nothing found at these views; its work is while a city is laid |
| 667, loose rocks | 11 thousand triangles fewer at home; half the sums a dot, by its own report |
| 673 and 678, the sea from high up | the same sums or slightly fewer, by their own reports |
| 674, the forest island | +56 thousand triangles wherever it is in view; now +29 thousand from home |
| 676, the foot of a stone | one read more for a dot of ground at home, no more sums |

**The game's own thread:** the plain rules that can be timed without Unity take the same in both builds: ten villagers 0.22 to 0.24 ms, a ship's sail 0.44 ms, looking for fog 0.17 ms. Unity's own part cannot be seen here.

## 2. Islands far off

- **The forest island was the smallest of it.** Another island 12 km off had 394 thousand triangles for a patch of 231 by 12 dots, and one 30 km off had 274 thousand for 62 by 12.
- Every heavy far island now has up to three coarser shapes beside its own. Which is drawn depends on how large a dot is there, so a spyglass still shows the finer one.
- The forest island is 40 thousand triangles from home, 11 thousand from 22 km, and whole when near.

![](far-islands.jpg)

| Dots of 3.7 million that differ | by more than 2 | more than 16 | the worst | for comparison, sailing a few metres |
|---|---|---|---|---|
| the forest island, 6 km | 376 | 154 | 108 | 153 |
| the heaviest, 12 km | 244 | 26 | 33 | 340 |
| an island 30 km off | 47 | 5 | 28 | 20 |

**This is not within 2 of 255 at every dot.** Single dots along the outline differ. I see no difference by eye at five times the size; nobody else has looked, and I did not film a change-over.

**It costs memory:** over 21 such islands, 148 MB on the card where it was 107. Some 13 of them are in sight at once.

## 3. The waste that was mended

- **The valley's fine ground was one mesh** of 232 thousand triangles, thrown whole into all four shadow squares. It is now cut into squares of 64 m, and what a hill hides is left out. It takes up to some 40 draws more.
- **Cliffs** worked out things that were then multiplied by nothing: the white of birds below 14 m, lichen below 5 m, the wet line above 3.5 m, cracks where none open, grain finer than a dot.
- **The ground** worked out each pebble, straw and leaf in full before asking whether one lies there. By the shore it worked out the whole beach where none of it showed.

![](same-picture.jpg)

**How far to trust the sums.** They count noise too high: the compiler shares work inside it, 117 operations where my count says some 215. I found this by asking Microsoft's compiler, and dropped a rewrite that would have won nothing. The savings above are noise not asked for at all, so they are real, but their size in milliseconds is a guess.

**Found and left:**

| | What it would give | Why not |
|---|---|---|
| Plants near by go into all four shadow squares | 240 thousand triangles at the valley's falls, 25 to 50 elsewhere in the valley | some 130 more calls a frame on the game's own thread; may lose what it wins |
| The castle town takes 666 to 902 draws at the market and hall | not counted | if the PC says its thread is the slow one, this is first |

## 4. What I expect the PC to find, and the order to look in

The milliseconds come from the PC's own number for the grass (7.7 ms for 8,729 sums a dot), halved for doubt. The shadow's share is a guess.

| Order | View | 5th build, by the PC | I expect | If not |
|---|---|---|---|---|
| 1 | `valley-cliff` | not measured so near | the largest gain, 0.5 to 1 ms | the cliff's branches do not pay on a real card |
| 2 | `valley-mouth`, `-lake`, `-falls` | 127 to 148 | 5 to 20 frames more | read the main thread: the new squares are more draws |
| 3 | `village-back` | not measured apart | 1 to 3 frames more | |
| 4 | `village` | 136 | the same, 0 to 3 more | something in the sixth that no count shows |
| 5 | market, hall, bay | 121 to 159 | the same | the same |

`SW` is the switches of start file 1. Build first.

```
node tools/measure/land/home-try.mjs tools/measure/land/tries/sixth-build.isle.txt out/sixth -- SW
node tools/measure/land/home-try.mjs tools/measure/land/tries/four-slow-castle.isle.txt out/castle -- SW
```

- **Wait three minutes after the start before any number is read.** The PC found the fifth build at 56 to 81 frames in that time.
- Read the `FPS` lines and the three ms at each line's end. For a before, add `--build <the Boat.exe>` ahead of `--`.
- **I could not try the valley's four places without the game.** If one stands in a rock, move it in the file.
- **By eye in the valley:** walk along the river and look for gaps in the ground every 64 m, a shadow that stops at a straight line, or ground that vanishes at the picture's edge.
- **By eye at sea:** sail from home toward the forest island and watch for the moment it changes, near 5 km.

## What is right, what is not, what comes next

**Right:** all 88 assemblies compile, and the changed shaders for Windows and the Mac. The lint ends "no errors". Green: the land plan's rock and stone tests (171), the look (265, on the code before the last merge), the light (33), and after it the far shapes (66), the fine ground and 15 of the raised islands' tests. New tests hold the ground's squares and the coarser far shapes.

**Not right, worst first**

1. Never seen in Unity, and no frame was timed.
2. The far islands differ at single dots by more than 2 of 255, and take some 40% more memory each.
3. The coarser far shapes are not used while an island is changing or handing over; it is then drawn whole, as before.
4. The cliff city, its rock and other cities were not counted.
5. A shader's text changed for the ground, the grass and the cliffs, so the graphics driver makes them once anew at the first start. No form was added, so no new recording is needed for this.
6. The whole of the slow island tests was not run.

**Next**

- The PC: the two lines above.
- If the card is still the slow one in the valley: the cliff's noise read from a picture made once, as the sea does it. That moves the pattern, so it needs an eye.
- If the game's own thread is: the castle town's draws.
