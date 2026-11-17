# W01. A kind of weather is one pattern

**Size:** M · **Milestone:** M1 · **Needs:** T08 (the core without Unity), B61 (breezes)

## Goal

Storms (B50), the home waters (B55), the stormy seas and the breezes (B61)
each added their own settings beside the pace's, their own way into
`pace.json`, the command line, the debug panel, the host's share and the
save, their own rows in `weather.mjs`, and their own count of warning
signs. Calm (B59) and fog (B60) would add two more copies. Make one
pattern instead, so a new kind of weather is mostly its own numbers.

## Build

1. A kind of weather declares its settings once (name, default, range,
   what it does); from that they are read from `pace.json` and the command
   line, shown on the debug panel, sent by the host, and kept in a save
   (an older save takes the defaults).
2. A kind of weather answers, as a pure function of the seed, the clock and
   the place, in the core (T08): how much of it is here now, and when it
   next comes and goes. `weather.mjs <kind>` and the core's tests use that
   one answer; so does `WeatherAhead`.
3. Its warning signs are listed in order with their lead times, and one
   tool counts, over any span at any place, signs out of order and events
   that came bare.
4. Storms, home waters, stormy seas and breezes move onto the pattern with
   no change in what they do.

## Done when

- `dotnet test core`: for storms, home waters, stormy seas and breezes, the
  same counts and tables as before (B50, B55, B61's numbers), and the signs
  tool finds no bare storm in 60 hours at the six B50 places.
- A test kind of weather (in the tests only) added in one file gets its
  settings in `pace.json`, the command line, the save and `weather.mjs`
  with no other file changed.
- The scripted run unchanged line by line; the check layers the change
  touches (`docs/backlog/README.md`).

## Not in this task

- Calm and fog themselves (B59, B60).
