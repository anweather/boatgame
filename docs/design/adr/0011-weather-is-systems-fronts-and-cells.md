# D11. Weather is systems, fronts and cells, and every cloud has its place (2026-11-14)

**Status:** Accepted (step 2 built, step 1 partly; storms reach every place, B48; a storm about every day and a half, B50; none over the home waters, B55; land and sea breezes, B61; one pattern for a kind of weather, W01; a storm about every 45 minutes with 15 minutes of signs and a calm lane to the nearest great city, K17; see "As built")

- **Decision:** the weather is three things at three sizes, each a pure
  function of the seed and the shared clock (D2, D3), and each cloud type
  appears where real weather puts it. This takes over from D10, which
  keeps its weather cells as the smallest of the three.
  - **Pressure systems:** a few **lows** and **highs**, far bigger than
    a weather cell, drifting over the map. The wind
    blows round them (its direction from where the systems are, its force
    from how close together they are), so the wind turns as a system passes.
  - **Fronts:** each low drags a **warm front** and a **cold front**. What
    the sky is depends on how far ahead of or behind the front you are.
  - **Weather cells** (D10): showers and storms, now born where the air is
    unstable: along a cold front, in warm damp air, by islands in the
    afternoon. Never everywhere at once: one or two towers in view.
- **Every cloud type, and where it lives:**

  | Cloud | Looks like | Where | What it tells a sailor |
  |---|---|---|---|
  | Cumulus | Small heaps, flat bases | Fair weather, in a high, behind a cold front | Settled |
  | Towers (towering cumulus) | A piled mass kilometres tall | A building cell | A shower or a storm in minutes |
  | Cumulonimbus | A mountain with an anvil, rain under it, lightning | A cell that became a storm; a line of them on a cold front | Gale, rain, a high sea: go round |
  | Stratocumulus | A deck of cells with cracks of blue | Damp air, the edges of a high | Dull, steady |
  | Stratus | A low grey sheet without features; fog when it touches the sea | Warm damp air over the sea | Poor sight; land and reefs hidden |
  | Nimbostratus | A thick dark sheet, steady rain | At a warm front | Steady rain, wind rising |
  | Altocumulus | Small puffs in patches, high | Ahead of a front, or after one | Change coming |
  | Altostratus | A grey veil; the sun a dim disc | A few minutes ahead of a warm front | Rain soon |
  | Cirrus | Thin streaks, very high | Far ahead of a warm front; blown off an anvil | The first warning sign, about ten minutes out |
  | Cirrostratus | A milky veil, a halo round the sun | Ahead of a warm front, after the cirrus | A front is coming |
  | Cirrocumulus | Fine ripples, very high (a mackerel sky) | Ahead of a front | Change coming |

- **A warm front passing**, in order: cirrus, then cirrostratus (the halo),
  altostratus (the dim sun), nimbostratus and steady rain with a rising
  wind, then the wind turns and it's warm, damp and dull (stratus,
  stratocumulus). **A cold front passing:** a wall of towers and
  cumulonimbus, a squall and a sudden turn of the wind, then cold clear air
  with small cumulus and far sight. Both are sequences a crew can learn and
  act on: the warning signs (D2).
- **Storms are more than a cloud:** lightning seen before thunder is heard
  (the gap is the distance), a gust front running out ahead of the rain, the
  sea darker under it, and **swell** from a far storm arriving before its
  wind (the warning sign D10 left for later).
- **The time of day** comes from the shared clock, so towers by islands in
  the afternoon is a rule to learn.
- **Why:** the user wants every kind of cloud and realistic weather patterns
  and storms. One sky made thicker or thinner can't do that: a stratocumulus
  deck, a warm front's veil and a thunderstorm are different weather, and
  what makes them worth having in this game is that each one means something
  about the next hours (docs/design/IDEAS.md, "Read the sea";
  `docs/design/reports/Realistic sky and weather.md`).
- **Quick, not hyper-real** (the user): weather rolls in about **ten
  minutes** of play after its first warning sign, a front's cirrus or a cell's first
  towers. Sizes and speeds are the game's, not the Earth's (real systems are
  a thousand kilometres across and take days): whatever makes ten minutes
  from the first warning sign to arrival at sailing speeds. The exact numbers are guesses
  until played.
- **The wind comes from the weather** (the user): its direction and force
  are the pressure systems', so it turns and rises as they pass. The test's
  wind keys still take it over by hand.
