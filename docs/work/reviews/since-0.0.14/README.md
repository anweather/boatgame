# Faults looked for in what is new since 0.0.14

Brief 534, 29 December 2026, branch `review/since-0.0.14`. Twelve commits mend what was found, each with a test, none
seen in Unity: there is none here. Two small things are left as issue texts below.

**From where.** The brief says to count from the tag of 0.0.14. There is no such tag (the last is `v0.0.13-alpha`), so I
counted from `7f0f54186`, the commit `docs/work/HANDOFF-mac.md` says 0.0.14 was built from: 1,800 commits, about 3,500 files.
That is far more than one reader reads. What was read is listed below, and so is what was not.

## Mended, worst first

**For everybody, with the switches as they come:**

| What the player saw | How to see it | Mend |
|---|---|---|
| The villagers fall silent: nobody calls out, a talk stops after hello | Talk to somebody at home, then open a save from some minutes earlier the same day. It lasted until the clock was back where it had been | `0a59e6850` `Talk/TalkRound.cs` |
| Memory grows by about 10.7 MB (243 meshes) each time the crew's ship is drawn anew, and by 0.7 to 7 MB for each stage or plank of the ship on the slip | Take the ship through her story in one sitting | `3f3e293f0`, seven files; sizes measured in .NET |
| After the great storm the palms stand again but one walks through their trunks | Sit the storm out at home, then open the evening before | `21e38955b` `Sea/SolidTrunks.cs` |
| The storm's sea no longer takes what lies low on the beach | The same evening opened again | `098825194` `City/Game/StormTakes.cs` |
| The near village does not thank for what is brought, and the stallkeepers do not speak up | Bring something, or lay it on a mat, then open an earlier save | `697f15c04` `City/Game/NearPeople.cs`, `Asks/Drawn/TradeInPlay.cs` |
| A farm's evening fire does not light the ground, or does, by chance | A farm's fire while the near village or the new home is raised too | `cd039b0d4` `Land/FireHeld.cs` |
| A goat, crab or egg stays in the hand | Take one, then open an earlier save | the commit after `697f15c04`, `Life/Ashore/AshoreLife.cs` |

**Only with a part that is off:**

| What the player saw | How to see it | Mend |
|---|---|---|
| A deed done for a far town is lost, and the strongbox the sea took is handed back at once | One of the far towns: a deed there before anybody's visit is counted, then save and load; or a friend's deed where the host has not been | `7678e706d` `Goals/CityBookText.cs` |
| Two friends stand in different worlds and are not told | One starts with `-sleeping-hill near`, the other with `-sleeping-hill`; or `-town-storm 8@200:0.5` | `f378dbe20` `World/SameWorld.cs` |
| The same: other stalls, kiosks and people in a great city | One has `-squares-lived-in`, the other not. It was listed as a matter of picture only | `731d77d9d` `World/SameWorld.cs` |
| Up to 14 ms and 3 MB of garbage for each sign, every second | `-hear-of-the-cities`: stand on home's beach by a sign. It was shaped again each second though it stood | `cd3ee0cf9` `Crossing/HeardShown.cs`; measured in .NET |
| The hush after the great storm at home is not heard | `-the-way-up`: it overwrote the storm's own word for how still the air is | `c42a669e0` `Faces/Sounds.cs` |

One pattern stands behind five of these. A load moves the world's clock back while the scene stays, and whatever
remembered "not before such a second" then waited for it.

## Issues to make, worst first

### Small shapes stay in memory when a thing that was found or built is taken away

- **See it:** land on an island where somebody left things (`FindsLying`), sail off until it is let go, come back, and
  count the meshes in the Memory Profiler. The same each time the raft earns a step by trade.
- **Where:** `Land/FindsLying.cs` `Take`; `Boats/RaftMadeShown.cs` `Laid` and `HangLamp`; whoever destroys what
  `Kit/Drawn/PartsDrawn.cs` `Draw` made. Each destroys the object and not its mesh. `KitDrawn.Gone` does both, but the
  raft's meshes are shared by every raft of the crew and must go only when none wears them.
- **How bad:** small. Read, not measured; the raft has seven steps, the found things are few.

### 0.0.14 has no tag

- **See it:** `git tag -l 'v0.0.14*'` prints nothing.
- **How bad:** no player sees it. Every "since the last release" is counted wrong. The tag belongs on `7f0f54186` if the
  handoff is right; only the user releases, so I made none.

## Read and found right

- **Two players and a late joiner:** wings, rope, chair, the third note, the baskets and the deep bell when the host
  leaves and when a friend comes late; who wears which look; the kept doors; the asks sent to friends.
- **Saves:** a newer save is refused whole and never overwritten; a load drops the ruin's text before reading the new.
- **Memory:** the great cities, the island steps, the villagers' bodies and the storm's village free what they made. I
  first took the storm's village for a leak; `HomeVillageLetGo` holds its meshes.
- **Long frames and water after rain:** worked out on workers, one mesh an island, nothing drawn while it is dry.
- **Edges:** ducking, ladders, sleeping eyes, ground under a roof, flying under the wing.

## Suspected and dropped

No way was found to make these happen, so they are no findings: a failed worker in `RunOffStep` would leave its island
dry without a word; plans tried by `-land-first` for a city that then stands elsewhere stay in memory until the game ends.

## Not read

Most of the shapes (city kits, plants, cliffs), nearly all shaders, the sound recipes, the page tools, the cave body and
hands, the measurers. Far places (32-bit positions) only as far as #1751 already says. Faults that already have an
issue (#1751, #1753, #1763, #1771, #1789, #1798, #1801, #1804, #1815, #1816, #1818, #1820) are not told again.

## Proved with

- Each mend's own test class passes. The new tests were seen to fail first for the far towns, the switches, the
  villagers and the animals; not tried for the others.
- Four mends in parts only Unity runs (the meshes, the signs, the near village, the stallkeepers) are held by tests
  that read the source as text. They hold the line in place; they do not prove what is seen.
- `node tools/check/unity-compile.mjs`: all 79 assemblies compile. `node tools/work/lint.mjs`: no errors.
- **Whole test suites were not run.** They belong to the merge.

## What comes next

1. In Unity, ten minutes: talk at home, open a save from five minutes before, and talk again.
2. One rule for the clock going back: a call every part gets when a save is opened, instead of each finding out.
3. A second reader for the shaders and the cave.
