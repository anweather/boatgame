# #1284: what a crew feels as a front passes

**The question:** does one of our lows, passing over a fixed place, give the sequence a sailor reads from the deck?
Ahead of the warm front the wind veering a little and rising and the pressure falling steadily; in the warm sector the
wind and pressure steady, low cloud, drizzle and poor visibility; at the cold front towers, a squall, the wind veering
hard and the pressure jumping up; behind it clear air, very good visibility, lingering showers and gusts. Or does ours
differ where a crew would notice?

**Verdict: the low itself mostly matches; what the crew feels does not.** The low's own sums give the textbook
order. The pressure falls steadily ahead of the warm front and stops falling at it. It holds through the warm sector,
is lowest right at the cold front and then jumps 8 to 10 hPa in ten minutes. The wind veers at each front, about 70
degrees at the warm front and 80 at the cold front. The warm front's cloud comes in the right order: cirrus, then the
high veil, the grey veil, then rain.

The worry that the troughs would make the pressure dip and recover at each front holds only at the cold front, and
there the dip is what a real barograph shows too: lowest at the front, then the jump. At the warm front the fall just
stops. Nothing recovers.

But four things a crew would notice differ or are missing:

1. **The wind belts take the wind back between the fronts.** The felt wind follows the low only within a few km of a
   front. In the warm sector it is within 30 degrees of the low's own wind in 16% of the rows, and behind the cold
   front in 5%. So the crew feels a sharp veer at each front that swings back to the belt's way within 2 to 4 minutes.
   Behind the cold front the wind backs about 100 degrees and falls to 3.7 m/s, where it should blow fresh and gusty
   from its new way. There is also a 4-minute blow at the warm front (11 m/s against 5 before and 7 after) that the
   textbook does not have.
2. **The warm sector is not murky.** The low stratus is there (0.62), but there is no drizzle (rain sheet 0.00). Fog
   and haze leave the warm sector alone, so you see 30 km by `Fog.SeeFar`. The drawn air sees 54 km, which is the
   farthest the dampest air (humidity 1) can cut it to. Fog behaves the wrong way round: it lies in 2% of the warm
   sector's rows and in 20% of the rows just behind the cold front. Fog comes wherever the wind falls light, and
   behind the cold front the belts make it light.
3. **The cold front brings no towers and no rain.** A storm of 0.35 or more was there in 0 of 102 rows at the cold
   front, the rain sheet was 0.00 and the tops 0.17. The squall is in the wind only: 11.6 m/s and the most spread of
   any stage. This is #1293's finding again.
4. **Behind the cold front, no showers and no gusts.** The clearing is right: the low's own cloud is all gone and the
   air sees 118 to 132 km. But a storm was there in 1 of 513 rows, and the wind spread across 1.5 km (the closest
   thing to gusts in the sums) is the smallest of any stage, 2.2 m/s.

Two smaller ones:

- **The first sign is drowned.** The storms on their own schedule fill the sky with their own cirrus. 97% of the rows
  more than 30 km ahead of the warm front already had cirrus over 0.5, so the warm front's cirrus does not stand out
  as the thing to read.
- **The rain ahead of the warm front is short.** It falls only in its last 3.5 km (about 4 minutes) of a 22 km
  cloud shield. The textbook rain belt is a third of the shield.

Not measured, because the game has nothing to measure: the warmth (`Warmth` reads latitude, hour and cloud, never a
front, so the warm sector is not warmer and the air behind the cold front is not colder).

## Beside the textbook

The textbook passage in seven positions (Ardent Training's whiteboard, and McKinley's warm-front cloud sequence). The
directions are for seed 1, whose lows move toward 293 degrees. For a low moving that way, the textbook wind would
blow from about 340 ahead of the warm front, about 70 in the warm sector and about 160 behind the cold front.

