# The chart: what the crew has found, drawn to fill the cloth (H10)

Plain C# built in the core (`core/World/World.csproj` takes every file here), tested in `core/Tests/ChartTests.cs`,
drawn by `core/Islands` (`chart`). The `chart` module uses only `world` (`World`, `Seeded`) and `landplan`
(`IslandPlan`: where the islands are, their size and heights, home, the wreck cay). Nothing in the game calls it yet:
holding it, the ship's table and the village's copy are H11. The user, 2026-11-26: "this fills up the entire map that
you're looking at when you only know a little bit, and then as you know more, the little bit you know is smaller".

## Its face

- **`Chart`**: the crew's chart, one a crew (`GLOSSARY.md`: **Chart**). The game tells it what happens:
  `Look(eye, eyeHeight, seeMetres)` (each eye aboard, about once a second; `seeMetres` is how far the air lets an
  island's top be noticed, `Air.ReachIn(...) * ln 5` as the horizon census has it), `Sailed(at)` (where the boat is,
  as often), `Landed(at)`, `Walked(at, height)` and `Visited(place)` (a `ChartPlace`: a settlement's key, where it
  is, a city or a village). `Advance(seconds)` eases a redraw. Everything it keeps is a union or a most-of, so the
  same deeds in any order, from any player, give the same chart: one copy, kept by the host, the same for all.
- **`Charted`**, how well a side of an island is known: **glimpsed** (seen from the deck far off), **aloft** (seen
  from the crow's nest or a hilltop within `aloftMetres`, or from anywhere within `closeMetres`), **landed**,
  **walked**. An island is charted side by side, its sixteen sides each at its own level: a look marks the sides
  facing the eye (`deckFacing`, `aloftFacing` degrees either way of the eye's bearing), landing the sides round the
  landing, walking those round the walker, and standing at its top (`summitShare` of its peak) the whole island.
  An island is seen by the horizon census's rule: its top over the world's curve from the eye (`curveRadius`), within
  `seeMetres`, and wider than `narrowestNoticed` in the eye. Its name is known once landed on or walked, or a
  settlement on it visited (`ChartNames`, from the seed and the place).
- **The sea sailed over**: cells of `seaCell` metres within `seaSeenMetres` of every look and mark; the **track**, a
  point every `trackEvery` metres.
- **`ChartSpan`**, the **span** (how much of the world the cloth shows) and its **redrawing**: the span is a
  whole number of **steps** across, `homesAcrossFirst` of the home island's lengths at step 0, each step
  `stepScale` (2) times the last, centred on what is known (snapped to `centreSnap` of the span). **The rule:** when
  what is known, widened by `margin` of the span on every side, no longer fits the cloth (`aspect` 4:3), the chart is
  redrawn at the smallest step that holds it, centred on it again; never larger, never by less than a step, never
  between deeds. A redraw eases from the old span to the new over `easeSeconds` (`Drawn`), and `redraws` counts them.
  What is known for the span is the sea sailed over, the track, the settlements visited and the islands charted
  aloft or better: a glimpse far off is drawn where the span reaches it and, beyond it, as a faint peak at the cloth's
  edge on its bearing, but does not grow the span. The span is worked out from what is known alone and the home
  island's length, so the world's size and edge cannot be read from it.
- **The world's wrap**: places are kept unwrapped near where the crew has been (`crewX`), so the chart runs on east
  and west past the world's seam as one sea. When the crew has sailed a whole world round (what is known spans
  `World.Around`), `round` is set, the span becomes the world's own width (the one time its true size shows: it has
  been reached) and the cloth's east and west edges **join**: drawn wrapped, with a mark at both edges that the sea
  runs on. The northern and southern edges (`World.North`, `World.South`) are drawn as a fog wall only once the sea
  sailed over comes within reach of them.
- **The yardstick**: the home island's length (`Chart.Yardstick`, 236 m on every seed today). The cloth's scale is a
  **knotted cord** in its lower left: a knot each home's length, or each ten (bigger knots) or each hundred (double
  knots), its length a round number of homes (1, 2 or 5 times ten to a power) near `cordShare` of the cloth. A
  navigator reads "this cord is five knots of ten homes". Each redraw halves the cord's knots' spacing.
