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

## The island maker's dress (I23)

`plan.png` is the isle's plan as the island maker dresses it (`dotnet run --project core/Islands -c Release -- valley
docs/design/studies/valley-isle/plan.png 960`): the file from above, 2.7 m a pixel, north up; the valley's square white
(the middle of the 3 x 3, 864 m a side, nothing laid in it and its looks the file's own), the five circles red, and the
site laid in each gold, numbered by its circle.

- **Biome:** green downs, the best fit (`Biome.Fit`) for the isle's place by the maker's own climate: warmth 0.67 by its
  latitude, strangeness 0.19 by its distance from home, wetness 0.60 (the isle's own: a reed lake, rivers, green). Its
  nature: 8 plants, 4 stones, 7 animals. Its looks are drawn on the beaches and the green ground outside the valley; the
  rock, the roads and the water keep the file's, so the ridge round the valley has no seam at the square's edge.
- **The sites:** in each circle the maker's rule picks one site or sight its ground suits (a major site before a sight,
  a sight before a minor site, then the one the most of the circle suits; no kind twice), laid at the suiting spot nearest
  the circle's middle with its whole footprint inside the circle, on land, off the water and out of the valley:

| # | Area | Laid | At (m) |
|---|---|---|---|
| 1 | West strip, north half | a windmill on the hill | −856, +589 |
| 2 | North of the valley's ridge | an old mine | −273, +959 |
| 3 | East, between the rock and the reed lake | temple ruins | +787, +395 |
| 4 | West strip, south half | a stargazer's tower | −729, −498 |
| 5 | South-west, near the bottom coast | a ruined keep | −460, −813 |

Tests: `core/Tests.Landplan/ValleyIsleDressTests`.

## The five built (#1557)

`places.png` is the sheet to judge (`dotnet run --project core/Islands -c Release -- valley-places <folder>`). A row a
place, numbered by its circle; the columns: 3 m from its door, 30 m, inside from its door, further in (the mill's stone
floor, the mine from outside, the temple's inner room, the stargazer's roof, the keep's hall), and from the sea, 500 m off
the shore on the bearing that shows it best, through a 16-degree lens; right, the isle, north up. The pictures have no
grass, trees or shadows.

| # | Place | To walk into | Triangles whole, plain, block | Round (m) of its kind's |
|---|---|---|---|---|
| 1 | windmill | the meal floor; a stair to the stone floor under the cap | 8,130, 914, 34 | 9.0 of 10 |
| 2 | old mine | the level; the stall at its fallen end | 3,496, 584, 50 | 17.5 of 18 |
| 3 | temple ruins | porch, nave, inner room, all open to the sky | 9,828, 720, 96 | 19.7 of 30 |
| 4 | stargazer's tower | three floors and the roof with its sighting stone | 12,408, 1,488, 40 | 5.8 of 10 |
| 5 | ruined keep | the yard, the hall, the undercroft, the strongroom | 17,772, 1,212, 96 | 21.4 of 22 |

They are not in play yet (#1570).
