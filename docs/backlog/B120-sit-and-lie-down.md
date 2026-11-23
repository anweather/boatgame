# B120. Sit anywhere, and lie down

**Size:** M · **Milestone:** M1

## Goal

The user, 2026-11-18: "I should be able to sit anywhere: a sit key or a crouch key or an emote, but some
way to sit. I want to be able to sit on the edge of a boat and not just be standing the entire time;
maybe sitting and lying down." Watching a storm roll in or the sunrise from the shrine (D03) wants it too.

This adds one key to the few actions (D7: move, look, jump, two hands): **rest**. The curator's call, as
the user asked for a key; note it in D7's ADR (docs/adr/0007-two-hands-few-actions.md) as an amendment.

## Build

1. **Rest** (one key, the controller's crouch button): moving, it crouches (lower, slower). Still, it sits:
   on the ground cross-legged; at an edge (a boat's side, the dock's end, a rock, the shrine's step) on
   the edge with legs over it, facing out. Pressed again while sitting, you lie back; again, you sit up;
   moving stands you up. The hands keep what they hold and still work sitting (steer, hold a line).
2. Aboard, sitting is part of the crew's weight as it is now (Boat: crew kneel), lower when lying: a crew
   sitting low steadies the raft a little. Seen by every player (the body's pose), first person only:
   the view lowers and the body (B84) looks right sitting and lying.

## Done when

- By script: sit on the ground, on the raft's side at sea, on the dock's end, lie down, stand; the pose
  and eye height each time, the raft's roll with the crew sitting against standing.
- Two-player check (each sees the other sit and lie); pictures; the check layers the change touches.
