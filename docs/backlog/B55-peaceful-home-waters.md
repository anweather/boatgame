# B55. Peaceful home waters, with storms seen on the horizon

**Size:** M · **Milestone:** M1 · **Needs:** B50 (storms every day and a half)

## Goal

The user, 2026-11-17, after B50: "Maybe the storms are too frequent near
the islands. Is it feasible to have more peace near the island except for
the initial storm that breaks the mast? Maybe storms off in the distance
that you can see. Until we have a 'big one' that destroys the village and
we need to go to a new island. I just want to make sure the cool sky and
water and storm system isn't always in storm mode."

Near home the weather is mostly fair: no storm comes overhead there, but
storms stand on the horizon often enough that the sky is alive and a crew
learns to read them from safety. Sailing out of the home waters is where
storms are met, at B50's rate; the stormy seas stay as they are.

## Now

- Every place meets a storm about every 30 minutes (B50: storm sites 8 km
  apart, `Storms`); the village's own site is 0.2 km from the dock, so its
  storms build straight overhead.
- How often storms come is already a value of the place: the stormy seas
  raise it in one region (`Storms.Seas`). This task lowers it in another.
- A raft tied at the dock tips 37 to 81 degrees in each storm (B52).

## Build

1. **The home waters:** a region round the home island's middle where no
   storm comes overhead. Settings beside the stormy seas': how far it
   reaches (default 6 km from the home island's middle, so the starting
   island and the whole first trip are inside), how far the calm fades
   out past it (default 4 km), and how stormy it is (a share of the world's
   rate, default 0; 1 makes it like anywhere else). Storm sites inside
   it do not storm; the wind and the sea there come from the fronts and
   the pressure only.
2. **Storms in sight:** the world's storms outside the home waters still
   build at B50's rate, and their towers, anvils and lightning are drawn
   far enough off to be seen from the dock and the home island's beach.
3. **The first trip's gust is unchanged** (B39): it is a squall made for
   the first trip, not a storm, and still breaks a raised mast.
4. **Nothing random** (D2): the same on every machine; `tools/weather.mjs`
   forecasts it; a second player takes the host's settings; a save keeps
   them; an older save loads with the defaults.
5. **For later (S02, not in this task):** a great storm that comes into
   the home waters once, by the story. Leave the home waters' share as a
   number that such an event could raise; do not build the event.
6. All of it in `pace.json`, on the command line and on the debug panel
   (F2), with what each number does in `unity/CLAUDE.md`; "Home waters" in
   the glossary; D11's "As built" says what changed.

## Done when

- Over 60 hours of play (`node tools/weather.mjs storms`): at the village,
  the starting island and the middle of the first crossing, no storm
  overhead; 12 km from the home island's middle in three directions, the
  world's own count (within 25% of B50's 119); at 8 km, between the two.
- At the village over the same 60 hours: the share of time with at least
  one storm's towers in sight (within the sky's drawing range and above the
  horizon), and the longest stretch with none. At least half the time a
  storm is in sight; no stretch without one longer than 60 minutes. A
  picture from the dock of a storm on the horizon for the user in
  `docs/backlog/pictures/B55/`.
- The highest sea at the village over the 60 hours is under 2.5 m, and its
  wind never reaches wind level 4.
- With how stormy set to 1, the counts at the village are B50's again.
- The stormy seas are unchanged (B50's counts at its middle and outside it).
- The first trip is as it was: its lines in the scripted run (the
  crossing, the gust, the row in, the new mast) unchanged but for what the
  home waters change, said line by line; `repeat 2` agrees with itself.
- Two players: the joiner's home waters are the host's (`pace.mjs net`),
  with how stormy changed on the host. A save keeps the settings.
- The frame rate is not worse (three views, the curator's 7% rule).
- The always-checks, both lint rules clean.

## Not in this task

- The great storm that destroys the village (S02).
- Other kinds of weather (calms, fog and so on): their own tasks.
- What a storm does to a tied raft out of the home waters (B52).
- Choosing the final numbers: the user's, by playing.
