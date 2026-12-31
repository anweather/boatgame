# The speed pieces in one branch (brief 586)

`stack/faster-islands` stands on `develop` of 30 December (`2fe52305d`) and joins five pieces, so that the PC and the Mac have one thing to build. **No Unity was here.** It compiles for the Editor, Windows and the Mac; nobody has seen it in the game.

## In short

1. **All five pieces are in,** without the rivers, castles and worn land that their branches also carried.
2. **The islands are the same to the bit** as `develop`'s, and the pictures drawn here are the same.
3. **An island is now seen only when all of it is there and bears a foot.** Before, one without a far shape grew piece by piece before the eye, and any island could be seen a moment before it was solid.
4. **Nothing that happens to the kept files stops the game or spoils an island.** Three weak places were mended.
5. **What is open:** how much faster it is on a real card. The PC's ten minutes are at the end.

## What was joined

| Piece | From | What a player gets |
|---|---|---|
| Islands stand sooner | `perf/stands-sooner` | the island ahead is made first, on every core |
| A lighter start | `perf/memory-at-start` | home takes 303 MB while it is made (its report: 424 before) |
| Islands kept on disk | `perf/kept-on-disk` | coming back is quick; the moor's grass asks for half the sums |
| Plants in fewer draws | `perf/plants-in-fewer-draws` | one call a look, not one a kind and size |
| The four slow places | `perf/four-slow-places` | hidden walls are not painted, a house looks once in the sun's shadow, no wait when an island is let go |

**Left out, for `develop` does not have it:** rivers, brooks, gravel by the streams, settled dirt, worn land, life before every city, the castle town. So the castle's own gains (159 MB for 433, 79 shadow draws for 594) are not here. `IslandPlanting`, `LivingGround` and `PlantRulesLiving` differ in that branch by those things alone; nothing of its speed is in them.

**Where pieces met**
- The grass was mended twice. The later mend is in (half the sums); the earlier one saved a third.
- The rocks' heaps, now kept only where they say something, are told to the file and taken from it.
- A joined square's corners go over in slices, then lie on the card alone.

## The same island, the same picture

| What was held beside `develop` | Outcome |
|---|---|
| seven islands of world 1, every number, made | same; the moor's ground is now cut in squares, as `kept-on-disk` said |
| the same seven, read back from their files | same, but one line (`laid`) on one island with homes, which `kept-on-disk` named too |
| 59 kept sums: homes, near isles, cities (`RaisedTheSameTests`) | same |
| the moor's beach; home from the dock and from behind, 1280 x 720 | not one dot differs |
| a street of houses, noon and low sun | about 500 and 400 of 921,600 dots differ, by 1 of 255 |

The bench draws neither the plants' new call nor the depth laid first. Those two are seen only in Unity.

## An island half handed over

The handing over is cut in slices with frames between. Read through for a first visit, a return, a save opened ashore and a friend who joins:

| Found | Now |
|---|---|
| With no far shape at hand (a save ashore, a friend), it came up piece by piece | unseen until it is whole |
| It could be seen before its ground was solid | seen from the first frame it bears |
| Its grass, loose things and surf could be drawn in that time | they wait too |

`LandComing` holds the rule. Its test goes through the slices a frame at a time for all four cases; that `Islands` asks it at the right moments was read, not run.

**Still as in `develop`**
- Whoever a save or a host puts ashore is held until the ground is solid, but not for ever: a friend 60 s, one's own save 5 minutes.
- A swimmer or a boat that reaches land in the seconds before it is solid goes through it. An island is begun 3.2 km off, so this wants a very slow machine.
- The rock near the eye comes a little after the island. Until then there are holes where it goes. Those put ashore are held off them; one who walks there at once is not.

## Files on the disk

| What was tried | Outcome |
|---|---|
| a folder nobody can write in; a real disk of 1 MB | the same island, nothing stops |
| a file cut at every length, changed at every byte | each part is right or not there |
| two writers and two readers on one file at once | never a wrong number, no half left |

**Mended:** one part that would not pack took all others with it; one old file that would not go kept the rest; halves left by a crash stayed for ever (they go after a day). Two real copies of the game on Windows were not tried: there a file in use refuses to be replaced, which the code takes as "not written".

## Speed, counted here

.NET on four cores, seconds until every step is made:

