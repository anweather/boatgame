# D18. Built things come from the building kit (2026-11-21)

**Status:** Accepted (asked for by the user, 2026-11-21, on B222: "make sure we have a 'design system' here too
where we can reuse these assets and themes for future structures"; built in B223)

- **Decision:** every built thing in the world (the dock, the huts, the shelter, the canoe yard, a bench, and what
  comes later) is put together from one **building kit** (`Scripts/Land/BuildingKit.cs`): a few looks (worn and
  fresh plank, log, pole, coir rope, thatch, woven mat, stone, cloth), each one material painted from numbers, and
  a few parts (post, beam, lashing, plank, decking, thatched pitch, wall panel, stone footing). A structure is a
  recipe of parts; it never makes a material of its own.
- **Themes, not new art:** each island's people have a theme (`KitPalette`), a tint over the same looks; the home
  village's is the looks as painted, the forest island's darker wood, basalt and bark. A later island adds a
  palette, not new parts or materials.
- **Why:** structures made each with its own materials and shapes drifted apart (a flat slab of stretched wood for
  the dock, a box for a trestle) and each new one cost new art. One kit keeps the look soft, true and simple
  everywhere, and makes a new structure cheap.
- **As built (B223):** the dock (B222's planks, bearers, lashings, piles wet below the tide line), the shelter and
  the huts' thatch, the canoe yard's trestles and a new bench by the fire come from the kit; the village's own
  material fields are filled from it. Not yet: the shrine's and the raft's own shapes (they take the kit's
  materials where the village hands them on). How to use it: `unity/docs/building-kit.md`.
