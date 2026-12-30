# The dirt that stays, after its first sight in the game (#1819, brief 522)

Behind `-dirt-stays`, off, with `-land-first`. No Unity was here: all pictures are the bench's, and nobody has seen this round in the game.

| Look at | |
|---|---|
| `1-bay-from-above.jpg`, `2-bay-by-the-fan.jpg` | the bay: sand again, stones only at the stream's mouth |
| `3-stream-bed.jpg`, `4-stream-inland.jpg`, `5-mouth.jpg` | the stream, its banks, and how it meets the sea |
| `6-mud-shore.jpg`, `7-shallows.jpg` | the west shore, all mud and gravel before |
| `8-wide-sand.jpg` | the wide sand behind the bay |
| `9-mud.jpg` | mud where it still lies, inland on island 7 |
| `10-jungle.jpg` | the jungle island's beaches |
| `map-21.jpg`, `map-jungle.jpg` | today's island beside the one where the dirt stays: sand yellow, gravel grey, mud brown |

Before this round is on the left. Streams are drawn as the game draws them, not by the bench's own sheet of water.

## 1. The beaches

| of today's sandy shore | before | now | shallows still clear, before | now |
|---|---|---|---|---|
| chalk, seed 21 | 40% | 79% | 49% | 83% |
| chalk, seed 18 | 45% | 81% | 54% | 85% |
| chalk, seed 23 | 62% | 92% | 32% | 86% |
| chalk, seed 7 | 50% | 87% | 49% | 87% |
| jungle | 32% | 76% | 51% | 82% |

- **Gravel** keeps to a stream's mouth and a short way down the shore.
- **Mud** lies in the sea only where land shuts the water in on nearly every side. None of these shores has such a cove, so the mud shore is a beach now.
- **Sand** is the fourth thing in the budget: a third of the gravel and mud that reach the sea is ground small. The waves lay it over the shallows and wear the low ground behind a beach down to sand. The budget still closes to the bit.
- Strand plants grow on the wide sand, not poppies.

What is lost is mostly the gravel beside the streams, and ground that now lies higher.

## 2. The streams

- **Tested:** no look with a surface of its own (street, cliff, field, lake, river) is painted over, and a stream's water keeps its colour. `WaterLeft.Painted` is the only place that paints; the ground, the fine ground, the cliffs and the grass all ask it. The finer reading (4.) has the same list.
- **Each stream goes on over its fan to the sea,** its bed a hand over the water, so no sea stands in it.

## 3. Walls and stones

- A field wall stops at the bank. **Checked by its rule only: the bench draws no field walls.**
- None of the stones the water left stands in a stream unless it is big, and no plant or grass does; a boulder over 1.1 m does, sunk 0.3 m deeper. The pebbles seen on the water were the gravel's own picture running over it; that is gone.

## 4. The edges

- `LeftFine` says for every metre how open the gravel and the mud are and where a stream's water ends (0.8 MB on this island in the bench). The near ground draws from it, out to 216 m.
- The sea's edge over gravel, mud and stream is drawn by the metre, as the streets are: 20,000 triangles more on 219,000.
- The slivers of yellow sand are gone.
- **The hard line in the water near the rocks was not found on the bench.** The patches of gravel and mud that could make one are gone from there. Please look again.

## 5. The mud

Mid grey-brown, paler where it dries.

## 6. The wait

**With the switch on, the game planned five whole cities at its start only to choose their islands.** The choices handed out with the game (`chosen.txt`) did not know the switch. They do now, for worlds 1, 12 and 26, and a test counts that no city is planned for it.

| world 1's chalk city, plain sums on 4 cores | without | with, before | with, now |
|---|---|---|---|
| cities planned to choose islands | 0 | 5 | 0 |
| the world laid | 0.2 s | 6.6 s | 0.2 s |
| all of it, until the island is made | 11.0 s | 17.2 s | 12.7 s |

So 1.7 s more, half of it the ground read finer and the runnels. Not counted: what the graphics card is handed, and the far-off shapes of the city's houses, which a build paints at the first start for a city it was not made with. **Measure a second start on the PC.**

## The city

It keeps its cove and its square under the oak. Homes with both switches: 140, 138, 125 and 138 on islands 21, 18, 23 and 7; as many landings as today; a ship gets out on all four. All four have a square under a tree now. Islands 23 and 7 find no room for a tithe barn.

## Cost

The near ground costs what it did: 5484 sums a dot against 5440 by the fan, 4854 against 5129 in the stream. It is worn further out, so more dots pay it. Off, nothing: it is a form of its own (`LAND_LEFT`), and the islands are today's to the bit (`DirtStaysTests`, `LifeFirstOffTests`).

## Not right, or not done

- Nothing was opened in Unity; no frame was measured.
- A chalk flake or a piece of driftwood can still lie on a stream (`3-stream-bed.jpg` has one of each); I did not find who lays the flake.
- Strips of turf stand beside the great stream where it crosses the sand.

## Again

```sh
dotnet run --project core/Experiments/E1770 -c Release -- dirt-sand <folder> [jungle|seed ...]
dotnet run --project core/Experiments/E1794 -c Release -- choices 1 12 26        # after any change of these sums
dotnet tools/ashore-bench/build/laid/ashorelaid.dll dirt-wait chalk:1 -land-first -life-first
BENCH_DIRT_STAYS=1 BENCH_GAME_WIND=1 BENCH_GAME_STREAMS=1 node tools/ashore-bench/bench.mjs draw 21 fresh <folder> --city lived --houses --land-first --life-first --plants --trodden --underfoot --whole --size 1600x900 --eyes "570:-340:70>420:-240:0"
```
