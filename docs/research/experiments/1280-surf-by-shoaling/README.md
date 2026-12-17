# #1280: surf set by the swell's bending over the shallows

**Verdict: don't, as asked.** The swell traced in over our islands' sea floor does put bigger surf on the points
than in the bays, but much less than the bar: on the shore that faces the swell the points' surf is **1.18 times**
the bays' for a 10 s swell and **1.15** for a 6 s wind sea (medians over 480 island-swells each; today's
rule gives 1.00). Only 18% of island-swells (13% for the wind sea) pass the 1.5 the question set. A stored
factor would also have to hold one value for each swell way and period in every shore cell, since
`ShoreField` is made once and the swell turns with the weather. Where the trace and today's surf disagree most
is not the points but the **deep bays of crescents**. There the shallows across the bay's mouth take the
swell and the inner shore is calm, while today's rule gives that shore full surf because it faces the sea. Six
of the eight crescents pass 1.5. A cheap rule for that case is worth a question of its own (below).

## The question

Issue #1280, after Keith Meldahl's "Wave Refraction" videos: would an island's surf read as real if the swell's
bending over the shallows set how high it breaks (the biggest breakers on the points, small waves in the bays),
where now a stretch of shore's surf height depends only on which way that bit of shore faces the sea?

Today (`unity/Assets/Boat/Scripts/Sea/Surf.cs`) the surf starts from `Height0Here = open * Lee(shore's way,
swell's way) * shelter`. `Lee` runs from 0.35 for shore facing away from the swell to 1 for shore facing into
it, and a point and the back of a bay that face the same way get the same breakers.

## What was built

`core/Experiments/E1280/`, its own console program; it reads the core and changes nothing.

- `core/Experiments/E1280/Mathematics.cs`: just enough of Unity's maths types for the game's own
  `Sea/ShoreField.cs` and `Sea/Surf.cs` to build in the console program (linked, not copied). Today's surf
  height is therefore the game's own: `Surf.Lee` of `SurfBed.WayAt` on the `ShoreField` grid made from the
  island's heights.
- `core/Experiments/E1280/Rays.cs`: the island's ground on a 241 x 241 grid over its reach, as the game raises
  it. Each wave's speed comes from the full dispersion relation at each depth. Rays start 2 m apart at the
  grid's edge and step at most 1 m, each turned by the speed's gradient across it (Snell's law in small steps,
  midpoint steps), until the water is shallower than where the surf breaks (`Surf.BreakDepthPerHeight` x 1.5 m,
  2.54 m). How high the surf stands on a stretch of the breaking line is the square root of the crest width
  that landed there over that stretch's width across the rays (bins of 15 m or more), capped at 2.5 where
  rays cross. A stretch of the shore takes the value of the nearest point on the breaking line.
- `core/Experiments/E1280/Program.cs`: 12 islands from each of worlds 1 to 5 (one of each landform and size a
  world rolls, 60 m and over, no grown land, no reef: a reef's shelter is in the game already and stops the
  rays), swell from 8 ways, periods 10 s and 6 s. Points and bays are read off the outline as in #1207
  (`core/Experiments/E1207/Shore.cs`, linked). Run:
  `dotnet run --project core/Experiments/E1280 -c Release -- <folder> 12` (about 80 s on one thread). The whole
  output is `docs/research/experiments/1280-surf-by-shoaling/run.txt`.

**Check:** on a plain beach sloping 1 in 20, a 6 s sea coming in 30 degrees off the beach's normal turns to 14.7
degrees where it breaks (about 14.9 by hand). Snell's law (the sine of the angle over the speed) holds to 0.02% along
272 rays.

**One bias found and taken out:** binning each ray where it stopped onto the nearest point of the *waterline*
put a bay's rays, stopped on the shallows across its mouth, onto the headlands either side. That gave a
point-to-bay ratio of 1.53. Binned on the breaking line itself it is 1.13 on the same ten islands, and 1.18 on
all 60.

## What was measured

On the shore today's rule calls open to the swell (`Lee` 0.9 or more), the mean height on the points over the
mean in the bays, for each island and swell way with at least 3 shore samples of each:

| | today | traced, 10 s | traced, 6 s |
|---|---|---|---|
| points / bays, median | 1.00 | **1.18** | **1.15** |
| quartiles | 1.00 to 1.00 | 1.03 to 1.38 | 1.03 to 1.30 |
| island-swells over 1.5 | 0% | 18% | 13% |
| points, bays (median heights, open sea = 1) | 1, 1 | 0.90, 0.74 | 0.89, 0.77 |
| whole shore, every swell way | 1.01 | 1.21 | 1.19 |

