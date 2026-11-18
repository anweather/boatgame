# B59. Calm, as weather: now and then the wind dies

**Size:** S · **Milestone:** M1 · **Needs:** W01 (a kind of weather is one pattern)

## Goal

The user, 2026-11-17: "glassy calm, fog and land breezes, write them up."
Now and then the wind dies away over a region and the sea goes to glass:
the sail hangs and a crew rows or waits. This task is the weather's part,
numbers only; how the sea looks in a calm is B65. Split from the first
calm spec by D02.

## Build

1. Calm, as a kind of weather on W01's pattern: over a region 6 to 12 km
   across the wind falls to nothing for 4 to 8 minutes, about once every 2
   days at a place (settings). Never with a storm overhead or coming; in
   the home waters as often as anywhere. Not on the first trip (the
   starting wind wins until the crew lands).
2. Its warning signs, from at least 3 minutes before: the wind easing step
   by step and the clouds standing still; after it, the wind comes back
   as a gust's dark water (D12).

## Done when

- Core (`dotnet test core`, `weather.mjs calm`): over 60 hours at the
  village, the crossing's middle and three places 20 km apart, none
  meeting a storm or its signs; 0.5 to 2 times the set rate of calms at
  the village and the crossing, and at most 2 times in the stormy places
  (below 0.5 allowed there; the user's answer, below) (a table).
- In a calm's middle the wind under 0.5 m/s; the signs in order for the
  first five calms at the village, the first at least 3 minutes ahead.
- In play: a raft under full sail in a calm slows below 0.2 m/s within a
  minute; the forecast within 30 s of the tool.
- The check layers the change touches.

## The user's answer (2026-11-17)

In stormy waters a storm or one of its signs is showing most of the time (at across20 a storm's sign
stands 76% of the time), so calms that never meet a storm or its signs cannot come at the set rate
there: the first build made 0.04 of it at across20, 0.52 at across40, 0.71 at across60. The user
chose to "accept a lower rate there": calms come mostly in the home waters and between storms, and
the rate check counts every place but allows the stormy waters to fall short. Calms still never meet
a storm or its signs. The options passed over: letting a calm come under a storm's early signs ("the
calm before the storm"), and counting only the home waters. The rate line in "Done when" now says so;
no other line changes.
