# How games and simulations model regional, changing weather

Scope: concrete approaches (data structures, algorithms, parameters) for weather that varies across a large map and over time, that drives volumetric clouds and wind/sea, and that stays in sync in multiplayer. Context: a seeded, shared-clock, co-op open-ocean sailing game in Unity. It currently uses about 10 circular "weather cells" plus humidity noise, baked into a regional texture. The designer finds it too patchy and puffy.

Note on sources: primary developer documentation on game weather internals is rare. Most shipped games (Sea of Thieves, RDR2, MSFS live weather, Sailwind) are known only through dev-diary videos, wikis, forums and mods. Each finding below is tagged by source type. The large Guerrilla PDF decks (SIGGRAPH 2015, 2017 and 2022) were over the fetch tool's 10 MB limit, so their channel-level details could not be read in this session. Points from general background knowledge that I could not verify against a source in this session are kept in the Inferences sections and labelled.

## How do specific games handle weather?

### Takeaway
Shipped games fall into two camps. The first is authored or scheduled weather: presets placed on a timeline per region (Far Cry 6) or a fixed looping storm path (Sea of Thieves). The second is data-driven weather: forecast grids blended with observations (MSFS, X-Plane), or summed Gaussian pressure systems (DCS). None of the games found runs a true fluid simulation. Believability comes from a few large, slow features (one big storm, regional presets, pressure systems hundreds of km across) plus local noise. It does not come from many small independent cells.

