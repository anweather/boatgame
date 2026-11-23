# B239. The horizon clean behind near things

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **The user's playtest of 0.0.10**

## Goal

The user: "The horizon is still messed up when something is obscuring it. It looks muddy and uneven. For example,
looking through another character or tree." Where a near thing (a player, a tree, a palm, the mast) stands in
front of the horizon, the sky and sea round its outline go muddy and uneven: an effect that reads depth (the haze,
the far sea's blend, the fog, a blur or upscale) is taking the near thing's depth for the horizon's.

## Build

1. Reproduce in a build: a player and a palm against the horizon, at noon and at sunset; a picture of each.
2. Find the effect (turn each off in turn) and fix it at the cause, so the horizon is the same with or without the
   near thing in front.
3. A check that frames a near thing against the horizon and compares the horizon's pixels beside its outline with
   the same view without it.

## Done when

- The pictures before and after, and the check passing.
- The check layers the change touches, and the frame rate within the 7% rule.

## Lead (the Mac, 2026-11-22)

When a near thing covers the horizon's sky sample, the sea shader falls back to flat fog grey.
