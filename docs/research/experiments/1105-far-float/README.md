# #1105: a cheap far float in place of the full hull model

**Verdict: needs Unity to tell.** The core can't give the answer's two halves.

- **What it would save in the game.** 92% of the core's hull step is sampling the sea at the hull's corners, and
  the game does that in Burst jobs.
- **Whether a player can tell.** At 400 m the float is a few pixels off the full model, chiefly in the ship's roll.

The core does answer this: the float is cheap (1.5% of the full step), it hands back to the full model without a
jump, and the plain plane fit (Atlas's) is not enough. It has to roll at the hull's own rate.

## The question

Every hull steps the full per-triangle water model (`HullWater`, Kerner's) every physics step, however far from
every player. Would a cheap float there be impossible to tell from the full model past some distance? Its height and
tilt would come from a plane fitted through a few sea samples under it, eased by a spring, as Atlas does. And how much
step time would it give back with many boats out? From Acerola's "Do Video Games Fake Buoyancy?" (12:00 to 16:10;
the note `docs/research/videos/notes/boats-2026-12-15-acerola-fake-buoyancy.md`, on `chore/T162-video-research`).

## What was built

`core/Experiments/E1105/`, a console program that reads the core only:

- **The measure.** The core's step for each of the four boats (`QuickRun.SeaBoat`: the raft, the dugout, the village
  canoe with its outrigger, the ship). It is split into the hull model (`HullWater.Step`, replayed on the same poses)
  and the sea sampling at its corners alone. Timing is by CPU time, as the core's own cost tests do. The lint keeps
  `Stopwatch` out.
- **`FarFloatTrial.cs`.**
  - Six sea samples under the waterline (bow, stern, and four at the quarters), with a least-squares plane through
    them.
  - Her height eased toward the plane's height by a damped spring at her own heave rate, from her waterplane
    (`HullWater.Afloat`).
  - Her tilt eased toward the plane's tilt by a roll spring and a pitch spring.
  - Her way kept by a plain drag toward the water's mean velocity.
  - `From`/`Into` copy the pose and velocities to and from the full model's body.
- **The comparison.** A 1.76 m sea (significant height), from `SeaWaves.Build(1105, ...)`: a 1.4 m, 70 m swell under
  a level-2.5 wind sea. The full model runs 10 s to settle and 60 s are recorded. The float replays that time on the
  same sea, its place and heading pinned to the full model's, so only height and tilt are compared. Two floats are
  measured:
  - **plain:** one spring for all tilt, as Atlas does;
  - **tuned:** the roll spring at her own still-water roll period (`QuickRun.RollsInStillWater`), then each damping
    and rate tuned in turn.
- **Visibility.** The error is the worst of five points: bow, stern, both beam ends, and a stick at twice her sail's
  height standing for a mast. It turns into pixels on the game's view (`Settings.FovDefault` 60°, 1080 rows: 1,031
  pixels a radian). A metre is a pixel at 1,031 m.
- **The other checks.** The float left to keep its own way; the hand back at 40 s; ten ships both ways.

`dotnet run --project core/Experiments/E1105 -- docs/research/experiments/1105-far-float` writes every number here
(`numbers.md`) and the pictures. It takes about six minutes.

## What it showed

### The cost (core, .NET 8, one thread)

| | hull model a step | of it, sea sampling | whole core step |
|---|---|---|---|
| the raft (249 corners) | 1,646 µs | 1,513 µs | 1,671 µs |
| the dugout (325) | 2,100 µs | 1,996 µs | 2,129 µs |
| the village canoe, outrigger (574) | 3,725 µs | 1,967 µs (main hull only) | 3,775 µs |
| the ship (325) | 2,129 µs | 1,988 µs | 2,571 µs |
| **ten ships** | | | **26.1 ms a step**; the far float **0.39 ms (1.5%)** |

The hull model's own arithmetic is small: 120–200 µs a hull here. Nearly all the rest is the 64-wave sum at each
corner. The game does that sum in Burst jobs (`SeaSampler`), so these core numbers overstate the game's cost many
times over. In the game, the nightly bench has `Hull.FixedUpdate` at 0.18–0.46 ms a frame with the boats near home
(the 2026-11-22 audit: 0.5 to 1.9 ms, "half or more of our main-thread work" with birds). Either way, the float needs
6 sea samples a step instead of 250–570, so it saves about 98% of whatever a far hull costs. Whether that is worth a
task depends on how many boats will be out. Only the Unity measure (`Cost.Of("Hull.FixedUpdate")` with ten ships)
can say.

### How close it looks (place and heading pinned)