- **How fast the height grows with how far a point stands out:** the median slope is 0.34 per unit of stand for
  10 s. A clear point stands out about 0.1 to 0.2 of its chord, so it gets 3 to 7% more surf than a straight
  shore.
- **Where they disagree most** on each island-swell: where the traced height is most *over* today's, the place
  is on a point 63% of the time and in a bay 16%. Where it is most *under*, the place is in a bay 48% of the time.
  The worst misses are the inner shores of crescents and small, shallow bays: the trace gives 0, today gives 1.
- **The shoaling factor** (the wave growing as the water shoals) is 1.28 for 10 s and 1.04 for 6 s where the
  surf breaks. It is the same all round the shore, since every ray stops at the same depth, so it moves no surf
  from bay to point.
- **By island** (10 s, the mean over swell ways): most domes, ridges, shelves, spires, mesas and rolling islands
  read 1.05 to 1.45. The crescents read 1.16, 1.26, 1.64, 1.70, 1.82, 2.55, 8.18 and 12.43. Those last two have
  a bay the swell never reaches, which only the ratio makes so large.
- **The lee:** the rays leave the far side of an island with no surf (0), where today gives 0.35. Real waves
  spread round into a shadow (diffraction), which rays do not do, so today's floor there is the better of the two.
- **Cost:** 72 ms on average to trace one swell way and period on one island on one thread, 0.7 s at most (the
  huge islands). That is 1.2 s an island for the 16 tried here.

**Not read well:** on twins only the bigger lobe's shore is read (as in #1207), so their ratios (0.89 to 6.37)
are left out of what is said above. They are in the medians, which they hardly move.

## Why so small

Our sea floor deepens by distance from the shore to the recipe's depth (about 30 m) within 70 m or so. The depth
lines follow the outline, rounded off, but they bulge only as much as the points do. Our points are gentle:
#1207 calls a place a point once it stands out of its chord by 0.06 of that chord. Where the shelf reaches 2.5 m deep is often far enough out that the
breaking line has already smoothed the point away. Meldahl's headlands (Rincon, the ridge under the sea) stand
out a long way over a wide, gently sloping shelf, which is what lets a 10 s swell bend 90 degrees. The bending the question asks for is there in the trace: the rays wrap the islands in the
pictures. It is too weak on our islands to change the surf a crew would see, except where the shore folds back
on itself (crescents) or the floor has a ridge running out (the light spokes in the pictures, where the rays
gather).

## The pictures

North up, the swell travelling east (the white arrow, from the west). Each row is an island, with three
columns: today's surf height round the shore, the traced height for a 10 s swell with its rays (every fifth),
and the same for a 6 s wind sea. On the shore dark blue is no surf, yellow the open sea's height and red 2.5
times it. `pictures.txt` names each island.

- `docs/research/experiments/1280-surf-by-shoaling/plan-1.png`: the roundest dome, a small crescent and twins
  (only the west lobe read).
- `docs/research/experiments/1280-surf-by-shoaling/plan-2.png`: the three islands with the most marked points
  and bays: two crescents and a large shelf. The crescent at the top shows the case that matters: its bay opens
  to the swell, today's rule gives it full surf, the rays bend away over the shallows at its mouth and its inner
  shore stays calm. The shelf's north-west points go red, the rest of its west shore stays near the open sea's
  height.

The aerial photos the question names (Rincon, Mavericks, a Hawaiian point) were not compared here. They need
someone to look at them beside the pictures, and on these numbers that is not worth doing for the points.

## What waits

- **Nothing for Unity** from this question as asked. No switch was built: the verdict changes nothing in the game.
- **A follow-up idea, for the curator to groom:** quiet water at the back of a deep bay. A bay that stands far
  into the land (a crescent's, or #1207's bays now that the beaches go there) could take the surf down by how
  deep it is, worked out once per shore cell from the outline (#1207's stand, read from `ShoreField`'s grid). This
  needs no swell way and no tracing. That is why a crew lands in a bay, and in these numbers it is the
  difference that is real on our islands. The issue's own follow-up, a ridge under the sea raising a lone peak
  of surf, is the other case where the trace is strong (the spokes). It would need ridges laid on purpose and the
  trace kept per swell way, so it is not cheap.

## Files

Only the experiment's own folders: `core/Experiments/E1280/` (`E1280.csproj`, `Mathematics.cs`, `Rays.cs`,
`Program.cs`; it links `core/Islands/Png.cs`, `core/Experiments/E1207/Shore.cs` and the game's
`Sea/ShoreField.cs`, `Sea/Surf.cs` and `Sea/SurfPeriods.cs`) and this folder. No Unity file changed; nothing for a
Unity builder to compile.
