# The sleeping hills (`-sleeping-hill`, off)

A kind of island: a walled table of limestone, the greatest 1,058 m high and 5 km wide, with caves in it (brief 407). Three stand in a world; the greatest holds the city in the cave (`hollow.md`) and its two ways (`dark-places.md`).
**Never seen in Unity.** It compiles as Unity would. The pictures are a bench's: `docs/design/studies/sleeping-hill/README.md`. Without the switch nothing is made, drawn or moved.

## Raising it: one switch, four beginnings

```sh
node tools/make/build.mjs                                  # a build, as always
node tools/make/sleeping-hill.mjs beach play <folder>      # on its beach, everything raised
node tools/make/sleeping-hill.mjs cove  play <folder>      # on the raft in the river's cove
node tools/make/sleeping-hill.mjs cave  play <folder>      # in the sea cave, on foot
node tools/make/sleeping-hill.mjs city  play <folder>      # in the town
```

`--near` after the beginning stands it 42 km from home, not 84. `see <folder>` in place of `play` takes pictures and the frame's time (not for the beach). The first run also writes the city's
two files, some ten minutes. By hand the flags are `-sleeping-hill [near|beach|near-beach]` with `-hollow` or `-hollow-ways`; alone it raises the hills with nobody in them.
In play the menu's Debug page goes to the beach, the cove, the hole in the hill and the back.

## What to look at first, in this order

1. **The log.** `SLEEPING HILL the city's hill at …` says where. `… hills placed in … s`: 2.2 s here with the made islands on, on the main thread **before the scene loads**. If it is felt, hand it to a worker.
2. **The same without the switch:** `node tools/check/golden.mjs compare`. No view may move.
3. **From the sea,** 8 km off and nearer: does the far shape give way to the near one without a jump? The near one takes over some 3 km from its middle, so near the shore of its long side.
4. **The beach, then the back.** Its ground is a grid of 6 m: look for steps in the two great walls, 240 and 330 m high, the first some 330 m from the shore. The game's broken cliffs (`-broken-cliffs`) may try to break its walls; if the cape's walls look torn, that is why.
5. **The hole in the hill** (the Debug row). Stand on the ledge and look down: the shaft, then the town's lamps. Walk round it: is the edge where the eye sees it?
6. **The sea cave from a boat.** Row in. The rock of the cliff must meet the cave's rock with no sky between.
7. **Walk or drift in** and watch the frame's time: from the dive, and from the river's first bend, the island and the sea are no longer drawn (`ShutIn`). Come out: are they back before one sees the day?
8. **The town.** The lake lies at the sea's own height. The sea must not show through it: it is not drawn in there, but the sea's **sound, wind and swimming** still ask the open sea.

## What can go wrong

- **The river's cove lies 4 m over the sea** and a raft cannot sail in: the game has no tide, and the river needs the fall. A bar of shingle keeps it full, at a slope a raft can be hauled up. The command puts the raft in the cove.
- **The sea cave's water is drawn twice:** the ways' own at 0 and the sea's waves about 0, for from in there one sees the day.
- **The city stands at the sea's height now, not at 60 m.** Whatever asks "am I over the sea" inside it may answer otherwise than before.
- **`TownWalk` thinks one is in town** within 260 m of the hall's middle, on top of the hill too.
- Cooking its ground's collider: four tiles of a quarter of a million triangles each, not timed.

## Where it is

| | Where |
|---|---|
| The ground of all three, from a seed and a size; it runs in the browser | `IslandMaker/SleepingHill/SleepingHill.cs`, `SleepingHillWorn.cs` (holes, valleys, springs) |
| The greatest one's south cape, to the metre | `HillCape.cs`; held to the city's and the ways' own files by `core/Tests.Islandmaker/SleepingHillTests` |
| **Where they stand: a line each** | `SleepingHillPlace.All`: a bearing and a distance from home. Change the line and nothing else |
| An island of the world, its ground made when somebody is near | `LandPlan/StandingIsle.cs`, `GroundWhenAsked.cs`; handed in by `MadeIslands/HillsHanded.cs` |
| Openings in a ground that has one height a spot | `LandPlan/GroundPatch.cs` (whole squares of the grid left out, finer ground laid in them, cut where the cave's air is), raised by `Land/Raising/GroundOpeningsStep.cs` |
| Who sees what from where | `LandPlan/Hollow/HollowOutside.cs`; `World/ShutIn.cs` asked by `Islands`, `FarShapes` and `Sea` |
| The city's rock without its seaward wall | `HollowSeaward`, `CityOpened.UnderAHill` |
| The signs (nothing draws them yet but the smoke) | `HillSigns.cs` |
| The cloth of cloud before a hard wind | `Sky/TableCloth.cs`, drawn by `City/Game/Hollow/HillClothShown.cs`. Look at its cost a frame (`HillClothShown.Update` says the main thread's; the card's is not known) |
| The switch, the Debug rows | `City/Game/Hollow/HillInWorld.cs` |

Seen from afar, how it is made, its numbers: `dotnet run --project core/Experiments/SleepingHill -c Release -- map|outlines|numbers|land|cloth`, `… core/Islands -c Release -- hill-cost`; pictures: `node tools/hill-bench/draw.mjs <folder>`.

**Gotcha:** the city's Light needs the hall at 31.3 km north (`SleepingHillPlace.LightNorth`). The rule keeps the greatest one on that line, so of its two numbers the distance is held and the bearing gives way.