| Island | made | coming back |
|---|---|---|
| small pines (282 m) | 3.6 | 0.8 |
| the moor (425 m) | 1.8 | 0.2 |
| pines (556 m) | 3.1 | 0.3 |

Handing over to the card comes on top and was not timed.

## Also mended on the way

- `-plants-apart` was on no list of switches, and a test was red for it.
- The check without Unity could not find Unity's own include for the plants' shaders. It does now.
- The home bench stopped with an error and two walking pages would have lost their rocks, since the lighter start cuts rocks only as they are raised.
- The tool that times an island (`IsleTried`) was only in the play build. It is here, in a commit of its own, so that the build before can have it too.

## Tests

None failed. In full: the land's plan (796), the islands (1,564), the island maker (2,230), land, world, sea, life, look, legend, far, frame, save, paths, leaves, player, sound, net, materials, crossing, kit, light, sky, fresh cities, measure, and the starts, sailing, voyage, save, free and patches together.
The first three and look, life, sea, player and sound ran before the four slow places came in; after that, the classes it touches and the long ones.

**Long tests:** 18 of the 81 classes that name what changed ran to their end. **Two did not:** no stone in the air on every island (9 passed in seven minutes, then stopped) and two hundred worlds' starts (stopped after half an hour). The other 61 were not run, nor the suites of single cities, faces, air, menus and goals.

**Shaders:** those of the plants, the grass and the depth pass both of Unity's compilers. The houses' passed the newer one only; the older refuses one form of it, before this work too (its own report).

## What is not right, worst first

1. Never run in Unity. Look first at the plants, the houses' walls and an island coming up.
2. Two gains have no switch, for one would double the forms of the grass's and the houses' shaders: the grass's fewer sums and the houses' one look in the shadow. The list below tells them apart all the same.
3. Islands standing sooner and the lighter memory have no switch either: compare the two builds.
4. The play build has to take this in by hand where it has rivers, brooks and the castle.

## What comes next

1. The PC's list.
2. If it is good: into `develop`, then into the play build with the castle's own part.
3. The long tests that did not run, on the Mac or the PC over a night.

## For the PC: ten minutes, before and after

The two builds come on top. Each long run is reckoned at a little over two minutes, the short ones at under one.

Build **before**:
```
git switch --detach origin/develop
git cherry-pick 993ae3f79
node tools/make/build.mjs
node tools/measure/land/home-try.mjs tools/measure/land/tries/faster-islands.isle.txt out/before-1
node tools/measure/land/home-try.mjs tools/measure/land/tries/faster-islands.isle.txt out/before-2
```
Build **after**:
```
git switch --detach origin/stack/faster-islands
node tools/make/build.mjs
node tools/measure/land/home-try.mjs tools/measure/land/tries/faster-islands.isle.txt out/after-1
node tools/measure/land/home-try.mjs tools/measure/land/tries/faster-islands.isle.txt out/after-2
node tools/measure/land/home-try.mjs tools/measure/land/tries/faster-moor.isle.txt out/moor-apart -- -plants-apart
node tools/measure/land/home-try.mjs tools/measure/land/tries/four-slow-home.isle.txt out/home-no-depth -- -no-depth-first
```
While `before-2` and `after-2` run, once each, in PowerShell:
```
Get-Process Boat | select @{n='private GB';e={$_.PrivateMemorySize64/1GB}}
```

| Read | It says |
|---|---|
| `ISLE ... stands near after`, `before-1` beside `after-1` | what standing sooner is worth |
| the same, `after-1` beside `after-2` | what the files are worth (`-no-island-cache` turns them off) |
| the worst frame on those lines | whether the slices help |
| `FPS moor-beach`, `after-2` beside `moor-apart` | the plants' one call |
| `FPS moor-beach`, `before-2` beside `moor-apart` | the grass and the moor's ground in squares |
| `FPS village`, `after-2` beside `home-no-depth` | the depth laid first |
| `FPS village`, `before-2` beside `home-no-depth` | the houses' one look in the shadow |

**By eye, in the pictures beside each run:** plants of the wrong size, colour or place at the moor (if so, `moor-apart` is right and the one call is at fault); holes or flicker in the village's walls; gaps in far rocks and ground. In the log: `JOINED meshes keep no copy in main memory`, or that they stay readable.
