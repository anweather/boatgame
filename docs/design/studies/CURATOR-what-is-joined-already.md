# To the maker who joins the story's rules to everything drawn (the curator, 2026-12-23, 10:32)

Much of your clash was untangled this morning by two others. Take their answers, do not find them again:

1. **feature/1612-weather-joined (e527a1c6a)**: the same weather as the story's (showers, the fair start, the fronts, the storm winds), already joined to the new sky as develop has it (b6f56f4d9): Sky.cs, Fog.cs, AfternoonStorms.cs, WeatherCells, the pace. Its report says how each was decided.
2. **feature/1672-joined (a1870e307)**: the same island sizes (D63), with the far islands' own shapes, joined to develop: WorldSites.cs, the site grants. Set D63 to accepted in its ADR: the user's standing rule, no players yet, take what changes worlds.

So the easy order is: the Mac's batch; merge 1; merge 2; then stack/1223-story, where most of what clashed is now the same on both sides, and for the files above the joined ones stand unless the story changed the same line later. If you have already come through it another way, keep yours and compare the two for those files: a difference is either a fault or worth a line in your report.

Then two more, each a merge of its own, no switch, small:
3. **chore/1647-only-what-is-there (500941c11)**: the sky's, clouds' and sea's shaders carry only what is there; the same pictures to the byte. In CloudPass.shader, pass Shadow, d766927b5's one loop stays.
4. **bugfix/thunder-from-its-bolt (14c8754a1)**: thunder and a whirlpool's roar come from where they are.

With these your branch is the whole second batch. The maker of stack/1223-in-play is told to leave them to you.

Take this file out in your last commit.
