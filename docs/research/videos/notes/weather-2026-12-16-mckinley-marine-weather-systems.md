# Weather: "Marine Weather Fundamentals" (Ken McKinley, Cruising Club of America)

- **Link:** https://youtu.be/XEBzNN7_ZBw
- **Channel:** Cruising Club of America (1k followers), the bluewater sailors' club; the speaker is Ken McKinley, a
  meteorologist at Locus Weather who routes yachts and ships for a living, teaches marine weather to professional
  mariners and briefs the Newport Bermuda and Marion Bermuda races. No note had read this channel or any
  meteorologist talking to sailors.
- **Numbers:** 4,475 views, 59 likes (1.3%), 1 comment; 1:29:52; 2020-03-20.
- **Why this one:** the curator named the theme for the user's ruling of today (storms become moving discs of rain a
  crew sees coming and steers round; weather "is just effectively a disc that spans parts of the world"), and asked
  for a video on how real weather sits and moves as systems a sailor can plan around. Searches: "squall line mesoscale
  convective system explained meteorology", "trade wind showers sailing reading clouds", "cold front structure speed
  explained meteorologist", "Microsoft Flight Simulator live weather how it works", "weather for sailors fronts
  depressions squalls ocean passage", "Lee Chesneau marine weather squalls", "single cell multicell squall line
  supercell lifecycle lecture". The flight-simulator results were settings tutorials, not how the weather is built;
  the TV stations' squall-line clips are a minute or two with no numbers. First read was Ardent Training's "How
  Pressure Systems Work (Day Skipper)" (fUGo2-Y86UY, 39k views, 2.8%): a clean walk through a front's passage from
  the deck in seven positions, but no sizes, speeds or lifetimes at all, so it is used here only where it says the
  same thing from the deck. McKinley's is the one talk found by a working marine meteorologist that gives the scales
  of weather (how big, how long) and the rules for how systems move, to sailors. Few views, a long room talk, but
  the most qualified speaker of anything found. Left for later: "Offshore Weather Routing 101" (Be The Captain,
  MfeWGROLU8s, 1.5M views, routing tools and waves), "Every THREATENING Thunderstorm Type Explained" (_jQUJgKbC5o,
  29k, single cell to supercell), "METR2023 Lecture 22, Mesoscale Convective Systems" (j3X_50g29wU), Chris Tibbs on the
  trade winds for the ARC (r1IDZvCa-gk).
- **Tags:** weather-systems, storm-signs, pressure-glass

## What it teaches

