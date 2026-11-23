# B269. The ship holds her course with the wheel centred

**Size:** M · **Milestone:** M1 · **Needs:** B260 · **Found by B259 (the Mac)**

## Goal

The user: "Sails should only be for speed, so two up shouldn't throw off heading." B259's branch
(`origin/task/B259-sails-along`) makes every sail drive only along the ship's line, but the hull turns by itself:
with the helm centred she drifts 25 to 158 degrees a minute (68 to 175 before), and in the core she spins with no
sail set. A ship that will not hold a course cannot be sailed by one player who leaves the wheel (D21).

## Build

1. In the core first: why she turns with no sail and the helm centred (where the sideways push of the water acts
   against her centre of weight, the keel's and the rudder's share, the waves' push). The numbers, in the log.
2. The hull of B260's plan holds her course: her underwater shape resists turning and brings her back (the keel's
   length and where it sits, a skeg, the rudder's area), by the plan's numbers, not by a force added to hold her.
3. She still answers the wheel: her turning circle stated before and after.
4. B259's branch merged with it.

## Done when

- In the core, helm centred, a fresh wind from 40, 90, 135 and 180 degrees off her, each set of sails (one, two,
  three): her heading drifts under 5 degrees a minute. No sail, in a 1 m swell: under 5 degrees a minute.
- Her turning circle at 6 knots hard over: within a quarter of before, or the change said and why.
- The same drifts in Unity (`polar.mjs` or the tool B259 used), within 5 degrees a minute.
- Her speeds within 10% of B260's.
- The check layers the change touches.

## Not in this task

- The wheel itself (B262). An autopilot.
