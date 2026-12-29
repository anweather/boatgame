# A castle town, land first (`Boat.CastleTown`, #1824)

A lord's castle over the ocean, his road down to the ships, and the walled town along it, laid from a recipe (`Resources/CastleRecipes/castle.json`). It has a planner of its own beside `../FreshCity/`, as the city of ships has: two walls, moats, a road that must climb and alleys under the houses are its form, and that planner knows none of them.

| Step | File | Gives |
|---|---|---|
| the recipe | `CastleRecipe` | every value with its default, what it is (`Held`) and its bounds |
| 1 the island | `CastleLand` | the pine island before anybody came: cliff, climb, bay, stream |
| 2 the plan | `CastlePlan` | walls, gates, streets, squares; `CastleLine` is a line on the ground |
| 3 the ground | `CastleGround` | streets, squares and ward levelled, moats and basin dug, the stream led |
| 4 the plots | `CastlePlots` | every building's place; a house over an alley's mouth has a passage |

- **Its frame:** x is east, z is north, y is up, metres; the cliff is west, the bay east. A `Vector2` is east and north.
- **May reference:** `Boat.World`, `Boat.FreshCity` (the recipe's text). No scene, no Unity component, any thread. **Shaders:** none. **Its faces:** none yet; nothing in the game asks for it.
- **See it:** `node tools/castle-town/make.mjs`. **Prove a change:** `core/Tests.Castletown`.
- **Doc:** `docs/research/looks/the-castle-town/README.md`.
