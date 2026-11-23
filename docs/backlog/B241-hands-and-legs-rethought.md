# B241. Hands and legs aboard rethought: never inside the boat

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **The user's playtest of 0.0.10**

## Goal

The user: "The IK animation is broken. Did we even try it? You end up in the middle of the mast. We need to
rethink it all. Same for what happening with legs on the boat. Notice when using the rudder."

B208 proved only that each wrist reached its grip (0.00 m); it never checked the body against the boat. Its
"feet step toward the grip until within reach" walks the body into the mast for the halyard, and the legs at the
tiller fold through the deck or the stern.

## Build

1. Reproduce in a build and from outside the body (another player's view, or a camera beside it): each hold
   (tiller, both oars, sheet, halyard, anchor line, bucket, paddles), standing and seated; film each.
2. Rethink: the body stands at a fixed place for each hold (the stern for the tiller, the thwart for the oars,
   beside the mast for the halyard), never stepped into anything; the arms reach, and when they can't the hand
   slides along the line instead of the body moving. The legs stand or sit on the deck, feet planted, knees bent
   the right way.
3. A check that fails when any part of the body is inside the boat's colliders, the mast or the spars, for every
   hold, while worked.

## Done when

- The films before and after, seen from outside, each hold.
- The new check passing, `tools/hands.mjs` still within reach, two players (the joiner's body seen by the host).
