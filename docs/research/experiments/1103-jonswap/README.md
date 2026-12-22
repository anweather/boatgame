# #1103: does JONSWAP read better than our hand-shaped spectrum?

**Verdict: don't** (keep the game's shape). At the same height, peak and spread of ways, JONSWAP gives the same sets,
lulls, crest lengths, highest waves and foam within the scatter between seeds; it differs in one way, a steeper storm,
which the knobs the sea already has can give. No reference photographs were in reach here, so "reads more like the
photos" could not be judged against them; on the numbers and the pictures it is not a clear gain.

## The question

`SeaWaves.WindSea` gives each bank wave the energy x^2.2 below the peak and exp(-(x-1)^2/0.09) above it (x a wave's length
over the peak's), times a cosine spread round the wind. Would JONSWAP (the North Sea's measured spectrum, with its peak
sharpened by gamma 3.3) look or float any different at the same height and peak?

## What was built

`core/Experiments/E1103/`, a console program reading the core only (`World.csproj`, SeaLook's `StormSea.cs` and
`Measure.cs` compiled in as they are). `StormSeaTrial.cs` is `StormSea.Energies` copied with one change: the shape over
wavelength is a choice, the game's or JONSWAP's. A bank wave stands for a slice of log wavelength, so its JONSWAP energy
is omega S(omega), which in x is x^2 exp(-1.25 x^2) gamma^r with r = exp(-(x^-1/2 - 1)^2 / (2 sigma^2)), sigma 0.07 on the
long side of the peak and 0.09 on the short. Height, peak length (`SeaHs`, `SeaLength`), the spread of ways, the storm's
sets and the crests' sharpness rule stay the game's. The copy at the game's shape is the game's sea to the bit: 36 seas out
of 36 (strengths 0.5 to 6, seeds 1 to 4) give the same energies bit for bit.

```sh
dotnet run --project core/Experiments/E1103 -c Release -- measure <dir>
dotnet run --project core/Experiments/E1103 -c Release -- pictures <dir>
```

The pictures are drawn by the same small rasteriser as #1102 (the 64 Gerstner sums, an overcast sky through Fresnel, the
small waves' first square, foam where the surface folds), the two shapes on the same seed, clock and view. All the numbers
are in `numbers.txt` beside this file.

![the two shapes, each scaled to the same total](shapes.svg)

JONSWAP's peak is a narrow spike (gamma) with broader shoulders on both sides; ours is a wide hump that stops sharply on
the long side.

## What was measured

Seed 1, ours | JONSWAP (SeaLook's `Measure`: a 512 m square at 1 m, and four buoys for 30 minutes each):

| strength | Q | slopes over 30 deg | folding (foam) | crests, wavelengths | highest / highest third | steepest H/L | waves a set | lull waves |
|---|---|---|---|---|---|---|---|---|
| 2 | 2.07, 1.85 | 0.0%, 0.0% | 0.5%, 0.5% | 2.0, 2.0 | 1.46, 1.44 | 0.097, 0.097 | 4.6, 4.4 | 5.1, 4.9 |
| 3 | 1.85, 1.64 | 0.0%, 0.1% | 0.7%, 0.7% | 0.8, 0.7 | 1.66, 1.77 | 0.113, 0.122 | 2.1, 2.2 | 2.3, 2.4 |
| 4 | 1.72, 1.57 | 0.3%, 0.4% | 1.3%, 1.3% | 0.8, 0.8 | 1.93, 1.93 | 0.155, 0.170 | 2.6, 2.6 | 3.1, 3.0 |
| 5.05 | 1.34, 1.02 | 1.6%, 4.8% | 1.7%, 1.8% | 2.7, 2.6 | 1.83, 1.78 | 0.214, 0.211 | 5.4, 5.2 | 5.9, 5.6 |

Over seeds 1 to 3 the same: folding, crests, sets and lulls within 0.1 to 0.3 of each other at every strength; slopes
over 30 degrees 0.2% against 0.4% in a gale and 1.2% against 3.9% in the great storm. The drawn waves' energy moves a
little off the peak (in a gale 57% within 0.7 to 1.4 of the peak's length against 55%, over 1.4 of it 2% against 7%).

What differs, and why: JONSWAP has more energy in the waves far shorter than the peak (its tail is x^2 against our x^2.2,
1.7 times ours at a tenth of the peak's length) and some on the long side where ours has almost none. The crests'
sharpness (Q) is set to make the same chop from the sum, so it falls 10 to 25%; but in the great storm the extra short
waves are 14 to 30 m long and steep, and the share of the sea steeper than 30 degrees triples.

![a gale from 30 m up, ours (left) and JONSWAP (right)](wind4-up30.png)

![the great storm from the deck, ours (left) and JONSWAP (right)](wind5_05-deck.png)

![the great storm from 30 m up, ours (left) and JONSWAP (right)](wind5_05-up30.png)

The pictures differ by 4.5 to 14.6 grey levels on average, nearly all of it the same waves at slightly different heights
(the bank's phases are shared). By eye: the same sea; JONSWAP's storm is a little crisper on the waves' backs and its
long crests a little cleaner. Neither looks more like a storm in these flat-lit sketches.

## For the curator

- **#1103: don't.** The shape between the height and the peak barely shows: sets, lulls, crests and foam are the same
  within the seeds' scatter. The one real difference, three times the steep faces in the great storm, is a look the sea's
  own knobs (`--width`, `--q`, the storm's sharpness) already reach, without touching the sums every boat rides.
- If someone has gale and storm photographs for SeaLook's look bench, the same comparison against them would settle the
  "reads like the photos" half; it needs the bench in a browser with the photos, not Unity.