| position | textbook | ours (the low's own) | ours (felt) | mark |
|---|---|---|---|---|
| 1. far ahead | first cirrus, the barometer starting to fall | cirrus from 22 km ahead (about 22 minutes before the front); own pressure −1.2 hPa per 10 min | cirrus already everywhere from the storms' own signs; felt pressure rising (+0.5), from the high ahead | **differs** (the first sign drowned) |
| 2. the cloud thickens | the high veil, a halo, the grey veil; the pressure falling steadily; the wind rising | high from 14 km, grey from 9 km, in order; −5.9 hPa per 10 min, steady; own wind 1.2 rising to 5.6 m/s, from about 25 | −5.7 hPa per 10 min; 5.3 m/s | **matches** (squeezed) |
| 3. just ahead | long steady rain, poor visibility | rain sheet only in the last 3.5 km; the air sees 1.2 km in it | as own | **differs** (the rain belt is a sixth of the shield, not a third) |
| 4. the warm front passes | rain eases, the wind veers, the barometer stops falling | veers +61 to +72; the fall stops (about 1 hPa in the next 10 min, lowest within 10 min after) | veers +38, with a 4-minute blow to 11 m/s | **matches**, but the blow **differs** |
| 5. warm sector | wind and pressure steady; stratus, drizzle, poor visibility, fog | pressure −0.6 per 10 min; wind steady (−16 over 31 min) from about 90; stratus 0.62; no drizzle; the air sees 55 km | the wind swings back to the belts (median from 36 against the low's 107); 2% of rows foggy | **differs** (wind not steady, no murk) and **missing** (drizzle) |
| 6. the cold front passes | towers, a squall, heavy rain; the wind veers hard; the pressure jumps | lowest at the front, then +8 to +10 hPa in 10 min; veers +71 to +89; low tops 0.17, no rain | 11.6 m/s, spread 8.3; no storm in 102 rows | **matches** (pressure, veer, squall) and **missing** (towers, rain) |
| 7. behind | clear, very good visibility; showers, gusts; the barometer rising | clear; the air sees 132 km; +5 hPa per 10 min; own wind holds at about 140 to 210 | the wind backs to the belts and falls to 3.7 m/s; no showers (1 of 513 rows); the least spread; fog in 20% of rows | **matches** (clear, rising) and **missing** (showers, gusts); fog **differs** |

## What a band needs (for the fronts-as-bands note)

What the textbook wants from the bands, and what ours lacks:

- **The wind's way should hold across a band and between bands:** the belts should give way to the low across the
  whole warm sector and for some km behind the cold front, not only on the fronts' lines (`WindBelts.Blown`'s `front`
  share, which today is `Band(dw, 9, 6, -0.5, -3)` and `Band(dc, 6, 3, -3, -6)` km wide).
- **No blow on the warm front:** the wind should rise steadily over the 30 km ahead (`rise`, today a band 0.5 to 6 km
  ahead that multiplies the wind by up to 1.7).
- **A murky warm sector:** drizzle under the stratus, a haze that cuts the view to a few km (the air's reach, or
  `Fog`'s haze, keyed to the sector), and the fog moved off the cold air behind the cold front and onto the warm
  sector.
- **The cold front's band needs rain and towers:** #1293's broken line of storms, or a short heavy shower band of its
  own.
- **A showery band behind the cold front,** 3 to 30 km back: scattered showers and a gusty wind from the new way.
- **A wider rain belt ahead of the warm front:** about a third of the cloud shield.
- **The warm front's cirrus should be the first cirrus a crew sees,** which needs the storms' own signs to keep out of
  the shield ahead of a front, or be told apart from it.

## What was built

Nothing in the game. `core/Experiments/E1284` is a console program that only reads the core:

- It finds seed 1's lows over 150,000 s of the weather near home. It keeps three deep ones (0.85 to 0.95) that are at
  full depth for at least 50 minutes and have no other low of 0.3 or more within 100 km. Minute 0 of each trace is the
  middle of that low's full depth.
- For each low it takes three places 15, 30 and 45 km to the right of its track: nine passages. The warm sector
  lasts 16 to 18, 36 to 38 and 53 to 59 minutes at those three distances.
- Every 30 s of the weather's time, from 70 minutes before to 60 after, it records:
  - the pressure: `WeatherCells.Pressure`, read by reflection and made readable as 1013 + 0.0001 times it, so a
    full low's well is 28 hPa;
  - the wind: `WeatherCells.Wind` felt, `Unbelted` broad, and the low's own pressure gradient turned as `Wind` turns
    it;
  - the cloud: `WeatherCells.At`, for the whole map and for the low alone;
  - how far you see: `Fog.SeeFar`, and the drawn air's reach (`Air.Of` as `WeatherHereNow` makes it);
  - where each front of that low is (`Geometry`, read by reflection).
- The stages go by that low's own fronts.

Run it with:

```sh
dotnet run -c Release --project core/Experiments/E1284 -- docs/research/experiments/1284-front-sequence
```

It takes about 30 s. It writes `numbers.md` (every table) and one `trace-low<n>-<km>km.csv` for each passage, a row
every 30 s.

## Caveats

- **The scale is the game's:** a passage takes an hour of play, not a day. The 28 hPa well is our own reading of
  the pressure's units, chosen so the numbers look familiar. The wind is what the game's sums give.
- **One seed, three lows:** they were chosen alone on purpose. In a busier part of the map the pressure is also bent
  by the next low and high (on average the felt pressure rises far ahead of the warm front, from the high ahead).
- **Gusts:** the weather's sums hold none at a place over time. The spread across 1.5 km is the nearest thing. The
  game's gusts (the start's gust, the storms' squalls) are not read here.

## What waits for Unity or players

Nothing in this answer needs Unity. Whether the felt wind's swing back to the belts after each front bothers a crew,
and whether the warm sector reads as murky enough once it is murkier, are questions for a playtest once the bands
exist.

## Files a Unity builder must compile

None. No game file changed. The program reads `WeatherCells.Pressure` and `WeatherCells.Geometry` by reflection, so
those private methods must keep their names and signatures if this is ever run again.
