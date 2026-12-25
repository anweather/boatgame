# #1328: a storm swell whose sets tell how far off the storm is

**The question:** would a storm swell whose sets tell its distance let a crew judge from the swell alone how far off a
storm is? Each of its two bands (16 s and 12 s) would be a few waves of nearby periods instead of one, their spread
narrowing with distance as the periods sort themselves out on the way, the energy of each band unchanged. Today each
band is one wave, so the swell beats into a set every 48 s, the same 5 km from the storm and 50 km; and in the first
part of its arrival, when only the 16 s band has come, every crest is alike.

**Verdict: don't.** The bar was set lengths and lulls that change plainly with distance, about twice as long far off
as near. With both bands in, which is most of a storm swell's life at a place, they hardly change: 2.2 waves a set and
36 s lulls 5 km from the storm, 2.3 waves and 42 s 50 km off. Today's 48 s beat between the two bands is as strong as
the new sets and still sets the rhythm wave by wave. The bar is met only while the 16 s band is on its own: 2.0 waves a
set near, 7.7 far (lulls 40 s and 152 s), where today has no sets at all. But that spell lasts only 15 to 30 minutes at
a place, and the storm is always 25 to 45 km off during it, so it can never say "near".

A slower rhythm does show under the beat: groups of big beats last 41 s near and 86 s far, and the far height trace
plainly comes in long surges (picture below). It is a second-order reading, "a big beat, then another, for a minute and
a half, then a quiet minute and a half", and it was noisy when the storm was moving and its swell growing (below). A
reading the game already gives is better: the 12 s band comes in after the 16 s band, by about 15 minutes when the
storm is 15 km past the place and about 30 minutes when it is 40 km past. That gap already doubles with distance.

## What was built

`core/Experiments/E1328/` (its own console project, only reading `World.csproj`; nothing in the game changed):

- `StormSwellTrial.cs` is the trial's `StormSwell.Wave`. Each band is three waves instead of one, at the band's period
  pushed down and up by a spread, with a middle one between them that the seed moves a little so the sets are not all
  alike. The spread is 0.25 x F / (F + D), where D is the band's distance from where the storm raised it (the game's
  `BandAt.distance`) and F is the sea the storm raises its waves on, two cloud widths (10.4 km). It works out to:

  | distance | spread | 16 s band | 12 s band |
  |---|---|---|---|
  | 5 km | 0.17 | 13.7 to 19.3 s | 10.3 to 14.4 s |
  | 15 km | 0.10 | 14.5 to 17.8 s | 10.9 to 13.4 s |
  | 30 km | 0.06 | 15.0 to 17.1 s | 11.3 to 12.8 s |
  | 50 km | 0.04 | 15.3 to 16.7 s | 11.5 to 12.5 s |

  The energy is shared 0.3, 0.4 and 0.3, so each band's height is today's. The middle wave keeps today's phase; the
  other phases come from `Seeded.Short` of the storm's key. Each band's height, way and source are still worked out by
  the game's own `StormSwell.Band`.
- `Program.cs` takes the four biggest storms that seed 1 raises round a place 80 km east of home (two moving at
  4 m/s, two standing). It puts a point 5, 15, 30 and 50 km beside each storm's track at its time overhead and adds up
  the bands' waves there (the plain sum of sines that the Gerstner waves come to at the point, without the slight
  sideways sway of the points), today's one wave a band against the trial's three. It counts the waves as
  `tools/sealook` counts them (copied: `Measure.Count` and `Measure.Runs`). Waves under a tenth of the significant
  height are ripples. A set is a run of waves over the mean height, a lull a run under it. `sealook stats` itself
  measures only the wind sea, not the storm swell, so it could not be run on this.
- Run it with `dotnet run -c Release --project core/Experiments/E1328` (17 s). Every number is in
  [numbers.txt](numbers.txt).

## What was measured

Heights held at their value at the storm's time overhead, 60 minutes at the point, mean of the four storms:

