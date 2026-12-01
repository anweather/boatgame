# The rogue wave (X23, #862)

The user, 2026-11-30: "a charm for a big wave or a tsunami that just creates a really big wave like a rogue wave ...
that'll be a cool one to figure out how to make those two things work together." Read here: **the two things are the
rogue wave and the meteor's ring wave**, both of which push the sea's waves. They are made one thing: a **wave group
on a ring**. The meteor's group runs out from where the rock lands; the rogue's runs *in* to where you aim, stands up
there, and runs out past it. A real rogue wave is mostly that: waves from a spread of ways meeting at one place and
time (focusing). D12 step 3 planned a rogue wave as a wave group where seas cross; this is the same group, raised by
a hand.

## What the player sees and feels

- **The cast:** hold the wave charm, look at the sea; a blue ring 24 m across marks **the focus**, where the wave
  will peak (up to 300 m off: the reach). Close the other hand.
- **It rises far side:** a line stands up over 6 s (`riseSeconds`) on an arc 174 m beyond the focus, on the
  side away from the caster, about 200 m long, about 3.4 m from trough to crest, foam along its top. It is one wall: the group is one wave length, 50 m, deep, so a
  crest grows through it and dies ahead of it as it runs, and only the one in step at the focus stands its full height.
- **A wall, not a swell** (the user, 2026-11-30, shown the first stills: "steeper wall"): each crest falls to the
  trough ahead of it over a tenth of its length (`frontShare`), 5 m, and rises again over the other 45 m, so its face
  stands like a cliff of water (70 degrees at its steepest at the peak) and its back is a long low slope.
- **It runs in:** its crests are 50 m apart (a period of 5.7 s, crests running at 8.8 m/s); the group, where the
  water stands high, comes on at half that, **4.4 m/s (8.6 knots)**. The arc narrows as it comes, and the narrower
  it is the higher it stands (its energy on a shorter crest).
