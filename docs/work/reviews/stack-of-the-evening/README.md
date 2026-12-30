# The evening's stack, tried whole

Brief 545, 30 December 2026, branch `stack/evening-29-december`, from `develop` at `0eb699cdb`. Eight pieces on one, so that they need one
build and one look. The five of the brief: marks to plant, the second reading since 0.0.14 (the first is in it), finding the way, a thing between
two, gravel by the streams. The three of the curator's answers: small faults in the core, asks that send you out, and one single commit,
`0d81f9787`, for rocks that went speckled black far from home. Nothing of the settled dirt is in it. **No Unity was here: nobody has seen any of this in the game.**

**In short.** Everything went in, and nothing had to be left out. The pieces did get in each other's way in a few places, and that is mended here.
It compiles, the lint has no errors, and no test is red that was not red before. What is left is to see it.

## What clashed, and what was done

| What | Seen how | Now |
|---|---|---|
| **The coal was carried through the leading marks.** Both looked for home's best beach and found the same one: in world 1, the one every game opens on, the coal's way went over the pole that lies there and across the line of the old pair. In 8 of the 19 worlds that have marks, the coal or the mast came within 5 m of them | worked out for 20 worlds with the made village standing | with both on, the coal and the mast keep 5 m clear of the marks. All 20 worlds still have a place for both. With one of the two alone, each stands where it stood |
| **A hand could take the coal by itself, and palms no longer lost their nuts,** after an earlier save was opened, until the clock was back where it had been | the reading's new check on the clock named the file; two tests failed without the mend | both are told when the clock goes back |
| Peg and coal both change what is sent between friends, and both called it number 17 | the merge | the stack says **18**, so a build of either branch alone is refused in words |
| The save: both add a line at the same place | the merge | both lines are kept; one test saves and opens a peg, a coal and a planted pole together |
| The great cities' lived-in squares: one branch had moved them to "both friends must have it", the gravel's list still had them as picture only | the merge | both friends must have it |
| What a villager says of the board could wait through an opened save as well | reading both sides of the merge | forgotten with the rest of their talk |
| The kit's bench no longer compiled: the wind is now handed over as a wind and the bench gave a number | the reading's new check of every page and bench | mended |
| The two new pages, the challenges for two and finding the way, were not in the list `node tools/see.mjs` prints | the tools' tests | both are |
| Two size limits were passed by the branches together: the shared base and the villagers' talk | the lint | the kept doors' rule said in fewer lines, the board's words in a file of their own; both do what they did |
| A test of the cave used a name the project check took for the sea's (red on the reading's own branch) | the check | renamed |

![The beach at home in world 1, before and after](home-beach.jpg)

*Worked out from the game's own heights and village, not the game's picture. Brown: the village's houses.*

**Looked for and not found:** two things in one hand (a mark is taken only while one looks at it and the coal waits then; the peg is only aboard, where
the coal is let go), a switch or a menu row named twice, a thing's number used twice. The new rule for drawn shapes covers the marks and the rail as well.

## With every switch off

- None of them is in the list of what a normal game turns on. Nothing of them is made or drawn then.
- **Not the same as before:** the mends of the two readings and of the small faults, which are for everybody and meant (their tables:
  `../since-0.0.14/README.md`, `../since-0.0.14-second/README.md`). The ones to see are rocks close by that no longer go speckled black
  far from home, and driftwood, weed, fallen palms and cliff bushes on ordinary islands. The wind dries a wet
  ship and village about three times as fast in a fresh breeze, and home's village stands better in worlds other than 1 (`../small-faults-2026-12-29/README.md`).
- The save is now number 48 and the network 18, switches or not: an older build does not open a new save, and friends need the same build.
- Islands kept on the disk are made once again at the first start, so that start is slower. Kept files of the towns, the cave city, its ways and
  the city under the sea have a new format: whoever uses them makes them again (`tools/make/town.mjs`, `hollow.mjs --ways`, `deep.mjs`, each with `file`). The walk below needs none.

## For whoever opens it in Unity

Lay the scene first (`node tools/make/compile.mjs build`) and commit what it makes. Then one build and one start line, the same for a friend:

```
Boat.exe -sail-in chalk:1 -land-first -life-first -gravel-streams -leading-marks -between-two -find-the-way -asks-that-send
```

It opens on the raft, 510 m off the chalk city. The way home is a row on the menu's Debug page, so all of it is one sitting.

