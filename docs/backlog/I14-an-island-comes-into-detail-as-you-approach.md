# I14. A generated island comes into detail in steps as you approach, each step loaded on demand

**Size:** M · **Milestone:** M1 · **Needs:** I13 · **The user, 2026-11-24**

## Goal

The user: "we need like an impostor for the islands when we're further out and then as we get closer, the fidelity of
that gets better. Maybe there's a light fog over islands. I'm not sure what the right way to do that is gonna be but
obviously we wanna load stuff on demand as you approach the islands."

Today a generated island has two states: its recipe's outline in the far view, and the whole island made by one worker
within 9 km, swapped in when ready (I12).

## Build

1. Say first what is there: at each distance from 40 km to the beach, what is drawn of a generated island, what it cost
   to make, and where a change of state is seen from the deck (a film from 15 km in).
2. Steps of detail by distance, each made on demand off the main thread and each cheap beside the next: a stand-in from
   the recipe alone (outline, height, the biome's colour); a coarse island (its true shape on few points, its colours);
   the whole island (ground, plants, what stands on it). Say how many steps and at what distances, by what a player can
   tell apart from the deck and by the cost measured, not by guess.
3. No step's change is seen as a pop: the shape of each step is inside the next's, and a light haze over a far island
   (by distance, the weather's own, not a new fog) covers the change. Say whether the haze earned its place, with a
   picture with and without.
4. What is far behind is let go again, so memory holds over a long sail.

## Done when

- A table: step, distance in and out, points drawn, time to make, memory, beside today's two states.
- Sailing 15 km to the gorge island and on past it: the slowest frame under 50 ms, memory at the end within a tenth of
  the start's.
- A film of that sail from the deck, and stills of each step's change side by side, for the user:
  `docs/backlog/pictures/I14/`.
- Switch off: the scripted run's fingerprint and the golden views unchanged.
- The check layers the change touches.

## Not in this task

- The hand-made islands (a later task if this goes well). The view from above 500 m (F22).

## Left by I13 (the curator, 2026-11-24)

I13 found the long frames are the garbage collector's: about 55 ms when the city's whole island is handed over at about 3 km, the collector running nine times a second while it is made, 200 MB in use. Each long frame in a bench now says `gc` or `w`. This task mends it (the coarse step is the cheap one; the whole island's making allocates less or is spread), takes the three runs on a quiet machine (no `testhost` of another clone running: look, and say), and makes the film I13 owed.
