# Handoff

Where the work stands, for the next session. Updated 2026-11-14 (fourth session: the sea's wave bank and a first wake, D12 steps 1 and 5).

## Read first

1. `CLAUDE.md` (the rules: no chance D2, no combat D5, few actions D7, glossary words, LF) and
   `unity/CLAUDE.md` (folders, driving the open Editor with the `unity` CLI, tests, probes).
2. `reports/Better water and 60 fps.md` (2026-11-14, desk research, nothing measured): why the close
   water reads as texture and the order to fix it in (light by roughness, small waves from an FFT as
   a second bank, foam that stays), and where the frame time likely goes (clouds on the GPU,
   buoyancy on the CPU) with what to do first (measure in a build). The user wants **60 fps**.
   `reports/Realistic sky and weather.md`: the research report on clouds, the atmosphere and
   weather, with the five-phase plan this work follows. Its notes are in
   `research_notes/Realistic sky and weather/` (`cloud_rendering_techniques.md` has the Nubis,
   Frostbite and Red Dead formulas).
3. `docs/adr/0011-weather-is-systems-fronts-and-cells.md` (every cloud type and where it lives,
   pressure systems and fronts, the build order: the plan from here),
   `docs/adr/0010-weather-is-regional-cells.md` (the weather cells, and phases 1 and 2), and
   `docs/adr/0009-boats-are-made-of-parts.md`.
4. `docs/adr/0012-the-sea-is-a-wave-bank-that-remembers-the-wind.md` (the sea: what is built and
   the build order for the surface, rogue waves, gusts and wakes) and the sea code:
   `Scripts/Sea/SeaWaves.cs`, `Sea.cs`, `Wake.cs`, `Shaders/Sea.shader`, `SeaWaves.hlsl`, `Wake.shader`.
5. The cloud code: `unity/Assets/Boat/Shaders/SkyCommon.hlsl` (`Density`, `Clouds`), `Sky.shader`,
   `CloudPass.shader`, `Scripts/Sea/Sky.cs`, `Scripts/Sea/WeatherCells.cs`, `Scripts/Sea/CloudFeature.cs`.

## The project

A co-op exploring and sailing game in Unity 6 URP: build boats, sail them across a seeded sea,
read the weather. The current work is the sky: realistic clouds and regional weather that the
player reads as signs (D2).

## What is built

All on branch `u1-sailing-test` (not merged to `main`).

- Boats from parts (D9: lashing, beams, masts break and mend, outrigger canoe), the carved canoe,
  arms in view. Probes: `tools/polar.sh --pair 2 | --outrigger`.
- **D12 step 1, the wave bank (built, `SeaWaves`, `Sea`; numbers in D12's "As built"):** the sea is
  176 fixed waves whose heights follow the wind's last minutes (asked of `Sky.Past`, ten times a
  second), so nothing jumps when the wind changes; 48 are drawn and boats float on the same 48; waves
  are measured from the sea mesh's place, so the sea is precise far from the world's middle. `Sky`
  now gives the sea the exact wind (no half steps). Proven by: 6 sea tests (a small change of wind is
  a small change of sea; the sea is as high as the wind makes it; the same from any origin; crests
  sharpen but almost never loop over), `tools/sea.cs` (ten minutes of weather, the sea rising from 1.0
  to 1.3 m, biggest jolt 2 cm), `tools/polar.sh Canoe Longship --wind 3` (both sail, ship no water;
  not compared with the old sea's numbers), and screenshots of a gale (a lumpy, irregular sea).
  - Not done: foam is rare even in a gale (whitecaps by wind strength are D12 step 2); the ripple
    and foam noise in `Sea.shader` is still lattice noise that should break tens of km from the
    world's middle (predicted from the code, not seen); the swell is still a fixed number on `Sea`.
- **D12 step 2, the surface (first pass, `Sea.shader`, `Sea.Detail`; D12's "As built"):** ripples
  from a tiling texture painted from numbers at three unrelated sizes, as steep as the wind makes
  them; see-through water (the sea is in the transparent queue and reads the camera's opaque and
  depth textures, which the builder turns on): hulls, oar blades and the bed show through, dimmed by
  the water crossed (the sun's height, the view's angle), murk, rain, glare and foam; whitecaps
  over strength 2; a wider glint far off. Judged on screenshots aboard at strengths 1, 2 and 3.5:
  it reads as sea, still a little harsh (dark water against bright sky in the ripples). The user
  said the close water "doesn't look like ocean" before this pass and hasn't judged it since.
- **Birds, the first life (D14; `Scripts/Life`: `BirdKind`, `Colony`, `Birds`; `Look/BirdShape`;
  `Bird.shader`):** the user asked for birds that aren't "dumb": species, prey and predator, flocking,
  some near islands and some far "but they need a reason to", nesting in the evening, acting from
  their motivations, as a foundation for other life. Each bird's place and purpose is pure
  arithmetic from the seed, the hour, the clock and the weather (`Colony.At`); birds near the view
  get bodies that fly after their places (`Birds`). Terns (prey, within 2.6 km of land), boobies
  (5.2 km), frigatebirds (pirates: up to 9 km, only to where others fish). Out after dawn, home
  before dusk, ashore in a storm. The readout names the birds in sight and the way the homing ones
  fly (the way to land). 8 tests; judged on screenshots with time frozen (a tern close up, the
  wheeling flock, a frigatebird, a tern flying toward the island at dusk). Not seen in a shot: a
  chase, boobies (none on the home island), the dawn stream. **The hawk** (a hunter, added at the
  user's asking): one or two on each high island, roosting on its highest ground; it circles over
  the island and once a round (75 to 120 s) comes down on the terns' roost, and every tern there
  goes up in a cloud (`Colony.Alarm`, pure, so it is the same for every player and seen from the
  sea); its body goes for the nearest bird in the air and, if it closes, that bird is gone for 90 s
  and the hawk sits on its roost to eat. Tested (stays on its island, comes down on the roost, terns
  up, nothing by night). Shots were taken (`hk1-*` in the session's scratchpad) but **not looked
  at**: the user paused the work to play. The day now runs by the
  clock (D15), so the birds' morning and evening streams are the real ones.
- **The island generator (D13; `IslandPlan`, `Islands`, `Land.shader`, `Look/PalmShape`):** the user
  asked for "a good island generator", "a lot of islands, but very far apart so you can't just see
  them in the distance", with LOD, and said to make judgement calls. Islands come from the seed on
  6 km squares (three in five hold one), in four kinds (high island, atoll, cay, islet), nothing a
  circle; built on other threads as the view comes within 3.2 km (about 2.5 s), coarse ground and
  simple palms far off, dropped past 4.6 km. The start's square holds the home island. Proven by 5
  tests (same seed same islands; 2.5 km of open sea between any two; every kind turns up; each
  whole, in deep water, with land right for its kind; the start has its island) and screenshots
  of one of each kind from above and from the sea. `SeaBed` is gone. Not done: how a crew finds an
  island it can't see; bushes, land rocks, surf; palms don't sway or collide; GPU cost unmeasured.
- **High seas, gusts, lightning, sheets of rain (first pass; D12's "As built"):** wind strengths 5
  (storm, 7.5 m sea) and 6 (hurricane, 13 m); gusts as a pure function of place and clock, seen on
  the water and felt in the sail (`Sea.WindAt`); `Lightning` (flashes fixed by the seed and clock,
  bolts on the sea, thunder made from numbers arriving at the speed of sound); rain in sheets. `]`
  now goes to 6. Judged on screenshots: a 9 m sea with the raft a speck, a bolt held on the clock
  (`Lightning.NextStrike`), no tiling grid from 70 m up. Nobody has listened to the thunder.
- **A storm on the water (first pass, `Spray`, `Spray.shader`, `Sea.shader`; D12's "As built"):** the
  sea reads the sky's regional textures (dark under a storm, rain on it, white under a far gale);
  more whitecaps; foam streaks down the wind; spray off crests and bows; rain round the view. Judged
  on screenshots with `Sky.force` set to a storm: a dark sea with breaking crests, slanting rain and
  spray at the bow. The user hasn't judged it.
- **D12 step 5, the wake (first pass, `Wake`, `Wake.shader`; D12's "As built"):** a 128 m texture
  following the view; hulls, oar blades and the sailor drawn into it from above push ripples (a V
  off the bow) and leave foam that fades in 7 seconds; `Wake.Splash` makes rings. Judged on
  screenshots from the overview only: a broken foam trail astern of the canoe and a ring from a
  splash. The user hasn't judged it. Not done: spray, anything calling `Wake.Splash`, a far boat's
  wake (none past 64 m), the GPU cost.
- **D11 step 2, the weather systems (built, `WeatherCells`; numbers in D11's "As built"):** lows
  and highs on a staggered grid drifting the steering way (seed 1: toward 293 degrees, WNW) at
  20 m/s; each low drags a warm and a cold front (rays at 55 and 125 degrees right of the steering
  way, 70 km long); the distance ahead of each front sets cirrus, the high veil, the grey veil, the
  rain sheet, the warm sector's deck and stratus, the cold front's band and the clearing behind.
  Cells (D10's life) only on cold fronts (two, half a life apart) and in warm sectors (one that
  showers). `WeatherCells.Now` gathers the systems round a place, `At` gives the fields, `Wind` the
  wind from the pressure (round the systems, a trough at each front, a squall at the cold front),
  `Fronts` the distances for the readout. A start low (clock's first hour) puts a warm front's veil
  overhead at the start at 1 minute, rain at 11, the cold front at 31, and a tower in its warm
  sector 30 km east that storms from 8 minutes.
  - The clouds now drift the steering way at a fixed 8 m/s (`Sky.Apply`), not the sea's wind, so a
    turning wind moves nothing in the sky. The sea takes the wind in half steps of strength and
    sixteenths of a turn (`Sky.Feel`); `,` `.` now also take the wind by hand.
  - The region bake (16,000 `At` calls, about 22 ms in the Editor) is spread over 8 frames, 16 rows
    a frame; out of Play mode it's done at once.
  - `tools/weather.cs` is the cheap check: the weather at the start every 30 s for 45 minutes, the
    map's share of each sky, the most storms within 40 km, and the bake's cost. Six tests in
    `Editor/Tests/WeatherTests.cs`.
- **Phase 1, the air (done, looks right):** Hillaire 2020 atmosphere (`Atmosphere.cs`, LUTs made on
  the CPU, sky marched per pixel), sun coloured by the air at each cloud's height, view adjusting
  at dusk, time of day keys `9` `0`. Also fixed: the sea never reflected the live sky (realtime
  probes were off in quality settings; `Sea.shader` lacked Forward+ probe variants).
- **Phase 2, the clouds' own pass (done, works):** `CloudFeature` (URP Render Graph) traces at half
  resolution with a per-frame interleaved-gradient start and resolves into a history reprojected
  by camera rotation, clamped to the neighbourhood; the skybox looks clouds up by direction. Grain
  is gone. Level of detail: steps 25-400 m by distance, a fine 150 m billow octave near, detail
  fading out far, 3 light samples far. GPU cost not measured (the Editor wasn't GPU-bound).
- **D11 step 1, the missing clouds (started):** the sheets a front brings, as four new fields on
  `WeatherCells.Local` (`high`, `mid`, `rainSheet`, `stratus`), baked into a second regional
  texture `_CloudRegion2`. Nothing makes them yet (`WeatherCells.At` leaves them 0: that's step 2),
  so `Sky.force` sets one weather everywhere by hand and `tools/sky.sh` views can carry it (a last
  column, `high=0.8,humidity=0.2`).
  - Done and looking right: cirrostratus (a milky veil with a 22 degree halo), cirrocumulus
    (patches of ripples where the veil is thin), altostratus (a grey veil, the sun a dim disc), all
    flat sheets in `Veils()` behind the clouds; the sun on lower clouds and the scene dims under
    them (`_SunDim`).
  - First pass: nimbostratus (`rainSheet`: a thick dark sheet in `Density`, rain under it, the
    wind up). It reads as a flat rainy gloom, too blue, with no lumps underneath and no streaks.
  - Not done: stratus and fog (the field exists and dims the sun; nothing is drawn. Stratus sits
    under `_CloudBase`, so the march must start lower when there is some).
- **Phase 3, the density model (second pass, committed `96da532`; the user saw the sheets and said
  to carry on):** `Density` in `SkyCommon.hlsl` is now an envelope that noise carves (Nubis 2022's value
  erosion), not noise cut by a smooth coverage:
  - Footprints: a new 2D texture `_CloudFoot` (`Sky.cs`, `Footprints()`: r round cells, 1 in the
    middle falling steadily to 0 at the rim; g broad lumps), 3 km cells, cut by the regional
    humidity. Nothing is cloud outside a footprint, so the confetti is gone.
  - Heights are a flat field: decks 600 m, cumulus to 2 km (taller the bigger the footprint), a
    building cell's heads to 6 km, a storm's core a mountain with shoulders up to the anvil.
  - Envelope: for low clouds the footprint times a relative height profile; for tall clouds the
    depth under the top over 1.7 km. Then `v = envelope - carve * (1 - noise)`.
  - The anvil is one sheet over the storm with a lumpy rim. `LowSheet` is gone (overcast now makes
    the air damp enough to deck over).
  - The regional weather is read through a cubic filter and the 2D noise through `Smooth()`.
  - Judged by `tools/sky.sh` sheets: cumulus are heaps with flat grey bases and billowing tops; the
    building cell is a piled congestus mass; the storm is a mountain narrowing to a spread anvil,
    lit pink at dusk, rain under it.
  - The deck (stratocumulus), after the user's three new photos (nearly overcast sheets: a quilt
    of small cells with blue cracks; grey masses with bright thin patches; dark against the sun):
    where the air is damp (type goes to 0 by humidity 0.8) the footprint is a sheet of 750 m cells
    (`small`, the footprint map at four times the scale), nearly closed, 300 to 850 m thick and
    thinner cell by cell; its stuff is a third as dense as a cumulus's; and `Clouds` has a new light
    term, `seep`: sunlight scattered right through, falling off slowly with the cloud above, so thin
    parts glow and thick parts are grey. From the side and at 45 degrees it's a white and grey quilt
    with blue cracks and ragged holes.
  - The user circled the deck seen from below as bad (smooth white pads, big holes). Fixed in the
    third pass: the cells are pushed about by small noise (ragged, not round), the carving uses the
    smaller noise and more edge detail for decks, the cut is lower (holes are small), the deck is
    denser (0.6 of a cumulus), `seep` falls off faster, and the sky's light reaches less far into
    thick cloud (`ambient` times `0.45 + 0.55 * exp(-0.04 * od)`), which also darkened the bodies
    of cumulus and storms. The deck is now a textured grey and white sheet with small ragged holes.
    The user hasn't judged this pass yet.
  - Still wrong: some small cumulus are tall thin blobs (worst in the `grey-veil` view); far tall
    clouds lit from the front are flat pale panes with step banding; the anvil is thick and ragged,
    with lobes of the core poking through it; the storm is a plain cone from 23 km; straight up,
    the deck still has one large hole in the test view.
  - What failed and why (so it isn't repeated): footprints from slices of the 3D shape noise (too
    jagged: clouds rose as steep slabs the noise couldn't billow); an envelope that saturates just
    inside the surface (smooth plastic slabs: the carving only works where the envelope rises
    across the whole cloud); smoothstep texel blending on the 1 km regional texture (terraces and
    boxes in the towers); a relative height profile on tall clouds (their upper third in shreds).
    From the first pass: a hard storm core made cylinders; strong detail erosion made torn edges.
  - For comparison: `fcb6e66` is the first pass (shards, confetti), `b5054a8` the old puff map.

## Decisions from the user to keep

- **60 fps on a tier down from this PC** (2026-11-15). This PC is an RTX 4080 Super, Ryzen 7 7700X,
  4K 60 Hz; a tier down is taken as an RTX 4070 class card. Agreed: 1440p in
  full, 4K scaled up from two thirds. Nothing has been measured yet: a frame-time readout and a
  Windows build come first (`reports/Better water and 60 fps.md`).
- **Realistic water to set the game apart, as the clouds are** (2026-11-15): not stylised. The order
  is in the report: light by roughness, small waves from an FFT as a second bank, foam that stays,
  physical light in the water, reflections of things.

- **The raft alone for now** (2026-11-14): "go back to the raft only and get all the other effects
  right. Then we'll add more boat types." The builder's `RaftOnly` is true; the other designs are
  still in the code. The user said the boat "isn't floating right": boats now float on every drawn
  wave (`tools/float.cs` proves it); ask what still looks off if it does.

- Every type of cloud, and realistic weather patterns and storms (the user, 2026-11-14): D11 is
  the plan, accepted. Weather rolls in about ten minutes after its first sign: quick, not
  hyper-real. The wind's direction and strength come from the weather systems.
- Decks matter most: the user's latest three photos are all nearly overcast sheets (85 to 95%
  cover, the blue only cracks and ragged holes, grey where thick and glowing white where thin).
- Realistic skies, judged against the user's own photos (described in the research report): broken
  to mostly cloudy stratocumulus decks with grey undersides and blue holes; tall sunlit towering
  cumulus; a distant cumulonimbus at dusk with a pink/gold anvil. Variety matters, and more cloud
  than clear sky should be common (the user's latest photo: a nearly overcast stratocumulus deck).
- At most one or two towering cumulus in view; storms build and sometimes break, sometimes fade,
  in different parts of the map; weather regional but not hyper-local (D10).
- Near clouds more detailed than far ones (level of detail).
- Build in-house rather than buy an asset or switch to HDRP (the report's finding).
- Everything from the seed and the shared clock (D2, D3); jitter patterns are allowed.

## Next steps, in order

**Now (the user, 2026-11-15: "start executing this plan"): the plan in
`reports/Better water and 60 fps.md`.** Done: frame times measured in a Windows build
(`tools/build.sh`, `tools/bench.sh`; 128 to 460 fps at 1440p on the RTX 4080 Super, so the target
of 60 on an RTX 4070 holds with room); the 85 ms hitch every 2 s fixed (the birds re-finding roosts);
the water lit by roughness; the small waves from an FFT (`SmallWaves`); foam that stays
(`SeaFoam`); the light in the water (its colour from absorption and scattering, crest light at
the wave tops only, bright lines on a shallow bed); things reflected in the water. All five of
the report's water steps are built, a first pass each, and **wait for the user to judge them in
play** (the build: `unity/Builds/Windows/Boat.exe`; pictures: `tools/water.sh`). D12's "As built"
lists them; its first known faults (far foam, late whitecaps, brown glitter, reef surf) are mended.
**The motor canoe** (the user, 2026-11-15: "a less realistic way to move the boat around... a canoe
with a motor that we can move faster to see how that feels"): the test's second boat (Tab), a wider
dugout with an outboard (`Motor`, `BoatDesign.MotorCanoe`; hold its tiller: A/D steer, W/S the
motor), 18 knots, sheds its water. It is the test's own, not one of the game's boats. `tools/fast.sh`
drives it on autopilot and prints whether it leaves the water: it does (in a fresh breeze, head
on, flights to 0.6 s, about 5% of the time; in a strong wind to 1 s; across the waves hardly at
all). It lands on plain buoyancy: there is no slamming yet (`Hull`'s note). Waits for the user to
say how it feels.
**Then "let's do all 7" (the user, 2026-11-15), the seven gaps in how the ocean feels to cross, a
first pass each, all waiting for the user to judge in play:**
(1) slamming (`Hull.Slamming`; landings to 4.7 weights);
(2) water thrown at speed (a burst from both sides on a landing, a tail behind the motor, a white
track astern: `Spray`, `Wake`);
(3) sound (`SeaSound`: made from numbers, **never heard by Claude**, only checked to be playing)
and the view aboard (it takes 0.3 of the boat's heel and pitch, dips on a landing or a grounding,
opens up to 8 degrees with speed: `Sailor.rideShare`, `joltBy`, `widenBy`);
(4) the sea under a far storm is higher and whiter (`Sea.Rough`, D12);
(5) a cloud standing over each island near, by day (`Sky.LandClouds`, D13);
(6) the day by the clock and the night sky (D15: 48 minutes, starting at 10:00; stars, pole star,
moon and small moon, moonlight);
(7) grounding (`Boat.Touch`, D13: sand stops a boat, coral and rock hole it; no mending yet).
**UX (the user, 2026-11-15): "minimal with no text. An obvious debug panel in the corner is
great"; and wind shown as in Ghost of Tsushima or Breath of the Wild.** Built: the readout is one
debug panel top left (`HelmHud`, F2 hides it) and nothing else is written on the screen, only the
dot where you look (brighter when a hand can take hold); the wind is lines in the air
(`WindLines`). Things that were told in words and now have no sign of their own, still to design:
what a handle is and does before you take it, the mast's and beams' strain before they break,
"holed" and how fast it leaks, the point of sail and a stalled sail.
**Time hurried on (the user, 2026-11-15):** F5 steps the world's time faster (2, 3, 6, 12, 30
times), F4 puts it back; the day, the weather, the clouds, the birds and the sea's memory of the
wind go by it (`SeaClock.World`), the waves themselves do not. The keys are listed in the debug
panel. At 30 times the frame rate halves (the sky's light is worked out again every frame).
The sail is cloth (`Boat.ShapeSail`) and the wind lines were made faint (the user: "too bold and
stylized").
**Optimising (the user, 2026-11-15: "further optimization, quarter time cloud updates, those type
of things"):** measured first with a cost meter on every update (`Cost`; the benchmark writes
`*.costs.txt`). Floating the hulls was two thirds of the main thread: now a Burst job
(`SeaSampler`, `Sea.SampleMany`; the same answers to 0.003 mm), 2.5 to 4 ms down to 0.2 to 0.6.
The clouds trace one pixel in four of their half-size picture a frame (`CloudFeature.quarter`):
the fair sky's GPU time 6.9 ms down to 3.3. Two shadow cascades, not four; the spray's and the
wind lines' sea heights asked for all at once. The benchmark at 1440p on the RTX 4080 Super went
from 119-220 fps to 264-486 (`reports/bench-2026-11-15-1440p-optimised.csv`). **Not judged in
motion:** the quarter-traced clouds while the view turns fast or time is hurried on. What costs
most now: `Birds.Update` (0.4 ms), then the hulls' forces (0.2 to 0.3 ms).
**Off the boat (the user, 2026-11-15: "get off the boat, go ashore, climb back aboard, swim";
"I want first person for this game", not third; swimming should "feel normal", though the ocean
could be overwhelming):** built in `Sailor`. Options were given for swimming (surface swim, the
same steadied, full diving, none) and the first two built as one: the head stays above the water
and follows the surface a moment behind (`swimCalm`), never under it; no diving. Space at a
boat's edge steps over the side; taking hold of a boat looked at, within reach, climbs aboard
there; wading slows you; land is walked standing. **Then (the user: "diving and IK motion for
swimming, and a full body that you see when looking down"):** a body of plain limbs on IK (`Arms`:
kneeling aboard, striding ashore, a breaststroke and a frog kick when swimming); diving (look
down past 25 degrees and swim forward; the body floats up when let be; a breath lasts 30 s and the
view darkens as it runs out; `Sailor.Under`, `Breath`); under water the sea is drawn from below
(a bright window overhead, a dim mirror round it), the water's colour takes the haze's place and
the sky's, and sound is muffled; the bed shows the waves' gathered light.
**Clouds cast shadows (the user asked, 2026-11-15):** each cloud's own, on the sea and the land
(`Sky.CloudShadows`, `CloudShadow.hlsl`), and the scene's sun dims when a cloud comes over the
view. On the sea they are a faint darker band, as they are at a glancing look; not judged from a
boat with a cloud passing over. **Released as Alpha 0.0.2** (`tools/release.sh alpha`).
**After 0.0.2 (the user, 2026-11-15: "rudimentary underwater with light rays and bubbles... get
dark as we go down... life in the water, similar rules to the birds, prey and predators,
schooling, and the predators can disrupt that"; seaweed and rocks "eventually"):** `Underwater`
(the water's colour by the way you look and how deep, shafts of sun, your breath as bubbles, specks
adrift; no bed is drawn in the deep, the dive goes to 25 m) and fish (D14: `Shoal`, `Fish`).
Checked in stills from a script, not swum by hand.
**Then "a coral reef too; underwater near islands should feel alive":** `Reef` (coral on the reef
and in heads on the lagoon's sand, sea grass in beds, weed and boulders on rocks, all from the
island's seed) and two more fish that keep to the coral (damselfish, parrotfish).
**Multiplayer (the user, 2026-11-15: "let's add in the multiplayer stuff now, two players... the
5e game has proven multiplayer"):** ported from the 5e game (`Scripts/Net`, D1): Netcode for
GameObjects 2.13, one player hosting. The host runs the boats; each player runs their own body and
says where it is on its boat's deck (so a crew mate stands still on a pitching deck on every
machine: the 5e game has nothing for this, it was the one new thing); the world's clock is the
host's, and the sea, weather, islands, birds and fish come out of it and the seed on each machine.
`tools/net.sh` proves it on one machine: the raft within 0.27 m between the two, both players seen
by both, and the joiner's hand on the tiller turning the host's rudder. **Relay join codes work** (the project is linked to
Unity Cloud since 2026-11-15; `tools/net.sh ... online`). Voice: the 5e game decided on Vivox but
never built it; nothing to port. Not shared yet: lashing and broken masts' spars, grounding's
holes, who holds which handle (two can take the same tiller), the motor canoe's throttle from a
joiner's helm keys (the tiller in hand works), time and wind keys on a joiner's machine (the
host's only), the joiner's own boat feeling slams. Far apart, each machine's sea is the one for its
own view (D12), so a boat a joiner sails far from the host floats on the host's water.
**The body and voices (the user, 2026-11-15: use "the same robot model asset" as the 5e game, not
"a bunch of manual inverse kinematics... we can look at re-skinning that model later"; and "look
into the crew-build game... voice chat... is going to be a core aspect of this game... proximity
voice chat and ways to make your voice louder like a megaphone"):**
`RobotBody` puts the 5e game's robot (Unity's Starter Assets humanoid; idle, walk, run) on each
player: crouched aboard, swimming by the 5e game's own swim pose (its `SwimPose`: there is no swim
animation there either; treading upright, a breaststroke and frog kick moving), a hand put on what it holds; one's own has no
head. The pack is copied into `unity/Assets/Starter Assets` by hand and is not in git (as in the
5e game; 82 MB, Asset Store terms): a fresh clone draws the plain limbs (`Arms`) until it is
copied in. `NetVoice` is crew-build's `CrewVoice` ported (Vivox 16.12.1, one group channel a
session, each voice a 3D AudioSource at its speaker's head; full to 3 m, gone at 45 m) with **the
speaking horn** added (`Grip.Horn`, a thing on each boat a hand picks up: full to 12 m, gone at
260 m). **The user linked the project to Unity Cloud and switched on Vivox (2026-11-15), and it runs:**
`tools/net.sh <folder> 45 online` hosts through Relay, joins by the code, and plays a recording
into the host's voice; the joiner hears it from the host's body (level 0.13). **Still not heard
by a person, nor tried with microphones on two machines, nor the horn by ear.** crew-build's own
voice was proven only by a recording played in, never heard by a person (its HANDOFF).
**Helping each other aboard, and diving (the user, 2026-11-15: "grab their arm and pull them up
onto a boat. Maybe it's hard to get onto the boat yourself in the water and need your friend";
"dive off the boat where you jump and cut your body headfirst into the water"):** from the water,
taking hold of a boat is now hanging on to its side (`Sailor.HangingOn`); both hands and forward
haul you up (2.5 s a raft, 5 s a hull, a quarter more each wind strength); a crew mate aboard
who looks at a player in the water and holds a free hand on them for 0.7 s has them on deck
(`NetSailor.PullAboard`, an RPC to the swimmer's machine). Space at the edge going forward is a
dive (`Sailor.Diving`: a thrown arc, the robot laid head first along it, in at about 60 degrees,
gliding to about 2 m under). Proven by `tools/net.sh <folder> 36 local pull` (the joiner hangs
on, the host pulls it aboard) and a filmed dive with its numbers. **Not yet tried by hand: the
times are guesses, and whether hauling up alone is hard enough to want a friend.**
**An anchor and the village (the user, 2026-11-15: "we need an anchor"; "a village on the island
we start near. Grass huts with a communal area and a fire at night. Maybe we make the island a
bit bigger too. Make sure the village has a dock that we can bring our boat to"):** every boat
has a stone anchor at the bow (`Anchor`, `Grip.Anchor`: W lets it go, S hauls it in; shared over
the network). Tried in the lagoon in 4 m: the raft with its sail set in wind 3 stayed on its
20 m of line, and hauled back up to its stone. **Dragging has not been seen happen, and the line
has not been looked at in a picture.** The home island is bigger (radius 96 to 118 m, reef 180
to 190 m: no more, or the reef reaches the start). `IslandPlan.Home` sites the village on the
most level ground within 60 degrees of the gap (seed 1: the east shore, 37 m in) and levels it;
`Village` (Scripts/Land) builds six huts, a shelter, log seats, a fire, and a 12.5 m dock with
torches, lit from 17.6 to 6.4 by the hour. Huts are solid but can't be entered; no villagers.
**A bug found on the way, there since multiplayer went in:** Netcode's rigidbody holds a boat
kinematic until it is spawned, so with no session the boats did not move at all, and a boat's
inertia, measured while held, was 1 (a hosted boat rolled on that). Both fixed (`NetBoat.Update`,
`Boat.SetUpBody`); `tools/polar.sh` has not been rerun since.
**The beginning (D16; the user, 2026-11-15: "Start game shipwrecked on an island. You build raft
and sail to the smoke as step 1"; "Build it. We'll work on travel time later. 20 min might be too
much"):** a played build now begins wrecked on a cay 1.5 km east of the village (`Castaway`,
`IslandPlan.Wreck`, `IslandPlan.WreckAway`): carry five logs and the mast to the log in the
shallows, and the raft is there; the village's smoke (250 m, half hazed, there from the first
moment) is over the horizon by day and its fire a point of light by night. The Editor and the
tools still begin aboard off the village. Tried by script only (the ADR's "Not tried"). **Open,
the user's: the crossing's length; whether other islands smoke before you land (a beacon you
light was proposed); the compass and the steps before it (D16).** Two things broke on the way
and are mended: a build's scene would not load at all ("level0 is corrupted") because
`RobotKit` shared a file with `RobotBody` (now its own file: the robot may have been missing
from builds for some commits before); the smoke was not there for its first 80 s.
**Alpha 0.0.3 (the user, 2026-11-15: "cut the next release... start on the island but also... a
button to jump ahead"):** `Castaway.SkipToRaft` (F6: the raft built, you aboard it) and
`SkipToVillage` (F7: aboard the raft off the village's dock); buttons for both under the debug
panel; the host's in a session. Released as `v0.0.3-alpha` (`tools/release.sh alpha`).
**Falling off (the user, 2026-11-15: "Can you fall off the boat? ... a good mechanic to add
especially in rough seas. Maybe you can hold on?"):** aboard with no hand on anything fixed, a
deck tipped past 20 degrees (a raft; 30 a hull, whose sides keep you in to about 40) slides you
down it and over the side; a hand on the tiller, an oar, a line or the anchor's post holds you
on (`Sailor.Work`, `slipRaft`, `slipHull`, `surefooted`). Tried with the raft held tipped: 15
degrees stands, 28 with a hand on the halyard stays, let go and over. **Not tried in a real
sea: whether a gale tips a raft that far, or too often.** Also: a host's jump ahead takes its
crew with it (`Castaway.Follow`), tried through Relay with hurried time (`tools/net.sh <folder>
60 online warp`); not in a release yet (0.0.3 leaves a joiner on the beach).
**The figure dressed (the user, 2026-11-15: "skinning the robots with something more appropriate
for the game's aesthetic"):** `RobotBody.Dress` paints the robot's plates out for skin and puts
on a dyed wrap, arm bands (each player's own dye, by client id) and a straw hat (not on one's
own head). It is still the robot's shape, joints and all: a figure of our own is the real
answer (a CC0 or bought humanoid drops in with no code change; the user's to choose).
Released with the falling off and the crew-follows-the-jump fix as `v0.0.4-alpha`.
**The demo's three places (the user, 2026-11-15: "the first is the island... raft parts spread
around the island you have to go collect... the second is... at the village, jump ahead to
that... the third jump ahead point would be... in the middle of the ocean, no islands around,
and a huge storm rolls in with giant swells... like the perfect storm movie... on a tiny little
raft"):** `Castaway` now has three jumps (F6 the raft built, F7 the village, F8 a storm at sea;
buttons under the debug panel; the host's, and its crew follows each: `Jumps`, `Follow`). The
storm (`SkipToStorm`, `Storm`): the raft put at (2600, -2600), 4 km from any land, the sky
forced to a storm (`Sky.force`, so rain and lightning) and the sea taken by hand to wind 5.4,
full gusts and a 6 m swell (shared: `NetWorld.seaByHand`). Measured: waves Hs 12.9 m, the raft
carried from 8 m under the mean level to 7 m over it, tipped to 26 degrees; with empty hands
off the raft in about 8 s, with a hand on the anchor's post still aboard after 28 s. The parts
of the raft now lie round the wreck island's shore (five logs and, on the far side, the mast).
The hat sits on the head (`RobotBody.HatOver`); one's own is only a shadow. **Not looked at:
the storm in motion or by hand, its lightning, whether Hs 12.9 is too much (the user asked for
about 50 ft crest to trough, which it gives), getting back aboard in it.**
**Where to build (the user, 2026-11-15: "make sure it's obvious where you're supposed to build
the boat... a skeleton of a boat that's kind of ready... you're adding the logs to the boat. That
way there's no chance of you... not seeing the smoke ahead"):** the raft's frame lies in the
shallows from the start (its two outer logs and both cross beams, `Castaway.AtStart`), straight
ahead of where you wake, with a spar and a strip of sailcloth stood in the sand beside it; four
logs and the mast are left to find. From the far side of the island the spar is hidden by the
palms.
**After the user played 0.0.4 (2026-11-15), built as 0.0.5 (not released):** full screen by
default (Alt+Enter a window); the debug panel and the frame times shut until F2 and F3; running
(Shift, or the left stick pressed) and a jump on the ground (Space or X); walking on against a
boat's edge takes you over it (running: a dive). **Each of the raft's parts is its own thing**
(the user: "it just appears in your hand and the log stays on the beach. Should be able to
drop. Look into the lumber yard from CrewBuild"): the one looked at is taken, carried, and falls
where it is let go (`Castaway.Part`, `Flotsam`; the host keeps them, `NetWorld.partPlace`;
untouched ones lie still, or they roll into the surf). A lowered square sail no longer jumps
from side to side of the mast. A swimmer's eyes are kept 0.42 m off a boat's hull and one's own
body back out of the view. **Getting off the wreck island** was hard for three reasons, all
changed: the raft was built in half a metre of water and sat on the sand (now a metre); the
village lay across the wind (the island is now north-east of it, the village within 45 degrees
of downwind for the first half hour); the raft is slow (sail 6 to 9 m2; still about 0.8 m/s in a
6 m/s wind: the crossing is half an hour and wants its own work). A fourth jump, F9: the open
sea in the weather as it is. The surf is lines of breakers that run in (`Sea.shader`, by the
depth), not a sheet of white: still foam on a flat sea, not waves that rise and break, which is
the real answer and is not started. **F10 takes a playtest note** (a picture and a line of
where and what, in `notes/` under the game's data folder): the cheap way to find what is wrong.
**Not tried: two players carrying parts in one session; any of this by hand.**
**The tour (the user, 2026-11-15, asked for "a repeatable process to look for clipping and
graphical issues and game play difficulties that is cheap"):** `tools/tour.sh` and `Play/Probe`,
eight scripted stretches, a line of numbers each, kept in `tools/tour.txt` and diffed against the
last run. Its first run showed why "leaving the village was hard too": under sail the raft is
blown back on the shore (the wind that brings you there holds you there: -11 m in a minute, 25 s
aground), and by oar it made 0.7 m/s. The raft is now easier through the water (`slips` 0.35)
and its oars stronger: 0.95 m/s under sail (was 0.66), 1.43 m/s by oar. **Leaving the village
still has to be done by oar: nothing in the game says so.** The first crossing is still some 26
minutes. In fair weather under sail the raft now tips to 22 degrees at moments, past where empty
hands begin to slide (20).
**The menu (the user, 2026-11-15: "add a esc / start button menu and move the multiplayer stuff
there. Then add an exit button. And a save / load"):** `Play/PauseMenu` (Esc or Start): go on,
play together (host online, host on this network, a box for a join code or an address, leave),
save, load, full screen or a window, leave the game; a few lines of the keys. Alone the world
stands still while it is open. The session's buttons are gone from the debug panel. One save
(`save.json` in the game's data folder): the clock and hour, the raft's building and where each
loose part lies (`Castaway.Save`, `Load`), the raft and its sail, the storm, and where you are;
the host's in a session. Tried by script: saved on the beach with a log laid and one dropped,
went on to the storm three hours later, loaded, and was back; and aboard at the village.
**Not tried: the menu by hand or with a pad (the join box needs a keyboard); a load in a
session with a crew member; a crew member's own place is not saved.**
**Then "lots of floating bases... coral should be growing on something, maybe rocks first" and
"underwater caves or tunnels too":** every growth is stood on the bed as it is drawn (a ray down
onto the island's own collider; the plan's formula and the coarser mesh disagree by up to tens of
centimetres) and coral grows on a boulder sunk in the bed. **Tunnels under the reef**
(`IslandPlan.Tunnels`, one to three an island with a reef): the plan cuts a channel through the
reef to the floor (`Shape(..., tunnels: false)` gives the reef whole), and `Reef.Roof` lays the
reef's rock over it as a slab with a collider. The swimmer looks for the ground from its eyes when
under water, is held under a roof, and can't swim through a wall (`Sailor.Walled`). A height map
can't have a cave: real caves (in a cliff, branching, with air in them) need ground that isn't
one. Checked by putting the sailor in each place
from a script, **not by hand with the keys**. Not built: an anchor, tiredness, diving, a body.
Known gaps in these: no planets, meteors or comets; the star catalogue is a scatter with no
constellations to name; clouds by moonlight and the orange glow at moonrise are as the sun's and
not judged; the far storm's pale band is faint; the landing spray was only judged in one still.
Left: then the cheap
performance items if wanted (cloud march cuts, buoyancy in a Burst job for four boats, two shadow
cascades). The hawk's screenshots are still not judged.

The user's order (2026-11-14): the wave bank first (done), then wakes, then the rest of D12; then
high seas, lightning, sheets of rain and gusts (done, first pass); then the island generator
(done, D13); then birds (done, D14, first pass). More life is to come on the same foundation (the
user: "we'll have other life later"). **The whirlpool "like in Pirates of the Caribbean 3" is shelved** (the user,
2026-11-14: "let's shelf the whirlpool for now"); when it comes back, design it with its sign and a
way past first (D2, D5; `docs/IDEAS.md`: "spinning foam, a roar, birds circling; slack water only:
time it"), and ask where it lives and how deadly it is.

1. **The user to judge the wave bank and the wake in play**, then finish the wake (D12 step 5):
   call `Wake.Splash` where things hit the water (the sailor jumping in, an oar's catch, a dropped
   thing), spray where `Hull` sees the bow hit water fast, a wider and coarser foam trail (about
   500 m) so a far boat's wake shows, and tune the strengths (`Wake`'s fields; the foam terms are
   in `Wake.shader`'s Step pass and `Sea.shader`'s last foam line).
2. **Storms that frighten (the user, 2026-11-14: "big storms should be scary on the water"),
   what's left:** crests that break and tumble, sound, lightning and the gust front (D11 step 3), a
   higher sea (the rogue wave group and swell from the lows, D12 step 3), better streaks near the
   view, stronger crest spray. Then the surface's leftovers (D12 step 2): murk by region.
   **The day and night cycle is built, a first pass (D15):** the day by the clock, stars from the
   seed, the pole star, the moon with its small moon. Still to come from the user's asking
   (2026-11-14): planets, meteor showers and comets on fixed dates; and "maybe we go shorter on
   all, but later" (the weather's ten minutes too).
3. **Swell from the lows, crossing seas and the rogue wave group (D12 step 3); the gust front and
   gusts on the water (D12 step 4, D11 step 3).** Sudden weather the user asked about: a sharper
   cold-front shift (2.5 minutes wide now), fog banks, waterspouts.

Then the sky's list:

1. The user to judge D11 step 2 in play: ten minutes from veil to rain, the wind turning, how often
   fronts come (a low passes a place about every 80 minutes, but only places on its right get its
   fronts), and whether the sky is grey too often. Then stratus and fog (the warm sector is full of
   stratus that isn't drawn).
2. Finish phase 3: a thinner, wider anvil that the core doesn't poke through; more billow on the
   storm's sides (`storm-cold` is a slanted box). (The tall thin cumulus blobs are done.)
3. Phase 4, lighting: in-scatter probability darkening edges and bases, height-graded ambient,
   dark sea bounce, back-scatter floor, two-octave multi-scatter (report, section on lighting).
4. D11's build order from here: (1) finish the missing clouds: stratus and fog, a better
   nimbostratus; (3) lightning, thunder, the gust front, swell (a far low's swell is now easy: the
   systems are known); (4) the time of day from the shared clock. The paper test in D11 (a front on
   P2's forecast strip) is worth doing before much tuning.
5. Measure the cloud pass's GPU cost (a GPU timer, or a build).

## How to work here

- The Editor is driven with the `unity` CLI (see `unity/CLAUDE.md`). Tests: `unity command script
  eval --timeout 300 -- --code "$(cat ../tools/tests.cs)"` (all pass; the answer ends "all passed").
- Screenshots: `tools/shots.sh <folder>` (aboard and overview). For the sky: `tools/sky.sh <folder>`
  shoots the views in `tools/sky-views.txt` (the start's tower building and storming, a storm on a
  cold front from the clear air behind it and at dusk, the warm sector's deck, fair air behind a
  cold front, the start's warm front every two minutes from clock 0 to 16 minutes, its cold front
  from 26 to 34 minutes, and four with the weather set by hand: the halo, a mackerel sky, the grey
  veil, the rain sheet), each at a fixed clock and time of day, in Play mode, after 90 frames;
  `python tools/sheet.py <folder>` makes `sheet.png` of them. It leaves Play mode running (`--stop`
  to end it). Don't pipe it into `head` (that kills it after one shot). The weather comes from the
  ESE for seed 1: run `tools/weather.cs` before aiming a new view.
- The weather's cheap check: `unity command eval --result-only --timeout 300 -- "$(cat
  ../tools/weather.cs)"` (the answer is a JSON string: decode it to read the table).
- Read an eval's answer with `unity command eval --result-only`: the plain output's "success"
  column is `true` whatever the code returned (this hid that shots were being taken in edit mode,
  where the kept clouds never settle and the camera move lands on the edited scene).
- After editing `SkyCommon.hlsl`, the shaders need a forced reimport or captures show the old
  one; `tools/sky.sh` does it and prints "shaders ok" or the errors.
- Values the cloud pass reads must be set as globals: `Sky.cs` sets each through `SetF/SetV/SetT`
  (material and global). A uniform only given a default in a shader's Properties block reads 0 in
  the pass (this hid all sunlight on clouds once).
- Noise scales must divide 120 km (the clouds' wrap) or the drift wrap shows a seam.
- Inline Python in a bash heredoc breaks on apostrophes and mangles `\n` and `\r`, and so does a
  heredoc that writes the script: make the script with the Write tool, then run it.
- A shader global array keeps the length it was first set with until the Editor restarts (the
  shader silently got 8 of 48 waves): rename the array when growing it, and read the console's
  warnings before trusting a screenshot.
- With the Editor unfocused, Play mode's clock runs slowly: wait on the game's own state (an eval
  in an `until` loop with a count), not on `sleep`.
- `tools/sea.cs` (in Play mode) is the sea's cheap check; `unity recompile` answers HTTP 400, so
  compile with `unity command eval -- "UnityEditor.AssetDatabase.Refresh(); return 1;"`.
- Build the scene only with Play mode stopped. LF line endings (`sed -i 's/\r$//'`).
- Commit only when the user asks; the branch is `u1-sailing-test`.

## Loose ends

- A `tools/shots.sh` started at 11:19 on 2026-11-14 (process 205192) is still polling the Editor
  every 5 seconds and will never finish (seen still running on 2026-11-15). It takes no shots and
  does no harm; the user can end it with `kill 205192`.
- The sea under a far storm is higher (D12, `Sea.Rough`), but the bank is still the one for the
  wind where the view is: one sea for two crews far apart needs the bank itself as a field.
- The raft floats high (820 kg on 3.7 m3 of logs: about 11 cm under of 40, like balsa). As heavy
  as real logs (2100 kg) it sat half under but made 0.5 knots where it makes 1.7: left as it was.
- Patterns (the user sent a shot of a grid in the far water, 2026-11-14): fixed by laying each layer
  of the small waves bigger with distance (`DetailFrom` in `Sea.shader`) and keeping the smallest
  layer out of far foam. Checked from 12, 70 and 300 m up, toward and away from the sun, at
  strength 3. Whitecaps from above are ragged white patches, perhaps too many and too hard-edged.
- Foam streaks down the wind are off (`_Streaks` 0 on the sea's material): they looked like
  scratches near the view and bars far off. They need a better way than a stretched texture.
- In one gale shot from inside the heeled longship a patch of sea showed through the hull's inner
  side: the hull mask only hides the sea where you look down through the boat's open top. Probably
  older than this session's work (not checked against the old code).
- Pressing `\` to give the wind back to the weather makes the sea jump once (a test key).

- A building cell (towers, no storm yet) doesn't stand out as a tower in the shader: from 13 to 22 km
  it reads as a flat mass or part of a deck. The old code's `tower-near` view looks the same, so
  it's phase 3's shapes, not the weather; storms (which have a core) draw well. Worth fixing with
  phase 3, since the start's tower is meant to be the first thing to read.
- The grey-veil view's shards and white streaks are fixed (the user sent the shot, 2026-11-14), in
  `SkyCommon.hlsl`: a cumulus's height goes by its own footprint (`heap`, to the power 1.35: never
  taller than wide), the thinnest outskirts of a footprint hold no cloud (`solid`), the low clouds
  under a veil get far less sun and less sky light, and the middle puffs (`MidLayer`, 5 km) are
  hidden where the grey veil under them is thick (they drew in front of it). A faint row of pale
  specks is left low on the horizon in that view. The cold-front storm in `storm-cold` is still a
  slanted box (older, not touched).
- The rain sheet's ruled dark bar is fixed (the user sent a shot of it, 2026-11-14): in
  `SkyCommon.hlsl`'s `Density` the sheet is read a few kilometres off by noise (a wandering, ragged
  edge), comes on thin and high and lowers as it thickens (a layer of its own over any deck until it
  reaches it), has a lumpy base, and rains only where thick. Views `front-edge`, `front-edge2` and
  `front-04` to `front-14` show it. Its dark masses still have rather flat, hard-edged faces, and the
  sheet overhead at the rain's start is patchier than a real nimbostratus.
- The wind turns in the northern hemisphere's sense always (`WeatherCells.Wind`); `Sky.latitude`
  isn't read. A southern map would need the sign flipped.
- Stratus is filled (0.7 in every warm sector) but not drawn, so the warm sector shows as a deck.
- The start's tower stands ahead of the warm front, not in unstable air: the one exception to D11's
  rule, kept so a new crew sees a tower in the first minutes.

- The user said to commit as needed: commit and push on `u1-sailing-test` at each working step.
- The before and after sheets were in the session's temp scratchpad and may be gone; `tools/sky.sh`
  remakes them (check out `fcb6e66`'s `SkyCommon.hlsl` and `Sky.cs` for the before).
- `unity recompile` answered HTTP 400 once this session; entering Play mode compiled the change.
