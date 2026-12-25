# #1316: springs where the rock says water comes out

**Verdict: take it for the made islands' spring (small); don't for the forest island's.**

- **Made islands:** the spring at the head of a drainage line from the flood the river already runs is never on a crest
  but on one island in ten (a mesa's rim). Today's site is on a crest on five in ten. The flood's spring drains 3 to 40
  times the ground and lies in a hollow.
- **The forest island:** its stream's spring moved to where the valley floor cuts the top of a tight bed under a porous
  one breaks the stream.
  - Taking the highest such contact with real ground draining to it (5,000 m2), the spring lands at the waterfall's own
    recess, below the falls' lip, on 12 of 20 seeds: the falls would run dry. On the other 8 it lands 59 to 82 m
    further down the valley, losing the stream's upper half.
  - Snapping today's spring to the nearest contact above the falls moves it only 0.5 to 25 m up or down.
  - The sea cliff's wet seeps stand at 5 to 58 m, never as high as a spring near the summit, so the two can't be seen
    to line up.

## The question

Should an island's springs rise where its rock says water comes out: where the ground cuts down to the top of a tight
bed lying under a porous one (the same line as the cliffs' wet seeps), or at the foot of a slope where a hollow gathers
the ground's water? Today:
- The forest island's stream rises at a fixed share of its valley (`TallLand`: `SpringShare` 0.78 of the way to the
  peak, `SpringBelow` 12 m under the ground there).
- A made island's "a fresh spring" site (`Sites.cs`) goes to any inland cell, scored only by how far it is from the
  shore (`SitePlanner`, `SiteNeed.Inland`).

## What was built

`core/Experiments/E1316/Program.cs` reads the core (with #1116's `Relief.cs`, #1118's `Flood.cs`, #1300's `Land2.cs`).

**The forest island, seeds 1 to 20:**
- `IslandPlan.MakeForest`, its cliffs (`ForestCliffs.Of`) and their beds (`CliffBeds`, one set across the island,
  dipping).
- The **contacts**: the top of every bed as tight as tuff or bole (permeability 0.1 or less) with a bed at least as
  porous as colonnade over it (0.35 or more). This is the rule `CliffFace.Weather` wets the sea cliff by.
- The **valley floor**: the ground along the line from the stream's mouth to the peak, every 2 m. Each contact level
  (with the dip at that place) it crosses going up is a place a spring could rise. Each crossing's catchment is the
  island's own rain flow (`IslandFlow.AreaNear`).
- **The rock's spring:** the highest crossing with at least 5,000 m2 draining to it.
- **The nearest contact** above the falls' top to today's spring.
- **The cliff's seep bands:** the contacts at the sea cliff's wettest seep, between the waves and the cliff's top.

**Ten made islands with a "spring" site** (`SitePlanner.Plan`):
- The flood of `Gorge.River`'s kind on the natural ground (8 m cells).
- **The flood's spring:** the highest channel head (a cell with 1% of the island's land or more draining to it, none of
  whose upstream cells has as much) 25 m or more from the shore.
- For both springs: the catchment, and the ground's curvature 16 m round (the mean of 8 points round it less its own
  height; under 0 is a crest).

Run: `dotnet run --project core/Experiments/E1316 -c Release -- <folder>`. The output is in `run.txt`.

## What was measured

### The forest island

Every row is in `run.txt`. In short:

| | seeds |
|---|---|
| today's spring: 114.6 to 127.7 m up, near the peak (150 m) | all 20 |
| contacts the valley floor crosses | 3 to 7 a seed; one is always at 15 m, the tuff under the scoria the falls' recess is cut in (`CliffBeds` pins it there) |
| the rock's spring (highest crossing with 5,000 m2 draining to it) at the falls' recess, 15 m, under the lip (30.4 m) | 12 of 20 |
| the rock's spring at 33 to 48 m, above the falls | 8 of 20, 59 to 82 m down the valley from today's |
| the nearest contact above the falls to today's spring | 0.5 to 25 m from it (median 7 m), 0 to 24 m along the valley; 84 to 1,373 m2 draining to it |
| the cliff's seep bands at its wettest seep | 5 to 58 m, one to three a seed |
| the spring's bed at the cliff is one of the cliff's bands | 19 of 20 (one set of beds, so it lines up by construction where both are seen) |

