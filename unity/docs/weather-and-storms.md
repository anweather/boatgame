# The weather, the storms and the pace

Code in `Assets/Boat/Scripts/Sky/` (the sea's side, `SeaWeatherFelt.cs` and `SeaOfWeatherAhead.cs`, in
`Assets/Boat/Scripts/Sea/`). How the weather works, with its numbers
for seed 1 (storm counts, gaps, sizes, the stormy seas, the home waters):
D11's "As built" sections, `docs/design/adr/0011-weather-is-systems-fronts-and-cells.md`.
This file says where things are and how to set and check them.

## The fronts and the wind (D11)

- `WeatherCells`: lows and highs drifting the steering way, the fronts each
  low drags, cells that build and shower on cold fronts and in warm sectors.
  The wind from the pressure is the wind where you are, and the sea follows
  it.
- **Who owns the weather's state (R32):** an evaluation of the weather (`WeatherCells.Now`, then `At`, `Wind`,
  `Storms.StormAt` on what it gathered) owns the buffer it is handed, a `WeatherCells.Systems`, until it is done reading
  it: one buffer, one evaluation at a time. Each caller keeps its own (the sky's, the weather ahead's, calm's, fog's, a
  test's), so evaluations on threads of their own each with its own buffer agree to the bit (`WeatherOwnersTests`, core).
  Hand it the pace you hold (`Now(seed, time, pace, around, into)`); the overload without one is the global
  `Pace.Settings` handed on, for the sky in play and old tests. The buffer's room is fixed (`Systems.MostLows` 48,
  `MostHighs` 48, `MostCells` 160): at play's radii, up to 150 km, it holds at most 21 lows, 30 highs and 63 cells
  (seed 1, three days, six places); what does not fit is left out and counted (`Systems.leftOut`), the start's low too
  (before R32 a full buffer threw on it, past about 1,000 km). `Storms`' statics are all `const` or `static readonly`:
  its settings (`WeatherSetting`, each slot set once under `WeatherKinds`' lock) and its signs; nothing in a storm's
  sums is kept between calls but in the buffer handed in.
- Since B50 the storms are `Storms`' (below): a cold front's towers shower and
  never storm (`Pace.StormShare` 0). The fronts' tracks still move each time
  a slot's low is born again (`Pace.TrackSpread`, B48).
- **The world wraps** (W02, `World`): everything here repeats every `World.Around` (240 km) east to west.
  The systems' slots lie on a grid square to the map (`GridEast` 120 km, two to a row around the world, by
  `GridNorth` 100 km) drifting the steering way; but the home waters keep the old grid (along and across the
  steering way, `HomeAlong` 100 by `HomeAcross` 120 km, `HomeJitter`): a system within `HomeKeep` (100 km) east
  or west of the home island is the old grid's, from there to `HomeFade` (120 km, the far side) the old grid's
  fades out and the wrapping grid's in (each low's depth and high's strength by its share), so the home
  waters' wind is as before W02 (`HomeWindTests`, the first hour at the dock and the wreck); the storms' sites (8 km, `Storms.SitesAround` 30 a row),
  the calms' and the fog banks' are wrapped by their column (`World.Column`), calm's and fog's spacing fitted
  to go whole times round (`World.Fit`: calm's 9 km is 8.89 km); distances to home and to the stormy seas go
  the short way across the seam (`World.Distance`). The sea's bank waves and the gusts go a whole number of
  crests round (`SeaWaves.AroundTheWorld`); the far swell, whose length and way wander, cannot (see W02's
  Unity part). `WorldWrapTests` (core).
- **The wind belts** (W16, `WindBelts`, from W14's study, `docs/design/studies/W14/README.md`): steady bands of wind
  lying east to west across the whole world, home too, in turn a trade belt (from 70 degrees, `beltTrade`) and a
  return belt (from 250, `beltReturn`), `beltKm` wide with a seeded wave in their edges (3 km each way, two to four
  times round), a slack of 1.5 km each side of an edge where the belt's wind falls to level 0.6. `WeatherCells.Wind`
  blends the belt's wind in (`Belted`: `beltShare` of the weather's own wind's place, falling to none as the storm
  there, `WeatherCells.StormAt`, goes from 0.1 to 0.5), after the calm has judged the weather's own wind (so the
  calms keep their places and times) and before the calm, the fog and the home waters scale it (so a calm still
  stills the belt). Every reader of the wind takes it: the wind ahead, the sky's wind here, the sea's memory of the
  wind, the breezes on top. A bench view's held weather has none. Seed 1's home lies in a return belt. `WindBeltsTests`
  (core): two machines get the same wind to the bit. The passages with it: `docs/design/studies/W16/README.md`.
