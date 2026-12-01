# The valley isle: where the island maker adds places

`circles.png` is the user's own markup (2026-11-29) of the 5e game's valley isle. The red circles are empty land that
"each need something on the island". The user said the boat game's island maker fills them (2026-11-29: "Boat game
island maker"), with its sites and sights. The valley in the middle stays as the 5e game makes it.

**There are five circles.** The 5e session first said six, which was a miscount; the picture has five.

## The island

- **Map:** `world/maps/valley-isle` in anweather/5e-compatible-game, landed on its `dev` at 85981c68.
- **Size:** 3 x 3 world squares, 1728 x 1728 cells of 1.5 m, so 2,592 m a side.
- **The picture:** 960 px covers the whole map, about 2.7 m a pixel, with north up.
- **The island file:** 5e's `Chem.IslandFile`. The format is in 5e `docs/design/engine-in-boat-game.md`, "The island
  file".

## The five areas, in the island file's metres

Positions are measured from the island's middle, east (+) and north (+), as `IslandFile.Metres` gives them. Each area is
an ellipse: a centre plus its half-widths east–west and north–south. They are read off the picture, so they are good to
about ±30 m.

| # | Area | Centre east, north (m) | Half-widths E–W, N–S (m) | There today (5e generator) |
|---|---|---|---|---|
| 1 | West strip, north half | −810, +595 | 190, 390 | a north–south road; a ruin near its north end |
| 2 | North of the valley's ridge | −285, +825 | 300, 190 | a ruin beside the road |
| 3 | East, between the rock and the reed lake | +795, +390 | 200, 175 | a road and a river from the valley to the lake |
| 4 | West strip, south half | −865, −430 | 200, 500 | grass, boulders, the road's south end |
| 5 | South-west, near the bottom coast | −445, −795 | 255, 270 | grass and boulders |

All five have only sparse trees (about 2% of cells). The isle's two generated villages, Fogmere in the north-west
corner and the Grey Mere on the east coast, are outside the circles. The 5e generator's roads, ruins and villages are
not in the island file: it carries heights, looks and the valley's things only. So the island maker can lay these areas
out freshly.
