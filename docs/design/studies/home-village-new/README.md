# The starting village, laid again fresh (C149, a study and its plan)

The user, 2026-12-09: "Not in love with anything in existing game for cities or village. We can start over if it is
faster." The ruling: the starting village is rebuilt fresh with the test grounds' pipeline (cleared and levelled
ground, buildings set into it, households furnished inside and out), keeping the island people's own look (palm thatch,
reed and woven walls, stilts or stone footings, a shore of canoes and nets) and every game piece. This folder is the
cloud's half: the plan in plain C#, its tests and its pictures. Unity draws nothing of it yet.

- **Code:** `unity/Assets/Boat/Scripts/IslandMaker/City/HomeVillage/` (`HomeVillage.Lay(site)`; the site, the pieces, the
  plan's types, the hand-chosen places, the households, the new catalog kinds). It names nothing of the islands' plan:
  the caller hands in the island's ground, the village's middle, its way to the sea, its level round, the dock, the hill
  path and the wash-up places (`HomeVillageSite`).
- **Tests:** `core/Tests.Islandmaker/HomeVillageTests.cs` (15), and the furniture kit's own tests over the new kinds.
- **Pictures:** `dotnet run --project core/Islands -c Release -- home-village <folder> [seed]` draws `plan.png` (from
  above, the sea up, 8 px a metre) and `households.png` (each home close up, inside and out) and prints the whole plan.
  Rounds: `r1.md` to `r4.md`.

## The village

Nine homes and the boatwright's canoe shed, 24 people, on seed 1's starting island (the game's seed):

| Home | Household | Trade | Stands on |
|---|---|---|---|
| the walk-in hut (kept) | a grower's family and a grandmother, 2 children | taro and coconut | the level round, as play has it |
| the weaver's hut | a weaver and her mother | mats and sails, by the loom | stone footings on the round |
| the net-mender's hut | an old net-mender alone | nets | stone footings on the round |
| the fishers' long house | a fisher's family, 3 children | fishing, two canoes | 20 stilts, 0.8 to 1.6 m, steps down |
| the young fishers' house | two young fishers | fishing, a canoe | stone footings on the round's edge |
| the reef fishers' hut | a family who fish the reef on foot, 2 children | reef fishing | stone footings on the round |
| the boatwright's house | the boatwright's family, 1 child | canoes and paddles | 20 stilts, 0.8 to 1.7 m, steps down |
| the canoe shed | the boatwright's | a finished canoe under it | 12 posts, open sides |
| the old folk's hut | an old couple | plaiting and grating | a stone platform on a pad cut into the rise |

Round huts have reed walls and round thatch; the long houses woven walls (plaited frond) and long thatch. Every hut's
floor, wall, eaves and peak, its posts' feet and heights and its steps' foot are in the plan.

**The ground.** One pad: the old folk's, 7.8 m square, its floor 4.37 m, cut 0.97 m into the rise above and filled
0.59 m below, held by a stone face 0.59 m high (`GroundWorks`, C144's rule). The rest stands on the village's level
round as it is or on stilts over the slope to the bay. Every footprint, the pad, the fire's ground (6.6 m round), the
shelter's and the torch rack's are bare trodden earth with a ragged margin of 1 to 2.4 m fading into the grass
(`HomeVillagePlan.Bare(p)`, 0 to 1, for the ground's map); grass comes back between and behind the huts.

**The ways** (17, 211 m): from the fire to the landing at the dock's foot (1.4 m wide, the most worn), down to the bay's
canoes and on to the water's edge, to the canoe yard (off the landing's way), and from every door, each joining the
nearest busy way where walking along it is shorter than a new line to the fire; from the fishers' doors to their
canoes, and from the boatwright's door to the canoe shed. Each bends round every hut, piece and canoe and sways a
little by the seed; each has its width and how worn it is (0.4 to 1).

**The shore.** Four canoes drawn up bow to the sea in the bay (the fishers' outrigger and small canoe, the young
fishers', the net-mender's old one upturned for mending), the boatwright's finished canoe in the shed, two net racks
along the shore (above the bay, and by the dock) and a heap of floats and sinker stones.

**The households' things** (138, 59 inside), through the furniture kit (`ThingKit`) and as the interior and yard plans'
own types (`HomeVillagePlan.Interior(hut)` gives `InteriorThing`s, `Yard()` gives `YardThing`s for `ThingPieces.Yard`):
a sleeping mat for every sleeper, the gourd and carved bowl by the hearth, baskets on the wall, the grater and mortar
where food is made, the trade's gear by the door and under a stilt floor, a woodpile on the side away from the sea
wind, toys where children live (none where none do). Kinds: sleeping mat 20, basket 14, gourd 12, paddle 12, net float
11, carved bowl 9, woodpile 7, spinning top 6, fish basket 6, fish trap 6, doll 4, broom 4, stool 4, ball 4, net heap 4,
coconut grater 3, mortar 3, toy boat 3, fish rack 3, net frame 1, kite 1, chopping block 1. No table, chair, box bed,
chest, barrel, kettle, oar or iron tool (`HomeHouseholds.Theirs`, held by the tests).

**New catalog kinds** at `ThingKind`'s end (C146's rule, nothing renamed or moved): `SleepingMat`, `CarvedBowl`, `Gourd`,
`FishTrap`, `NetFrame`, `Paddle`, `CoconutGrater`, `Mortar`, `FishRack`, four variations each (sound, worn, mended,
made another way), recipes in `HomeThingKit.cs`, passing every test of the kit.

## The game's pieces

Kept at the very places play lays them today, each worked out by the same sums as `Land/Village`, `VillageLayout`,
`HutPlan` and `CanoeBuild` (the tests hold them to the game's own code), the ground under each as it was:

- the fire, its four log seats, the game post and the race stake, the bench, the gong, the torch rack;
- the shelter and the loom under it;
- the dock (its deck, piles and head), the dock's bell, the new mast, the flax rack, the mould shelf;
- the canoe yard and where the village canoe is launched;
- the landing at the dock's foot;
- the walk-in hut (`HutPlan.Of(seed, ..., 2)`: its middle, size, wall, eaves, peak, door and floor), with its three
  sleeping mats on the three bed places play rests on (`VillageLayout.BedAngle`, `BedMiddle`);
- the start (on the wreck island; the Editor's and tools' start aboard off the dock's head) and the wash-up places (the
  starting island's 1 m line) are not touched: nothing of the plan stands within 1.1 m of a wash-up place.

**The moves, exactly:**

1. The other five old huts (`HutPlan.Of(seed, ..., i)` for i = 0, 1, 3, 4, 5) are gone, with their mats, nets and flax
   bundles; their 15 resting places (`Play/RestingPlaces.cs`, which reads `HutPlan` for all six) go with them, and the
   new homes' mats are the new resting places (`plan.Inside(hut)`, kind `SleepingMat`, variation 0 to 2).
2. The walk-in hut is the plan's hut 0; play knows it as `Village.Huts[2]` (`tools/check/golden-views.txt`'s
   `hut:2`, `tools/measure/land/hut.mjs --hut 2`, `Net/Runs/NetSleepTest`). Keep it at index 2 when the list is built,
   or change those three.
3. The ground: the old folk's pad (above) changes the island's height on the rise behind the village, outside the level
   round; nothing else of the ground moves.
4. The clearing's 8 m earth disc and the blanket bald round (grass to 1.25 times the round, plants and rocks to 1.6 or
   1.7) give way to the plan's bare map.

## What the PC must do to draw it and swap it in

1. **The module call (the curator's, before any drawing):** the plan and the furniture kit live in `Boat.IslandMaker`,
   which `Boat.Land` may not use (`tools/work/modules.txt`). Either let the land use the island maker, or move
   `City/Things/` and `City/HomeVillage/` to a small module below both. The study `../home-village-new-style.md`, piece 6,
   names the same wall.
2. **Lay the plan in `Village.Start`:** `HomeVillageSite.Of(seed, plan.village, plan.villageWay, plan.villageLevel,
   plan.villageRound, plan.dockFrom, plan.dockLength, (x, z) => plan.Height(new Vector2(x, z)))`, the hill path's
   points into `keptWays`, the wash-up places into `washUp` (`Strewn.Edge` on 360 bearings with
   `IslandPlan.WashedUpAbove`, within 150 m, as `HomeVillageTests.Site` does), then `HomeVillage.Lay(site)` (about
   0.35 s in .NET: lay it on a worker at load, or keep it with the island).
3. **The ground:** apply the old folk's pad in `IslandPlan.Height` after the village's level round, with `GroundWorks`'
   rule (cut to the floor uphill, fill below, the stone face along `plan.works.walls`); the land plan cannot name the
   island maker, so carry the pad's numbers (centre, 7.8 m square, turn, floor 4.37) or a hook like `IMadeGround`.
   Draw the bare map (`plan.Bare`) and the ways (`plan.ways`, width and wear) into the ground as the study's piece 2
   says (one channel of a 0.5 m map read by `Land.shader`; `GrassPlan`'s village clear reads it too), and take the
   clearing disc out.
4. **The huts:** keep `Village.Hut` for the walk-in hut and draw the other round huts the same way at their sizes;
   draw the long houses new (woven mat walls, long thatch with rounded ends from `BuildingKit.Pitch`, a plank floor at
   `floor`, posts from `posts` and `postsHigh`, a notched log from the door to `stepFoot`), the old folk's stone
   platform (a kerb of stones round the pad and its face), and the canoe shed (posts and a roof). Indoors
   (`Village.Indoors`) for every home; the long houses' floor is solid for walking.
5. **The shore:** a canoe at each `HomeShore` of kind `Canoe` (its length, turn, upturned or not; the outrigger to the
   right), the net racks (two forked posts and a pole, nets hung) and the floats' heap.
6. **The things:** outside, `ThingPieces.Yard(mesh, plan.Yard(), plan.Ground, seed)` or each `HomeThing` by
   `ThingKit.Make(kind, variation, onWall)` at `at`, `y`, `turn` (with `lean` and `tipped`); inside, each at the hut's
   floor; merged into the village's groups by look (`VillageLevels`, `VillageStandIns`).
7. **Resting places and the hut list** as in "The moves" above; `RestingPlacesTests` and `HutTests` change with it.
8. **Pictures and measures** before and after (the study `../home-village-new-style.md`, "Pictures the PC takes"):
   the golden views `village-hill`, `village-from-sea`, `hut-inside`, `home-from-sea`, `dock-noon`, `dock-night`,
   `second-player` (the rest must not move); the eye-height set from the fire, between huts, at a stilt house's steps,
   at the old folk's platform, from the dock's foot, inside two homes at noon and night, and from the beach 30 m off;
   `kit-shots.mjs ... boats|wreck|village|huts`, `village-standins.mjs`, `hut.mjs --hour 22`, and the bench's
   `village-night`, `dock-night`, `torch-night`, `island-ashore`.
9. **The village's people:** the economy counts 9 to 12 people in six huts (`Goals/Settlement.cs`); the plan holds
   24 in nine homes. The curator says which gives way (fewer households here, or the settlement's count from the plan).
