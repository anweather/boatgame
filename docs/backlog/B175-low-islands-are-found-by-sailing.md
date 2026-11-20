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
2. **Dials, to tune by eye** (the user, 2026-11-20: "treat it as a dial so we can tune"), as the swell dial
   is (B119, `unity/docs/sea-and-waves.md`): the low island's height (10 m), its reach in clear air (5 km) and
   how fast the reach grows with height live in the pace (`PaceSettings`), read from `pace.json`, each with a
   command-line flag and a row in the debug panel that moves them live in play; the defaults are today's
   choice, and a pace or save from before reads the defaults. One more dial scales every far shape's reach at once
   (1 as B168 left it). No number of the dials is written anywhere but its default.
3. No warning sign is lost (D2): a low island still shows its signs farther off where the game has them
   (birds, a cloud cap, the swell's lee, B114), only its shape is hidden.

## Done when

- `ReachTests`: the dials at their defaults, at 0 and doubled, and a pace without them reads the defaults; the reach for a 3 m, 10 m, 30 m and 100 m island in clear, damp and foggy air, printed.
- The dials and their flags in `unity/docs/islands-and-land.md`.
- Pictures from the raft looking at a low and a high island at 3, 6, 12 and 20 km, before and after.
- The quick scripted run's hash unchanged; frame rate on the sea views (the 7% rule).