| distance | 16 s band alone, today | 16 s band alone, trial | both bands, today | both bands, trial |
|---|---|---|---|---|
| 5 km | no sets, every wave alike | 2.0 waves a set, lulls 2.4 waves (40 s) | 2.0 waves, lulls 1.0 (21 s) | 2.2 waves, lulls 2.6 (36 s) |
| 15 km | no sets | 3.2 waves, lulls 3.8 (62 s) | 1.8 waves, lulls 1.3 (24 s) | 2.2 waves, lulls 2.7 (39 s) |
| 30 km | no sets | 5.3 waves, lulls 6.0 (99 s) | 1.8 waves, lulls 1.3 (24 s) | 2.3 waves, lulls 2.6 (37 s) |
| 50 km | no sets | 7.7 waves, lulls 9.3 (152 s) | 2.0 waves, lulls 1.0 (21 s) | 2.3 waves, lulls 2.9 (42 s) |
| far over near | | 3.9 x (lulls 3.8 x) | 1 x | 1.05 x (lulls 1.2 x) |

- **The slower rhythm under the beat.** Averaging the height over one 48 s beat takes the two bands' beat out. What is
  left is today's flat line, and in the trial spells of bigger and smaller beats: high 41 s and quiet 39 s at 5 km,
  42 s and 41 s at 15 km, 56 s and 54 s at 30 km, 86 s and 88 s at 50 km (2.1 x).
- **With the storm moving.** Heights and ways were worked out again every second, over 30 minutes round the storm's
  time overhead. Set lengths came out the same as with the heights held: today 2.0 waves at every distance, the trial
  2.2, 2.2, 2.3 and 2.5. The slower rhythm went 34, 46, 58 and 105 s.
- **A place ahead of a moving storm, through its whole swell.** The storm passed 15 km or 40 km from where it stands
  overhead, measured in 30-minute windows. The 16 s band was on its own for 15 minutes at the nearer place (storm 26
  to 28 km off) and about 30 minutes at the farther place (storm 39 to 46 km off). The trial's sets stayed at 1.6 to
  2.9 waves all through, whether the storm was 45 km off or 4 km. The slower rhythm went from about 40 to 70 s with
  the storm 35 to 45 km off to about 20 to 35 s with it 10 to 20 km off. That is the right way round, but the swell
  growing inside each window makes it noisy.
- **Energy unchanged.** The significant height of each band alone, trial over today, was 0.996 to 1.002 at every
  distance (for example, the 16 s band at 50 km: 0.208 m today, 0.207 m trial).
- **What if the 12 s band were weaker** (0.4 of its height; not part of the trial, which keeps the energy): the
  trial's sets went from 2.2 waves near to 3.3 far (1.5 x). That is still short of the bar, so even this change would
  not save it.

### Before and after

The height at a point for 20 minutes, with only the 16 s band in (blue today, orange trial, 5 km above and 50 km
below). Today's every crest is alike; the trial is ragged near and comes in long sets far off:

![the 16 s band alone at a point](series-first-hour.png)

The same with both bands. Today's 48 s beat is the same near and far. The trial is ragged near; far off, long surges
show under the beat, but the beat still splits them wave by wave:

![both bands at a point](series-both-bands.png)

The swell from above, a 6 km square at a moment, near and far, today and trial, each shaded by its own height. From
above the difference is faint: only far off, in the trial, are there broad bands of bigger and smaller crests,
a few km across:

![the swell from above](field-near-far.png)

## Why not

- The thing the bar counts, waves a set and lulls, is set by the two bands beating against each other, and the bands
  are equally high. Spreading the periods inside a band adds a slower swell on top but does not change the beat that
  a crew counts wave by wave.
- The one time the sets do read plainly, the 16 s band alone, lasts 15 to 30 minutes and always comes with the storm
  far off. The same arrival makes today's swell go from crests all alike to the 48 s beat, and the time between the
  two bands' arrivals already grows with distance.
- It would cost the sea: three waves for each band means 18 storm-swell waves instead of 6, out of the 64 the sea
  draws, taken from the wind sea's.

## If it is tried again

Ask about the reading the game already has. Can a crew tell how far off a storm is from how long after the long swell
the shorter one came? A crew could time it from the first long crests to the first beat: about 15 minutes when the storm
passes 15 km off, about 30 minutes at 40 km. That needs a play, not new sums.

## Asked again, 2026-12-23

A second brief asked this question after it was answered. The program was run again on develop (570c5117): `numbers.txt` came
out the same, line for line, so the answer stands: don't.
