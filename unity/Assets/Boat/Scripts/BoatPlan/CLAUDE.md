# The boats' plain plans (`Boat.BoatPlan`)

What a boat is, as plain C# (R20): the design, the hull's shape and sums (`HullPlan`, `HullShape`, `HullWater`, `Fin`,
`BoatWeight`), the ship's plan, the lashings, the own rafts' places, the grips, the sail's cloth (`SailCloth`), the boat's
network face (`ISharedBoat`) and its body (`IBody`). It is not the boats in play (`Scripts/Boats/`, still the game's).

- **Faces:** `ISharedBoat` (what the network sends of a boat), `IBody`; the land handles boats through its own face.
- **May reference:** `Boat.World`, `Boat.LandPlan`, `Boat.Sea`.
- **Shaders:** none. **Tests:** in `core/Tests.Boats/` (the boats' project, R21 to come: `HullWaterTests`, `ShipPlanTests`, ...).
- **Prove a change:** `picked.mjs --run` (it picks the boats' and the ship's projects; `--long` for the ship's sailing), the
  lint, `compile.mjs`, the quick scripted run's hash (the boats' sailing).
- **Gotchas:** the ship's `Beam` constant is `Breadth`; the plans are sums with no Unity object: a component only calls them.
- **Doc:** `../Boats/CLAUDE.md`.
