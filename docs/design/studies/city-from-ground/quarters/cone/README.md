# The smoking cone's landing quarter (2026-12-23)

The landing, the one stair and the fire temple of the city on the smoking cone, laid fresh on its own hand-shaped mountain: 49 buildings of eight kinds on
seven terraces, 110 people in 38 homes, inside and out. Made as `.claude/skills/make-a-place/` says, drawn by the kit bench from a person's eye. The old
city's code (`CityLayouts`, `CityThemes`, `City/ConeKit.cs`) is as it was; this stands beside it.

`plan.md`: its five, why each way is there, how it holds to the town's checklist, the rounds, what is weak. `kinds.md`: each building against the guide and
what it costs. `key.png`, `flow.png`, `table.md`: the plan, who walks where at dawn, noon and dusk, each home's walks. `pictures/`: the 52 pictures,
taken again by `views.json`.

**First to look at:** `pictures/1-from-the-sea-dusk.jpg`, `pictures/2b-the-gate-dusk.jpg`, `pictures/4-needle-low-sun.jpg`. From inside: `pictures/21-weaver-from-the-stove-in-noon.jpg`.

## Where the code is

In `unity/Assets/Boat/Scripts/IslandMaker/City/Cone/`. Nothing here has been compiled by Unity.

| What | Where |
|---|---|
| the mountain, its terraces, crater, ramps and cover | `ConeLandingGround.cs` |
| who and what each building is, a line each | `ConeLandingData.cs` |
| the plan: streets, stairs, waters, greens, smokes, the shortest walk between two places | `ConeLanding.cs`, ground key `cone-landing` |
| the pen: walls in courses with arches and glass cut in them, steps, vaults, trees, lamps | `ConePen.cs` |
| the buildings | `ConeHouseKit.cs`, `ConeWorkKit.cs`, `ConeTempleKit.cs`, behind `ConeLandingKit.cs` |
| what stands in them | `ConeRooms.cs` |
| all that stands between them | `ConeLandingWorks.cs` |
| the people's places | `ConeFolk.cs` |
| its rules, and the person who walks it | `core/Tests.Islandmaker/ConeLandingTests.cs` |

- **The pictures again:** `node tools/kit-bench/scenes.mjs docs/design/studies/city-from-ground/quarters/cone/views.json <folder> [--only 2-landing]`, about four minutes for all.
- **The maps and the table:** `dotnet run --project core/Islands -c Release -- cone-landing-map <folder>`.
- **The bench learned:** smoke that leans with the wind, lit by the sun and from under by fire (`water.hlsl`, `BenchSmoke`); coloured glass that shines when lamps are lit; 64 lamps in place of 40.

## What a builder with Unity does next

1. **Compile.** Then draw the ground key `cone-landing` in the test ground's scene (`CityTestGround`), as the cap landing's is, and walk it by hand.
2. **The plume.** It is the city's signature and the game has none yet: a leaning column of smoke, its underside lit by the crater at dusk. The bench's is a march through noise, 44 steps a pixel;
   the clouds' own pass may take it. Its way must be the day's wind. `ConeLanding.Smokes` says where each smoke rises, how high and how far it leans.
3. **Light.** Glass that shines from within, the lava lake's own light, and few real lamps: the stair's first, then the furnace mouths. Every light is a recipe's glow; the ones in
   the look `kit.linen` stand for daylight at a door and must not be drawn or lit at night.
4. **Colliders.** Floors, roofs that are streets, 16 flights, the high stair, the temple's two stairs and the tower's winding one. The ground stands 0.45 m
   behind each terrace's face (`ConeLandingGround.Behind`), so what is walked over that strip is the paving or the roof.
5. **Doors.** Their leaves are drawn standing open against the wall; they are not yet hung on hinges (`KitLeaf`).
6. **Distance.** Whole near, plain past it: made here. The block level is made; a skyline and the trees as copies of one are not. Rooms go in the recipe's `within`, which the plain level leaves out.
7. **The island.** This ground is its own 900 m square. Whether the cone's island is shaped to it, or it to the island, is the next question.

## For the user to decide

- **The crater is broken open behind the temple,** with a lake of fire in it. The guide has a crater lake of water and a temple on "the best ground". Keep the fire?
- **The temple is far larger than the guide's** (32 m of pumice horns over a 7 m drum, for the guide's 8 m in all), and has a hall inside; the guide has only the open court.
- **Every roof is the street above.** The guide says "often level"; here always, so one walks down a street on the roofs of the row below.
- **Glass** is the city's rare colour and a trade of its own, beside obsidian. The guide has no glass-blowers and no potters: add them to `goods.md` and `people.md`?
- **The market is above the works,** two flights up, not at the quay, so the smoke stays under and east of it. The inn stands on the market, 93 m from the quay.
- **Cloth, ropes and lamps of glass** stand where the guide has sulphur torches in cairns.
