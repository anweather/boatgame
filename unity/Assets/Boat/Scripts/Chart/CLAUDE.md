# The chart: what the crew has found, drawn to fill the cloth (H10, H12)

## As a module (R25)

- **Is:** `Boat.Chart` (R18): the crew's chart as plain sums. Not the chart drawn in the hand (`Play/ChartSheet.cs`, `Play/Shaders/ChartSheet.shader`, the player's).
- **Faces:** none filled by the game. **May reference:** `Boat.World`, `Boat.Faces`, `Boat.LandPlan`, `Boat.Goals` (its `.asmdef`, held to `tools/work/modules.txt` by the lint).
- **Shaders:** none. **Tests:** `core/Tests.Chart/` (`ChartTests`, `GrownHomeChartTests`, `BoatPaceTests`, `ChartTracksTests`, `NoArrowAtSeaTests`, the Editor's too until #1548); none in Unity. **Scene part:** none.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs`; `dotnet run --project core/Islands -c Release -- chart` for the chart's pictures. The rest of this file is its detail and its gotchas.

Plain C# built in the core (`core/World/World.csproj` takes every file here), tested in `core/Tests.Chart/ChartTests.cs`,
drawn by `core/Islands` (`chart`). The `chart` module uses only `world` (`World`, `Seeded`, `AskBoat`), `landplan`
(`IslandPlan`: where the islands are, their size and heights, home, the wreck cay) and `goals` (`AskPace`:
the economy's fair-weather pace of each boat, for the cord's day's sail). The game's half is H11 (below, "In play"). The user, 2026-11-26: "this fills up the entire map that you're looking
at when you only know a little bit, and then as you know more, the little bit you know is smaller". Their answers of the
same day (`docs/work/RULINGS.md`), built in H12: each redraw doubles the distance the sheet covers; a knotted cord along
the sheet's edge, knots a day's sail apart, redrawn with the sheet; small islands drawn larger than true, their outline
kept, never under a readable size; a name written once heard from a person, read on a sign, or its settlement visited,
an island seen from afar drawn nameless; a wide sheet, 4 by 3, held in both hands.

## Its face

- **`Chart`**: the crew's chart, one a crew (`GLOSSARY.md`: **Chart**). The game tells it what happens:
  `Look(eye, eyeHeight, seeMetres)` (each eye aboard, about once a second; `seeMetres` is how far the air lets an
  island's top be noticed, `Air.ReachIn(...) * ln 5` as the horizon census has it), `Sailed(at)` (where the boat is,
  as often), `Landed(at)`, `Walked(at, height)` and `Visited(place)` (a `ChartPlace`: a settlement's key, where it
  is, a city or a village, and `name`, the name it is known by there; none: `ChartNames`), `NameLearned(where, name)`
  and `Fleet(slowestBoat)`. `Advance(seconds)` eases a redraw; `Redrawn` (an event, `ChartRedraw`: the span before and
  after, the day's sail, joined, the count) is raised at each redraw. Everything it keeps is a union or a most-of, so the
  same deeds in any order, from any player, give the same chart: one copy, kept by the host, the same for all.
- **`Charted`**, how well a side of an island is known: **glimpsed** (seen from the deck far off), **aloft** (seen
  from the crow's nest or a hilltop within `aloftMetres`, or from anywhere within `closeMetres`), **landed**,
  **walked**. An island is charted side by side, its sixteen sides each at its own level: a look marks the sides
  facing the eye (`deckFacing`, `aloftFacing` degrees either way of the eye's bearing), landing the sides round the
  landing, walking those round the walker, and standing at its top (`summitShare` of its peak) the whole island.
  An island is seen by the horizon census's rule: its top over the world's curve from the eye (`curveRadius`), within
  `seeMetres`, and wider than `narrowestNoticed` in the eye.
- **Names** (H12): an island's name is written only once **learned**: `NameLearned(where, name)` when a person says it
  or a sign shows it (the talk module calls it, with the place's position as the talk has it: `TalkTown`'s own place,
  or a `TalkNeighbour`'s `offset` from it, and the name it said, `TalkTown.NameOf(place)`), or a settlement on it
  `Visited`. Landing on an island or walking it names nothing, and one seen from afar is drawn nameless. A name learned
  names the island nearest `where` within `nameWithin` (600 m) of its coast, nothing if none (open sea); it is kept
  (`learned`, by the island's key) even for an island not yet seen, and written once the island is seen, but it never
  grows the span. Two names for one island: the first in ordinal order is kept, so any order of hearing gives the same
  chart. A name not learned but needed (the whole chart unlocked) is `ChartNames`' (from the seed and the place).
  `NameOf(island)` and `NameOf(place)` give what is written. The drawing's letters are A to Z; other characters are
  left as a gap.
- **Leading marks** (#1782, `-leading-marks`; `leads`, `ChartLeads`): `Leads(standing, eyes, within)`, asked by `CrewChart` once a second,
  puts a pair on when somebody of the crew is within 250 m of it while both stand and takes it off when somebody is there and it stands
  no more. Saved as `lead <near x> <near y> <far x> <far y>`, a line an older game passes over, so `Version` stays 3.
- **The sea sailed over**: cells of `seaCell` metres within `seaSeenMetres` of every look and mark.
- **The tracks** (#1665, `ChartTrack`): a line for each boat (`Sailed(where, boat, kind)`, by her name, a lashed craft by
  its root's) and one for each person aboard none (`Afoot(where, who)`, by their `CrewKeys` key), a point every
  `trackEvery` metres of its own way, whoever else is out. A leap past `trackLifts` (800 m: adrift with nobody aboard,
  lost and laid again at the dock, set down elsewhere) lifts the pen: a new **leg**, nothing drawn over the gap. All
  lines together keep at most `trackPointsMost` (800) points: past it the longest gives up the point its line misses
  least, so an evening's straight runs go first. `TrackOf(of, afoot)`; `ChartTrack.Way` is the last two points of the
  last leg, none until 400 m are made. A person's line that draws nothing yet is not saved or sent.
- **`ChartSpan`**, the **span** (how much of the world the sheet shows) and its **redrawing**: the span is a
  whole number of **steps** across, `homesAcrossFirst` of the home island's lengths at step 0, each step
  `stepScale` (2) times the last (snapped to `centreSnap` of the span). The first span is the smallest step that holds
  what is known, centred on it. **The rule (H12):** when what is known, widened by `margin` of the span on every side,
  no longer fits the sheet (`aspect` 4:3), the chart is **redrawn at twice the span**: one doubling a redraw, each
  raising `Redrawn`; a deed that outgrows even that (a load, a jump) gives a doubling after another, each its own
  redraw. The doubled sheet leans the way what is known grew: along a side it outgrew, what is known is set against the
  opposite edge (its margin and a snap's grid from it), so the room lies ahead; along a side it did not, it is centred.
  Never larger again, never between deeds. A redraw eases from the old span to the new over `easeSeconds` (`Drawn`),
  `redraws` counts them, and `daySail` is the day's sail the cord is tied by from that redraw on.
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
- **The yardstick**: the home island's length (`Chart.Yardstick`, 236 m on every seed today) sets the first span only.
- **The knotted cord** (H12): the sheet's scale, a cord along its southern edge from border to border (less
  `cordInset` at each end), a knot each **day's sail** from its western end, every `bigKnotEvery` (5th) knot larger.
  A day's sail is `Chart.DaySail`: the crew's slowest boat (`slowest`, told by `Fleet(AskBoat)`, a raft until told)
  at its fair-weather pace as the economy reckons it (`settings.pace`, `AskPace.Default`: raft 1.7, canoe 2.6, ship
  4.8 m/s) for one of the world's own days (`AskPace.DaySeconds`, `GameDay.Minutes`, 20 minutes): a raft's day is
  2.04 km, a canoe's 3.12 km, the ship's 5.76 km. The cord is tied again only at a redraw (`ChartSpan.daySail`): a
  slower or faster fleet shows at the next. It reads what is known in days and never the world's size: before the crew
  has sailed round the sheet is set by what is known alone, and once joined the cord ends short of the sheet's width.
  A navigator reads "forty-one days' sail along this edge". `ChartPicture` gives `cordKnots`, `knotMetres`,
  `cordMetres`, `cordPixels`.
- **`ChartSaved`**: the chart as a text of its own, `Version` 3, `Write` and `Parse` (`Read`, `Empty`, `Newer`,
  `WillNotRead`); a line for the crew (with its slowest boat), the span (with its day's sail), each island (place,
  half, top, width, sixteen side levels, name known), each place (with its name, escaped, or `-`), each name learned
  (`name <island key> <escaped name>`), each track (`boat <name> <kind>` or `foot <who>`, a `/` before each leg, its first
  point whole and each after it as the step from the last), and the sea as runs of cells a row. Version 1 (H10) reads as a
  raft's day and no names learned. Versions 1 and 2 kept one `track` for the whole crew: it is unpicked into legs (a
  scribble between two boats over 800 m apart comes out as their two lines) and kept as `ChartTrack.Unnamed` until
  `GiveUnnamed(boat, kind)` gives it to the boat the crew was last on (`CrewChart.GiveTheOldTrack`, at a load's end).
  Four boats' lines after four hours: 3.6 KB. **The save holds it** as `SaveGame.chart`, a string field (version 23, H12;
  `SaveGame.ChartKept`): an older save's is empty, which `Parse` reads as `Empty`, a new chart. 0.7 KB at the start,
  12 KB after ten islands, 34 KB for the whole chart.
- **The whole chart unlocked**: `ChartSettings.wholeChartUnlocked` (a debug setting); `Chart.Shown(chart, ref
  unlocked, places)` gives `Chart.Whole(...)` while it is on: every island walked and named, every settlement
  visited, all the sea known, the span joined (the one chart that is joined at its first span, with no redraw). The
  crew's own chart is left as it was.
- **Where a layer of the drawing is:** `ChartCloth` (the cloth, the sea), `ChartIslands`, `ChartLines` (the boats' ways), `ChartLettering`
  (settlements, names), `ChartFarSigns` (what was seen from a seat), `ChartRim` (border, rose, cord, the world's edges), each on a `ChartCanvas`; `ChartDrawing.Draw` lays them in order.
- **`ChartDrawing.Draw(chart)`**: the chart as a picture (`ChartPicture`: `rgb` rows from the top, north up; Unity's
  texture rows run from the bottom), `look.width` by three quarters of it (1400 x 1050), in ink on bark cloth
  (`ChartLook`): the bare cloth with its fibres where nothing
  is known; the sea sailed over as a pale wash with wave marks, its edge a soft fog; each island drawn side by side as
  charted (a glimpsed side faint and rough, its coast broken; aloft firmer, with reef stipple and light hatching;
  landed and walked exact, with hatching for heights, contours and a shore line offshore); small islands drawn larger
  than true (below); a peak mark on islands seen only from afar; each boat's
  track in red, told apart by the boat (the pictures and why: `docs/design/studies/chart-tracks-1665/`): the raft's dots, a canoe's short strokes, the ship's long
  ones, a second of a kind's in twos with two marks under her picture; her small picture beside the line's end, clear of
  islands; a person's footprints; an arrowhead only on the line named to `Draw(chart, arrowOf, afoot)`; huts for a village visited, more within a wall for a city; names in ink (settlements in red); a wind rose
  with the pole star over north, in the north-east corner; a border of teeth; the knotted cord. About 1 s at 1400 x 1050 for a voyage's chart,
  25 s for the whole chart of the island maker's world.

- **Small islands drawn larger** (H12, `ChartIslands.Growth(chart, metresAPixel, sheetPixels)`): each island is drawn
  from its own outline, scaled about its centre by a growth of at least 1 (never smaller than true). **The least size:**
  an island narrower than `leastIslandShare` (1/90) of the sheet's width is grown until it is that wide (15.6 px on the
  1400 px sheet; on a sheet held in both hands, about 60 cm wide, about 7 mm). **The rule for two close together:**
  each island may grow only into its own half of the free water between it and each neighbour on the chart, less a gap
  of `islandGapShare` (1/350) of the sheet's width: with `half` an island's reach from its centre and `d` the distance
  between two centres, `half_a x grow_a <= half_a + (d - half_a - half_b - gap) / 2`, so `half_a x grow_a + half_b x
  grow_b <= d - gap` and two grown islands never overlap; where the water is too narrow for both to reach the least
  size, each is drawn at what its half allows (never under true), so a tight pair reads as two small islands, not one.
  Only islands on the chart count: an island seen later may make its neighbour drawn smaller at the next drawing.

## In play (H11, `Play/CrewChart`, `Play/ChartSheet`)

- **One chart a crew** (`CrewChart`, made at the scene's load): kept by the host or a lone player and fed by every
  player about once a second: each one's eyes `Look` (how far: `Air.ReachIn` by the humidity here times ln 5, no further
  than the fog lets one see, `Sky.SeeHere`), `Sailed` aboard any boat (hanging on to her side is not aboard), `Afoot` aboard none, `Landed` on a first step ashore, `Walked` while
  afoot on land, `Visited` the home village within its round. The cord is tied by the crew's slowest boat afloat (`CrewChart.Slowest`:
  a raft, a canoe, the ship), its fair-weather pace the boats' own data (`World/BoatPace`, the world module: the goals'
  `AskPace` and the player read the same numbers, the curator's ruling). Its text (`ChartSaved`) goes to the crew when
  it changes, at most every 2 s, and again every 10 s for one who joins (`NetWorld.ChartTextRpc`, packed by `TextPacked`: one call carries 64 KB); a crew member's copy
  is that text read back. Saved (`SaveGame.chart`, `PauseMenu`) and loaded when the save keeps it (version 23).
- **The sheet** (`ChartSheet`): bark cloth on a lectern at the ship's chart table by her wheel (`ShipPlan.ChartTable`,
  made when she is laid) and one in the village (5 m from the fire, 120 degrees from the way to the sea), both showing
  the crew's chart. An empty hand closed looking at one (anywhere on it, within reach; the aim ring on it) takes it up:
  held before the eyes, 0.6 by 0.45 m at 0.42 m, filling most of the view; a hand closed again stows it. Drawn by
  `ChartDrawing.Draw` on a worker from a copy of the chart's text, in kept arrays (`ChartRoom`), at most every 3 s and only while a sheet is held or in sight
  (`OpenSheet`) or the brush is due; `Chart.Version` says whether anything changed, so what changes the text must raise it (the whole chart, `Chart.Whole`, while
  the debug row unlocks it; in a scripted run shown 10 s of the game's time after it began, `ScriptedShownAfter`, B400), rows flipped for Unity; at a redraw the new drawing is inked over the old from the middle out
  over the chart's easing time (`Play/Shaders/ChartSheet.shader`, which the building kit carries so a build has it) with a
  soft brush (`Chart: inked`); other changes are swapped in at once. Lit by the daylight. Another player holding it is
  seen holding a sheet before their eyes (`NetSailor`'s chart flag, `Sailor.ChartUp`).
- **Whose way the arrow shows** (#1665, `CrewChart.ArrowOf`): the boat of whoever holds the chart, asked once a second on
  each machine: my own while I hold it or nobody does (a lectern's sheet), else the mate's who holds it (every sheet on a
  machine shares one drawing, so while I hold mine a mate's sheet shows my arrow too). On a mate's boat it is that
  boat's. Swimming or ashore it is the holder's own footprints, and none until they have gone 400 m; the boats' pictures
  still say where each was left.
- **The debug page:** "The whole chart" and "The chart as found" (`CrewChart.Unlock`).
- **Shown on the Mac (H11):** taken by hand from the ship's lectern; carried with the raft from 60 m off the village
  to off the forest island, held, 14 islands to 15, two redraws (5.7 km to 11.3 to 22.7 km across), each inked over the
  last; the whole chart unlocked and drawn on the worker; `CrewChart.Update` and `ChartSheet.Update` 0.01 ms a frame
  each in the Editor. Two players (`make/net.mjs <folder> 80 local chart`, `Net/Runs/NetChartTest`): both took it up by hand,
  the same chart's text at 58 of 65 moments (the rest within a send), each seeing the other hold it at all 54 moments
  both held it. `node tools/measure/play/chart.mjs <folder>` films it.

## No arrow out of sight of known land (#1670, `-no-arrow-at-sea`, off, in `-all-new`)

The study, the table of signs and the sums: `docs/design/studies/no-arrow-at-sea/`. Off, `CrewChart` makes none of this.

- **`KnownInSight`**: is an island on the chart in sight and standing out, by eye height, the air and fog, the light (a
  share of the day's sight by night, more under a moon) and, by night, the lights of a settlement one has been in. The
  switch's number is what counts as known: 1 any charted island, 2 only one charted aloft or better.
- **`ChartCrew`**: the crew as companies (aboard one boat, or within `TogetherWithin`), stepped once a second by the host
  in place of `Look`, `Sailed` and the rest. Sure: all goes on the chart. `SureFor` seconds with no known land: the last
  sure place stays and everything goes into `held`, a chart of its own. Sure again: `held` joins the chart at once
  (`Chart.Join`), `found` names the island for `FoundShownFor` seconds. Parted friends each keep `own` until they meet;
  who leaves the game leaves theirs on the chart. A strange island is no answer until somebody stands on it.
- **`ChartCrewSaved`**: its lines follow the chart's own in the same text (saved and sent), and there are none while all are
  together and sure. The version is not raised: an older reader passes the lines by.
- **`ChartLostMarks`**: the pale mark, the hour as a sun's arc, the loop. `ChartCrewSaved.Seen` is the chart as one holder has it.

## Every number is a setting

`ChartSettings` (the rules) and `ChartLook` (the drawing). Nothing reads a constant of its own but the sixteen sides
(`ChartedIsland.Sides`) and the save's `Version`.

## Checks

- `dotnet test core --filter ChartTests`: the first span is the smallest step that holds the wreck cay, home and the
  sea seen, with home wholly on it; the span is redrawn by whole steps, never back, what is known always fitting it,
  and redrawn about once in tens of deeds; the span a step smaller could not hold what is known (so it is set by what
  is known alone, at most one doubling past the least that would hold it) and is under half the world's width; each
  redraw is an event, the count of them, doubling the sheet, tied by the day's sail, and rare (under one in a hundred
  marks sailing out); the cord is knotted a raft's day apart, runs along the edge, is not tied again by a new fleet
  until the next redraw and then by the canoe's day, and is shorter than the world on the whole chart; every island
  grown at least 1, no two grown islands overlapping (with the gap), every island with water to spare at least the
  least size, on a voyage's chart and the whole chart; a name only once learned (the wreck cay walked but nameless,
  home named by its village, a glimpsed island nameless until heard, a name heard of an unseen island written once it
  is seen and never growing the span, a name for open sea naming nothing, any order of hearing the same name); the
  sheet 4 by 3; the same voyage gives the same saved text twice and the text this voyage gave (a hash, `5036F0A153ED4214` since #1625 took the island 5.9 km west of the Evening Door off it, `D3C264F66773D5AD` since #1665 wrote the same points as legs, `3E942116E96B6BFD` since W17 moved the forest island to 160 degrees, `A0D6F0CE7F78E837`
  on Linux in H12; H10's hash was given alike on the PC and on Linux); every eye in any order gives the same chart; a saved
  chart reads back to the same text, box, track and span, with its names learned, an empty one is a new chart, a
  version 1 one reads with a raft's day, a newer one is refused and a broken one will not read; a
  glimpse marks only the sides facing the eye and does not grow the span; sailing round joins the cloth at the
  world's width and not before; the whole chart unlocked has every island walked and named; names are fixed.
- `dotnet test core/Tests.Chart --filter ChartTracksTests` (#1665): two to four boats each draw the line they draw alone.
  `... -- chart [seed] fleet [folder] squares` draws three boats' hour and four boats' evening.
- `dotnet run --project core/Islands -c Release -- chart [seed] [start|crossing|ten|whole|all] [folder] [made|squares]`:
  a scripted voyage (begun on the wreck cay's beach; the first crossing to the village's dock, landed, walked up to
  the village, where a person names the three islands nearest; ten islands, each the nearest not yet landed, sailed to in a straight line with a look from the deck
  every 100 m, landed where the line meets land and climbed to its top for a look round) on the island maker's world
  (`made`, the default) or today's squares, its pictures (`chart-<seed>-<stage>.png`, into `unity/Builds/pictures/chart/`, not
  in git) and a table: each stage's span, step and redraws, the span against the world's width, the cord in days, the
  islands at each level and how many are named, the least island size, the saved size and the cost of a look and a mark. About 2 minutes, most of it the island maker
  making the whole world for the unlocked chart.

## As built, seed 1 (the island maker's world, H12)

The pictures: `docs/design/studies/chart-H10/` (its README says each one's scale).

| stage | span across | step | redraws | span / world | cord | named | saved |
|---|---|---|---|---|---|---|---|
| the start, on the wreck cay | 2.8 km | 2 | 1 | 0.012 | 1 day's sail (a raft's, 2.04 km, 1008 px) | 0 | 0.7 KB |
| after the first crossing | 5.7 km | 3 | 2 | 0.024 | 2 days' sail, 504 px a knot | 4 (home by its village, three by a person) | 1.0 KB |
| after ten islands | 90.6 km | 7 | 6 | 0.378 | 41 days' sail, 32 px a knot | 4 | 12.2 KB |
| the whole chart unlocked | 240 km | joined | | 1 | 110 days' sail, 12 px a knot | 550 | 33.7 KB |

H10's rule (the smallest step that holds, re-centred) redrew the ten islands' voyage 12 times to the same 90.6 km;
doubling with the lean redraws it 6 times. Doubling centred, without the lean, reached 181 km (0.76 of the world).

Keeping it while sailing: a look about 0.03 to 0.07 ms and a mark under 0.015 ms, so under 0.1 ms a second at one of
each a second (the islands' plan asked for the islands near, today's squares or the made islands' outlines).