### Cited Findings
**Far Cry 6 (Ubisoft, primary developer article)**
- A central weather manager reads "presets" (for example "Broken Clouds" and "Thunderstorm") from a weather database. A "forecast" is a text file that assigns one preset to each hour. Artists can script up to five full day cycles per region — [Ubisoft: Simulating tropical weather in Far Cry 6](https://www.ubisoft.com/en-us/company/how-we-make-games/technology/articles/simulating-tropical-weather-in-far-cry-6)
- Yara has three regions, each with its own visual identity, plus artist-defined sub-regions such as caves and interiors. Each region has min/max curves for some weather parameters, so conditions shift as the player moves — [Ubisoft FC6](https://www.ubisoft.com/en-us/company/how-we-make-games/technology/articles/simulating-tropical-weather-in-far-cry-6)
- Cloud coverage is deliberately limited even in storms to avoid flat, uniform overcast. Fog fades with cloud coverage to prevent washed-out images. Gameplay missions and cutscenes can override the weather — [Ubisoft FC6](https://www.ubisoft.com/en-us/company/how-we-make-games/technology/articles/simulating-tropical-weather-in-far-cry-6)
- Lesson: flat overcast usually comes from interacting systems (fog, cloud uniformity, grey sky settings), and blue sky breaking through cloud comes from atmospheric scattering, not the clouds themselves — [Ubisoft FC6](https://www.ubisoft.com/en-us/company/how-we-make-games/technology/articles/simulating-tropical-weather-in-far-cry-6)
- Weather is "specially replicated" so co-op players see the same conditions. No mechanism is given — [Ubisoft FC6](https://www.ubisoft.com/en-us/company/how-we-make-games/technology/articles/simulating-tropical-weather-in-far-cry-6)

**Sea of Thieves (Rare; community wiki plus press coverage of the dev diary)**
- There is a single, always-present storm. It follows a fixed looping route that is independent of the wind, covers three regions and never enters the Devil's Roar. One full loop takes about 4 days 4 hours of real time. Its position and timing are the same on every server — [Sea of Thieves Wiki: Storms](https://seaofthieves.wiki.gg/wiki/Storms) (community)
- The storm has intensity zones, light at the edges and heavy at the centre. Signs: a dark cloud visible from far away, thunder heard after lightning seen, the ship's bell ringing uncontrollably and the compass spinning in a heavy storm. Effects: rain slowly fills the hull (faster in heavy storm), the wheel pulls to one side and big waves breach the hull. Water near islands and wrecks inside the storm stays calm — [Sea of Thieves Wiki: Storms](https://seaofthieves.wiki.gg/wiki/Storms)
- Rare's dev diary describes "Pressure Zones" that pull clouds down toward the water, push them around and open gaps for ships to steer through — [PC Gamer](https://www.pcgamer.com/sea-of-thieves-teases-its-terrifying-and-mesmerizing-storm-system) / [GameZone](https://gamezone.com/news/watch-sea-of-thieves-releases-new-behind-the-scenes-video-on-the-game-s-storm-systems-3455366/amp) (press summary of developer video)
- The game has no in-game storm tracker, so players use external websites and bots — [Sportskeeda](https://www.sportskeeda.com/mmo/sea-thieves-guide-how-track-storms). A commercial blog claims storms are "procedurally generated" with semi-predictable patterns. That conflicts with the wiki's fixed, server-identical loop and is treated as unreliable — [ExitLag blog](https://www.exitlag.com/blog/sea-of-thieves-storm-tracker/)

**Microsoft Flight Simulator (Asobo plus Meteoblue; community and forum)**
- Live weather is generated by Meteoblue. Forum posters say Asobo mainly renders Meteoblue's simulation, and quote a developer saying clouds come from one of Meteoblue's several sources, a separate voxel-like 3D cloud dataset — [MSFS forum thread "Investigating How MSFS Draws Clouds"](https://forums.flightsimulator.com/t/investigating-how-msfs-draws-clouds-for-weather/482387?page=9) (community, secondhand dev quote)
- In presets, each cloud layer's look is fully set by coverage, density and scatter parameters. Users report thin clouds rendering nearly transparent, and blockiness from a coarse voxel grid that is costly to refine — [MSFS forum](https://forums.flightsimulator.com/t/investigating-how-msfs-draws-clouds-for-weather/482387?page=2); [AVSIM: voxel density](https://www.avsim.com/forums/topic/632503-trade-some-fps-in-for-increased-cloud-voxel-density/) (community)
- Users widely felt that tying live weather more tightly to METAR point observations (SU7) made the clouds look worse — [MSFS forum](https://forums.flightsimulator.com/t/old-good-live-weather-with-pics-asobo-give-an-option-to-bring-it-back/542331?page=4) (community opinion)

**X-Plane 12 (Laminar, primary developer docs)**
- Background world weather is populated from GRIB forecast grids. METAR observations are blended on top, weighted by their age, and "varying levels of randomness" are added. Regional base conditions cover about one square degree around the aircraft — [X-Plane: Sources of Weather Information](https://developer.x-plane.com/article/sources-of-weather-information-in-x-plane-12/)
- With static (user-set) weather, the sim applies the conditions at start and then adds small randomness that changes "across both time and distance" from the starting airport — [X-Plane dev docs](https://developer.x-plane.com/article/sources-of-weather-information-in-x-plane-12/)
- Regional or approach controllers give one pressure value for their whole airspace, because airspace segments are not simulated, so the pressure field is coarse and regional — [X-Plane dev docs](https://developer.x-plane.com/article/sources-of-weather-information-in-x-plane-12/)

**DCS World (Eagle Dynamics; mission editor plus community reverse-engineering)**
- Dynamic weather is set in the Mission Editor by choosing a "baric system" (cyclone = low, anticyclone = high) and a pressure deviation. Low pressure tends to make cloud and high pressure clear skies. Fronts are not simulated, and players complain it never gives overcast and that systems don't move enough to change the weather over a mission — [DCS forum: dynamic weather overview](https://forum.dcs.world/topic/57317-dynamic-weather-overview/); [DCS forum: improve the weather system](https://forum.dcs.world/topic/211921-hope-to-improve-the-weather-system) (community)
- Community reverse-engineering: each pseudo-cyclone is a Gaussian deviation from 1013.25 hPa. Its parameters are `centerX`, `centerZ`, `pressure_spread`, `ellipticity`, `rotation` and `pressure_excess` (for example -8000 Pa). The Gaussians are summed on a grid into a global pressure field. One tested system drifted east at about 135 km/h. Cloud appears only in lows, and deeper lows give more cloud — [derbuur/DCS-Weather-Forecast (GitHub)](https://github.com/derbuur/DCS-Weather-Forecast)

**Horizon / Nubis (Guerrilla; primary talks, details partly via summaries)**
- Nubis reduces cloud placement to two probabilities per point: what *type* of cloud and how much (*coverage*). It solves "authoring cloudscapes on a regional scale, animation and transitions," tied to the weather system, which requires certain cloud types for certain weather (for example rain clouds for rain) — [Guerrilla: Nubis (2017) abstract](https://www.guerrilla-games.com/read/nubis-authoring-real-time-volumetric-cloudscapes-with-the-decima-engine); [80.lv: Creating clouds in Horizon Zero Dawn](https://80.lv/articles/creating-clouds-in-horizon-zero-dawn)
- The weather map is a 2D texture sampled by world XZ that controls coverage, cloud type and precipitation per region. A height gradient blends stratus, cumulus and cirrus-like profiles. Normalised cloud min/max heights map to 256 m–2048 m (HZD-era figures) — [Cinevva blog summary](https://app.cinevva.com/blog/2026-05-04-volumetric-clouds-and-weather) (secondary); [80.lv](https://80.lv/articles/creating-clouds-in-horizon-zero-dawn)
- A community implementation reads coverage from the weather texture's red channel. The channel layout for precipitation and type could not be confirmed from primary slides here — [GameDev.net HZD cloud thread](https://gamedev.net/forums/topic/680832-horizonzero-dawn-cloud-system/?page=1) (community)
- Later work: Nubis Evolved (Forbidden West, SIGGRAPH 2022), "Real-Time Volumetric Superstorms" (Burning Shores, GDC 2023) and Nubis Cubed (SIGGRAPH 2023), which uses voxel clouds for hero storms — [SIGGRAPH 2022 Nubis Evolved PDF](https://advances.realtimerendering.com/s2022/SIGGRAPH2022-Advances-NubisEvolved-NoVideos.pdf); [GDC Vault: Volumetric Superstorms](https://gdcvault.com/play/1027688/The-Real-Time-Volumetric-Superstorms); [Nubis Cubed PDF](https://advances.realtimerendering.com/s2023/Nubis%20Cubed%20(Advances%202023).pdf) (not read in full; too large to fetch)
- The original HZD target was about 2 ms of GPU time for the whole sky on PS4 — [Guerrilla: HZD cloudscapes](https://www.guerrilla-games.com/read/the-real-time-volumetric-cloudscapes-of-horizon-zero-dawn)

**Red Dead Redemption 2 / GTA VI (Rockstar; mods and press)**
- RDR2's weather was praised, but its transitions were criticised as too fast. Mods slow and constantly blend all weather transitions and expose "transition duration," storm probability and wind settings. One mod replaces scripted cycles with temperature, humidity and altitude-driven weather — [IBTimes](https://www.ibtimes.co.uk/gta-6-more-persistent-weather-longer-storms-1823536); [Nexus mod 1549](https://nexusmods.com/reddeadredemption2/mods/1549); [Inven Global on realism mod](https://www.invenglobal.com/articles/20184/massive-realism-mod-transforms-red-dead-redemption-2s-weather-graphics-and-performance) (community and press)
- For GTA VI, Rockstar's Owen Shepherd is quoted (via Game Informer, Sept 2026, reported secondhand) as saying "We have re-engineered our weather system to make everything much more localized and persistent". Storms and clear skies can exist in different parts of the map at once, and storms are tracked across the map instead of the weather changing everywhere at once — [OtakuKart, citing Game Informer](https://otakukart.com/rockstar-vp-owen-shepherd-says-gta-6s-weather-system-tracks-storms-across-leonida-instead-of-simply-changing-the-weather-everywhere/); [GamesRadar](https://www.gamesradar.com/games/grand-theft-auto/gta-6s-weather-is-completely-re-engineered-from-red-dead-redemption-2-and-it-has-hurricanes-rainbows-proper-cloud-formations-and-more/) (secondhand; not verified against Game Informer)

**Sailwind**
- No developer devlog on its weather was found. One player thread reports wind strength varying a lot when a storm system passes nearby, possibly outside render distance, which suggests storms are discrete moving systems — [Steam community thread](https://steamcommunity.com/app/1764530/discussions/0/4633737175312186150) (player speculation)

### Inferences
- The Sea of Thieves model of one big, slow, deterministic storm on a fixed multi-day loop, with gradient intensity and many readable signs, already fits D2 (no chance) and "every danger has a sign". Its weakness is predictability once learned, which is why players turned to external trackers.
- DCS's summed elliptical Gaussians fit this project's seed+clock model directly. Each system is a pure function of (params, t), and the field is evaluated anywhere. DCS's complaints (no fronts, too static, no overcast) show what must be added: motion, fronts or bands, and a stratiform (deck) regime distinct from convective cells.
- The FC6 lesson that capping coverage keeps storms from going flat, and that fog and cloud must be coordinated, matters for the "decks of broken cloud" goal. Broken decks need high coverage with structured holes, not uniform density.
- Background knowledge, unverified here: Assassin's Creed IV, Skull and Bones and Atlas reportedly use authored or scripted storm zones with rogue waves as events. Death Stranding's timefall is a story-driven system, Valheim uses per-biome weighted weather tables, and Raft has simple global weather states. No primary technical sources were found for any of these.

### Gaps
- No primary source found for MSFS's internal cloud-voxel format or the resolution of the Meteoblue data.
- Sailwind, AC IV Black Flag, Skull and Bones, Atlas, Valheim, Raft, Death Stranding, Arma 3, Silent Hunter and Ultimate Admiral weather internals were not researched in depth, for lack of budget and primary sources.
- The exact Nubis weather-map channel layout and resolution need the 2015, 2017 and 2022 PDFs read directly (each is over 10 MB).
- A Paradox development diary (2009, likely Hearts of Iron III) that describes low-pressure systems moving weather fronts with highs steering them appeared in search snippets, but the page could not be fetched — [Paradox forum](https://forum.paradoxplaza.com/forum/threads/development-diary-31-3rd-of-june-2009.406926/)

## What procedural approaches exist (pressure fields, fronts, noise, convective cells, Markov states, weather maps)?

### Takeaway
The usable building blocks are:
- (a) a pressure field built from a few large moving analytic systems (summed Gaussians), with wind derived from its gradient;
- (b) a weather or cloud map with separate coverage, type and precipitation channels that feeds the cloud shader;
- (c) state machines or Markov chains for discrete weather states, with weighted transitions and min/max durations;
- (d) noise for small-scale variation.

Layering several scales (synoptic systems, then bands and cells, then noise) is what avoids the "many small puffs" look.

### Cited Findings
- Pressure-driven wind: winds flow from high to low pressure, so you compute a pressure field and use its gradient for wind direction. Routing around terrain (for example with a curl field) is an open question; the page is an unfinished sketch — [Red Blob Games: Wind patterns](https://www.redblobgames.com/x/1731-wind-patterns/)
- DCS-style synoptic systems: elliptical Gaussians with centre, spread, ellipticity, rotation and pressure excess, summed into a field. Clouds depend on low depth, and systems drift (about 135 km/h east in one test) — [derbuur/DCS-Weather-Forecast](https://github.com/derbuur/DCS-Weather-Forecast)
- Deterministic weather state machine (Iron Curtain RTS engine design doc). `WeatherState` holds the current type, a fixed-point intensity from 0 to 1024, a target type, transition progress and ticks in state. Each state has `min_duration` and `max_duration`, and each transition has a `weight`. Schedule modes are `cycle` (deterministic round-robin), `random` (weighted, seeded from the match: `seed_from_match: true`) and `scripted`. Example chain: Sunny → Overcast → Rain → (Storm) → Clearing → Sunny — [Iron Curtain D022 Dynamic Weather](https://iron-curtain-engine.github.io/iron-curtain-design-docs/decisions/09d/D022-dynamic-weather.html)
- The same doc has a per-cell `TerrainSurfaceGrid` that accumulates wetness and snow in proportion to intensity and decays it over time, an example of slow-memory fields driven by weather — [Iron Curtain D022](https://iron-curtain-engine.github.io/iron-curtain-design-docs/decisions/09d/D022-dynamic-weather.html)
- Generic modern pipeline: 4–12 weather states, transitions lerped over 30–120 s. Scripted, seeded or region-grid weather all act as "different schedulers writing into the same parameter buffer." The cloud weather map scrolls with the wind, so coverage shifts without authored keyframes — [Cinevva blog](https://app.cinevva.com/blog/2026-05-04-volumetric-clouds-and-weather) (secondary; generic, no named game for these numbers)
- Hybrid academic approach: Perlin noise for wind direction, a neural net for pressure and temperature, and Markov chains for choosing the weather state — [CESCG 2026: Hybrid Weather Simulation System for Real-Time Rendering (Aszyk)](https://cescg.org/wp-content/uploads/2026/04/Aszyk-Hybrid-Weather-Simulation-System-for-Real-Time-Rendering-1.pdf) (student paper; read only via snippet)
- Weather maps: a 2D world-XZ texture with coverage, type and precipitation, plus height-gradient profiles per cloud type — [Cinevva](https://app.cinevva.com/blog/2026-05-04-volumetric-clouds-and-weather); [80.lv on HZD clouds](https://80.lv/articles/creating-clouds-in-horizon-zero-dawn)
- Authored regional presets on hourly slots, with per-region min/max parameter curves (Far Cry 6) — [Ubisoft FC6](https://www.ubisoft.com/en-us/company/how-we-make-games/technology/articles/simulating-tropical-weather-in-far-cry-6)

### Inferences
(These are recommendations drawn from the findings above plus standard meteorology from background knowledge. The formulas were not verified against a source in this session.)

- **Replace about 10 equal circular cells with three scales.**
  1. Synoptic: 2–4 large lows and highs, each an elliptical Gaussian of 300–1500 km radius (scaled to the map), drifting along a seeded path with a slow deepen/fill life cycle lasting game-days.
  2. Mesoscale features attached to the lows: front bands along a line or arc from each low's centre, rotating with it, plus convective cells spawned along the cold-front band and in the warm sector, each with a build → mature → dissipate cycle of tens of minutes to a couple of hours.
  3. Domain-warped fBm noise for texture within the coverage.

  This gives "storms elsewhere on the map", coherent decks and isolated towers, all from one seed.
- **Derive wind from pressure.** Geostrophic wind runs along isobars: v = (1/(ρf)) k × ∇p. In the northern hemisphere it circulates counter-clockwise around lows. Add a cross-isobar turn of about 15–30° toward low pressure for surface friction. On the GPU or CPU this is a finite difference on the baked pressure texture. Sea state (wave height) can integrate wind speed over fetch and duration, which gives a natural lag: swell arrives before the storm, a learnable sign.
- **Separate cloud regimes as different channels, not just more or less density.** Channels: low-deck coverage (stratus/stratocumulus, high coverage, flat tops, broken by mid-frequency noise), convective coverage and height (cumulus to cumulonimbus, tall, sparse), high cloud (cirrus or cirrostratus ahead of a warm front) and precipitation. Fronts drive the deck and high-cloud channels; instability drives the convective channel. This answers "too puffy": puffiness comes from putting everything in one convective-style coverage channel.
- **Classic warm-front sign sequence.** Cirrus → cirrostratus (halo) → altostratus → nimbostratus over roughly 12–24 h, then a cold front with a narrow line of cumulonimbus and a wind veer. This can be produced by sampling cloud type as a function of signed distance ahead of or behind a front line.
- **Make Markov or state-machine choices deterministic** by hashing (seed, system id, epoch index) to pick the next state and its duration, so any time t can be evaluated without stepping history. See the next section.

### Gaps
- No game postmortem was found that ships parametric frontal bands attached to moving cyclones. The approach is standard in meteorology teaching but undocumented in games.
- No source gave map-scale or texture-resolution figures for game weather maps.

## How is determinism and multiplayer sync handled?

### Takeaway
The cheapest robust pattern is weather as a pure function of (seed, world time, position), which needs only the clock synced. Sea of Thieves shows that storm position and timing can match across all servers, which is consistent with a deterministic schedule. Iron Curtain states the invariant "same seed + same tick = same weather on all clients" and uses fixed-point values. Server-authoritative replication (Far Cry 6) is the alternative when weather is scripted or player-affected.

### Cited Findings
- The Sea of Thieves storm position and loop timing are identical across all servers on a roughly 4 day 4 hour loop — [Sea of Thieves Wiki](https://seaofthieves.wiki.gg/wiki/Storms) (community observation)
- Iron Curtain guarantees: same schedule plus tick gives identical weather on every client. It uses fixed-point intensity, no floats in the simulation and match-seed RNG. The surface grid is serialisable for snapshots, and rendering is presentation-only and not synced — [Iron Curtain D022](https://iron-curtain-engine.github.io/iron-curtain-design-docs/decisions/09d/D022-dynamic-weather.html)
- Far Cry 6 "specially replicated" weather for co-op (mechanism undisclosed) — [Ubisoft FC6](https://www.ubisoft.com/en-us/company/how-we-make-games/technology/articles/simulating-tropical-weather-in-far-cry-6)
- Seeded, region-grid weather that is "deterministic per region per in-game day so that two players in the same world see the same weather" — [Cinevva](https://app.cinevva.com/blog/2026-05-04-volumetric-clouds-and-weather) (secondary)
- BlazeTracker derives its weather seed from area name plus start date, so the same place and time give the same forecast — [BlazeTracker docs](https://lunarblazepony.github.io/BlazeTracker/docs/concepts/procedural-weather)
- X-Plane uses non-deterministic "randomness" that varies across time and distance on top of its base data, an example of what a deterministic game must avoid or replace with seeded noise — [X-Plane dev docs](https://developer.x-plane.com/article/sources-of-weather-information-in-x-plane-12/)

### Inferences
(These are recommendations from background knowledge.)

- **Use counter-based hashing, not stateful RNG.** Use something like a PCG or xxHash or SplitMix64 hash of (seed, systemId, epoch). epoch = floor(t / period) picks each system's parameters for that life cycle, and smooth interpolation between epoch keys gives continuity. Any client can then evaluate any time, including late joiners and fast-forward, without history.
- **Floating-point divergence** between clients mostly doesn't matter for visuals and wind if the inputs are identical and the functions are smooth. Small float differences give small weather differences. Keep anything that gates gameplay thresholds (for example "is this a storm?") coarse or quantised, or sync it from the host.
- **Sync payload:** the seed and an authoritative clock offset, once at join, with periodic clock correction. Nothing else, unless the weather becomes player-reactive.

### Gaps
- No published Sea of Thieves technical detail on whether its storm is computed client-side from time or replicated by servers.

## What are the gameplay design lessons (signs, forecasting, fairness, build time, frequency, patchiness)?

### Takeaway
Shipped games make storms readable at long range: a dark cloud visible from far away, thunder, the ship's bell, the compass, intensity gradients, calm refuges. They keep storms rare and large rather than frequent and small. They also move slowly between states, because fast transitions read as fake (RDR2). Large-scale structure plus capped coverage avoids both patchiness and flat overcast.

### Cited Findings
- Sea of Thieves signs: a storm cloud visible from far away, lightning before thunder, the bell ringing in a heavy storm, the compass spinning, and graded light and heavy zones with calm refuges near land. The effects (water in the hull, a wheel that pulls to one side, waves) are crew tasks rather than instant death — [Sea of Thieves Wiki](https://seaofthieves.wiki.gg/wiki/Storms)
- With no in-game tracker, players built external trackers, which shows demand for forecasting tools — [Sportskeeda](https://www.sportskeeda.com/mmo/sea-thieves-guide-how-track-storms)
- RDR2's transitions were criticised as too quick. Mods that slow and constantly blend them are described as more natural — [IBTimes](https://www.ibtimes.co.uk/gta-6-more-persistent-weather-longer-storms-1823536); [Nexus 1549](https://nexusmods.com/reddeadredemption2/mods/1549)
- GTA VI's stated direction is "localized and persistent" weather with storms tracked across the map — [OtakuKart citing Game Informer](https://otakukart.com/rockstar-vp-owen-shepherd-says-gta-6s-weather-system-tracks-storms-across-leonida-instead-of-simply-changing-the-weather-everywhere/) (secondhand)
- Far Cry 6: cap storm coverage and coordinate fog with clouds to avoid a flat, grey look. Focus effort on the biggest visual wins — [Ubisoft FC6](https://www.ubisoft.com/en-us/company/how-we-make-games/technology/articles/simulating-tropical-weather-in-far-cry-6)
- DCS players' complaint that pressure systems don't move, so the weather doesn't evolve during a mission, shows that motion and change matter more than static accuracy — [DCS forum](https://forum.dcs.world/topic/211921-hope-to-improve-the-weather-system)

### Inferences
- **Signs that fit D2 (every danger has a sign):**
  - a falling barometer (pressure at the boat from the analytic field, and its rate of change);
  - swell arriving before the wind (from lagged sea-state integration);
  - a cirrus to altostratus sequence ahead of fronts;
  - towering cumulus that is visibly growing (the build phase) before a cumulonimbus becomes a storm;
  - a wind veer or back as a front passes.

  Each can be a pure readout of the same field the storm comes from.
- **Build time:** convective cells should be visible as growing towers well before they become dangerous (for example 10–30 min of game time), and frontal storms should be signalled hours ahead by high cloud and the barometer. This gives players time to decide whether to run, reef or shelter. These are design suggestions, not sourced figures.
- **Frequency and patchiness:** use a few large systems with long life cycles plus embedded cells, rather than many independent same-size circles. Isolated cells should mostly cluster where instability is high (along the cold-front band and in the warm sector of a low), so their placement has a learnable reason. Fair-weather highs give long calm stretches with scattered small cumulus that do not build.

### Gaps
- No primary data found on storm frequency or duration in shipped sailing games beyond Sea of Thieves' single looping storm.
- No playtest data found on how long players need to react to a building storm.