| Min | Where, and what to do | Right | Wrong |
|---|---|---|---|
| 0 to 2 | On the raft. Take the peg from its loop by the helm, look at the low sun or a cloud, let go. Look at the shell on its cord at the port rail | the ring shows the cut, the peg stands under what you looked at, the shell swings | the peg jumps elsewhere; the rail is in the way of oars, sail or stepping ashore |
| 2 to 4 | Sail in and land | as today | a jerk near the quay: note the frame time |
| 4 to 6 | From the foot of the quay a stream begins 17 m ahead. Follow it up, a little left of straight inland, some 200 m | pale gravel, clear water running downhill, grass coming in by tufts | blue specks or a blue line close by; a hard edge where you walk toward it; ripples running uphill. **Take the frame time here,** and once more without `-gravel-streams`: the sums say up to 79% more a dot |
| 6 | Menu, Debug, **Go to the village**. You are 12 m off the dock | home as you know it | a log line in red |
| 6 to 8 | Go ashore. The white stone stands on the beach 60 m north-north-west of the village, the red-topped pole 72 m up the slope behind it, another pair lies by the stone. Take the lying pole, carry it, plant it, take it up. Then the stone. Look at the chart | they stand where you look; the pair is on the chart with a line to sea | the 3.6 m pole blocks your view; the red is lost against the green; a mark floats or sinks |
| 8 to 10 | Debug, **Between two: to the coal** (55 m south-east of the village). Take it, change hands before it burns, throw it with a longer press | it lets go after some two seconds, the hand shakes; on the sand it dies and glows again in the fire | it hangs in the air or sits beside the hand. Alone you cannot bring it there: that is meant |
| 10 to 11 | Debug, **Between two: to the long mast**. Drag it at a palm | the palm shakes, a nut falls; a hit lays you down for a moment | the mast goes through a trunk or a house |
| 11 to 12 | **Save. Plant a mark elsewhere, take the coal, load.** | the mark is where it was when you saved, the coal back in its fire, your hand empty and it stays empty | anything in the hand by itself; villagers who fall silent |
| 12 to 15 | Raft, and straight south from home: 680 m south of the village the water changes | a torn line of foam with weed, bluer water behind it | a straight or blinking line; note the frame time there |

**The asks need longer,** so they are not in the fifteen minutes: do one job at home, and they hang on the board from the next day on (a day is 20
minutes). Take a shore's token: somebody near asks its question, and the chart gets a red mark. Their ten things to look at are in
`docs/research/asks-that-send-you-out/README.md`.

With a friend, five minutes more: hand the coal over, carry the mast by its two ends, set the peg and ask whether they see it, and let one quit while holding something.

`-valley-coast`, from the small faults, is left out of the line: it moves the valley isle's shore and is a look of its own.

**And once with no switch at all,** two minutes: land on any ordinary island. Driftwood, weed and fallen palms on the beach are new and meant. What do they cost?

## Proved

| | |
|---|---|
| Core tests, the plain set | some 11,500 green, two red, and those two are red on `develop` with the same numbers (below) |
| The city planned land first (`Tests.Freshcity`, 242) | green. **It is not in `core/Boat.Core.sln`, on `develop` either, so `dotnet test core` never runs it**; I ran it by name |
| The islands' kept fingerprints (long) | the same, none moved |
| The tools' tests | 919; two were red, both were ours and are mended |
| Lint | no errors |
| Unity's compiler, with no Unity | all 81 assemblies, for the Editor, Windows and the Mac |
| Shaders | `Land`, `Grass`, `Sea`, `CloudPass`, `Whale`, `DeepBellWater`, `CutLeaf`, `IceDrift` for Windows and the Mac |
| The older compiler, the one Unity uses, for Windows and the Mac | `Whale`, `Beast`, `Grass`, `DeepBellWater`, `CloudPass`, `Sky`, `SkyTable`, `CloudsBefore`, `PeakCap`, `BrokenCliff`: all taken, 545 forms of the last six alone. `Land` and `Sea` were asked on their own branches; `Land`, `CutLeaf` and `IceDrift` not again after the last commit on them |

**Red before and red now,** so nothing to bisect:
- `FilledGroundLookTests`, one dot of the bone city's ground, and `TheRowStandsUnderAWall...(90210)`: the same place and the same number on `develop`.
  Brief 521's branch mends both, by the small faults' write-up.
- `TonosMarketTerraces...`, a long test of the old city planner (its own branch says it stays red).
- Five of `GrownDressingTests`, long ones, when other classes run before them; by themselves they pass. The same five on `develop`.

Not run: most other long tests, the Editor's tests, two real players, the scripted run, any build. The large projects ran in parts, for one alone takes more memory than there is here.

## What is not right, worst first

1. **Nobody has seen any of it.** All of the walk above is worked out.
2. **What it costs a frame is not measured:** the ground by a stream (up to 79% more sums a dot), the sea near the foam line, and the new driftwood and
   weed on every ordinary island. The last is on for everybody.
3. In world 1 the coal's fire is 8 m from the mast's crutches, at the edge of the village. The rule keeps them 8 m apart and no more.
4. A lit beacon stands near no mark now, but it still cannot be seen from the sea.
5. The rail's peg has no number of its own in the save: a save written without `-find-the-way` forgets it.
6. What each branch says is not right still holds; their own write-ups have it.

## What comes next

1. The Mac or the PC: lay the scene, build, the walk above, the frame times at the three places named.
2. Each piece is a merge of its own, in the order above, and each mend a commit that says which pieces it is between, should one not be wanted.
3. `Tests.Freshcity` into `core/Boat.Core.sln`: one line, and then the whole set is the whole set. I left it, for it makes every run some minutes longer.
4. Clouds that all swap their bumps every 18.5 hours (`Sky.cs`, one number, in the second reading's list) still wait.