- **Four scales of weather (37:58 to 39:50).** Microscale: a kilometre or less, minutes to an hour: one thunderstorm
  cell, a gust, a waterspout ("are you gonna be worried about those on your boat? yep"). Mesoscale: squall lines and
  mesoscale convective complexes, lasting several hours. Synoptic (the weather map's): highs, lows, fronts, hundreds
  of kilometres across, days long, followed across an ocean. Planetary: the semi-permanent oceanic highs and the jet
  stream's long waves, thousands of kilometres, weeks. Each scale sits inside the one above it.
- **The world's belts (32:30 to 37:50).** The three-cell model: the doldrums at the Intertropical Convergence Zone,
  the trade winds ("the most consistent of all winds"), the horse latitudes under the subtropical highs, the
  westerlies and their lows. In the real averages the highs are cells over the oceans, not a belt, and the
  convergence zone moves north and south with the seasons.
- **A front is the leading edge of an air mass (40:02 to 41:30).** Cold front: dense air wedging under, forcing the
  warm air up; showers and thunderstorms in a band along it, the more violent the bigger the contrast. Warm front: warm
  air riding gently up over the cold; large areas of steady rain from layered cloud.
- **The warm front's cloud sequence, the sailor's best sign (43:06 to 44:15).** "One of the most reliable weather
  indicators you can observe without instruments": high thin cirrus (mackerel sky, mares' tails), then the layer
  lowering and thickening (cirrostratus, altostratus, nimbostratus), then the rain.
- **Occlusion and stationary fronts (44:20 to 46:30).** The cold front moves faster, catches the warm front and lifts
  the warm air off the surface: heavy rain at first, then lighter. A stationary front is a boundary that has stopped:
  overcast and some rain, and if it sits for days the rain adds up.
- **A low's life (46:37 to 50:30).** Born as a kink on a stationary front, it winds up with a warm front east and a
  cold front south-south-west; the warm sector narrows as the cold front swings round; it weakens after occluding,
  or a new low forms at the triple point. The fronts lie in troughs: "a sudden shift in wind direction" as one
  passes.
- **How lows move (51:27 to 52:20, 78:00 to 79:30).** Steered by the upper winds. Rule of thumb: a surface low moves
  along the 500 mb wind at a third to a half of its speed (100 knots aloft, the low goes 33 to 50 knots). Its track
  lies 300 to 600 nautical miles poleward of the 5,640 m height line; zonal flow sends lows west to east and keeps
  them mild, a wavy (meridional) flow sends them poleward and deepens them, a blocking high stops them for days.
- **From the deck, a front's passage (Ardent Training, 8:02 to 13:40).** Ahead of the warm front: very high cloud,
  the barometer falling steadily, the wind veering a little and rising. Nearer: cloud lower and thicker, rain steady
  and heavier, the barometer still falling. In the warm sector: low cloud and drizzle, "really poor visibility, not
  a great time to be undertaking tough pilotage", the barometer steady, the wind steady. The cold front: towering
  clouds, squalls, heavy rain, the wind veering again, the barometer shooting up. Behind it: clear air, very good
  visibility, lingering squalls with fierce gusts, then strong gusty wind in the cold air.

## Against ours

- **Ahead: the weather is systems, as the talk draws them.** Ours already has every synoptic piece he names, from the
  seed: lows and highs drifting the steering way, each low dragging a warm front ahead and a cold front behind with a
  warm sector between, cells born on the cold front and in the sector, lows that deepen and fill (`WeatherCells`,
  ADR 0011), and the belts beneath (trade and return belts, the great winds at the edges: `WindBelts`). His "the
  systems follow the steering" is our `WeatherCells.Steering` and `SystemSpeed`.
- **Level: the warm front's cloud sequence.** His most reliable sign is ours in the same order: cirrus from 22 to
  28 km ahead of the warm front, the high veil from 14, the mid veil from 9, the rain sheet within 3.5 km
  (`WeatherCells.At`'s bands), and the storms' own signs repeat it (cirrus, high veil, grey veil, towers).
- **Level: the wind shifts at the fronts.** Our fronts lie in troughs of the pressure (`Pressure`: `Trough(dw)`,
  `Trough(dc)`), so the wind from the pressure kinks as each passes, and the cold front adds a 9 m/s squall across
  its line (`Wind`'s `squalls`), about a 90 degree veer: his "sudden shift". The warm front raises the wind by up to
  70% (`rise`).
- **Level, by choice: the scales are squeezed.** His synoptic scale is hundreds of kilometres and days; ours puts a
  low's whole life in about 2.5 hours (`LowLife` 9,000 s, times 0.85 to 1.15), its fronts 70 km long
  (`FrontLength`), a high 50 to 70 km in radius. D11 chose "quick, not hyper-real", and the user's ruling keeps
  that: what a crew must see coming fits in a sailing hour. The speed is real: `SystemSpeed` 20 m/s (39 knots) is
  inside his rule's 33 to 50 knots. His microscale is where our storm discs sit, at real size (an 8 km site, a 5.2 km
  cloud radius), but a real cell rains on a place 10 to 30 minutes against our 4.
- **Behind, unchecked: does a front's passage over a place give the sailor's sequence?** Nobody has walked a place
  through one of our lows and read off what a crew would feel minute by minute: whether the wind veers steadily ahead
  of the warm front, holds steady in the sector, veers hard at the cold front; whether the pressure falls, holds,
  then jumps (our `Pressure` is a low's well plus a trough at each front, so it may dip and recover at each front
  instead); whether the warm sector's "really poor visibility" exists (our see-far comes from fog and haze only,
  `Fog.SeeFar`, so a warm sector under stratus still sees 30 km); whether the air behind the cold front clears with
  showers and gusts left in it (ours clears, `clearTo`, and has no cells behind the cold front). This is the band
  half of the user's ruling, and the builder's note on fronts as bands needs it measured first. Experiment #1284.
- **Behind: no barometer.** Both talks lean on the glass: falling steadily ahead of a warm front, steady in the
  sector, shooting up behind the cold front, the one sign that works at night and in fog, when the sky's sequence
  can't be seen. The design report planned one ("the boat's barometer reads the same field",
  `docs/design/reports/Realistic sky and weather.md`, phase 5) and asked for a paper prototype on reading a front's
  cloud and a barometer in time; neither was made. A glass is a thing a hand holds (D7), and could be found, as the
  compass is (ADR 0016). Experiment #1285.