- **Test first on paper:** whether a crew can read a front's sequence in
  time to act belongs in P2 (the crossing): a forecast strip with a front on
  it. Worth doing before much tuning in Unity.
- **Build order** (each step leaves the sailing test better):
  1. The missing clouds in the shader, each seen in `tools/views/sky.mjs`: stratus
     and fog, nimbostratus, altostratus and cirrostratus (veils that dim the
     sun, with a halo), cirrocumulus, a better anvil; a second regional
     texture for the high and middle sheets.
  2. `WeatherCells` grows into the systems: lows, highs and fronts from the
     seed and the clock, writing the regional textures; cells born where the
     air is unstable; the wind from the pressure.
  3. The storm's other warning signs: lightning and thunder, the gust front, swell.
  4. The time of day from the shared clock.
- **As built (step 2, `WeatherCells`, 2026-11-14):** the numbers are first
  guesses, to be judged in play.
  - **Systems:** lows on a staggered grid 100 km along the steering way by
    120 km across, drifting the steering way (fixed by the seed: 293 degrees
    for seed 1) at 20 m/s. Each slot lives about 2.5 hours (deepens over the
    first quarter, fills over the last), one generation in five empty; highs
    50 to 70 km across sit between them on longer lives, drying their middle
    and decking their rim where the air is damp.
  - **Fronts:** straight rays from the low, 70 km long, bent back toward the
    far end and wobbling a little: the warm front 55 degrees right of the
    steering way, the cold front 125 degrees, the warm sector between. Each
    moves over a place at about 16 m/s. Ahead of the warm front: cirrus from
    22 km, the high veil from 14 km, the grey veil from 9 km, the rain sheet
    from 3.5 km to just behind it; drier low air 10 to 28 km ahead so the
    first warning signs are seen. The warm sector is damp and dull (a deck, stratus
    0.7). The cold front is a band of heaped cloud 2 to 5 km ahead of it,
    then clearer air for 25 km behind. Round the low's middle a rain shield
    (7 km), the grey veil (12 km) and the high veil (16 km).
  - **Timing at one place:** the high veil overhead about 10 minutes before
    the rain; the warm sector 15 minutes; the cold front 15 minutes later.
  - **Cells:** two on each cold front, 2.5 km ahead of it, half a life apart
    (so one storms at a time), each storming three times in five; one tower
    in the warm sector that only showers. Lives of 30 to 40 minutes. Never
    more than two storms within 40 km of a place (tested).
  - **The wind:** the gradient of a pressure field (lows a bowl, highs a
    dome, each front a V-shaped trough) turned along the lines of equal
    pressure and a little in toward the low (northern hemisphere), with a
    3 m/s breeze under it all, rising 70% under the rain sheet, and a squall
    of 9 m/s at the cold front. It veers about 55 degrees at the warm front
    and 90 at the cold. The sea takes it in half steps of wind level (a storm
    cell adds its gale) and sixteenths of a turn. The clouds drift the
    steering way at 8 m/s whatever the wind does, so nothing in the sky jumps
    when it turns.
  - **The start:** for the clock's first hour a low is placed so its warm
    front's veil is overhead at the start a minute in, its rain at about 11
    minutes, its cold front at about 31, with a tower building in its warm
    sector 30 km east that storms from about 8 minutes.
