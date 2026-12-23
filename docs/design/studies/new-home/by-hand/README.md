# Three islands to end the story on (#1625), shaped by hand

**Chosen by the user, 2026-12-22: the Evening Door** (D64). It is in every world now: `../../evening-door/README.md`, its
play files in `unity/Assets/StreamingAssets/EveningDoor/`.

The rule that picks the song's island in every world (`../README.md`) finds good homes, but low and plain ones. These
three are shaped by hand instead, as home, the forest island and the fjord island are, for the user to choose one. Nothing
in play is changed.

- `side-by-side.jpg`: the three beside each other, the same eight pictures of each.
- `door.jpg`, `sisters.jpg`, `sail.jpg`: a sheet each, every picture 1600 wide.
- `first.jpg`: the one to look at first, the Evening Door from 8 km off at dawn.
- `door/`, `sisters/`, `sail/`: each island held as the game holds one (the valley isle's island file: `island.json`,
  `island.bin`, 1200 by 1200 cells of 2 m), read back by the game's own reader. The arch is not in the file: a file of
  heights has one height a place (`DoorIsland.Vault`).

| | The Evening Door | The Two Sisters | The Standing Sail |
|---|---|---|---|
| in a line | the sun comes up inside a stone | a river falls between two peaks to the beach | a white sail that never sails |
| you come from | the west | the south | the east |
| land, highest | 65 ha, 299 m | 91 ha, 366 m | 94 ha, 352 m |
| landing | a sand beach inside the ring | a beach between the peaks | a beach at the head of a bay |
| the ship | in through the arch, 72 m of deep water wide, the stone 95 m over it; 13 m of water at her anchor, a row of 203 m | 15 m, a row of 195 m | 17 m, a row of 226 m |
| landing to camp | half a minute | under a minute | half a minute |
| fresh water | a fall of 111 m, 211 m from the camp; its stream a minute off | a fall of 125 m, 204 m from the camp; its stream a minute off | a fall of 15 m, 220 m from the camp; its stream a minute off |
| level ground for the village, for as much again | 100%, 100% | 100%, 100% | 99%, 99% |
| the high place | on top of the arch, 167 m, 14 minutes | beside the fall's lip, 141 m, 6 minutes by a ledge up the wall | the sail's peak, 333 m, 14 minutes |
| steepest 8 m of any way | 0.61 | 0.54 | 0.61 |

Level ground is the share of 55 m round gentler than 0.3 and dry, as `NewHomeRules` counts it (it asks 70%). Minutes are at
the player's walk (1.5 m/s). Walked in numbers by `e1625 numbers <sail|sisters|door>`.

## The three

- **The Evening Door.** A ring of green cliffs round a hidden bay; the one deep way in is an arch the ship sails through.
  The ring sinks to a low neck of sand opposite, so whoever comes from the west at dawn sees the sun rise in the arch, and
  each evening it sets there and lies over the water to the village (the sun sets due west all year in the game).
- **The Two Sisters.** Two horns with a high valley between them, ending at a wall; the valley's river falls the whole wall
  onto flat green ground behind the beach. The fall is a white thread from 8 km off.
- **The Standing Sail.** A white wall 350 m high, cut like a sail, on the side you come from; you sail round it, and
  behind is one long green slope down to a bay that faces the evening.

## The song

Plain, as the paper play's second set is (`docs/design/paper/P8-song-verses.md`). So far the song has pictures, not words: a
village, a storm, canoes leaving, a star, an island beyond (the shrine on the forest island).

> *The Evening Door*
> Sail to the morning until you see
> the sun come up inside a stone.
> Lower no sail: the door is high.
> Go in with the evening, and be home.

> *The Two Sisters*
> Two sisters stand with a river between them;
> it falls all day and it falls all night.
> Come up from the south until you hear it.
> You can drink where your bow comes into the sand.

> *The Standing Sail*
> There is a sail that never sails,
> white in the west when the day is new.
> Go round behind it, out of the wind:
> the grass comes down to the water for you.

## The rounds

1. **Shapes from above, then from 2 km.** All three read at once. The coasts were smooth as plates (now headlands and
   stacks), the Sisters' fall was 65 m and hardly seen (now 125), the Sail was a plain triangle (now a steep leading edge).
2. **Walked.** The Sisters' high place was half an hour round the back of the island (now a ledge cut up the wall, 6
   minutes); the Sail's way went at 0.80 and the Door's at 2.01 (both graded, 0.61). The high places had no view
   (now levelled, the trees off their seaward side, the Door's on the arch itself).
3. **From the ground.** The Door's fall slid down a slope (now a niche it drops clear in, 111 m); the arch's edge was
   jagged; worn ways were taken out, since nobody has lived there; the shallows were wider and paler; the Sisters' walls
   greener, to be kind.

## What it takes to put one in every world

1. **A place, the same in every world**, as the valley isle has (D55): its circle added to `IslandWorld.HandMade`, so the
   other islands keep clear. `e1625 place <island> <seeds>` looks for where none has to move. The Door:
   east of home, 38.5 km at 85 degrees, clear by 183 m in each of seeds 1 to 20, warmth 0.75; but its top would just show
   from home there, so a few kilometres farther out (from about 41 km it does not), a neighbour giving way in some worlds. The Sail:
   52 km at 280 degrees, 1.1 km clear, warmth 0.67 (seeds 1 to 6). The Sisters are to be come at from the south, and
   north of home it is cold and in sight (26 km at 352 degrees: warmth 0.43), so they would lie east or west of home and
   the last leg turn north.
2. **Its ground in the game:** the class moved into the island maker, or its file read by `IsleFileGround`, as the valley
   isle is; its dress (trees, sand, stone) by the maker's own.
3. **The Door only: its arch.** One mesh over the cut with its own collider, its far stand-in, and the sea's bed under it;
   the ship's masts, the camera and the weather's lee to be tried under it. The Sisters and the Sail need nothing new but a fall this high.
4. `NewHome` handed this island in place of its search; the village's plan laid on its kept ground (#1629).
5. A bench of its frame time: the pictures here say nothing of it.

## How the pictures were made, and what stands in

`node core/Experiments/E1625/pictures.mjs <folder>` (about 12 minutes), `e1625 above <island> <folder>/<island>`, then
`python3 tools/make/by-hand.py <pictures> <maps> <out>`. The sea, its colour, surf and shallows, the sky, clouds, haze, sun and
tone curve are the game's own shaders, through `tools/sea-bench` (its new `--land` draws an island in the same picture); the
palms, trees, plants and the ship are the game's own shapes. Stand-ins:

- The ground's, stone's, falls' and streams' shading (`tools/sea-bench/land.hlsl`), not `Land.shader`.
- Far trees are a dozen faces each; the grass is loose blades; the people are for size only.
- The dawn pictures are through a 22 degree lens; the game's own view shows it about a third as large.
- No bloom, no wind in the trees, no birds, no smoke, no sound; the island throws no shadow on the sea.
- One fair day's weather. The woods are placed roughly.

The tests: `dotnet test core/Experiments/E1625/Tests -c Release`.
