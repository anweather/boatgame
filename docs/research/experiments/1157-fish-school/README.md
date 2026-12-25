# 1157: fish that school by their neighbours

## The question

Would a school whose fish steer by their true nearest neighbours (keep apart, match their heading,
steer toward them) and pull together when hunters strike read as a real school and a bait ball,
where now each fish circles the school's set middle, keeps apart from five fixed partners, and
scatters round a hunter? (Issue #1157, from ABZU's art talk.)

## What was built

`core/Experiments/E1157/`, a console program outside Unity (`dotnet run -c Release --project
core/Experiments/E1157 -- <folder>`). It writes `numbers.txt` and the pictures as PNG and the strike
film's frames. The kept pictures were turned to JPEG and an MP4 with ffmpeg.

- **One bait school and one pack, from the game's own sums.** A `Shoal` of 90 baitfish
  (`FishKind.Bait`, seed 1157, home 4 m down, range 30 m) and a pack of 4 jacks
  (`FishKind.Jack`, home 25 m off, striking every 60 s for 20 s). Each school's middle comes
  from `Shoal.Middle`, the pack's from `Shoal.PackMiddle` and `Shoal.Striking`. That makes four
  minutes at 60 steps a second, with no chance anywhere: same numbers every run.
- **Today's rules** (`OursTrial.cs`): `Fish.Swim`, `Fish.Flee` and `Fish.Hunt` copied with no
  swimmer. The fish placed the same way.
- **The trial rules** (`NeighbourTrial.cs`):
  - Each frame the school's fish are counting-sorted into a grid of cells two `apart` wide (sorted
    in space, as ABZU does). Each fish finds its 6 true nearest from the cells round it.
  - It keeps apart from them, matches their mean heading, and steers toward their mean place.
  - It keeps its cruising pace. A weak pull draws it toward `Shoal.Middle` once it is more than
    half the school's width away, so the school stays where `Shoal` says.
  - The same top and bottom and speed limits as today. The surface is a wall: no fish leaves the
    water.
  - Under a strike: a hunter within 12 m of the school's own middle raises an alarm. The alarm rises
    in 0.5 s and falls in 4 s. Fish within 5.5 m of a hunter flee it as today.
  - With the alarm the rest close in: `toward` is raised, `apart` lowered, and a pull to the
    school's own middle is added. They also rise toward the surface.
- **The rounds** (all in `Program.Rounds`):

  | round | what it adds |
  |---|---|
  | 1 | the neighbours alone, closing in on alarm, no rise |
  | 2 | + rising to 0.7 m under the surface on alarm |
  | 3 | + fear passed on: a fish takes 0.8 of its most frightened neighbour's fright and speeds up |
  | 4 | + alignment cut to a fifth on alarm, a pull to the school's own middle |
  | 5 | + no alignment on alarm, pace doubled, a stronger pull, rising to 1.5 m under |
  | 6 | round 5 against a pack that circles the school 1.2 m below it once near, instead of driving through (`HerdTrial.cs`); today's rules against the same pack too |
  | 7 | round 5 finding a third of the fish's neighbours each frame (for the cost) |

## What was measured

Means over the run: **cruising** is every frame after 20 s more than 12 s from a strike.
**Striking** is the pack's 20 s strikes after 20 s. **Jack < 5 m** is the frames where a jack is
within 5 m of the school's middle.

- **polar:** how aligned the school is (1: all one way).
- **mill:** how much it circles its own middle (1: a ring).
- **spread:** the RMS distance from its middle.
- **gap:** the mean distance to the nearest fish.
- **near top:** the share within 1 m of the top limit.
- **groups:** clusters of 5 or more fish linked within 1.2 m.

| run | cruising polar / mill / spread | struck (jack < 5 m) polar / mill / spread | struck depth, near top | struck groups |
|---|---|---|---|---|
| today | 0.52 / **0.90** / 2.11 m | 0.80 / 0.37 / **2.82 m** | 4.37 m, 1% | 1.7 |
| round 1 | **0.98** / 0.09 / 0.64 m | 0.99 / 0.04 / 0.56 m | 4.71 m, 4% | 1.1 |
| round 2 | 0.98 / 0.10 / 0.64 m | 0.97 / 0.02 / 0.48 m | 0.89 m, 74% | 1.0 |
| round 3 | 0.98 / 0.10 / 0.64 m | 0.99 / 0.03 / 0.45 m | 0.88 m, 75% | 1.0 |
| round 4 | 0.98 / 0.10 / 0.65 m | 0.98 / 0.03 / 0.36 m | 0.90 m, 73% | 1.0 |
| round 5 | 0.98 / 0.09 / 0.63 m | 0.97 / 0.02 / **0.31 m** | 1.16 m, 63% | 1.0 |
| today, herded | 0.76 / 0.56 / 1.23 m | 0.91 / 0.18 / 2.28 m | 3.13 m, 43% | 1.4 |
| round 6 (5, herded) | 0.97 / 0.10 / 0.63 m | **0.67** / 0.08 / 0.40 m | **0.49 m, 91%** | 1.0 |

Today each fish's five fixed partners (`(i + 7k) % n`) are among its six true nearest only **4 to 7%**
of the time. Its keeping apart is nearly blind.

The whole of `numbers.txt` has the striking column as well.

### Pictures

Each panel is 18 m across, centred on the school, and the bar is 1 m. Fish are white strokes with
2 s of faint trail. Jacks are red, and the yellow cross is `Shoal.Middle`. From left: top view
cruising (40 s), side view cruising, top view struck (57.5 s, the jacks nearest the school's set
middle), side view struck. Rows: today; round 5; today against the herding pack; round 6.

