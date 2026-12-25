# D33. The sea has seascapes: open ocean, scattered seas and archipelagos (2026-11-23)

**Status:** Accepted by the user, 2026-11-23; its shares and sizes amended by D63 (accepted, 2026-12-23). The world radius is 2,000 km (the user, 2026-11-24, K01;
`WorldShapes.NewGameKm`) and the world 240 by 120 km (W02). First proposed (the user, 2026-11-23: "I'm wondering if we
have too many islands ... what's the visual distance that we see? I don't want to have just like 1 million islands on the horizon at all places, maybe it's
an archipelago area that has more density of islands")

- **The finding:** with D13's squares (an island in 62% of 6 km squares) a crew on deck sees a median of 17
  islands on a 2,000 km world (the new game's radius since F01), and no point of the sea has none in sight
  (`islands horizon`, `docs/design/studies/core-first-plan-2026-11-23.md`).
- **Decision:** the sea is cut into **seascapes** by a broad pattern from the seed (80 km, wrapping with the
  world), ranked to their shares: **open ocean** 55% of the squares, one in twenty holding a lone island;
  **scattered seas** 35%, two in five holding one; **archipelagos** 10%, each square a cluster of three to seven
  islands 0.4 to 2.6 km round a main medium or large one, most of them islets and small, seven in ten sharing its
  biome. No island's land comes within 250 m of another's or of the hand-made islands; the squares round home are
  scattered seas. Great sites keep 9 km apart (15 km from a city), no longer by squares (`IslandLayout`,
  `WorldSites.Make(seed, placed)`).
- **On seed 1:** 547 islands (16 in the open ocean, 130 scattered, 401 in 80 archipelagos). From the deck in clear
  air on the 600 km world: none in sight over a quarter of the sea and 43% of the open ocean, a median of 5 in
  scattered seas and 18 in an archipelago; on the 2,000 km world 11%, 19 and 51.
- **Settled since:** the world radius and the world's size (the status, above); the shares stand as decided here, and a
  wider mix of island sizes, archipelagos fewer, is for later (I28, #935).
- **Reopen if:** the open ocean is too long a crossing for a raft (an islet or a cay as a stop is the remedy);
  archipelagos crowd the frame rate (their far shapes are many and small).
- **Built by:** `Scripts/IslandMaker/IslandLayout.cs`; `core/Islands/Horizon.cs`; `IslandLayoutTests`; the chart
  draws the seascapes. The game still uses D13's squares until K02.
