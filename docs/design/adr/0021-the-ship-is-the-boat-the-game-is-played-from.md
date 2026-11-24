# D21. The ship is the boat the game is played from (2026-11-22)

**Status:** Accepted (the user, 2026-11-22: "I'd like to have a bigger boat ... a pirate ship style boat with many
oars that maybe you can control as one person so it's not super realistic, and then three masts with sails and a
wheel ... and an interior to the boat. Let's start figuring out that style of boat and use that as our test vehicle
for the whole world. The beginning of the game is just a small raft, but then you're going to get a canoe and then
eventually get this big boat." "Should work with one for now but support needing a crew or friends later.")

- **Decision:** the game's boats come in three steps: the raft you build wrecked, then a canoe, then **the ship**,
  which is where most of the game is played and what the world is tested from.
- **The ship's shape,** in three levels:
  - **the lower deck,** inside the hull: the oars out through the sides and the rowing place;
  - **the main deck,** open: the three masts, the sails' ropes, railings, a hatch and ladder down, stairs up at
    each end;
  - **the wheel deck** at the back, up the stairs, with the wheel; **the fore deck** at the front over **the cabin**
    (beds and portholes), running out to the pole over the bow.
  - Rope ladders from the rails up each mast and a **crow's nest** on the middle mast.
- **Worked by one, better with friends:** one player can sail and row it alone: one rowing place works every oar,
  the wheel holds where it is left, each mast's sail can be set and left. More players add power and speed. A
  setting can later make it need a crew; nothing is built that would stop that.
- **Not realistic on purpose:** many oars from one pair of hands; the sails only for speed (B259).
- **Few actions still (D7):** the wheel, an oar handle, a rope and a rung are things a hand holds. No new button.
- **Built from the kit (D18),** the hull a design sailed by the one model (D4), the plan in the core with tests
  (T12).
- **The test vehicle:** the golden views, the horizon set and the frame rate's views are taken from the ship's
  decks and crow's nest as well as the raft's.
- **For now** it is reached from the debug menu and the dock's bell. How it is earned (the canoe, then the ship)
  is a later decision of the user's.
- **Replaces** the 20 m three-masted ship of B247 as the ship; its sailing numbers are the mark to keep.
- **Built by:** B260 to B265 and T63.
