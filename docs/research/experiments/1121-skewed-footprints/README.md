# 1121: skewed footprints along a bending lane

## The question

Would houses with skewed four-sided footprints close the wedge gaps and overlaps along a bending lane, so that a
town's core reads as a corridor? Their side walls would turn to the lane's bend, so the front and back walls are no
longer parallel. Does the skew show from the street, and how large can the skew angle get before it shows? From
Stålberg on Nightcall: "you can skew the pieces quite a lot before it starts to become a problem"
([note](../../videos/notes/building-2026-12-15-townscaper-ai-and-games.md), issue #1121).

## What was built

A console project, `core/Experiments/E1121/`. It reads the core and changes no game file.

- **`FootprintTrial`** is a Trial copy of a plain house built on four given corners instead of the kit's rectangle.
  Its walls run between consecutive corners. Its ridge is level and runs along the line joining the two gables'
  midpoints, and each gable's slopes meet that ridge. The roof can turn its gables to the lane (chalk's flint house)
  or its eaves to the lane (the villages' cottages). The house is drawn as plain walls, a door and windows, with no
  coursing or overhang.
- **`RowTrial.Joined`** takes a side's houses in order along the lane. Any two neighbours whose front corners lie
  within 3 m of each other get one shared side wall. That wall runs through the point where their two fronts meet,
  turned halfway between the two fronts (the line splitting the bend). The two ends of a row stay square.
- **`FrontedTrial`** is a copy of `CityRows.Fronted` that tests each building as a four-cornered footprint instead of
  a plot's rectangle. On the chalk core's lanes it gives exactly the game's numbers when it is fed the game's
  rectangles: 82.1% of 335 m, and the same widest gap on every lane. On a test lane nothing is left out of the
  measure, and the first and last half metre of the row is not measured.
- **Rows laid as `TownCore.Rows` lays them:** rectangles centred on the lane every 7 m, their fronts 2.7 m from the
  lane's middle. A house that overlaps one already laid is slid on 1 m. The rows are not then filled by `Gaps` or
  `Closer`.
- A copy of the core's rasteriser (`KitRaster`) and PNG writer draw the pictures.
- Every varying number is seeded, through `Seeded`. A house's eaves are one storey and a half, or two storeys (30%);
  the plots don't carry their kit variant.

## What it found

### (a) The real core has no bend to skew

The fjord town's core (C152) is not in this checkout: its branch is unmerged. The only core in the game is chalk's.
On seed 6 (Tonos), its five lanes with four or more houses in rows are straight wherever the houses stand. Each one
turns only in its first or last few metres, where it hooks into a crossing. None of the 20 pairs of neighbours has
fronts turned more than 1° from each other.

So skewing changes nothing there. The share fronted is 82.1% before and 82.1% after, and the widest gaps stay 5 to
8 m. Those gaps are at crossings and lane ends, not wedges at a bend. On Wovak Lane, one 16 m² slot between parallel
neighbours 1 m apart closes, but at 0° of skew.

**The chalk core's corridor problem is not a bending-lane problem.**

### (a) Bent test lanes: the share fronted, gaps and overlaps

Five 7 m by 10 m houses stand on each side of a bend of constant radius. "As Rows lays" means rectangles with
overlapping ones slid out.

| skew a wall | radius | as Rows lays: houses, fronted, widest gap | rectangles every 7 m, overlaps kept | skewed and joined | plan wedge gaps / overlaps: as Rows lays → every 7 m → skewed |
|---|---|---|---|---|---|
| 0° | straight | 10, 100%, 0 m | 10, 100%, 0 m | 10, 100%, 0 m | 0/0 → 0/0 → 0/0 m² |
| 2.5° | 80 m | 9, 90%, 4 m | 10, 100%, 0 m | 10, 100%, 0 m | 35/1 → 27/27 → 0/0 m² |
| 5° | 40 m | 8, 80%, 8 m | 10, 100%, 0 m | 10, 100%, 0 m | 77/0 → 55/53 → 0/0 m² |
| 7.5° | 27 m | 8, 85%, 5 m | 10, 100%, 0 m | 10, 100%, 0 m | 82/0 → 82/79 → 0/0 m² |
| 10° | 20 m | 7, 73%, 10 m | 10, 99%, 1 m | 10, 100%, 0 m | 111/0 → 111/106 → 0/0 m² |
| 15° | 13 m | 6, 50%, 25 m | 10, 87%, 2 m | 10, 99%, 1 m | 168/0 → 168/157 → 0/0 m² |

The pictured S-bent lane is 87 m long. It bends 50° over 35 m and then 80° back over 28 m, which skews the walls 5°
and 10°:

- As Rows lays it: 15 houses, 76.4% fronted, widest gap 15 m, and 195 m² of wedge gaps in plan.
- Skewed: 20 houses, 100% fronted, no gap, 0 m² of gaps and 0.5 m² of overlap.

**Skewing closes a bending row completely, in plan and along the lane.** `Fronted` itself barely sees the wedges.
They open behind the building line on the outside of a bend. A row of plain rectangles that is allowed to overlap
is also 100% fronted up to 7.5°. Fronted's gain comes from keeping the houses on the inside of the bend that
`Rows` slides out. The plan's gaps and overlaps are what skewing removes. `Gaps` and `Closer` would refill some of
the "as Rows lays" gaps with narrower houses, so the real "before" would be better than these numbers.

![The S-bent lane from 30 m above: rectangles as Rows lays them (left) and skewed and joined, each house's most-turned wall in degrees (right)](lane-from-above.png)

### (b) Does the skew show from the lane?

![Eye height, two places on the S-bent lane: rectangles as Rows lays them (top), skewed (bottom)](lane-eye-height.png)

Seen from the lane, the skewed row (bottom) reads as one unbroken street wall. The rectangles (top) show slots,
pale side walls and a missing house on the inside of the bend. Nothing in the bottom row reads as skewed:

- A skewed house's front wall is unchanged.
- Its turned side walls are shared and hidden. Turned walls cover only 0.1 to 0.2% of the eye-height picture, where
  a taller house's wall stands above a lower neighbour. The most turned wall seen is 5°.

![The most skewed house (4.6° and 10°) alone, squared (left) and skewed (right): from 11 m in front (top) and from the lane 12 m along (bottom)](most-skewed-house.png)

Seen alone, the most skewed house is the same from its front. From along the lane, the only thing that gives it
away is a faint diagonal crease on the roof: a gable-to-the-lane roof over a fanned footprint can't be flat.

The table below shows how far a lone house's side eave line moves in the picture against a square house's, the
"wall-angle difference":

| walls turned | from 11 m in front | from the lane, 12 m along | 25 m along |
|---|---|---|---|
| 2.5° | 3.9° | 0.6° | 0.2° |
| 5° | 8.7° | 1.2° | 0.5° |
| 10° | 23.1° | 2.3° | 0.9° |
| 15° | 46.4° | 3.4° | 1.4° |
| 20° | 76.4° | 4.5° | 1.9° |
| 30° | 116.1° | 6.7° | 2.9° |

The "from the front" column is inflated: seen head-on, the side lines run almost straight away from the eye. In a
joined row those walls are hidden in any case. Seen obliquely from the lane, which is how a player walking it sees
an exposed side wall, a wall turned 10° to 13° stays within 3° in the picture.

![Gables to the lane, skew 0 to 15° (the number is tenths of a degree). Rows: rectangles from eye height; skewed from eye height; rectangles from 30 m; skewed from 30 m](test-lanes-gable.png)

![The same with eaves to the lane (the villages' cottages)](test-lanes-eaves.png)

How large a skew can go before it shows from the lane:

- **Gables to the lane (chalk):** about **5°** a wall. The roof is the limit. Its slopes warp by 0.4, 0.8, 1.2, 1.7
  and 2.6 m at 2.5°, 5°, 7.5°, 10° and 15°, which folds the two triangles of a slope by 4°, 8.5°, 13°, 18° and 29°.
  On the flat-shaded pictures the fold is invisible at 5°, faint at 7.5° and a clear crease from 10°. Warped roof
  slopes cover about 14% of the eye-height test pictures, so the roof is where it would show.
- **Eaves to the lane (villages):** at least **10 to 12°** a wall. The roof stays flat at any skew, because the
  ridge stays parallel to the front and back, with a warp of 0.00 m. The only cue is a turned gable wall standing
  above a lower neighbour, which covers 0.1 to 0.6% of the picture. Even then it is within about 3° in the picture
  up to about 12°.
- **From 30 m above, skew shows from about 10°.** On the inside of a 20 m or tighter bend, 10 m deep houses become
  thin wedges: at 10°, a back wall is 3 m against a 7 m front. A real row would shorten those houses.

### (c) Roofs at the shared wall

On the S-bent lane, the two houses of each of the 18 joined pairs put their eaves on the same line in plan: the
shared wall, from the point where their fronts meet to their backs. The plan's gap and overlap between them is
0 m², against 195 m² of wedge gaps as Rows lays them.

- In 10 of the 18 pairs the eaves and ridges are at one height, and the roofs meet in a clean valley along the
  shared wall.
- The other 8 are a storey apart (1.9 m), more than `JoinEaves`' 0.8 m. That step looks the same with rectangles.
- With eaves to the lane, the shared wall is both houses' gable. Two neighbours of one depth and pitch put their
  ridge ends on the same point, so the ridges meet at the bend's angle with nothing between them.
- With gables to the lane, each house's slopes are warped, as in (b).
- With skew, `Abuts` would need a different test: it looks along the house's own x-axis for a neighbour, and a
  skewed side wall doesn't lie along it.

### What a picture made outside Unity can and can't tell

It can tell the plan's geometry, `Fronted`, which faces a walker at eye height can see, and how lines run in
perspective.

It can't tell how the kit's real parts behave at an angle:

- the coursed flint walls with corner pieces, which are boxes square to the plot;
- the thatch's thickness and overhang, the verge dropped by `Abuts`, chimneys;
- how Unity's lighting and the thatch's texture show or hide a warped slope (a soft thatch may hide 10° where this
  flat-shaded crease shows).

It also can't tell anything about a real bending core: the fjord town isn't here.

## The verdict: **take it**

Take it for rows along a bending lane. Skewed four-cornered footprints close a bend's row completely: 0 m² of gaps
or overlaps, and every metre fronted. The skew doesn't show from the lane up to about 5° a wall for houses with
their gables to the lane, and up to 10 to 12° for houses with their eaves to the lane.

It changes nothing in the chalk core as it is: its lanes are straight where its rows stand. The fjord town's core
(C152) is the place where it would matter, if its lanes bend.

### The real task

1. Give the kit a row house on four corners, a plot's footprint as four points. Its walls (`KitParts.Wall`) run
   along any edge, with the corners mitred. With eaves to the lane, its roof is the plain gabled roof over a
   trapezoid. With gables to the lane, either keep the skew to 5° or less, or build a warped thatch mesh.
2. Have `TownCore.Rows` (or the fjord town's rows) lay houses along a bend every pitch without sliding out
   overlapping ones. It then joins neighbours with a shared wall on the line splitting the bend, as
   `RowTrial.Joined` does, keeps each wall's skew within the limit, and shortens a house where its back would
   pinch.
3. Teach `Fronted`, `Overlaps` and `Abuts` about four-cornered footprints.
4. Take it only after the fjord town's core is merged, and only if its lanes bend.

### What a Unity builder would still have to do

Build one bending row of chalk houses (gables to the lane) and one of cottages (eaves to the lane) in the scene
builder, at 0°, 5°, 10° and 15°, and walk it. Check:

- whether the warped thatch, or a ridge kept at 5° or less, reads as one roof;
- whether the coursed walls' corners hold at an angle;
- whether the verge and eave joins between skewed neighbours are clean.

## Re-running it

```sh
dotnet run --project core/Experiments/E1121 -- 6 chalk docs/research/experiments/1121-skewed-footprints
```

The arguments are the world's seed, the city and the folder for the pictures. It prints every table above, in about
25 s.
