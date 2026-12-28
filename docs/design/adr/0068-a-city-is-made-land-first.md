# D68. A great city is made land first, from a recipe (2026-12-27)

**Status:** Accepted (the user, 2026-12-27, after the first pictures of the chalk city laid so, #1792: "Yea let's move all cities to the new
plan. We should get this to the point where we can stamp out a new city in ~15 minutes if we have the requisite materials and props figured
out already.").

- **Decision:**
  - **The order:** the land with no city in mind, and what water does to it; the land read; districts, each for a reason; the main ways;
    then people level the ground where it is worth it; side streets; plots; work and life. No step mends an earlier one.
  - **What makes a kind itself is data:** one recipe a kind (`Resources/CityRecipes/<kind>.json`), read by the same C# in the game, the
    bench and the tests. A rule that only one sort of ground needs is a class of its own that a recipe's value asks for.
  - **A kind is judged by its promises and its pictures:** `tools/cities/make-city.mjs` makes one sheet of both. A stranger tells the kinds
    apart from a grey plan.
  - **Today's planner gets no more mending.** It lays each kind until that kind has moved.
  - **The hulks do not move:** they have no ground. They keep a planner of their own.
- **What goes when the last kind has moved, and the towns round the cities with them** (`TownPlans` lays those by the same code):
  `CityLayouts`, `CityPatterns` but for the hulks' rule, and what mends their plans (`CityKnits`, `CityHousing`, `CityRowFill`,
  `CityRehoused`, `CityMending`, `CityHooks`, `CityForks`, `StreetBedLaying` and their like; brief 505 counted 43 files, 8,944 lines).
  **What stays:** the plan record (`CityPlan`), the paving, squares, kits, walls, people, and all that reads them.
- **Why:** beside today's way on the same island the new way had no house off its street, about a fiftieth of the earth dug, and under two thirds of the triangles
  (`docs/research/looks/fresh-city/README.md`); the cone and the stilt city came from recipes in minutes
  (`docs/research/looks/city-recipes/README.md`).
- **Not decided:** what happens to a city in a save that exists; whether the world's islands are made to suit their cities or the cities take
  what they get.
- **Reopen if:** a kind made so is worse at eye height than today's, or two kinds cannot be told apart in grey.
