# Boats: "Do Video Games Fake Buoyancy?" (Acerola)

- **Link:** https://youtu.be/ja8yCvXzw2c
- **Channel:** Acerola (316k followers), a graphics programmer who builds each technique on screen.
- **Numbers:** 290,901 views, 17,646 likes (6.1%), 612 comments; 17:08; 2023-12-31.
- **Why this one:** the best-received boat-physics video in three searches ("boat buoyancy game physics", "sailing
  simulation game dev", "ship physics game devlog"): the highest like rate of the lot, and it walks through the
  ways games float things, from the cheapest fake to voxel buoyancy, with Atlas's and Sea of Thieves's choices. The
  next best were Tom Weiland's Unity buoyancy tutorial (eL_zHQEju8s, 213k, a plain how-to) and Ghislain Girardot's
  UE5 Niagara buoyancy (hbrBCOxeLqw, 76k, 30 min); left for later runs. It follows the water note's video
  (`water-2026-12-15-acerola-fft-ocean.md`): the same ocean, now with something on it.
- **Tags:** floating, things-adrift, far-float

## What it teaches

- **Archimedes on a simple shape (0:30 to 3:20).** The lift is the water's density times the volume under the
  surface times g. Do it on a box round the model, not the model: the volume under water is the box's footprint
  times how far the water stands over its bottom.
- **The sea lives on the card, the boat on the CPU (3:20 to 7:40).** An FFT ocean must either be run again on the CPU
  (too dear; easy only for a sum of sines, where the CPU can sum the same waves exactly) or read back from the card.
  A blocking readback costs the frame rate; an asynchronous one arrives frames late. Setting the buoy's height to the
  read-back water shows the lag plainly.
- **Forces, not placing (7:40 to 8:50).** Push the body with the lift and let the rigid body smooth it. Better, but
  laggy water makes it rough: a big force lingers up to five frames.
- **Many points, so it tips (8:50 to 12:00).** Water that is not flat lifts one end more than the other: cut the
  box into small cubes (voxels), each sampling the water over it and taking its share of the force, and the thing
  pitches and rolls with the waves. He keeps forces vertical only: being pushed sideways by the slope is, he says,
  bad design, as a player still at the helm expects to stay still. This is "the default method" for basic buoyancy.
- **The fake that can be directed (12:00 to 16:10).** A simulation is hard for designers to steer. Atlas (and he
  guesses Sea of Thieves) assume the thing never capsizes and never sinks; then fit a plane through the sampled water
  points (least squares), put the thing at its middle and turn it to its normal. With laggy readbacks the fit is noise,
  so it becomes denoising: Atlas used springs. His attempt read well for height, poorly for tilt (wobble only). Far
  cheaper than voxels: hundreds of floating things at once.

## Against ours

Ours (`unity/Assets/Boat/Scripts/Boats/`, `BoatPlan/`, their `CLAUDE.md`; `unity/docs/sea-and-waves.md`): each hull is
a closed shell cut at the water's surface every physics step (`HullWater`, Kerner's 2015 per-triangle model), on the
same 64 Gerstner waves the shader draws, summed on the CPU (Burst jobs, `SeaSampler`, `Sea.SampleMany`).

- **Ahead, no readback and no lag.** His central trouble, the sea on the card and the boat on the CPU, we never have:
  by D3 the floated-on sea is the drawn one, the same sums in C# and the shader, which is the sum-of-sines escape he
  names at 5:20. Our hulls feel the water of this step, not of five frames ago.
- **Ahead, the hull model.** His best is voxels with vertical lift only. Ours takes hydrostatic pressure on every
  wetted face at its centre of pressure (so it rights, heels and capsizes, `OutriggerTests`), skin friction, pressure
  drag and suction, eddies that damp the roll, wave-making drag near hull speed, slamming off crests and breaking
  crests surging under the gunwale, all against the waves' own orbit velocity; plus the water shipped into the bilge.
- **Ahead for us, the sideways push.** He drops the slope's sideways push as bad design; in a sailing game being set
  by the sea is the play (and capsizing, broaching, drifting are dangers to read, D2). We keep it.
- **Not for us, the never-capsize fake for the boats we sail.** Capsize, swamping and sinking are in play; the plane
  fit can't give them.
- **Behind, the things adrift.** A log or spar in the water (`Land/Flotsam.cs`) is pushed up at one point, its middle,
  and slowed against still water: it floats level on a swell and never rides the waves' orbit. His voxel step (a few
  points, each with its share) would make a 6 m timber log pitch with the waves and drift as flotsam does. Experiment
  #1104.
- **Behind, maybe: a cheap float far away.** Every hull steps the full model wherever it is; we have no cheap float
  for a boat no player is near. Few boats are out now, but other crews' boats and the cities' are coming (D27). Whether
  the full model costs enough to matter is not measured; experiment #1105 measures first, then tries the plane fit.

## Experiments

- #1104: would a drifting log sampled at a few points along it pitch with the swell and ride the waves' motion?
- #1105: past what distance can't you tell a cheap float (a plane fitted through the sea under her, on a spring)
  from the full hull model, and what would it save with many boats out?
