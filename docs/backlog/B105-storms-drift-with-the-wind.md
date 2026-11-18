# B105. Storms drift with the wind

**Size:** S · **Milestone:** M1 · **Needs:** B101

## Goal

The user, 2026-11-18 (B50's question): storms should travel downwind instead of standing where they form,
so one can be watched rolling in from the horizon and judged: will it reach us? Still none over the home
waters (B55), and fixed by the seed (D2).

## Build

1. A storm moves downwind at a speed set by its kind (a few m/s), growing and dying on its way; one that
   would cross the home waters weakens and turns or dies before it reaches 6 km from home.

## Done when

- By script: three storms' tracks over their lives (place every minute) and their speeds; none inside
  6 km of home; the same tracks on a second run.
- The tests without Unity (`dotnet test core`); the quick run's lines explained if they moved.