![today, round 5, today herded, round 6: cruising and struck, top and side](cruise-and-struck.jpg)

The same columns for every round (today, 1, 2, 3, 4, 5, 7):

![every round](rounds.jpg)

Over the four minutes, from top: polar (0 to 1), mill (0 to 1), spread (0 to 6 m), depth (the
surface at the bottom of the row, 8 m at its top). The strikes are shaded. Orange is today, grey round
5 (mostly hidden under green), blue today against the herding pack, green round 6.

![the numbers over time](over-time.jpg)

`strike-film.mp4`: 30 s from 6 s before the second strike. The rows are the same four as the first
picture, top and side views, and the background reddens while the pack strikes.

## What it shows

- **Cruising, plainly better.** Today every school is a hollow ring 2 m across, each fish going
  round the same set middle (mill 0.90). That is a pattern no real school makes, and every school
  in the game makes the same one. By its neighbours the school is one compact body (spread 0.64 m,
  one group). It streams along one way (polar 0.98) and swings round as one when `Shoal.Middle`
  turns away from it. Started as today's disc, already circling, the trial's school
  does mill for its first 40 s (mill 0.9 falling to 0.3, the chart's green), but it unwinds and,
  once a strike has passed, it only streams. The spiralling the talk speaks of did not emerge with 90 fish and no circling
  term; what emerged is a travelling school. Polar 0.98 is at the stiff end for a real school; a
  weaker `align` would loosen it.
- **Struck, today's school blows apart.** Today each fish flees each jack alone. The school is torn
  into strands several metres across (spread peaks near 5 m in the third row of the chart) and stays at its depth (1%
  near the top). Nothing is there for the birds or for "boiling" to show.
- **Struck, the trial's school tightens and rises, and stays whole.** Spread falls by half (0.64 to
  0.31 m), the gaps close (0.27 to 0.10 m), and from round 2 it is driven up: 63 to 75% of the fish
  within a metre of the surface while a jack is near, against 1% today. This gives `FishSigns`'
  boiling water a body under it.
- **Fear passed between neighbours (round 3) changed nothing measurable.** A 90-fish school is
  0.6 m across and every fish is inside the 5.5 m a jack frightens, so all flee at once anyway.
- **No ball:** the trial school does not ball the way a real bait ball does.
  - With today's pack, which drives straight through and out, the tight school simply flees as one
    (polar 0.97 to 0.99, mill 0.02). That is a dense dart away and up, not a sphere.
  - With a pack that circles below it (round 6), the alignment breaks (polar 0.67). The school is
    pressed into a knot at the surface (91% near the top, 0.49 m deep), turning this way and that,
    but not milling round (mill 0.08).
  - Two things stand in the way. First, the pack: a ball is something hunters hold, and today's
    `Shoal.PackMiddle` makes a pass, not a hold. Second, the count: 90 baitfish balled are a knot
    0.3 to 0.4 m across, not the many-metre spinning ball of a real one, which holds thousands. A
    ball that reads from a boat needs more fish, or larger-drawn ones, than `FishKind.Bait.count`.
- **Cost:**
  - A school of 90 a frame, measured as the process's own processor time, best of 7 runs of 4000
    frames on this cloud machine (.NET 8, not the PC, not in Unity): the neighbour search alone (sort
    and 90 look-ups) 0.020 ms; the trial's whole step 0.033 ms; today's 0.003 ms.
  - The most prey `Fish` gives bodies at once round the two islands near home is 3 schools, 216
    fish. There the search is 0.048 ms and the whole step 0.078 ms. Both are under the issue's
    0.1 ms, but the step is about ten times today's, and it is close to the limit.
  - Finding only a third of the neighbours each frame (round 7) looked the same and did not save
    time: the sort and the steering, not the look-ups, are most of it.
- **Our principles hold:** no chance anywhere (the run is the same to the digit each time), plain
  C#, a fish's rules still from its school's `Shoal`.

## The verdict

**Take it**, for the school as it cruises and as it is struck. It does not give a bait ball; that is
a second question.

The real task:

- Move the trial's rules (round 5's numbers) into a plain class in the core, say `Schooling` beside
  `Shoal` (T12). Give it its own grid and the surface as a wall, with tests: one school, one group,
  polar over 0.9 cruising; spread halved and over half within 1 m of the top while a jack is within
  5 m; the same numbers each run.
- `Fish.Swim` then only calls it, in place of today's circling and fixed partners. `Fish.Hunt`
  stays as it is.
- Check in Unity that the tight, streaming school reads from a boat and from the water. At 0.6 m
  across it is smaller than today's 2 m ring, so it may need to be drawn larger or kept looser.
  Measure the frame on the PC's build.

A bait ball would be its own idea: a pack that holds a school rather than passing through
(`Shoal.PackMiddle`), and a bait school with many more fish. It would come after this, and would
need Unity to tell whether it reads.

No real bait ball picture is beside these: Wikimedia's servers were out of this session's reach.
Compare with any sardine-run film. A real ball is metres across and milling, and that is the
honest gap.

## As built (#1603)

`Schooling` and `SchoolGrid` in `Scripts/Life/`, with round 5's numbers. From the trial's own start it gives the trial's
school (`core/Tests.Life/SchoolingTests.cs`); its cost beside the trial's:
`dotnet run -c Release --project core/Experiments/E1157 -- cost`. A weaker `align` does not loosen the school, as guessed
above: at 0 it is still 0.98 aligned or more, since every fish follows the same pull at the same pace.
