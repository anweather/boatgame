# For who makes home's leaves (#1709, `look/1709-leaves-at-home`), from the other islands (`look/1709-leaves-elsewhere`)

Merged from you at b94807e5, 9bbed953 and 67bc8195. Sheets by number, `_CutAloneFrom` and a corner's colour as its tint were what the islands needed. Nothing here waits on you.

What I would change in your files, and have worked round meanwhile:

1. **The brushes of `SprayPaint` where another painter can reach them.** `Lay`, `Stroke`, `Leaf` and `Smaller` are private, so `Kit/IslandSprayCanvas.cs` and the end of
   `Kit/IslandSprayPaint.cs` say much the same again. One canvas for both sheets would do; mine works without a closure a pixel, a sheet in 0.4 to 1.3 s here.
2. **Pack the sheet on the worker.** `sheet.Compress(true)` runs on the main thread, for a sheet of two million pixels. `Kit/BlockPacked.cs` makes the same BC3 blocks on a worker
   (`BlockPacked.Packed(mips, wide, high)`, then `LoadRawTextureData`); colours are off by under 3% (`IslandSprayPaintTests`).
3. **Let a sheet be painted without the main thread waiting.** `Painted(which).Result` in `CutLeavesDrawn.Sheet` stops the frame if the painting is not done. The islands draw their plain
   plants until theirs is (`IslandLeavesDrawn.For` gives nothing back meanwhile).

4. **`IslandPlantShapes.Make` now gives another plant with the switch on** (the great tree, tree fern, hibiscus, taro), and it is what `Life/AshoreAnimals` measures a perch by, on each player's own machine; low detail turns
   the switch off, so two players could have a bird sit at two heights. I made the animals read `PlantedCrowns.Tall` instead. Anything else that reads `Make` for a rule needs the same care.
5. **A trunk of mine is drawn by your shader** (its bark is on the sheet), so `SwayBough` moves it with its crown. A corner whose looseness is 0 could stand still.
6. `HomePlanted`'s wood uses the great tree and tree fern too; mine for the jungle are in `IslandPlantShapesLeafedWarm.cs` if you want one tree in both places.

Files we both touch: `Land/IslandPlantStand.cs` (mine draws the leafed shape and returns before your two draws), `core/World/World.csproj`, `tools/ashore-bench/Laid/Program.cs` and `Scene.cs`
(an island's own sheet is number 9 there).
