# The sea and its waves

Code in `Assets/Boat/Scripts/Sea/`, shaders in `Assets/Boat/Scripts/Sea/Shaders/`. The
decisions: the sea as one function on a shared clock (D3,
`docs/design/adr/0003-the-sea-runs-on-a-shared-clock.md`) and a wave set that
remembers the wind (D12, `docs/design/adr/0012-the-sea-is-a-wave-bank-that-remembers-the-wind.md`).

## The waves

- `SeaWaves`: the sea as one function, a fixed wave set whose heights follow
  the wind's last minutes. Told by `GameClock.Now` (see `game-clock.md`).
  The sea's memory of the wind stays on the game clock, not the weather's
  pace. Check: `tools/measure/sea/sea.cs`.
  - **Who owns what (R32):** the seed's waves are the **wave bank** (`WaveBank`), made once for a seed and only
    read, so seas may share one (`SeaWaves.Bank(WaveBank)`); `SeaWaves.Bank(seed)` makes the sea its own. The sea's
    waves now (the wave field: the drawn waves, their heights and phases, the seam's) are each `SeaWaves`' own state,
    changed only by its own methods (`Set`, `Advance`, `SetSharpness`, `LayFlat`) and read by others through read-only
    views (`waves`, `phase`, `phaseOther`; `count` and `drawn` read only). The memory's tables (`SeaWaves.Lags`,
    `Memory`) are read-only and made once as the type is first used. Check: `core/Tests.Sea/WaveOwnersTests.cs`,
    `SeaSampleManyTests` (the sea sampled bit for bit).
  - **A storm's long ridges (B157):** above wind level 4 the wind sea's
    spread of ways narrows (`WaysNarrowing`: 1 up to a gale, 7 at a storm, 9
    at a hurricane), each band keeping its energy, and the crests' Q is 0.95
    of the usual (`CrestSharpness`), so a great storm's crests run 2.4
    wavelengths across (0.8 before) and fold as much. Below level 4 the sea is
    as it was to the bit. Check: `core/Tests.Sea/SeaLookTests.cs`,
    `node tools/sealook/sealook.mjs stats --wind 5.05`.
  - **A storm's waves come in sets (B158):** the bank is 13 open bands of 16
    ways (1.6 m to about 300 m, each 1.55 times the last) and 11 set bands of
    32 ways (80 m to 270 m, each 1.13 times the last), 560 waves in all; 64 are
    still drawn. Up to a gale the set bands have no energy and the sea is as it
    was to the bit. Above level 4 (`SetsShare`, 0 at a gale to 1 at a storm)
    the open bands' energy longer than 0.3 of the peak length (`SetsGather`)
    is taken out and given to the set bands in a narrow peak round the peak
    length (`SetsSpike`, 0.08 wide in log length): neighbouring waves near the
    peak beat into sets with lulls, the short chop is left as it was. At wind
    5.05 a buoy counts 5.4 waves a set (2.6 before) and lulls of 5.9 waves, 49 s
    (2.8 waves, 22 s, before); crests still run 2.7 wavelengths. The set bands
    remember the wind as long waves do (300 s), so a storm's sea after it has
    passed differs a little from before. Check: `core/Tests.Sea/SeaLookTests.cs`
    (`AStormsWavesComeInSets`), `node tools/sealook/sealook.mjs stats --wind 5.05`
    (`--sets 0` is the sea without them).
- `Sea`: the surface. It mixes the wave set's energy; its mesh's place is the
  origin waves are measured from.
  - Once a second of the world's clock it works out the remembered sea at the next whole second
    (`Sea.Remember`, `SeaPastsAtOnce`, `SeaWaves.Remembered`): the sky's weather here at ten lags back over the last
    minutes (`Sky.PastAt`, about 1 ms each), asked at once on the engine's worker threads (a job a lag), each thread with its own
    scratch of the weather's systems, then mixed in the same order as one at a time, so the sea is the same to
    the bit (T110: 10 to 14 ms in one frame before, the most common long frame aboard).
  - `Sea.Sample` asks about one place. `Sea.SampleMany` asks about many places
    at once on the worker threads (`SeaSampler`, a Burst job; up to 32 where they are asked, and one
    place by the same job): use it for more than one, or `SeaApart` when they
    lie far from each other.
  - `OpenSea.SampleMany` (the core's, a hull's corners in `HullWater`) is `SeaWaves.SampleMany` (T129): the waves laid
    out flat once a call with what each pass repeats multiplied out (`FlatWave`), the four passes that find the water
    over a place taking only the cosine, and the sine and cosine from `SureTrig`, a double-precision polynomial that
    hands back its own answer only where it is sure `Mathf`'s would round to the same float and asks `Mathf` else (about
    one angle in a million). The same bits as `SeaWaves.Sample` a place at a time, height and velocity; about half the
    time (on a 4-core cloud machine 12.7 to 6.0 us a corner in a fresh breeze, 18.9 to 12.4 in a great storm at the
    world's seam; the ship's minute lying in a great storm, `QuickRun.ShipFromStart(0, 0)`, 22.7 to 16.2 s, ending
    at the same roll and water). Check: `core/Tests.Sea/SeaSampleManyTests.cs`. Keep `SeaWaves.Sample` as it is: it is the test's old.
  - `SeaWavesForJobs.cs` holds the jobs' and the surf's Unity maths, apart
    from `SeaWaves.cs`, so the sea builds without Unity (`../../tools/CLAUDE.md`,
    "Without Unity").
- `SmallWaves`: every wave shorter than 3.5 m, three tiling squares summed by
  an FFT on the graphics card each frame (`SmallWaves.compute`), for looks
  only. Check: `tools/measure/sea/small.cs`.