- **The peak:** 39 s after the cast it reaches the focus: **9 m from trough to crest** (built: its crest 4.58 m over
  the sea's level, the trough ahead of it 4.19 m under, every crest of the group in step there), twice a gale's sea.
  Its crests bend round the focus within 4 m of it (`bendRadius`), so the face stays a wall as it passes there (7 m
  across at the focus itself, 71 degrees). **It is a wall across the sea** (the user, 2026-11-30: "much wider, ~120 m"):
  its crests run straight across a waist 163 m wide at the focus (`waistWidth`), so it stands its full 9 m over about
  120 m of it, tapering to nothing over 20 m more at each end: very hard to steer round in its 39 s. Within about 50 m of the focus it is steeper than the break rule allows
  (`breaksOver` 0.4, on its height times 2 pi over its length) and its top breaks: white water pouring down its face.
- **It spreads:** past the focus it goes on toward the caster's side as a widening ring, falling as one over the
  square root of its radius and fading by e every 60 s: 3.1 m trough to crest 100 m past, 0.8 m at 300 m; gone
  about 208 s after the cast. A caster who aims at a ship 300 m off takes under a metre of it.
- **The ship** (28 m long, 143 t, `ShipPlan`): the first build's guess, for an 80 m swell; the steeper wall knocks
  her down (as built, below). Bow on she pitches to about 19
  degrees (the wave's steepest slope, k times its height: 0.35) and her bow buries in the broken top: green water on
  the fore deck. Abeam she heels with the face, 19 degrees and the roll on top of it, toward the 40 she comes back
  from; met breaking abeam she ships several cubic metres over her rail (`Bilge.Broke`, 0.3 m3 a second a metre of
  gunwale facing it) and may go past 40. **The raft** (4 by 2.4 m) climbs it like a cork; at the break she is thrown,
  may go over, and floats (a raft never sinks); her crew may be in the water. First guesses: X23's "Done when" measures
  the height and speed at the ship, her heel and the water on deck.
- **Avoided:** 39 s is time to turn bow on (the seaman's answer) or run before it; the ship in a strong wind makes
  12 to 17 knots and can outrun the group.

## Its warning sign (D24, D23)

The arc's line on the horizon from the cast (3 m, white along its top, plain in anything under a gale); for the last
10 s, D23's own words for a big sea: "a deep trough opens ahead, the horizon disappears behind a wall of water", the
water drawing back from the boat toward it (the source's flow), and a roar rising with it. Its whole path is fixed
from the cast: a player who sees the line knows where it will stand up, because it always stands up in the middle
of its arc.

## The sea

- **In the height sum:** a rogue is an `ISeaHeightSource` (the meteor's `SeaHeightSources`, which `SeaSampler` already
  adds to every sample), so every hull floats on it with nothing new in the boats. Its sums are `RingWave`'s, made
  general (a `WaveGroup`): its ring's radius is `|R0 - cg t|` (in, then out past the middle) where the meteor's is
  `R0 + cg t`; it is limited to a **sector** (20 degrees either side of the line from the caster through the focus,
  turned away from the caster, tapered over its last 5 degrees); its spread is `sqrt(R0 / max(r, rMin))` with `rMin`
  24 m (the focus can't be smaller than about a third of a wave length); and its fade runs from the focus on. The same
  whole-number sums (millimetres, turns, shares in 2^30ths), so its height at a place and tick is the same to the
  micrometre on every machine. The meteor's ring is the same `WaveGroup` with a full circle and no turn.
- **The water's motion:** `RingRise.FlowAt`'s, its outward push turned toward the focus while the group runs in.
- **In the shader:** `SeaRingWaves.hlsl` gets one more `float4` a ring (the sector's way and half width, and whether
  it runs in), still at most 4 rings; with none it costs nothing.
- **When the meteor's ring meets it, they add:** both are sources in the same sum, crest on crest standing as their
  heights together, and the shader adds them the same way. The break rule reads the sum: a meteor dropped where the
  rogue is coming breaks it a crest sooner and lower there.
- **Breaking:** the sources say where their own sum is too steep (amplitude times k over 0.3), and `Breakers` adds it
  to the crests that come aboard (B286), so its white water is the boat's as a storm crest's is. New: the source's
  `BreakingAt` beside its height.
- **Shallow water:** the ring sums know no bed. Where the water is shallower than a tenth of a wave length (8 m) the
  group's height is taken down with the depth, so it does not stand on dry land (the meteor's ring gets the same).
- **Net (D19):** nothing is resolved: the rogue is sums of its focus, the caster's place and the tick. Every peer
  that has the cast has the same wave; each wave master floats its own boats on it, and two masters' boats differ
  only by D19's drift, never the wave.
- **A resting boat's guard:** `Boat.SeaRisesAtMost` (4 m/s) snaps a resting boat into place when the sea rises faster.
  The rogue's peak rises at 3.95 m/s alone and passes it with the sea's own waves on top: the guard leaves the
  sources' water out (built: `Boat.Ride` takes the sources' rise since the last step off the jump it judges).

## The patches (D38)

No heat. Its broken crest over the side soaks the patches it reaches (`weather.Crest(at, reach)`, X14), which puts out
a fire on them: the ship's deck stands about 2.3 m over her waterline, so the crest soaks her deck and the foot of her
masts and sails, not a fire at a masthead (`lightning.md`). Nothing is broken by it: its harm is the water aboard and
the heel.

## The chemistry

- **Rows that exist:** the 5e rules' `wave` and `flood` spells (water on the chemistry cells: a wall that douses fire,
  soaks, shoves light things, fills low cells; counted, no draw).
- **New:** a `rogue` block in the game's own `strikes.json` (`reach` 300, `length` 50, `height` 4.58, `startRadius`
  174, `ringLengths` 1, `sectorDegrees` 20, `taperDegrees` 5, `focusRadius` 24, `fadeSeconds` 60, `riseSeconds` 6,
  `endsBelow` 0.05, `breaksOver` 0.4, `shallowShare` 0.1, `bendRadius` 4, `frontShare` 0.1; its break on a deck:
  `deckInflow` 0.8 m3 a second a metre of gunwale facing it, `deckReach` 2 m over a gunwale, `deckSurge` 0.9 of its
  crests' speed, `deckSpray` 8 m), and `wave.shallowShare` 0.1 for the meteor's ring. Nothing in the piece changes.
- **Later, with the valley isle's cells in play:** where the rogue's crest reaches a shore of cells, the host hands
  the core the 5e `flood` at those cells, its power by the height there. Asked below.

## Net

One strike message: `Shared.Send.Charm(Rogue, from, aim, tick, -1, 0)`, from a crew member to the host and from the
host to everyone. No keeper's resolve (it lands on nothing); the host may refuse a focus on land, which every peer
works out alike.

## Cost on the Mac, and its stand-ins (D53)

A source's height is a few whole-number sums with three short series in them (about 0.3 microseconds a sample, a
guess); a sample outside the ring's band returns at its first test. While the group is on the ship, her hull's
samples pay it: a few tenths of a millisecond a physics step. The ship's 15,708 patches sample the sea every 0.25 s:
they take the sources at her waterline's points (about 60) and between them, not one each. The shader: one more turn
of a 4-ring loop a vertex. **No stand-in:** the wave lives within about 1 km of its focus, well inside the shown
sea, and is drawn on the sea's own mesh. Measured with `bench.mjs` on a build, the wave running through the view.

## What's new to build

1. **`WaveGroup`, the meteor's ring made general** (sector, in-then-out, focus radius, fade from the focus), with
   `RingWave` its full-circle case and its golden kept. *Done when:* `MeteorStrikeTests`' ring golden is unchanged, and
   a rogue's heights at its focus, 100 m and 300 m past are kept as a golden; a table of its height by distance.
2. **The rogue in the sea:** its `ISeaHeightSource`, the shader's sector, the shallow-water cut, `BreakingAt` into
   `Breakers`, the resting boat's guard. *Done when:* pictures from the ship's deck at 39, 30, 10 and 0 s before the
   peak, and from above; `float.cs` agrees within 2 cm on the wave.
3. **The wave charm** on X22's pegboard (its peg, a wave's symbol, the blue focus ring) and `Charm(kind, ...)` in place
   of `Meteor(...)`. *Done when:* a film of a rogue cast at the ship from 300 m, `unity/Builds/pictures/X23/`, with
   her heel and the water on deck logged.
