# B282. The ship lies afloat at her berth

**Size:** S · **Milestone:** M1 · **Needs:** B260 · **Found by the ship's first run in Unity**

## Goal

At her berth by the dock's head the ship rests aground: she draws 2.90 m in 1.1 to 3.3 m of water. A load lays her afloat a metre higher and she drops back onto the bed; B260's hull then slid 4 to 9 m, B273's settles within a metre. `OwnRaftPlan.ShipOff` looks for deep water where she is laid, but her 6 m painter takes her into the shallows by the post.

## Build

1. She is berthed where the water is deeper than her draft by a stated margin at the lowest sea the game has, over her whole length and the swing of her rope: a berth further out with a longer rope or a mooring off the dock, by the plan's numbers. A player can still get aboard from the dock (say how: a gangway, a boat, a swim and the ladder).
2. A guard: the bed under her keel at her berth, at load and after a minute.

## Done when

- `landing.mjs ship` at the dock: under 0.5 m from where she was saved, 10 times in 10, and the water under her keel 0.5 m or more all along her.
- The way aboard from the dock walked by the scripted player.
- The check layers the change touches.

## Not in this task

- The ship drawn (B261).
