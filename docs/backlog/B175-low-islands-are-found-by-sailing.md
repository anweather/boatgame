# B175. Low islands are found by sailing, high ones seen from far off

**Size:** S · **Milestone:** M1 · **Needs:** B168

## Goal

The user, 2026-11-20, after B168 let every island be seen from far off in clear air (a small sand island to
about 18 km, a high one to about 30 km): "only low ones hidden". High islands stay landmarks on the horizon;
small low sand islands must still be searched for.

## Build

1. In `Reach` (core), how far a far shape is seen depends on the island's height: a low island (top under
   about 10 m) is seen only within about 5 km in the clearest air, as a real low cay is lost in the glare and
   the sea's own haze; a high island as now. Between the two, the reach grows smoothly with height, never a
   step. Damp air, rain and fog still shorten every reach as now.
2. No warning sign is lost (D2): a low island still shows its signs farther off where the game has them
   (birds, a cloud cap, the swell's lee, B114), only its shape is hidden.

## Done when

- `ReachTests`: the reach for a 3 m, 10 m, 30 m and 100 m island in clear, damp and foggy air, printed.
- Pictures from the raft looking at a low and a high island at 3, 6, 12 and 20 km, before and after.
- The quick scripted run's hash unchanged; frame rate on the sea views (the 7% rule).
