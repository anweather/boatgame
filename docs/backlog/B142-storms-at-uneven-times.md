# B142. Storms come at uneven times

**Size:** S · **Milestone:** M1

## Goal

The user, 2026-11-19: when the storm interval is shorter than a storm's whole life, storms arrive on an exact
even beat. They should come at uneven times instead, sometimes two close together, sometimes a long lull,
always from the seed and the clock (D2: nothing random; the same on every machine).

## Build

1. The gaps between storms over a place vary from the seed, keeping the same average rate (B50's one every 1.5
   days, the stormy seas' 80% overhead).

## Done when

- `weather.mjs` over 30 days at the village, the crossing and the stormy seas: the average gap before and after
  (unchanged within 10%) and the spread of the gaps (no longer one value).
- The core's tests (`dotnet test core`) and the check layers the change touches.

## Not in this task

Storm sizes and seas (B141).
