# The chalk city's harbour quarter, made fresh (2026-12-23)

The harbour and the way up: the shipyard with the crew's ship on her slip, the quay, the main street, the wool market, the great
wool hall at the top and the white horse over it all. 47 buildings of nine kinds, 154 people in 38 homes, every one furnished.
The old city's code is untouched; this stands beside it (`unity/Assets/Boat/Scripts/IslandMaker/City/ChalkQuarter/`).

- `plan.md`: its five, why each way is there, the rounds and what was wrong in each, what is weak.
- `kinds.md`: each building against the guide, and what everything weighs.
- `walks.md`: how far each home is from water, a green, the market, its work and the landing.
- `key.png`, `plan.png`, `flow-dawn.png`, `flow-noon.png`, `flow-dusk.png`: the maps. `pictures/`: the set, taken by `views.json`.

## Look at these first

1. `pictures/01-from-the-sea-low-sun.jpg`: the first sight of it, from 300 m out.
2. `pictures/04-fleece-street-noon.jpg`: the main street under its cloths.
3. `pictures/i06-sawyer-innight.jpg`: a family at home in the evening.

Then `16-ship-state-1` to `-5` (her five states), `12-yard-from-above-low-sun`, `02-landing-dusk`, `i11-hall-nave-inday`.

## Make it again

    dotnet run -c Release --project core/Islands -- chalk-quarter <folder>
    node tools/kit-bench/scenes.mjs docs/design/studies/city-from-ground/quarters/chalk/views.json <folder> [--only <names>]
    dotnet test core/Tests.Islandmaker --filter "FullyQualifiedName~ChalkQuarterTests"
    dotnet test core/Tests.Islandmaker --filter "FullyQualifiedName~ChalkWalkTests"

The ground key is `chalk-quarter` (her frames standing); `chalk-quarter-1`, `-3`, `-4` and `-5` are the ship's other states.

## What a builder with Unity does next

1. Open the project once, so Unity takes in the new files (their `.meta` files were written by hand).
2. Lay the ground key `chalk-quarter` with the settlement drawer and walk it with the game's own body, from the landing stage.
   The test walks what is drawn; the game's colliders have not been tried.
3. Look at the rooms with the game's lights. The rooms' lighting (`KitLit`, `KitIndoors.hlsl`) came from
   `feature/quarter-stilt-inside`, so whichever of the two lands second has a clash to settle in `Kit/KitRecipe.cs` and
   `World/IndoorLight.cs`.
4. Give the people of `ChalkQuarterFolk` to the game's own people.
5. Measure it on the machine it must run on. It weighs 154,068 triangles plain and 736,474 if everything were drawn whole at once.

## For the user to decide

1. **Whose ship stands on the slip?** `docs/design/studies/CURATOR-chalk.md` arrived on this branch while the work was going on. It asks for the
   crew's finished ship (`feature/ship-made`) to be merged in to replace the one here. That was not in the brief this was made
   to, so it has not been done. The slip has room for a ship 28 m long, and `ChalkShip.cs` is the only file that draws her.
2. **The slip is open to the sky.** The guide puts a thatched roof over her. Without one her ribs stand over the quay's roofs from
   the sea, which the brief asked for.
3. **The wool hall is bigger than the guide's**: 21 by 54 m and 27 m high, against 14 by 40 and about 20. At the guide's size
   it did not show over the town from the water.
4. **The main street climbs as steeply as 1 in 6** at its worst; most of it is gentler.
5. **The sheer legs are 29 m**, against the guide's 15, to stand over a ship of this size.
6. **A stream in a stone channel** (the Bourne) runs beside the main street. The guide has only wells and springs.
7. **Red is kept** for the ship's flags, the hall's banner and the old captain's figurehead, so it always means the yard or the hall.
