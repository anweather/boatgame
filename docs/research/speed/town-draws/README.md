# Fewer draws in the castle town and three great cities (brief 691)

**No Unity was here. Nobody has seen this in the game and no frame was timed.** The draws are counted by running the game's own code.

## In short

- **The castle town takes 490 draws at the market where it took 983, 363 in the hall for 863, and 106 from the bay for 638.** The three cities take a third to a half fewer at their quays.
- **Nothing was left out.** The castle's joined pieces hold the very same triangles as before, and so do the cities' (tests hold both).
- **What a frame gains is unknown.** Draws cost the game's threads, not the card. If the card is the slow one in the castle town, this wins little.

![](draws.png)

Not counted here: the island's own ground and plants, people, animals, boats, lamps' light, smoke.

## 1. What the draws were

**A thing was drawn once for each look it is made of, and each look twice:** once for its depth, once for its colour. Then once more in each of the sun's four shadow squares it reaches.

| Castle town, before | Market | Hall | Bay |
|---|---|---|---|
| squares close by, some 30 looks each | 405 | 154 | |
| squares at 48 to 170 m | 286 | 103 | |
| squares farther off, each its own draws | 250 | 466 | 620 |
| the rooms | | 114 | |
| small things at hand, bridges, sails | 42 | 26 | 18 |
| **all, shadows with them** | **983** | **863** | **638** |

- **Why so many looks:** every stuff (plank, linen, thatch ...) has four tones in the town and up to 14 in a room, and each tone is a material of its own.
- Brief 683 counted 666 to 902 without shadows, and took the shadow of the middle squares for one draw each. The game threw it a look at a time.

| Cities, before, with houses whole | Quay | 300 m off | Mostly |
|---|---|---|---|
| cliff | 625 | 382 | at the quay the houses near by; far off the rock walls, in tiles of only 16 m |
| giant's | 717 | 130 | furniture, up to 11 looks a tile |
| stilt | 843 | 454 | furniture: 26 tiles of up to 11 looks each from 300 m |

The tool prints every draw by thing, look, square and triangles: `ashorelaid.dll town-draws castle --was` and `city-draws` (`tools/ashore-bench/README.md`).

## 2. What is joined now

1. **One shade and one depth for all looks of a thing,** in the castle town and in every great city. Depth and shade do not ask what a thing is painted with. It uses the same shader and the same corners, so it needs no new shader form and no new recording.
2. **The castle's squares hang together where they are seen alike:** two by two in the middle distance, four by four from far off. At the line between two finenesses they part again. A block changes in one frame, so there should be no hole and nothing drawn twice.
3. **In the cities, small tiles are joined from far off:** four tiles of furniture, or the walls of 64 m. They part again well before anything in them would change.

What opens, turns or is carried is still by itself. Not joined: the four tones of one stuff. That needs a colour in every corner and a new form of the kit's shader, and so a new recording on the PC.

## 3. What is hidden and drawn all the same

| | Draws now | of them on pieces no dot is seen of |
|---|---|---|
| castle, market | 490 | 172 |
| castle, hall | 363 | 217 |
| castle, bay | 106 | 21 |
| cliff, giant's, stilt, at the quay | 378, 384, 401 | 82, 161, 72 |
| the same, 300 m off | 176, 93, 294 | 2, 50, 46 |

Ground and buildings hide things here, not leaves. Before the joining it was 499 draws at the market and 672 in the hall.

**A test for it: no, not now.** The joining already took most of the hidden draws. A test good enough to trust at a street corner must look at the walls anew as one walks, and nobody knows yet what the draws left cost. **If the PC says the hall is still slow on the game's thread,** the cheap way is a rule for rooms alone: from inside a room, draw only what its doors and windows open on.

## 4. The same picture, memory, time

![](same-shapes.jpg)

- **The castle:** of 2.8 million dots of the town at the three views, 3 are of another look, and none is at another depth. That check has no light, no pictures and no plants. The cities were not drawn so; for them the tests compare triangles.
- **Memory, the castle's meshes shown:** 57 MB at the market where it was 65, 31 in the hall for 41, 13 from the bay as before.
- **Memory, a city's meshes:** cliff 1.4% more, giant's 0.6%, stilt 3.6%, for the tiles held a second time.
- **Time to raise, counted on one worker here:** all pieces seen from the market 394 ms where it was 398, the hall 199 for 176, the bay 116 for 102. So the workers need some 20 ms more in two of three. The drawing thread makes 96 objects where it made 972. In the cities the tiles are joined after the city stands.

## 5. What the PC should time, in order

`SW` is the switches of the start file "2 The castle town". Build first; for the before, add `--build <the sixth build's Boat.exe>` ahead of `--`. Wait three minutes after the start.

| Order | What | Command | If it is not better |
|---|---|---|---|
| 1 | castle: market, hall, bay | `node tools/measure/land/home-try.mjs tools/measure/land/tries/four-slow-castle.isle.txt out/castle -- SW` | read the three ms at the end of the `FPS` line: if the card's is the longest, draws were not the trouble |
| 2 | cliff and giant's city, quay and 300 m | `node tools/measure/land/home-try.mjs tools/measure/land/tries/town-draws-cities.isle.txt out/cities -- SW -paved-streets -squares-lived-in -chalk-houses -city-houses-whole` | the same |
| 3 | stilt city | `Boat.exe -city -city-at stilt:26 -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole` | F3; every ten seconds the log has a `DRAWS` line, by kind |

I could not try the second line's places without the game. If an eye stands in a wall, move it in the file.

**By eye:** walk from the market to the hall and back. Look for a square that blinks or comes late, shadows missing under stalls, a lantern that does not come up at dusk. Fly over the town fast. Sail in to the cliff city from 1 km and watch its walls and barrels.

## Checked

- All 88 assemblies compile as Unity would; no shader was touched; the lint ends "no errors".
- Green: the castle town in the world (38 tests, 9 new), its plan (36), its people (10), the castle island (16), the kit (352, 3 new), land (380), the measurers (115), starts (21), held things (23), frame, light, the Editor's and the wing's; the bench's, the compiler's and the crossing's own tests (45); and of the island maker's project the ten classes that use what was changed (181). Its wider set of city, kit and square tests was stopped after 25 minutes with nothing red said, so it proves nothing.
- **Red, and red without this work too** (run on 683's branch): `TheLibrarysNoiseIsTheBrokenRocksOwn` in the materials' tests.
- **Not run:** the rest of the core's projects, the Editor's tests, a build.

## Not right, worst first

1. Never seen in Unity. The first thing to see is that shadows are there at all: they hang on switching single passes of a material off.
2. A block of 160 m of the castle waits until all its new pieces hang, so a square can become fine a moment later than before.
3. A joined piece is drawn whole when a corner of it is in the picture, so the triangles are up to some 2% more at the market.
4. The cities' night, rain and people were not looked at.
5. The other great cities get the first and third joining too, and were not counted.

## What comes next

- The PC's list above.
- If the game's thread is still the slow one: the rule for rooms, then the tones in one draw.
