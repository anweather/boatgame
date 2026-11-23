# B289. Chance moments: one shared draw that every player sees the same, shown while it's undecided (D23)

**Size:** S · **Milestone:** M4 · **Needs:** none · **From the design session, the user's answers of 2026-11-23**

## Goal

D23: a few rare things are left to chance, each a chance moment: a sign that something may happen, at least 5 s
while undecided, then the outcome shown. About one in ten minutes of play, one waiting at a time, never a whole
loss, never a hand's skill, the same for every player and not drawn again on a reload.

## Build

1. In the core: a chance moment is a kind, a place and the moment it began; its odds a function of the world now
   (the glow's strength, the line's load); its outcome a hash of the world's seed, its place and the shared clock
   (`Seeded`). Saved with the game while one is waiting.
2. A budget: no new one while one waits; a kind's rate in its rules.
3. Shared online the way the clock is: only the moment's start travels, the draw is computed.

## Done when

- The same seed, place and clock give the same outcome on two machines and after a save and load.
- At most one waiting; over an hour of the scripted run, the count of moments, about six.
- Each kind's odds rise with what makes it likelier, as a test.
- `dotnet test core`.

## Not in this task

- The four kinds (B290 to B293).
