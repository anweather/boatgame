# B82. Rocks on the islands

**Size:** M · **Milestone:** M1

## Goal

The user, 2026-11-17, after the first playtest: "We should add some sort of rock features as well. If we don't have any rock models, we can always pull some from the 5e game." Today the land shader colours steep ground as rock (`Land.shader`), but there are no rocks to see or walk round.

## Build

1. Boulders and outcrops on the islands: on the high island's ridge and slopes, along the coming path (B81), at the foot of cliffs and scattered on beaches; few or none on a cay. Placed by the seed (D2), with colliders a player walks round or climbs over.
2. Look first at the 5e game's rocks (`C:\Users\Andrew\Development\5e-compatible-game`, `unity/Assets/Prototype/Scripts/LandRocks.cs`, `RockSpire.cs`, `Shaders/TerrainRock.shader`, its main branch): copy what is good, rework it to fit (D1: copy, never depend). Else make them from numbers. Say which, and why.
3. Built on the islands' worker threads like the rest of the land, coarser far off.

## Done when

- Counts of rocks by island kind for seed 1 (a table); none floating or buried (each rock's lowest point within 0.3 m of the ground under it).
- Pictures (`docs/backlog/pictures/B82/`): the home island's slope, a beach, from the sea.
- Frame rate on the island views (the 7% rule); the check layers the change touches.
