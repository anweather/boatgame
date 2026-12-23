# #1536: the ground takes the sky's light by how much of the sky it sees

**The question:** would the ground, the sand and the grass at the foot of a cliff, in a gully or a narrow valley, and in
a narrow city street take less light from the sky by how much of the sky they see? Then a cove under a 40 m face or a
lane between tall houses would read deep and shaded. Today the ground there takes the whole sky's light.

**Verdict: it works where the ground itself makes the walls, but it is slight, and it misses the cliffs that matter most.**
The sheet is `sheet.jpg` (off on the left, on on the right; the views are `tools/views/near/e1536-sky-open-views.txt`, Mac, 2026-12-22).

| place | the lower half's brightness, on against off |
|---|---|
| the valley isle's valley floor (the map 0.5 there), grey sky | -4.7% (west -4.4%) |
| the same, sun | -3.1% (west -2.8%) |
| the same valley from 70 m up, grey sky | -9.2% |
| the same, sun | -6.4% |
| the forest island's stream gully, grey sky | -6.2% (sun -2.4%) |
| the forest island's cove, grey sky | -0.5% |
| the fall's foot under the forest island's cliff, grey sky | -0.2% |
| under the sea cliff's overhang, and the sea cliff from 50 m off | 0.0% |

- **Where the ground makes the walls** (the valley isle's valley, the gully), the floor darkens by 3 to 9%. The difference
  pictures show the darkening on the valley's floor and not on its rims. By eye at full size it is just visible side by side,
  not on its own.
- That is far less than the map's 0.5 would suggest. Only the sky's share of the light is cut (`SampleSH`); the sun's,
  the bounce's and the haze's are not. In shade under a grey sky the sky is most of the light, yet the floor still lost
  only about a tenth.
- **The forest island's cliffs are not in the ground's heights.** They are cut rock of their own (`CliffRockStep`, C185),
  with holes cut in the ground for them. The map can't see them, so the cove and the fall's foot under a 40 m face are
  unchanged. Seeing them would mean adding the cut rock's top to the heights the map reads.
- **With the switch off**, nothing is made and no picture moves: the off take is the same as before the change.
- The two `-sun` views under the overhang and of the sea cliff were taken before every far shape was made, in both takes
  alike.
- **Not done:** the city street (below). The sea near shore is untouched too.

## What was built (the issue's small version)

- **The map:** `unity/Assets/Boat/Scripts/LandPlan/SkyOpenness.cs`, plain C# compiled by the core (`landplan`).
  - It is made once per island from the island's ground heights (`RaisedIsland.heights`), on the island's worker,
    across the cores (`GridRows`).
  - The cells are 2 m apart (`SkyOpenness.Cell`). The heights are read between the ground's points (2 to 4 m apart).
  - Each cell looks for the highest horizon in 8 bearings, out to 200 m (`Farthest`), from 0.5 m above the ground
    (`EyeAbove`). The sea's level counts as the lowest ground, so the water neither blocks the sky nor sinks under it.
  - The march starts with 2 m steps, then each step is 20% of the distance so far (`Grows`). It reads the far ground
    from coarser maps of the highest ground, so one bearing is about 20 steps. It stops early once nothing within
    200 m is high enough to raise the horizon.
  - Each bearing is open by the square of its horizon's cosine, which is the share of that slice of sky a level place
    takes (cosine-weighted). A cell's number is the mean of the 8 bearings, kept as a byte.
- **The switch:** `-sky-openness`, off by default (a row in `World/CommandLine.cs`, owner `land`).
  - `unity/Assets/Boat/Scripts/Land/Raising/SkyOpenStep.cs` is a raising step of its own. On, it makes the map with the
    ground and keeps it with the island as an R8 texture (`_SkyOpen`, its place `_SkyOpenRect`). It hands the texture
    to every one of the island's near and far parts (the ground, its tiles and fine skin, the rocks) and to the
    grass's shells (`GrassShells.Shaded`). It destroys the texture when the island is dropped.
  - Off, it is left out of the raising steps (`Taken`), so nothing is made, no block is touched and no frame is taken.
- **The shaders:** `unity/Assets/Boat/Scripts/World/Shaders/SkyOpen.hlsl`.
  - `Land.shader` takes away the share of its sky light (`SampleSH(n)`, after the palm shade and the ground's shade)
    that the place does not see (`SkyClosedOff`).
  - `Grass.shader` multiplies its sky light (`o.ambient`, in the vertex) by the map (`SkyOpened`).
  - Both act only inside a branch on `_SkyOpenRect.z > 0`, which is set only where an island's map is. With the switch
    off, every line that was there is unchanged and runs as before, so the picture is the same to the bit.
  - The sun's light, the fires' light and the glints are untouched. So is `CliffRock.shader`, which already has its
    own `open`.
- **Not done:**
  - the sea's sky light near shore;
  - the mean opening direction;
  - the sand patch's overlay (its own block, so no map: it is lit as before);
  - a narrow city street (below).

## What was measured (outside Unity)

`core/Tests.Landplan/SkyOpennessTests.cs`:

| case | open |
|---|---|
| flat ground | 1.000 |
| foot of a 40 m vertical step, 2 m out | 0.584 |
| 30 m out from the step | 0.808 |
| 150 m out from the step | 0.992 |
| bed of a trench 6 m wide and 10 m deep | 0.420 |
| the trench's rim | 1.000 |

- The same island gives the same map, made across the cores or on one thread.
- **Cost:** the largest island is the valley isle (649 x 649 ground points at 4 m, a map of 1297 x 1297 at 2 m). Its map
  takes 1.16 s on one thread, and about 0.23 s on 12 cores (the Mac). That is a 1.7 MB texture.
  - A 300 m made island's map is about a twentieth of that.
  - 3.7% of the valley isle's cells are under 0.9.
- In play the cost is on the island's worker, never the main thread. On the main thread there is one texture upload.
- In the shader: one texture read in the ground's fragment and one in the grass's vertex, only with the switch on.
- With the switch off, the new raising step is not one of the raising steps at all (`RaisingStep.Taken`), so an
  island is raised, solid and ready on the same frame as before.

## How to see it

1. Build, then take the same views with and without the switch:
   - `node tools/views/views.mjs <views> <folder>/off`
   - `node tools/views/views.mjs <views> <folder>/on --game -sky-openness`
   - add `--game -made-islands` for the island maker's islands.
2. Compare them with `node tools/views/views.mjs compare <folder>/off <folder>/on`.
3. Make the sheet with `node tools/views/views.mjs sheet`.

Take each place at noon in sun and under a grey sky. Under a grey sky all the light in shade is sky light.

- **A cove under the tallest cliff face:** the forest island's sheer weather-side cliffs and its black-sand cove on
  the lee, and the grown home's buttresses toward the dock. On a made island, a fjord's walls or a gorge
  (`IslandMaker/FjordValley.cs`, `Gorge.cs`). The sand and the grass at the foot should be darker than the beach a
  hundred metres out. The face's own rock is unchanged.
- **A gully or the valley's stream bed:** the grown home's three winding valleys and its hanging valley under the
  falls, and the valley isle's valley up from its inlet.
- **A narrow street:** not built (below), so a city street looks the same on and off.

Measure the light in shade at the foot against open ground near by. In a real gorge, the foot under half the sky takes
about half the sky's light, and the map gives 0.58 there.

With the switch off, a take against develop's own must show no view moved (`compare`).

## A narrow city street: what it would take

Not done here: it can't be done cheaply in the same way.

- A city's buildings aren't in the island's heights. The city is laid round its island after it is raised
  (`City/Game/CitiesInWorld`), and in its own scene.
- The kit's walls are vertical, so a wall's openness is not the ground's. A wall sees at most half the sky, and what it
  loses is the houses across the street in the bearing it faces. That needs the map's opening direction (or the
  horizon by bearing), not one number.

It would take:

1. **A height map of the city's blocks:** each building's footprint at its eaves' height, from the plan's plots and
   their kit recipes, rasterized at 1 m once when the city is laid (a few ms), added to the island's ground. The same
   `SkyOpenness.Make` sum runs on it, at 1 m cells and a 60 m reach.
2. **For the walls, the horizon in each of the 8 bearings** (8 bytes a cell, or two RGBA textures). `Kit.shader`
   would weigh the bearings by the wall's normal and multiply its sky light by that. That is a change to the kit's
   shader and to `KitDrawn`'s blocks, in the Materials and Kit modules.
3. **Rooms keep their own light** (`KitIndoors.hlsl`), and the map is used only on faces drawn outdoors.

That is a task of its own (M), worth doing only if the ground's half reads well on the sheet.
