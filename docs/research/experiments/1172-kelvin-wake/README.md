# Experiment #1172: a wake with water's real dispersion

**Verdict: take it, with the damping lightened.** On the wake's own square (1024 texels, 128 m), deep water's dispersion turns today's smooth Mach V into a Kelvin wake at 4 and 7 m/s:
- feathered crests along both arms;
- a train of waves across the track behind the stern;
- the V about the same width at both speeds;
- a wake that runs on after the boat stops.

It shows only if the waves live longer than the game's damping lets them now. With the Step pass's damping (a wave's height down to e^-0.45 t), the same dispersion leaves just three or four crests at the stern. The frame time of the pass, the look from the deck, and how it sits with the foam need Unity. They belong to the task below.

## The question

Would a boat's wake drawn with water's real dispersion (long ripples running faster than short ones) open into a Kelvin wake, the same narrow V of about 19.5 degrees each side at any speed? Now the V is as wide as the boat is slow. From "Wakes, Explosions and Lighting: Interactive Water Simulation in Atlas" (GDC 2019); the note `docs/research/videos/notes/water-2026-12-16-atlas-wakes-and-lighting.md`.

## What was built

`core/Experiments/E1172/` (`dotnet run -c Release --project core/Experiments/E1172 -- <folder>`, about 5 s), a console program that changes nothing in the game.
- It works on the wake's square as `Wake.cs` has it: 1024 texels over 128 m, so 0.125 m a texel.
- Each wave of the square is a damped oscillator. It is driven by a hull-shaped push (a Gaussian 1.5 m long and 0.4 m wide, as sigma) that runs 90 m at the boat's speed and then stops.
- The sum over the boat's whole path has a closed form for each wave, so the field is exact, with no time steps. One inverse transform then gives the heights.
- There are three ways:
  - **now**: one speed for every wave, 1 m/s, damped as `Wake.shader`'s Step (h'' + 0.9 h', so a height falls as e^-0.45 t). It is the same equation as the shader's, solved exactly.
  - **dispersive**: each wave at its own speed, ω = √(g k), with the game's damping.
  - **dispersive, lightly damped**: the same with a height falling as e^-0.05 t, closer to water's own.
- What is measured:
  - pictures from above at 1.5, 4 and 7 m/s;
  - the arms' angle (the median, over 8 to 40 m behind the hull, of the angle to the V's outer edge);
  - pictures 6 s after the boat stops.

## What was measured

From `measure.txt`, the arms' angle in degrees:

| speed | the Mach cone, asin(1/v) | now | dispersive | dispersive, lightly damped |
|---|---|---|---|---|
| 1.5 m/s | 41.8 | 45.7 | no arms | no arms |
| 4 m/s | 14.5 | 18.2 | 27.2 | 24.9 |
| 7 m/s | 8.2 | 11.3 | 21.3 | 23.9 |

- **"now" checks the solver.** It follows the Mach cone at every speed. By the place of the largest waves it reads 14.3 at 4 m/s and 8.0 at 7 m/s, against 14.5 and 8.2. The edge measure reads a few degrees wider because the arms have a width.
- **The dispersive wake keeps its width.** By the edge it reads 25 to 27 degrees at 4 m/s and 21 to 24 at 7. Kelvin's 19.5 is the cusp line, where the crests are tallest, and the measured edge lies just outside it. In the pictures the tallest crests stand along a line about 20 degrees off the track at both speeds.
- **At 7 m/s the arms' crests lean in a little.** A hull moving fast for its length (Froude number 1.2 here) makes a narrower-looking wake than a point would, as real fast boats do.
- **At 1.5 m/s the dispersive wake has almost no V.** Its waves are 1.4 m long, shorter than the hull, and a long hull at a slow speed makes almost no waves. That is real water, but players would see it: the bright V a canoe now draws at a slow paddle would go. The light-damped picture at 1.5 m/s also shows faint rings across the square. They come from the boat starting at full speed in one instant, and live on with the light damping.

## The pictures

- `sheet.jpg`: the three ways (across) at 1.5, 4 and 7 m/s (down), from above, the boat running to the right.
- `stopped.jpg`: at 4 m/s, moving (top) and 6 s after it stops (bottom). Today's wake shrinks to a bump at the hull. The lightly damped dispersive wake runs on: its crests travel on past the stopped hull.
- Each picture alone: `<way>-<speed>ms.png` and `<way>-4.0ms-stopped-6s.png`.

There is no aerial photograph beside them, but the lightly damped pictures show the features a photograph of a boat's wake in calm water shows:
- the arms' feathered, slanting crests;
- the curved crosswise waves between the arms;
- the V about the same width as the speed changes.

## The task, if taken

1. In `Wake.shader`'s Step pass, replace the wave equation (the height pulled toward its four neighbours at one speed) with deep-water dispersion. There are two ways:
   - Tessendorf's iWave: a 13 × 13 kernel standing in for the Laplacian, so each wavelength runs at √(g/k);
   - the Atlas talk's eWave: by FFT, each frequency turned by its own dispersion.
2. Keep the push, the trail and the foam as they are.
3. Lighten the damping so a wave lives 10 to 20 s, not 2. Check that the wake still fades before the square scrolls it off.
4. Decide what a slow canoe's wake should look like, since real water gives it almost none.
5. Measure the pass's frame time against today's on the Mac and the PC. The Atlas talk had both its simulations within about a millisecond.
6. Take pictures from the deck behind a hull at 1.5, 4 and 7 m/s, the two ways. Expect to re-take the golden views a wake shows in.
