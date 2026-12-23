# D12. The sea is a wave set that remembers the wind (2026-11-14)

**Status:** Accepted (in force: the game's sea is this wave set; what is built of each step is in "As built")

- **Decision:** the open sea (D3) is a fixed **wave set**: for a seed, the
  same waves for ever, each with its own way, length and phase. The weather
  never changes which waves there are, only how high each one is. The sea
  **remembers the wind**: each wave's height is a mix of what the wind of the
  last minutes would raise, short waves following the wind in seconds and
  long ones in minutes. It is still a pure function of the seed, the shared
  clock and the place (D2, D3), because the wind's past is (D11).
- **Why:**
  - The sea jumped. The old sea rebuilt all eight waves at each half step of
    wind level and each sixteenth of a turn, so the whole surface popped
    under the boat. With a set only heights change, and they change
    smoothly.
  - Sudden weather needs it. A gust front or a cold front's turn of the wind
    (D11) can now hit in seconds: the chop comes up at once, the big waves
    follow, and the old sea lingers after the wind has gone round. That
    lingering sea crossing the new one is a **crossing sea**, the warning sign of a
    rogue wave (docs/design/IDEAS.md).
  - Patterns. Eight waves within 40 degrees of the wind repeat to the eye.
    The set's waves are nudged off any even grid of lengths and ways, and
    48 are drawn.
  - Precision. Waves are measured from a place near the view, with each
    wave's phase there worked out in double precision, so the sea is as
    sharp 100 km out as at the world's middle.
- **A boat floats on exactly the water that's drawn:** the shader draws the
  48 highest waves and the CPU floats boats on the same 48. (First built
  floating on the 16 highest to save time; the user saw the boat "isn't
  floating right", and that was taken back. `tools/measure/sea/float.cs` checks it: the
  two agree to under a centimetre as a rule, 3 cm at worst in a gale.)
- **Build order** (each step leaves the sailing test better):
  1. The wave set, the sea's memory of the wind, and the origin near the
     view. *Built.*
  2. The surface: detail from tiling textures at unrelated scales (not
     lattice noise, which breaks far from the world's middle), the sun's
     glitter path and roughness from the wind far off, whitecaps by wind
     level, cloud shadows on the sea.
  3. Swell from the lows (D11's warning sign), crossing seas, and the rogue wave as
     a **wave group** placed by the seed and the clock where seas cross.
  4. The gust front and gusts seen on the water (D11 step 3).
  5. Wakes, splashes and rings: a ripple simulation and a foam trail round
     the view. For looks only, on each machine: they never move a boat, so
     D3 holds. *First pass built.*
- **As built (step 1, `SeaWaves`, `Sea`, 2026-11-14):** the numbers are
  first guesses.
  - **The set:** 11 bands of wavelength (each 1.55 times the last, from
    1.6 m to about 130 m) by 16 ways round the compass: 176 waves, each
    nudged in length and way by the seed.
  - **The wind sea:** for a wind, energy goes to the waves near the peak
    length for its wind level and within about 40 degrees of it (shorter
    waves spread wider), adding up to the same heights as before (0.08 m
    calm to 3.6 m in a gale).
  - **The memory:** the wind is asked about at 0, 15, 30, 60, 100, 150, 220,
    300, 400 and 520 seconds ago. A band remembers for three seconds per
    metre of its wavelength, between 20 seconds and 5 minutes. Worked out
    once a second on the shared clock and blended between.
  - **The swell:** three waves of its own (a main one and two near it in
    length and way, so it comes in sets). Still a fixed number on `Sea`.
  - **Crests:** every wave has the same sharpness, set so the highest crests
    fold a little and almost none loop over (tested).
  - **By hand:** with the wind keys or the measurer, the sea eases to the new
    wind's sea over a few seconds.
  - **Cost:** the weather's past costs 0.02 ms a call, ten calls a second. A
    hull corner's sample costs about 6 microseconds (48 waves, where the old
    sea had 8): 1.6 ms a physics step for the raft's 249 corners. More boats
    will need the sampling moved to a job.
  - `tools/measure/sea/sea.cs` is the cheap check: the waves as they are, the costs, and
    the biggest jolt in the water under a point over ten minutes of weather.
- **As built (step 2, the surface, `Sea.shader`, `Sea.Detail`, 2026-11-14):** a
  first pass, tuned by eye on screenshots aboard at three wind levels.
  - **Ripples:** a tiling texture of small waves painted from numbers (56
    waves running every way, each a whole number of times across the tile),
    laid at three sizes (9 m, 3.7 m, 1.3 m) and five turns that never line
    up, drifting with the wind far slower than it. Their steepness is the
    wind's (Cox and Munk's slopes). The lattice noise is gone, so nothing
    breaks far from the world's middle.
  - **Seeing into the water:** the sea is drawn after everything solid and
    shows what is behind it (a hull, an oar blade, the bed), bent by the
    ripples. Light dies with the water it crosses, red first: down from the
    sun to the thing (further when the sun is low) and back up to the eye
    (further when you look along the surface than straight down, so the
    masthead sees deepest). Murk (`Sea.murk`; a high sea stirs it up) and
    rain on the water cut it short; the sun's glare off rough water and the
    sky's reflection lie over it; foam hides it; a boat's shadow has no
    glare. Sand shows turquoise under a metre or two and is gone under
    twenty. Seen on the test island: the lagoon bright at noon, dark with a
    low sun ahead.
  - **Whitecaps:** over wind level 2 the highest crests break, more the
    harder it blows. Far off the sun's glint widens to a soft path and the
    sky's reflection blurs.
  - Not done: murk by region (plankton, river mud); cloud shadows on the
    sea; foam streaks down the wind; light rippling on the bed; nothing
    under water is lit less for being deep until the sea is drawn over it,
    so from under the surface it would look wrong.
- **As built (a storm on the water, `Spray`, `Sea.shader`, 2026-11-14):** a
  first pass, tuned by eye on screenshots of a storm set overhead by hand.
  - **The weather over each stretch of water:** the sea's shader reads the
    sky's regional textures, so the water is dark under a storm and bright
    where the sun gets through, rain pocks it and hides what's under it, and
    it is white under a far gale (a storm's own wind whitens its water). No
    sun glint under thick cloud.
  - **Whitecaps and streaks:** more crests break the harder it blows; over
    wind level 2.6 foam is blown into lines down the wind, in patches. The
    lines lie along the two of sixteen fixed ways nearest the wind's,
    cross-faded, so a turning wind never swings them round. **Off for now**
    (the material's `_Streaks` is 0): they read as scratches and bars.
  - **Spray (`Spray`):** specks torn off the highest crests round the view
    and carried down the wind; a burst where a bow comes down into the water
    or meets a wave fast (with a splash in the wake), and a feather off the
    bow at speed. **Rain** round the view under a rain cloud, slanting with
    the wind.
  - With what was there: a gale's sea (3.6 m), the murk stirred up, the
    light dimmed and the haze thick (D10).
  - Not done: crests that break and tumble; sound; lightning and the gust
    front (D11 step 3); a sea any higher than a gale's (the rogue wave
    group, swell from the lows). The streaks near the view still look like
    scratches; spray off the crests is faint in the shots.
- **As built (step 5, the wake, `Wake`, `Wake.shader`, 2026-11-14):** a first
  pass, tuned by eye on three screenshots.
  - A texture of 1024 texels over a 128 m square follows the view (12.5 cm a
    texel), holding the ripples' height and foam.
  - Each frame every body is drawn into it from above as how much of the
    water it takes up: hulls, oar blades (counted for less) and the sailor.
    Where that changes the water is pushed, and a wave equation carries the
    push outward at 1 m/s: slower than a boat sails, so the ripples trail
    off the bow in a V. Foam is left where a body churns the water and fades
    in about 7 seconds.
  - `Wake.Splash(place, radius, depth)` is for anything that falls in: rings
    and a patch of foam. Nothing calls it yet.
  - The sea's shader bends its normal by the ripples and whitens by the
    foam. The ripples don't move the surface's own height.
  - Not done: spray; a wider, coarser foam trail so a far boat's wake shows
    (past 64 m there is none); the ripples lifting the surface near the
    view; its cost on the GPU isn't measured.
- **As built (high seas, gusts, lightning, sheets of rain; 2026-11-14):** the
  user asked for seas "like the movie Perfect Storm", lightning, sheets of
  rain and gusty wind. First pass, judged on screenshots of the raft.
  - **High seas:** the wind level now runs past a gale to 5, a storm
    (28 m/s, a 7.5 m sea, 140 m crest to crest) and 6, a hurricane (37 m/s,
    13 m, 220 m). The set has 13 bands (to about 300 m) and 64 waves are
    drawn and floated on. A storm cell's own wind still adds 2.6 to the
    wind level where you are, now up to 6: a storm in a fresh breeze blows
    4.6 (a 6 m sea), on a cold front's squall a hurricane. The raft's mast
    breaks; the raft floats (to 8 cm of the drawn water at worst).
  - **Gusts (`Sea.Gust`, `Sea.WindAt`):** five long waves of "more wind,
    less wind" fixed by the seed, drifting the steering way at 11 m/s on the
    shared clock: a pure function of the place and the time, the same in
    the shader. The sail takes the wind where the boat is, gusts and all;
    the readout shows it. A gust's patch is ruffled, dark and whiter; the
    rain is heavier in it. How gusty: 0.15 in fair weather, up to 0.95
    under a storm in rain (`SeaWeather.gusts`).
  - **Lightning and thunder (`Lightning`):** each storm cell flashes in
    about half of the clock's 2.4-second spells at its height, at a place
    and with strokes fixed by the seed and the clock; under half strike the
    sea, drawn as a bolt. A flash lights the cloud round it, the sea, the
    spray and the boat. Thunder is made from numbers (a rumble, and a crack
    for a strike within 2.5 km) and comes at the speed of sound.
  - **Sheets of rain:** tall soft veils among the drops, thick in a gust and
    thin in a lull.
  - **No grid from above:** each layer of the small waves is laid bigger the
    further off it is seen, one size fading into the next, so its repeats
    never show. Foam is lit by the light there is (it was a fixed white).
  - Not done: the thunder hasn't been heard by anyone (made, not listened
    to); in-cloud flashes weren't caught in a shot; big seas have no
    middle-sized chop on their faces; crests don't tumble; a storm cell is
    keyed by its place in the list, so two players could count different
    flashes for the same cell; under the surface the sea isn't drawn.
- **As built (realistic small waves and light, `SmallWaves`, `Sea.shader`,
  2026-11-15; the research is `docs/design/reports/Better water and 60 fps.md`):** the
  user wants "more realistic water to set it apart", as the clouds are.
  - **The small waves are an FFT** (`SmallWaves`, `SmallWaves.compute`): every
    wave from 3.5 m down to 2.3 cm, as three tiling squares (37 m, 7.3 m,
    1.45 m, 256 texels each) summed on the graphics card each frame. Each wave
    runs at its own speed, so the pattern re-forms as real ripples do. A wave's
    phase is fixed by the seed and the shared clock (speeds are whole multiples
    of a turn in 120 s, so the clock loops without a jump); most run down the
    wind. They replace the painted ripple picture slid across the sea (still
    read for the foam's torn edges). For looks only: boats float on the wave
    set, which has every longer wave (D3 holds).
  - **The water is lit by its roughness:** the sea's whole slope variance for
    the wind (Cox and Munk) is shared between what a pixel sees as waves and
    what it can't (far off or at a glancing angle it reads a blurred copy of
    the squares, and the smallest real waves are in no square). The unseen part
    is GGX roughness for the sun's glitter and the sky's reflection, with the
    rough sea's mean Fresnel (Bruneton 2010). This replaced a guessed glint and
    pixels that were either sky or dark water.
  - Checked by `tools/measure/sea/small.cs` (the slopes are the heights' own to 0.996; the
    squares' slope variance comes to 0.94 of the 1 aimed at) and
    `tools/views/water.mjs` (the close water from seven views at a wind by hand).
    Cost: none measurable in the build's benchmark (`tools/measure/bench.mjs`).
  - **Foam that stays** (`SeaFoam`, `SeaFoam.compute`): a square of sea round
    the view (512 m, half a metre a texel) remembers where crests have broken.
    Foam is laid where the surface folds over itself (the wave set's Jacobian,
    sharpened by the small waves' squeeze) and falls to a third every 9
    seconds. The square is in the water's resting places, so foam rides the
    surface as the waves pass and needs no carrying. It thins to lace: it goes
    first from the middles of its bubbles (`Sea.Lace`, a pattern of packed
    bubbles painted from numbers, pulled about so it is never a net). How soon
    a crest breaks is set for each wind level so that as much of the sea is
    white as in a real one (`SeaFoam.foldAt`; `tools/measure/sea/foam.cs` prints the
    share: none at wind level 2, 3% at 3, 25% at 4, 56% at 5, 84% at 6, counting
    thin lace). Beyond the square the foam is where the surface folds now. It
    replaced the whitecaps laid by height in ragged white patches. Cost: about
    0.2 ms a frame. For looks only, on each machine.
  - **The light in the water** (`Sea.shader`): the water's own colour is no
    longer two painted colours but what clear sea water does to light: it
    absorbs red first, then green, then blue, and scatters blue back the most,
    so the colour is "scattered back over absorbed and scattered back" for
    each of red, green and blue. Murk (what a rough sea stirs up, `Sea.murk`)
    scatters every colour and absorbs blue: a storm sea turns slate green and
    paler by itself. The same absorption colours the bed seen through the
    water (as before) and the light through a crest, which now shows only at
    the thin top of a wave (by the wave's height against the sea's), coloured
    by how much water it crossed. The small waves gather the sun into moving
    bright lines on a shallow bed. `_WaterBright` and `_CrestBright` (set by
    the builder) are the two dials.
  - **Things reflected in the water** (`Sea.shader`, `Mirrored`): where the
    water is smooth enough and looked at glancingly enough, the reflected ray
    is followed across the picture of everything solid (20 growing steps, to
    about 350 m, then found exactly) and what it meets replaces the sky's
    reflection. A low island at a few hundred metres shows only as short
    streaks under its shore, as it would on rippled water; it has not been
    judged in a flat calm near a tall thing. No measurable cost.
  - The report's five steps are all built (a first pass each). Their first
    faults, mended the same day: foam far off is torn by a lumpier pattern
    laid bigger with distance (the bubbles' strings are too thin to see
    there, so thick foam was a flat sheet); a fresh breeze (wind level 2,
    8 m/s) has a few whitecaps, about 0.7% of the sea; the wide glitter of a
    rough sea is whitened and brightened to silver; the surf over the reef
    and the fringe on the sand use the same bubbles as the open sea's foam.
    Still to judge: foam patches far off in a storm are ragged streaks now
    but may still be too big.
  - **The sea under a storm** (2026-11-15; `Sea.Rough`, `SeaRough` in
    `SeaWaves.hlsl`): the weather's storms are over places, and every wave
    of the set stands higher under one than where the view is (and lower
    out from under one), by what the wind there would raise in time, held
    between half and twice (the same waves can't be scaled further without
    looping over). The shader and `Sea.Sample` read the same picture of the
    storms (Sky's regional weather, a kilometre a texel), so a boat over
    there floats on the water drawn there (`tools/measure/sea/float.cs` still within
    1.4 cm). The foam's fold, the whitecaps and the roughness go by the
    wind there too; and past where the mesh can show a crest break, the sea
    is as white as a sea in that wind is (Monahan's cover), so the water
    under a storm some kilometres off is a pale band under its cloud.
  - **Slamming** (2026-11-15; `Hull.Slamming`, Kerner's second part): a
    face of the hull that goes under fast is stopped hard, by how fast its
    wetted area grows. A boat thrown off a crest lands at up to 4.7 of its
    own weights (the motor canoe at 18 knots into a 2 m sea); a raft afloat
    feels nothing of it. `Boat.Slam` is what the spray, the sound and the
    view's jolt go by.
  - **The surf** (2026-11-17, B06; `Surf`, `ShoreField`, `SeaWaves.hlsl`'s
    `SeaSurface`): breaking waves along every shore are now part of the one
    function (D3), drawn and floated on alike. When an island is built, its
    grid also gets, for each point, how long a wave takes from there to the
    shore at the shallow-water speed, the shallowest water on the way in
    from the open sea, the distance to the shore and which way it lies.
    Crests stand where that travel time and the shared clock make a whole
    period, so they lie along the shore, run in at the speed the depth
    gives and close up as it shallows; the period is the sea's mean one,
    taken from a fixed ladder of periods (two neighbours blended, so the
    phase never jumps). A wave grows 1.3 times as it shoals and breaks where
    the water is 1.69 times as deep as the open sea's waves are high, none
    offshore of 2.5 times that; after the break it runs in at 0.65 of the
    most the depth holds, and a wash runs up the sand and draws back. Behind
    a reef it is no higher than the shallowest water crossed allows (gaps
    narrower than 24 m count as closed), and on a shore facing away from the
    waves a third as high at the least. In the surf the open sea's own waves
    stand a fifth as high. The broken water carries a floating thing
    shoreward at up to 0.3 of the shallow-water speed. The drawn and the
    floated-on agree to 1 cm (`tools/measure/sea/surf.mjs`, the graphics card's surface
    against `Sea.Sample` at twenty places). For looks only: the white on the
    crests and behind them, at the wash's edge, and the faces lit by their
    slope. Not built: waves bending round headlands beyond what the travel
    time gives, rips, spray off the lip, sound.
- **Not yet:** the set itself is still the sea for the wind where the view
  is: a storm's own long waves come only when the view is under it, and in
  multiplayer two crews a long way apart would each get the set for their
  own place; boats near each other agree.
- **Reopen if:** the buoyancy's cost matters (move it to a job, or float
  boats on fewer waves); boats visibly float off the drawn water in a short
  steep sea; the sea's memory makes a calm after a storm too slow to come.
