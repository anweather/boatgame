# D26. Islands are made from recipes and biomes, and every island has a beach (2026-11-23)

**Status:** Accepted by the user, 2026-11-23; amended by D55 (the valley isle, fixed from home and read from its file, 2026-12-05). First proposed (the user, 2026-11-23: "start building an island generator, based on parameters for the
island. Each island's biome can be unique, and even esoteric / bizarre, as long as it has at least one beach. We
had some initial theme rules, but I'd like to throw those out.")

- **Decision:**
  - An island is a **recipe**: biome, **landform** (dome, ridge, caldera, mesa, spires, twins, crescent, shelf),
    size, stretch, turn, roughness, peak, 1 to 4 beaches and their width, how much of the shore is cliff, the reef
    (none, fringing, barrier) and its lagoon. The **island maker** shapes the ground from it as plain arithmetic.
  - A **biome** is data: warmth, wetness and **strangeness**; names and colours for its eight grounds (beach, low,
    mid, high, cliff, lake; reef and water shared); the landforms it takes; what grows, roams and hunts there; its
    fish, goods, wrecks, warning signs and oddity. Ordinary and bizarre are the same kind of thing.
  - The recipe of a square comes from the seed (D2): warm round home, colder to the north (the ice wall), warmer to
    the south (the sand coast), wetter or drier in broad patterns, **stranger the farther from home**.
  - **Every island has a landing:** a beach a boat can reach from the open sea with nothing shoaler than 0.8 m
    until the last 40 m. The maker checks it and shapes again until it holds, and as a last resort takes the
    cliffs and reef away.
  - This replaces **D13's four kinds** (high island, atoll, cay, islet, with their fixed shares) and the **themes**
    (each people a tint of the building kit, the glossary's "Building kit") as the rule for what an island is. D13's
    squares, the world's size and its wrap stay until a layout is chosen (`docs/design/studies/gameplay-loop-2026-11-23.md`
    §8: archipelagos are proposed). The home island, the wreck cay and the forest island stay hand-made.
  - It is the **islandmaker** module (`Scripts/IslandMaker/`), using only the world module; `core/Islands` draws
    its islands into PNG sheets so they're judged without Unity.
- **Why:** the user wants every island a new place, strange ones included; D13's kinds made a tropical sea of
  four looks. A ladder of biomes is also a ladder of play (Valheim): each gives goods the others lack, so stalls
  make routes (D25).
- **Reopen if:** the strange biomes read as random rather than as places (then fewer, each richer); a biome can't
  be drawn well from a height map (caves, arches, floating things need ground that isn't one); the landing check
  makes islands look alike.
- **Built by:** this session (`Scripts/IslandMaker/`, `core/Tests.Islandmaker/IslandMakerTests.cs`, `core/Islands`). The
  bridge to `IslandPlan` and the raising is not built.