4. **Meeting the meteor's ring.** *Done when:* a film of a meteor cast into the rogue's path, the two rings adding
   and the rogue breaking where they meet.
5. **Two players** (`make/net.mjs ... rogue`): *Done when* both logs carry the same heights at the same ticks.

## As built (X23, measured 2026-11-30 on the Mac)

- **The sums** (`RogueWaveTests`): crests 11.18 m/s, the group 5.59 m/s, a period of 7.16 s; it rises 3.2 m from
  trough to crest 220 m beyond the aim, stands 9.0 m at the aim (its crest 4.85 m) 39.4 s after the cast, 3.6 m
  100 m past and 1.1 m 300 m past, and is gone 205 s after the cast. Steepest 0.38 at the aim (it breaks there),
  0.10 as it rises and 0.09 150 m past (it does not). The sector: nothing past 20 degrees off its line, all of it
  within 15. The shader's sums draw what the hulls feel to 1.2 mm. The meteor's ring golden is unchanged.
- **In play** (`tools/measure/meteor/rogue.mjs`, a 1.9 m sea, the ship beam-on at the aim, the raft 60 m beyond her):
  the wave under her 9.05 m from trough to crest, its crest at her 39.3 s after the cast; she rose and fell 8.2 to
  8.8 m (three runs), heeled 14 to 25 degrees and took 1.3, 5.3 and 51 m3 of water over her rail (by the roll's phase
  when the crest came); its breaking crest came aboard three or four times, soaking 8,800 to 10,400 of her patches
  and putting out 90 to 160 burning ones (the fire went on where the crest did not reach). The raft rose and fell
  4.1 to 5.0 m on its 5.3 to 5.8 m there (78 to 90 percent: she lags it a little) and leaned 13 to 15 degrees.
  A meteor dropped into its path: the heights add (to 1 mm, float sums), and it breaks where the ring meets it while
  the rogue alone there stands 0.15 to 0.19 steep, under its 0.3.
