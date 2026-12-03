# D31. Biomes are balanced over the world (2026-11-23)

**Status:** Accepted by the user, 2026-11-23. First proposed (the user, 2026-11-23: "Yep, rebalance next.")

- **Decision:** a square's biome is drawn by the seed (D2) with weights, not taken as the best fit. A biome's
  weight is its fit to the square's warmth, wetness and strangeness raised to the 12th power (so climate decides
  where it lives), times a **balance** worked out once for each world: over every square's climate, the balances
  are adjusted twelve rounds until each biome's expected part of the world is its **share**. Shares: palm isles,
  green downs, pine fells and wind moors 1.4; the sleeping giant, the geode, glass dunes and lodestone red 0.7;
  the rest 1.
- **Why:** taking the best fit let one biome whose climate sits in the sea's middle win most squares: Risen reef held
  148 of 518 islands. Now (seed 1) every biome holds 17 to 36, the ordinary ones most, and home's neighbours are
  palm isles, green downs and mangroves.
- **Reopen if:** a biome's islands end up in a climate that doesn't suit it (raise the power); the shares should
  follow the song or a region rather than the whole world.
- **Built by:** `Scripts/IslandMaker/BiomeChoice.cs`, `IslandRecipe.ClimateOf`, `Biome.share`;
  `core/Tests.Islandmaker/BiomeBalanceTests.cs`.
