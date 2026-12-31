# A new city stands when one arrives (brief 665, #1818, #1820)

From the moment its island is raised, every great city of world 1 is seen whole within 6 s and stands in full within 9 s, reckoned; the aims were 20 and 45. Until then its far-off shape stays, so the shore is not bare.

**No Unity was here and nobody has seen this in the game.** The workers' part is measured: the game's own code under .NET on four cores, three workers. The drawing thread's part is **reckoned** from a cost for each object and corner (`tools/city-stands/Modelled.cs`), set by eye so that chalk comes near the Mac's 2.2 s; it gives 2.4. Unity's own C# is slower than .NET, so expect more than these seconds.

## 1. The list, city by city

World 1 with the cities' switches (`-land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole`), eye 2.5 km off the quay, 60 frames a second, 2 ms of each. Seconds from the island raised, its sums not begun ahead.

| City | Pieces before | now | Drawing thread, ms, before | now | Stood before, at 60 / 30 frames | Seen whole now | All stands now |
|---|---|---|---|---|---|---|---|
| chalk | 5,771 | 3,384 | 2,430 | 740 | 23 / 40 | **4.2** | **8.3** |
| ships | 1,247 | 1,830 | 1,790 | 300 | 18 / 31 | **5.5** | **7.4** |
| cone | 3,121 | 2,108 | 830 | 390 | 8 / 14 | **1.7** | **4.0** |
| cliff | 1,229 | 751 | 370 | 160 | 4 / 6 | **1.0** | **2.1** |
| giant | 483 | 255 | 340 | 100 | 3 / 6 | **0.8** | **1.4** |

- The Mac counted 5,814 pieces and 42 to 46 s of laying for chalk; this list has 5,771 and 35 s at 30 frames. So the list is the game's.
- Without those switches world 1 has a city of bone, the heaviest of all: 8,172 pieces and about 2.9 s of the drawing thread before; now 4,652, seen whole in 3.0 s, all in 10.0.
- "Now" leaves out the pieces of the lived-in squares (chalk: 51 of the old count), the lamps and the smoke; the tool does not lay them.
- Repeated runs differ by a tenth or two; the ships by up to a second.

**What chalk's old list was made of**

| What | Jobs | Corners | ms, reckoned |
|---|---|---|---|
| houses whole, a job a paint | 3,016 | 4.6 million | 1,015 |
| what is walked into | 670 | 2.9 million | 662 |
| houses plain | 709 | 2.2 million | 444 |
| houses as blocks | 709 | 0.3 million | 90 |
| squares, furniture, signs | 274 | 0.6 million | 167 |
| paving and ground | 122 | 0.1 million | 25 |
| boxes a body meets | 271 | | 28 |

**On workers, chalk:** 3.4 s of sums, of it 2.0 the lived-in squares and 0.8 the houses' far-off shapes read from the disk; then every tile's shapes, 1.8 s, now made while the first are laid.

**A cost nobody had counted:** while a city was laid, the game looked through every object of it anew each frame, because their number had changed (`CitiesInWorld.DrawnAsItsIsland`). That came on top of the 2 ms. It is gone; what it cost only the PC can say.

## 2. The order

1. All within 60 m, ground first.
2. The ground, the quay, and of every tile the one shape seen from where one is; near and high ones first.
3. What else is seen from here; then the rest.

What is behind one comes later. After 15 m or a turn of some 30 degrees the order is made anew.

**The far-off shape** stays solid until the city is seen whole and shown, then fades in 2 s. From the water the houses appear together under it. Among the houses each tile shows as soon as it is laid, and the far-off shape of those houses goes in the same frame. In the city of ships, all far-off shapes stay until the whole is seen.

**Begun sooner:** the sums begin when the island is made whole, 5 km off, not when it is raised at 3.2 km. A ship that sails in should find them done.

**`-sail-in`** now waits at its first stop until the city stands, 2 minutes at most. It says so in the Debug page's text only, not on the screen as #1820 asks.

## 3. Fewer pieces

Workers join each tile's walls into few meshes and pack them; the drawing thread copies them over. The budget is still 2 ms a frame, 50 behind a dark screen.

**From the disk:** nothing new is kept. Chalk's packed shapes would be some 380 MB, and what is left to save is about 2 s of sums that a ship no longer waits for.

## 4. The same city

- All 20 kept prints of the great cities are unchanged. They hold the plan and the island, not the drawn meshes.
- So a new test holds the drawn meshes: for the giant's city, every tile, the ground and the furniture are, corner for corner and paint for paint, what was drawn before. Not tried on the other cities.

## Pictures

Upper row before, lower row now; 0, 5, 10, 20 and 45 s after the island is raised, "before" at 30 frames a second. Drawn by a small program, not by the game.

![Chalk from the ship](chalk-ship.png)
![Chalk, landed in the market by a jump](chalk-market.png)
![The city of ships](hulks-ship.png)

## For the PC

`node tools/measure/city/stands.mjs <build before> <this build>`: chalk and the giant, a first and a second start each, up to 5 minutes a start. It jumps close in at once, the worst case. The build before is `247deeda1`.

What only it can tell: the real seconds; whether any frame at sea goes over 50 ms; and by eye, whether the change from far-off shape to houses shows at 500 m and at night. `-city-all-at-once` shows a city as before.

## Checked

- Green: `Tests.Kit` (349), `Tests.Look` (257), `Tests.World` (123), `Tests.Materials` (74), `Tests.Far` (60), `Tests.Integration.Holds` (21), and of the island maker's project the 281 tests (two more are skipped) of cities, kits, squares, paving and skylines. All 88 assemblies compile as Unity would; the lint has no errors. No shader was touched.
- **Not run to its end:** the island maker's whole project; stopped after 16 minutes, holding 7 GB.
- **Red, and named as red before this work by brief 661:** *every page's project compiles* (`tools/sea-bench/Inputs`, `tools/kit-bench/Meshes/ShipScene.cs`).

## Not right, worst first

1. Never run in Unity.
2. The quay's walls are still one long piece each city (7 ms once measured), and so are the plain houses.
3. Among the houses, for the first seconds, the stand-ins are bare crossed walls.
4. The first time ever, a city's houses stay in their plain shape far off until some seconds after it stands, as before.
5. A city worked out ahead holds up to 48 MB more, besides its sums, from 5 km on.

**Next:** the PC's times; the quay's walls cut into pieces; the word on the screen for `-sail-in`.