- **Two players** (`net.mjs ... rogue`): both copies raised the same wave from the one `Charm` message and logged the
  same heights to the micrometre, with the meteor's ring where they meet.
- **Not built:** the roar; the lightning's and the iceberg's charms (X24, X25). The ship's crest aboard is on the
  keeper alone, every half second, at seven stations a side.

### The steeper wall (X23 follow-up, the user's "steeper wall", measured 2026-11-30 on the Mac)

The numbers above were the first build (an 80 m swell, 11.2 m/s crests, a 160 m group, its crest 4.85 m). Shown its
stills the user chose "steeper wall: shorten the wave so its face stands steep, like a cliff of water; more dramatic,
and it breaks harder on the deck". Built:

- **Its shape, in the rules' numbers** (`strikes.json`, `rogue`): `length` 50 (crests 8.84 m/s, the group 4.42 m/s,
  8.6 knots, a period of 5.66 s), `startRadius` 174 (so it still peaks at the aim 39.4 s after the cast), `ringLengths`
  1 (one wall, not a set of three), `height` 4.58, `frontShare` 0.1 (each crest falls to the trough ahead over 5 m and
  rises over the other 45 m: `WaveGroup.CrestTurns`, the shader's the same from `_SeaRingMore.w`), `bendRadius` 4 (its
  crests bend round the focus within 4 m, not 24, so the face stays a wall through it: `_SeaRingCrests.w`),
  `breaksOver` 0.4. It cannot lean over its foot: the sea is one height a place, and the hulls ride what is drawn.
- **The sums** (`RogueWaveTests`): it rises 3.4 m from trough to crest 174 m beyond the aim and stands 9.0 m at the aim
  (its crest 4.58 m, the trough ahead 4.19 m under), 7.0 m 20 m before it, 5.7 m 20 m past, 3.1 m 100 m past, 0.8 m
  300 m past; gone 208 s after the cast. At its peak its face is 6.9 m across and 71 degrees at its steepest, its back
  20 degrees at most. It breaks within about 50 m of the aim (0.57 there; 0.10 as it rises, 0.13 150 m past). The
  shader's sums draw what the hulls feel to 2.5 mm. The meteor's ring golden is unchanged.
- **Its break on a deck** (`DeckBreak`, the rules' `deckInflow` 0.8 m3 a second a metre of gunwale facing it, 2.7 times
  a gale's; `deckReach` 2 m over a gunwale, 5 times; `deckSurge` 0.9 of its crests' speed, 1.5 times; `deckSpray` 8 m):
  the sea takes the heavier of that and its own crests' while the rogue is in it. Spray is thrown up at the gunwale
  where it breaks hardest, on every peer (`Meteors.CrestAboard`, `MeteorLooks.Splash`); the soaking stays the keeper's.
- **In play** (`rogue.mjs`, a 1.9 m sea, the ship beam-on at the aim, two runs on these numbers): the wave at the focus
  9.04 m from trough to crest, its crest there 39.4 s after the cast; its face struck her and knocked her down to 85
  and 87 degrees, she shipped 48 and 63 m3 and was carried 78 to 80 m on with it, and came back up; its crest came
  aboard 1 and 5 times, soaking 392 and 2,116 patches, spray thrown each time. The raft 60 m beyond her was thrown over
  (she floats). An earlier run with a heavier break (`deckInflow` 1.2, `deckReach` 2.5, `deckSurge` 1.2) laid her on
  her side long enough to fill (300 m3), and as she went down the hull's physics blew up (her place 10^14 m off):
  a fault in the hull's sums when a ship sinks, not the wave's, not fixed here.
