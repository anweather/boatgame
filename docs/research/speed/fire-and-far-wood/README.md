# The fire's shade and the far wood (brief 614)

**No Unity was here and no frame was timed.** Every number is counted by running the game's own code and shaders, or read from its code where it says so. Nothing of this has been seen in Unity.

![Home at 21 h: before, now, and the difference eight times as strong](home-at-21.jpg)

## In short

1. **Home's fire throws 118 thousand triangles of the village and not 806.** Standing in its light with it behind you, 87 of 865.
2. **By moonlight the village throws 261 thousand and not 1,074.** The brief did not ask for this. The night's shade was still thrown whole, and it was the larger half of the evening.
3. **The castle's far wood costs 281 sums for each dot of the bay's picture and not 649.** It is the same wood by eye from 100 m to 2.3 km, at noon and in a low sun, and nothing jumps as one sails in. It is not done with cards for groups; section 2 says why.
4. **The path's stones throw about a third less for the sun and half for the fire. The palms were left:** the rule wins nothing there.
5. **The foam's map stops at once where the sea never comes:** a fifth to a quarter of it at home, more inland.
6. **None of this adds a new form of a shader.** The grass's branch adds ten; section 5 lists what the PC must record.

## 1. The evening at home

At 21 h under a full moon, 9 m from the fire, thousand triangles:

| What throws a shade | Fire before | Fire now | Moon before | Moon now |
|---|---|---|---|---|
| the village | 806 | **118** | 1,074 | **261** |
| path stones | 86 | 44 | 89 | 58 |
| the ground | 94 | 94 | 96 | 96 |
| palms | 54 | 54 | 144 | 144 |
| other plants, driftwood, loose rocks | 39 | 39 | 97 | 97 |
| **together** | **1,078** | **349** | **1,500** | **656** |

- **The 1,495 thousand of the last report** was not found again: by this count the fire was handed 1,078 to 1,162.
- **Draws:** the village's for the fire are 97 and were 92. The stones' are 15 for the fire and were 8, and 41 for the moon and were 15.

**How the fire's works.** It stands still and so does the village, so what it meets first is worked out once, in under a second on a worker. The fire then throws a list of its own, and the sun and moon throw theirs. Unity's shadow layers keep the two apart; they change nothing of what is lit.

**The fire's six sides:**

- **Looked at at all:** only the sides that something in the picture lies toward are thrown. With the fire in the picture that is all six. With it behind you it is one to four: 87 thousand and not 118.
- **Kept from frame to frame:** not done. Unity's renderer draws the picture of the lamps' shadows anew each frame, and keeping a side would mean changing its own package. There is less to win now.

