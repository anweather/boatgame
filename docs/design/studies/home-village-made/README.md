# The home village, made the same way (2026-12-23)

The first place every player sees, made by the method of the town in the caps and the stilt city (`.claude/skills/make-a-place/`): on its own
island, with its own nine buildings, eight households and 24 people, drawn by the kit bench from a person's eye and mended round by round (the whole set drawn six times).
`plan.md`: its five, why each way is there, how it works as a village (the maps and the table), the rounds and what is weak. `kinds.md`: each building,
who lives in it and what it costs. The pictures are in `pictures/`; `views.json` takes them all again.

**The ground is the real home island, not a stand-in:** the grown island's own heights, its own 3,800 palms and its forest where the game stands
them (`City/Game/HomeIslandGround`). Stand-ins are the bench's: the ground's colour, the leaves, the sea, the sky, the light, and the people.

## Where the code is

All in `unity/Assets/Boat/Scripts/`. Nothing here has been compiled by Unity.

| What | Where |
|---|---|
| the plan: places, sizes, households, ways | `IslandMaker/City/HomeVillage/HomeVillageData.cs`, `HomeVillage.cs` (the game's own plan, changed) |
| the plan as one settlement | `HomeVillageMade.cs`, ground key `home-village` |
| the houses | `HomeVillageKit.cs`; thatch and walls `HomeThatch.cs`; what is in each home `HomeInsides.cs` |
| what stands between them | `HomeVillageWorks.cs`; the tree `HomeFlameTree.cs`; plants, lamps, canoes, nets, fires `HomeParts.cs` |
| the people's places and poses, morning, day and evening | `HomeVillageFolk.cs` |
| walks and flow | `HomeVillageWalks.cs` |
| the island as a ground to draw | `City/Game/HomeIslandGround.cs` |
| its rules | `core/Tests.Integration.Islands/HomeVillageMadeTests.cs`, and the older `HomeVillageTests`, `HomeVillageGroundTests` |

- **The pictures again:** `node tools/kit-bench/scenes.mjs docs/design/studies/home-village-made/views.json <folder> [--only 3-dock-foot]`.
- **The maps and the table:** `dotnet run --project core/Islands -c Release -- home-village-map <folder>`.
- **A house alone:** `node tools/kit-bench/bench.mjs draw village:home-village "round house" <folder> --smooth`.

## What a builder with Unity does next

1. **Compile, then look at the game as it is.** `HomeVillageDrawn` still draws the old houses, on the new plan: the weaver's hut and the three long houses
   stand elsewhere and are larger. That is the first thing to check, before the new look goes in.
2. **Draw the new village:** in `HomeVillageDrawn.Draw`, add `HomeVillageMade.Settlement(plan)`'s buildings and pieces to the kit mesh in place of the old
   houses and yard things, after `HomeVillageMade.Hand(() => plan)`. Leave out what `Village.cs` already makes (the dock and bell, the fire and seats, the bench, the posts, the gong, the
   torch rack, the flax rack, the mould shelf, the new mast, the shelter and loom, the canoe yard) or take the old drawing out, one piece at a time: each new one stands on the old one's place.
3. **Colliders:** the walls and posts (the bays `HomeWall` leaves rolled or propped are open from 0.8 m up), the tree's trunk and roots, the gate's posts, the sail walk's poles.
   The look-out (7.4 m up) has a rope ladder that nobody can climb yet.
4. **The palms:** none of the game's stand within 8 m of the flame tree's trunk; `PalmGroves.InTheWay` should say so too (`HomeIslandGround.UnderTheTree`).
5. **Light:** the lamps are `KitRecipe.glows` (57 of them, the fire's own light among them); the game lights few. The fire, the gate's two, the sail walk's and the home light at the tree's
   top matter most. The shade under the tree and the roofs is `KitRecipe.canopies`.
6. **People:** the 24 places and poses are plain data; the game's people take them.
7. **Distance:** whole near, plain past it; the far block is not made. Then the golden views `village-from-sea`, `dock-noon`, `village-hill`, `hut-inside` are taken again.

## For the user to decide

- **The flame tree** is new to the island: one great tree in scarlet flower over the fire, 21 m high and 31 m across. Keep it, and in flower all year?
- **The home light:** one large lamp at the tree's top, lit at dusk, to steer home by. The village lights a gourd for every crew at sea, and takes it down when they
  are home: a story the pictures tell and the game does not know yet.
- **The gate** at the dock's foot is the village's first canoe laid over two carved posts, and **the sail walk** beyond it is hung with worn-out sails. Both are new.
- **The stall, the board and the chest** are only numbers in the game today. Here each has a place: by the way up, by the gate, and in the sail house.
