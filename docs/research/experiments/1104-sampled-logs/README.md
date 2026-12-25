# #1104: a drifting log sampled at three points along it

**Verdict: take it**, with one thing to settle first (the sea's backward drift, below), and the film to be judged in Unity.

## The question

A log or spar adrift (`Flotsam`, `unity/Assets/Boat/Scripts/Land/Flotsam.cs`) is held up at one point, its middle,
and slowed against still water. So a 6 m timber log lies level on a swell and never rides the waves' orbit. Would a
few points along it, each lifted by the water over it and dragged against the water's own velocity, make it pitch
with the swell and drift as flotsam does, and at what cost? From Acerola's "Do Video Games Fake Buoyancy?" (the note
`docs/research/videos/notes/boats-2026-12-15-acerola-fake-buoyancy.md`, on `chore/T162-video-research`).

## What was built

`core/Experiments/E1104/`, a console program that reads the core only:

- `FlotsamTrial.cs` copies `Flotsam.FixedUpdate` onto a core body (**held**: the lift, the drag against still water
  and the spin's slowing, at the middle, from one `HeightAt`). Beside it is the trial (**sampled**): three points at
  −L/3, 0 and +L/3 along the log, each with a third of the same lift and drag. The drag is taken against the water's
  velocity there, from one `SampleMany` a step, and the spin's slowing is kept, scaled by how wet it is. The
  constants (1.7 g lift, 2.2/s drag, 0.4 spin) and the body (240 kg, 0.3 m radius, 6 m, `LooseThings.Add`'s damping
  0.4 and 3) are the game's own.
- Two seas from `SeaWaves.Build(1104, ...)`: a 1.5 m swell 60 m long with the log lying along its travel, and the
  same swell under a level-3 wind sea, with the log turned 56° off the swell (`Seeded.Unit(1104, 1)`).
- Each sea runs 10 s to settle, then 60 s are watched at the core's 80 steps a second. Then come ten logs timed
  together, and a log towed 5 m astern of a boat running down the swell at 1.5 m/s, on `Haul.LinePull`'s line.

`dotnet run --project core/Experiments/E1104 -- docs/research/experiments/1104-sampled-logs` writes every number
here (`numbers.md`) and the pictures.

## What it showed

| | held (now) | sampled (trial) |
|---|---|---|
| swell: pitch, rms | 0.00° | 3.37° (the sea's slope along it: 3.23°) |
| swell: pitch against the slope under it, r | 0 | **0.98**, 0.73° left over rms |
| swell: heave against the sea, r | 1.00 | 1.00 |
| swell: along-swell speed against the water's, r | 0 (it stays put) | 0.86 (0.35 against 0.55 m/s rms) |
| wind sea: pitch against slope, r | 0 (slope rms 5.5°, up to 19°) | **0.85**, 3.35° left over |
| tow: the pull on the stern, mean / swing (sd) / most | 611 / 62 / 745 N | 655 / **188** / 951 N |
| cost a log a step (core, .NET 8) | 11 µs | 20 µs |

- **It pitches with the swell.** In the swell, the log's pitch follows the slope under it almost exactly
  (`swell-pitch.svg`, below). In the wind sea, waves only a few log-lengths long are averaged by three points 2 m
  apart, so it follows the longer ones and rides over the short chop (r 0.85). That is what a stiff 6 m timber does.
  The held log is level in every frame.
- **It rides the orbit.** The sampled log moves to and fro with the water (r 0.86). The held one only bobs in place.
- **The tow is less steady, as it should be.** The pull swings three times as much (sd 188 N against 62 N), with a
  surge as each crest lifts the log's end (`tow.svg`). It never went slack in either.
- **Cost.** About 1.7 times the held step, 9 µs more a log. Ten logs cost 0.20 ms a physics step instead of 0.11 ms
  here. In Unity, `Sea.SampleMany` is Burst, so the extra is likely smaller. This is not a cost to worry about.

![side on, held beside sampled, wind sea](windsea-film.svg)

![pitch against the sea's slope, swell](swell-pitch.svg)

![the tow line's pull](tow.svg)

`swell-film.svg` and `windsea-pitch.svg` are beside these.

## What to settle first: the sea's water drifts backward

The sampled log **drifts up-swell, against the waves' travel: 5.8 m in 60 s** in the swell and 7.9 m in the wind
sea. Real flotsam drifts slowly *with* the waves. This is not the trial's fault. The sea's own velocity
(`SeaWaves.Sample` / `SampleMany`), sampled at a fixed point on the surface, averages **−0.11 m/s** along the
swell's travel. In this wave form a fixed point spends longer under the wide troughs, where the water moves back,
than under the narrow crests. The log followed it: the mean water velocity it saw was −0.108 m/s. With its still-water
damping taken off it drifts 7.6 m.

The hulls drag against the same velocities (`HullWater`), so a hull left to drift may feel the same small backward
current. #1105 measures this for the four boats: see its README. A builder taking this should either accept a
backward creep of about 6 m a minute in a 1.5 m swell, or take the mean water velocity off (or add the waves' Stokes
drift) in one place for everything that floats. That is a curator's choice.

## The real task (if taken)

In `Flotsam`: three points along the body's long axis (one for a short thing, under 4 radii long), each with a third
of the lift and of the drag against the water's velocity at it, from one `ISea.SampleMany` call a step; the spin's
slowing as now, scaled by the wet share. `FlotsamTrial.StepSampled` is the whole change. Then the Unity half, which
the core can't show:

- film the 6 m timber log in a 1.5 m swell, side on, beside the old one, and judge whether it reads as riding the
  waves;
- watch a tow (`Tow`) in a sea, and check that the stern's tug feels right and doesn't jerk the boat;
- check the cost under `Cost.Of("Flotsam.FixedUpdate")` with ten logs out;
- decide the backward drift above before the tests are written, as it changes where a lost log ends up.
