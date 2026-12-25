# The home village, made the same way (2026-12-23)

The first place every player sees, made by the method of the town in the caps and the stilt city (`.claude/skills/make-a-place/`): on its own
island, with its own nine buildings, eight households and 24 people, drawn by the kit bench from a person's eye and mended round by round (the whole set drawn six times).
`plan.md`: its five, why each way is there, how it works as a village (the maps and the table), the rounds and what is weak. `kinds.md`: each building,
who lives in it and what it costs. The pictures are in `pictures/`; `views.json` takes them all again.

**The ground is the real home island, not a stand-in:** the grown island's own heights, its own 3,800 palms and its forest where the game stands
them (`City/Game/HomeIslandGround`). Stand-ins are the bench's: the ground's colour, the leaves, the sea, the sky, the light, and the people.

## Where the code is

All in `unity/Assets/Boat/Scripts/`.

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

## Seen in play on the Mac, 2026-12-23

`-home-village-made` lays the new plan (`HomeVillageLayout.Made`) and draws it; without it the village is as it was. From this study's own cameras the
game's village stands nearly picture for picture: see [`in-play/`](in-play/README.md).

| What | Where |
|---|---|
| the houses and what stands between them, drawn from their recipes; from afar their blocks, and the tree's plain crown | `City/Game/HomeVillageMadeShown.cs` |
| the gourd lamps: a glow on each, one draw for all, and a light at the six nearest the eye | `City/Game/HomeVillageLamps.cs` |
| no palm, bush or plant in a made house or within 8 m of the great tree | `IslandPlan.VillageStandsOn` |
| the family's yard and the ground under the tree trodden bare | `HomeVillageGround.MadeYard` |

- The old houses are still laid and not drawn: their walls and floors are what one walks against, and their doors, beds and fires are where play has them.
- The game's own dock, bell, fire, seats, bench, posts, gong, racks and canoe yard stay, so the recipes `dock`, `round the fire` and `canoe yard` are not
  drawn. The old shelter is gone from under the sail house; its loom works there as before.
- The tree, the gate, the sail walk and the sail house stop a body.
- 931,000 triangles near, 154,000 of them the tree and 169,000 the households' things.

## What a builder with Unity does next

1. **The old smokehouse** still stands on the sand before the houses, in the old style: it is a place hands use, and needs a look of the new kind.
2. **The canoe yard** shows only the game's trestles until a canoe is building; the study always has one on them.
3. **The look-out** (7.4 m up) has a rope ladder nobody can climb yet.
4. **People:** `feature/149-villages-alive` fills it, behind `-people`.
5. **Light:** the shade under the tree and the roofs is `KitRecipe.canopies`; the game reads none of it.
6. Then the golden views `village-from-sea`, `dock-noon`, `village-hill`, `hut-inside` are taken again, when the switch becomes the game.

## For the user to decide

- **The flame tree** is new to the island: one great tree in scarlet flower over the fire, 21 m high and 31 m across. Keep it, and in flower all year?
- **The home light:** one large lamp at the tree's top, lit at dusk, to steer home by. The village lights a gourd for every crew at sea, and takes it down when they
  are home: a story the pictures tell and the game does not know yet.
- **The gate** at the dock's foot is the village's first canoe laid over two carved posts, and **the sail walk** beyond it is hung with worn-out sails. Both are new.
- **The stall, the board and the chest** are only numbers in the game today. Here each has a place: by the way up, by the gate, and in the sail house.
