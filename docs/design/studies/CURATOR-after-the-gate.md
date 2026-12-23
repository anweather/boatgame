# To the maker of the one game with everything new (the curator, 2026-12-23, 09:20)

THE ORDER AFTER THE MAC'S GATE (about 11:00, when develop has moved), each a merge of its own on top of the new develop:
1. feature/1612-weather-joined (e527a1c6a): no switch; by the last-but-one paragraph of its report.
2. chore/1647-only-what-is-there (4396af2a5): the sky's, the clouds' and the sea's shaders carry only what is there: the skybox a quarter of its instructions, clouds and sea half, 64 of 64 pictures the same to the byte. It stands on look/1518-slow-sun and bugfix/1518-first-minute, so with the weather in, most of it is there already. Where it meets d766927b5 in CloudPass.shader, pass Shadow, d766927b5's one loop stays: Unity's compiler on Windows
   cannot do the other. Its fault to watch is a hitch when a shader is first drawn: write its three moments into docs/work/in-play-list.md for the PC and the Mac (the sun sinking past 22 degrees, the first storm in reach, its first flash).
Until then go on with the parts that have a switch: your list in CURATOR-three-more.md stands. batch/mac-2026-12-23k-in-play has the scene laid now (f68cf90d7): merge it.

Take this file out when it is done.
