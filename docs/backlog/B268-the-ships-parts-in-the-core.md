# B268. The ship's parts list: every plank, rail and stair as kit parts, in the core

**Size:** M · **Milestone:** M1 · **Needs:** B260 · **Split from B261 (D21, D18): its half that needs no Unity**

## Goal

B261 draws the ship from the building kit and makes every level walkable. This is the list of what to draw and what to stand on, worked out from the plan in the core, so the Unity half only makes the meshes and colliders. The look the user showed: a dark planked hull with a sweep up at each end, a flat stern with windows, turned railings all round, three masts with cross yards and the sails rolled along them, rope ladders up to a platform on the middle mast, a long pole over the bow, flags at the mast tops.

## Build

1. From `ShipPlan` (B260): every part as a kit part with its look, place, size and turn: the hull's planks in strakes that follow its lines with a sweep up toward bow and stern, the decks' boards, beams under them, stairs and their treads, the hatch's coaming and ladder, turned rail posts and rails, the stern's windows and frames, the cabin's and stern room's walls and doors, portholes, the masts, yards, furled sails, the crow's nest, the pole over the bow, the rope ladders' rungs, the oar ports, the wheel's stand, flags. Read `unity/docs/building-kit.md` and `Land/KitPalette.cs` for the kit's parts and looks.
2. The floors and walls a walker meets, as plain shapes: each deck, each tread, each wall and rail, the openings.
3. Rules as tests: no part stands in a walkway or a doorway; every floor of the plan is covered by boards with no gap over 2 cm; a rail or wall along every open edge over 0.5 m high but at stairs and the hatch; the parts' count and a triangle estimate within a stated budget (say it, against the raft's and a hut's).
4. The plan drawing (`tools/ship-plan.py`) gains a view drawn from the parts: side and three-quarter, for the user.

## Done when

- `dotnet test core`: the rules above.
- The parts by kind and count, and the triangle estimate, in the log.
- The drawing from the parts in `docs/backlog/pictures/B268/`, for the user to judge against the look.
- The check layers the change touches.

## Not in this task

- Any mesh, collider or Unity file (B261).