- **Behind, not filed: the low never occludes, no stationary fronts.** Our fronts stand at fixed angles from the low
  (`WarmAngle` 55, `ColdAngle` 125), so the warm sector never narrows over a low's life, and no front ever stops.
  A stationary front (a band of overcast and rain lying still for hours) would be a band a crew must cross or skirt:
  it is in the table below for the builder's note rather than filed.
- **Not for us: the 500 mb chart, weather maps and routing.** Our crews read the sky and the sea, not charts; his
  storm-track rules are what our steering way already does. Also not for us: the southern hemisphere's turning (our
  world is one hemisphere's), the atmospheric river.

## Experiments

- #1284: does a front's passage over a fixed place give the sailor's sequence (the wind veering steadily, steady in
  the sector, hard at the cold front; the pressure falling, holding, jumping; the warm sector murky; showers and gusts
  behind), measured in the core along a line through one of our lows? (S, outside)
- #1285: would a weather glass a crew can find and hold (its level the pressure where they are) let them call a
  front's passage at night or in fog, where now nothing but the sky tells them? (S, a paper play first)

## For the weather-as-discs note

Real sizes, speeds, lifetimes and looks, for the builder of the storm discs and of the note on calms, fog and fronts
as discs or bands. **V** is from the talk (or Ardent's, marked A), **R** from standard meteorology (textbooks, the
squall notes' sailors, the design study `docs/design/research_notes/Realistic sky and weather/maritime_weather.md`),
not from the video. "Ours" is today's, before the discs.

| System | Shape | Size across | Moves at | Lasts (over a place / its whole life) | What it looks like coming | Ours today |
|---|---|---|---|---|---|---|
| Gust, waterspout (microscale) | point, disc | under 1 km (V) | with the wind | minutes to an hour (V) | a dark cat's-paw on the water; a funnel under a dark base | gusts are seeded waves (`WindGusts`); no spouts |
| Trade-wind shower | disc, often in lines along the wind | rain shaft 1 to 5 km; cloud 2 to 8 km (R) | with the trade, 6 to 10 m/s (R) | over a place 5 to 15 min; life 20 to 45 min (R) | a heaped cloud with a grey streaked shaft under it, a darker band of water ahead; clear blue between | the showers around home (`ShowerMost` 0.27) at storm sites; no streets of them |
| Squall, one thunderstorm cell | disc, its gust front a bow on the leading side | rain core 3 to 10 km; anvil 10 to 30 km downwind (R) | with the mean wind, 5 to 15 m/s (R) | over a place 10 to 30 min (R; the squall note's sailors: 10 to 30 min); life 30 to 60 min (R) | a tower, flat dark base, rain curtain or virga under it; the shelf cloud and the line on the water 1 to 10 minutes before (squall note) | storm sites 8 km apart, cloud radius 5.2 km, drift 4 to 6 m/s, 4 min overhead, 15 min of signs; front cells radius 8 to 12 km, life 30 to 40 min |
| Multicell cluster | blob of cells, new ones on its upwind or right flank | 20 to 50 km (R) | 5 to 15 m/s, often veering right of the wind (R) | hours; each cell 30 to 60 min (R) | several towers at different ages: hard new billows, soft old anvils | none (one storm a site) |
| Squall line (mesoscale) | long band, a sharp leading edge, wide trailing rain | 100 to 1,000 km long; 10 to 20 km of heavy rain, then 50 to 150 km of lighter (R) | 10 to 20 m/s, faster than the wind (R) | several hours (V); passes a place in 1 to 3 h (R) | a low black arc of shelf cloud across the whole horizon, lightning along it, a wind shift and a pressure jump as it passes | the cold front's squall band (about 2.5 km, a 9 m/s squall), showers only |
| Cold front | long narrow band | 1,000s of km long; rain band 20 to 100 km wide, the squall line in it 2 to 5 km (R) | 8 to 15 m/s, about twice the warm front (V: faster; R: the numbers) | rain 1 to 3 h over a place (R) | towers and squalls, the wind veering hard, the glass shooting up (A); then cold clear air, very good visibility, lingering squalls and gusts (A) | 70 km long, squall band about 2.5 km, a trough and a veer; clears behind, no showers there |
| Warm front | wide band, its cloud far ahead | cloud shield 500 to 1,000 km ahead; rain band 100 to 300 km (R) | 4 to 8 m/s (R) | cirrus a day or more before the rain; rain several hours (R) | cirrus, mackerel sky, mares' tails, then cloud lowering and thickening, then steady rain (V); the glass falling, the wind veering a little (A) | cirrus 22 to 28 km ahead, rain within 3.5 km, a trough, the wind up to 70% stronger |
| Warm sector | wedge between the fronts | hundreds of km (R) | with its low | hours to a day (R) | low cloud and drizzle, very poor visibility; steady glass and wind (A) | stratus and overcast, humidity 0.88; see-far not reduced |
| Stationary front | still band | 1,000s of km long, 100 to 300 km of cloud (R) | still, or drifting under 2 m/s (R) | hours to days (V) | overcast and on-off rain that adds up (V) | none |
| Mid-latitude low (synoptic) | disc with two bands trailing | 1,000 to 2,000 km (V: hundreds of km) | a third to a half of the wind aloft (V): 8 to 25 m/s | days (V); 3 to 7 days (R) | the warm front's sequence first | `SystemSpeed` 20 m/s, life about 2.5 h, wind well 40 km |
| Subtropical high (planetary) | huge still disc | 2,000 to 5,000 km (V: thousands) | near still (R) | weeks (V), semi-permanent | blue sky, small fair cumulus, steady wind in strength and way (A) | highs 50 to 70 km radius, drifting with the lows |
| Doldrums (ITCZ) | wide band round the world | 200 to 500 km (R) | moves north and south with the seasons (V) | always somewhere; a sailing boat crosses in 1 to 3 days (R) | calms broken by squalls and heavy showers, heaped towers in lines | calm sites 9 km apart, 4 to 8 min; the belts' slack 1.5 km each side of an edge |
| Calm patch at sea | disc or strip | 1 to 20 km (R) | with the light air, barely (R) | 30 min to hours (R); after a squall, minutes to an hour (R) | glassy water, flat; often behind a squall or under a dying anvil | `Calm`: a site's ground 6.5 to 8.6 km, still, 4 to 8 min, signs 4 min ahead |
| Sea fog bank (advection) | blob or long bank | 10 to 100s of km (R) | drifts with the wind, a few m/s; lifts above about 7 m/s (R) | hours to days (R) | a low grey wall on the water, its top flat, masts above it sometimes | `Fog`: banks of 3.6 km radius, drift at 0.4 of the wind, 3 to 10 min, gone above 7 to 10 m/s |
| Tropical wave | long north-south trough, showers behind its axis | wave 2,000 to 2,500 km (R) | westward 5 to 8 m/s (R) | passes a place in 1 to 2 days (R) | the trade veering, then showers and towers | none |
| Tropical cyclone | disc with spiral bands, an eye | 200 to 1,000 km; eye 20 to 60 km (R) | 3 to 8 m/s, curving poleward (R) | over a place a day or two; life 1 to 2 weeks (R) | a long swell days ahead, cirrus streaming from one point, the glass falling faster and faster (design study) | none (the great storms are its stand-in) |

What it says for the discs: the user's ruling matches the real ladder. Weather is discs inside bands inside
bigger discs, each scale bigger, slower to change and longer-lived than the one below: showers and cells (a few km,
half an hour) ride inside fronts and squall lines (bands tens of km wide, hours), which ride round lows and highs
(discs hundreds to thousands of km, days to weeks). The cell's size against its strength holds too: a shower 1 to 5
km, a single storm 3 to 10, a cluster 20 to 50, a line hundreds long. Squeezed by D11's ratio (a low's days into
about 2.5 hours), each scale keeps its order.