- **As built (B48, storms reach every place, 2026-11-17):** until now a low stood within 12% of its slot's
  middle, so each place kept the same distance to the side of the lows' tracks for ever, and the home waters lay
  between tracks: no storm over them in 30 days. Now, each time a slot's low is born again (about every 2.5
  hours) its track lies anywhere across the slot (`Pace.TrackSpread`, 0.5 of the 120 km), along it as before.
  This was chosen over a slow sideways drift of the whole grid because it needs one number, keeps the grid's
  search as it was (a low still stands inside its own slot), and gives every place the same long-run share
  instead of a sweep that would leave a place out for days at a time. Three in four of a cold front's towers now
  become storms (`Pace.StormShare`, was three in five), and none that lives in the seed's weather's first 40
  minutes does (`Pace.QuietStart`, the quiet start; the start's own low and its tower are as they were). For
  seed 1 over 30 days of game time: 9 storms over the village, 10 over the wreck and the crossing's middle, and
  7 to 14 at the ten other places measured, up to 60 km off; the first over the village at 2 d 4 h 50 min. Still a pure
  function of the seed, the clock and the place; `tools/measure/weather/weather.mjs storms` counts them. The storm skip point
  (F8) still forces its storm.
- **Amended (2026-11-25, K17): rarer storms, longer signs, and a calm lane to the city.** The user, on the loop's pace:
  a storm over any spot about every 45 minutes of play (30 before), 15 minutes of warning signs (6 before), and a
  calmer lane of sea along the line from home to the nearest great city. So `stormDays` is 2.25 (45 minutes at a
  20-minute day) and `signMinutes` 15 (a great storm's up to half as long again). The **home lane** is a kind of
  weather of its own (`home-lane`, `Storms.HomeLaneWaters`): the line from the home island's middle to the nearest
  great city's island (`HomeLane`, from the world's plan: the island maker's layout and cities, seed 1's green downs
  city 21.8 km off), from the home waters' edge out; a storm site within `laneKm` (4) of it storms only `laneShare` (0)
  as often as anywhere, fading back over `laneFadeKm` (4), and a storm drifting toward it turns along it rather than
  come nearer than its own site, weakening as it would have come in (as round home). The same for every player, fixed
  by the seed. Seed 1, 100 hours: none overhead on the lane's line (82 before), 20 km off it one every 45 minutes (30
  before), the first sign a median 17.7 minutes before (7.5).
- **As built (B50, a storm about every day and a half, 2026-11-17):** the user wants days of 20 minutes and a
  storm over a place about every 1.5 of them (30 minutes of play), some by day and some by night, each still with
  its signs. The fronts cannot give that: a place meets at most six or seven cold fronts a day of 86400 s, and
  hurrying the weather's pace makes a storm pass in seconds. So storms are now their own layer (`Storms`), not the
  fronts' towers:
  - **Where:** storm sites on a triangular lattice 8 km apart, fixed in the world, each nudged up to 1.2 km by the
    seed. A storm stands over its site; it does not drift.
  - **When:** each site storms once in each period of the pace's `stormDays` (1.5 days of the day's length), at a
    moment in the period fixed by the seed: spread over up to 60% of the period (less when a storm's whole life,
    signs to fading, would not fit), so a place's gaps run about 19 to 40 minutes; a site's neighbours take their
    turns a third of a period apart. 1.5 days is 36 game hours, so one storm and the next fall near opposite hours,
    shifted by the spread: about half of them are at night.
  - **Over whom:** a place belongs to its nearest site. That site's storm is wholly over it well inside the site's
    ground, half at the ground's edge, and fades out over 2 km beyond. So the storm overhead (over 0.5) at a place
    is always its own site's, once a period, and its neighbours' storms are seen close by. A soft share summing to
    one was tried first: where three sites' grounds meet each had a third, and places there never had a storm.
  - **Its shape in time** (the pace's `signMinutes`, `stormMinutes`): cirrus thickening from the signs' length
    before, the high veil at 0.8 of it, the grey veil at 0.55, its towers building from 0.35, the storm overhead
    for the set minutes (and about a minute of its edges), then the veils go over 2.5 minutes and the cirrus over 4.
    The signs are the storm's own anvil spreading, over its site's ground, so none comes bare.
  - **Its clock:** the weather's time over the weather's pace, so the weather's pace hurries the fronts and not the
    storms, the day's length sets the interval, and the weather's start moves the storms with the rest (`StormIn`
    still works). None is overhead in the quiet start (`quietDays`, 1).
  - **Given up:** "one or two towers in view" and the cold front's line of storms. A cold front's towers now shower
    and never storm (`Pace.StormShare` 0), and the storms do not move with the systems: a crew can read one coming
    and get into shelter, not sail round it. About a third of all play has a storm coming or overhead, as asked.
  - **Sizes** (part b): each storm has a size from the seed, 0 to 1. One in `greatShare` (0.2) is great (0.8 to
    1), the rest 0.65 times a square of a number from the seed (so most are light); `stormDial` scales them all.
    The size sets the storm's wind (`Sky.StormWind`, a table: light 2.6 to 3, middling to 5.05, great 5.05 to
    5.35, the storm's wind taking over from the place's own as the storm comes overhead, wholly from three quarters
    of a storm overhead (part c: at the edge of a site's ground a storm is over a place only partly, and its wind
    had followed that, so a great storm there blew like a middling one), never lowering it), how
    dark it is (`Local.Dark`), its rain (`Local.Rain`), its lightning (`Storms.Flash`: none under a third, all of
    it at 0.75, and a great one's towers flash before it comes) and its signs (a great one's begin half as long
    again earlier, its towers stand taller and wider). The wind table was cut to keep the waves in the spec's
    bands: at "wind level 5.5 and up" the great storms raised 8 to 8.9 m in their 5.5 minutes, over the spec's 6
    to 8 m, so they blow 5.05 to 5.35 and raise 7.1 to 7.9 m. The forced storm (F8) is a great one (size 1).
  - **The stormy seas** (part c): how often storms come is a value of the site. A site inside the region (its
    middle `seasKm` from the home island's middle, the way the seed says, `seasWideKm` across) has storms 16 minutes
    long, one after another, so that a storm is overhead `seasShare` of the time (0.8), most of them great
    (`seasGreat`, 0.7); a site is the more of the region the nearer it is, fading out over 4 km past the edge. For
    seed 1 its middle is 24.9 km from the dock, bearing 111 degrees: a storm overhead there 77.6% of 60 hours, and
    from the dock on a clear day five of its towers stand 21 to 29 km off. 10 km past its edge the count is the
    world's own (119), and with `seasShare` 0 it is gone.
  - Seed 1 over 180 days of 20 minutes (60 hours): 119 storms at each of the village, the wreck, the crossing and
    three places 20 km apart (one every 30.3 minutes), gaps 17 to 42 minutes, 4.3 to 5.5 minutes overhead, 45 to 55%
    at night, none bare, the first sign at least 6.5 minutes before. `tools/measure/weather/weather.mjs storms` counts them.
- **As built (B55, peaceful home waters, 2026-11-17):** the user, after B50: storms every half hour near the islands
  were too many; more peace near home, but for the first trip's gust, with storms to see in the distance. So the
  home waters are the stormy seas the other way: a storm site within `homeKm` (6 km) of the home island's middle
  storms only `homeShare` (0) as often as anywhere, fading back to the world's rate over `homeFadeKm` (4 km) beyond
  (`Storms.Home`, `Kept`: which of a site's storms come is fixed by the seed, so a share between 0 and 1 thins them
  without chance). The starting island and the whole first trip are inside. Their weather is the fronts' only, and
  the fronts' strongest wind is eased there too (`Storms.Calmed`, from `WeatherCells.Wind`: over 13 m/s the wind rises
  ever more slowly toward 18 m/s, wind level 3.7): the fronts alone had blown level 4.1 at the village once in 60
  hours and raised 2.6 m. The storms beyond stand on the horizon: from the village a storm's towers are within the
  sky's drawing range 99.5% of the time after the quiet start. With `homeShare` 1 everything is B50's. The first
  trip's gust is not a storm and is unchanged. Seed 1 over 60 hours: no storm at the village, the wreck or the
  crossing; 119 at 12 km in three directions; 12 to 55 at 8 km; the stormy seas as they were. A storm that comes
  into the home waters by the story (S02) would raise `homeShare`.
