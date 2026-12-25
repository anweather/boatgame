# What the built game still showed wrong on 25 December, mended (459)

Drawn without Unity by the kit bench, the sea bench and the sky bench, from the game's own shapes and shaders. Before above (or left), now below (or right).
The fires in 1, 2 and 4 are lit by the game's own point lights as `BonfireLight`, `VillageHuts` and URP say them, with no shadows of theirs; the ground there is
the bench's, redder than the game's.

| Picture | What it shows |
|---|---|
| `1-the-evening-fire.jpg` | half past nine: the sitter's face and legs, the stones and the ground are a colour again |
| `2-the-walk-in-hut.jpg` | two at night: no white disc round the hearth; the blankets lie on the sleepers |
| `3-the-great-wave-before-and-now.jpg` | seconds after the call. Before, only the wave itself is drawn: its run up the beach began at 53 s, and the sea's drawing back is left out |
| `3-the-great-wave-each-quarter-second.jpg` | the same now, each quarter second |
| `4-the-fishers-long-house.jpg` | the meal was on a bed, the sleeper's head in the bowls |
| `5-small-islands-clouds.jpg` | four small islands' clouds from 5 km, set side by side by hand; the dark bar is as wide as the island |

Fair skin by the evening fire, red, green and blue as shown (1 is the brightest there is), and how far it is bleached (`LampHeldTests`):

| Metres off | Before | Now |
|---|---|---|
| 1 | 1.00 1.00 1.00, 100% | 0.96 0.36 0.28, 28% |
| 2 | 1.00 1.00 1.00, 100% | 0.91 0.14 0.03, 2% |
| 4 | 0.96 0.39 0.31, 31% | 0.81 0.11 0.01, none |
| 8 | 0.28 0.04 0.00, none | the same |

The highest water on the way in from 62 m, 42 to 49.5 s after the call: before 2.5 m sinking to 0.2 m and back to 1.6; now 3.4 to 3.5 m all the way (`BoatsLeftAshoreTests`).
