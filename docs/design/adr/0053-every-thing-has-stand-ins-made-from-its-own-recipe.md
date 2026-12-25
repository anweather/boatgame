# D53. Every thing has stand-ins at distance, made from its own recipe (2026-11-30)

**Status:** Accepted (the user, 2026-11-30, answering the four questions in `../lod-standins.md`, F46): a city's skyline from 12 km, fading in over the first 2 km; at night lamps and fires **and lit windows** (F53); other boats seen until the horizon or the haze hides them; after the city, boats (F48), trees (F49), the village (F50), then rocks, props and people (F51). Numbered D53: D52 is the crew's roles. Asked by the user,
2026-11-30: "Everything needs cheap LoD models for distance" (`docs/work/RULINGS.md`, "Everything has cheap distance
stand-ins"). Builds on the ruling of 2026-11-24 ("Islands far off are a cheap stand-in that gains detail as you come
closer, made on demand"), D20 (the far field drawn from the world) and D22 (modules), and on F40's hand-over and F44's
city drawn with its island. The survey and the order of work: `../lod-standins.md`.

- **Decision:** every drawn thing (a city's buildings and walls, a village's huts, trees and plants, rocks, boats,
  props, loose things, people) has **stand-ins**: cheaper shapes by distance, made by the same recipe or code as its
  whole shape, on a worker, when its island is made or raised or the boat is built. None is made by hand.
  - **Four levels:** **whole** (as today) within the thing's near line, **plain** (its small parts left out and round
    ones squared) to 600 m, **block** (the recipe's `block` list, merged by tile) to the island's shown line (2.5 km),
    and **far**, part of the island's far shape from there out.
  - **A great city's far level is its skyline:** a roof quad a building on its block's height, its landmarks as blocks
    and its night lights as points, made by the city from its plan and drawn by `FarShapes` beside the island's far
    shape, with the far shape's shader, air and fade: three draws and at most 2,000 triangles a city (C31's bars).
    Not baked into the far shape (the far module stays apart from the city's recipes) and not impostor cards (a picture
    of the near city is a read the far field forbids, and a card shows its flatness).
  - **No pop at any level's line:** across the island's hand-over band (2.5 to 2.0 km) the far shape and the skyline
    fade out by alpha over the shown island, as F40 does; within a shown island, Unity's `LODGroup` cross-fades by a
    dither over about half a second; a thing that stops being drawn fades out the same way.
  - **`LODGroup` inside a shown island, our own showing beyond it:** the levels within 2.5 km are `LODGroup`s with
    shares worked out from metres (`Reach.Share`); past it nothing has an object and the far path draws (`FarShapes`,
    `Islands`, `Reach`). A boat has an `LODGroup` near and its block drawn by the far path past 2.5 km.
  - **The distances are metres in one plain table** (`StandIns`, beside `Reach`, tested in the core), never screen
    shares typed into a component.
  - **Draws, triangles and mesh memory are measured** by `FrameMeter` and kept by `bench.mjs` as frame times are; a
    task's stand-ins must keep a city within C31's bars (150,000 triangles and 100 draws whole, 20,000 and 30 as
    blocks, 2,000 and 3 far) and every view within its kept line.
- **Why:** F44 hid a great city until its island is shown, so from the sea beyond 2.5 km only its smoke showed; the
  user wants the city seen from the sea, and everything cheap at distance. The recipes already hold the cheap shape
  (C31's `block` lists, costed but never drawn), most kinds already have two shapes from one code, and F40's fade
  already removes the far hand-over's pop. Using what is there keeps each stand-in matched to its whole shape for
  free, and keeps the far field's rules (D20) and the module map (D22) as they are.
- **Reopen if:** the cross-fade's dither shows as shimmer the user dislikes; a level's line pops in T130's survey
  however it is faded; the `LODGroup`s' cost on the main thread shows in the frame meter; or the Mac cannot hold a
  city in view within its line even with the skyline and blocks.
