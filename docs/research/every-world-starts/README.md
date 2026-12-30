# Every world starts whole (#1784, brief 492)

Checked in plain code on 27 December 2026, in worlds 1 to 200, with every new part on as a player's build has it. No Unity was here: **nothing below was looked at in the game.**

**Before:** in **95 of 200 worlds** the home village had nobody in it. **Now:** in none; each has its 24 people, seven hens, a cock, the dog, the pig, the cat and two goats.

The issue counted 22 of worlds 1 to 40. That was the village of before (`-home-village-made` off, as in the core's tests); in the village players have it was 17 of those 40:
4, 8, 10, 11, 12, 13, 15, 18, 21, 25, 26, 29, 30, 33, 34, 35, 38. World 3, on the issue's list, was fine for a player.

## Why, and what was mended

One cause lay under most of it: the village was drawn by hand on world 1's shore, and its places stand at the same distances from the fire in every world, whatever the shore does there.

| what one would have seen | worlds before | now | the mend |
|---|---|---|---|
| nobody in the village: too little room under a house for its hens | 41 | 0 | a hen with no room under the house shelters by its wall, then in the yard (`YardOf`) |
| nobody in the village: the dog's place at the dock's end was out at sea | 54 | 0 | his places, and those of the three who stand on the dock, are measured on that world's own dock, 8 to 30 m long (`HomePosts.AlongTheDock`) |
| the canoe shed in the sea | 151 | 0 | the shed and the boatwright's house stand on the nearest dry ground with room; their people's places and hens go with them (`HomeVillage.Ashore`) |
| the boatwright's house in the sea | 32 | 0 | the same |
| people standing in the sea at the canoe yard, the shed and the pool | 18 of the 20 of the short test | 1 (world 89) | a place under water moves up the beach to dry ground (`HomePosts.OnDryLand`); a walk beside the dock goes on its boards |
| too few coconuts near the village for home's first asks: none in world 130, five in world 101 | 2 | 0 | where fewer than twelve would lie they are looked for farther off (`Coconuts.Lying`) |
| the net rack above the bay in the sea, in one of them the floats too | 2 (112, 124) | 0 | moved up the beach (`HomeVillage.Shore`) |
| a goat on her rope through a cliff or a terrace wall, up to 5.8 m | 10 of the 20 | 1 (world 126) | no animal's straight way crosses a step over 0.4 m (`YardGround.Clear`); a goat still hops down a face under 1 m |

**One that fails takes nobody with it** (`World/MadeApart`): each person, each hen, each other animal, the day's weather, the night, the talk, the song and the sounds are made apart.
What cannot be made is left out alone, said once in the log (`LEFT OUT in world 13, VillagePeople: ...`), and fails a test.

World 1 is as it was, but for the dog and the cat, who now go round things they walked through.

The 95 worlds: too little room for the hens in 4 13 18 30 33 34 38 43 45 53 66 67 69 77 78 81 85 87 89 91 93 96 108 109 112 114 120 128 130 131 141 149 151 155 161 175 176 181 187 192 199;
the dog in 8 10 11 12 15 21 25 26 29 35 41 44 49 50 59 62 63 70 71 72 79 83 94 95 99 100 105 107 113 125 127 133 134 136 139 143 144 153 157 158 159 163 166 167 168 171 172 174 177 183 186 190 191 200.

## The tests

`core/Tests.Integration.Starts`, a process of its own that starts with `-all-new`. The short form (20 worlds for who is there, ten for where they stand, six for the rest, three for a friend) runs always, 51 s on this four-core machine; the long form is `[Category("Long")]`, and `WORLDS=1-50` or `WORLDS=4,30` in the environment picks worlds.

| what is made | worlds | result |
|---|---|---|
| the home village: 24 people, 13 animals, nothing left out, on a fair day | 1 to 200 | all whole |
| where they stand through the day: no one in the sea, a wall, the ground or the air | 1 to 200 | all but the two below |
| the raft and its parts, the island one wakes on, the dock, each house and piece, the board and the stall, the first day's asks, coconuts, the village drawn from its kit, the near village's people | 1 to 200 | all whole |
| the same world made a second time, as a friend who joins has it | 1 to 50 | the same people, animals and coconuts to the last figure |
| the first three days under each world's own sky, with its weather and nights | 1 to 20 | all whole |
| one made island of each kind, the nearest home: its people, their beasts and houses, flax, what lives ashore | 1 to 20 | nothing throws, all whole |
| each great city: its people through a day, its shops, what is heard | 1 to 20 (five a world) | nothing throws, all whole |

The last mends (the shed in worlds 78 and 91, the net rack in 112 and 124, the coconuts where fewer than twelve lay) came after the run of all 200; the seven worlds that had failed (78, 91, 99, 101, 112, 124, 130) were made again after them, the others were not.
The islands take a quarter of an hour for five worlds and the cities four minutes, so the long tests make two worlds of each unless `WORLDS` says more.
The whole long form takes 18 minutes on four cores (30 December 2026), silent for up to seven of them. Before that day it did not end: the first day's asks are asked of the one islands' world the process shares, which keeps 16 seeds,
and with over a hundred worlds under way at once each threw the others' islands out. No more are under way now than half of what it keeps.
With `WORLDS=1-30` the islands and the cities are made for all thirty, which is some three quarters of an hour by itself.

## What is left

- **The old couple's house stands on a high wall** in worlds where the hill behind the village is steep: over 2 m in 69 of 200 and over 3 m in 36 (8 m in world 165, 7.6 m in world 8; 0.6 m in world 1). They and whoever visits walk straight through the wall.
  Their bench, garden and goats are drawn round the same spot, so moving the house is more than a small mend: **a task of its own**. The test looks away from anybody within a step of such a wall. Over 3 m: 2, 7, 8, 9, 17, 21, 23, 30, 40, 41, 44, 47, 52, 56, 59, 70, 78, 87, 92, 99, 103, 104, 111, 117, 134, 147, 154, 165, 168, 169, 173, 179, 180, 188, 189, 198.
- **World 89:** the dock is 30 m long and the shore path runs beside it, so a fisher wades some metres to their place on it. Known to the test.
- **World 126:** the goat cuts the corner of the terrace wall for one step. Known to the test.
- **Not looked for:** whether the moved shed stands well (its way, what grows round it) and whether what is laid in the village by hand in other files (a storm's deeds, lamps, washing) suits every shore. People at a storm's deeds were checked in eight worlds by the tests that were there.

Not done here: a look in the game at one of these worlds (4, 30 and 62 are good ones: hens by the wall, the shed moved, a short dock), and the two-player start in a build; "a friend who joins" is the same world made a second time in another islands' world and compared.
