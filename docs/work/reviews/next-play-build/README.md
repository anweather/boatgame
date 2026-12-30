# The user's next play build, on one branch

Brief 559, 30 December 2026, branch `stack/play-full-speed`, from `stack/evening-29-december` (1d9299472). `stack/clean-modules` did not say READY for its own brief yet, so it is **not** in here.

**In short.** All ten pieces are in, and after them the great cities' people in their own clothes (`-city-clothes`), clouds with no stripes (`-no-stripes`) and the first hour (`-first-hour`, in start file 1 alone), none left out, each at its newest push, and `develop` with the Mac's round 30. Everything can be switched on in one world, and each new place has a start of its own and a row to sail to it. The pieces did get in
each other's way, in ways a player would have met; those are mended here. **No Unity was here: nobody has seen this build.**

## What clashed, and what was done

| What a player would have met | Between | Now |
|---|---|---|
| **Nobody could have picked up a leading mark.** The new rule for hands did not know the pole and the white stone, so a hand closed on nothing | throwing, marks | both are things of that rule: carried, planted, handed over, thrown. A lamp still falls from a pole that is pulled up |
| **"Between two" or "Sail to the castle island" missing from the Debug page.** Both rows had number 169, and the page keeps one row a number | throwing, castle island | a number each, and a test that no two rows share one |
| **Stream gravel speckled black far from home,** the fault the evening's stack had just mended in stone | river, evening's stack | measured from the eye, as the stone beside it |
| The signs a stream gives at sea and the sea's floor at a river had one number (2048), so one would have switched the other on and off | finding the way, river | a number each |
| **Gravel on dry ground beside its own stream** at the ship yards of the chalk and the cliff city: round 30 leads the stream round the yard, and the gravel kept to the old line | clear streams, develop's round 30 | the gravel goes round with the water: 29 and 19 stretches moved, all on the water now |
| The castle town kept clear of a place where the castle island does not always stand | both castles | it asks where the island truly stands |
| Two friends, one with `-gravel-streams` and one without, were let in together. Its brooks lie in notches in the ground now, so they would walk on different land | brooks | both must have it |
| After an earlier save was opened, the hoop's bell could stay silent, and the great cities' dressed people could stand frozen in what they did last | throwing, people | it rings, and they go on |
| Twelve classes of the castle island had the names of classes of the castle town. Unity takes that; the browser pages and tools do not | both castles | the island's are called `CastleIsle...` |
| Two parts of a leaf's light were handed over in one place, so the garden's leaves would not have compiled | castle island, evening's stack | a place each |
| The drawbridges and the coal were both save number 48; bridges, coal, the towns' goods and the sea lion were all network number 17 or 18 | five branches | the save is **50**, the network **21**, and each has its own field and message |
| A bed's thickness in worn land had two names, one a branch | worn valley, old land | one |

**The settled dirt** is in the code, off, because the river lays its gravel with it. Life before the city asks nothing of it, as life's own branch had it: with `-dirt-stays` and `-life-first`
together the plants no longer mind the mud. No start file has `-dirt-stays`, and a test holds that.

## Everything on in one world

`core/Tests.Integration.Everything` starts with the words of the start file "1 The whole game" and holds:

- **No two places ask for the same sea.** In worlds 1, 12 and 26, with the great cities chosen, both castles stand clear of each other, of every island and of what is laid by hand. (Nine more
  worlds were tried once without the cities: the same.) In world 1, the one a new game opens on, the castle town is 17 km from home and the castle island 72 km.
- **Old land meets no castle, no valley and no great city.** Only ordinary islands are worn.
- The six islands nearest home stand with worn hills, rivers and brooks together.
- The ship floats where each new start lays her: in the bay 300 m off the town's quay, and 110 m off the river's mouth in 6.8 m of water.
- Every word of every start file is a switch of the game, each file keeps a save of its own, and all have the same land.

## How long is the start

Worked out on this cloud machine (four cores, .NET, not Unity's Mono), so only the differences say something. All of it is work beside the picture, not in it; islands are kept on the disk, so a
second start reads them.

| | As today | Everything on |
|---|---|---|
| The Valley Island read and dressed | 0.4 to 0.6 s | 1.8 to 2.8 s |
| The ten islands nearest home, one after another | 14.7 and 20.0 s | 17.9 and 18.1 s: two runs that disagree, so no more than some 3 s |
| The castle town's place and plan | nothing | some 6 s |
| The castle island's plan | nothing | some 3 s |
| The great cities' islands in world 1 | handed out with the game | the same: none is planned at the start |

So some 11 to 15 s more work at a first start, shared by the cores. **How long the user waits for it is not known**: only the PC can say.

## For the PC

1. Lay the scene (`node tools/make/compile.mjs build`) and commit what it makes.
2. `node tools/make/build.mjs --mountain` (the city above the clouds wants it). Copy the build to `unity/Builds/play-full-speed-1`.
3. Put everything in [`folder/`](folder/) beside `Boat.exe`: seven start files and `read me.txt`.
4. `node tools/make/three-cities.mjs files unity/Builds/play-full-speed-1` lays the files of cities 5, 6 and 7. Without them, leave those three start files out.
5. Start 1, 2, 3 and 4 once each and look at the log for red lines before the user gets it. **The first five minutes to look at:**

| Start | Look at |
|---|---|
| 1 | does one wake on the small island, and how long is the wait; close a hand on a log, let the button go, put it down |
| 2 | is the ship in the bay with the quay ahead; walk to the market; the frame there |
| 4 | the ship before the river's mouth; walk up; the frame at the first cut bank (114 was seen before it was made cheaper) |
| 1, Debug | "Between two: to where things are thrown": throw a coconut, then take the leading mark on the beach |
| 1, Debug | "Sail to the nearest worn island" |

Friends start the same file. The four new rows are on the menu's Debug page.

## Proved

| | |
|---|---|
| Unity's compiler, with no Unity | all 87 assemblies, for the Editor, Windows and the Mac |
| Shaders | `Land`, `Sea`, `CutLeaf`, `RiverWater`, `RiverThings` for Windows and the Mac |
| The save, the network, everything on in one world | green, after the last merge |
| All core tests, all tools' tests | **still running**: 25 projects green before the last merges, none red. The last commit on this branch has the whole |

## What is not right, worst first

1. **Seen in Unity on 30 December:** `in-unity.md` beside this file has what was seen, mended and left open; where the two differ, it holds.
2. **What it costs a frame with everything on is not known.** Each piece was timed alone or not at all: streams, brooks, worn slopes with trees on them, the castle town's market, its rooms with `-dark-places`.
3. **The first start is longer,** and only parts of it could be timed here (above).
4. The sea lion, throwing, the brooks, the worn valley and the castle's rooms have never run in Unity, on their own branches either.
5. The three cities are one to a game, as before.
6. With `-a-lamp-with-a-lid` (off, in no start file) the lidded lamps and the first fallen logs of the forest island have the same numbers, 70 and 71. That is so on `develop` too; I left it.
7. What each branch says is not right still holds; their own write-ups have it.

## What comes next

1. The PC: the scene, the build, the five looks above, then the user.
2. `stack/clean-modules` when it is READY: it takes the kept texts apart that I only shortened, so merge it after this, and expect clashes in `Faces/`, the save and the net's number.
3. Old land's second round (557) and the castle's people from close by (562) come on top.