- **As built (B61, land and sea breezes, 2026-11-17):** near an island the wind follows the day
  (`LandAndSeaBreeze`, added to the weather's wind for the wind now: `Sky`, `WeatherAhead`): a land breeze off it
  from 21 h, strongest at 5.5 h, to wind level 3, blowing until 11 h (the user's stronger, longer land breeze), then a
  sea breeze onto it from 11 h, strongest at 15 h to level 2, gone by 20 h; whole for a high island, half for an atoll
  or a cay, none for an islet; whole for the first 750 m from the shore and gone at 3 km; each island's breeze added,
  a farther one's the less (averaged, a cay 460 m off the home island had halved the village's); where it blows fully
  it takes half the weather's own wind's place, gives way as that wind rises from level 2 to 4, none in a storm. It is
  not in the sea's memory of the wind, so it raises no waves (off a shore there is too little sea). Nine settings
  beside the pace's, shared and saved. A raft leaving the dock at dawn makes about 600 m in 6 minutes (the user
  accepted it for the spec's 1 km).
- **As built (W01, a kind of weather is one pattern, 2026-11-17):** storms, the stormy seas, the home waters and the
  breezes are each a kind of weather (`WeatherKind`, `WeatherKinds`): each declares its settings (name, default, range,
  what it does, how the debug panel steps it) beside its code, and the pace holds them by their place in the list
  (`PaceSettings[setting]`, 48 at most, sent byte for byte); `pace.json`, the command line (`-` and the setting's name,
  `-storm-days`), `weather.mjs`'s flags (`--storm-days`), the debug panel's rows and the save (by name, version 8; an
  older save's flat names read) all come from the declarations. Each answers how much of it is at a place at a moment
  (`Here`), and from that one answer `WeatherKinds.Spells` and `Next` find when it comes and goes (`WeatherAhead.Storms`
  and `NextStorm` use them); its warning signs are listed in order with their lead times (the storms': cirrus, the high
  veil, the grey veil, the towers, from 1, 0.8, 0.55 and 0.35 of the lead) and `WeatherKinds.SignsBefore` reads them for
  any kind (`weather.mjs kind <name>`: how many bare, how many out of order). Nothing they do changed: the core's kept
  answers, the tables and the scripted run are the same.
- **As built (B59, calm, branch only, 2026-11-17):** calm is a kind of weather (`Calm`): about once every two days at
  a place the wind dies for 4 to 8 minutes over a region 6.5 to 8.6 km across, with its signs from 4 minutes before
  (the wind easing in steps), the wind back after it in a gust. It scales the fronts' own wind, so the sea's memory
  goes still. It never meets a storm: each calm is placed in a stretch of its period with no storm's sign at its
  region's middle, and gives way to one at a place. With storms every 1.5 days that leaves room for calms at 0.98 of
  the set rate at home, 0.71 at across60 and 0.52 at across40, but 0.04 at across20, where a storm's sign shows 76% of
  the time: the user's question (B59's log, now on its issue).
- **As built (B60, fog, 2026-11-17):** fog is a kind of weather (`Fog`): banks 3.6 km in radius on a 6 km lattice,
  each drifting with the light wind, one a period (`fogDays`, 1) at each site after rain there or round dawn, only where
  the wind is under 7 m/s with no storm or rain. At a place 3 to 10 minutes, you see 40 m at its thickest; its signs from
  4 minutes before: the wind falling light (it eases the wind to 0.4, through the same stillness as a calm), a haze, a
  grey wall. Numbers only; the look is B66. At home 0.80 of the set rate, 94% at dawn or after rain; in stormy waters
  0.34 to 0.58, as for calm.
- **As built (#1612, #1608, #1601, a front's wind and a storm's, 2026-12-23):** every squall now gives a warning that needs
  no eyes. A cold front's: the wind gets up in two steps and turns gusty five to eight minutes before it, then backs round,
  held under what a raft's mast stands. A storm's: its gust front, the wind turning to blow
  out from it a minute and a half or more before its rain, under a storm growing overhead too. Between a low's fronts
  and behind the cold one the wind belts give way, so the wind goes round and stays round. The home waters keep the wind
  they had, but for a cold front's warning. Numbers: `unity/docs/weather-and-storms.md`.
- **As built (a better mix of weather, 2026-12-23):** a world no longer begins under a low of its own: its first half hour is
  fair on every seed, with a steady wind to the village and one storm far off (`FairStart`, `fairMinutes`; 0 brings the old
  start back), and a fog comes every third day (`fogDays` 3, 1 before), on a dawn the seed picks. Grey, fog and rain fall
  from 36% of a first evening to 15%. `docs/research/a-better-mix-of-weather/README.md`.
- **As built (showers, 2026-12-23):** the fair start left a first evening 1.5% rain, one evening in four with none. On most fair
  afternoons some heaps over the sea now grow and rain two to five minutes on a patch one sees coming and can sail round
  (`Showers`; `showers` 0 takes them away). Fixed by the seed, their sign the tall heap, no gale or lightning in them.
  `docs/research/a-sunset-one-can-watch/README.md`.
- **Amended (the user, 2026-12-23, #1706): ordinary storms come over home now and then.** This ends B55's word that none does. Every few
  evenings one of the fronts the weather already sends brings one: signs from twenty minutes before, six to eight minutes over the village
  between 17:30 and 21:30, never two evenings running, no house lost. It costs what was left lying low on the beach. The great storm that
  ruins the village stays apart from its first sign (`StormsAtHome`, `docs/weather-and-storms.md` in `unity/`).
- **Reopen if:** ten minutes is too short to plan round or too long to wait
  for; the wind turning with a system makes sailing a chore; the sky is
  grey too much of the time to be a pleasure.
