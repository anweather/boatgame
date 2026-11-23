# R10. The boats and the land ask a crew interface, not the player's own class

**Size:** M · **Milestone:** M1 · **Needs:** R01 · **Found by R01 (D22)**

## Goal

The boat and the player changed together in 28 commits, and the land reaches `Sailor` 46 times (`Castaway`, `LooseThings`, `Sandcastles`, `VillageMast`); `Boat.cs:885` is the costliest single reach in the game. A boat needs to know who is aboard, where they stand and what they hold; it does not need the player's class. `docs/studies/modules-2026-11-22.md` names each reach and its line.

## Build

1. A small interface low in the map (the world's or the boats' module) for a crew member: where they are, what they stand on, what each hand holds, whether they hurry, rest or steer; `Sailor` and `NetSailor` are it.
2. `Boat`, `OwnRafts`, `Handle`, `SailSeeThrough` and the land's files ask the interface and a registered list of crew, never `Sailor`, `NetSailor`, `Hurry`, `Rest`, `ThirdPerson` or `Helm` by name.
3. The lines this takes off `tools/modules-known.txt` are removed from it.

## Done when

- Reaches from the boats and the land to the player and to the network's sailor in `modules-known.txt`: the count before and after (the boats' to 0; the land's said).
- `node tools/modules.mjs`: no new reach.
- Nothing a player sees or hears changes: the quick scripted run's answer, the golden views and two players the same before and after.
- The check layers the change touches.

## Not in this task

- The player reaching the network (`Sailor.cs:163`).
