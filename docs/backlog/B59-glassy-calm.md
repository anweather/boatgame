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
  village, the crossing's middle and three places 20 km apart, 0.5 to 2
  times the set rate of calms, none overlapping a storm (a table).
- In a calm's middle the wind under 0.5 m/s; the signs in order for the
  first five calms at the village, the first at least 3 minutes ahead.
- In play: a raft under full sail in a calm slows below 0.2 m/s within a
  minute; the forecast within 30 s of the tool.
- The check layers the change touches.