- **The wind as a front goes by** (#1608, `FrontWind`): the belts give way to the weather's own wind from 9 km ahead of a
  warm front, all through the stretch between the fronts and for 30 km behind the cold one (gone by 36), wherever the
  low is about half as deep as a full one or more. The blow at the warm front (the wind times up to 1.7 for four
  minutes) is out; the wind rises evenly by up to 0.3 of itself over the 30 km ahead. Behind the cold front it is gusty
  (`Local.gusty`). None of it in the home waters, whose wind is as it was. The belts give way 29% of the open sea's
  hours (4.7% before), so a passage planned on the belts alone is wrong that often.
  The calms and the fogs, planned on a wind the blow was in, come about as often as before (344 calms and 981 fogs in 60 days
  at 17 places, seeds 1 and 2, for 341 and 1,000), and none moved at home. The fogs lost are those a storm's gust front
  would blow through (below).
- **A cold front's squall and its warning** (#1612, `FrontSqualls`, the kind `front-squalls`): the wind gets up at 8.2
  and 6.9 km ahead of the line, by `frontGetsUp` levels in all, never past `HarmsNoMast` (3.3: the core's raft under
  full sail lost no mast in six runs there, one in six at 3.4, five at 3.8), nor past 2.9 in a fog. It
  backs by 55 degrees too, from 6 km, since a hard wind has little room to rise. A calm stills it. Measured
  with #1285's crew (`core/Experiments/E1612`), 550 cold fronts: 2 pass with no change of the wind to feel until the last
  minute. By #1285's stricter rule, which gives a front nothing while a storm, a calm or a fog is at the crew, it is 15% in
  the dark and 16% in a fog, the middle one's notice 5 to 6 minutes. The backing is 10% of the stretch between the fronts,
  its last minutes; for the rest of it the wind keeps to the weather's own.
- **The weather here and now** (R04, `WeatherHereNow`, `Sky.Now`): the sky makes it and reaches into no one. Each
  half second, when it has worked out the weather here, it raises `Sky.Felt`; each frame, after the first trip's gust
  (`_SeaSquall`, `_SeaSquallWay`, its own globals), `Sky.Framed`. The sea takes its wind and its sea from them
  (`SeaWeatherFelt.cs`: `WeatherHere.Felt` and the first breeze on `Felt`, the gust and its memory of the wind,
  `Sky.PastAt`, on `Framed`, and the first breeze's `BREEZE` lines in the log); the birds take whether the hour is
  held (`Colony.hourStandsStill`). The rain's fall in the wind at the eye is asked of the sea through a face the sea
  fills (`Sky.RainFallHere`), and the sky puts it in `_RainFall`; the thunder is asked for by name (`Sounds.Once`,
  `Lightning.ThunderRumble`, `ThunderCrack`, made by the sound module's `AskedSounds`); the islands' seed for the
  clouds over land and the sea breezes is `IslandsSeen.FocusSeed` (R40). A new reader of the weather reads `Sky.Now` or
  takes one of the two events; nothing is added to `Sky` for it.
- Taking the wind over by hand, in play: `[` `]` `,` `.`; `\` gives it back.
- The starting wind and the first trip's gust replace the weather's wind for a
  while: `../Assets/Boat/Scripts/Land/CLAUDE.md`.

## The pace (`Pace`, B43)

`PaceSettings` holds the world's pace (its own four numbers, and each kind of
weather's settings by their place in the list, below); `Pace.cs` (beside it)
is the part that reaches into the engine. Each kind's settings are declared in
its own file (`Storms.cs`, `LandAndSeaBreeze.cs`); the table is what they
declare (`node tools/measure/weather/weather.mjs kinds` prints it from the code).

| Setting | Default | What | Flag |
|---|---|---|---|
| day's length | 20 (B50) | minutes in a day | `-day-minutes` |
| start hour | 7 (B106) | the hour a new world begins at (a save keeps its own) | `-start-hour` |
| weather's pace | | the weather against the game clock | `-weather-pace` |
| weather's start | | how far into the seed's weather the world begins | `-weather-start` |
| `stormDays` | 2.25 (K17; 1.5 before) | days between storms over a place: 45 minutes of play at a 20-minute day | `-storm-days` |
| `stormMinutes` | 4 | the least a storm is overhead; its disc's crossing is longer (W30) | `-storm-minutes` |
| `signMinutes` | 15 (K17; 6 before) | how long its warning signs come before it (a great storm's up to half as long again) | `-sign-minutes` |
| `quietDays` | 1 | the quiet start | `-quiet-days` |
| `greatShare` | 0.2 | the share of great storms | `-great-share` |
| `stormDial` | 1 | scales every storm's size | `-storm-dial` |
| `swellStrength` | 1 | the swell dial (B119): scales the swell's height, its length kept; 0 takes it away, the sea only as the wind makes it (`sea-and-waves.md`) | `-swell-strength` |
| `worldRadiusKm` | 2,000 (F01) | the world's radius in the drawing, in km; 0 flat (B175, `islands-and-land.md`) | `-world-radius-km` |
| `gustFront` | 600 | how far ahead of its rain a storm's wind runs out, in metres (#1601); 0: the wind comes with the rain | `-gust-front` |
| `frontGetsUp` | 1.6 | how many wind levels the wind gets up by before a cold front's squall (#1612); 0 takes the warning away | `-front-gets-up` |
| `afternoonShare` | 0.5 (W25) | the share of the hottest high islands' afternoons with a thunderstorm; 0 takes them away ("By heat") | `-afternoon-share` |
| `seasKm` | 56 (B211; 40 from B101, 25 before) | the stormy seas' middle from the home island, beyond home's horizon and the 44 km where the storms round home come together, so from home only the watched storm stands in sight | `-seas-km` |
| `seasWideKm` | 12 | the stormy seas across | `-seas-wide-km` |
| `seasShare` | 0.8 | share of time a storm is overhead there; 0 takes them away | `-seas-share` |
| `seasGreat` | 0.7 | share of great storms there | `-seas-great` |
| `homeKm` | 6 | how far from the home island's middle no storm comes overhead (B55) | `-home-km` |
| `homeFadeKm` | 4 | how far past that the calm fades out | `-home-fade-km` |
| `homeShare` | 0 | how stormy the home waters are against anywhere else; 1 makes them like anywhere else (a story's storm could raise it later) | `-home-share` |
| `laneKm` | 4 | how far either side of the home lane (K17: the line from the home island's middle to the nearest great city, from the home waters' edge out) no storm comes overhead | `-lane-km` |
| `laneFadeKm` | 4 | how far past that the lane's calm fades out | `-lane-fade-km` |
| `laneShare` | 0 | how stormy the home lane is against anywhere else; 1 makes it like anywhere else | `-lane-share` |
| `ruinDay` | 0 | the day of the world's clock the storm that ruins the village begins its signs; 0 never (S06, `RuiningStorm`) | `-ruin-day` |
| `ruinSignDays` | 3 | how many days its signs last | `-ruin-sign-days` |
| `ruinRise`, `ruinHeight`, `ruinEye`, `ruinSecond`, `ruinTail` | 3, 5, 3, 4, 7 | its shape at a place, in minutes (#1648, `StormShape`): from its wall to its height, the height, the still eye, the second height from the other side, the tail | `-ruin-rise`, `-ruin-height`, `-ruin-eye`, `-ruin-second`, `-ruin-tail` |
| `ruinPushes`, `ruinPushesAfter` | 3, 2 | how many great pushes its height and its second height have | `-ruin-pushes`, `-ruin-pushes-after` |
| `ruinWall`, `ruinLull` | 0.8, 0.65 | its wind at the wall, as a share of the height's, and in the lull between two pushes | `-ruin-wall`, `-ruin-lull` |
| `homeSightKm` | 44 | how far from the home island's middle the storms come at one time together (B101), so from home a storm is in sight about a third of the time, and only one of them a tower (B132; 32 before); 0 lets each come at its own | `-home-sight-km` |
| `seaBreeze` | 2 | the sea breeze's strength at most, in wind levels; 0 takes it away (B61) | `-sea-breeze` |
| `landBreeze` | 3 | the land breeze's strength at most; 0 takes it away | `-land-breeze` |
| `breezeKm` | 6 | how far out from the shore the breezes reach: whole for the first quarter, gone at it (3 before W16) | `-breeze-km` |
| `beltTrade`, `beltReturn` | 2.2, 1.8 | the trade and the return belts' wind, in wind levels (W16; both 0 takes the belts away) | `-belt-trade`, `-belt-return` |
| `beltShare` | 0.65 | how much of the weather's own wind's place the belt takes outside storms; 0 takes the belts away | `-belt-share` |
| `beltKm` | 19 | how wide a belt is, in km, each world's 3 km either way by its seed (seed 1: 17.4) | `-belt-km` |
| `seaBreezeFrom`, `seaBreezeMost`, `seaBreezeTo` | 11, 15, 20 | the hours the sea breeze begins, is strongest and ends | `-sea-breeze-from`, `-most`, `-to` |
| `landBreezeFrom`, `landBreezeMost`, `landBreezeTo` | 21, 5.5, 11 | the hours the land breeze begins, is strongest and ends | `-land-breeze-from`, `-most`, `-to` |
| `calmDays` | 2 | days between calms over a place; 0 takes them away (B59) | `-calm-days` |
| `calmLeast`, `calmMost` | 4, 8 | how long a calm's dead wind lasts, in minutes, at least and at most | `-calm-least`, `-calm-most` |
| `slowSun` | 1 | how many times slower the sun goes near the horizon (`game-clock.md`, "The slow sun"); 1 the even sun | `-slow-sun` (3 with no number) |
| `calmSignMinutes` | 4 | how long the wind eases, step by step, before a calm | `-calm-sign-minutes` |
| `calmKm` | 9 | how far apart the calms' regions' middles are, in km | `-calm-km` |
| `fairMinutes` | 30 | how long a new world begins fair ("The fair start"); 0: the start's own low, its rain and its grey, as before | `-fair-minutes` |
| `showers` | 0.8 | the share of the places that have a shower on a showery afternoon ("The showers"); 0: none, the weather as before them | `-showers` |
| `showerKm` | 3.5 | how far apart those places are, in km | `-shower-km` |
| `slowSun` | 1 | how many times slower the sun goes near the horizon (`game-clock.md`, "The slow sun"); 1 the even sun | `-slow-sun` (3 with no number) |
| `shortNights` | 1 | how many times as fast the deep night goes as the deep day (`game-clock.md`); 1 just as fast | `-short-nights` (1.6 with no number) |
| `moonStart` | 6.5 | days into the moon's month of eight at the world's first midnight (`MoonStart`); 0 a full moon, 4 none; a save from before has 0 | `-moon-start` |
| `fogDays` | 3 (1 before 2026-12-23) | days between fogs over a place; 0 takes them away (B60) | `-fog-days` |
| `fogLeast`, `fogMost` | 3, 10 | how long a fog lasts at a place, in minutes, at least and at most | `-fog-least`, `-fog-most` |
| `fogSee` | 40 | how far you can see at a fog's thickest, in metres | `-fog-see` |
| `fogSignMinutes` | 4 | how long before a fog the wind falls light (a haze from two thirds of it) | `-fog-sign-minutes` |
| `fogKm` | 6 | how far apart the fog banks' middles are, in km (each bank 1.2 times as wide) | `-fog-km` |

- `-storm-in <s>` brings the next storm here in so many seconds; `-calm-in
  <s>` the next calm (B59), `-fog-in <s>` the next fog (B60).
- The weather's time is the world's clock times the pace plus the start
  (`Pace.Weather`). The sea's memory of the wind stays on the game clock.
- Read at the start from `pace.json` beside the save (not in a scripted run),
  then the command line.
- The host's pace is everyone's. It is kept in a save (an older save keeps the
  world's storms).
- On the debug panel (F2) for the host to change in play: below the pace's two
  rows, a row (three to a row) for each kind's settings that have a label (the
  storms three, with the swell dial, the stormy seas, the home waters, the breezes); changing the day or the storms in play
  moves the storms' times. A button brings a storm in 10 minutes; `keep` writes
  `pace.json`.

## Kinds of weather (`WeatherKind`, W01)

A kind of weather is one class (`WeatherKind.cs`): storms (`Storms.Overhead`,
`storms`), the stormy seas (`Storms.StormySeas`, `stormy-seas`), the home
waters (`Storms.HomeWaters`, `home-waters`) and the breezes
(`LandAndSeaBreeze.Breezes`, `breezes`), a cold front's squalls (`FrontSqualls.Passing`, `front-squalls`), calm (`Calm.Spells`, `calm`, B59) and fog (`Fog.Banks`, `fog`, B60). `WeatherKinds` finds every one in
the game's code by itself and orders them by `Order` (a new kind takes a
higher one, so no other setting moves).

- **Its settings:** each a `WeatherSetting` (its name, default, range, what it
  does, and for the debug panel a label and a step, or steps); read with
  `pace[Storms.StormDays]`. From the declarations alone: `pace.json`
  (`PaceSettings.ToJson`, `FromJson`), the command line (`-` and the name,
  dashed: `-storm-days`), `measure/weather/weather.mjs`'s flags (`--storm-days`), the debug
  panel (a row a kind, the settings with a label), the host's share (the pace is
  sent byte for byte, 72 settings at most: `WeatherDials.Count`) and the save
  (by name, `SaveGame.weather`, since version 8; an older save's flat names are read). A
  kind a save or a host lacks stays the world's (`Given`, `FilledFrom`); a
  kind a save or `pace.json` names in part takes the defaults for the
  settings it lacks (B119, so one from before `swellStrength` reads 1).
- **Its answer:** `Here` (seed, place, world clock, pace): how much of it is
  there, 0 to 1; over `Over` (0.5) it is "here". `WeatherKinds.Spells` (each
  time it comes and goes) and `Next` (the next coming after a calm) work from
  that one answer; `WeatherAhead.Storms` and `NextStorm` are the storms' calls of
  them. `Say` gives its part of the pace's sentence.
- **Its warning signs:** `Signs`, in order, each with its lead (a share of the
  kind's `Lead`), the level it shows at, whether a coming without it is bare and
  whether it is in the order; `ReadSigns` gives their levels for one coming and
  `WeatherKinds.SignsBefore` finds when each began (`Bare`, `InOrder`).
- **A new kind** (calm, fog): one file with its class and settings; in the core
  add the file to `core/World/World.csproj` (it lists the game's files one by
  one). `WeatherKindTests` makes one in the tests alone and checks it reaches
  `pace.json`, the command line, the save and `measure/weather/weather.mjs`.

## The fair start (`FairStart`, 2026-12-23)

- For the first `fairMinutes` (30) of a new world's own weather, whole within 25 km of home and gone by 45 km, on every
  seed: heaped clouds with blue between (the seed's own damp held between 0.4 and 0.48, no deck over 0.08), no calm and no
  fog, and the world's own wind at 6.4 m/s (level 1.6, as the starting wind) from the starting island to the village
  (`SkyFaces.Plan.ToTheVillage`). The land and sea breezes still blow on top of it. Over the next 15 minutes it hands over
  to the seed's own weather.
- A low that would come within its reach of home in those minutes is left out for its whole life (`Spoils`), so no front
  fades in over the crew afterwards; the next one comes over the horizon with its signs. The start's own low
  (`WeatherCells.StartLow`) comes only at `-fair-minutes 0`.
- One storm (a cell, not a storm site's) goes by 22 km off, on the side of home nearer the first crossing's way: standing
  in the first minute, storming from about minute 5 to 27, gone by 36. It never nears.
- The first trip's gust is `Castaway`'s and is as it was: 8 s of dark band, 4 s of gale, now out of a fair sky.
- Tests written for the weather before it (the front's signs, the first hour's wind, the crossing laid in play) ask with
  `fairMinutes` 0 and `fogDays` 1 and find it to the bit. `core/Tests.Sky/FairStartTests.cs` holds twelve seeds.
- `first-evenings opening <from> <to> <minutes>` (`core/Experiments/FirstEvenings`) says a world's first minutes one by one.
  The numbers: `docs/research/a-better-mix-of-weather/README.md`.

## The showers (`Showers`, 2026-12-23)

- On four afternoons in five (the seed's), some of the heaped clouds over the sea grow and rain. Each place of a lattice
  (`showerKm`) has at most one an afternoon, with the chance `showers`; the seed fixes where, when between 12.5 and 17.5 h of
  that place's own sky, how wide (1.8 to 3 km) and how long (2 to 5 minutes). It drifts with the clouds, 8 m/s downwind.
- **Its sign:** the heap stands tall a minute or more before the first drop and its grey veil hangs under it from the first; beside it the sea is dry.
- It uses what the sky already draws: `Local.rainSheet` for the rain where one is, `tops` for the heap, `humidity` for
  its cover; `Local.shower` says how much of the rain is a shower's. In the cloud map (`WeatherMapBake.Drawn`) it goes in the storm channel (`Darkness`), not the
  front sheet's, which the shader reads kilometres off its place; the sea's waves read the map without it (`bake.weather`). A texel is 940 m, so narrower ones would not show.
- **Where:** only where the sky has heaped clouds (`Heaped`: damp 0.3 to 0.9, no deck, no front's veil or rain), none born over an
  island (they may drift over one), none begun in a world's first 30 minutes; the first can come about 45 minutes in.
- They bring no storm: no lightning, no gale, no stop for the hurry. Fogs and calms are planned without them, so no fog or calm moved.
- `core/Tests.Sky/ShowersTests.cs`; the numbers: `docs/research/a-sunset-one-can-watch/README.md`. No rainbow is drawn; what it takes is there too.

## A storm's gust front (`GustFront`, #1601)

- No fog lies in one that blows at wind level 3 or more (`Fog.NotInLevel`): the wind comes before the rain that would
  clear it, so the fog's gate reads both.
- The edge of a drifting storm's wind stands `gustFront` metres ahead of its rain on the side it drifts to and closes to
  the rain behind; a standing storm's (the stormy seas', an afternoon storm's) stands so far out all round. It rises
  over 100 m and blows out from the storm. Under the rain the wind is as strong as it was.
- A storm still building sends it out from its middle to its edge in 60 s, reaching the edge as long before the rain
  begins there as the storm takes to drift the lead: 100 s for a light storm, 150 for a great one.
- `core/Experiments/E1601` times #1142's storms: the wind comes first by 100, 108 and 140 s (light, middling, great)
  where they come across, by 104, 132 and 160 where they grow overhead, a minute or more before every one of 177. A
  storm's wind blows 10.3% of the time over the open sea (7.4 before), never in the village's waters. In a
  great storm with the sail left up the raft loses her mast in 9 runs of 9 and the ship hers in 5; with the sails down
  within 10 s neither ever does. `core/Tests.Sky/GustFrontTests.cs`.
## Ordinary storms over home (`StormsAtHome`, #1706, `-storms-at-home`)

- Off by default (`stormsAtHome` 0; the switch with no number is 1; on the list `-all-new` turns on). It is a setting of the pace: the host's is
  everybody's and a save keeps it. Off, the weather is bit for bit as before (`RuiningStormTests`' prints).
- **Which fronts:** `Until` reads the lows alone (`WeatherCells.Pressures`) from the world's start in steps of four minutes and notes each front as it
  crosses the village. In order, a front is taken that is deep enough (`LeastDepth`), at least `Apart` (5.5 h) after the last storm and `FirstAfter`
  (75 min) into the world; of a low's two fronts the cold one. The list is kept by seed and pace and grows as it is asked further. No number is drawn for it.
- **When:** in the evening nearest the front's own hour (`EveningFrom` to `EveningTo`), at most ten minutes of play off it, so the gong goes in the morning
  and the boats go back at first light.
- **What:** one ordinary disc (`WeatherCells.Systems.home`), size 0.4 to 0.6, at 13 m/s down the steering way, six to eight minutes over the village,
  read by `Storms.Add`, `StormAt`, `Flashing` and `Raising` (its swell, `Raised.atHome`). Seconds before the gust: wisps 1,200, high veil 1,050, swell 900,
  birds in 720 (`BirdsIn`), the gong 604, grey veil 600, towers 420.
- **The great storm:** begin it with `RuiningStorm.BeginAfterAny`, which waits for an ordinary one on its way to pass and be mended; from its day on no ordinary one comes.
- `-storm-in` moves the weather's start, and with it the evening an ordinary one breaks in: use the Debug page's rows "An ordinary storm: ...", which move the clock.
- The counts: `dotnet run -c Release --project core/Experiments/E1706 count 1 20 20`, and `sea 1 8`. The study: `docs/design/studies/1706-storms-at-home/README.md`.

## The land and sea breezes (`LandAndSeaBreeze`, B61)

- Each island's own wind, by the hour: off it from 21 h to 11 h (strongest at
  5.5 h), onto it from 11 h to 20 h (strongest at 15 h); whole for a high
  island, half for an atoll or a cay, none for an islet. Added to the
  weather's wind for the wind now (`Sky`, `WeatherAhead`); each island's is
  added, a farther one's the less. Where it blows fully it takes half the
  weather's own wind's place; it gives way as that wind rises from level 2 to
  4, and in a storm there is none. Not in the sea's memory of the wind: it
  raises no waves. The starting wind (B35) still wins until the crew lands.
- Signs: a band of darker, ruffled water moving out from the shore as each
  comes (`Sea.shader` `BreezeWater`, from `Sky`), the village's smoke leaning
  with it, the island's heaped cloud keeping the sea breeze's hours.
- `measure/weather/weather.mjs breeze [place] [--day <n>] [--light] [--strong]`: a day by the
  game hour (the weather's own wind, the breeze alone, the wind felt, how far
  from straight off the island); `measure/weather/weather.mjs breeze reach`: the breeze along
  the way out from the dock. `pace.mjs breeze [--dawn] [--out <m>] [--minutes
  <n>]` (Play mode): the raft leaving the dock at dawn and at 14 h untied, sail
  up, nobody rowing, and sailing in at 14 h, minute by minute. `pace.mjs
  save` checks the breezes' settings and the breeze at the dock through a save.

## The wind shadow (`WindShadow`, #1183, on since D66: `-wind-shadow`)

- What a hill does to the wind, as plain sums of the islands' plan, the wind's way and the clock: nothing is kept. Every
  island with a hill over 8 m casts one (whole from 20 m); atolls and cays none. Distances are in heights from its top.
- Down to 0.3 of the wind from 4.5 to 10 heights downwind, back by 26. Its half-width is half the shore's across the
  wind, at most `WidestLee` (300 m: oars leave any lee in under four minutes). `Least`: never under a quarter.
- The edges widen as they run, with patches 420 and 270 m long going by at 7 m/s: 0.45 either way, turned up to 34 degrees.
- Beside the hill up to 1.3 of the wind; two hills' sides over a gap add, to 1.6 at most.
- Falling gusts: hills of 60 m and more, steep to the lee, from wind level 2.4 (whole at 3.4); 1.2 of the open wind.
- Only the weather's own wind is shadowed: the share of it that is a land or sea breeze (`LandAndSeaBreeze.ShareIn`) is not,
  nor is the first breeze (`WeatherHere.PastTheFirstBreeze`), so the first trip is as it was.
- What a front (`blow`) or a storm adds is never the land's breeze: `WeatherHere.Shadowed` (`WeatherHereNow.Shadowed`) gives the whole of a
  squall its shadow though a sea breeze blew before it, and the great storm hushes the breezes first (`RuiningStorm.Hushes`), in its eye too.
  A rogue wave's way is the open wind's (`StormRoguesComing`): a hill's lee does not turn a sea raised over tens of kilometres.
- `Sea.WindAt` and `Sea.Gust` both carry it, so all that asks either has the same answer, and nothing multiplies the one by the other; the shaders by `SeaLee.hlsl`,
  the same sums, whose numbers `core/Tests.Sky/WindShadowTests.cs` holds to the C#. It is in the sea, its foam and the wet sand for everybody (D66)
  and asked by its number (no hills: every sum gives 1 at once), as the grass, the trees and the wake ask it.
- The waves the wind raises lie down to 0.35 as high in it (`SeaWaves.windShadow`), the surface, the hulls, the foam
  and the crests that come aboard alike; the far swell has its own lee (`SwellBend`).
- `core/Experiments/E1183`, `docs/research/experiments/1183-lee-of-a-high-island/`.

## By heat (W23, D57)

The breezes, the calms and the fog read the world's warmth (`Climate/Warmth`), outside home's waters only: within
`Fog.HomeWatersFrom` (6 km) of home's latitude all three are exactly as before, fading in by `HomeWatersTo` (12 km).

- **Breezes:** `LandAndSeaBreeze.Heat(xz, cloud)` scales the sea and land breeze by how much an island's day warms it
  (`Warmth.DaySwing` over home's, at most `HottestHeat` 1.5) and fades it to nothing where the day's mean air is under
  `ColdFrom` (5 C, from `WarmFrom` 15 C): none within about 20 km of the ice wall. Under cloud it weakens as the day's
  swing does (overcast about half). `At` takes the cloud (`Sky`, `WeatherHereNow`, `WeatherAhead` pass the overcast);
  `Of`, the far reckoning, takes clear sky.
- **Fog:** `Fog.Deep(site)`: warm air from the south (`FogUpwind` 15 km) over colder sea, against home's contrast,
  1 to `FogDeepest` (3): each fog lasts that many times longer and its thickest sees that much less far
  (`Amounts.deep`, `SeeFar`). Three times from about 4 to 45 km from the wall, 1.0 to 1.5 elsewhere.
- **Calms:** `Calm.Keeps(site)`: a calm site calms only on half its periods by the wall, all by home (`NorthKeeps` 0.5,
  `Seeded.Calm(...,13)`); `Calm.Slack`: in the belts' slack and the hot south a calm lasts up to `LongerBy` (half)
  longer; where `Calm.Hot` is half or more it comes at the local noon (`NoonHour` 13) of the sky's hour if one fits its
  period. That noon is on the world's clock moved by the sky's hour shift, so it moves with `weatherStart`, `startHour`
  and the shift, and `Calm.Plan`'s cache keys on the whole pace and the shift (B436, B437; the fog's dawn, fixed on the
  weather's own clock, lets `Fog.Key` blank `weatherStart`, and keys on the shift, #1359).
- Checked by `core/Tests.Sky/WeatherByHeatTests.cs`; `HomeWindTests`, the kept wind and the Editor's answers at home
  unchanged. The sheet: `unity/Builds/pictures/W23/for-user.jpg`.

**Afternoon thunderstorms (W25, `AfternoonStorms`).** Each storm site owns the islands nearest its lattice point
(`Storms.Owns`) and the hottest high one (`High` or `Tall`) builds an afternoon storm beside the site's schedule, raised in
`Storms.Gather` (so its rain, lightning, wind and signs are a storm's): its tower from `TowersFrom` (10.5 h of its own
hour), overhead from 14 to 17 h, gone by 18.5 h, standing over the island (it does not drift), middling (size 0.35 to
0.7, times `stormDial`). How hot: `Heat`, the island's air at 14 h from `AirFrom` (34 C) to `AirFull` (39 C), so none at
home (32) or north of it, from about 10 km south of home, whole from about 90 km from the wall. Which days: the seed's
(`Seeded.Storm`, salt 21), on `afternoonShare` (0.5) of the hottest islands' afternoons, the heat's share elsewhere.
None on home's together sites (within `homeSightKm`), in the home waters, the lane or the stormy seas, and none before
`FirstDays` (3: the first hour of play). Not in `Raising` (they raise no swell). Measured before it was built
(`core/Tests.Sky/AfternoonStormsMeasureTests.cs`, long): every island met a storm overhead about 11% of the time at every
hour; with them the 95 islands that build stand under one 36 to 37% of the time from 14 to 17 h, 16% of the day, the
rest of the day as before. Looking up each site's island cost about 5 ms once for the sites 90 km round home (timed once, 2026-12-15; then
about 1 ms a gather, as before). Checked by `core/Tests.Sky/AfternoonStormsTests.cs`; `StormSightTests`, `HomeWindTests` and the Editor's answers
at home unchanged. The sheet: `unity/Builds/pictures/W25/for-user.jpg`.

**The great winds at the edges (W26, `WindBelts`).** By heat the belts give way at the world's edges and keep the middle:
`WindBelts.Wind(at, localHour)` is the belts' own wind (`BeltWind`, as before) blended toward a steady **trade wind** from
`TradeWindFrom` (45 degrees, the north-east) at `TradeWindLevel` (the pace's `beltTrade` times `TradeStronger`, 1.15) by
`TradeShare` (from `TradeFromKm` 74 to `TradeFullKm` 94 km south of the ice wall's line), and toward a cold **ice wind**
from `IceWindFrom` (0, the north) by `IceShare` (whole within `IceFullKm` 3 km of the wall, gone by `IceGoneKm` 18), at
`IceLevel(localHour)`: `IceDawn` (3.2) at 5 h, the coldest hour, to `IceDay` (1.4) at 14 h, by `Warmth.DayCurve`. The belts'
slack fades out where either takes over (`SlackShare`). `Blown` takes the place's own hour (`WeatherCells.Wind` from the
weather's time and the sky's shift, the hour W23's calms and W25's storms take); `Wind(at)` and `Level(at)` without an hour read `MeanHour` (9.5,
the ice wind's mean). Between 18 and 74 km from the wall, home's 56 with it, every wind is the belts' to the bit
(`core/Tests.Sky/GreatWindsTests.cs`); in play by the wall the wind comes on average from the north, stronger before dawn
than in the afternoon, and by the coast from the north-east. Storms born where hot meets cold wait (D57).

**One hour of day for the weather (B437).** The hour by heat is the sky's: the world's hour plus the sky's shift, which
the village's gong and washing up move and a save keeps. The shift reaches the weather as a value: `WeatherCells.Now`
keeps it on the `Systems` it fills (`hourShift`) and hands it to `Storms.Gather` and so `AfternoonStorms.Raise`;
`WeatherCells.Wind` hands it to the ice wind's hour and to `Calm.Factor`, `Calm.Regional` and `Calm.Plan` (the calms'
plans are kept by it). So the afternoon storms, the ice wind's day and the noon calms keep the sky's day, as the land and
sea breezes and the weather ahead do; the first hour of play stays the world's. Checked by `core/Tests.Sky/AfternoonStormsTests.cs`,
`WindBeltsTests` and `NoonCalmShiftTests` (an 8 h shift).

## Calm (`Calm`, B59)

The plans are kept once for all threads (#1647; before, each thread planned a calm again while the frame waited), and the sky's worker makes them and the fogs' ahead of the view, 600 m round it and two minutes on (`WeatherGathered`), so no frame plans one.

- A lattice of calm sites `calmKm` (9 km; fitted to 27 around the world, 8.89 km) apart, each nudged by the seed; a
  place belongs to its nearest, so a calm covers that site's own ground
  (6.5 to 8.6 km across at the five places) and fades over 2 km past it.
  Each site has one calm a period (`calmDays`) at a moment from the seed,
  moved to the nearest stretch of the period with no storm sign (0.1) and
  the fronts' wind under 8 m/s at its middle, shortened to fit (not under
  `calmLeast`), and none if no stretch fits (`Calm.Plan`, kept per site and
  period). At a place the calm also gives way to a storm's signs there and
  to a fronts' wind over 10 m/s (gone at 16).
- Its shape in time (`Calm.Shape`): the wind eases in four steps from
  `calmSignMinutes` before (to 0.7, 0.45, 0.2, then nothing at the start),
  dead for its minutes, then back in 50 s to half as strong again, easing to
  the weather's own over 2 minutes. A calm is "here" at 0.95 (the wind at a
  twentieth). Its signs: the wind eases (0.2), the wind eases again (0.7).
  The clouds standing still (0.45) was a third, said by the weather ahead
  but never drawn (the clouds drift as one field over the whole sky, so they
  cannot stop over one calm's ground alone); it is out until the sky draws
  it (B438).
- It scales the weather's own wind in `WeatherCells.Wind` (so the sea's
  memory of the wind goes still too), the land and sea breezes
  (`LandAndSeaBreeze.Blow`) and the floor of the wind felt (`FeltStrength`,
  0.5 otherwise); `Sky.CalmHere` is the calm where the camera is.
- The wind on the sails (B87): the sea's weather carries the calm's
  stillness here (`SeaWeather.still`, the same as the floor's, a fog's too),
  and the wind everything feels (`SeaWeather.Wind`, `Sea.WindAt`: the sails,
  the pennant, smoke, a torch's flame, spray, the wind's lines and sound)
  takes level 0's 1 m/s away with it (`FeltSpeed`: below level 1 it runs
  from `Speeds[0]` times one less the stillness up to level 1's 4 m/s), so in
  the dead wind the sail feels none. The waves and the small waves still take
  the wind level's own speed (`WindSpeed`), unchanged; outside a calm the two
  are the same. None under
  the forced storm or a bench view's held weather (`Systems.weatherTime`
  NaN); the starting wind (B35) still wins until the crew lands.
- How often: about the set rate in the home waters and on the crossing
  (0.98 of it); fewer in stormy waters, where a storm or its signs stand most
  of the time (across20 0.04, across40 0.52, across60 0.71). The user's
  answer (2026-11-17): a lower rate there is right; a calm never meets a
  storm or its signs. `CalmTests` holds the home waters and the crossing to
  0.5 to 2 times, every place to at most 2 and to no storm or sign.
- `measure/weather/weather.mjs calm [places] [--days 180] [--list]`: the calms at each place
  against the set rate, their minutes, the wind in their middles, any met a
  storm, their signs, the regions' width; `measure/weather/weather.mjs <place>` lists each
  calm and its signs with the rest of the weather ahead.
  `measure/weather/pace.mjs calm [--lead 420] [--out 1500]` (Play mode): the raft under sail
  1.5 km off the dock and a calm brought there by the weather's start
  (`WeatherAhead.CalmIn`): its speed and the wind every 30 s, when the wind
  died against the forecast. `measure/weather/pace.mjs calmsave [--lead 40]` (Play mode): a
  calm brought over the camera, saved a minute into it, the pace changed so it
  is gone, the save loaded: the calm back after loading.
- The sea's memory of the wind (`Sky.Past`, the last minutes at the camera's
  place) holds a calm's eased wind and its gust after it has passed: the
  scripted run's open-sea scenes 5, 11 and 15 moved with calms for this,
  though no calm or sign is over them while they play: a calm and its gust
  passed over the open-sea place (2600, -2600) at 90 to 450 s of the
  weather's time, and the sea remembers it from scene 5 (609 s) to 15 (971
  s). With `-calm-days 0` the run is the tip's again.

## Fog (`Fog`, B60)

Its numbers; how it looks (B66) is in `sky-and-light.md`, "Fog as it looks"; steering by sound in it is B67.

- Banks: a lattice of fog sites `fogKm` (6 km) apart, each nudged by the
  seed; each bank a disc 0.6 times the spacing in radius (3.6 km) round its
  site, drifting with the wind there (at the fog's share of it, 0.4). Each
  site has one fog a period (`fogDays`), placed at the first moment that
  fits (`Fog.Plan`, kept per site and period, `why`): soon after rain has
  stopped at the site, else in the hour round dawn (5 to 5.7 h, so that it
  reaches its places round 6 h; of the period's dawns the seed's choice, or the last before it that fits), else at a moment from the seed. It fits
  where the site's own wind stays under 7 m/s (`WindFrom`) from its signs to
  its end and no storm or rain is there while it lies, and not in the quiet
  start (`quietDays`) or the fair start, so never on the first trip. The hour is the seed's
  weather's (the clock of the weather, `startHour` and the day): at the
  default pace the sky's dawn; it is fixed against the weather, so `-fog-in`
  and `weatherStart` move a fog with the rest of the weather. The sky's hour
  shift (the gong, a night's sleep, washing up) moves the dawn with the sky's
  day (#1359, as B437 did for the calms): `Fog.At`, `Plan`, `Coming`, `Wall`,
  `Eased` and `SeeFar` take `hourShift`, the plans are kept by it, and the sky,
  the weather ahead and `WeatherCells.Wind` hand it on. Checked by
  `core/Tests.Sky/FogDawnShiftTests.cs` (an 8 h shift).
- At a place: inside a bank the fog forms round nuclei 600 m apart (each a
  few seconds apart) and spreads from each at 12 m/s, so it reaches the whole
  bank within about a minute (`Arrive`); it thickens in 20 s, stays its
  minutes (3 to 10, from the seed) and clears over a minute. A bank drifting
  onto a place brings it at its edge. At each place a bank gives way where
  the place's own wind is over 7 m/s (gone at 10), a storm (0.1, gone at
  0.3) or rain stands at any of five moments of it (`Gate`, kept per 500 m
  cell, smooth between cells). Where two banks cover a place, the later one
  within 15 minutes of the first is left out there (`Apart`), so they do not
  run together. Its first sign, the wind falling light, is left out by degrees
  (W02): over the first bank's sign rim (`SignRim`, 600 m) inside its edge, its
  gate from 0.2 to 0.8, and the first and last `Look` (30 s) of those 15
  minutes, so the wind never jumps at a line there; its fog and haze as before.
- Its signs, at each place, from `fogSignMinutes` before it comes: the wind
  falls light (the weather's own wind and the breezes to 0.4 of themselves,
  through `WeatherCells.Wind`'s stillness, the `still` out of it; also 1.8
  km out from a bank's edge), a haze from two thirds of that (you see 3 km;
  1.2 km out), then a grey wall over the water: fog at a point within 1 km
  (`Fog.Wall`, three rings of 16), or the fog forming round you, once the
  haze is up. Its levels: `Fog.At` (fog, haze, ease, 0 to 1); it is "here"
  over 0.5, where you see about a kilometre or less.
- **The fog's plans are shared between threads (T94):** `Fog.Plan` and the gates' answers are kept in caches every
  thread shares (they were one a thread), and when the pace changes (a tool, or the Debug page's "a storm in 10
  minutes") the sky works the fog out for the new start on a worker (`Sky.FogNow`) and keeps the fog it had until that is
  done, so the set no longer costs the frame the fog's tables (88 ms of a 98 ms frame before, B71); under the scripted
  clock it is worked out in the frame, as before.
- **No picture waits for a fog's or a calm's plan (627, `PlansAway`):** the thread that draws says so each frame (`Sky.Update` sets
  `PlansAway.Here`; the sea's memory, whose jobs it waits for, takes it along in `Sky.PastAt`). On it a plan never made is never made:
  it goes to a worker, is counted (`Missed`) and taken as not there. Every asking hands over what will be asked within 180 s and
  600 m too, the fog's gates (`Open`) with it, so it is whole long before it says anything and two players read the same at the same moment; only
  after a leap is one missed, and the sky, the wall and the sea keep what they had and look again. A plan is asked for only while its bank
  could say anything (`Fog.Matters`), one or two a site where it was four. **A search ahead or an answer that is kept must be exact:** `using var exact =
  PlansAway.AtOnce()` (`WeatherKinds`, `RocIsland`, `TableCloth`), and belongs on a worker. **Who wants the storm, the rain or the cloud of another hour asks
  `WeatherAhead.LocalAt`**, which plans no fog and no calm; `WeatherAhead.At` does. The scripted clock and the Editor out of play work all out at once as before.
  `core/Tests.Sky/NoStopsTests` counts the looks at the weather on that thread: none.
- **What is known late comes in over seconds (638, `ComesLate`):** after a leap nobody planned (an hour moved, a tool's jump) the fog and the calm there are unknown for up to a
  second; then the wind and its stillness (`Sky`), the fog's look (`CatchUpLate`) and the waves (`SeaMemory.KnowsMore`) go over in about 4 s and are exact from then on. A jump or a load
  that waits for its plans (`LeapPlanned`) has none of it.
- **While all sleep (638):** the world runs up to 60 times as fast, so what is asked ahead grows with it (`PlansAway.WorldWent`, told each picture by `Sky`; 180 s at the
  common pace, some 15 minutes at the fastest); the sky's gathering may land later (`WeatherGathered`), the sea works its memory out each 16 s of the world and not
  twice a picture (`SeaMemory.TicksAsleep`), and the look for a storm's signs is a worker's (`CrewSeated`). `NoStopsTests.WhileAllSleep...` with workers that take 4 s.
- **One weather for sky and sea (638, `HoursHad`):** a moment that is past had the afternoon storms, showers, fogs and calms of the hour's shift the sky had
  then, not of today's and not of none. `Sky.HoursHad` keeps the last four moves of the hour with the world's time of each (600 s, longer than the sea
  remembers); `Sky.PastAt` asks it, a move makes the sea work its memory out anew, the host's own goes to every friend (`NetWorld`) and into the save
  (`hoursHad`, version 55). Whoever asks for the weather now or to come passes `Sky.HourShift`. `core/Tests.Sky/HoursHadTests`: the same to the bit, no plan twice.
- How far you can see (`Fog.SeeFar`, for B66): from 30 km in clear air
  through the haze's 3 km to `fogSee` at the thickest, along a log scale of
  the larger of the fog and the haze. `Sky.FogHere` and `Sky.SeeHere` are the
  fog and the distance where the camera is, `Sky.StillHere` the wind's
  stillness (a calm's or a fog's); none under the forced storm, a bench
  view's held weather or while the starting wind blows.
  `WeatherAhead.Moment.fog`, `.see`, `.still`; the weather ahead says "a fog:
  the grey wall closes in", its signs, and "the fog lifts".
- Seed 1, 60 hours at a fog a day, as it was until 2026-12-23 (`measure/weather/weather.mjs fog`): the village and the crossing 144
  fogs each, 0.80 of the set rate, 94% within an hour of dawn or after rain
  (it rained there at most an hour before the fog's first sign), 3.2 to 10.4
  minutes each, the wind in a fog at most level 1.9; in stormy waters fewer
  (across20 0.35, across40 0.34, across60 0.58 of the rate), 59 to 93% at
  dawn or after rain; none bare or out of order, the first sign at least 3.2
  minutes ahead; at its thickest 40 m every time at home, 89 to 100% within
  25% of the setting elsewhere (the rest at a bank's edge, cut by the
  light-wind rule).
- `measure/weather/weather.mjs fog [places] [--days 180] [--list]`: the fogs at each place
  against the set rate, their hours and minutes, at dawn or after rain, the
  wind in them and in their signs, how far you see at the thickest, their
  signs; `--list` each one and its bank's reason. `pace.mjs fog [--lead
  300]` (Play mode): a fog brought over the camera at the village by the
  weather's start (`WeatherAhead.FogIn`): when it came and lifted in play
  against the forecast, the wind falling light against its first sign, the
  least seen. `measure/weather/pace.mjs fogsave`: a fog saved a minute in, the pace changed,
  the save loaded: the fog back. `measure/weather/pace.mjs net <folder> 120 --fog-in 40`:
  two players' fog and distance at the same moment (the report's `fog=` and
  `see=`).
- `FogTests` (core and Editor, over 120 days of the pace) hold the rate, the hours, the wind, the
  signs, the thickness and the lengths at the five places, none in the quiet
  start or with `fogDays` 0 or in held weather.

## The storms (`Storms`, B50)

- **Storm discs (W30, experiment #1143):** a storm's rain is a disc round where the storm is now (`Site.at`), its
  radius from its size (`Storms.Radius`: `LeastRadius` 1,660 m to `MostRadius` 5,700 m on the size squared, so a
  shower is about 3.6 km across, a middling storm 5.3, a great one 9.2 to 11.4), its edge sharp (`Storms.Rain`, 250 m
  either side of the radius); the cloud base, the towers' tops and the dark keep to the same disc (`TopsWide` 1.5
  times it for the towers). Each storm begins at its own spot in its site's cell (`Storms.Spot`, from the seed; none
  in the stormy seas, where they stand) and drifts downwind at its kind's speed over its time, which is at least the
  time its disc takes to cross a place (`Storms.Crossing`: about 10, 18 and 38 minutes), so a place on its track is
  under rain that long and a place beside its track sees it pass. Its signs lie along its whole track
  (`Storms.Signs`: within `SignsBeyond`, 1.5 km, of the disc's edge along its path), so their bearing is the warning. A site keeps two
  storms at once (`Site.other`, the second by `Disc.Rank`), so when the next one takes over nothing jumps.
  Each disc keeps its own flash and key, and the lightning and a mast's charge read both of a site's (`Storms.Flashing`, #1584).
  `stormDays` stays 2.25 and the discs' sizes are set so that over the open sea a place is under rain about as much
  of the time as before the discs (8.8% against 8.9%, 4 minutes in 45; `StormDiscTests` holds it within a tenth),
  though it meets about two storms in three periods where it met one a period, each longer. The home waters stay free
  of rain: a storm near home begins far enough out (`Storms.HomeClear`: `homeKm` plus its disc's radius and edge) that
  its rain never comes within `homeKm` of home's middle, on any seed (`StormDiscTests.NoStormsRainReachesTheVillagesWaters`);
  within `homeSightKm` the storms still come together, which keeps the water 12 km off about as stormy as the open sea
  (9 storms in 20 periods against 12.5; each at its own time it was 2).
  Great storms are fewer a site (`GreatSweeps`, 12: a great one's disc sweeps so much more sea that a place still
  meets about one in six great). The ladder of sizes this follows, and how calms, fog and fronts could follow it:
  `docs/design/studies/weather-as-discs.md`.
- A storm site every 8 km, each storming on average once every `stormDays`
  at moments fixed by the seed; a place has its nearest site's storm overhead,
  the storm drifting downwind across it (B105, below).
- Uneven times (B142): a site's storms come in blocks of `Storms.Beat` (4)
  periods holding 4 storms each, placed in the block as the seed's spacings
  say (the spacings of 4 points dropped at even chances along the block,
  made from the seed, never rolled), each at least `Storms.Gap` after the one
  before: its time overhead and both ramps, plus `signMinutes` of clear where
  the period leaves room (at most 0.45 of a period; 13 min at the default,
  19 min in the stormy seas, where only the edges of a storm are left to
  move). So two storms sometimes come 13 minutes apart and sometimes an hour
  or more passes with none, at the same rate: seed 1 over 180 days of the
  pace, the mean gap 30.0 min at the village (as stormy as anywhere) and
  across20 to 60 (30.0 before), spread 12 to 14 min (4 before), from 13 to 92
  min (20 to 39 before); in the stormy seas 21.7 min (21.7, on an exact beat
  before), from 19.0 to 27.0, a storm overhead 80.2% of the time (79.9%).
  From home a storm within 30 km 35.5% of the time (35.7%). The storms
  around home (below) share one block's spacings. Everything that asks when
  the next storm comes (`WeatherAhead`, the swell's `Storms.Raising`, the
  pace's tools, `-storm-in`) reads the same times. `StormTests.TheGapsVaryAtTheSameRate`.
- Warning signs in order: cirrus, high veil, grey veil, towers.
- Each storm's size from the seed (`Storms.Size`), its `Kind` light, middling
  or great; what follows from the size: the wind (`Sky.StormWind`), the dark
  (`Local.Dark`), the rain (`Local.Rain`), the lightning (`Storms.Flash`), how
  early the signs begin (`Storms.Lead`).
- A great storm's heart blows harder than the sea it raises (B107): the
  wind felt (sails, foam, spray, sound, gusts) is `Sky.StormWind` (light 2.6
  to 3, middling to 5.05 at 0.75, great 5.5 at 0.8 to 5.9 at 1), the waves
  follow `Sky.StormSeaWind` (the same up to 0.75; great 5.05 to 5.08), carried
  to the sea as `SeaWeather.seaBelow` (the felt wind less the sea's;
  `SeaStrength` is what `SeaWaves.WindSea` raises). Had the waves followed the
  felt wind they would stand 9 to 12 m. Light and middling storms blow and
  raise their seas as before, to the last bit, but where a great storm's edge
  mixes in (and in the stormy seas a light one straight after a great one
  starts on its lower sea). Seed 1 (`GreatStormTests`): at across60 (size
  0.82) wind 5.13 and seas 7.04 m before, 5.53 and 6.69 m now; at seasout
  (0.95) 5.28 and 7.70 m, now 5.79 and 6.76 m; at the stormy seas' middle
  (0.96, 17.5 min overhead) 5.30 and 9.16 m, now 5.82 and 7.90 m. Every great
  storm at full strength over 60 hours of the world: 6.67 to 6.81 m in the open,
  7.77 to 7.96 m in the stormy seas (before 6.94 to 7.96 and 8.12 to 9.39).
  Set a sea by hand (`driveSea` off) and `seaBelow` goes to 0.
- The biggest great storms raise 10 m seas, in the open too (B141): the sea's
  wind (`Sky.StormSeaWind`) rises with a great storm's size from 5.05 at 0.8
  (B107's sea there, 6.7 m in the open) to 5.83 at 1, and the sea grown from
  the wind's memory (`Sea.Remember`, `SeaOfWeatherAhead.Sea`) stands at most
  `SeaWaves.MostGrown` (10 m significant height; `SeaWaves.Grown` scales a
  sea over it down, any under it untouched; a sea set by hand is not held).
  Light and middling storms blow and raise their seas as before, but in the
  stormy seas the light and middling storms straight after a great one start
  on its higher sea (5.4 to 5.6 m before, up to 8.6 now). Seed 1, the biggest
  great storm in 60 hours (`GreatStormTests`): at across60 (size 0.99) seas
  6.79 m under B107, 9.99 now; seasout (0.99) 6.80, 9.99; the stormy seas'
  middle (1.00) 7.84, 9.99 (held). Every great storm at full strength over 60
  hours: 6.69 to 9.99 m in the open, 7.81 to 10.00 in the stormy seas
  (B107: 6.67 to 6.81 and 7.77 to 7.96); at across40, whose storms come to
  0.78 of their strength at most, the highest 8.57 (6.39). The tables give the wind's sea only:
  in play the storms' swell (`StormSwell`, scaled by the swell dial) comes on
  top of the held sea, the stormy seas' 10 m with a great storm's swell
  (1.5 m) 10.2 m at the dial's 1, 10.9 m at its 2. A 10 m sea is drawable and
  floatable: the steepest drawn wave a k 0.05 (H/L 0.017), 8.1 to 8.5% of the
  surface sharp (Jacobian under 0.62) and 0.002% at most looped over (B107's
  seas 7.6 to 8.1% and 0.002%), and the raft with one aboard rides it
  (`StormSeaRaftTests`, core only: heaving 13 to 15 m, heeled to 41 deg,
  never more than 0.6 m off the sea).
- The stormy seas: `Storms.SeasMiddle`, `SeasRadius`, `Seas` (how much of
  them a place is).
- The home waters (B55): `Storms.Home` (how much of them a place is), `Kept`
  (the share of a site's storms that come, which ones fixed by the seed), and
  the fronts' wind eased there, `Storms.Calmed` (called from
  `WeatherCells.Wind`: over `HomeKnee`, 13 m/s, it rises ever more slowly
  toward `HomeCeiling`, 18 m/s, wind level 3.7).
- The storms around home together (B101): a site within `homeSightKm` of the
  home island's middle and outside the stormy seas (`Storms.Together`) takes
  no third of a period from its neighbours: they all storm in one window a
  period on average, the windows placed by the seed as one site's storms would
  be (B142's uneven times), each site within `TogetherSpread` (0.08 of a period) of it, all of one
  size (drawn for the window, so a place between sites meets one storm of
  that size rather than the mean of several). How often a
  storm comes over each place is unchanged; from home a storm stands within
  30 km about a third of the time, in stretches of about 11 minutes. Not
  with `homeShare` 1 (B50's again). `measure/weather/weather.mjs home` prints the share
  within 30 km and its longest clear and stormy stretches.
- The home lane (K17, the user's ruling of 2026-11-25: "a calmer lane from home to the nearest city"): a kind of its
  own (`Storms.HomeLaneWaters`, `home-lane`, order 70; `laneKm`, `laneFadeKm`, `laneShare`). Its line is `HomeLane.Of(seed)`
  (`Scripts/LandPlan/HomeLane.cs`, the land's plan): the home island's middle to the nearest great city's island, found once a
  seed by an `INearestCity` the game's code holds (the island maker's `NearestCity`: `IslandLayout.All` and
  `WorldSites.Make`, as play lays the islands; handed to it as the game loads, `HomeLaneFilled`, R35, so the weather does not reach
  into the maker; about 0.2 s once a seed); with none, no lane. Seed 1's: 21.8 km to the green downs city at
  (-11471, 18858). `Storms.LaneRule`: the line from the home waters' edge (`homeKm` + `homeFadeKm` out along it, so the
  home waters stay as they were and `homeShare` 1 still storms the village) to the city; a site within `laneKm` of it
  storms only `laneShare` as often (`Kept`, by the seed, as round home), fading back over `laneFadeKm`; a storm whose
  track would bring it nearer the line than its own site slides along the lane at its site's distance and weakens over
  `Turning` (3 km) as far as it would have come in (`Keep`, in `Track`, so `Gather` and the swell's `Raising` agree).
  `weather.mjs lane [--hours 100]` (`WeatherTables.Lane`): the storms over the village, the lane's middle (`homelane`)
  and 20 km off it (`homelane20`), with their first sign's lead, and the raft's and the canoe's crossings to the city.
  Seed 1 over 100 hours: none on the lane's line (82 before K17), one every 45 minutes 20 km off (30 min before), its
  first sign a median 17.7 minutes before (7.5); no crossing of the raft (195 min) or the canoe (127 min) meets a storm
  (all of them did before). Storms come within 3 km of the line: the calm is the line's own few km. `HomeLaneTests`.
- One storm worth watching (B132): `homeSightKm` is 44 km (32 before), so every storm whose tower could
  stand within 40 km of home comes in the window. In each window one site is the watched storm
  (`Storms.WatchedAt`: a bearing and a distance from the home island's middle, from the seed, between
  `homeKm` plus `homeFadeKm` plus a site's spacing and `homeSightKm` less one, the site nearest it): it takes
  the window's size but at least `WatchedLeast` (0.4, middling), and raises a tower. Every other site in the
  window keeps its own size but at most `ShowerMost` (0.27): a shower. Any storm under `ShowerBelow` (0.3),
  anywhere, draws as a shower: its cloud a bump of `ShowerTops` (0.3) of a tower's height (`Storms.Add`,
  `tops`), its rain and grey under it as before. From the village and the hilltop over three game days (seed 1;
  `StormSightTests`, core): a tower in sight (within 40 km) 28% of the time, never two, none 72% (before: one
  or more 100% of the time, 23 on average, up to 63); about 22 showers in sight on average. The stormy seas
  stand 56 km off (B211; at 40 km their towers stood within 40 km too: two or three towers 33 to 50% of the
  time), so from home the watched storm is the only tower, the stormy seas' included (seeds 1 to 3).
- Storms drift with the wind (B105): each storm moves the steering way (the
  way the clouds go, `WeatherCells.Steering`), turned by up to `Veer` (25
  degrees) by the seed, at a speed set by its kind (`Storms.Speed`: light 6
  m/s, middling 5, great 4), over its whole life: it is over its own site in
  the middle of its time overhead, so it is seen coming in from upwind as its
  towers build and going on downwind as it dies (about 3 km with towers, 4 to
  6 km from its first cirrus to its last). `Site.at` is where the storm is now
  (its towers, its lightning, the sky's clouds), `Site.ground` its site. Its
  rain is its disc (W30, above), no longer kept to its site's ground. In the stormy seas the storms stand (the drift times one
  less how much of the seas a site is). Near home (a site within
  `homeKm + homeFadeKm` plus 12 km of the home island's middle) a storm that
  would come nearer home than its own site turns aside round it at its site's
  distance and weakens as it does, dying if it would have come 3 km
  (`Turning`) nearer; with `homeShare` 1 none turns. From the seed and the
  clock alone (D2). `StormTests` holds the speeds, the way, the same tracks on
  a second run, and none nearer home than 6 km.
- Each storm's id (`Site.key`, B109): its site and its period packed (the
  site's place in the lattice modulo 512 each way, so 4096 km before two
  sites share, and its period modulo 4096) and shuffled by a seeded
  one-to-one mix, so no two storms within 2000 km and thousands of periods
  share one, and the seed alone changes them all. Always 0x40000000 and up,
  apart from the fronts' cells' ids (`WeatherCells.Cell.key`, `CellKeysFrom` 0x10000000 up, from the cell's seed slot
  and period: #1355, before it the cell's place in the list each eye gathers, so the first storm's tower flashed
  differently for each friend) and the storm line's (0x20000000 up). Before B109 the
  id was `i*A ^ j*B ^ g*C`, the same for the sites (i, j) and (-i, -j) in
  one period (as round (0, 0), where the storms come together at one time
  and size). `Lightning` draws each storm's flashes from its id, so where and
  when within its spells a storm flashes was dealt anew (how often, unchanged).
  `StormTests.EveryStormHasItsOwnId`: over 60 days and the 25 map squares
  (`IslandPlan.Square`) round home, no two storms share an id, and the
  storms' times, sites, sizes and drift are B105's to the number.
- For a tool: `Storms.Strongest`, `SiteAt`.
- For a storm's swell (B115, `sea-and-waves.md`): `Storms.Raising` lists the storms whose
  time overhead falls in a window round now within a reach (and a capsule along a way), each
  with its id, site, time, size, speed and way (`Storms.Raised`); `Storms.Along` is where one
  is at any moment of the weather's clock, before its clouds show as after (the same track
  `Gather` puts it on, turned aside round home as there). `Gather` and `Raising` share the
  sites' and periods' sums, so the storms are B105's to the number.

## A storm from over the clouds

- `StormAloft` (plain C#) and `Shaders/StormAloft.hlsl`, compiled into the clouds' Trace by `SKY_STORM_ALOFT` alone: `CloudFeature` sets it while the eye is
  over the clouds' base and `Sky.StormsStand` is not 0. From the sea nothing of it is compiled in, and the picture is the same to the byte.
- The body is `StormAfar.hlsl`'s own, drawn out to 42 to 56 km in place of 17 to 22. The weather map's coarse heaps are cleared round it
  (they were the two upright banks, and one before the tower was its dark hole).
- `Stand`: six younger towers in a line behind the nearest storm, each rising for 15 minutes as it comes in, and two ahead of it that rise and sink in 7; from the storm's place and `GameClock.World`, into
  `_StormTurrets`. If another storm becomes the nearest, the line is its, at once.
- `Heaved`: the floor of cloud lifted, most (620 m) in an arc 1.75 storm radii ahead. A town at 2,250 m goes into the cloud as that arc comes over it. The shader's sum is written a second time in `FloorHeave`.
- `Strike`: a flash's three hearts, low, middle and high in the tower, lit stroke by stroke (`_FlashHearts`). For 0.6 s after one the kept picture gives way (`CloudSea.StruckBlend`), or it would never show.
- `ClearVeils` takes the storm's flat grey sheets off the map the sky shows, for the thick anvil stands in their place.
- See it without Unity: `node tools/sky-bench/above.mjs take <folder> --set stand`; twelve seconds of a night: `tools/sky-bench/night-film.mjs`.

## Lightning and the storm's look

- `Lightning`: from the storms, fixed by the seed and the clock
  (`Bolt.shader`). `Lightning.Seen` counts each storm's flashes seen. A flash
  lights the cloud round it softly through the cloud, and under a great
  storm's rain the whole closed sky round the eye (B78, B126,
  `sky-and-light.md`); flashes fall nearer a storm's middle.
  `Lightning.Held` (a place, a strike, a strength) holds one flash in place
  of the clock's, for pictures (`tools/views/sky.mjs`'s `flash=`). A flash's thunder is queued once: past 2000 flashes
  seen only those two spells old are forgotten (#1355: clearing them all queued the latest's thunder again). Thunder comes from
  the middle of its bolt, a far one from a broad piece of sky (`HeardFrom`), and plays through `Voices`
  (`../Assets/Boat/Scripts/Sound/CLAUDE.md`).
- How often a storm flashes is its own (B108), a sign of its strength:
  `Storms.Flash(size, storm, towers)` is a share of
  `Storms.MostFlashesAMinute` (20, one every 3 s), and
  `Storms.FlashesAMinute` turns it into flashes a minute. By its size
  (`Storms.FlashStrength`): none under 0.2, a light storm at most 0.5 a
  minute (a flash or two in its life), a middling one 0.5 to 5, a great one
  10 to 20. Over its life (`Storms.Heart`): half that when it comes
  overhead, the most in the middle of its time overhead, half again as it
  goes; a great one's towers flash at 0.3 of it before it comes. The
  clock is cut into `Lightning.spell`s (2.4 s) and a storm flashes in a
  share of them fixed by the seed, at most one a spell. A front's storm cell
  flashes as a middling-to-great one of size 0.75; the weather set by hand
  (`Sky.force`) by its `size`, or as the greatest if it has none. The
  brightness of a flash follows the storm's size.
- `dotnet core/Weather/bin/Debug/net8.0/weather.dll lightning <place> <days> <km>`
  (after `dotnet build core/Weather`; `WeatherTables.Lightning`): each storm
  within `km` of a place over the days, its kind, size, how many towers
  (the storms round home come together), its flashes a minute at its height
  and in all, and each kind's range.
- With the game hurried (F5's `GameClock.Speed` times Shift F5's
  `Multiplier` over 1, B78), only the first flash of each stretch of the
  clock `Lightning.DrawnApart` (0.5 s) times that rate long, among every
  storm round the view, is drawn: at most 2 a real second on average and 3 in any one, never a
  strobe. The rest are looks skipped; their thunder still comes and
  `Lightning.Seen` still counts every flash by the game clock. At 1 times
  every flash is drawn.
- A storm in the clouds (B122; how it is drawn: `sky-and-light.md`, "A
  storm's tower"): one tower round where the storm is now (`Site.at`, the
  regional tops), its summit and width by its size, an anvil spreading
  downwind from its top, a low dark deck over its ground, its rain heaviest in
  a shaft under the tower.
- **A gust tops out at 1.4 times the wind (B327, the user, 2026-11-25):** the weather's gustiness
  (`SeaWeather.gusts`: 0.15 everyday, `0.15 + 0.55 storm + 0.25 rain sheet` under the weather, 1 at the storm
  skip point) scales the gust waves (`WindGusts.At`), but never past `WindGusts.MostOfTheWind` (1.4) of the steady
  wind: `WindGusts.Capped` holds the gustiness to 0.29 (the lulls shallower with it, 0.71 of the wind at the
  least where they were 0.35), and `Sea` sends the shader the capped gustiness so the gusts drawn are the ones felt.
  Before, a storm's gusts reached 1 + 1.4 times its gustiness: 2.33 under a raining storm, 2.4 at the skip point
  (76 m/s in a great storm's 32). The everyday 0.15 is as before, bit for bit (1.21 at most); a rain sheet's 0.4
  was 1.56. `GustCapTests`.
- Under a great storm's rain the sky closes all round (B123, `Sky.Murk`; `sky-and-light.md`, "A great
  storm's heart"): grey shield for blue, dull grey clouds, rain to the horizon, the far sea darker.
- The forced storm (the storm skip point, F8, a great storm): the sky is
  shaped by `Sky.ForcedAt`, towers on a 9 km lattice from the seed
  (`ForcedHeart`) over a lower deck with lighter rents. Only the bake's
  picture changes; the weather felt (`Sky.Here`, the sea's storm channel)
  stays the forced one.

## Asking the weather ahead (`WeatherAhead`)

For a place, from a moment, at a pace, with the same calls the sky makes: the
wind passing each wind level, storms overhead arriving and leaving, the sun,
the fires. `NextStorm`; `StormIn` (in `WeatherAheadInPlay.cs`) sets the
weather's start so the next storm here comes in so many seconds.
`SeaOfWeatherAhead.HighestSea` (the sea's side since R22, `Sea/SeaOfWeatherAhead.cs`) works out the sea's memory of the wind ahead as the
game does. `SeaWeather` (`Sky/SeaWeather.cs`, the sky's module since R22) is the weather the sky gives the sea: the wind
here and the far swell, with the wind strengths' table (`SeaWeather.Table`).

## Checks

`node tools/measure/weather/weather.mjs` (no Play mode needed, out of Play mode; `here` needs
Play mode):

- `measure/weather/weather.mjs [place] [--hours 3] [--weather-pace 2] [--reach 3.9] [--storm-in 600]`:
  the weather ahead at a place (`crossing`, `village`, `wreck`, `lane`, `here`,
  or `x,z`) at the game's pace or the flags'. `measure/weather/weather.mjs village --hours 1`
  lists each storm's signs and size with the sun and the fires.
- `measure/weather/weather.mjs storms [places] [--days 180] [--list] [--storm-days 3 ...]`:
  counts storms over days of the pace (places by default the village, the
  wreck, the crossing and `across20`, `across40`, `across60`, 20 to 60 km
  across the steering way): how many, the gaps, the time overhead, how many at
  night, their signs (how many bare, how many out of order, the least time
  from the first sign), their sizes (light, great, the gaps between great
  ones); `--waves` adds the highest sea each raised; `--great-share`,
  `--storm-dial` set those. `measure/weather/weather.mjs storms seas seasout` counts at the
  stormy seas' middle and 10 km past its edge, with the share of the time a
  storm is overhead (`--seas-share` and the rest set them).
- `measure/weather/weather.mjs home [places] [--days 180] [--step 60] [--no-sea]`: for each
  place, how much of the time a storm's towers stand in sight (towers of 0.3
  and up within 60 km, the sky's drawing range, and above the horizon; and
  within 30 km), the longest time with none, the strongest wind and the
  highest sea. A place can be `12km@120` (so far from the home island's middle
  on that bearing).
- `measure/weather/weather.mjs passes [--days 180] [--seeds 1,5,9,13] [--overhead]` (W20,
  `Editor/TestKit/StormPasses.cs`): for each seed, the village and three other islands at its latitude (the nearest
  to 30, 60 and 90 km east and west of home, 20 km or more from it and out of the stormy seas), with the home
  waters and the stormy seas each as set and switched off: how many storms' middles came within 1, 3 and 10 km
  while overhead (from its first minute to its last, not faded out turning round home), and with `--overhead`
  how many were overhead at the place. A storm stands over its site, so within 1 km is all or none: whether a
  site lies within about 1.5 km. On 2026-11-27 over 180 days: as set the village met none overhead and none
  within 3 km on all four seeds (274 to 372 within 10 km, the storms beyond the home waters); with `homeShare`
  1 it met 119 or 120 overhead, the islands 119 or 120; the stormy seas switched off moved nothing there.
  `StormPassTests` hold it.
- **A flag the tool would drop is refused (W20):** a name no setting has (`--home-waters 1`), `--name=value`,
  or a setting with no number after it stops the tool with what was wrong (`tools/lib/weather-flags.mjs`);
  before, the table was the default pace's, said as "the default pace", and a switch asked for was not taken.
- **Storms every 0.25 days run together:** at the default `stormMinutes` a storm is over half for about 330 s,
  longer than a period of 0.25 days (300 s), so a place under its own site's storms stays under one storm
  from the first to the end, and `storms` counts one, `WeatherAhead.StormIn` finds no storm coming (it is
  already there). Between sites, where the share dips, each still counts (3 km east of home's middle: 116 in
  30 days).
- `--core` prints a table from the .NET build, `--both` asks both and says
  where they differ; `measure/weather/weather.mjs kept` writes the Editor's kept answers
  (`../../tools/CLAUDE.md`, "Without Unity").
- `measure/weather/weather.mjs kinds`: every kind, its settings and its signs.
  `measure/weather/weather.mjs kind <name> [places] [--days 180] [--list]`: one kind at each
  place (the six of `storms` by default) from its one answer: how much of it at
  the start, how many times it came, the gaps, how long it stayed, its share of
  the time, and its signs: how many bare, how many out of order, the least lead.
  For storms the same counts as `storms`.
- `tools/measure/weather/weather.cs` prints the weather at the start over 45 minutes
  (`WeatherTables.AtTheStart`).

`node tools/measure/weather/pace.mjs` (Play mode, the whole game sped up by the multiplier):

- `day`: four times as fast, a day of 10 minutes and the weather at 2: the
  sun, the fires, the wind at the crossing.
- `storm [--weather-pace 2]`: the raft taken to `lane` and a storm asked for
  in 600 s: when it comes, and the wind and the waves round it.
- `village [--lead 600]`: ties the raft at the dock and brings the village's
  first storms by the weather's start, timing each warning sign against the
  forecast.
- `sizes [folder]`: brings the village's first light, middling and great storm
  over the tied raft 15 minutes ahead: their towers, the first lightning seen,
  a picture of each coming, and through each the wind, the sea, the rain and
  the flashes.
- `village` and `sizes` set the home waters as stormy as anywhere, to bring
  the village's storms.
- `seas [folder]`: looks from the dock toward the stormy seas on a clear day:
  their towers in sight, and a picture.
- `save`; `net <folder>` (two copies of the build, the host at a day of 10
  minutes and the weather at 2; `--home-share <x>`);
  `net <folder> 120 --storm-in 60 [--storm-days 0.75]` has two players meet a
  storm (the report's `storm=`, `stormnow=` and `storms every=`);
  `net <folder> 90 --calm-in 40` a calm (the report's `calm=`: when it reached
  0.95 on each and how far apart the two had it); `net <folder> 120 --fog-in
  40` a fog (the report's `fog=` and `see=`: when it reached 0.5 on each, how
  far apart the two had it and how far each could see).
- `fog`, `fogsave` (B60): the fog section above.
- With pictures (`sizes`, `seas`, `horizon` with a folder) and `net`, `save`, `calmsave`, `fogsave`,
  it takes the graphics lock (`../../tools/CLAUDE.md`).

`node tools/measure/weather/storm.mjs` (Play mode, B07):

- `shots <folder> [--hours 15,18.5]`: the raft skipped to the storm (F8); from
  the deck on a crest, in a trough and looking up, from alongside low and from
  30 m up, at each hour, and a sheet.
- `film <folder> [seconds]`: `FrameMeter.Record` from the deck, and a frame a
  second on a sheet.
- `bolt <folder>`: the clock held at the next strike on the sea, looking at it.
- `flashes [--seconds 60] [--clock 660] [--lit 0.2] [--speed 1] [--times 1] [--many]`
  (`Lightning.Watch`/`Watched`): how many flashes lit the view over the
  threshold, and each strike's distance; how many flashes the storms made
  and how many were drawn, a real second on average and at most in any one
  (`--speed`: F5's hurrying, `--times`: Shift F5's, `--seconds` of real time; `--many`: twenty-five
  storms held round the open sea, F9, not the forced storm's one).
- `glow <folder>`: how much a flash brightens the sky (`sky-and-light.md`).
