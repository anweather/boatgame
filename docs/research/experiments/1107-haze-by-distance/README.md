# #1107: the air's colour by distance

**The question:** does the air's real light over distance (Hillaire's aerial perspective: the light the air scatters
in and what it lets through, coloured, toward the sun and away) differ visibly from our haze for land 1 to 30 km off?
Our haze draws a shape toward the far haze's colour on its bearing by one grey `Air.Seen(d)`.

**Verdict: needs Unity to tell, and the outside half says it is worth it.** The two differ by far more than the
issue's 6 of 255 at island distances. In clear air the real air turns a hillside blue first: 20 to 45 off from 3 km
out, at every sun and bearing. In damp air most of the difference is the far colour itself, and the rest is toward a
low sun. Whether the bluer hills look better with our islands, lighting and tonemap is a question for Unity and the
user's photographs.

## What was built

`core/Experiments/E1107/` (run: `dotnet run -c Release --project core/Experiments/E1107 -- <folder>`).
`AtmosphereTrial.cs` is `Atmosphere.cs`'s air copied, with its Mie haze thickened by a factor. Its tables are
remade for that air, and it has a march that stops at a hillside. At a factor of 1 it gives `Atmosphere.Sky`'s numbers
exactly (checked at the top of `measure.txt`).

- **The hillside:** grey-green (albedo 0.08, 0.11, 0.05), 100 m up, facing the eye and tilted 35 degrees up. It is
  lit the game's way: the sun through the air at sea level, times `Sky.SunWarmth`, times 1.25, plus the ambient
  light from the sky's sum in `Sky.Air`. The same lit colour is used on both sides.
- **The game:** `Air.Of(Air.Clear, ...)` with the humidity, then `Seen(d)`, used to blend toward the far haze's colour
  on that bearing. That colour is `Atmosphere.Sky` just over the line (`FarHaze.OverTheLine`) through the sky's gain.
- **The marched air:** `land x through(d) + light added(d)`, the added light through the same gain, so at a great
  distance both sides end on the same colour.
- **Thickness matched:** dry air (humidity 0.2, the game's reach 60 km) and damp air (0.9, 18 km). In each the Mie
  haze is thickened until the light let through 10 km of air, by brightness, is what `Air.Seen` gives: 0.80 times
  for dry air and 9.56 times for damp.
- **Suns:** noon, golden hour (6 degrees) and sunset (0.5 degrees). **Bearings:** toward the sun, across it and away.

## What was measured

The worst channel off, of 255, over 1, 3, 10 and 30 km and the three bearings (the full table is in `measure.txt`):

| air | noon | golden hour | sunset |
|---|---|---|---|
| dry (reach 60 km) | 46 | 31 | 51 |
| damp (reach 18 km) | 55 | 94 | 144 |

Examples (sRGB, the game, then the marched air):

- Dry, noon, across: 1 km 79,98,85 vs 76,98,94; 3 km 89,109,100 vs 83,109,121; **10 km 115,136,137 vs
  101,136,175**; 30 km 156,181,193 vs 135,181,237. The green and the brightness match. The blue does not: real air
  adds blue long before it whitens, so a far hill goes bluer than the sky at the line behind it. The game's haze
  only ever goes toward that paler line colour.
- Dry, golden hour, away from the sun, 10 km: 122,109,78 vs 105,110,101. The game's hill goes golden like the
  horizon behind it. In the marched air it stays a cool grey-blue.
- Dry, sunset, toward the sun, 1 to 3 km: 145,67,31 vs 103,53,35 and 232,102,40 vs 181,83,48. The game brightens a
  near hill toward the sun's glow faster than the real air does.

**How much is the far colour and how much the distance:** the last column of `measure.txt` swaps in the game's far
colour on the marched side. In dry air that changes nothing (37 to 45 off at 10 to 30 km), so the difference there
is all in how the colour builds with distance. In damp air it drops to 3 to 17 off, except toward a low sun (13 to
45). So in damp air the bigger part is that the game's far colour comes from clean air, while the hazy horizon would
be greyer.

**Pictures:**

- `haze-strips-dry.png`, `haze-strips-damp.png`: for each sun and bearing, a strip from 0.5 to 40 km (log), the game
  above and the marched air below, with the far haze's colour at the right. In dry air at noon the lower strip goes
  plainly blue by 3 km, and the upper one goes pale.
- `haze-island-golden-hour-dry.png`, `-damp.png`: a drawn hill 5 and 15 km off at golden hour, toward the sun and
  away, the game on the left and the marched air on the right. It is a drawing over a marched sky, not the home
  island in Unity.

**Honest limits:**

- No tonemap. Toward a low sun the sky and the near hills clip to white or yellow, so the toward-the-sun numbers
  (and the 94 and 144) are partly clipping.
- The game draws its sky (gain 14) about 14 / pi = 4.5 times brighter against its sun-lit ground than physics would,
  so the added light here is that much stronger against the land than in the real air. Both sides use the same gain, so the
  comparison is fair to the game, but the blue tint near a hill is a strength set by art, not physics.
- No clouds, cloud shadows or weather's murk. The photograph comparison the issue asks for was not made here: there
  were no photographs at hand and no Unity picture of the home island.

## What a Unity builder would do

1. Two pictures with `tools/views/sky.mjs`'s set-up: the home island from 5 and 15 km at golden hour, toward the sun
   and away, in clear air. Today's haze against a cheap per-channel version, in which `AirSeen` becomes
   `exp(-d * extinction_rgb)`. Its blue reach would be shorter than its red, matched in brightness to today's reach,
   and the shape would go toward an added colour that is bluer near and the far haze's colour far. Set them beside
   the user's photographs of hazy islands at low sun.
2. If the user takes it, the full version is Hillaire's aerial-perspective table: a small 3D volume over the view,
   for example 32 by 32 by 32 to 32 km, filled from `Atmosphere`'s sums with the weather's Mie thickening, read by
   `Aired`. The far haze ring is kept as its far slice, so the seam with the sky holds (F25's 6 of 255).