The beds are one set across the island (#1149 holds), so a spring on a contact and the seep band on the cliff are the
same bed by construction. But the cliff is about 55 m high and a spring near the summit is 100 m higher. The match is
true and can't be seen, unless the spring is brought down to the cliff's beds, which takes away the stream and the
falls.

The seeps the player sees are painted by a different rule: `ForestRock.PermeableTopAbove` takes a bed of 0.5 or more
over one under 0.5, while `CliffFace.Weather` wears by 0.35 over 0.1. Worth making one rule whatever is done here.

### The made islands

| island | today's spring: m up, catchment m2, ground round it | the flood's spring: m up, catchment m2, ground round it | apart m |
|---|---|---|---|
| jungle Mesa, peak 151 m | 68.0, 258, +0.15 | 148.5, 6,957, +1.94 | 498 |
| moor Dome, peak 94 m | 27.3, 2,899, +0.48 | 78.8, 8,505, +2.12 | 380 |
| cone Dome, peak 111 m | 80.5, 129, **-6.38** | 88.5, 1,675, +3.98 | 58 |
| thorn Dome, peak 29 m | 19.0, 513, +0.26 | 20.1, 8,720, +0.78 | 422 |
| pines Ridge, peak 96 m | 44.8, 386, **-0.33** | 63.3, 3,540, +0.78 | 361 |
| moor Dome, peak 21 m | 15.8, 327, +0.25 | 15.2, 1,176, +0.00 | 72 |
| dryreef Mesa, peak 24 m | 23.9, 515, +0.20 | 23.7, 4,378, +0.11 | 260 |
| ashgarden Mesa, peak 25 m | 25.0, 129, **-0.14** | 24.6, 5,115, +0.07 | 118 |
| jungle Mesa, peak 150 m | 154.9, 128, **-1.78** | 148.5, 4,038, **-0.46** | 169 |
| pines Ridge, peak 74 m | 38.4, 451, **-0.37** | 38.2, 1,548, +1.75 | 69 |

- **On a crest:** today 5 of 10 (one on the cone's very ridge, 6.4 m above the ground round it); the flood's 1 of 10,
  on a mesa's rim.
- **Catchment:** today 128 to 2,899 m2 (median 356); the flood's 1,176 to 8,720 m2 (median 4,200).
- **Where they go:** on the mesas the flood's spring is on the mesa's top, in the hollows #1119 makes lakes of. A
  hill lake's outlet would be the natural spring there.
- **Cost:** nothing new: the river already runs this flood.

## The pictures

- `forest-valleys.png`: four seeds' valley floors from the mouth to the peak (150 m), the contacts as blue dotted
  lines, today's spring red, the rock's spring blue. In the second the blue spring is at the waterfall's foot.
- `made-springs.png`: eight made islands, the flood's drainage lines (catchment over 1% of the land) blue, today's
  spring red, the flood's spring cyan.

## The real task (made islands only)

- In `SitePlanner`, give `SiteNeed.Inland`'s "spring" (and the "spring" sight's `SightPlace.Hollow`) a score from the
  flood `Gorge.River` already runs: the channel heads (1% of the island's land draining to them), the highest first,
  25 m or more from the shore. Run the flood before the sites, or keep it from the river.
- With #1119 taken, a hill lake's outlet is the spring.
- Tests:
  - a spring is never on ground higher than the mean of the ground 16 m round it;
  - its catchment is over 1% of the land;
  - `IslandSeedsTests` changes only where an island has a spring, so restate those seeds.

Leave the forest island's spring where it is. If its seeps should be learnable, make `ForestRock`'s seep paint and
`CliffFace`'s wear one rule first.
