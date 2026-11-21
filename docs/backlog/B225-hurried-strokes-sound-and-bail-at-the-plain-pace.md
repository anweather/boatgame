# B225. Hurried, the strokes' sound and the bailing follow the drawn pace

**Size:** S · **Milestone:** M1 · **Needs:** B220 · **Found by B220, 2026-11-21**

## Goal

B220 shows a seated body's strokes at the plain pace while the passage hurries, but two things still follow the
hurried world: the oars' and paddles' dip and pull sound (four splashes to each stroke drawn at 4 times) and the
bucket's dip as one bails (the game's clock). Both should follow the drawn motion, as B220's strokes do.

## Build

1. The oars' dip and pull sounds play from the stroke as it is drawn (`Boat.ShownStroke`).
2. The bucket's dip follows a bailing clock that falls behind the hurried one as B220's strokes do, and catches up
   when the hurry ends.

## Not in this task

- How much water a bucket takes out (the bilge keeps the world's pace).

## Done when

- Seated at 4 times, rowing: one dip sound to each stroke drawn (counted from the played sounds).
- Seated at 4 times, bailing: the bucket dips at the plain pace in real time.
- The check layers the change touches.
