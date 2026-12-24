# The worn gorge (#203, #233, D35)

One gorge, whole, on the pine island nearest home (seed 1, key 537460770, 24.5 km). Behind `-worn-gorges`, off. Never seen in Unity: the pictures are the
ashore bench's, by the game's own shaders. [Before and after](before-and-after.jpg), [morning and evening](morning-and-evening.jpg).

## The walk

![](1-from-the-sea.jpg)
Between two grey headlands the pines dip to a stream, and a white thread hangs over them. ![](2-the-bend.jpg) A cairn of white stones, then another; the banks turn to walls and the
bridge crosses the strip of sky. ![](3-the-pool.jpg) Past the bend, 112 m off, the falls. ![](4-behind-the-falls.jpg) The cairns go on round the pool and behind the water.
![](7-the-map-in-the-cave.jpg) In the cave the islands round this one are pecked into a slab as they truly lie (north up, 30 km); small boats lie before it, left by those who came.
![](9-the-way-up.jpg) A ledge climbs the wall toward the falls, turns, and comes out at the bridge. ![](8-the-bridge.jpg) Its board shows two figures: two at most.
![](5-from-the-bridge.jpg) Two planks are gone past the middle; under them the water is 4 m deep. ![](6-the-far-side.jpg)

## Where it is

- Rock: `Scripts/LandPlan/Gorge/`: `GorgeLine` (the plan), `GorgeSolid` (rock or air), `GorgeSkin`, `GorgeRock` (an `IBrokenRock`, so `BrokenCliffsStep` streams it), `JoinedRock` (beside `-broken-cliffs`).
- Water `GorgeWater`, `GorgeWading`; things `GorgeThings`; the bridge `RopeBridge`, `BridgeCrew`; ferns `GorgeGrowth`; asked of an island by `MadeIslands/GorgesAnswered`.
- In Unity: `Land/Raising/GorgeRaisingStep`; `GorgeRock.hlsl` under the keyword `_ROCK_GORGE`; `GorgeWater`, `GorgeFalls`, `GorgeThings` shaders.
- Pictures: `node tools/ashore-bench/bench.mjs draw 1 537460770 out/ --plants --gorge --cliffs --eyes "g40:3.2:1.65>8:0:12"`: metres from the lip, metres to the way's side, up; `b` on the bridge, `w` on the ledge.
- The bridge alone in a browser: `node tools/walk-code/bridge.mjs bridge.html` (the game's own rule).

## On the walking page, and what was mended by it

The place `the-gorge` of the walking page (`tools/walk-page/README.md`): the same rock, water and bridge, painted by these very shaders turned into the browser's
language (`hlsl.mjs`). [The study's pictures beside the page's](on-the-page.jpg); [before and after](mended.jpg) in the game's own shaders, at 7:20, 10:00 and 18:00: the beach, the stream, the pool.
Mended in the game: the stream is clear water with torn foam that goes down with it and breaks white round stones (`GorgeWater.shader`, `GorgeWater.Broken`), and keeps to its bed; rock, moss, gravel and
soil blend and are torn by noise, no longer cut along triangles (`shares` in `BrokenCliff.shader`); near by the granite shows crystals and straight split planes, not a noise's winding lines
(`GorgeSplits`, `GorgeCrystals`); grass thins out beside bare ground (`GrassPlan`); boulders lie only where something holds them; the slab is hewn stone, the small boats stand on a shelf; the falls take
the sun only where it reaches them. Still weak: `FallsMist.shader`, shared with the forest island, takes the sun in the shade too (the page does not); the stream near the sea goes flat at sunset;
rock farther off than some 10 m is soft; the pines, birches and heather are the island's, not the gorge's.

## The others

Add the biome to `GorgesAnswered.LookedAt` once somebody has looked at it. Tried on six more of seed 1: all are made. Glowmoss 538378304 and bamboo 534314976, 537853936 walk with no
wrong step. **Not ready:** moor 538247280, whose bridge is over no deep water; moor 537198736 (one step); jungle 537722720, the dinosaurs' island (138 steps of the stream too steep).

## The falls of #1707, to join

`look/1707-the-falls` was pushed at 04:44 on 2026-12-24, while this was being finished, its `rock.bin` still to follow and no report on it, so it is not merged here. This gorge has its own fall
(`GorgeFalls.shader`, the sheet of `GorgeWater`). To join them once that branch reports: it draws only where `FallingHanded` answers (the Evening Door), so nothing is drawn twice; hand it a
`FallPlace` from `GorgeLine` (`Lip`, `lipHigh`, the first step's `down`, the pool's level), ask its `Rock` of `GorgeRock.TopAt`, and drop this sheet and, if its mist is lighter, this spray. Three files
clash, each by both adding: `World.csproj`, `KeptLand.cs` (not touched here, from the stack), `WorldSound.cs` (both give the roar a place).