- `SeaFoam`: foam that stays where crests have broken; a square round the view
  that lays foam where the surface folds and lets it fade to lace
  (`SeaFoam.compute`). `tools/measure/sea/foam.cs` prints how much of the sea is white.
  Over ground too high or too far inland for the sea nothing is worked out (`DryHere`, brief 614).
  - **The foam in a picture (B407):** the views hold the clock, so the sea stands still while a view settles. The
    view-taker clears the foam (`SeaFoam.Build`) and the foam steps 90 times at 1/30 s, then holds until the shot
    (`Free` gives it back to the frame's own step). Before, it stepped by the frame's real time from whatever the
    loading had left, and a view's foam differed between takes. `node tools/check/guards.mjs foam` takes whitecaps
    three times running in one run and fails over a mean difference of 2.
  - **Rain, spray and the wind's lines in a picture (B410):** `Spray` (the rain round the view and spray off crests and
    bows) and `WindLines` are laid still like `SprayClouds` while the views hold the sea (`SprayClouds.Still`): cleared,
    stepped `StillSteps` times at `StillStep` from `StillScatter` (the clock and the eye), then held. Before, they stepped by
    the frame's real time and the storm at dawn differed between takes. `node tools/check/guards.mjs rain` takes it three
    times running and fails over 0.05% of the picture apart by more than 10 grey levels.
  - **A view's own sea (B411):** a view given `wind=` gets the whole sea from it (`SeaWeather.OfWind`): that strength on
    `SeaWeather.Default`, the sea a scene starts with, for the wind's way, its gusts and the swell. Before, it kept what
    the view before left. `node tools/check/guards.mjs viewsea` takes whitecaps first, then after a storm whose sky drives
    the sea, and fails over a mean difference of 2 between the two.
  - **Foam in a gale (B124), whitecaps by the wind (B218, halved by B221):** a crest breaks where the surface's Jacobian is
    under `breaksUnder` (by wind level 0 to 6: 0.15, 0.5, 0.6, 0.55, 0.555, 0.65, 0.625), set so the share of the
    sea in whitecaps rises steeply with the wind (held weather at sea, `tools/measure/sea/foam.cs` "thin or more" after 45 s:
    0, 1.4, 3.2, 9.4, 11.9 and 12.7% at levels 1 to 6, halfway between before B218 and B218's, the user's "split the
    difference"; `node tools/measure/sea/whitecaps.mjs [--pictures <folder>]`), so a rough sea shows from the beach under a clear sky. From
    `streaksFrom` (4) to `streaksFull` (6.5) old foam is drawn into streaks
    along the wind: `FoamStreaks.hlsl` (shared by the compute and
    `Sea.shader`) lays fixed lines in the water, about 1.6 m wide and tens of
    metres long, along the two ways near the wind's (`_SeaStreakA/B`); foam
    on a line lasts `streakLasts` (8) times as long and off one fades
    `offStreakFades` (3) times as fast, and all foam drifts down the wind at
    `drift` (3%) of the wind's speed. Foam on a line is drawn as a streak
    within about 100 m of the eye, as thin as the foam there and broken by the
    bubbles, none within 4 m of the eye (B136: before, any thin foam on a line
    was drawn 0.9 white across the line's whole width, broad soft smears near
    the eye and flat pale bands further off).
  - **Far foam (B136):** from 20 m off to 80 m the kept foam, the foam
    beyond the square turn from the near look (bubbles cut
    by a hard edge) into soft coverage: as much as the foam there, broken by
    the lumps, at most 0.9 (`farOff`, `broken` in `Sea.shader`), so a far
    breaking crest is a soft broken patch, not a flat floe with a hard rim. The far sea's white (Monahan's
    cover) is held to `FarWhiteMost` (0.35) in `Sea.shader`. Check: the share
    of the foam square that is white at wind 4, 5 and 6 (`tools/measure/sea/foam.cs`
    after a minute in that wind): about 10%, 13% and 20% "thin or more"
    (before B124: 27%, 63% and 90%).
  - **Foam on the waves drawn (B193):** the foam square folds only the waves the sea's mesh draws at each texel
    (the waves shorter than twice the mesh's spacing there fade, as in `SeaDisplace`; the small waves' squeeze
    goes from about 65 m to 90 m off the mesh's middle), and the crests' spray leaves from the drawn surface
    (`Sea.UndrawnHeight`, the waves the mesh leaves out there, taken off the sampled height). Before, the
    square folded every wave down to 1 m everywhere, so foam lay 100 to 256 m off on waves not drawn there.
    Measured at wind 4 (foam square's mean thin share): 0 to 50 m 10% before and after, 50 to 100 m 11% to 2%,
    100 to 256 m 10 to 16% to none.
  - **The foam's kernel, cheaper (F54):** it sums the waves as `SeaDisplace` does (F43) but works each wave's share in
    the islands' lee once a texel (`shares[14]`, before the loop) and skips the waves the mesh does not draw there; the
    foam it lays is the same. 1024 x 1024 on the M2 Pro in the Editor's Play mode, a step: 1.45 ms before F43, 2.41 ms
    with F43, 1.28 ms now. The storms' swell lee is 0.17 ms of it, the islands' lee and bends 0.2 ms.
  - **Fresh foam, far whitecaps bright then lace (F54, Andrew's "bright, then fade to lace"):** the foam's square is
    `RGHalf` (8 MB for the two, from 4 MB): r the kept foam as before, g how fresh it is, laid by the same folds
    (capped at 1) and falling to a third in `freshFor` (1.2 s). In the far look (`farOff`, 20 to 80 m and beyond) the
    sea's shader draws the fresh share bright (`breakingNow`, as the old smooth cover) and the kept foam only as lace
    (`laceLeft`: the kept foam capped at 0.3 against `Bubbles` at its nearest size, so strings and holes 2 to 11 m
    across). So a whitecap seen from a high eye flashes white while it breaks and is thin lace a second or two later,
    not a flat disc for seconds. The near look (under 20 m) is unchanged. Same GPU time: 1.31 ms a step on the M2 Pro
    before and after (the F54 tip read 1.28 ms in an earlier run).
  - **The far round blobs from a high eye (F43, F54; drawn as above since):** in the survey's views (wind about 1.8, a 2 m
    swell, the eye 88 m up) they are this kept foam: level 2's whitecaps, laid only within about 60 m of the eye (where
    the mesh under a high eye still draws waves of 4 to 16 m that fold; further out it draws none short enough), each
    patch 20 to 80 m2 held at 0.7 to 1.5 for some seconds and drawn with the far look (smooth cover, `farOff`), so a
    flat white disc. Laying by the deck's spacing everywhere made some 90 of them; the near look from a high eye made hard
    white floes; the lumps sized by the footprint only mottled them.
  - **No grid in the far foam (F34):** from 20 m off to 80 m the foam is broken by `Lumps` (value noise, `GustNoise`, in two
    turned sizes laid 3.3 times bigger a step with distance, as the bubbles are) and a little of the 9 m ripple tile (0.4).
    Before, the ripple tile alone at 2.4 (with the 3.7 m tile and the 23 m pull) broke it, and its 9 m repeat showed as rows of
    even puffs (the user: "very patterned, grid like"). The lumps' mask from the sums over 300 m: the strongest repeat 22,251
    times the mean power before (4.48 m along a world axis, the tile's second harmonic), 882 after (plain noise 555).
    `node tools/measure/sea/foam-grid.mjs <folder>` takes the pictures (`unity/Builds/pictures/F34/`). The bars across the wind
    seen from above are the spindrift and wind lines, not foam.
  - The scene keeps a serialized copy of these numbers; a new default needs
    the scene rebuilt, or (as B124 did with `foldAt`) a new field name.
  - The sea's looks (`-sea-blue`, `-foam-torn`, `-sea-glow`, `-under-clear`) are the game's own with the sky's ("The looks are the game's own" in `sky-and-light.md`, D65).
  - **A pattern in any shader is asked with the thing's own place, never the world's** (it breaks from 40 km out): the sea's by `SeaNear` (`Sea/Shaders/NearCorner.hlsl`); `../../docs/research/far-from-the-middle/README.md`.
  - **The foam torn from the waves (`-foam-torn [s]`, on since D65; `FoamTorn.cs`, plain, `core/Tests.Sea/FoamTornTests.cs`):**
    `SeaFoam` lays its square by the kernel `StepTorn` instead of `Step`, in `ARGBHalf` (16 MB for the two, from 8): r the foam lying
    there (a third left after 3 s), g how fresh it is (1.5 s), b the bubbles stirred under it (2.6 s, spreading round), a what breaks
    this moment (0.22 s). Every fade and spread goes by the step's time, so the foam is the same at any frame rate. A crest breaks by
    a sum of all the waves in which short ones count 2.6 and long ones 0.35 and short ones only as far as they run with the wind, so
    caps are many and lie across it, as thick 250 m off as near; within 110 m a crest that breaks by the hull's own measure
    (`Breakers`) lays foam too, so water that comes aboard has its white (D2). `Shaders/FoamTorn.hlsl` draws it in one block of
    `Sea.shader`, after the plain foam: a torn white top spilling over its front, patches of fine bubbles, strands along the wind, a turquoise stain, all cut from
    noise of many sizes (`FoamFroth.hlsl`, #478) and in a storm combed threads on `FoamStreaks`' lines. A gale's patterns lie still in the water along `_SeaStreakA/B`'s two ways and turn to soft cover
    as a pixel outgrows them. Past 60 m (25 m from a deck) and past the square, small caps from the world's cells, each living 6 s, more
    with the wind. Laid (thin or more) at winds 2 to 6: 1.2, 3.3, 9.8, 19.8, 17.2%; plain, on the same bench: 1.2, 2.7, 9.6, 18.4, 16.6%.
    Rounds: `docs/research/looks/look-foam-torn/`.
  - A spot looked at for spray (`SprayFlecks.Crests`) is dropped first by the most the waves the mesh leaves out could add
    (`Sea.UndrawnMost`, #1674), and they are summed only where it might still pass: at a tenth or so of the spots, every speck the same (`core/Tests.Sea/SprayThrownTests.cs`).
  - **The torn foam grows with the wind (#1518, `FoamTorn.hlsl` `TornBlows`, by the wind's strength at the place, so a storm's wall is white
    before it is reached):** from strength 2.3 to 3.2 (25 knots) small caps come nearer and up to eleven times as many (`TornCapsMore`); from
    3.2 (`TornGale`) thin threads meander down the wind, whole by 5.6, with a torn sheet between them that lies thicker on the crests than
    in the troughs (`TornInAGale`), and the crests' tops go white. Read off the pictures from a deck: white 2.5 to about 11% of the water at
    40 knots, 5.5 to about 67% at 72; under strength 2.3 nothing changes, to the byte. The threads are widened to a pixel and dimmed by as much, and a
    pattern's tile fades out before its repeat can be counted (`TornUntiled`). Its cost: nothing under 2.3; in a gale two to four more
    reads of the detail texture a pixel and six value noises, and the torn foam's other reads are paid by every pixel, not only by foam.
  - **The moon's path (#1518, `SeaBlue.hlsl`, with `-sea-blue`):** the moon's glitter was a hundredth of the sun's and never reached the least
    the look draws. By night alone it is raised (`BlueMoonGain`), kept as fine as the waves make it, and held about the moon's bearing
    (`BlueMoonPath`): wide under a low moon, narrow under a high one. No texture reads. The sun's glitter is not touched.
  - **Spray by night (#1518, no switch):** `Spray.shader` `ByNight`: spray, mist, spray clouds and rain take the haze behind them a quarter
    brighter, and the moon, in place of the ground's light, which stood the crests' specks near the eye up as pale round discs that
    seemed to hang over the shore. `core/Tests.Sea/SprayByNightTests.cs`.
- `Wake`: ripples and foam round the view from hulls, oar blades, the sailor
  and `Wake.Splash`, and a white track behind a fast hull; for looks only
  (`Wake.shader`: the ripples' step, and bodies and splashes drawn from above).
  Two kinds of foam (B140): the lasting kind (`foamLife`, 7 s) is a hull's
  trail, as wide as the hull where it sits in the water, faint (`trailWhite`,
  0.4) from `trailFrom` (0.3 m/s) and white at a motor's speed, and what oar
  blades and a swimmer churn; the burst kind (`burstLife`, 1.2 s, its own
  texture `_WakeBurst`) is a hull heaving or slamming, a splash and steep
  ripples. A slam's splash is 0.4 m plus a third of the hull's beam across.
  (B140: before, all of it lasted 7 s, and a raft slamming in a gale left a
  lacy white patch about 9 m across round it; now a trail about 5 m wide
  behind it.)
  **Its foam is torn as it is laid (#473):** `WakeLaid.hlsl` (under a hull only) gives strands along her way, patches and soft sides, `WakeChurn` (plain, in the core) how white: none still, more
  with speed and in a chop. The square lets it fade evenly and `WakeFoam.hlsl` reads what is left as an age: milk and bubbles, torn patches, last strands, then only a smoother lane. It has its own small
  bubbles (cells of 3 to 25 cm); it no longer asks for the lace's holes (`foams`), whose cells of metres were a net over the wake. `WakeWhiteLasts` and `WakeSlickLasts` say how long each stays.
  `node tools/sea-bench/wake-views.mjs <folder>` draws it, `wake-film.mjs` moves it.
  **The surf past the beach's own lace (#475)** is `SurfFoam.hlsl`: how thick it lies read as an age, torn patches and strands along the shore, carried up and back with the run. It asks for no holes of the lace either;
  `foams` is left for the whales, the whirlpools and the sea without `-foam-torn`. `node tools/sea-bench/foam-views.mjs <folder>` draws the surf, the great wave and the whitecaps from high up, and films them with `--film`.
  Its ripples all run at 1 m/s; the sums for a real wake (a V as wide at every speed, waves across the track) are in
  `WakeWaves` (#1605), for the shader to take in #1606.
- `WindLines`: pale lines in the air round the view that ride the wind, more
  and faster the harder it blows (`WindLine.shader`). Not drawn inside the ship's hull, as the sea is not (B413, `SeaKeptOut.hlsl`, shared with `Sea.shader`): one crossing her lower deck read as a thin line of sea on its floor.
- **Laying the torn foam was dearer than drawing it (#1647).** `StepTorn` asked all 64 waves at each of a million texels every frame, wherever foam lay: 5,636 sums a texel on a fair sea, 5,900 million a
  frame, more than the whole sea's dots on half a picture of 1920x1080 (4,700 million); the older foam's `Step` takes 2,548. Now 784, 820 million: what a wave weighs is worked out once a frame
  (`FoamTorn.Waves`); waves from 16 m (`LongFrom`) and every swell, with the wind's lee, are summed on a square of 2 m by `TornLongWaves` and read between; what boards a hull is asked within 110 m alone.
  The square needs as much on a coast as at sea and by night as by day, and nothing of it shows in a count of the sea's dots.
  A step waits till 1/75 s has gone by since the last (`FoamTorn.StepDue`, the time handed on whole; sooner when the eye has moved 4 m): at 60 frames a second each frame lays it, at 240 one in four.
- **The torn foam is drawn where foam can be seen (#1647, `TornLies`, `TornWhitens`):** four dots in five of a fair sea held a trace of old bubbles too thin for one step of 255. The far caps
  (`FoamCaps.hlsl`) ask a cell first for its own number against the most it could need, and for the clumps' noises only if it may hold a cap, then whether the cap can
  reach the dot, is gone by its age, or is dimmer than one found already; the specks only from where they are drawn.
- **A whitecap is froth, not a net (#478, `FoamFroth.hlsl`):** near the eye the wash's bubble net (`FoamNet.hlsl`, now the wader's alone) and from 100 m up the patterns combed along the wind cut every whitecap, into cells or into rows of teeth. The far caps
  (`FoamCaps.hlsl`), not the square's half-metre texels, were the blocks: with the square off they stay, with the caps off they go. `FrothMoved` carries the square a little down the wind in tongues, so no texel's side shows. `FrothValue` is a value noise at two thirds of `GustNoise`'s sums.
- **The great wave is blue until it breaks (#478, `SeaRingFoam.hlsl`):** its lip hangs in tongues from the crest, more as it steepens, and the white comes down the face only as its group passes its aim (`RingBrokenFrom`, `RingBrokenWhole`, metres before and past it).
- **What the torn foam replaces is not worked out (#1647).** With `_FoamTorn` whole, the older foam and the slow detail under it (`oldFoam`, `detailed` in `Sea.shader`'s Frag) are skipped, and the lace's holes are asked for only where surf, a wash,
  a whale or a whirlpool wants them (`foams`): a dot of fair sea reads 35 textures for 57. A texture read inside such a branch is given its slopes (`_GRAD`), taken outside it. Counted with `tools/sea-bench/bench.mjs draw ... --count`.
  Timed in a build at low detail, 2560x1440, a look left out at a time (RTX 4080 SUPER, 2026-12-24): of 4.4 to 5.3 ms of the card's the torn foam takes 0.8 to 1.4, on a sea with hardly any foam too, and is the first place to look; the beach 0.1 to 0.5, clear water
  0 to 0.3, and the truer blue saves up to 1.5 (its mirror is the cheaper one). How often a texture may be read at a slant (16, 4, 2 or 1 times) makes no difference.
- **The farthest whitecaps (#1518, with `-foam-torn`):** where a pixel is some 60 m deep and more (from a hill), as many as the wind makes (`FarWhiteCover`), not times `TornWind.more` as nearer: with it the far sea was a band of white bars.
- **Foam by a low sun (#1518, with `-foam-torn`):** `FoamByLowSun.hlsl`, read by `Sea.shader`'s foam and `Spray.shader`'s torn rags: under a sun 30 degrees up and wholly
  under 9, the sun's share is drawn toward a pale gold and laid by how the water faces the sun, the sky's share is a clear blue. Lit as the ground is, foam was orange on dark: rust. No texture reads.
- **Spray torn (#1518, with `-foam-torn`):** `SprayTorn` (plain, in the core): a crest or a bow throws small drops, each a short streak, and a thin
  puff torn to rags as it ages (`Spray.shader` `_TORN`), gone in about half a second; the far crests' mist is the same rags. The mist's soft streaks,
  1 to 2 m wide from 12 m off, were the pale discs seen by day: a streak seen along its flight is a disc. Off, all is as before.
- `Spray`: spray off crests and bows, rain and its sheets round the view
  (`Spray.shader`). From wind level 4 spindrift is torn off the crests: fine
  streaks 0.1 to 0.3 m wide drawn along their flight (`Spindrift`, its own
  particle system), blown low down the wind for half a second to a second and
  a half, none within `spindriftClear` (4 m) of the eye and all of them from
  `spindriftFull` (12 m) further on; the crests' own spray shrinks to 0.4 of
  its size as the spindrift comes in, and no spray is drawn within
  `sprayClear` (0.5 m) of the eye (`_NearFade`). Crest spray from `mistFrom` (12 m) off the eye, all of it from
  `mistAll` (25 m), is a thin torn mist instead (B204, `Crest mist`, its own particle system, `Spray.shader`'s
  `_MIST`): faint wisps 0.7 to 1.8 m wide (alpha 0.07 to 0.14) stretched along their flight down the wind, growing
  as they go, soft across and fainter still past 40 m, so far crests show a faint smoke along them, never a ball
  (before, round grey specks 0.8 to 2.6 m across out to 90 m: at wind 4, 307 round specks within 90 m of a still
  eye in 3 s, now 41, all near). The rain is driven flatter
  down the wind the harder it blows. Rain and its sheets are drawn as streaks
  laid in the view's own plane along the rain's fall (`Spray.shader`'s
  `_FALLING`, the fall in `_Fall`): every streak on the screen is parallel,
  slanted as the wind slants the rain, as long as a drop falls in
  `rainStreak` (0.05 s; a sheet `sheetStreak`, 0.45 s, as long as before), whatever way the view
  looks or turns; none within `rainClear` (1 m) of the eye, no sheet within
  `sheetClear` (6 m). (B125: before, each streak lay along its drop's flight
  in the world, and in a gale, the rain nearly flat, they all ran to the
  point on the horizon the wind blew from or to, like a jump to light speed.)
  Film it with `node tools/views/film-weather.mjs` (`../../tools/CLAUDE.md`).
  A burst of spray when a sea comes over a deck (`Spray.Awash`). From
  wind level `tearsFrom` (3.6) to one level more (`tearsAll`) the spray
  thrown up by crests, bows, slams and seas over a deck tears into fine
  streaks drawn along their flight (`Torn spray`, its own particle system,
  0.06 to 0.22 m wide, none within `sprayClear` of the eye) instead of
  round specks: in a gale no soft round blobs are left (B140: before, 1300 to
  2000 round specks 0.3 to 1.5 m across within 90 m of the eye). (B136:
  before, the torn spray was soft round specks 1.6 to 4.6 m across, which
  filled a gale with soft white blobs and sheets.)
- Under water: `Underwater` runs `Underwater.shader` and `Underwater.hlsl`
  (the water's colour by the way you look and how deep, and the sun's shafts),
  with bubbles and specks. It follows the camera drawn (T09, `Underwater.UnderFor`): the player's own depth
  while the camera is within 2.5 m of them, else the camera's own depth under the sea (a filming camera on the
  hill is never drawn under water while the player swims).
- **The wash's thin edge and a wave over the eye:** the sea fades to what is behind it where its sheet is thinner than some centimetres, over a bed under 1.2 m deep. How thick it is comes
  from the screen's depth and how steeply one looks down (`SheetDeep`, `SeaNear.hlsl`), which is nothing for a look level or up: there the water's height over the bed's map says it, less a
  hand's breadth the map may stray. Without that a great wave at the beach was glass over the horizon (`core/Tests.Sea/WaveOverTheEyeTests.cs`).
- **Under water, clear (experiment #1493, off by default; `-under-clear`, `UnderwaterClear.cs`):** set by `Underwater.cs`, which writes every `_Under*` number.
  - **One sum for the water** (`Shaders/UnderClear.hlsl`): what is left of a thing after its way through the water (`way.lost`, red first) and the light the
    water sends back along that way (`UnderAlong`), used by the ball round the eye, the land, the cliffs, the reef and the sea's underside, so all fade into
    one colour. Blue over deep water, turquoise where the bed is near (`_UnderBed`: its depth at the eye and its fall round it, `UnderwaterClear.Bed`).
    The numbers are said twice, there and in `UnderwaterClear.Level` (the haze for what fades by the air's own sums, the boats); `tools/sea-bench/under.test.mjs` holds them equal.
  - **The glow and the shafts** (`UnderGlowToward`, `UnderBeams`): toward the sun as the water bends it; a shaft is the small waves' squeeze read round the sun's way, so it moves in their time.
  - **The surface from below** (`UnderSurface.hlsl`): the drawn waves' normal with the three small squares' slopes; inside the window the sky's probe along the
    bent ray and the sun broken in it, outside it the deep and, over a bed under 14 m, the lit bottom; the foam's square and the wake over it.
  - **The bottom:** the beach's sand (`BeachSand.hlsl`) is drawn under water whether `-beach` is on or not, with the net `UnderGathered` on it. Grass, fans and
    weed lean with the three waves that move the bottom's water most (`UnderSurge`, `_UnderSurge`).
  - **The line:** it stands on a lens 0.2 m before the eye (`UnderwaterClear.Lens`), where the drawn sea is (the height less `UndrawnHeight`), so crossing takes as long as the lens is tall. `_SeaUnder`
    is 0 over, 1 under, 2 while the line cuts the view: then the sea, the land, the cliffs and the reef ask for each pixel which side it is seen through (`UnderHere`). The sheet
    (`UnderLine.hlsl`, `Waterline.shader`) draws the line, makes what is under it up to 13% larger from the screen's picture, and the drops after.
    The sea as drawn stands a few centimetres off the line's own height near the eye, more in a great wave, so rays just over the line may meet no water: `Waterline.shader`'s first pass
    (`UnderSkin`) draws the bed there as seen through water, only where the sea's stencil bit (1; the hull's lid has 8) says the sea has drawn nothing. It was a flat grey laid over the sea too.
    **The line lies on the water that is drawn, and the sea's triangles say which side of it one sees.** On the sand the drawn wash has tongues the plain sheet (`Surf.Sheet`, what everything floats on) has not, and a great
    wave's run up the beach stands on them: `WashTongues.More` gives the line that difference (9 to 15 cm, without it). Which face of the sea is seen is `SV_IsFrontFace`, never the drawn normal, which leaves out the surf's
    slope and has a great wave's only along the way straight out from where it lands: by it the sea a hand before the eye was taken for its underside, a flat slab of sand and green for four pictures in sixty as the eye went under.
    What fades by the air alone (boats, people) takes the air's fade while the view is cut and the water's (`IEyeInWater.Fades`) once it is all under.
  - **Its cost**, texture reads and sums a pixel, counted from the compiled shaders with the switch's branches settled: above water none, the same count to the sum (the sea 121 and 8,493,
    the land 25 and 6,356, the reef 4 and 137). Under, before and after: the water with nothing in it 0 and 313, now 3 and 127; the sea from below 2 and 381, now 22 and 627; the reef 6 and 425, now 4 and 335; the land 27 and 6,076,
    now 24 and 11,526 (every branch of the beach's sand counted). While the line cuts the view: the sheet 15 and 693 (1 and 416), and the sea both its sides.
  - Pictures, before and after, and the film: `docs/research/looks/look-under-the-surface/`; drawn by `tools/sea-bench/under-views.mjs` and `under-film.mjs`.
- **Green light through steep waves (B144, narrowed by B156):** `Sea.shader` lets the sky's light from
  beyond a wave through its thin top toward the eye, a greyish bottle green: only just under a crest
  (`ThroughCrestFrom` 0.25 to `ThroughCrestFull` 0.75 of half the sea's height there), only on a steep
  face (`ThroughSteepFrom` 0.08 to `ThroughSteepFull` 0.25 of the drawn surface's slope) turned toward
  the eye, and only looking across the water, not down into it (`ThroughGlancingFrom` 0.35 to
  `ThroughGlancingFull` 0.12 of the eye's ray's rise), so the near water round a boat and the broad
  slopes and troughs show none. The light is the sky's ambient light looking past the wave (`SampleSH`
  a little over the eye's ray, `ThroughBeyondUp`), so it follows the sky behind (brighter by day, warm
  at dusk, nothing at night), plus a near flash's (`ThroughFlash`); the green from the water's own
  absorption plus `ThroughGreenAbsorbs`, then `ThroughGrey` (0.4) of it taken to grey, times
  `ThroughGain` (1.4). Only in a storm's sea (`ThroughSeaFrom` 1.5 m to full 2 m more). `_ThroughBright`
  (1) on the material; `ThroughFarKept` keeps 0.3 of it far off.
  Pictures: `tools/views/film-weather.mjs` from a still place in a held gale (`--flash km@bearing` holds a
  near flash, B144); https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B144/, https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/B156/.
- `HullMask.shader` keeps the sea out of open hulls (a stencil), marked from the lid's upper face only (B198), so an eye below the gunwale still sees the sea beyond the far side.
- `Sea.shader` and `SeaWaves.hlsl` do the same maths as `SeaWaves.cs`.
  `Sea.shader` also shows the village's fires on the water (`_FireAt`, set by
  `Village`) and the first trip's gust as a dark ruffled band (`Squall`, from
  `_SeaSquall`; `../Assets/Boat/Scripts/Land/CLAUDE.md`).
- **The gusts' patches far off are not a lattice (F33, the user, flying: "I see some patterns on the water").** The
  gusts on the water (`Gust`, the five waves of `WindGusts`, 52 to 310 m long) are drawn as they are within
  `GustsSeenWithin` (500 m of the eye), where a sailor reads a gust's patch before it is felt, and from there to
  `GustsGoneBy` (1,200 m) they hand over to the same five waves read at a place pushed about by a smooth noise
  (`GustsFar`: up to `GustsFarWarp` / 2, 120 m, over `GustsFarAcross`, 260 m). Before, from high up the five waves
  laid one regular lattice of dark and light lozenges over kilometres of sea (the repeat seen from 1,000 and 3,000 m);
  now the far sea has the same grain swirled, with no period. What the sails feel is unchanged (`WindGusts.At`).
  Fading the far gusts out instead left the sea from 250 m and 500 m untextured (the horizon's `flat` rule: 22 views
  failing became 29). The far sea's want of waves from height is another cause (F23: the mesh too coarse to carry
  them), not this one.
  Pictures: `tools/views/far/f33-height-views.txt`, `python tools/views/far/repeat.py <picture>` (the strongest repeat).

## How the sea is drawn

`Sea.shader` draws a grid that follows the view, moved by `SeaWaves.hlsl`'s waves. Its surface, near to far:

- **The water's own colour:** the light that goes down into it and is scattered back up, for each of red, green and
  blue what is scattered back over what is absorbed and scattered. Water absorbs red first, then green, then blue,
  and scatters blue the most, so deep clear water sends back blue; murk (what a rough sea stirs up, `_SeaMurk`)
  scatters every colour and absorbs blue too, so the water turns greener, greyer and brighter. It is lit by the sky
  and by the sun as it stands over the sea, not by each ripple: the light is gathered under a wide patch of surface.
  Under a cloud's shadow less light goes down into it at all.
- **What is behind the water,** seen through it and bent by the ripples (never onto something in front of the water):
  the light crosses the water down from the sun to the thing and back up along the eye's ray, so sand shows pale
  turquoise under a metre or two, green-blue under five and not at all under twenty, and a low sun or a glancing look
  reaches less deep.
- **The sky in the water and the sun's glitter,** both by how rough the water is: GGX, its roughness the slopes the
  pixel cannot see (the small waves too far or too glancing to see one by one), so the far sea is never a mirror. A
  rough sea reflects less at a glancing angle than a mirror would (Bruneton's mean Fresnel: the facets you see face
  you), and what it reflects comes from higher in the sky. The sun is far brighter against the sky than the scene's
  light is, so its glitter is scaled up to match; on a rough sea it is a field of glints each too small to see and
  brighter than the picture can hold, which together read as silver, not as water tinted by a dim sun. None where a
  cloud has the sun. A fire's light lies on the water the same way, fainter the further the water is from the fire.
- **Things in the water** (an island, its palms, a boat) are found on the screen, where the water is smooth enough and
  looked at glancingly enough, by a calmer surface than the ripples' (each pixel's own tilt would scatter them to
  noise).
- **From below** (a dive) the sky shows through a round window overhead, as light cannot leave the water flatter than
  about 48 degrees from straight up, nor come in; outside it the surface is a dim mirror of the water under it.
  `Underwater.hlsl`'s shafts: every line of sight parallel to the sun's way under water (bent toward straight down)
  looks up one shaft, so they fan out from where the sun stands and drift as the waves over them do.
- **A layer of the small waves seen from any distance** is laid bigger the further off (each size 5.3 times the last,
  one fading into the next), so a tile is never small enough on the screen for its repeats to show as a grid; only
  the nearest size drifts. The foam's bubbles do the same (3.3 times a size).
- **Too far off to see a crest break** (the mesh there is too coarse to fold), the sea is as white as a sea in that
  wind is (Monahan's whitecap cover, more of it seen at a glancing look), so the water under a storm some kilometres
  off is a pale streaked band under its dark cloud.

- **What is worked out where (624):** a value that needs a corner every few metres and no closer goes in `SeaCorners.hlsl`, with the spacing up to which a corner is trusted and the spacing from which a dot has its own; between the two they
  are mixed, so no edge shows and nothing swims with the mesh. Before a new sum in the fragment, ask whether it is seen at this hour, this far off, in this water; a dot of open sea at noon costs some 1,900 sums and 23 reads (`tools/sea-bench/bench.mjs --count --lines`).

What the packed inputs hold (each `Rect` is a square round the view: its corner x and z, 1 over its side, and 1 when
there is one; `_CloudRegionRect` and `_SeaBedRect` the same):

- `Sea.shader`: `_SeaWind` the way the wind blows toward (x, z), its strength (0 calm to 4 a gale) and its speed (m/s);
  `_SeaDriftA` to `C` how far each layer of ripples has drifted (in tiles); `_SeaSmallSize` each small-waves square's
  side (m), w 1 when they are there; `_SeaSmallShiftA`, `B` where the sea's mesh is in each square's repeat (tiles);
  `_SeaSmallOctaves` the octaves of wavelength each holds, w all of them; `_SeaFoamFold` foam from a Jacobian under x,
  full by x - y; `_SeaSpeedBy7`, `_SeaFoldBy7` the wind's speed and the Jacobian crests break under at each strength;
  `_SeaFoamRect`'s corner is from the sea mesh's place; `_SeaMurk` how fast light dies against clear water's 1;
  `_SeaGust` each gust wave's k x, k z, phase and share, `_SeaGusts` how gusty, 0 to 1; `_FireAt` each fire's place
  and brightness (w 0: none); `_WakeTexel` a texel in uv and in metres; `_SeaUnder` 1 when the view is under the water.
  The small waves' textures: rg the slope (x, z), b the height, a the squeeze (above 0 at crests); the old ripple
  texture (`_SeaDetail`) rg a slope and b a height, 0 to 1; the foam's pattern (`Sea.Lace`) r big bubbles and g small,
  0 on their walls and 1 in their middles.
- `SeaWaves.hlsl`: `_SeaFine` the fine step, the fine half-width and the growth of the mesh's steps; `_SeaHs` the
  significant height (m); `_SeaRoughHere` the storm over the view and `_SeaRoughBy9` how many times as high for a storm
  1 less than the view's to 1 more, by quarters; `_SeaOrigin` the sea mesh's place, which the waves are measured from.
- `SeaFoam.compute`: `_Window` the square's corner from the mesh's place, a texel (m), texels a side; `_Moved` texels
  moved since `_Prev`; `_Foaming` as `_SeaFoamFold`, z how much a full fold lays a step, w what is left of old foam;
  `_SmallAt` 1 over the small square's side, the mesh's place in its repeat, how steep the small waves are. `StepTorn`: `_TornLaid` the
  Jacobian a crest breaks under, then what a step leaves of the foam, of what breaks now, of the bubbles; `_TornWaves` a wave each (`FoamTorn.Waves`, worked out once a frame and no longer at every texel): how it
  squeezes the water, then how much it counts, long waves less than short; `_TornNear` how much sooner it breaks near the eye, whole and gone at (m); `_TornSpread`
  the wind's way, the spread along it, the bubbles' spread round. `_FoamTorn` (`Sea.shader`) the strength, the far caps' share.
- `SmallWaves.compute`: `_KLow`, `_KHigh` each square's wavenumbers (rad/m); `_Wind` the way (unit), z the least
  wavenumber of all, w the norm; `_SmallTime` the clock within its loop (s); `_Omega0` 2 pi over the loop.
- `Underwater.hlsl`: `_UnderColor` the water's colour level with the eye, w the eye's depth (m); `_UnderSun` the way
  to the sun, w how much of it reaches down here.
- `Wake.shader`: `_WakeStep` how far the square moved (uv), (speed dt / texel)^2, the damping a step; `_WakeStep2` a
  texel (uv), a body's push (m), the foam kept a step, 1 on a frame's first step; `_WakeChurn` how white a hull leaves
  the water by its speed; `_WakeBody` how much of the water a body counts for (a hull 1, a blade less); `_WakeSplash`
  the push at the middle (m). The wake's texture: r the height (m), b foam.

## The sea reaches the horizon, bent by the world's shape (F05, D20)

The sea's mesh is flat and follows the eye; its drawing is bent: `Sea.shader`'s vertex asks `Air.hlsl`'s `WorldBent`
(and `WorldBentNormal` for the surface's tilt), which drops a point by the world's shape at its flat distance from the
eye (`WorldDrop`, the one copy of the sum, from `_WorldShape`; `IWorldShape.Drop` in C#). Nothing in the sea's own code
knows the shape is a ball: a world of another shape is a new `IWorldShape` and its `ForShaders`, not a new sea. The
boats, the waves' sums, the foam and the physics stay flat. The same drop bends the islands' ground, their trees,
grass, reef, footprints and palms (their forward and depth passes; not their shadows), so the land meets the bent sea;
since F27 the huts, the boats and the players bend by it too (`KitBent.hlsl`; `sky-and-light.md`, "The air"). `SeaRings` (plain C#, in the core, `SeaRingsTests`) plans the mesh: it reaches 5%
past the horizon of an eye 2 km up (`SeaRings.ReachFor`, `FarthestEye`: 51.4 km at 600 km, 93.9 km at 2,000, 167.6 km at 6,371; until brief 687 of one 500 m up, and from 1,000 m the line had corners where the mesh ended) or,
on a flat world, 350 km (where an eye 500 m up sees its edge within a pixel of level); its rows are the old ones to
5.8 km from the deck, to the bit, and grow 20% a row past `Reach.SeaReach` (6 km), where no wave is drawn; an eye 64 m
or more over the sea (kept in steps of 64, 128 and 256 m) gets rows that thin with the distance in three dimensions
(no fine middle under a high eye), and `SeaSpacing` (the shader, `_SeaFine.w`, `_SeaFar`), `Sea.MeshSpacingAt` and the
foam's kernel take the same spacing. The mesh is made again when the eye crosses a step (by 10% of the step, `SeaRings.HeightSlack`, so an eye bobbing about a step does not make it again each crossing, T62) or the world's radius changes.
The new grid is a worker's (`SeaGridsAhead`, #1647) and each height's mesh is kept, so the climb that crosses a step waits for nothing; until it lands the old mesh and its spacing stay together.
**How often a card shades it (#1647, `core/Tests.Sea/SeaShadings.cs` counts it):** with four samples a pixel is shaded once for each triangle in it that is not hidden yet. The triangles run ring by ring from the
middle out (`SeaRings.NearFirst`), so a near crest hides the water behind it first whichever way one looks; in rows from south to north a look to the south or west shaded a gale's sea up to 1.8 times a pixel
at 1080 lines where one to the north did 1.4 (now 1.35 to 1.4 every way), the picture the same to the bit. **Coarser rows far off were counted and not made:** no row under three pixels tall would take the
deck only from 1.41 to 1.35 (1.35 to 1.31 in a gale), a mast from 1.64 to 1.61 and nothing at 250 m, for a triangle three pixels tall still shares every other pixel with its neighbours; and the waves those rows
could no longer carry stand 1 to 3 pixels high between 50 and 250 m, so a deck's sea would go flat there.
The camera sees to `Reach.CameraFar` (525 km, the flat sea's corner) where it saw to 8 km; the far shapes are still drawn
nearer and smaller past `Reach.DrawnAt`. Lint (`tools/work/rules/far.mjs`): the drop is written once in the shaders (three
copies before: `EarthBent`, the far island's clip and the sky's deck), no other shader asks `WorldBend()`, and in C# the
drop is written only in the world's shapes. The sea's drawn edge against the horizon: `tools/views/far/sea-edge-views.txt` (the sea
alone on magenta, `layer=sea`, at four radii and five heights) and `python tools/views/sea_edge.py <take>`.

## The line where the sea meets the sky (687)

The mesh stands within an eighth of a dot of the bent world's line, but a line so nearly level cut off at whole dots (or at quarters, with four samples) is drawn in steps hundreds of dots long. So `SeaLine.hlsl` does not cut it: over
its last dot and a half the sea goes over into what the screen shows a dot and a half over the line (`SeaMeetsTheSky`, read through `SeaNear.hlsl`'s `OnScreenAt`), and the farthest water is drawn a fifth of a dot high (`SeaLineLifted`) so
that none is missed. **Waves lower than the eye** stand less than a dot over the line and go with it; where the sea is tall beside the eye (`LineTallFrom`, its significant height over the eye's) nearness to the line is told by how far off the
water lies, so a crest close by stays whole. Do not soften a crest by how edge-on it is: it was tried and frayed a gale's waves. Which way is up on the screen comes from the ray's own change from dot to dot: comparing heights on the screen
(`ScreenFlipped`) cannot tell at the middle of the picture, which is where the line is.
**The hair of haze** (`SeaLineHair`, once a corner): a clear evening 0.06 and a clear night 0 (a sharp line), a fair noon 0.43, damp air and thick weather 0.85, over 0.6 to 3 thousandths of a radian. It follows the air's reach (`Air.ReachIn`)
and its thickness, and the sun's height by day. Only water within `SeaLineAsks` of the line is asked. `SeaLineTests` holds the numbers and the mesh's outline; how even a drawn line is: `python3 tools/sea-bench/line-steps.py <folder> [another]`
over `node tools/sea-bench/line.mjs <folder> --views sea-line-views.txt`. Why and what else was tried: `docs/research/looks/the-seas-line/`.

## The far sea keeps its waves from height (F23)

From 60 m up and higher the mesh under the eye is too coarse to carry the wind sea (its rows thin with the distance in
three dimensions, and each wave shorter than two rows fades out of it), so the sea from height was one smooth field with
only the cloud shadows on it (the horizon's `flat` rule failed every raised view). Now the pixel draws what the mesh
lets go: `SeaFar.hlsl`'s `FarWaves` sums the same drawn waves (`_SeaWaveSetA`/`B`, their phases, the swells' share,
the seam's turn and `SeaRough`), not all 64 but those `FarWaves.Pick` hands it each frame (their count `_SeaFarWaves.x`): the swells and
the steepest of the wind sea, 12 in all, 6 at the lower detail (menu 0), longest first (`_SeaFarA`/`_SeaFarB`, so the
pixel stops at the first too short for it), the storm's roughening, the seam's share and the swells' share read once a
vertex (`farLook`), not a pixel: a pixel's sum of all 64 cost a 500 m view nearly half its frame rate, this 14% at
2560x1440 (48.5 to 41.8 fps, `sea-from-500`), 4% from 250 m (25.8 to 24.8, `sea-from-250`), nothing from the deck; each by as much as the pixel resolves along that wave's own way (the pixel's footprint along the wave,
`length(d.ddx, d.ddy)` of the resting place: full at three pixels a wavelength, none under one and a half) less what the
mesh carries at that place (`SeaSpacing`, the mesh's own rule), and adds its slope to the surface's: so mesh and pattern
add up to the one sea, with no line where the mesh hands over and no step when the mesh is made again at a new height
(`FarWavesTests`), and a wave too short for the pixel is never drawn, so nothing tiles or crawls; far off it thins into
the haze by itself. The slopes it draws come out of the roughness the light spreads over (`mss`, down to a quarter of
it), so the sea is not made rougher twice. The whitecaps from height are a scatter (`FarCaps`): ragged caps about 3 m
across (`FarWaves.CapRadius`, longer across the wind than along it, their edges torn by noise only near a cap) in two
turned grids of cells about 22 m (`CapCell`, `CapLayers`), as many as Monahan's cover for the wind there (`FarWhiteCover`, more seen glancing), set on the
crests; at most 0.7 of the cells hold one (`CapShareMost`), the rest of the cover laid evenly (`BeyondCaps`); where a
cap is smaller than a pixel the cells are counted, not drawn, so the speckle's mean is still the cover. It comes in as
the eye rises off the deck (`FarWaves.EyeShare`, from 4 m to 30 m; nothing changes from the deck). The
plan's numbers are `FarWaves.cs` (plain C#, in the core), set each frame as `_SeaFarWaves`, `_SeaFarPixels` and
`_SeaFarCaps`. Pictures: `tools/views/far/f23-crest-views.txt` (500 m straight down at three winds, the drawn waves
written beside each, `waves=1`) and `python3 tools/views/far/crests.py <take> <view>` (the picture's crests against the
sea's: at winds 1, 2.5 and 4 the swell within 4.1 degrees and 6%, the wind sea within 7.3 degrees and 18%); `tools/views/far/f23-film-views.txt` (rising from the deck to 500 m and down, `rise=`).

**With `-sea-blue`, from over a deck** (`SeaFromHigh.cs`, `SeaFromHigh.hlsl`, #1518): the picked waves lay as corduroy, long straight stripes to the horizon. From 9 m up
(whole from 20) `Sea.cs` turns `SEA_FROM_HIGH` on and the pixel cuts each picked wave into groups, bends its crests, takes the mesh's own share of it out of the slope, lays a
second train of three waves across the wind's (drawn from the height alone, ridden by nothing), a chop out of the detail's four reads by patches so its tile does not show, and the
gusts as long dark patches; all of it is gone by 4.5 km. Under 9 m the keyword is off: the raft's sea is the same to the byte. How striped a picture is:
`python3 tools/sea-bench/corduroy.py <picture.png>` lays its water flat and says how much of the pattern one wave and one way make.
**The air under a high eye is blue** (`HighAired`, 455): the haze's colour is the line's, a hundred kilometres of air and so pale; laid before water
straight below it made the sea a flat grey from 1 km up. From `HighAirFrom` (100 m) to `HighAirWhole` (900 m) up it is turned blue (`HighAirBlue`) the more
steeply one looks down; at the line, in fog and under a shut sky it stays as it was, and under a low sun four fifths are left. Nothing of it is compiled in at sea level.

The far sea at midnight is not black: from 250 and 500 m it reads as the near sea does (27 to 30 of 255 at the guard's
size). What the `black` rule caught there is a far island (13 to 14 km off) against it: clear air (`ClearReach` 60 km)
leaves most of the island's own colour, and its own light at midnight (its albedo under the night sky's ambient) is
near none, so it stands as a silhouette, and the `black` rule now leaves land out (the midnight views' `-nosea`
pictures, RULINGS 2026-12-07); the far band past about 7 km at night and into the sun is not judged `flat` (the same
ruling).

## The sea at the world's seam (W11)

The wind's sea (the bank) is made of whole counts of waves round the world (W02), so it is the same at x and at x
less the world's width (240 km). The far swell, the swell bent round islands and a storm's swell are not: their
lengths and ways turn as the weather does, and a wave that turns cannot stay a whole count round the world without a
jump. So the sea is left as it is over the world but in a band at the seam, `World.SeamBand` (20 km) either side of
`World.East`: there the sea is the sea at x faded into the sea at x less the width (a smoothstep across the band's
40 km), worked out twice only inside the band. `SeaWaves.Advance` works out each wave's phase at the origin and at the
origin a world's width away (`phaseOther`: less the width when the view is east of the world's middle, more when west);
`SeamShare(x)` is how much of the other sea there is at a world x (0 outside the band, exactly; a half at the seam);
`Sample`, `Displacement` and `Velocity` take one sea or the other outside the band, to the bit as before, and fade the
two inside it. The jobs' sampler (`Pack`) folds the fade into each wave's height and phase at the boat's place (the two
seas of one wave fade into one wave). The shader does the same per vertex: `Sea.cs` writes `_SeaSeam` (the band's
start, one over its width, the frame's shift, which side, 0 when the view's reach does not touch the band) and
`_SeaWaveSeam` (each wave's turn from one phase to the other, cos and sin); `SeaWaves.hlsl` (`SeaSeamOther`,
`SeaSeamTurn`) and `SeaFoam.compute` fade the waves by it. The far sea (beyond the near mesh) is not faded.

Mid-band two swells out of step stand lower (`SeaSeamTests.TheSwellMidBand` gives the numbers). `SeaSeamTests` holds
the band: the sea at 200 places in the band and 4 times from a view at x and one at x less the width under 1 mm
apart, and at the band's edges the sea is the sea outside to the bit (the other sea scrambled, nothing moves).

## The swell to steer by (H02)

- On open water a long swell runs under the wind's waves from one quarter,
  from weather far off: `SeaWaves.FarSwell(seed, weather time)` gives its way,
  height and length, and `WeatherHere.Felt` puts it into the sea's weather each frame
  while the weather drives the sea (not under the forced storm, a bench view
  or a sea set by hand, which keep their own).
- **The swell dial (B119):** `swellStrength` in the pace (`PaceSettings`,
  with the storms' settings beside `stormDial`; `pace.json`, `-swell-strength`,
  the debug panel's storms row as `swell x1`, kept in a save) scales the
  swell's height, its length and way kept: `SeaWaves.FarSwell(seed, weather,
  strength)`, and `WeatherHere.Felt` passes the pace's `Storms.SwellStrength` (the sky's since R22; `Sky` hands it `Pace.Settings`)
  to `WithFarSwell`. 1 (the default) is the swell exactly as before (it is
  multiplied only when it is not 1); 0 is none at all, the far swell and with
  it the sea's old fixed swell (the weather's sea has no other), so the sea
  is only as the wind makes it; 0.5 is half the height. A `pace.json` or a
  save from before it reads 1. Tests: `WeatherTests.TheSwellDial*`,
  `APaceWithoutTheSwellDialReadsOne`.
- Its way is the way the pressure systems drift (`WeatherCells.Steering`),
  turned by up to `SwellTurn` (40 degrees) for the seed, wandering by up to
  `SwellWander` (18 degrees) over `SwellWanderHours` (10 h of the weather's
  clock) and `SwellRipple` (4 degrees) over 2.7 h: at most about 7 degrees in
  20 minutes and 21 in an hour, so a crew keeps it on one quarter across a
  crossing. The same everywhere on the map at a moment.
- Height 1.1 to 1.3 m crest to trough (`SwellHeight`, over 6.5 h), length
  90 to 110 m (`SwellLength`, over 7.3 h: a period of 7.6 to 8.4 s; the
  user, 2026-11-18: steep enough that the heading is felt, a clear roll
  with it abeam and pitch with it ahead), so in the home waters' light and
  fresh winds it is higher and longer than the wind sea (2 to 5 s); in a
  strong wind or a storm the wind sea stands over it. Still three waves
  (`Set`), so it comes in sets.
- **The water's own motion is the real orbit (B112).** The drawn surface's
  crests are sharpened by `q` (Gerstner's Q, about 2.5 on a fair day: the
  points crowd toward the crests), but the water's velocity that the hulls,
  the rudder, the swimmer and the spray feel (`SeaWaves.Velocity`, `Sample`,
  `SeaSampler.Point`) moves a wave's height times its angular speed across
  as well as up and down, as a real deep-water orbit does, not `q` times
  that. With `q` in it the swell's water ran to and fro at about 1.3 m/s,
  faster than the raft sails, and turned it across the swell and stopped it.
- Check: `node tools/measure/weather/weather.mjs swell [crossing] [--minutes 60] [--step 1]
  [--from <s>] --core` (or the .NET tool directly: `dotnet
  core/Weather/bin/Release/net8.0/weather.dll swell crossing 20 1`): a line a
  minute on the way from the village's dock to the nearest island, the
  swell's way, height, length and period beside the wind sea's, and the most
  it turned. Tests: `WeatherTests.TheSwellHoldsItsQuarterAcrossACrossing`,
  `TheSwellStandsOutFromTheWindSeaOnTheFirstCrossing`.
- Felt in the raft: `node tools/measure/sea/swell.mjs [folder] [--seconds 40] [--wind 1]`
  (Play mode, about ten minutes): on the open sea in the weather's swell,
  the sail down and the wind's waves stilled, the raft held at each heading
  to the swell (only its turn about the vertical locked): its roll and pitch;
  then under its own sail before the wind with the helm amidships, with no
  swell and with the swell astern, on the quarter and abeam: what it made
  good and where its head ended. With a folder, a picture from the raft with
  the swell ahead and abeam.

## Islands bend the swell (B114)

Real swell wraps round an island: downswell a **swell's lee** where it is much
lower, and to either side the **bent swell**, turned in toward the lee, crossing
the open swell in a lumpy pattern (and in the far lee, each other), fading with
distance. A crew feels land before seeing it (D16). The sums are plain C#,
`SwellBend` (`Scripts/Sea/SwellBend.cs`, in the core); its Unity part is
below.

- **An island's size across the swell:** `SwellBend.HalfWidth(plan, toward)`,
  the half-width of its reef (or its shore, if it has none) across the swell's
  way, its length and turn counted. The lee's length is `LeePerWidth` (16)
  times it, kept between 400 m and 6 km (`LeeLength`); the island is felt
  (both its lee and its bent swell) within `ReachPerLee` (1.3) times that, and
  beyond it the sea is the open sea to the bit.
- **The lee** (`Lee(island, toward, place)`, 0.15 to 1): the far swell's waves
  that many times as high. 1 upswell and beside; just behind the island
  1 - `LeeDepth` (0.15), back up as (1 - u squared) along the lee (u the share
  of its length), the shadow narrowing to half the island's width at its end,
  its edges softening with distance. Exactly 1 past the lee's end.
- **The bent swell** (`Bent(island, toward, place, side)`, 0 to `BentShare`
  0.5 of the swell's height): two waves an island, one each side, at the main
  swell's length, turned `BentTurn` (30 degrees) in toward the lee
  (`BentToward`), each with its own phase from the island's seed
  (`BentPhase`). Full from 40 to 110 degrees off downswell on its side
  (beside the island, a little upswell), 0.3 of that straight downswell where
  the two cross, none past 150; falling as 1 / (1 + (r - w) / 4w) and gone by
  0.6 of the lee's length beside, 1.3 downswell. Its strength is what the
  crossing pattern is: beside the island, crest heights vary along a crest
  every ~200 m (two swells 30 degrees apart).
- **Which islands:** `Find(seed, view, swellToward)` (from `IslandsSeen.Near`,
  about 0.02 ms) keeps at most `MostIslands` (3): those felt at the view first,
  then nearest for their reach. On seed 1, at most 2 islands are felt at any
  one place, and every island felt is among those kept (a 60 km square tested).
  Run it again when the view has moved a few hundred metres or the swell's way
  has turned a degree: an island joins at a reach plus 1 km off, where it is
  not yet felt within a kilometre of the view.
- **Per wave:** each drawn wave carries a tag (`_SeaWaveSetB.w`): `OrdinaryWave` 0 (the wind's waves, untouched), `FarSwellWave` 1 (the
  three far-swell waves: times the lee), `BentWave(j, side)` 2 + 2j (left,
  side +1) or 3 + 2j (right). `Share(tag, world place)` is each wave's height
  share at a place; about 300 ns for a place's lee and both bent waves.
- **The dial:** the bent swell's height is a share of the far swell's, so the
  swell dial at 0 leaves no swell and no bent swell anywhere.
- Tests (`SwellBendTests`, core): the four lines out from the home island to
  8 km (seed 1), the lee's length against the island's width, the open sea
  unchanged beyond, the dial at 0, the swell's surface in the lee, beside it
  and in the open, and the same seed the same numbers.

### The Unity part (B114, built on the PC)

- **`Sea.FindBend`:** `SwellBend.Find` again every `BendLooksEvery` (2 s of the world's clock) or when the view
  has moved `BendLooksPast` (250 m); the swell's islands are handed to `SeaWaves.bend` (none when the swell is
  under 1 cm or the sea is flat). `Sea.Bend` is what was found.
- **Ready before a boat is laid (C174):** `Sea.Start` finds the bend, the storms' swell and the mesh's origin once, as
  its Update does, so the first physics step's sea is the one the first frame draws. Before, the boats were laid at t 0
  on a sea with neither, about 0.2 m lower at the start place on the grown island, and the start-aboard raft was thrown
  up and tipped 31 deg (now 10, and 4 without the land breeze).
- **`SeaWaves`:** each wave has a `tag`; after the three far-swell waves (tag 1) two a kept island (tags 2 and up:
  the main swell's length, `BentToward`, `BentPhase`, its whole a) come out of the bank's room. `Displacement`,
  `Velocity` and `Sample` take each tagged wave's a times its share at the place (`Share`, worked out once a
  place and a pass). The significant height, mean period and way leave the bent waves out (the open sea's).
- **Floating** (`SeaSampler`): the waves are packed with each tagged wave's share at the boat's first point
  (a hull's points are a few metres apart; the lee changes over hundreds).
- **Drawn:** `_SeaWaveSetB[i].w` is the tag and `_SeaBend` (float4[6]) the islands (`Pack`); `SeaWaves.hlsl`'s
  `SeaShare` is `Share` line for line, in `SeaDisplace` and `SeaLongSlope`. `SeaFoam.compute` takes the same shares
  (F43), each worked out once a texel (F54).
- **Not taken in:** `tools/measure/sea/float.cs` still sums the waves without the share (it checks the open sea).
- `node tools/measure/sea/swell-lee.mjs [--seconds 60] [--pictures <folder>]` (Play mode): the sea's height as boats float on
  it, sampled at the open sea upswell, in the home island's lee and where the bent swell crosses beside it, with
  the core's shares there.

## A storm's swell comes first (B115)

Real storms send their long waves out faster than they move, so a new, longer
swell from a new quarter is a warning of a storm coming from there (D2), before
its clouds show. The sums are plain C#, `StormSwell`
(`Scripts/Sea/StormSwell.cs`, in the core) over `Storms.Raising` and
`Storms.Along` (`weather-and-storms.md`); the Unity part was built with B114's
(below).

- **Each storm raises a swell** from `RaisedBefore` (2 h of the weather's clock)
  before its time overhead, while it is still far upwind and out of sight, along
  its drift (B105: `Storms.Along` is its track, the same one its clouds follow,
  turned aside round home as they are), until `DiesAfter` (5 min) after its
  time overhead. It grows over its first `RisesOver` (10 min).
- **Two bands a storm,** each one wave of fixed period: 16 s (400 m, group
  speed 12.5 m/s) and 12 s (225 m, 9.4 m/s), against the storms' 4 to 6 m/s.
  A band reaches a place `|place - where the storm was born| / group speed`
  after the storm's birth, building over `Builds` (5 min): the 16 s band
  first, the 12 s later.
- **How high:** from where the storm was when it raised the waves arriving now
  (the retarded place, solved by six steps of `tau = now - distance(tau) /
  group speed`): `Lerp(LightHeight 0.7, GreatHeight 1.5, size)` crest to
  trough, 0.7 of that a band, times `sqrt(NearAt / distance)` (NearAt the
  storm's cloud radius, 5.2 km; spreading, gone from 55 to 70 km), times
  `Lerp(Behind 0.15, 1, facing^2)` (facing: 1 straight ahead of its drift, 0.5
  beside, 0 behind: a storm passing aside or gone by sends less), times the
  swell dial (B119; 0 is none), and nothing within `Under` x NearAt of it (under
  the storm its own sea rules).
- **Its way:** each band's crests are rings about where the storm was `Lag`
  (15 min, W30: 30 before, which left a storm's swell 26 degrees off the disc a crew reads its bearing from) before
  now, its **centre** (`BandAt.from`): as the storm comes the way at the view turns toward it (2 to 15 degrees off
  the storm's bearing when it is first felt). The phase is a pure function of the
  view and the clock: `Wave(i, band)`'s `phase0 = hash(storm id, band) + k
  (toward . centre)`, so the drawn crest at the view runs on without a step
  (under 0.02 rad from one 0.1 s frame to the next, 300 m off the view too),
  only up to about 30% fast or slow against the wave's own speed, as the centre
  moves at the storm's own speed. A true running phase would be state per
  machine and break D3 (the host floats on what the client draws).
- **Which storms:** `Find(seed, weather, pace, view)` keeps the `MostSwells`
  (3) highest at the view, biggest first; the first one left out fades the
  others' drawn height (`Swell.keep`: smoothstep over a `Margin` of 0.5 of
  their own), so a swell never comes or goes at a step (at most 3.3 cm in a
  2 s step over two hours at sea). It gathers the storms that can reach the
  view (`Storms.Raising`, a capsule upwind along the steering way) only every
  `Refresh` (300 s of the weather's clock) or `Moves` (5 km), and stops at the
  first storm whose most possible swell is under the fourth's. `Follow(weather,
  pace, view)` works the kept ones' bands out again at a moment and a view
  (heights, ways, centres) without searching. Each kept swell has its own
  `SwellBend` (`lees[i]`, found for its own way): B114's lees take the storm
  swell too (a kilometre behind the home island 0.29 of it).
- **Per wave:** tags after B114's: `StormSwell.Tag(i, band)` = 8 + 2i + band
  (`IsStormWave`: 8 and up); `Share(tag, world)` = that swell's lee there.
  `Pack` gives 3 x 24 numbers, each kept swell's `SwellBend.Pack` (its islands'
  centre, half-width, lee, reach, kept, and the swell's own way).
- **Cost** (core, Release): `Find` 0.36 ms (the 2 s pick), 5.3 ms when it
  gathers again (Debug 7.5); `Follow` 6 bands x 9 track points, a few
  microseconds.
- Tests (`StormSwellTests`, core): the table below; the sea at three places
  over six hours (kept, storms in reach, their heights); one passing 0, 10,
  20, 40 km off its track and ahead or behind it; the dial at 0 and 0.5; the
  waves packed, their tags and the lee behind the home island; no swell comes
  or goes at a step; the crests never jump; the cost.

Seed 1, the first three storms whose towers come in sight within 30 km
(minutes of the game clock from when the storm, its clouds up, is nearest; an
hour of the game's day is 50 s; felt from 0.15 m; the village and the first
crossing are in the home waters, where no storm comes overhead, so all three
there are light ones passing 15 to 23 km off; across20 is 20 km out):

| place | storm | nearest km | first long waves | felt (game h) | clouds in sight | felt: deg off, s, m | in sight: off, m | nearest: s, m | most m |
|---|---|---|---|---|---|---|---|---|---|
| village | light 0.06 | 22.9 | -34.2 | -21.0 (-25) | -10.3 | 4, 16.0, 0.15 | 5, 0.17 | 14.8, 0.22 | 0.22 |
| village | light 0.06 | 21.1 | -40.9 | -33.2 (-40) | -10.0 | 4, 16.0, 0.15 | 8, 0.23 | 14.3, 0.26 | 0.26 |
| village | light 0.06 | 15.4 | -75.0 | -72.7 (-87) | -4.0 | 13, 16.0, 0.16 | 49, 0.00 | -, 0.00 | 0.34 |
| crossing | light 0.06 | 23.0 | -34.2 | -20.7 (-25) | -10.3 | 4, 16.0, 0.15 | 5, 0.17 | 14.8, 0.21 | 0.22 |
| crossing | light 0.06 | 21.0 | -40.9 | -33.2 (-40) | -10.0 | 4, 16.0, 0.15 | 7, 0.23 | 14.3, 0.26 | 0.26 |
| crossing | light 0.06 | 15.6 | -75.0 | -72.5 (-87) | -4.0 | 13, 16.0, 0.16 | 48, 0.00 | -, 0.00 | 0.34 |
| across20 | light 0.02 | 26.6 | -31.1 | -12.1 (-14) | -7.3 | 8, 16.0, 0.15 | 9, 0.15 | 15.8, 0.16 | 0.17 |
| across20 | light 0.17 | 26.6 | -93.9 | -91.9 (-110) | 0.0 | 22, 16.0, 0.17 | 10, 0.07 | 13.9, 0.07 | 0.45 |
| across20 | light 0.07 | 17.7 | -56.4 | -53.6 (-64) | 0.0 | 12, 16.0, 0.15 | 31, 0.25 | 13.8, 0.25 | 0.26 |

The third storm from the village turns aside round home and dies as its towers
show, so its swell is gone by then (felt earlier, from a storm never seen).
Over six hours the storm swells kept together are 0.27 m on the mean (0.95 at
most) at the village and 0.49 (1.34) at across20, under the far swell's 1.29.

### The Unity part (B115, built on the PC)

- **`Sea.FollowStorms`** (in play, while the sky drives the sea): `StormSwell.Find` every `StormsLookEvery` (5 s of
  the world's clock) at the view, `Follow` every frame between; the swells are handed to `SeaWaves.storms`
  (`Sea.Storms`). The storms round the view are gathered again every `Refresh` (300 s of the weather's clock) or
  `Moves` (5 km), 18 ms on the main thread in a build at the village (T94); since T94 a worker gathers them a little
  before that is due (`StormSwell.Due`, `GatherAhead`, `Sea.GatherStormsAhead`), over windows `AheadBy` (60 s) and
  `AheadMoves` (1 km) wider, and `Find` takes that gathering at the moment it would have gathered (`Adopt`), so the swells
  are the same to the bit at the same moments (`StormSwellAheadTests`, core); a gathering not ready, or made too far
  off, is done in the frame as before, and under the scripted clock it always is.
- **`SeaWaves`:** after the far swell and the bent swells, each kept storm's two bands as a wave each
  (`StormSwell.Wave`, tag `StormSwell.Tag`), counted in the sea's height and period; floated and drawn times the
  storm swell's own islands' lee (`StormSwell.Share`; `_SeaStormBend`, float4[18], and `SeaStormLee` in
  `SeaWaves.hlsl`).
- `node tools/measure/sea/storm-swell.mjs` (Play mode): the storm swells off the village and at the open sea's skip point: each
  one's height, period, the way it comes from against the way to its storm, how far off and how long before it
  is overhead.

## The sea in a calm (B65)

`CalmWater` (a static class, run from `Sea.Publish`), for looks only: what a
calm (`Calm`, B59; `weather-and-storms.md`) does to the drawn water.

- Every 10 s of the world's clock it works out the calm where the view is
  at 64 moments 10 s apart, from 320 s before to 310 s after, on a grid fixed
  to the clock (so nothing jumps when it is worked out again): the wind's
  speed as the sea feels it then (the weather's own wind there without the
  calm, times the calm, as `Sky` makes the felt wind) and how glassy the
  water is (the calm, 0 to 1). The calm's share is scaled as `Sky.CalmHere`
  has it (a storm near or a strong wind keeps a calm off); none under the
  forced storm, a bench view's held weather or the starting wind (B35).
- What is shown goes over to each new one in a few seconds (`CalmShown`, `GoesOver`): an eye in flight is kilometres on
  after 10 s, and laid at once the whole sea went from glass to ruffled in one frame.
- `Sea.shader` (`CalmAt`) lays that along the wind: water upwind is where the
  view will be `FrontSpeed` (5 m/s) later, water downwind where it was. So a
  calm spreads across the water from upwind, and the wind comes back as a
  band of dark ruffled water from upwind (the small waves as steep as that
  wind makes them, the water's colour and its sky darkened by up to 30 and
  40% as the gust's patches are), reaching the view as the felt wind does.
- How glassy a place is: the calm there through oily patches (`Oily`: two
  slow lumps of the old ripple picture, 170 and 430 m tiles), so as a calm
  comes or goes the water is smooth in patches first; full glass everywhere
  in its middle.
- In glass the small waves' slopes (`CalmWater.SlopeVariance`, the shader's
  `whole`, and `SeaFoam`'s squeeze) fall to `Stillest` (1%) of a 1 m/s
  wind's, the roughness floor the sky is reflected through from 0.0004 to
  0.00003 (sharp reflections of the sky, the clouds and an island), and the
  foam the wind makes (folds, whitecaps, streaks, the foam that stays and
  the far sea's white) goes; the surf's and the wake's stay.
- The wave bank is unchanged: its wind sea dies as it remembers the wind
  (D12) and the swell stays, so what floats is unchanged (D3).
- Check: `node tools/measure/sea/calm.mjs [folder]` (Play mode, the view 200 m off the
  dock's head, a calm brought over it, the game four times as fast) prints
  `tools/measure/sea/calm.cs` before the signs, as the calm comes, in its middle, as the
  wind comes back and after: the calm, the glass there and 500 and 1000 m
  upwind, the wind, the small waves' significant height (from `SmallWaves`'
  squares at the shader's steepness), the foam round the view, the swell's
  and the whole sea's significant height; with a folder, pictures toward
  the island and toward the wind at four of those moments, and a sheet.
  `--film <folder> [--film-before 30]` films 20 s toward the wind from that
  many seconds before the wind comes back, as `tools/views/film.mjs` does
  (`--film-seconds` for longer, `--times 1` to draw every flash,
  `--no-lightning` to tell the lightning's part from the rest), then the
  flashes seen and `tools/measure/sea/reflect.py flash`: the whole sea's brightness
  from frame to frame, and in 72 patches.

## The glass sea's reflection (B74)

In `Sea.shader`, looks only:

- **The sky on the screen.** Where the water is smooth enough
  (`SharpSkyBelow`: the roughness the pixel cannot see, `alpha`, under
  0.03, fading in over `SharpSkyFade`, 0.02; glass is 0.0055), the
  reflected ray is turned into a place on the screen (`SkyOnScreen`) and,
  where the camera's picture shows open sky there (the depth at the far
  plane), the water reflects that picture: the clouds, the air, the stars,
  the moon and its small moon as sharp as the sky above them. Elsewhere
  (the ray off the screen, with a fade 1/12 of the screen wide, or behind
  an island or a sail) it reflects the sky probe as before, which at 128
  texels a side blurs the clouds and loses the stars. The ripples the
  shader resolves still bend the ray, so as the small waves come back the
  probe takes over.
- **The stars (B90).** At night (the sky's own `Night`, `_Night.x`) the
  stars are not read from the bent picture (the swell's curve shrank,
  stretched and doubled them there): the screen's sky in the water has
  them taken out (`WithoutStars`: a peak narrower than its two neighbours
  2.5 star widths to each side), and each star is found again by its
  place. `StarField.hlsl` holds the stars' places, shared with
  `Sky.shader`: the pixel's mirrored ray, turned into the stars' sphere,
  falls in a cell of each of the two sheets (and near the pole star);
  where that cell has a star, the pixel's distance from it is measured in
  the water's own pixels (`PixelsAwaySquared`, through the ray's change
  from pixel to pixel), so in the water a star is a round point as wide
  as in the sky whether the swell squeezes or stretches the picture there.
  Its light is the star's own on the screen (`StarOnScreen`: the sky's
  picture at the star's place, less its two neighbours), so a star a cloud,
  the veil, the moon or the fog hides in the sky is hidden in the water
  too, and it is as bright as above, added whatever the angle. Not over a
  reflected island or boat, nor where a far flash's cloud is held; gone
  where the ray changes by more than `StarsKeptTo` (12) to `StarsGoneAt`
  (24) sky pixels a pixel, and with the glass (`SharpSkyBelow`).
- **The stars ride the long swell only.** The ray for the stars is
  mirrored by the slope of the waves 50 m and longer (`SeaLongSlope` in
  `SeaWaves.hlsl`, worked out per vertex), at half that slope
  (`StarSwellShare`), and less toward the horizon, where a pixel spans so
  much water that the swell's curve would fold the picture: the share
  falls as the view's angle squared over `StarFoldBy` (2) times the
  swell's bend (the sum of its waves' height times wavenumber squared)
  times the eye's height. So the stars shimmer slowly in long bands as the
  swell runs, a few pixels, and the short waves left in a calm do not
  break them into glitter.
- **The swell's long crests are lit (B118).** In a breeze the small waves
  hid the swell's slopes, felt aboard but hardly seen. The slope of the
  waves 50 m and longer (`SeaLongSlope`, the stars' own, per vertex: per
  pixel it cost the sea views about 5%) is set over those waves' own
  steepness there (`SwellSteep`, the root of half the sum of their height times
  wavenumber squared, per vertex): half of it is how far the face turns
  toward the sun, half how far it turns away from the eye. That share,
  held to -1 to 1, brightens or darkens the water's colour by up to
  `SwellShown` (30%), after the reflection and before the foam is laid
  over, so the small waves and the foam still ride over the bands. The
  whole of it fades with the sun's height (gone with the sun under the
  line, whole from about 14 degrees up): at dawn the away half alone
  darkened the dim sea into black (the horizon set's `hz-0530-grey`). Its views: `tools/views/near/b118-swell-views.txt`, 5 km off the
  dock (out of the islands' lee) at wind levels 1 to 3, four ways, and
  `python tools/views/swell_seen.py <take> [<take>...]`, how far the sea's
  rows differ once their fall with distance is taken out.
- **Close to a mirror at night.** On glass the share reflected is the
  water's Fresnel share, at night raised to the power `NightMirrorPower`
  (0.6: a Fresnel share of 0.6 shows as 0.74, 0.13 as 0.29, straight down
  0.02 as 0.1), never more than `GlassMirrorMost` (0.85) by day and
  `NightMirrorMost` (0.97) at night: toward the horizon the water shows
  little of its own colour; looking down it is still water.
- **Far lightning.** The water's own light from a flash (`FlashOnWater`) is
  the flash's light at its source (`_SeaFlashAt`, set by `Lightning`)
  falling off as `exp(-d^2 / 2500^2)` with the distance from the flash
  (`Lightning.SeaFlashReach`), not one brightness over the whole sea: a
  storm 16 km off lights only the water under it, at the horizon. And
  the sky's picture on the water near the horizon (the reflected ray under
  `FarFlashBelow`, 0.10, about 6 degrees up, fading out by 0.16) is held no
  brighter than 1.1 times the probe's unlit picture there while a far
  flash (more than `Lightning.FarFrom`, 6 km, off; fully from 12 km) has
  lately lit its cloud, with a faint glow (`FarFlashGlow`, 10% at the
  flash's height) on the bearings within 4 to 7 km of the latest one.
  `Lightning` keeps that for the sea (`_SeaFarFlash`), dying by
  `CloudKeeps` (0.93) a frame, no faster than the cloud pass's kept
  picture of a lit cloud, so the water does not light up a frame after
  the sky. A near flash's cloud is reflected as it is, and the stars, high
  up, are never held.
- **The probe never keeps a flash.** While the sky probe's faces draw,
  `Sky` sets the flash's light in the clouds (`_FlashColor`) to nothing
  (`FlashOutOfProbe`, `FlashBack`, on the render pipeline's camera events
  for reflection cameras): a probe drawn during a flash held the lit cloud,
  and the ambient light from it, for its 2 s.
- Check: `node tools/measure/sea/glass.mjs <folder> --reflect` (by day, at dusk toward
  the sun and at night away from the moon, a level picture each from 2.5 m
  with a 60 degree view, `tools/measure/sea/reflect.py bands`: the water against the sky
  the same angle above, at 2, 5, 10 and 20 degrees; at night the stars 2 to
  25 degrees up and down, `tools/measure/sea/reflect.py stars`; then the night again,
  held, once the wind is back). `--moments 6` measures the night's glass
  at six moments 3 s apart and sums the stars: the swell under the view
  is one long slope at a time, so at one moment the stars sit higher or
  lower in the water than at the next and the count from 2 to 25 degrees
  moves with it (B90: 0.79 to 1.00 of the sky's from moment to moment). The far lightning:
  `node tools/measure/sea/calm.mjs --film <folder> --times 1 --lead 60 --film-before 200 --film-seconds 80 --hour 22`.
- **The far sea is hazed by its own distance (F06, D20).** The sea's last step is `Air.hlsl`'s `AiredToward`: the
  water's own colour, at every distance, is drawn toward the far haze on its bearing (`FarHaze`, `sky-and-light.md`
  "The far haze") by what the air leaves at its distance from the eye in three dimensions (`AirSeen`), as the land is.
  Its far edge is the bent sea's own edge at the true horizon (F05), so a crest standing against the sky is the sea's
  own colour, hazed, and a near thing in front of the horizon changes nothing behind it. Gone: the copy of the
  picture just under the horizon on the pixel's bearing (`IntoHorizonHaze`, B127, B139, B167), its fall-back to the
  fog colour off the screen or behind a near thing (B239's flat grey), its open-sky depth test, the far land copied
  into the water over it (`HorizonMirrorOver`, `HorizonLandFrom`) and the forced haze toward the old mesh's edge
  (`SeaEdgeHazedFrom` and `To`, 4 to 5.8 km). The sea's screen reads left (12 lines, 16 before; lint lists them by
  function): seeing through near water, the wash at the shore, and the reflections found on the screen (the sharp
  sky and the stars on calm water, with their own open-sky depth test, and things mirrored), for F11 to F14.
- **The near water and the far water (F07, D20).** The sea's pixel is `Sea.shader`'s `Frag`; what it reads from
  the screen is all in its near water's include, `Scripts/Sea/Shaders/SeaNear.hlsl` (layer near): seeing through the water to a
  hull or the bed (`SeenThrough`), the wash's edge at the shore (`WetEdge`), things mirrored (`Mirrored`), the sharp
  sky and the stars in calm water (`SkyOnScreen`, `StarsInWater`), and the wake (`Wake`). Each is asked only where
  `NearWaterShare` (1 to 2 km from the eye, fading to 0 at `NearWaterReach`, 3 km) is over 0, and fades with it;
  past it the water is the far water's: `Scripts/Sea/Shaders/SeaFar.hlsl` (layer far: the whitecaps too far off to see a crest
  break, `FarWhite`, laid only on the crests the far sea draws (F09: times `OnFarCrests`, nothing below `FarWhiteCrestFrom` of half the waves' height, `FarWhiteOnCrests` at `FarWhiteCrestFull`), so it thins to a scatter along the long crests; only from low eyes: `OnFarCrests` eases to 1 as the eye rises to the far waves' own heights (`FarWaves.EyeFrom` 4 m to `EyeFull` 30 m), since from above `FarCaps` already lays its caps on the crests the far pattern draws, and gated again the far sea from 60 to 500 m went untextured at night and from 3 to 7 km by day (B422); a far flash under its cloud, `FarFlashAlong`; `FarWaterAlong`, the eye's ray taken as going
  10 km into the water, so nothing is seen through it), the sky in the water from the reflection probe alone, and
  no screen read at all. Lint (`tools/work/rules/far.mjs`): a screen read in the sea's files outside `SeaNear.hlsl` fails,
  one in `SeaFar.hlsl` fails as far code, and `MostFarPixelReads` is 0.

## The surf (B06)

`Surf` and `ShoreField`. Each island's grid also holds, worked out on its
worker thread:

- how long a wave takes from each point to the shore at the shallow-water
  speed;
- how deep the shallowest water is on the way in from the open sea (gaps in a
  reef narrower than 24 m count as closed; the last 20 m off a shore take the
  value from beyond them);
- how far the shore is, and which way (a second texture, `_SeaShoreWay`).

From those, the breaking waves:

- two trains of them at the two periods of a fixed ladder nearest the sea's
  mean period, blended; each crest where the travel time and the shared clock
  make a whole period;
- the open sea's height grows 1.3 times to the break, where the water is 1.69
  times as deep as the wave is high; then a broken wave 0.65 of the most the
  depth holds runs in, and a wash up the sand;
- smaller on a shore facing away from the waves (`Surf.Lee`, a third at the
  least) and behind a reef by the shallowest water crossed;
- the open sea's own waves a fifth as high in the surf;
- the broken waves carry things toward the shore.

### The shallows and the wash's lace (`-beach`, on since D66)

`Shaders/SeaShallows.hlsl`, called where `_BeachLook.x > 0`; from what `Sea.shader` has read already, no texture read more at a pixel.
`ShallowSeen` (from `SeaNear.hlsl`'s `SeenThrough`, in place of its own colour): the bottom through water that keeps its blue and green, and the
light pale sand sends back into the water, growing with depth, so a thin sheet stays clear. `SeaStirred`: sand in the water where waves break,
from wind level 2 (`StirFrom`), whole at 4.4. It thickens over the way
the light takes, bent down into the water's own depth, never the straight look from the eye: at a flat look that is tens of metres, and a tan band lay
over the reef's crest in any moderate wind. `WashLace`: the surf's and the wash's foam as bubbles' round holes at three sizes, denser at the front,
carried up and back with the wash, within `LaceReach` (60 m); a bright bead at the sheet's edge while it rises (`washEdge`).
The land's half and the pictures: `islands-and-land.md`, "The beach's own look".

### One island's surf drawn, coming in by degrees (F45)

The sea's shaders hold one island's bed at a time (`_SeaBed`, `_SeaShoreWay`, `_SeaBedRect`, set by `SurfStep`);
the floated-on sea (`Sea.Sample`) reads every built island's. The drawn surf (its rollers, the calm in it, the wash,
its foam, the wet edge) is drawn by a share, `_SeaBedShown` (`SurfShown`, written only by `SurfDrawn`): the
island's hand-over from its far shape (`1 - Reach.FarLeft`, F40: none past `ShownFrom`, all of it within
`NearWithin`), reached at most `FadeSeconds` (1 s) from none to all. A nearer island takes the shaders' bed only
when it is `NearerBy` (25 m) nearer than the drawn one, and only once the drawn surf has gone out, so a shore's
surf never switches on or off in a frame (T131's arrival films showed it at the wreck, Nes and Ponol: the bed
handed from the island behind to the one ahead at once). Out of Play mode the nearest island's is drawn whole.
`SurfShownTests`; `survey.mjs --arrive` counts the pops.

### The wash up the sand (B179)

The user, playtesting: the water met the sand in a clean cut line. Now, for looks only (the floated-on sea,
`Surf.Sheet` and `Sea.Sample`, is unchanged; the drawn wash differs from it only where the ground stands over
the still water):

- **Tongues.** There (`ashore`, from 0.15 m under the still water) the drawn wash (`SeaWaves.hlsl`'s
  `SurfSheet`) runs up `WashReach` times as far: 1 plus `WashLobes` (2.2) times a noise of lobes
  `WashLobeSpan` (6 m) across and a finer octave (2.6 m), at least 0.15. **How far is asked at the wash's foot**
  (`WashFoot`: the place on the shore below, by the bed's way to the shore and its distance), not where the water
  stands: one answer for a whole line up the beach, so the front hangs together with the sea (455; before, a low spot far up
  was wet with dry sand before it). `WashTonguesTests` says the same sums in plain code and asks of every wet place a wet
  way to the sea, on flat and steep sand, in a bay, round an islet and stones; change the two together. Each
  wash draws its own lobes: the noise is seeded by the wash's number (`_SeaSurfWash`, `Surf.WashCount`: whole surf
  periods on the shared clock, kept under 4,096 so a float holds it; `SurfWashTests`), each of the two periods with its own
  rush, so a new number comes only when its own sheet is down. The noises are measured from the island's bed corner
  (`_SeaBedRect`), so they stay fine far from the world's middle. The wet sand (`WetSand.compute` reads the same
  `SeaSurface`) follows the tongues, and dries from the top.
- **Thinning, fingers and notches.** `Sea.shader` measures the water's depth at each pixel from the depth behind
  it (`sheetDeep`) and, near a shore, shows the sand alone (the scene behind) where the water is under a ragged
  threshold (0.3 to 6.8 cm, `edgeAt`) from `WashFringe` (asked 0.85 of the way to the foot; the finest octave is faint, or
  a flat beach's front is a comb of spikes): three octaves from `WashFringeSpan` (0.7 m) down to 9 cm, drifting with the shared clock (`WashFringeDrift`), so the edge's fingers and notches change through
  each wash. The water thins to a film and is gone, never a clipped edge.
- **The front's foam.** A line of foam rides the wash's front (`frontLine`, thicker as it runs up, thinner and
  fainter as it draws back, broken by the fringe noise and the foam's holes); the old even white strip where the
  water was under 0.12 m and 0.3 m deep is gone.
- **The wet band** (`Land.shader`, B94's look): its edge is read through a warp of three octaves (0.6, 0.3 and
  0.08 m), how long it takes to dry varies 0.55 to 1.35 times along the beach (about 5 m across) and its
  darkness 0.7 to 1 (about 3 m), so it is never one even stripe.
- Pictures: `node tools/measure/sea/surf.mjs shots <folder>` (its `wash-*` and `home-*` views); a film of washes on the
  home island's lagoon beach: `node tools/views/film-weather.mjs <out.mp4> --fair --wind 3 --toward -0.87,0.5 --hour
  10.5 --at 122.5,1.7,229.5 --yaw 120 --pitch -14 --seconds 16 --settle 10` (`--fair`: a fair sky).

## The reef's shelter (B53)

Behind a reef the open sea's waves are cut down. `ShoreField` works out, on
the island's worker thread and only for an island with a reef (`reefAt > 0`:
not an islet or the starting island), how much of the open sea's waves reach
each point, kept in the shore way's texture's third channel (`_SeaShoreWay.z`,
`SurfBed.ShelterAt`, `SeaShelterAt`):

- the cheapest way in from the grid's edge, where each metre of reef crossed
  (water under `ReefFrom` 2 m, all of it under `ReefFull` 1 m) costs
  1 / `ReefLength` (3 m), and gaps narrower than `TunnelsNarrowerThan`
  (10 m: the tunnels, which are roofed) count as reef;
- each metre inside the lagoon costs 1 / `GapFade` (25 m), so waves through
  the gap fan out and fade; inside means behind the reef with gaps narrower
  than `LagoonGapsNarrowerThan` (60 m) closed;
- the share is `LagoonShare` (0.2, a fifth) plus the rest times e to minus
  the cost.

The open sea's waves there (`Surf.OpenSeaHere`), and the height the surf
starts from (`Surf.Height0Here`, so a lagoon beach's breakers are a fifth as
high too, and its sound), are multiplied by it. The wind's own chop on a
lagoon of a few hundred metres is under 3.5 m long, which `SmallWaves` draws,
unchanged.

`Sea.Sample`, `SeaSampler` (`SeaSampler.Point`) and the shader
(`SeaWaves.hlsl`'s `SeaSurface` and `Surf...` functions) work out the same.
`Surf.cs` stands beside `SurfPeriods.cs` (the part that builds without Unity).
The surf's sound: `../Assets/Boat/Scripts/Sound/CLAUDE.md`.

## Water added for a while (`SeaHeightSources`, D41)

Something that is not a wave of the wave set can add water to the sea for a while: an `ISeaHeightSource` gives its
height and its water's motion at a place and a moment of the world's clock, and `SeaSampler` (`One` and `Finish`)
adds every source's to each sample, so every hull floats on it. A source that is over leaves
(`SeaHeightSources.DropOver`); one drawn as a ring hands the sea's shader its ring (`SeaHeightSources.Draw`,
`Scripts/Sea/Shaders/SeaRingWaves.hlsl`, at most 4, the height and the normal's tilt added in `Sea.shader`'s `Vert`; with none
it returns at once; its depth and a rogue's sector too; the white of a rogue, and of the water it sends ashore, is worked out at every dot by
`SeaRingFoam.hlsl` (#475): at the mesh's corners its triangles stretched it into small squares). The first is a meteor's ring wave, the second a charm's rogue wave (X23,
`../Assets/Boat/Scripts/Meteor/CLAUDE.md`); whoever adds sources calls `DropOver` and `Draw` each frame. Where
sources meet their heights add. A source says how steep it stands and what steepness it breaks over:
`SeaHeightSources.BreakingAt` adds their steepness and breaks past the least of theirs, and the sea adds that to its
own breaking crests (`Sea.BreakingAt`, `BreakingMany`, `SeaAhead`), with a gale's inflow while one that can break is
about, so the water a rogue pours aboard is the boats' as a storm crest's is (B286). A resting boat's guard
(`BoatAfloat.SeaRisesAtMost`) leaves the sources' rise out.

## A great wave's run up the beach (`SeaFlood`)

A wave group dies out to nothing over water shallower than a share of its length, so none of it reached a beach. Where a
rogue wave called by a charm or a meteor's ring first meets land (`SeaLandfall`) its crest there makes one **flood**
(`SeaFlood`, plain): up quickly at the line, in over the sand 4.5 m/s later the farther in, lower as it goes, slowly back.
Under 0.23 m of crest there is none; 3.5 m at the line at most, so the home village's houses stay dry. `FloodInSea` adds it
to the sea for whatever floats or wades; `SeaFloodDrawn` hands the one nearest the eye to `Sea.shader` (`SeaFlood.hlsl`, at
the corners alone, nothing while none runs; the numbers are held together by a test); `SeaFloods` tells whoever has boats
lying there. Before a called wave the sea draws back from the line, up to 0.9 m within 26 m of it, until the wave comes.
A storm's own rogues make none. `core/Tests.Integration.Islands/BoatsLeftAshoreTests`. Nobody has seen it in Unity.
  The wave and its running up are one thing (459): where the shallows begin to take the wave down (`SeaFlood.breaks` metres off the line)
  the flood takes its highest crest over and rolls it in at `rolls` as a white wall, never lower than what is left of the wave there
  (`HeightAt`'s `wave`; `SeaFloodOver`); `BoatsLeftAshoreTests.TheWaveComesBreaksAndRunsUpAsOneThing` holds it, `islands great-wave` gives
  the sea bench a moment of it.

## A great storm's rogue waves (B163)

`StormRogues` (`Scripts/Strike/`, the core's) cuts the sea into squares `Cell` (2 km) across and times `Slot` (10 min)
long; the seed alone says which square and time holds one (half of them, `Share`), where in it and when (D2).
`StormRoguesComing` (on the sea, `StormRoguesPart`) watches each second of the world's clock, on the keeper or alone: a
rogue due within 1.5 km of any player's eyes (the keeper's view and each crew member's, `Crews.Shared`, B455) comes
only where the sea there is a great storm's (its strength `GreatFrom` 4.9 and up). Within 1.5 km of the keeper's view
that is the scene's sea; farther it is the weather ahead at that place (`StormRoguesComing.SeaAt`: `WeatherAhead`'s sea
strength, `SeaOfWeatherAhead`'s height), so a friend far away meets the rogues a lone player there would. A rogue near
two players is raised once,
and `Meteors.StormRogue` raises it as the charm's rogue is raised (`WaveGroup.Rogue`, `RingInSea`, D41's sea sum) and
sends it to every peer as a charm's cast (`StormRogueSent`, the sea's height in the cast's `from.y`), so the hulls float
on and the sea draws the same wave on every machine. Its length is 16 times the sea's significant height (60 to 260 m),
its crest 0.9 of it; it rises 3.5 lengths upwind on a 24-degree arc and runs in down the wind, standing higher as it
gathers, peaks at its place and runs out, fading.

| sea's Hs | length | the rogue alone, trough to crest | its crest | peaks after it rises |
|---|---|---|---|---|
| 6 m | 96 m | 10.2 m (1.69 Hs) | 5.4 m | 55 s |
| 8 m | 128 m | 13.5 m (1.69 Hs) | 7.2 m | 63 s |
| 10 m | 160 m | 17.0 m (1.70 Hs) | 9.0 m | 71 s |

On the sea's own waves that is about twice the significant height. How often, in an hour of great storm: within 300 m of
a boat 0.21 (one in about 4.7 hours), within 600 m 0.85, within 1 km 2.4 (one every 25 minutes), within 1.5 km 5.3.
Its warning is the wave itself: a long wall seen rising across the sea upwind a minute before it arrives, growing as it
comes. Not built (B163's spec): a longer lull in the sets before it, and the sea's sound changing.

Checks: `core/Tests/StormRogueTests.cs` (the seed's places and times, the rate, the table);
`tools/views/near/b163-rogue-views.txt` (the views' `rogue=<s>` raises one to peak s seconds in, `rogueahead=<m>` that
far in front of the eye).


### A freak wave at a boat (B292, D23; seen coming, B490)

Besides the seed's rogues, a great storm aims one at a boat about once an hour, a chance moment seen coming (the user's
ruling on B490): `FreakWaves` (`Scripts/World/`, the core's) counts each crewed boat's (`Boat.Crew`) time where the
sea's strength at her is a great storm's (`SeaAt` as above; B455), and after an hour of it since her last (the first
after a share of an hour fixed by the seed and her name, `FirstAfter`, a quarter to a whole one; saved with the game,
`SaveGame.freakWaves`, version 33; a wave coming, version 35) begins the world's big-sea moment (`ChanceKind.BigSea`) for her. At once
`StormRoguesComing` raises the storm's rogue to peak where she will be (her drift over the last 10 s, `Drift`, times
the rogue's time to peak, about 55 s for a 6 m sea), sent to every peer as `FreakSent` with its fate packed beside it
(`FreakFate`): its trough and wall are seen coming the whole minute. The only chance is whether its crest breaks aboard
or rolls under her, drawn once (`ChanceRule.BigSea`, `Once`: odds a half at a great storm's strength rising to 0.62)
at the moment's own settling time (`ChanceMoment.settles`, `FreakWaves.SettlesAt`: 15 s before the peak, on the book's
5 s tick), foretold when it begins (`ChanceBook.Foretell`, the same draw) so every machine shows it the same. While it
waits it stands 1.6 times steeper before it breaks (`RingInSea.WaitingSteeper`) and the line of white along its top is
as white as its odds (`FreakFate.White`, from 0.3; the sea shader's `_SeaRingWhite`); settled to break, it breaks
aboard with B286's rule at three times the reach (`Meteors.FreakDeck`, 1.2 m); settled to roll under, its white dies
away over 6 s as it sinks to half its height (`FreakFate.HeightKept`, `RolledHeight`: under the hulls and as drawn), and it
breaks nothing and brings nothing aboard (`RingInSea.Deck` none), so she lifts and rides it (the lucky end, the
curator). The user's ruling (#1262): a breaking one hurts but met head-on never capsizes her; a decked hull takes below
no faster than over her hatch's coaming with the deck awash to 0.75 m (`Bilge.HatchTakesMost`, about 9.6 m3/s; the rest
runs off her deck; 0.6 m, 6.8 m3/s, until #1504: with it the ship left beam-on in a great storm lived 13 starts of 24, where
B338 has her lost in most), so head-on she heels 39 to 54 degrees and ships 6 to 18 m3, upright in B490's 4 films of 4
(two of three capsized before, 40 m3/s going below as her bow buried in the wall); with her heading held about her own
mast's axis, as her rudder turns her, upright at `--spot` 0 to 3 in 8 films of 8 (#1511: pitched 28 to 61 degrees, tilted
at most 82, 0.2 to 28 m3 in her; the film had held her about the world's vertical, and with her pitched 50 to 60 degrees
that turn rolled her over at spots 1 and 2 in every film); side-on she may capsize (85 degrees, 1 film); rolled
under, 9 to 14 degrees and at most 0.1 m3. About 0.98 meet a boat in an
hour of great storm, 37 of 60 breaking (`FreakWaveTests`). `tools/measure/play/freak.mjs` films one from the ship's
deck (head to sea, or `--beam`; `--rolls` for one that rolls under); the sea there is held with the sky's `driveSea`
off, since the sky otherwise sets the sea's weather each frame.

## Water in the air as clouds, and plumes at the cliffs (B160)

The storm sea study's phase 2 (`../../docs/design/studies/storm-sea-look.md`), for looks only, beside `Spray`'s specks:
`SprayClouds` on the sea (`SeaPart`), drawn by `Boat/Spray` with `_CLOUD` (a lumpy soft puff, lit by the sky, the sun
the brighter behind it, and lightning's `_SeaFlash`).

- **Clouds off breaking crests:** from wind strength `cloudsFrom` (3.5), all by `cloudsAll` (5.5), up to `crestsLooked`
  places a frame (at 60 a second) within `reach` (150 m) are asked how hard the sea breaks there (`Sea.BreakingMany`, the
  foam's own measure, `Breakers`); a crest breaking `breaksAtLeast` (0.15) or more throws 2 to 5 puffs as big as the sea's
  significant height, drawn stretched along their flight and blown down the wind for 3 to 6 s.
- **Plumes at cliffs:** `SeaCliffs.Of(plan)` walks round an island's shore from its plan (on a worker, once an island,
  every 2 s for the islands within `cliffReach`, 700 m): a foot where the land rises `RisesAtLeast` (3 m) within 4 m and
  the water is `DeepAtLeast` (2 m) deep 6 m out, with the way it faces and how high it rises. The forest island has 334,
  along its weather cliffs; the home island none (its shore nowhere rises 1.5 m within 4 m of the water: its waves
  break as surf on sand and reef). Up to `feetWatched` (320) feet near the view have the sea's height sampled each frame;
  when it peaks `plumeFrom` (0.35) of the significant height over the sea's level (that over `plumeSea`, 1.2 m), the
  foot throws a plume up the cliff to `SprayClouds.PlumeHeight` (10 m and 6 times the crest, at most the cliff and
  10 m more) and leaves a mist blowing down the wind; a foot is quiet 1.5 s after. The sea's height is the clock's, so
  every machine sees the same crests reach the same cliffs (D2); where a puff starts is a fixed scatter.
- Seen in `tools/views/near/b160-spray-views.txt` (films: a gale and a great storm out at sea, toward the sun, at
  night, and the forest island's weather cliff); its frame rate at the bench's `cliff-storm` and the storm views.

## Whirlpools (B162)

A danger between islands, read by its foam (the user, 2026-11-19): escaped,
never fought (D5), and fixed by the seed (D2). The plain part is
`Scripts/Sea/Whirlpools.cs` (`Whirlpool`, `Whirlpools`, `WhirlpoolWaters`),
built and proved in the core (`core/Tests.Sea/WhirlpoolTests.cs`).

**Where they are.** Each square of the map with an island may own a
whirlpool in the narrows to each of four neighbours (east, north,
north-east, north-west; each six times in ten, `NarrowsShare`) when the
open water between the two islands' edges (`Whirlpools.Edge`: the reef's
outer drop, or the shore's) is between twice a whirlpool's reach and 4.5 km
(`NarrowsWidest`: the islands stand 3 to 7 km apart, so these are the
closest pairs); it sits on the line between them, 35 to 65 % across the
gap. An island with a reef may also have one just outside its reef
(`ReefShare`, three times in ten), on a bearing the seed fixes, as close in
as the rules allow. None is kept that is within 1.8 km plus its reach of the
village's dock head (which keeps the village's waters, the dock, the
starting island and the first crossing clear), within 700 m plus its reach
of the straight line from the dock head to the forest island's middle, or
where the ground under its middle or 56 m round it is shallower than 8 m.
The east-west seam is handled as the islands' is (a square a round away is
the same square). `Whirlpools.Near(seed, place, range, list)` finds them.

**When.** Each turns all the time, more and less on the world's clock
(`GameClock.World`; there is no tide yet): its strength goes from 0.12
(slack) to 1 and back over 30 minutes, sharply peaked, strongest at fixed
times the seed's phase sets (`NextPeak`). Its warning: the foam's spiral
(`FoamReach`, 65 to 260 m) follows the strength four minutes early, so the
foam spreading wide says the pull is coming, and the foam drawing in says
it is easing.

**The water.** Round the middle the water turns (one way or the other, by
the seed) and draws in: the turning speed is 6.5 m/s times the strength at (2.6 before B367)
28 m from the middle (`Core`), less inside, falling as one over the square
root of the distance outside, eased to nothing from 143 m to the edge at
260 m (`Reach`), and nothing at all beyond; it draws in at 0.8 of the (0.55 before B367)
turning speed, sinks at up to 0.12 m/s in the middle, and the surface dips
up to 0.5 m there (`Dip`, its own term: the wave bank is untouched). The
boats feel it as the water's velocity under the hull (`SeaSampler` adds
`WhirlpoolWaters.Flow` and `Dip` to every place it samples, as `OpenSea`
does in the core), so drift, drag and the rudder all read it, the same on
every machine. `Sea.whirlpools` gathers those within 4 km and gathers again
after 1 km of moving.

**What a raft does** (the core's numbers, `WhirlpoolTests`, from a minute
before the strongest). Since B367 the water pulls to match the boats B362 made
about twice as fast (the user: whirlpools pull harder to match): a raft sailing
past escapes from about as near as it did before B362 (with the turning from
60 m, 70 before B362, 10 after it; against it from 160 m, 180 before, 10 after;
`TheRaftEscapesFromWhereItDidBeforeTheBoatsWereMadeFasterAndTheCanoeIsSaid`).
The canoe under its small sail alone makes about 0.25 m/s at wind level 1 and
escapes from no distance in this run, before or after (its crew paddle it in play).

| | adrift, no sail, 5 min | sailing past before a wind level 1, 8 min |
|---|---|---|
| 50 m | drawn in: 26 m from the middle, about five turns round | with the turning drawn in (48 m); against it carried round, 64 m out |
| 150 m | drawn in to 27 m, two turns round | with the turning: clear (700 m out); against it: carried round to 72 m |
| 300 m | untouched | clear either way, never nearer than 300 m |

So: keep 300 m off the foam's edge and it does nothing; cross the edge
with the turning and the sail carries you through; go near the middle, or
against the turning, and you are carried round; drift within 150 m and you are drawn in. The same run gives the
same end to the micrometre. For seeds 1 to 5 the nearest whirlpool to the
dock is 5.7, 5.7, 5.4, 12.2 and 21.9 km away and the nearest to the
crossing's line 5.7, 5.7, 4.6, 12.2 and 21.9 km; within 25 km of the dock
lie 20, 18, 13, 7 and 3.

### The Unity part (B162)

- **Drawn** (`Shaders/SeaWhirlpools.hlsl`, included by `Sea.shader`): `Sea.PublishWhirlpools` hands the shader the
  nearest four within `WhirlpoolWaters.Gather` of the sea's middle each frame (`WhirlpoolWaters.Drawn`: each one's middle,
  the copy nearest across the seam, its turning, `FoamReach`, its strength, its foam's turn `Spin` and its dip). The
  surface dips as the boats feel it (the same `Dip` sum, its normal tipped). The foam is drawn in along the water's
  spiral (four arms and thirteen thin streaks, a log spiral of pitch 0.32), out to `FoamReach`, fading over its outer
  half, laced by the sea's own bubbles turned with it and broken into patches; a churned ring round the throat
  (1.15 `Core`), and the throat dark. The pattern turns as a whole at the water's speed 56 m out
  (`DrawnTurnRate`, 0.082 rad/s at full strength) over the strength summed over time (`Turned`, exact), so it turns
  fast near the strongest and slow at slack, and on every machine the same from the world's clock.
- **Heard** (`Sound/SeaSound`): a low churning roar with gulps (`Whirlpool` loop), its loudness `Whirlpool.Heard`: the
  foam's share of its reach, full inside the foam's edge, fading to nothing `HeardBeyond` (500 m) past it; so at the
  strongest it is heard from about 760 m, where nothing pulls yet (the pull ends at 260 m), from where it lies (`HeardFrom`), all round in its core. Nobody has listened to it.
- **Proved:** `core/Tests.Sea/WhirlpoolSignsTests.cs` (the turn is the strength summed, faster near the strongest, the
  roar before the pull, the shader's nearest four across the seam). Pictures: `node tools/views/water.mjs <folder> 2 14
  tools/views/sea/whirlpool-views.txt` (seed 1's reef whirlpool from above, its rim, near and at slack). A film:
  `node tools/measure/sea/whirlpool.mjs <folder>` lays the raft 120 m off the whirlpool nearest the dock (seed 1:
  (-4275, -62)) 90 s before its strongest, lets it drift 20 s with its sail furled (held about 110 m off, carried round),
  then sets the sail before a level 2.5 wind and steers away: 290 m off, clear, after two minutes (2026-12-13).
- **Not yet:** birds over it; two players side by side (the look and the pull read only the seed and the shared world
  clock); the frame rate on a build (the foam's sums run on each sea pixel only while one is within 4 km).

## Steady currents (W18, from W15's study)

The sea runs steadily in two ways, fixed by the seed and the pace's belts (`SeaCurrents`, W15's numbers, the user's
choice of 2026-11-29): a **stream** down the middle of each wind belt with the belt's wind (0.9 m/s within 1.5 km of
the belt's middle, gone 1 km beyond; west in a trade belt, east in a return belt, so two side by side run opposite
ways), and a **channel** through the gap between two islands whose shores lie under 4 km apart (each at least 150 m
across), across the line between them the way the nearer stream runs (`StreamWay`, also where the stream itself has died away, `core/Tests.Sea/SeaCurrentsTests.cs`, #1638), 1.2 m/s at a 1.5 km gap, to 1.9 m/s at 940 m and
under, 0.7 m/s at 2.5 km and over. They do not turn with the hour.

- **Many spots at once (#1674):** `SeaCurrentWaters.AddFlow` asks once, at the first spot, whether a belt's stream reaches any
  of them, and works none out where it does not (three quarters of a belt; home on seeds 1 to 5). Within a stream it is
  still each spot's own, so a hull's water is the same to the bit; one answer for all would be out by up to 0.2 m/s over
  150 m at a stream's side.
- **Read by every hull:** `SeaCurrentWaters` gathers the islands within 6 km of a place (`IslandsSeen.NearInWorld`, either
  island source) and their channels, again once the place has moved 1.5 km, the last four gatherings kept, as the
  whirlpools do; the sea's samples add its flow to the water's motion (`SeaSampler.One` and `Finish` in play,
  `OpenSea.SampleMany` in the core when its `currents` is given), so a boat drifts with it, the same on every machine.
- **How fast a boat is carried** (`SeaCurrentDriftTests`, no sail or oars, a still sea, the second minute): in a 0.9
  m/s stream the ship 52 m a minute of 54, the raft 51; in a 1.8 m/s channel, their bows its way, the ship 98 of 108, the raft 107 (bow on to it the ship 31, the raft 102). An
  awash hull (the raft) is damped against the moving water (`BoatStep.DampedInTheWater` gives back its
  `BoatDesign.LinearDamping` times the steady current at its middle, `ISteadyWater.SteadyFlow`, not the waves' or a
  whirlpool's flow, which move the raft's rowing, its gusts and its whirlpools; the user, 2026-12-21, #1524); before, it held against the
  ground and the raft was carried 36 and 80. The ship is left as it is.
- **What floats goes with it whole** (#1688, `core/Tests.Integration.Sailing/AdriftTogetherTests.cs`): a swimmer is moved by the
  steady current whole at any depth, and by the rest of the water's motion (the waves, a whirlpool) by `Sailor.carried`, six tenths
  (`SailorDeeds.Drifted`); a loose thing's body damping is given back against the current as the raft's is, and the mean
  it takes off while the sea's drift is off leaves the current in (`FlotsamFloat`). In 0.3, 0.6 and 0.9 m/s a swimmer, an
  empty raft and a log are together after a minute. A sea a hull floats on in play is an `IHullSea`, which must answer
  `SteadyFlow`: until #1688 `SeaAhead` did not, so in play the raft was still held against the ground.
- **Not yet:** round headlands and through reef gaps (W15's second step), and the signs at a current's edge drawn
  (W19: the foam line, the colour, the kelp and the birds).

## Work a frame kept small (T86, T85)

- The wake and the spray find the hulls and sailors in `Every<Hull>` and `Every<Sailor>` (a hull joins for its life,
  as the scene search found it), not by a search of the scene each second; the wake looks for oar blades again only
  when the hulls change or every `Wake.BladesLookedEvery` (10 s).
- `ProjectSettings/TimeManager.asset`: Unity runs at most 0.1 s of physics after a slow frame (was 0.333, up to 26
  steps at 80 a second), so one stall no longer makes the next frame several times as long.
- The wind lines' points are set by array (`LineRenderer.SetPositions`). A line is drawn only while it is short to the eye and low over the water (`WindLinesFlight.SmallAndLow`): one that passed by the eye was a straight pale stroke over a third of the sky.
- **Every hull's sea asked once a step (T85):** the first `Hull.FixedUpdate` of a physics step schedules every working
  hull's corners (`SeaSampler.Schedule`) and gunwale breaking (`Sea.BreakingAhead`) on the worker threads, each hull with
  its own `SeaAhead` (its packed waves, places and answers), and waits on them all once; each hull's `HullWater.Step` then
  asks its `SeaAhead`, which hands over the answers only for the same places on the same sea (the clock, the origin,
  the level), else asks the sea as before. The waits on workers went from two a hull a step to one a step; the
  answers are the same to the bit (the quick scripted run unchanged). A resting boat over 300 m from the camera is
  ridden every fourth step (`BoatAfloat.RidesNear`, `FarRidesEvery`). Not done, because it moves the answers: the single
  point as a Burst call (Burst's sines differ from Mono's in the last bits, up to 36 microns of height; the quick run's
  number moved, on the branch `task/T85-burst-point`). `node tools/measure/play/stall.mjs` forces a stall and counts the
  next frame's physics steps against the cap.
- **Asked at the step's start (T93):** `HullsAhead` (made by the first hull's `Awake`, `DefaultExecutionOrder(-90)`)
  schedules every hull's sea at the start of each physics step (`HullsAhead.AskEarly`; since R29 `HullsAhead` owns the
  step's state, when the hulls were last asked and the early jobs, reset as each play session begins) and lets the workers start at once
  (`JobHandle.ScheduleBatchedJobs`); the first `Hull.FixedUpdate` of the step only waits (`Hull.SeaWait` in the costs).
  A hull whose places moved in between (laid on the sea, jumped) gets its answers from the sea itself, as `SeaAhead`
  hands over only the same places, so the bits are the same. Five bench views at 2560x1440, three rounds each: the wait
  0.10 to 0.14 ms a frame before, 0.06 to 0.08 after; `Hull.FixedUpdate` 0.36 to 0.48 before, 0.32 to 0.42 after, with
  the scheduling's 0.04 to 0.05 now in `HullsAhead.FixedUpdate` (so the main thread's total for the hulls moved by
  about 0.01 ms: the wait was mostly the scheduling, not the workers).

## Checks

- `node tools/measure/sea/surf.mjs` (Play mode): the game begun wrecked on the starting
  island, then `tools/measure/sea/surf.cs`: the drawn surface (`Editor/SurfCheck.compute`,
  on the graphics card) against `Sea.Sample` at twenty places in the starting
  island's surf, at 1 m and 3 m waves, and how far out the waves break.
  `measure/sea/surf.mjs shots <folder>` takes the views of `tools/views/near/surf-views.txt`.
- `node tools/measure/sea/lagoon.mjs` (Play mode, by the home island): the significant
  height at a 1 m and a 3 m sea at five points across the home lagoon, the
  dock's head, the gap and 200 m outside, and the drawn against the
  floated-on surface there (1 cm); `raft` ties the raft at the dock in a 3 m
  sea for ten minutes (its greatest tilt and heave); `shots <folder>` the
  lagoon from the dock and the reef; `kinds` the share inside and outside
  the reef of an atoll, a cay, a high island and an islet (none for an islet).
- The sea's check, in Play mode: `unity command eval --timeout 300 -- "$(cat ../tools/measure/sea/sea.cs)"`
  prints the waves, the costs and the biggest jolt in the water over ten
  minutes of weather.
- Does a boat float on the drawn water: in Play mode,
  `unity command eval --timeout 300 -- "$(cat ../tools/measure/sea/float.cs)"`.
- The close water's look: `node tools/views/water.mjs <folder> [wind 0-6] [seconds] [views file]`
  shoots the views in `tools/views/near/water-views.txt`, each after the sea has run some
  seconds in it (foam needs the waves to move).
- A flicker in the water: `tools/views/film.mjs` (`../../tools/CLAUDE.md`). Two were
  found this way: the sea flickering at each step of its mesh, and the sail
  changing sides every frame before the wind.
- After changing the sea: `node tools/measure/weather/weather.mjs kept` (out of Play mode)
  writes the Editor's kept answers again; commit them with the change.
