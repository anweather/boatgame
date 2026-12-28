# The leaves (`Boat.Leaves`)

Leaves with a drawn edge (#1709, `-cut-leaves`) and the drifts an island's plants and ground colours share (#1788, out of the base), below the plan, the kit and the look, which all draw plants.

- **Faces:** `CutLeaves.On` (the kit turns it off where a machine cannot).
- **May reference:** `Boat.World`, nothing else.
- **Shaders:** none; the leaf's own is the look's `CutLeaf.shader`.
- **Tests:** `core/Tests.Leaves/`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, the lint, `node tools/make/compile.mjs`.
- **Files:** `CutLeaves` (the switch, the flat pieces, which picture lies where), `CutPieces` (the faces a picture is laid on), `IslandLeaves` (each kind of island's sheet), `LeafSheetsHeld` (at most two
  sheets on the card), `PlantFields` (#202: smooth noise at three widths, from the island's seed alone).
