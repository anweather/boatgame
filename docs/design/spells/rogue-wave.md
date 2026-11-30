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
- **It rises far side:** at once a long swell line stands up on an arc 220 m beyond the focus, on the side away from
  the caster, 150 m long, 3 m from trough to crest, foam along its top. It is three crests deep, the middle highest
  (a set: the group is two wave lengths, 160 m, deep).
- **It runs in:** its crests are 80 m apart (a period of 7.2 s, crests running at 11.2 m/s); the group, where the
  water stands high, comes on at half that, **5.6 m/s (10.9 knots)**. The arc narrows as it comes, and the narrower
  it is the higher it stands (its energy on a shorter crest).
- **The peak:** 39 s after the cast it reaches the focus: **9 m from trough to crest** (4.5 m over the sea's level and
  4.5 m under), twice a gale's sea, a steepness of 0.11. Within about 10 m of the focus it is steeper than the
  break rule allows and its top breaks: white water pouring down its front.
- **It spreads:** past the focus it goes on toward the caster's side as a widening ring, falling as one over the
  square root of its radius and fading by e every 60 s: 3.3 m trough to crest 100 m past, 1 m at 300 m; under 10 cm
  about 900 m on, 3.5 minutes after its peak. A caster who aims at a ship 300 m off takes about a metre of it.
- **The ship** (28 m long, 143 t, `ShipPlan`): shorter than the wave, she rides it. Bow on she pitches to about 19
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
  The rogue's peak rises at 3.95 m/s alone and passes it with the sea's own waves on top: the guard must leave the
  sources' water out (or rise to 6 m/s).

## The patches (D38)

No heat. Its broken crest over the side soaks the patches it reaches (`weather.Crest(at, reach)`, X14), which puts out
a fire on them: the ship's deck stands about 2.3 m over her waterline, so the crest soaks her deck and the foot of her
masts and sails, not a fire at a masthead (`lightning.md`). Nothing is broken by it: its harm is the water aboard and
the heel.

## The chemistry

- **Rows that exist:** the 5e rules' `wave` and `flood` spells (water on the chemistry cells: a wall that douses fire,
  soaks, shoves light things, fills low cells; counted, no draw).
- **New:** a `rogue` block in the game's own `strikes.json` (`reach` 300, `length` 80, `height` 4.5, `startRadius`
  220, `ringLengths` 2, `sectorDegrees` 20, `focusRadius` 24, `fadeSeconds` 60, `endsBelow` 0.05, `breaksOver` 0.3,
  `shallowShare` 0.1). Nothing in the piece changes.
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

## Questions for the user

1. **Where does it stand up?** It rises 220 m beyond where you aim and runs in to peak there (you see it coming, and
   so does the target), or it rises where you aim and runs away from you? *Recommended: in to the aim,* as a real
   rogue wave gathers.
2. **How big?** 9 m from trough to crest at its peak (twice a gale's sea; it rises just under the speed a resting
   boat's guard allows), or a storm's 15 m? *Recommended: 9 m* to start, tuned in `strikes.json` after it is played.
3. **On land?** Should it run up onto an island's cells as a flood (dousing fires, shoving things, leaving water), or
   die in the shallows? *Recommended: die in the shallows now;* the flood when the valley isle's cells are in play.
