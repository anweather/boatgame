# #1102: are the 3.5 to 40 m waves missing from the drawn sea in a gale?

**Verdict: don't** (no fourth square for the left-out waves: there are hardly any). A side finding, a step in the small
waves' steepness at 3.5 m, is a separate question that **needs Unity to tell**; it is written up below for the curator.

## The question

The sea draws the 64 highest waves of the wave bank and, for slopes only, every wave under 3.5 m in three FFT squares
(`SmallWaves`, 37, 7.3 and 1.45 m). In a gale the 64 highest might all sit near the peak (80 m at strength 4), leaving
the bank's waves of 3.5 to some tens of metres neither drawn nor in the squares. If over 5% of the slope variance between
3.5 m and the peak is left out, try a fourth square of 160 m holding them.

## What was built

`core/Experiments/E1102/`, a console program reading the core only (`World.csproj`, and SeaLook's `StormSea.cs` and
`Measure.cs` compiled in as they are). Nothing the game runs changed.

- `measure`: the game's sea (`StormSea.Build`, the SeaLook default: seed 1, swell 1.2 m x 100 m) at strengths 2, 3, 4 and
  5.05; each bank wave's energy, and whether `SeaWaves.Set` draws it whole, at less than its height (the list's edge,
  "faded") or not at all. The choice is redone outside the game and checked against the game's drawn waves (their energy
  agrees to 1.0000 at every wind). Slope variance a wave is a^2 k^2 / 2.
- `pictures <dir>`: the trial square (160 m, 256 x 256, waves from 3.5 to 40 m, each length band holding exactly the bank
  energy left out there, spread over the ways as the bank spreads it, phases from `Seeded`), the small waves' first square
  (37 m, the shader's spectrum and Cox-Munk strength) and a picture of the sea from the deck (4 m above the water) and from
  30 m up, drawn without and with the square by a small rasteriser (the 64 Gerstner sums, an overcast sky through
  Fresnel, foam where the surface folds). The fold (foam) and steep-slope shares are measured on a 256 m square at 0.5 m.

```sh
dotnet run --project core/Experiments/E1102 -c Release -- measure <dir>
dotnet run --project core/Experiments/E1102 -c Release -- pictures <dir>
```

All the numbers are in `numbers.txt` beside this file.

## What was measured

The share of the slope variance between 3.5 m and the peak that is left out or faded:

| strength | peak | seed 1 | seeds 1 to 5 | left out, against all that is drawn (bank + small waves) |
|---|---|---|---|---|
| 2 (8 m/s) | 26 m | 0.0% | 0.0% every seed | 0.0% |
| 3 (13 m/s) | 48 m | 0.8% | 0.4 to 0.8% | 0.1% |
| 4 (20 m/s), a gale | 80 m | 2.7% | 2.7 to 7.5%, mean 4.6% | 0.5% |
| 5.05, a great storm | 144 m | 0.7% | 0.3 to 1.2% | 0.1% |

Why so little: the bank is sparse. A length band holds 16 ways, and only the half running with the wind get energy, so a
gale has about 100 bank waves with any energy and only 52 with over a thousandth of the highest's. The 61 the sea can draw
beside the swell take nearly all of them, down to the 3.8 m band (72% of its slope drawn whole at strength 4). The
issue's fear (the 64 all crowding round the peak) would need many waves near the peak; the bank has eight a band there.

The trial square built from the left-out waves holds 6.1e-4 of slope variance at strength 4 (the bank's left-out 5.7e-4).
Folding goes from 1.14% to 1.26% of the sea, slopes over 30 degrees from 0.22% to 0.25%, and the pictures differ by about
one grey level in 255 on average (0.4 to 1.2 at strengths 3, 4 and 5.05):

![a gale from the deck, without (left) and with (right) the square of left-out waves](wind4-deck-leftout.png)

![a gale from 30 m up, without (left) and with (right) the square of left-out waves](wind4-up30-leftout.png)

They can't be told apart by eye. The fold share's measure (`tools/measure/sea/foam.cs`) and the frame's GPU time were not
taken: with the square changing nothing it isn't worth a Unity run.

## The side finding: a step in steepness at 3.5 m

The measure printed one more thing: how steep the sea is an octave of wavelength on each side of 3.5 m. The small waves
are given an equal slope variance in every octave (0.85 of Cox and Munk's whole, over their 7.3 octaves); the bank's
octave just above 3.5 m has much less:

| strength | the small waves, an octave | the bank just above 3.5 m, an octave | step |
|---|---|---|---|
| 2 | 51e-4 | 29e-4 | 1.8 x |
| 3 | 81e-4 | 37e-4 | 2.2 x |
| 4 | 123e-4 | 48e-4 | 2.5 x |
| 5.05 | 174e-4 | 74e-4 | 2.3 x |

So the sea is two to two and a half times smoother per octave just above 3.5 m than just below it, and the bank's whole
slope variance (224e-4 at a gale) is a quarter of the small waves' (896e-4). That is not waves left out of the drawing but
the bank's own spectrum: its energy falls as x^2.2 below the peak, so its slope an octave is nearly flat and lower than
the small waves'. A wave's back in a gale may lack chop for this reason, not the one the issue named.

A second trial square shows what filling the step would do: from 3.5 m it carries the small waves' slope an octave on,
tapering to nothing at 40 m, less what the bank already draws (97e-4 of slope variance at strength 4). Folding goes from
1.14% to 2.60% and slopes over 30 degrees from 0.22% to 0.78%; the pictures differ by 3 to 5.5 grey levels: more broken
water on the backs, and folds (foam) along the mid waves' crests.

![a gale from 30 m up, without (left) and with (right) the top-up square](wind4-up30-topup.png)

Whether that reads more like a gale than today's sea, these pictures can't say: they are flat-lit sketches without the
game's light, foam texture, spray or the small waves' other two squares at full detail. It doubles the foam, which
`SeaFoam` and the whitecap tuning were set against. If the curator wants it tried, it is a Unity question: a fourth
`SmallWaves` square (160 m, 256 x 256, one more layer of the FFT's texture array, about a third more of its cost) whose
strength is the top-up above (the small waves' slope an octave carried on from 3.5 m to nothing at 40 m, less the bank's),
its slopes added to the shader's and its squeeze to the foam's, held in a gale beside a photograph, with the foam's
measure and the frame's GPU time before and after. Boats still float on the 64 (D3).

## For the curator

- **#1102: don't.** Under 5% of the slope between 3.5 m and the peak is left out (0 to 2.7% at seed 1; the gale's mean
  over five seeds is 4.6%, its worst 7.5%), and those waves are 0.5% of the slope that is drawn. A square of them changes
  the picture by one grey level.
- **New idea, needs Unity to tell:** the step at 3.5 m (the small waves 1.8 to 2.5 times steeper an octave than the bank's
  mid waves). A top-up square is the cheap way to try it; it doubles the folding.
