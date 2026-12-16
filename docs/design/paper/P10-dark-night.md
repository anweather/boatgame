# P10: how dark a moonless night

**Question:** would a darker moonless night, the sea past the bow near black and only the stars, a torch and fire to
see by, make the moon's phase something a crew plans around, and can a crew still sail it by the stars? (#1137, D15)

## Why this one is not paper

How dark a night is, and whether a reef's break or a boat 200 m off can still be made out in it, is a matter of the
screen: its pictures, its brightness, the eye's adapting. A paper table of "sight in hexes by moon" would only say
what the kit's writer guessed. So this kit is the cheapest real test: first a **picture sheet** to rank (no play,
about 15 minutes), then, only if the sheet says it is worth it, a **two-build play** (about 25 minutes).

Both need the experiment's own small build: a darker moonless night behind a switch (the night's glow and the moon's
share at a quarter, the most the view adapts lowered from 8, `Sky.cs`). The moon's brightness alone (`Sky.moonBright`,
0.02 today) can be set by hand in Play mode for a first look before the switch exists.

## Part 1: the picture sheet

**Pictures (12):** four nights, three views each, all on the same seed, from the deck of the raft at the home bay's
mouth, looking out:

| Night | The moon | The setting |
|---|---|---|
| A | full, high | today's |
| B | none (new moon) | today's |
| C | full, high | darker |
| D | none (new moon) | darker |

| View | Looking at |
|---|---|
| 1. Ahead | The open sea past the bow, the horizon in the middle of the frame |
| 2. The island | The island 3 km off that the play sails to |
| 3. The reef and a boat | The home reef's break 150 m off, with the canoe 200 m off beside it |

Take them with `node tools/views/views.mjs <views file> <folder>` (a views file of the 12, the clock of a full-moon
and a new-moon night found by moving the day with `9` and `0`), and make one contact sheet with
`node tools/views/views.mjs sheet <folder> <out.jpg>`. Print the sheet on A4, the twelve in a fixed order that does
not follow the table: D2, A1, C3, B2, D1, A3, C2, B1, D3, A2, C1, B3. Cover each picture's name.

**Running it:** 2 to 4 people, in a room lit as for playing at night, each alone with the sheet. For each picture they
tick what they can see, then they sort the four nights (shown again together, one view each) from "I'd sail now" to
"I'd wait".

**Record sheet: the picture sheet**

Viewer: ____________   Screen or paper: ______   Room: lit / dim / dark

| Picture | Horizon seen? | Island seen? | Reef's break seen? | Boat seen? | Would you sail now? | Would you light a torch? |
|---|---|---|---|---|---|---|
| 1 (D2) | | | | | | |
| 2 (A1) | | | | | | |
| 3 (C3) | | | | | | |
| 4 (B2) | | | | | | |
| 5 (D1) | | | | | | |
| 6 (A3) | | | | | | |
| 7 (C2) | | | | | | |
| 8 (B1) | | | | | | |
| 9 (D3) | | | | | | |
| 10 (A2) | | | | | | |
| 11 (C1) | | | | | | |
| 12 (B3) | | | | | | |

Order of the four nights, "I'd sail now" first: ____ ____ ____ ____

- **Go on to part 2** if D (darker, no moon) is the one most people would wait for, while A and C are still "sail
  now" and the stars and horizon show in D's first view. **Stop** if B and D are told apart by nobody (the darker
  setting changes nothing seen), or if D is plain black (nothing but stars: then it is too dark to play, and the
  quarter should be a half).

## Part 2: the two-build play

**Players:** 2, sailing the canoe together (one at the helm, one at the sheet or a torch), and the person running it.

**The passage:** from the home bay to the island 3 km off, at night, four times: A, B, C, D (as above), each about
6 minutes. Swap who helms each time. Play D before C, so the full moon after the dark is felt as one would feel it.
Order: B, D, C, A.

**Before:** the runner presses F10 (a **playtest note**: a picture and where the boat was) the moment a player first calls "land" or "breakers", so how far off each was seen can be read after. The players are told the island's side by the pole star ("keep the pole star on your left hand") and
nothing about the setting.

**Record sheet: the play**

Crew: ____________________   Date: ______

| Night | Found the island? Time | Land first called (F10) | Reef's break first called (F10) | Lit a torch? | Used the stars? (said so) | Said they'd wait for the moon? |
|---|---|---|---|---|---|---|
| B (today, no moon) | | | | | | |
| D (darker, no moon) | | | | | | |
| C (darker, full moon) | | | | | | |
| A (today, full moon) | | | | | | |

- After D, ask: "Was that sailable? What did you steer by?" ______________________________________
- After C, ask: "How did the moon feel after that?" ______________________________________
- After all four: "Would you plan a crossing round the moon?" ______________________________________

## Take it, or don't

- **Take it** (the darker night, the moon's phase a thing to plan round): on D the crew still finds the island by
  the stars, tense and slower, and they say the full moon felt like relief or that they'd wait for it.
- **Don't:** D is unplayable even with the stars (the island not found, or found by luck), or nobody can tell D from
  B (then the darker setting is not worth a switch).
- In between, if D is sailable only with a torch held up, the torch is doing the moon's work: write that down, it is
  a finding in its own right.

## What it can't tell us

- How each player's own screen and room change it: a bright room hides a dark picture; the sheet's room is noted
  for this reason.
- Whether planning round the moon lasts over many nights, or a crew simply learns the month (8 days, fixed by the
  seed) and stops noticing.
