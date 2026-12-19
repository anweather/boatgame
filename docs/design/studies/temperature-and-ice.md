# Warmth, sun and ice: the world's air temperature, ice that melts by its size, and the ice hauler's run south

A study (W08, #1074, 2026-12-14). The user: "think about how it works in the chemistry engine. The ice should be ice,
and how ice melting works, especially if there's a lot of ice ... hot here and ice melts when it's hotter, a gradient
in different parts of the world ... a mini game where you're an ice hauler bringing ice down south." And later the same
day: "Temperature should be based on daytime too", "our world wraps around: does the sun move around the world?", and
"heat should influence the weather patterns, as in the real world".

**Decided by the user (2026-12-14), written here as settled:**
- **Latitude shapes the biome a little, and sets the sun's height.** How far north or south you are sets how high the
  sun climbs, and nudges which plants and ground an island has.
- **Longitude sets the local time.** How far east or west you are sets the hour, so night sweeps round the wrapping world.
- **Seasons: not now**, but kept open (section 8).

The sums are in the appendix; the body says what a player would see.

## 1. What is there today

- **The world's shape** (W02, the glossary's *world's wrap*): 240 km round east to west, wrapping at the seam (117 km
  east of home); 120 km north to south. The **ice wall** (W03) is a towering ice cliff about 56 km north of home; a
  **sand coast** with a standing sandstorm (W04, W06, not built) is about 64 km south.
- **The clock** (`PaceSettings`, `GameDay`): one hour for the whole world. A game day is 20 minutes of play; a fresh fish
  keeps 90 minutes. The sun's height uses one fixed latitude (15 degrees, `SkyFigures.DefaultLatitude`) everywhere, and
  no season (`SeasonTilt` 0): every day is 12 hours long everywhere, and the ice wall sees home's sun.
- **The chemistry engine** (`packages/com.anweather.chemistry-core`): a cell's **Heat** is not a temperature, only how
  many more ticks it stays hot after lava or a heat spell touched it. **Freezing and thawing** (`World.Weather.cs`):
  thin water (two units or less) freezes while it snows (twice as fast at night) and thaws, and snow melts, in dry
  weather by day; each a counted chance (D41), the same anywhere in the world. Its **ice** is a material that cracks
  and shatters; the 5e **ice wall** spell thaws to dirt and 12 water. Its own day is 24 minutes (`sim.json`), not the game's 20.
- **The island maker** (`Land/BiomeField.cs`): each region's temperature, a 0 to 1 number for choosing biomes, from the
  world plan's cold by row, noise and height, weighted by the plan's `Latitude` input.
