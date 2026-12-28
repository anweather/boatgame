# The climate (`Boat.Climate`)

What the air, the sea and the wind are at a place, as plain sums of the world's seed, the place and the hour, and the ice
they melt (#1788, out of the base). It is not the weather in play, which is the sky's, nor the ice wall, which is `../Ice/`.

- **Faces:** none filled: everything is asked (`Warmth.At`, `SlowSun`, `WindBands`, `PrevailingWind`, `StormShape`); the one thing handed in is home's hour (`Warmth.HomeHour`, by `Play/SeaFacesFilled`).
- **May reference:** `Boat.World`, nothing else.
- **Shaders:** none.
- **Tests:** `core/Tests.Climate/`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, the lint, `node tools/make/compile.mjs`.
- **The wind belts:** `WindBands` says which belt a place is in and how its wind comes; `PrevailingWind` (#1745) the wind that blows most there. `StreetWind` is a wind between two walls of rock (briefs 421, 427).
- **The great storm:** `StormShape` (S06) is the ruining storm by its hour at a place; `RuinSaved` where it stands, as one line for the save.
- **The world's warmth (`Warmth`, W09, D57):** the air's and the sea's temperature in degrees, a pure sum every module may
  read and nothing stores. `Warmth.At(place, homeHour, ground, cloud, height, declination)` gives both (`Air` and `Sea`
  alone too); `homeHour` is home's hour from the sky's pace (`pace.HourAt(world, 0)`), the place's own hour worked out
  inside (`LocalHour`: an hour later for every 10 km east). `ground` is `Sea`, `Island` (twice the sea's day swing) or
  `Sand` (2.2 times, a degree cooler on average); `cloud` 0..1 halves the swing when whole; `height` in metres, 0.65
  degrees colder a 100 m. `Latitude(y)` and `SunAtNoon(y, declination)` are the sun's (home 15, the wall 60, the sand
  coast 0); `DailyMean(y)` is the biome's share. The rows are the study's table (`docs/design/studies/temperature-and-ice.md`,
  section 3), by km south of the ice wall's line (`WallLine`, the far view's `IceWall.Line`; a test in `Tests.Far` holds
  them together); home's row sits at home's own place, so home reads 29 at 14 h and 23 at 5 h exactly. `declination` is
  0 until there are seasons. Home's hour for a module that does not use the sky: `Warmth.HomeHour` (the game hands it in,
  `HomeHourNow`, from the sky's pace in `Play/SeaFacesFilled`; noon until then). Read by the valley isle's chemistry
  (W22, `ValleyChem/CellWarmth`). Tests: `core/Tests.Climate/WarmthTests.cs`.
- **The melt rule (`IceMelt`, `IceBody`, W10, D57):** a body of ice (`IceBody`: its size in metres, across, up and along;
  its `Packing`, bare, covered, below deck, straw or sawdust; `Afloat` or lying on something, which keeps its bottom) is
  worn back the same at every open face. `IceMelt.FaceWearAt(place, homeHour, inWater, packing, ground, cloud, shaded,
  height)` is that wear in metres a game day at a moment, from `Warmth`: the air above freezing (20 W a degree), the sea
  where the ice is in it instead (300), the sun under a clear sky while the air is above freezing (100 times the sine of
  the noon sun), divided by the packing (1, 3, 4, 15, 40). `IceMelt.Step(body, place, homeHour, gameDays, ...)` steps a body
  (a game minute is `1.0 / 1440`); `body.After(wear, gameDays)` wears it in one sum while the wear stays the same, and many
  small steps add up to it. `Life(wear)` is the game days left, `Mass` in kg, `Surface` its open faces,
  `MeltwaterLitres(after)` and `MeltwaterPerSecond(wear)` what runs off (a kilogram a litre). The study's worked examples
  are its tests (`core/Tests.Climate/IceMeltTests.cs`): a bare metre block at home lasts about an hour of play. Read
  by the ice handled as cargo (below).
- **Ice as cargo (W24, D57), its plain half; nothing in play calls it yet:** `IceLump` is ice as it is handled (a block in the
  hands, 0.3 m and 25 kg, `HandSide`; or a stack): the body as laid and its wear as a double, so a frame's wear is never lost
  (keep it so: a float on a 4 m stack drops it). `IceStack` is what one bay holds (`IceBay`: where, its room, below deck or not, whether it
  drains to the bilge): `Add` and `Take` blocks (the mass kept, one stack twice as wide as high), `Pack` and `Unpack` straw (a
  bale 0.2 m³, 10 kg) or sawdust (a sack 0.1 m³, 20 kg), `Cover` with a cloth, `Step(weather, seconds)` the litres melted.
  `Packing` is worked out: straw and sawdust count only with enough of it (`Needs`) under a deck or a cover. `IceWeather` is the
  place, home's hour, cloud, ground and height handed to a step. `IceSigns` reads the signs off the ice: `Rounding` 0..1, `Of` (still, drips,
  trickles, runs), `PuddleRadius`. `IceKeeps` is fish on ice (a quarter of the pace, half the fish's weight of ice). `IceSaved` and
  `IceTakenSaved` are its records in the save. Tests: `core/Tests.Climate/IceStackTests.cs`. The rest: `../Ice/` (gathering),
  `../BoatPlan/Stowage.cs`, `../Boats/IceAboard.cs`, `../Goals/IceTrade.cs`.