- **The no-wave run** (the first build's "one run read no wave at the ship"): `rogue.mjs` laid the ship 150 m off the
  raft on whichever side the raft's heading gave, and printed nothing of the run's depth; with the wave raised (a focus on
  land raises none, and says so) the only sum that gives nothing at the focus is the shallows' cut (under a tenth of its
  length, 8 m then), so most likely she lay over the shelf there. Not reproduced. The tool now lays her on the deeper side and says the depth
  (28 and 100 m in these runs).

### The wide wall (X23 follow-up, the user's "much wider, ~120 m", measured 2026-11-30 on the Mac)

The steep wall above stood its full height over about 18 m at the aim (its waist was `focusRadius`, 24 m, tapered),
narrower than the ship is long. The user chose "much wider, ~120 m": a true wall across the sea, very hard to steer
round. Built:

- **Its shape, in the rules' numbers:** `waistWidth` 163 (new; the sector's waist at the focus, which was
  `focusRadius`): its crests run straight across the waist and bend round its ends beyond it (`WaveGroup.At`: the
  ring's radius is the distance to the waist's middle line, not to the focus point, so across the waist it is a
  plane wall; the shader the same, from `_SeaRingWays.w`). With the taper (its last 5 of 20 degrees) it stands its
  full height over 122 m and half of it over 140 m. `focusRadius` (24) now says only how near the focus its height
  stops growing; nothing else changed: 9.02 m from trough to crest at the aim, crest 4.58 m, the face 6.9 m across and
  71 degrees, back 20, peak 39.4 s after the cast, 3.40 m when it rises (on an arc about 200 m long now), 3.06 m 100 m
  past, 0.83 m 300 m past, gone 208 s after the cast. Golden `d1eaf909`.
- **CPU and shader:** the shader's sums draw what the hulls feel to 4.2 mm (2.5 before). `RogueWaveTests`
  `ItStandsAsAWallAbout120MetresAcross`.
- **Cost** (the Editor on the Mac, the wall up at its peak, once each before and after): the height sum 5.3 to 5.5 us
  a sample under the wave, unchanged (most of it the shallows' depth lookup), but the wall covers 5.8 times the sea
  (7,298 of 90,601 samples of a 300 m square, 1,255 before): a hull in it pays the same a sample. The shader's rings
  0.15 to 0.23 ms a 1920 by 1080 frame from 120 m off, the same as before within the noise.
- **The ship** (`rogue.mjs`, three runs, beam-on at the aim): its face knocks her down to 84 to 89 degrees and 62 to
  73 m3 comes over her rail as she meets it (48 to 63 before), as before; but now the wall lifts her whole length, she
  is carried 7 m up and rolls back past 80 degrees the other way and then again, and on that third roll 60 to 110 m3
  more pours over her rail (`Bilge.OverTheSide`, not the rogue's deck break: the breaking under her read nothing then).
  She fills, sinks and the hull's sums blow up (the known fault, the PC's files). Easing the deck break (`deckInflow`
  0.5, `deckReach` 1.5, `deckSurge` 0.6) changed nothing, so the rules keep 0.8, 2 and 0.9. The user, 2026-11-30:
  "Keep 120 m, PC fixes ship". **Known failure:** `rogue.mjs` checks she stays afloat and prints it as KNOWN, not
  counted, until the PC's ship fix (her roll and flooding, and the hull's blow-up when she sinks) lands.

## Decided (the user, 2026-11-30)

1. **Where it stands up:** it rises beyond the aim and runs in, peaking at the aim about 40 s later (39.4 s). Its reach
   is 300 m.
2. **How big:** 9 m from trough to crest at the aim. Built, its crests are set to meet there in step with the group's
   middle (as a rogue gathers), so the crest at the aim is the rules' `height` (4.85 m) over the sea and the trough
   before it 4.15 m under: 9.0 m from trough to crest (`RogueWaveTests`).
3. **On land:** no flood for now. It dies in the shallows (under a tenth of its length, 8 m, its height is taken down
   with the depth, to nothing at the shore), and a focus on land raises no wave.
4. **Another crew's boat:** all charms can hurt any crew's boat, even with D24's player-harm switch off
   (`README.md`).