- **`ChartSaved`**: the chart as a text of its own, `Version` 1, `Write` and `Parse` (`Read`, `Newer`,
  `WillNotRead`); a line for the crew, the span, each island (place, half, top, width, sixteen side levels, name
  known), each place, the track, and the sea as runs of cells a row. The save holds it as one string field (no new
  global save version is taken here: the save's builder adds the field, raises `SaveGame.Version` and the field
  reads empty in older saves, which `Parse` gives a new chart for). 1 KB at the start, 12 KB after ten islands.
- **The whole chart unlocked**: `ChartSettings.wholeChartUnlocked` (a debug setting); `Chart.Shown(chart, ref
  unlocked, places)` gives `Chart.Whole(...)` while it is on: every island walked and named, every settlement
  visited, all the sea known, the span joined. The crew's own chart is left as it was.
- **`ChartDrawing.Draw(chart)`**: the chart as a picture (`ChartPicture`: `rgb` rows from the top, north up; Unity's
  texture rows run from the bottom), in ink on bark cloth (`ChartLook`): the bare cloth with its fibres where nothing
  is known; the sea sailed over as a pale wash with wave marks, its edge a soft fog; each island drawn side by side as
  charted (a glimpsed side faint and rough, its coast broken; aloft firmer, with reef stipple and light hatching;
  landed and walked exact, with hatching for heights, contours and a shore line offshore); small islands drawn at
  least `leastIslandPixels` across, as hand charts do; a peak mark on islands seen only from afar; the crew's track
  dotted red; huts for a village visited, more within a wall for a city; names in ink (settlements in red); a wind rose
  with the pole star over north; a border of teeth; the knotted cord. About 1 s at 1400 x 1050 for a voyage's chart,
  25 s for the whole chart of the island maker's world.

## Every number is a setting

`ChartSettings` (the rules) and `ChartLook` (the drawing). Nothing reads a constant of its own but the sixteen sides
(`ChartedIsland.Sides`) and the save's `Version`.

## Checks

- `dotnet test core --filter ChartTests`: the first span is the smallest step that holds the wreck cay, home and the
  sea seen, with home wholly on it; the span is redrawn by whole steps, never back, what is known always fitting it,
  and redrawn about once in tens of deeds; the span a step smaller could not hold what is known (so it is set by what
  is known alone) and is under half the world's width; the same voyage gives the same saved text twice and the text
  this PC gave (a hash: another machine checks it on its run); every eye in any order gives the same chart; a saved
  chart reads back to the same text, box, track and span, a newer one is refused and a broken one will not read; a
  glimpse marks only the sides facing the eye and does not grow the span; sailing round joins the cloth at the
  world's width and not before; the whole chart unlocked has every island walked and named; names are fixed.
- `dotnet run --project core/Islands -c Release -- chart [seed] [start|crossing|ten|whole|all] [folder] [made|squares]`:
  a scripted voyage (begun on the wreck cay's beach; the first crossing to the village's dock, landed, walked up to
  the village; ten islands, each the nearest not yet landed, sailed to in a straight line with a look from the deck
  every 100 m, landed where the line meets land and climbed to its top for a look round) on the island maker's world
  (`made`, the default) or today's squares, its pictures (`chart-<seed>-<stage>.png`, into `unity/Builds/pictures/chart/`, not
  in git) and a table: each stage's span, step and redraws, the span against the world's width, the cord, the islands
  at each level, the saved size and the cost of a look and a mark. About 2 minutes, most of it the island maker
  making the whole world for the unlocked chart.

## As built, seed 1 (the island maker's world)

| stage | span across | step | redraws | span / world | cord | saved |
|---|---|---|---|---|---|---|
| the start, on the wreck cay | 2.8 km | 2 | 1 | 0.012 | 2 homes, a knot each | 0.7 KB |
| after the first crossing | 5.7 km | 3 | 2 | 0.024 | 5 homes, a knot each | 0.9 KB |
| after ten islands | 90.6 km | 7 | 12 | 0.378 | 50 homes, a knot each ten | 12.1 KB |
| the whole chart unlocked | 240 km | joined | | 1 | 200 homes, a knot each ten | 33.7 KB |

Keeping it while sailing: a look about 0.02 to 0.05 ms and a mark under 0.015 ms, so under 0.1 ms a second at one of
each a second (the islands' plan asked for the islands near, today's squares or the made islands' outlines).
