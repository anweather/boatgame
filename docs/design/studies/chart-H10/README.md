# The crew's chart drawn, seed 1 (H10, as answered in H12)

The chart as `ChartDrawing` draws it after the user's answers of 2026-11-26 (`docs/work/RULINGS.md`): each redraw
doubles the distance the sheet covers; a knotted cord along the sheet's southern edge, a knot each day's sail of the
crew's slowest boat (a raft here: 1.7 m/s for one of the world's 20-minute days, 2.04 km), every fifth knot larger;
small islands drawn larger than true, never under 1/90 of the sheet's width, never overlapping; a name written only
once learned; a wide sheet, 4 by 3 (1400 x 1050 pixels). Made by
`dotnet run --project core/Islands -c Release -- chart 1 all docs/design/studies/chart-H10` on the island maker's
world of seed 1 (240 x 120 km), on Linux, 2026-11-26. The rules: `unity/Assets/Boat/Scripts/Chart/CLAUDE.md`.

| picture | what it shows | the sheet covers | a pixel | a knot of the cord | the cord | redraws | the least island drawn |
|---|---|---|---|---|---|---|---|
| `chart-1-start.png` | the start: the wreck cay walked round from its beach and a look from it; home seen close, both nameless | 2.83 x 2.12 km (step 2) | 2.0 m | 2.04 km, 1008 px | 1 day's sail | 1 | 15.6 px, 31 m |
| `chart-1-crossing.png` | after the first crossing: sailed to the village's dock, landed, walked up; the village (Rungo) visited names home, and a person there names the three islands nearest (the wreck cay among them) | 5.66 x 4.25 km (step 3) | 4.0 m | 2.04 km, 504 px | 2 days' sail | 2 | 15.6 px, 63 m |
| `chart-1-ten.png` | after ten islands, each the nearest not yet landed, sailed to with a look from the deck every 100 m, landed and climbed: landed on and walked, but nobody named them, so only the four names stand | 90.6 x 68.0 km (step 7) | 64.7 m | 2.04 km, 32 px | 41 days' sail | 6 | 15.6 px, 1.0 km |
| `chart-1-whole.png` | the debug whole chart (`ChartSettings.wholeChartUnlocked`): every island walked and named by its seed's name, every city visited, the sheet joined east to west, the fog walls north and south | 240 x 180 km (the world's width, joined) | 171.4 m | 2.04 km, 12 px | 110 days' sail | none (joined at its first span) | 15.6 px, 2.7 km |

The sheet's height is three quarters of its width: the world's 120 km north to south leaves bare cloth above and below
the fog walls on the whole chart.