- **Ice in the sea:** the ice wall's face (W03); **drifting ice** before it, bergs to growlers, placed by the seed,
  drifting west at 0.15 m/s, none past 12 km off the face, and the wall **calving** a slab every one to two hours per
  250 m stretch (W05); the **iceberg** charm's berg, lasting 20 minutes by its rule (X25); the wall broken by meteors
  and **growing back** from the north (W07, #1073, waiting).
- **Weather** (`Sky/`, `unity/docs/weather-and-storms.md`): lows, highs and fronts drifting (D11); **wind belts** of
  trade and return winds in seeded bands a few km wide (W16); **land and sea breezes** by the hour (B61); **calms** and
  **fog banks** on lattices of sites; **storms** at sites every 8 km. All fixed by the seed, the clock and the place
  (D2). None of it knows how warm anywhere is.

## 2. The sun by place (decided)

**Local hour.** The hour where you are is home's hour plus one hour for every 10 km east (24 hours in 240 km). At home
nothing changes; 30 km east it is three hours later; at the seam it is about noon when home has midnight. Night sweeps
round from east to west once a game day. The seam is where the date turns, but every count of days (deadlines,
spoiling, wages, saves) stays on the one world clock, home's, so no player ever meets a "date line".

**Sun's height.** Latitude, recommended so that home keeps its 15 degrees and its views: the ice wall at 60 degrees,
home at 15, the sand coast at 0 (on the equator). With no season, the noon sun stands 30 degrees up at the wall, long
shadows all day; 75 at home; straight overhead on the sand coast. Days stay 12 hours long everywhere until there are
seasons (longer northern nights need the tilt, section 8).

**How fast a player notices.** The ship laps the world in about 12 hours of play (20 km/h). Sailing west she gains
about two-thirds of a local hour each game day: her day lasts 20.6 minutes instead of 20; sailing east, 19.4. Nobody
feels that. What players notice is arriving: a city 60 km east keeps its market six hours ahead of home's; a crew that
left at dawn and sails east for an hour of play lands in the evening. Sailing north, the noon sun visibly drops.

**Two players far apart** (D19, each masters their own sea far apart): each sky is worked out at its own eye from the
shared clock and the place, so one in daylight and one in night is fine for co-op and needs nothing sent. Two players
near the same island share its hour, so a shared city's people agree.

**What it costs.** About 17 game files read the one hour (`HourAt`): the sky and sun, the night sky and moons
(`Sky`, `SkyInScene`, `NightStars`), the land and sea breezes, the weather ahead, fog's dawn hour, the people's days
in Talk and the cities (`TalkSettings`, `CityCrowd`, `CityPeopleFace`, `CityIndoorsShown`, `TalkWeather`), the
castaway and the deeds, the tour and the golden views, and the tools (`WindsTool`, `TalkTool`, `WeatherTables`).
Each must ask "the hour here" with a place instead of "the hour". Saves change nothing (they keep the world clock).
Golden views taken at home stay the same; views elsewhere move by their longitude and are taken again once.

## 3. The world's air temperature

One plain function every module reads: **air and sea temperature at a place and a moment**, from:
1. **Latitude**: a base read off the table below by distance south of the ice wall, straight lines between the rows.
2. **The day**: the local hour (section 2). Coldest just before dawn (5 h), warmest at 14 h. The swing is set by the
   sun's height and the ground: about 3 degrees either way at sea, 6 on an island, 11 on the sand.
3. **Sun or cloud**: under cloud the swing is halved (cloud keeps the night warmer and the day cooler) and the sun
   warms nothing.
4. **Height**: 0.65 degrees colder for every 100 m up (the real air's rate): a 600 m peak at home is 4 degrees cooler.
5. **The sea**: its own temperature by latitude, which does not swing by day or weather (the sea lags), and never
   under -1.8 (where salt water freezes).

It is a pure function of the place, the world clock and the weather, so every peer gets the same number and nothing is
stored or rolled (D2). Latitude feeds the biome too: the island maker's temperature takes this table's daily mean as a
light part of its blend (the plan's `Latitude` weight), so the south has a few more dry islands and the north fewer
palms, without moving home's island.

| Where | From the wall | Sun at noon | Air at 14 h (clear) | Air at 5 h | Sea |
|---|---|---|---|---|---|
| The ice wall's face | 0 km | 30° | -4 | -12 | -1.5 |
| The drifting ice's outer edge | 12 km | 40° | 3 | -3 | 0 |
| Halfway to home | 30 km | 54° | 15 | 8 | 10 |
| Home | 56 km | 75° | 29 | 23 | 26 |
| The south seas | 86 km | 82° | 34 | 25 | 28 |
| The sand coast (at sea; on the sand) | 120 km | 90° | 36; 41 | 26; 19 | 29 |

Frost is met only in the last 15 km before the wall; ice that leaves it starts to melt within a few km.
**Its signs** (no number on screen, D2): breath clouding and frost on the rail and rigging near the ice; mist where
warm air crosses the cold sea; a heat shimmer over hot sand; sweat-dark cloth and slack sails in the hot noon.

## 4. The melt rule

**Ice melts at its surface and lasts by its size.** Each exposed face of a body of ice wears back at the same rate,
set by what touches it. So a block's life is its size divided by twice that rate: a 2 m block lasts twice as long as a
1 m block (and weighs eight times as much). The other side of it: a block loses half its weight in the first fifth of
its life, as its faces wear in from every side; the last of it goes quickly.

How fast a face wears, per game day (20 minutes of play), from real physics simplified (appendix):
- **In air, in a breeze:** about half a centimetre for every degree above freezing. Below freezing, nothing melts.
- **In the sea:** about 8.5 cm for every degree above freezing: fifteen times faster than air.
- **In sun:** up to 2.8 cm more a day under a clear sky, less as the sun is lower; nothing in shade or under cloud.
- **Packing** divides it: under a sailcloth cover a third (no sun, still air); below deck a quarter; below deck in
  straw a fifteenth; in sawdust a fortieth (real sawdust is closer to a hundredth: softened so packing is a choice).

**Its signs** are the melt itself, exact and seen: edges rounding, a drip and then a run of water, a puddle and a dark
wet deck (the patches under it soak, D38, and grow slick), meltwater in the bilge, the boat riding higher as her cargo
lightens, a notch cut at a berg's waterline.

**Worked examples** (one-metre block, bare on deck in a breeze, a mix of day and night, clear weather):

| Where | Wears a face, a game day | A 1 m block lasts | Thrown in the sea, it lasts |
|---|---|---|---|
| At the wall | 0 | for ever | for ever |
| The drifting ice's edge | 1.5 cm | 33 game days (11 h of play) | for ever |
| Halfway to home | 8.7 cm | 6 game days (2 h) | 12 minutes |
| Home | 17 cm | 3 game days (1 h) | 4.5 minutes |
| The sand coast | 20 cm | 2.5 game days (50 min) | 4 minutes |

- **The run from the wall to home** in the ship (56 km, 2.8 hours of play): a face wears about 66 cm. A bare block on
  deck melts away about 10 km short of home.
- **A ship's load:** a stack 4 by 4 by 2 m (29 tonnes). To home: bare on deck 30% arrives; below deck 77%; in straw
  93%; in sawdust 98%. On to the sand coast (another 64 km): bare on deck nothing; below deck 33%; straw 77%; sawdust
  91%. But packing takes room: straw a third more, sawdust nearly three-quarters more. In the same space: **to home,
  carry it bare below deck** (most ice arrives); **to the sand coast, pack it**, straw or sawdust about alike.
- **Meltwater:** below deck, the melt runs to the bilge: about 1.5 litres a second by the time she nears home, a
  bucket every six seconds. A bare load is a slow leak to bail.
- **A drifting berg** stays its size in the cold water by the wall (so W05's pieces need no melt). One pushed south, a
  10 m bergy bit in the halfway sea, lasts about 6 game days (2 hours of play). The charm's berg at home would last
  about 3 hours of play by this rule; its rule says 20 minutes (decision 8).
- **The wall's bite** (W07): at the face nothing melts (sea and air below freezing), so a bite fills back only by the
  ice flowing south. At 40 m a game day (the fastest real glacier, Jakobshavn's), 2 m a minute of play: a 20 m bite
  fills in 10 minutes; calving takes back about 1 m of face an hour. W07 sets the bite; the bay a crew can dig is its
  bites less 2 m a minute.

## 5. How the chemistry engine reads it

- **Big ice is a bulk sum.** A body of ice (a block, a stack, a berg) is one record: its size, its packing, where it
  is. It is stepped once a game minute by the melt rule, or worked out in one sum while conditions stay the same, as
  W05's drifting pieces can be (each piece's size from its seed and age). Hundreds cost nothing. A stack melts as one
  block of its outer shape (the inner blocks are kept by the outer).
- **Cells only near players.** Where a body of ice lies on woken chunks (a chunk wakes within a reach of a player: the
  valley isle's 4 chunks, about 400 m), its melt becomes water units on the cells under and beside it, which run,
  pool, soak and freeze by the engine's own rules. Asleep, only the bulk sum runs, and a woken chunk catches up.
- **Freeze and thaw read the temperature**, not only snow and night: thin water freezes faster the further below
  freezing, thaws faster the further above, through the same counted chance sites (D41). The weather's snow falls as
  rain above about 1 degree, so there is no snow at home but on high peaks. One temperature a chunk a game minute
  (the air barely changes over 100 m): about 81 calls a beat for a player, nothing to store.
- **The valley's night** comes from home's local hour, not the engine's own 24-minute day.
- **Cell Heat stays** as it is (hot for some ticks); no cell keeps a temperature of its own.

## 6. Heat and the weather

The weather stays fixed by the seed, the clock and the place (D2): temperature is itself such a function, so weather
that reads it is too. Cheapest first:
- **Land and sea breezes** (cheap): today a fixed shape by the hour. Scaled by how much warmer the island is than the
  sea: strong on a sunny hot island, weak under cloud, none in the cold north. With local hour they keep each
  island's own time.
- **Fog where warm air meets cold sea** (cheap): fog sites weighted by the air's warmth over the sea's: thickest in
  the band before the ice wall (W03's mist, given a reason), and off cold water on warm days. Its sign is the same bank.
- **Calms** (cheap): calm sites likelier in the slack between belts and in the hot south's noon.
- **Afternoon thunderstorms over hot islands** (medium): a hot, high island builds a tower from late morning,
  showers and lightning from 14 to 17 h, gone by dusk; which days from the seed, more on clear hot ones. Its sign
  is already drawn: the island's heaped cloud, darkening at its base.
- **The great winds** (deep): in a 120 km world, a real planet's winds simplified: a **trade wind** from the
  north-east into the hot south (air drawn toward the hot coast and turned west); **westerlies** across the middle;
  a cold **ice wind** sliding off the wall from the north, strongest before dawn. Today's belts (W16) are seeded
  bands; this lays them by latitude. It changes the wind everywhere, so home's wind must be kept (`HomeWindTests`).
- **Storms born where hot and cold meet** (deep): storm sites likelier where temperature changes fastest, the band
  20 to 40 km south of the wall, as the real storm track lies between the cold and the warm; fewer in the steady
  south. Moves where the stormy seas are, so it waits on a measure of today's.

## 7. The ice hauler

**The run.** Gather ice in the drifting ice before the wall (break growlers and bergy bits, or brave a calving face
for clean blocks, its cracks and trickles the warning), load it (by hand, small blocks; the ship's tackle, big ones),
pack it, sail south and sell where it is hot. A canoe carries a few blocks; the ship a load.

**Its choices.** How much (more ice, a heavier, slower boat; but a big load keeps better for its weight); how to pack
(bare carries most, packing keeps most, the run's length decides); the route (straight south, or through fog and cloud
that keep it cool, or by night); speed (every hour sailing is melt); where to sell (the first warm port, or the far hot
coast that pays more for less ice); and bailing the meltwater on the way.

**What it needs.** From the trade (D25): ice as a good; a stall's price rising with its heat (nothing where it is
cold, about twice home's on the sand coast), with a glut; buyers (fishers, since ice keeps a fish fresh longer; a
city's ice house; the rich south). From the boats: cargo room and weight on the hull sums, the melt to the bilge, and
straw and sawdust as goods (sawdust from the village's saw, straw from the farmed islands, D30). Words: the glossary's
**hold** is the water a boat takes before she is full, so cargo room needs its own word (proposed: **stowage**).

**Its history.** Frederic Tudor, Boston's "Ice King", shipped 130 tonnes of pond ice to Martinique in 1806 and lost
money as it melted; he learned to pack it in sawdust (a sawmill's waste), and in 1833 his *Tuscany* landed about 100 of
180 tonnes in Calcutta after four months. Ice cut from New England ponds with horse-drawn ice ploughs went round the
world for the rest of the century, until machines made ice.

**A paper test first** (PROTOTYPES.md's way): P8, *the ice run*. A strip of twelve 10 km bands from the wall to the
coast, each with its warmth and a stall's price; blocks as paper squares that shrink by a printed melt chart per band
and packing; a boat card's room; three runs by two players. It answers: is there a real choice between carrying more
and packing better, and between the near port and the far one? Can the melt be read without sums? Is a run worth an
hour of play?

## 8. Later: seasons

The planet would be tilted like Earth's (about 23 degrees), so the season comes from how directly the sun falls.
`SkyFigures` already has the sun's declination (its height over the year) with the tilt set to 0, and the sky has a
year of 48 game days (16 hours of play). With a tilt: the north's days shorten to about 7 hours in its winter and
lengthen in summer; temperatures swing most in the north; the wall's summer brings melt at its foot, more calving
and a wider belt of drifting ice, its winter freezes the sea out from it. **Kept open now:** the temperature function
takes the sun's declination as an input (0 today), its base is written as a mean plus a sun-driven part, the wall's
growth reads the temperature rather than a constant, nothing assumes 12-hour days (sunrise from `SkyFigures`), and
saves keep only the world clock.

## 9. The decisions for the user

**Decided** (the user, 2026-12-14, D57): the recommendation, in bold, in every one.
1. Which clock does ice melt on? **The game's day, as fish spoil (a bare 1 m block lasts an hour of play at home)**; or the world's seconds (ice barely melts on a run: no game); or a dial between.
2. How cold and how hot? **The table as written (frost only in the last 15 km, home warm, the coast hot)**; or milder (frost only at the wall's foot); or harsher (frost 30 km out, snow on high islands).
3. How strong is packing? **Softened (sawdust a fortieth): the run's length decides whether to pack**; or real (a hundredth: packed ice never melts, only room is the choice); or two steps only (covered or bare).
4. Where does the sun's height go? **Home kept at 15 degrees, the wall 60, the sand coast 0 (home's views unchanged)**; or a straight line, the coast 0 and the wall 60 (home at 32 degrees, its look changed).
5. Snow only where it is cold? **Yes: rain above about 1 degree, snow at home only on high peaks**; or snow anywhere, as the weather says.
6. How far do the great winds follow the heat? **The edges first: a trade wind by the hot coast and an ice wind off the wall, the middle's belts as now**; or latitude bands everywhere; or none.
7. Storms born where hot meets cold? **Later, after a measure of where the stormy seas are today**; or now with the winds; or never.
8. The charm's iceberg? **Stays a spell, 20 minutes**; or melts by the rule (about three hours at home).
9. The ice hauler? **A paper test (P8) first, then build**; or build straight after the melt rule.

## 10. The tasks it splits into

In order, each with what it proves:
1. **The temperature function** (S, core): air and sea by latitude, local hour, cloud and height; tests read back the
   table in section 3, and the same answer on every peer.
2. **The melt rule** (S, core): a body of ice by size, packing and place, stepped exactly; tests read back section
   4's examples (the 1 m block, the stack, the meltwater).
3. **Local hour and the sun by place** (M): the hour asked with a place by all ~17 readers; the sun's height from the
   eye's latitude; the valley's night from home's hour. Proves: night sweeps round; the seam joins; home's golden views
   unchanged.
4. **P8, the ice run** (S, paper): answers section 7's questions before cargo is built.
5. **The chemistry reads warmth** (S): freeze and thaw by temperature, snow as rain where warm, one value a chunk.
   Proves: thin water freezes by the wall and not at home, with the same counted chances.
6. **Breezes, fog and calms by heat** (S): the cheap weather of section 6. Proves: no breeze in the cold north, fog
   thickest before the ice, home's first hour as before.
7. **Ice as cargo** (M): ice gathered and cut by hand, stowed, packed, melting with its signs, meltwater to the bilge,
   weight on the hull; sold at stalls priced by heat; ice keeps fish. Waits on 2 and 4.
8. **Afternoon thunderstorms over hot islands** (M): towers by the hour, from the seed, with their signs.
9. **The great winds by heat** (M): the trade wind and the ice wind; storms by heat after it, if decision 7 says so.
10. **Seasons** (later): the tilt, once the rest stands.

W07 (the wall growing back) takes its flow from section 4.

## Appendix: the sums

| Quantity | Value | Where from |
|---|---|---|
| Ice's latent heat | 334 kJ/kg | to melt it, without warming it |
| Ice's density | 917 kg/m³ | so 306 MJ melts a cubic metre |
| Wear of a face | 0.0282 cm a day per W/m² | 86,400 s ÷ 306 MJ/m³ |
| Air on ice, in a breeze | 20 W/m² per degree | heat transfer, moving air (still air about 5) |
| Sea on ice | 300 W/m² per degree | heat transfer, moving water |
| Sun absorbed, averaged over a block | up to 100 W/m² × sin(sun's height) | wet ice keeps about half the sun |
| Sawdust, 30 cm | about 0.2 W/m² per degree | conducts 0.06 W/m per degree; a hundredth of bare |
| Air's fall with height | 0.65 degrees a 100 m | the real air's rate |

- **The melt rule:** a face wears `w = 0.0282 × (20 × T_air + 300 × T_sea + sun) × packing` cm a game day, each
  temperature counted only above 0, the water's only where the ice is in it. A block of side `a` lasts `a / 2w` game
  days; its weight left is `(1 - t / life)³`.
- **The temperature:** `T = base(latitude) + swing(local hour, ground, cloud) - 0.65 × height / 100`, the base read off
  section 3's table, the swing a curve lowest at 5 h and highest at 14 h, halved under cloud. The sea: `base_sea(latitude)`.
- **The local hour:** `home's hour + 24 × (km east of home) / 240`, taken round 24.
- **The game day:** these are real rates per day, run on the game's day (20 minutes of play), as spoiling is; that is
  decision 1.
