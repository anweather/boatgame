# B07. The storm looks like a storm

**Size:** M · **Milestone:** M1 · **Needs:** nothing

## Goal

The third place of the demo (F8) is frightening to look at, not only to
measure (the user, 2026-11-15: "a huge storm... giant swells and just a big
scary storm, lightning, big swells that are bringing the boat like 50 feet
into the air... like the perfect storm movie where there's really huge waves
and we're on a tiny little raft").

## Now

- `Castaway.SkipToStorm` puts the raft at `StormAt` (2600, -2600), forces
  the sky (`Sky.force = StormSky`: full storm, overcast, rain) and takes the
  sea by hand: wind level 5.4, gusts 1, a 6 m swell 260 m long.
- Measured: significant height 12.9 m; the raft carried from 8 m under the
  mean level to 7 m over it; tilted as far as 26 degrees.
- Seen, in six stills: huge grey waves, rain streaks, a tiny raft; **the sky
  a flat dark grey; no lightning in any frame; nothing in the air but rain;
  the light the same everywhere.**
- What exists to use: `Sea/Lightning.cs` (bolts and thunder from the storms;
  with the sky forced it makes one storm over the view), `Sea/Spray.cs`
  (spray off crests and bows, rain), `Sea/SeaFoam.cs`, the sea's far foam
  and streaks, `Sea/WindLines.cs`, the clouds (`Sky`, `CloudPass.shader`).

## Build, in the order of what the pictures show is most lacking

1. **Look first.** Skip to the storm in the Editor (its skip point) and take a fixed set of
   pictures (own view from the deck at a crest and in a trough, from
   alongside low, from 30 m up, looking up at the sky; day at hour 15 and
   dusk at 18.5) and film ten seconds (`tools/film.mjs`). Keep them as the
   "before". Decide from them; the list below is what is expected.
2. **Lightning that is seen.** Find why no still caught a flash (how often
   a forced storm flashes, how long, how bright; whether the flash lights the
   clouds from inside, the sea and the raft). A storm overhead should flash
   every five to fifteen seconds, light the whole sky for a moment, and now
   and then strike the sea within a kilometre with a bolt you see. All by
   the seed and the clock (D2).
3. **A sky with shape.** Under the forced storm the cloud base should be
   dark and low with lighter rents, darker toward the storm's heart, not one
   grey. See what `StormSky`'s numbers give and whether something between
   (`overcast` 0.85, `stratus` lower) gives the clouds form again.
4. **Wind you can see:** spray torn off every crest downwind (a gale's
   spindrift), streaks of foam down the wind on the wave faces, rain driven
   nearly flat. `Spray` and the sea's streaks have these at lower wind levels;
   see that they scale to 5.4.
5. **Water over the raft:** when a crest breaks over the deck (the deck
   under the sampled sea), a burst of spray across the view and a wash over
   the logs.
6. **Dark, with contrast:** the storm's light is lower and colder than fair
   weather's, the faces of the waves toward the light paler than their backs.
   If the view adapts the dark away (the exposure in `Atmosphere`), hold it
   down under a storm.
7. **In the trough you cannot see out:** check from the deck in a trough
   that the next crest stands over the mast. If the swell is too long to
   read as a wall (260 m), try 180 m with the same height and compare.

## Done when

- The same pictures as "after", side by side with "before", in
  `docs/backlog/pictures/B07/` (one contact sheet each), and a ten-second
  film's frames at one a second.
- In sixty seconds of the storm, lightning lit the view at least four times
  (counted by `Lightning.Brightness` over a threshold, by script), and at
  least one bolt struck within a kilometre.
- The scripted run's two storm lines: the raft's ride is what it was within noise
  (this task changes the look, not the sea); the slowest frame is not over
  33 ms.
- `tools/bench.mjs ... -bench-views hurricane,storm-near`: not more than 10%
  slower than before.
- The agent says plainly in the log whether, in its judgement, the after
  pictures are frightening, and what still is not. The user judges.

## Not in this task

- The sea's size or the raft's ride (`Castaway.Storm`'s numbers) beyond
  step 7's wavelength.
- Sound: thunder exists; the rest is B05.
- The storm arriving by itself in the world's weather (it does, elsewhere:
  D11). This is the forced one.

## Found since (B50, 2026-11-17)

- Storms now stand where they form (sites 8 km apart) and have a size from light to great; a great storm's
  towers stand taller. The stormy seas' towers, seen from the dock 21 to 29 km off, are drawn as
  flat-sided walls (`docs/backlog/pictures/B50/stormy-seas-from-the-village.jpg`): include them.
- The village's own storm site is 0.2 km from the dock, so its storms build straight overhead.
