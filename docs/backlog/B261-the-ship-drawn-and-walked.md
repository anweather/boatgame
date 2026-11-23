# B261. The ship drawn from the kit and walked on every level

**Size:** M · **Milestone:** M1 · **Needs:** B260 · **The user, 2026-11-22** (D21)

## Goal

The ship of B260's plan in the game: seen, boarded, and every level walked. The look the user showed (a photo of a small tourist pirate ship; not kept in the repo): a dark planked hull about four times as long as it is wide, low in the middle and stepped up at each end; a raised deck at the back with the wheel and windows in the flat stern under it; a raised deck at the front with a railing and a long pole out over the bow; three masts, the middle one tallest, each with cross yards and the sails rolled up along them; rope ladders from the rails up to a small platform high on the middle mast; turned railings all round; flags at the mast tops.

## Build

1. Every part of the plan drawn from the building kit's parts and looks (D18): the planked hull, decks, stairs, the hatch and ladder, turned rails, the stern's windows, the masts, yards and furled sails, the crow's nest, the pole over the bow, the cabin's walls and door, flags.
2. Walkable: each deck, the stairs, the ladder down and the cabin, by one's own feet as on the raft's deck, under way and in a swell; the rails keep a walker aboard.
3. The debug menu's ship and the dock's bell bring this ship; a save with the old ship loads as this one.
4. Two players see each other on every level.

## Done when

- Pictures from the build (`node tools/views.mjs`): beside her, from the dock, from the wheel, the main deck, the fore deck, the lower deck and the cabin, in `docs/backlog/pictures/B261/`, for the user.
- A scripted walk from the lower deck up to the wheel, forward to the fore deck and into the cabin, under way in a 1 m swell: every step on a deck, never through a wall or overboard (the tool's line).
- `net.mjs` with the ship: two players on different levels each see the other where they stand.
- The frame rate of a view from her wheel within 10% of `aboard-fair`'s kept line; her triangles and draw calls in the log.
- The check layers the change touches.

## Not in this task

- The sea kept out of the inside and the light below (B265): until then the lower deck may show the sea through the hull, said in the log.