**Lamps that move** (the raft's, a torch in the dark) throw what they reach whole, as before. But now only the 10 m squares they reach are thrown whole, and not the whole village.

**The moon** goes by another path each night. Its next hour is found from where it stands, once somebody is within 80 m of the village, and the hour after that before it is needed. Until the first is found (some seconds) all is thrown. The shapes kept for this take 16 MB, by count, and each hour of the moon's path makes some 40 MB of rubbish on a worker, by reckoning.

**The shade is the same to the eye.** Nine pairs at 2560x1440; dots out of 3.7 million that differ:

| | by more than 1 of 255 | by more than 16 | the worst |
|---|---|---|---|
| 19 h | 17 to 243 | 0 | 16 |
| 21 h | 74 to 475 | 0 to 4 | 18 |
| 23 h | 89 to 387 | 0 to 6 | 23 |

Full size: [19 h](home-at-19.jpg), [21 h](home-at-21.jpg), [23 h](home-at-23.jpg). The people are in them, thrown as they are. The path stones' new blocks are not: the bench draws stones of its own.

## 2. The castle's far wood

![The bay's far wood in a low sun: before, now, the difference](bay-wood-at-17.jpg)

| Sums for each dot of the bay's whole picture | Before | Now |
|---|---|---|
| the wood painted | 407 | 190 |
| its depth and slopes, laid first | 242 | 91 |
| **together** | **649** | **281** |
| reads | 10 | 5.5 |

Not in the table: the corners of the cards do more now. By my reckoning that is some 15 to 20 sums a dot of the picture.

**How:** a tree less than 90 dots high has what no single dot of it would show worked out at its card's corners: where a dot lies in the tree's pictures, the haze, the clouds' shade, and whether a fire reaches it. It no longer looks in the sun's shadow map, which ends long before. Between 90 and 70 dots high its dots go over one by one.

**Why not a group of trees on one card:**

- Even if every hidden dot of the pines cost nothing, the wood would fall by only a fifth more. That is the most a group's card could win over what is here.
- No two groups are alike, and some 9,000 trees stand in the bay's picture. Every group would need pictures of its own from every side, or be drawn anew as one sails.

**No jump:** the eye was carried in and to the side in four steps of about 4 m. Each step changes the picture as much as before (9.57 against 9.58, 9.69 against 9.71, 9.85 against 9.86, 9.85 against 9.87, the sum of all changes in millions).

**What differs:** at noon 2,345 of 3.7 million dots by more than 16, in a low sun 2,566. They are single dots at the edges of crowns. The bench draws these edges harder than the game does, for it has one sample a dot and not four.

Full size: [noon](bay-wood-at-12.jpg), [17 h](bay-wood-at-17.jpg), [nearer and farther](far-wood-near-and-far.jpg). **Only the far trees are in these pictures:** the bench cannot draw the castle's whole bay.

## 3. Palms and path stones

- **Path stones:** they were thrown a whole 48 m square of path at a time, into all four squares of the sun's shadow. Now they go in blocks of 24 m, without the side that lies in the ground. By eye nothing should change; no picture was drawn of it. Smaller blocks throw less and cost many more draws: 8 m gave 48 thousand in 112 draws.
- **Palms, tried and left:** the sun meets 87 to 96% of a palm first when it stands still, and 95 to 99% with 6 degrees of sway. There is nothing to leave out.

## 4. The foam's map

The map is a square of 512 m round the eye, so at home the shore is always in it and it can never be left out whole. Each spot now stops at once where the ground is over 6 m high, or over 1.5 m and more than 20 m from the shore.

| Where | of the map left out | sums for each dot of the picture |
|---|---|---|
| in the village | 28%, or 21% by height alone | 240 to some 175 |
| on the beach | 21%, or 15% by height alone | 240 to some 190 |
| open sea by an island | none | some 3 more, for the asking |

A beach with surf from 100 m up, drawn both ways: not one dot differs.

## 5. New forms, and what the PC must record

**This branch and the one under it (602): none.** Read from the shaders' text: no word was added. The far tree's plainer way is a branch inside the form there is.

**The grass's branch (605) adds two words, both on from the start,** so everything below is met in the first minutes at home:

| Shader | Pass | Words to have on | Forms |
|---|---|---|---|
| `Boat/Grass` | ForwardLit | `GRASS_MAPPED`, with and without `GROUND_UNDERFOOT` | 2 |
| `Boat/Grass` | GrassGround (the map itself) | with and without `GROUND_UNDERFOOT` | 2 |
| `Boat/Forest Tree` | ForwardLit, DepthNormals | `PLANTS_TOGETHER`, with and without `STAND_IN_FADES` | 4 |
| `Boat/Cut Leaf` | ForwardLit, DepthNormals | `PLANTS_TOGETHER` | 2 |

- **How:** `perf/first-seen`'s one command draws all of them on its tour of home: `node tools/measure/play/forms-tour.mjs --only home` once, or the whole tour. It is not in this branch, and I joined neither branch.
- **It must be run after the branches are joined.** A recording made before the grass has the old grass's names, and the first sight of grass would then stop the game.
- **Its table of shaders needs no new line:** all three are on it for home.
- **The foam's map cannot be recorded:** no list of Unity's holds a shader that computes. Its text changed, so the driver makes it anew once, at the start.

## What is right, what is not, what comes next

**Right:** all 87 assemblies compile. The changed shaders pass both of Unity's compilers, for Windows and the Mac. New tests hold what the fire meets, the sides in the picture, the moon's hours and the stones' blocks. The tests of the land, of the islands' plan and of the islands raised in two ways pass; the other modules' were not run. The lint ends "no errors".

**Not right, worst first**

1. **Never seen in Unity.** The shadow layers are the part to watch. If they did not work as Unity's code reads, the village would throw no shade by the fire, or none by the moon.
2. **More draws for the path's stones,** 41 for some 15 by the sun or moon. If the PC's time goes on draws, this could lose what it wins.
3. The moon's hours keep 16 MB and make rubbish to be cleared. If a stop comes with them, that is where to look.
4. The ground is still thrown whole by the fire, 94 thousand triangles.
5. Another village's gathering fire (the near isle, a new home) is not cut down. It throws as before.

**Next**

| | What it would give |
|---|---|
| 1. The ground near the fire as a patch of its own | up to some 90 thousand triangles each frame of an evening |
| 2. The other villages' fires by the same rule | what home won, there |
| 3. Grass and the sea, as the last report has them | the dearest things left |

## For the PC: five minutes

`SW` is the start file's switches, as in [the last report](../home-and-bay/README.md).

| | Command | Read |
|---|---|---|
| 1 | `node tools/measure/land/home-try.mjs tools/measure/land/tries/home-evening.isle.txt out/home -- SW` | `FPS village` and `village-back` at 21 h, and the card's ms |
| 2 | the same into `out/home-whole`, with `-shade-all-day` after `SW` | what the fire's and the moon's shade was worth: this switch throws both whole |
| 3 | `node tools/measure/land/home-try.mjs tools/measure/land/tries/four-slow-castle.isle.txt out/castle -- SW` | `FPS bay` |

- **By eye, by the fire at 21 h:** the logs, the benches, the people and the round house must each throw a shade away from the fire. Turn slowly on the spot and watch that no shade goes out at the picture's edge. Then look at the houses' shade by the moon.
- Sail from 2 km toward the castle's wood and watch for a tree that changes.
