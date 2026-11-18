# The weather, the storms and the pace

Code in `Assets/Boat/Scripts/Sea/`. How the weather works, with its numbers
for seed 1 (storm counts, gaps, sizes, the stormy seas, the home waters):
D11's "As built" sections, `docs/adr/0011-weather-is-systems-fronts-and-cells.md`.
This file says where things are and how to set and check them.

## The fronts and the wind (D11)

- `WeatherCells`: lows and highs drifting the steering way, the fronts each
  low drags, cells that build and shower on cold fronts and in warm sectors.
  The wind from the pressure is the wind where you are, and the sea follows
  it.
- Since B50 the storms are `Storms`' (below): a cold front's towers shower and
  never storm (`Pace.StormShare` 0). The fronts' tracks still move each time
  a slot's low is born again (`Pace.TrackSpread`, B48).
- Taking the wind over by hand, in play: `[` `]` `,` `.`; `\` gives it back.
- The starting wind and the first trip's gust replace the weather's wind for a
  while: `../Assets/Boat/Scripts/Land/CLAUDE.md`.

## The pace (`Pace`, B43)

`PaceSettings` holds the world's pace (its own four numbers, and each kind of
weather's settings by their place in the list, below); `Pace.cs` (beside it)
is the part that reaches into the engine. Each kind's settings are declared in
its own file (`Storms.cs`, `LandAndSeaBreeze.cs`); the table is what they
declare (`node tools/weather.mjs kinds` prints it from the code).

| Setting | Default | What | Flag |
|---|---|---|---|
| day's length | 20 (B50) | minutes in a day | `-day-minutes` |
| start hour | | the hour the world begins at | `-start-hour` |
| weather's pace | | the weather against the game clock | `-weather-pace` |
| weather's start | | how far into the seed's weather the world begins | `-weather-start` |
| `stormDays` | 1.5 | days between storms over a place | `-storm-days` |
| `stormMinutes` | 4 | how long one is overhead | `-storm-minutes` |
| `signMinutes` | 6 | how long its warning signs come before it | `-sign-minutes` |
| `quietDays` | 1 | the quiet start | `-quiet-days` |
| `greatShare` | 0.2 | the share of great storms | `-great-share` |
| `stormDial` | 1 | scales every storm's size | `-storm-dial` |
| `seasKm` | 25 | the stormy seas' middle from the home island | `-seas-km` |
| `seasWideKm` | 12 | the stormy seas across | `-seas-wide-km` |
| `seasShare` | 0.8 | share of time a storm is overhead there; 0 takes them away | `-seas-share` |
| `seasGreat` | 0.7 | share of great storms there | `-seas-great` |
| `homeKm` | 6 | how far from the home island's middle no storm comes overhead (B55) | `-home-km` |
| `homeFadeKm` | 4 | how far past that the calm fades out | `-home-fade-km` |
| `homeShare` | 0 | how stormy the home waters are against anywhere else; 1 makes them like anywhere else (a story's storm could raise it later) | `-home-share` |
| `seaBreeze` | 2 | the sea breeze's strength at most, in wind levels; 0 takes it away (B61) | `-sea-breeze` |
| `landBreeze` | 3 | the land breeze's strength at most; 0 takes it away | `-land-breeze` |
| `breezeKm` | 3 | how far out from the shore the breezes reach: whole for the first quarter, gone at it | `-breeze-km` |
| `seaBreezeFrom`, `seaBreezeMost`, `seaBreezeTo` | 11, 15, 20 | the hours the sea breeze begins, is strongest and ends | `-sea-breeze-from`, `-most`, `-to` |
| `landBreezeFrom`, `landBreezeMost`, `landBreezeTo` | 21, 5.5, 11 | the hours the land breeze begins, is strongest and ends | `-land-breeze-from`, `-most`, `-to` |
| `calmDays` | 2 | days between calms over a place; 0 takes them away (B59) | `-calm-days` |
| `calmLeast`, `calmMost` | 4, 8 | how long a calm's dead wind lasts, in minutes, at least and at most | `-calm-least`, `-calm-most` |
| `calmSignMinutes` | 4 | how long the wind eases, step by step, before a calm | `-calm-sign-minutes` |
| `calmKm` | 9 | how far apart the calms' regions' middles are, in km | `-calm-km` |

- `-storm-in <s>` brings the next storm here in so many seconds; `-calm-in
  <s>` the next calm (B59).
- The weather's time is the world's clock times the pace plus the start
  (`Pace.Weather`). The sea's memory of the wind stays on the game clock.
- Read at the start from `pace.json` beside the save (not in a scripted run),
  then the command line.
- The host's pace is everyone's. It is kept in a save (an older save keeps the
  world's storms).
- On the debug panel (F2) for the host to change in play: below the pace's two
  rows, a row (three to a row) for each kind's settings that have a label (the
  storms two, the stormy seas, the home waters, the breezes); changing the day or the storms in play
  moves the storms' times. A button brings a storm in 10 minutes; `keep` writes
  `pace.json`.

## Kinds of weather (`WeatherKind`, W01)

A kind of weather is one class (`WeatherKind.cs`): storms (`Storms.Overhead`,
`storms`), the stormy seas (`Storms.StormySeas`, `stormy-seas`), the home
waters (`Storms.HomeWaters`, `home-waters`) and the breezes
(`LandAndSeaBreeze.Breezes`, `breezes`) and calm (`Calm.Spells`, `calm`, B59). `WeatherKinds` finds every one in
the game's code by itself and orders them by `Order` (a new kind takes a
higher one, so no other setting moves).

- **Its settings:** each a `WeatherSetting` (its name, default, range, what it
  does, and for the debug panel a label and a step, or steps); read with
  `pace[Storms.StormDays]`. From the declarations alone: `pace.json`
  (`PaceSettings.ToJson`, `FromJson`), the command line (`-` and the name,
  dashed: `-storm-days`), `weather.mjs`'s flags (`--storm-days`), the debug
  panel (a row a kind, the settings with a label), the host's share (the pace is
  sent byte for byte, 48 settings at most: `WeatherDials.Count`) and the save
  (by name, `Save.weather`; version 8; an older save's flat names are read). A
  kind a save or a host lacks stays the world's (`Given`, `FilledFrom`).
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
  `pace.json`, the command line, the save and `weather.mjs`.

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
- `weather.mjs breeze [place] [--day <n>] [--light] [--strong]`: a day by the
  game hour (the weather's own wind, the breeze alone, the wind felt, how far
  from straight off the island); `weather.mjs breeze reach`: the breeze along
  the way out from the dock. `pace.mjs breeze [--dawn] [--out <m>] [--minutes
  <n>]` (Play mode): the raft leaving the dock at dawn and at 14 h untied, sail
  up, nobody rowing, and sailing in at 14 h, minute by minute. `pace.mjs
  save` checks the breezes' settings and the breeze at the dock through a save.

## Calm (`Calm`, B59)

- A lattice of calm sites `calmKm` (9 km) apart, each nudged by the seed; a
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
  twentieth). Its signs: the wind eases (0.2), the clouds stand still
  (0.45), the wind eases again (0.7); the clouds' standing still is a
  number only: the sky does not draw it yet.
- It scales the weather's own wind in `WeatherCells.Wind` (so the sea's
  memory of the wind goes still too), the land and sea breezes
  (`LandAndSeaBreeze.Blow`) and the floor of the wind felt (`FeltStrength`,
  0.5 otherwise); `Sky.CalmHere` is the calm where the camera is. None under
  the forced storm or a bench view's held weather (`Systems.weatherTime`
  NaN); the starting wind (B35) still wins until the crew lands.
- How often: about the set rate in the home waters and on the crossing
  (0.98 of it); fewer in stormy waters, where a storm or its signs stand most
  of the time (across20 0.04, across40 0.52, across60 0.71). The user's
  answer (2026-11-17): a lower rate there is right; a calm never meets a
  storm or its signs. `CalmTests` holds the home waters and the crossing to
  0.5 to 2 times, every place to at most 2 and to no storm or sign.
- `weather.mjs calm [places] [--days 180] [--list]`: the calms at each place
  against the set rate, their minutes, the wind in their middles, any met a
  storm, their signs, the regions' width; `weather.mjs <place>` lists each
  calm and its signs with the rest of the weather ahead.
  `pace.mjs calm [--lead 420] [--out 1500]` (Play mode): the raft under sail
  1.5 km off the dock and a calm brought there by the weather's start
  (`WeatherAhead.CalmIn`): its speed and the wind every 30 s, when the wind
  died against the forecast. `pace.mjs calmsave [--lead 40]` (Play mode): a
  calm brought over the camera, saved a minute into it, the pace changed so it
  is gone, the save loaded: the calm back after loading.
- The sea's memory of the wind (`Sky.Past`, the last minutes at the camera's
  place) holds a calm's eased wind and its gust after it has passed: the
  scripted run's open-sea scenes 5, 11 and 15 moved with calms for this,
  though no calm or sign is over them while they play: a calm and its gust
  passed over the open-sea place (2600, -2600) at 90 to 450 s of the
  weather's time, and the sea remembers it from scene 5 (609 s) to 15 (971
  s). With `-calm-days 0` the run is the tip's again.

## The storms (`Storms`, B50)

- A storm site every 8 km, each storming once every `stormDays` at a moment
  fixed by the seed; a place has its nearest site's storm overhead.
- Warning signs in order: cirrus, high veil, grey veil, towers.
- Each storm's size from the seed (`Storms.Size`), its `Kind` light, middling
  or great; what follows from the size: the wind (`Sky.StormWind`), the dark
  (`Local.Dark`), the rain (`Local.Rain`), the lightning (`Storms.Flash`), how
  early the signs begin (`Storms.Lead`).
- The stormy seas: `Storms.SeasMiddle`, `SeasRadius`, `Seas` (how much of
  them a place is).
- The home waters (B55): `Storms.Home` (how much of them a place is), `Kept`
  (the share of a site's storms that come, which ones fixed by the seed), and
  the fronts' wind eased there, `Storms.Calmed` (called from
  `WeatherCells.Wind`: over `HomeKnee`, 13 m/s, it rises ever more slowly
  toward `HomeCeiling`, 18 m/s, wind level 3.7).
- For a tool: `Storms.Strongest`, `SiteAt`.

## Lightning and the storm's look

- `Lightning`: from the storms, fixed by the seed and the clock
  (`Bolt.shader`). `Lightning.Seen` counts each storm's flashes seen. A flash
  lights the whole cloud deck a little as well as round itself
  (`_FlashPlace.w`); flashes fall nearer a storm's middle, about one every 7 s
  at its height (`Lightning.share` 0.35). Thunder plays through `Voices`
  (`../Assets/Boat/Scripts/Sound/CLAUDE.md`).
- A storm's core in the clouds is tall only under its towers (the regional
  tops) and spreads only where it is overcast; its rain is heaviest under
  them.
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
`WeatherAhead.HighestSea` works out the sea's memory of the wind as the game
does.

## Checks

`node tools/weather.mjs` (no Play mode needed, out of Play mode; `here` needs
Play mode):

- `weather.mjs [place] [--hours 3] [--weather-pace 2] [--reach 3.9] [--storm-in 600]`:
  the weather ahead at a place (`crossing`, `village`, `wreck`, `lane`, `here`,
  or `x,z`) at the game's pace or the flags'. `weather.mjs village --hours 1`
  lists each storm's signs and size with the sun and the fires.
- `weather.mjs storms [places] [--days 180] [--list] [--storm-days 3 ...]`:
  counts storms over days of the pace (places by default the village, the
  wreck, the crossing and `across20`, `across40`, `across60`, 20 to 60 km
  across the steering way): how many, the gaps, the time overhead, how many at
  night, their signs (how many bare, how many out of order, the least time
  from the first sign), their sizes (light, great, the gaps between great
  ones); `--waves` adds the highest sea each raised; `--great-share`,
  `--storm-dial` set those. `weather.mjs storms seas seasout` counts at the
  stormy seas' middle and 10 km past its edge, with the share of the time a
  storm is overhead (`--seas-share` and the rest set them).
- `weather.mjs home [places] [--days 180] [--step 60] [--no-sea]`: for each
  place, how much of the time a storm's towers stand in sight (towers of 0.3
  and up within 60 km, the sky's drawing range, and above the horizon; and
  within 30 km), the longest time with none, the strongest wind and the
  highest sea. A place can be `12km@120` (so far from the home island's middle
  on that bearing).
- `--core` prints a table from the .NET build, `--both` asks both and says
  where they differ; `weather.mjs kept` writes the Editor's kept answers
  (`../../tools/CLAUDE.md`, "Without Unity").
- `weather.mjs kinds`: every kind, its settings and its signs.
  `weather.mjs kind <name> [places] [--days 180] [--list]`: one kind at each
  place (the six of `storms` by default) from its one answer: how much of it at
  the start, how many times it came, the gaps, how long it stayed, its share of
  the time, and its signs: how many bare, how many out of order, the least lead.
  For storms the same counts as `storms`.
- `tools/weather.cs` prints the weather at the start over 45 minutes
  (`WeatherTables.AtTheStart`).

`node tools/pace.mjs` (Play mode, the whole game sped up by the multiplier):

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
  0.95 on each and how far apart the two had it).
- With pictures (`sizes`, `seas`, `horizon` with a folder) and `net`, `save`,
  it takes the graphics lock (`../../tools/CLAUDE.md`).

`node tools/storm.mjs` (Play mode, B07):

- `shots <folder> [--hours 15,18.5]`: the raft skipped to the storm (F8); from
  the deck on a crest, in a trough and looking up, from alongside low and from
  30 m up, at each hour, and a sheet.
- `film <folder> [seconds]`: `FrameMeter.Record` from the deck, and a frame a
  second on a sheet.
- `bolt <folder>`: the clock held at the next strike on the sea, looking at it.
- `flashes [--seconds 60] [--clock 660] [--lit 0.2]`
  (`Lightning.Watch`/`Watched`): how many flashes lit the view over the
  threshold, and each strike's distance.