| | plain plane fit: worst point rms / 95th pct | under a pixel past (rms / 95th) | tuned | under a pixel past (rms / 95th) |
|---|---|---|---|---|
| the raft | 0.14 / 0.22 m | 145 / 231 m | 0.06 / 0.10 m | 65 / 107 m |
| the dugout | 0.48 / 0.93 m | 499 / 961 m | 0.24 / 0.41 m | 245 / 425 m |
| the village canoe | 0.27 / 0.44 m | 279 / 450 m | 0.23 / 0.38 m | 235 / 391 m |
| the ship | 2.12 / 3.64 m | 2,183 / 3,759 m | 1.06 / 2.12 m | 1,094 / 2,182 m |

- **The plane fit alone is not enough.** In this sea the full model's ship rolls ±20° at her own 3.8 s period. A
  plane through the water only tilts with the waves' slope, ±5° (`ship-motion-plain.svg`). Acerola's own attempt was
  the same: good for height, poor for tilt.
- **A roll spring at her own period fixes most of it.** It is lightly damped (0.1 of critical), and it lets the
  float swing as she does, driven by the slope. The ship's tilt error drops from 7.3° to 3.6° rms
  (`ship-motion.svg`). The heave becomes nearly exact for the small boats (0.02–0.03 m). The ship's float still
  overshoots her roll at times: it is a linear spring, and her roll is not.
- **Where it can't be told, by pixels.** The small boats are under a pixel past about 100–450 m; the ship past about
  1.1 km on the mean and 2.2 km at her worst moments. At 400 m the ship's float is about 3 px off on the mean and 5–6
  px at the moments she rolls hard (`ship-seen.svg`). The issue's 50 and 150 m are well inside where they differ.
- **In the picture,** from abeam the two are hard to tell apart at 150 m. From ahead, at the moments she rolls hardest, the float's mast leans visibly differently at 50 and 150 m, and still by a few pixels at 400 m. The roll is what gives the float away.
- **The pixel bound is strict.** No one sees the far ship beside her full-model twin. The real question is whether
  the float's motion reads as a ship's at 400 m, and only a film in Unity can judge that.

![the ship's pitch, roll and heave, full model and tuned float](ship-motion.svg)

![the ship at 50, 150 and 400 m, abeam and from ahead, at true size](ship-seen.svg)

`ship-motion-plain.svg` and `ship-seen-plain.svg` show the plain plane fit.

### The hand back

The float runs from 10 to 40 s, then the full model takes over from its pose and velocities. In the 3 s after, the
most heave acceleration and tilt rate are never above what the full model itself does in the 27 s that follow. For the
ship: 1.7 m/s² and 5.5°/s against 2.1 m/s² and 21°/s. There is no jump.

### Her way, left to herself

The float's drag toward the water's mean flow does not keep her way as the full model does. In this sea, with no
wind on her and no oars, **the full model makes way along her keel**: 23 m a minute for the raft, 16 for the canoe,
59 for the ship (about 1 m/s), and only 2 for the dugout. The float creeps 3–4 m a minute with the water's mean flow
(which runs slightly against the swell, as #1104 found). After a minute they are 5 to 61 m apart.

A side check in still water, a pure swell and a pure wind sea (not committed) showed the same. Lying end-on to the
waves, the dugout and the ship are carried 13–29 m a minute *with* them. Beam-on, they barely move sideways but run
along their keel. The mean water velocity the hull sees is small (−0.03 to −0.05 m/s), so this way comes from the hull
model's wave forces, not from the water's drift. Whether a ship should surf at 1 m/s in a 1.8 m sea with no sail set
is a question for the hull's owner, not this experiment. It is noted here for the curator. For a far float it means
the float must take her way from her own drive (sail, oars, course), or the place she is handed back at will differ
from where the full model would have put her.

## What a Unity builder would do next

1. Measure first: `Cost.Of("Hull.FixedUpdate")` on a build with ten ships out, spread a few hundred metres to a few
   kilometres from the player (`tools/measure/bench.mjs`). If ten ships cost under about half a millisecond a frame,
   close the issue there.
2. If it is worth it, film the ship at 400 m, 1 km and 2 km, the full model beside the tuned float (its springs as
   `numbers.md` gives them), in a 2 m sea, from abeam and from ahead. The curator judges the distance past which
   they read the same. The core expects about 1 km for the ship and about 400 m for the small boats.
3. The real task would then be a switch in `Hull`: past that distance from every player, `FarFloatTrial`'s step in
   place of `HullWater.Step`, with the springs from each design (heave rate from the waterplane, roll rate from the
   still-water roll period). Its way would come from the boat's own drive, not a drag. The hand back would copy pose
   and velocities. A far boat can't capsize, swamp or sink, so a boat in danger stays on the full model.
