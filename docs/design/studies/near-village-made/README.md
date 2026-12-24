# The near isle and its village, made as a place (2026-12-23)

The first strange place a crew ever sails to (ADR D61): 7.4 km from home, five homes, twelve people, reached by raft in the first hours. Made by the method of
the town in the caps (`.claude/skills/make-a-place/`), drawn by the kit bench from where a player stands. It is behind `-near-village-made`, off.

`plan.md`: what it is, why each thing stands where it does, the rounds, what is weak. `kinds.md`: the buildings, the people by name, the triangles.
`key.png` (the village), `isle.png` (the whole isle and the line in), `table.md` (the walks). The pictures are in `pictures/`; `views.json` takes them all again.

## In one breath

A place that makes three things, salt, flax and rope, and looks like them. Over it stands a white tern 36 m high with its wings raised, and over the beach a red
fish on two crossed spars. **Bring the fish under the tern and the gap in the reef is dead ahead**, by day and by their lamps at night. Nobody says so: it is there to be seen.

## See first

1. `pictures/3b-over-the-lagoon-noon.jpg`: the fish coming under the tern, over the lagoon.
2. `pictures/5-the-web-dusk.jpg`: the fire under the web at the end of the day.
3. `pictures/8b-over-the-village-noon.jpg`: pans, homes, rope walk and flax from the hill, and home on the horizon.

## Where the code is

In `unity/Assets/Boat/Scripts/`. Nothing here has been compiled by Unity.

| What | Where |
|---|---|
| the place as one settlement, its own ways, the switch | `IslandMaker/City/NearVillage/NearVillageMade.cs` (`Raised(plan)` gives the old or the new by the switch) |
| the plan D61 fixes, not touched | `IslandMaker/City/Villages/NearVillage.cs`, `IslandMaker/NearIsle.cs` |
| the homes: home's recipes in this isle's dress; the hammock house | `NearVillageKit.cs`, over `HomeVillage/HomeVillageKit.cs` (`House`, `HomeStyle`) |
| what is in each home | `NearInsides.cs` |
| the pans, flax, rope walk, web, stall, well, yards | `NearVillageWorks.cs`, over `HomeVillage/VillageLayer.cs`, which home's own works stand on too |
| the tern and the fish; what lies round the isle | `NearTern.cs`; `NearIsleFinds.cs` |
| the twelve, by name, at dawn, noon and dusk | `NearVillageFolk.cs` |
| the isle as a ground to draw, its palms, where the sea breaks, home on the horizon | `City/Game/NearIsleGround.cs` |
| its rules | `core/Tests.Integration.Islands/NearVillageMadeTests.cs` |

- **The pictures again:** `node tools/kit-bench/scenes.mjs docs/design/studies/near-village-made/views.json <folder> [--only 3-the-gap]`.
- **The maps and the table:** `dotnet run --project core/Islands -c Release -- near-village-map <folder>`.
- The bench gained three things any place can use: a view from kilometres off (`--reach 3400`), the lines where the sea breaks (`MadePlace.surf`) and what lies past its own sea (`--afar`).

## What a builder with Unity does next

1. Compile. Then raise the isle at all: nothing calls `NearIsleHanded.HandIn` yet.
2. Where the village is drawn, take `NearVillageMade.Raised(plan)`, with the plan from `NearVillageMade.WithWays(...)`. Its people are plain data (`NearVillageFolk.At`).
3. The light step with this place's own limit: `new TownLight(plan, height, NearVillageMade.SightMost)`.
4. Colliders: posts, walls, the hammock house's deck and step, the rope along the hill path. The climbing web is for climbing later; nobody can yet.
5. The palms: keep the isle's own off the works, the hill in front of the shoulder and the finds, and plant the rope walk's (`NearIsleGround.Clear`, `NearVillageWorks.WalkPalms`).
6. Lamps: the tern's five, the fish's, the two at the gap, then the web's. They are what a crew at night steers by.

## For the user to decide

- **The tern and the fish.** A 36 m sign is a great work for twelve people. It is what makes the isle known at 3 km. Keep it, and that size?
- **The hammock house** is a sixth roof, no home. Free to any crew, or a coin a night?
- **Maru**, who came in alone on a raft nobody here had built, and the hammock on the far side no one speaks of. A thread to follow, or only a feeling?
- **Isako and the old net-mender at home are brothers** who can no longer cross. It asks for a parcel.

## What would change in D61

Nothing was changed. If it is opened again:

- **Rope is made here and cannot be bought.** D61 sells salt and flax. The sixty metre rope walk is the thing one remembers, and a raft wants rope.
- **The kept ground is too small.** It ends 46 m west of the fire; the far flax runs to 58 m, on ground the isle's own shape makes. It happens to be flat enough. Keep it to 60 m.
- **The palms.** 1,280 palms stand on an isle that buys coconuts because it has none. Either they are a kind that bears no nut, or that is said in the talk.
- **There is no low water.** The game has no tide, so the reef lies 0.4 m under all day and the gleaners always wade.
- **The crew's bed** (the hammock house) and **the sign** should be named in D61, so nothing else is laid on the hill or on the line through the gap.
