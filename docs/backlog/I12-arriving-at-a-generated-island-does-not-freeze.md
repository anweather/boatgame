# I12. Arriving at a generated island does not freeze the game

**Size:** M · **Milestone:** M1 · **Needs:** I07 · **Found by I07**

## Goal

With the switch on each island is built the first time anything asks for it, on the main thread: 219 in one run, 0.27 s (an islet) to 7.7 s (a large pine island) each, the slowest frames 6 to 88 s against the 50 ms limit. The distant view asked for 174 (every island within 40 km at once), the clouds over land 31, whirlpools 10, the swell 4, the birds 37. `Cost.Of` did not show the freezes.

## Build

1. An island is built off the main thread with a budget a frame; nobody waits for it on the main thread.
2. Those who only need an island's outline, height or place (the distant view, clouds, whirlpools, swell, birds) get that from its recipe at once, without the island being built; say what each asker truly needs.
3. Until an island is built it is shown by its outline; the change to the built island is not seen as a pop from the deck.
4. The freezes are seen by `Cost.Of` and by the arrive guard.

## Done when

- `bench.mjs` arrivals with the switch on at I07's city, gorge island and islet, and arriving home: the slowest frame each, against 50 ms, beside I07's 9.3 s, 88 s, 6.1 s and 17 s.
- The number of islands built in that run and by whom asked, beside I07's 219.
- A film of sailing up to the gorge island from 5 km, for the user: `docs/backlog/pictures/I12/`.
- Switch off: the scripted run's fingerprint and the golden views unchanged.
- The check layers the change touches.

## Not in this task

- A generated island's look.
