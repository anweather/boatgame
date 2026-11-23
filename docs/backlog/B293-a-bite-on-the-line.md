# B293. A bite on a fishing line: a trailed line twitches and its float bobs, then a fish or the bait taken (D23)

**Size:** S · **Milestone:** M4 · **Needs:** B289 · **From the design session, the user's answers of 2026-11-23**

## Goal

A chance moment on the boat (D23), and food at sea. A fishing line trailed from the stern (a thing a hand holds,
D7, or made fast) sometimes twitches and its float bobs: the sign. A hand hauling in then lands a fish or finds
the bait gone.

## Build

1. The line: a thing a hand holds or ties to the rail; its float in the wake.
2. Twitches where fish are (life's, D14), more where birds fish; each twitch about 1 in 3 a fish.
3. Hauled in: a fish (an item, food) or bare hook.

## Done when

- No twitch where there are no fish; more where birds are fishing.
- Over many twitches about a third land a fish.
- The float's bob seen from the stern.
- `dotnet test core`; a clip of a bite.

## Not in this task

- Cooking. Kinds of fish.
