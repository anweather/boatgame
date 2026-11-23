# B277. The ship in heavy weather, measured in the core

**Size:** S · **Milestone:** M1 · **Needs:** B273 · **The curator, for the user's eye on the ship (D21)**

## Goal

Nobody has yet said how the ship rides: how she rolls, how far she heels under sail, and what a gale or a great
storm does to her. The user must judge her roll and decide what a storm should cost; this gives the numbers, from
B273's branch, before she is drawn.

## Build

1. Her roll: the period and how fast it dies, from a push in still water; her roll and pitch (greatest and usual)
   in a 1 m swell, the fresh sea, a gale's sea and a great storm's, lying still, under sail on each wind, and
   rowed, with the swell ahead, abeam and astern.
2. Her heel under each set of sails in a fresh wind and a gale, and where the lower deck's oar ports and the main
   deck's edge meet the water.
3. What goes wrong and when: the wind and sea at which she ships water through the ports, puts her rail under or
   goes over, and the warning a player would see first (D2: every danger has a sign).
4. What a walker on deck would feel: the deck's greatest tilt and how fast it moves under the feet at the wheel,
   the bow and the crow's nest, against the raft's in the same sea.
5. A short page for the user: the numbers as tables and three or four plain choices (a stiffer or a slower roll,
   reefing in a gale, what a great storm costs her).

## Done when

- The tables above in `docs/backlog/pictures/B277/`, and the page for the user.
- Each danger found named with its first sign.
- No change to the plan or the hull code; `dotnet test core` as it was.
- The check layers the change touches.

## Not in this task

- Any change to how she rides (the user chooses first).
