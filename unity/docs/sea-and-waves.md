# The sea and its waves

Code in `Assets/Boat/Scripts/Sea/`, shaders in `Assets/Boat/Shaders/`. The
decisions: the sea as one function on a shared clock (D3,
`docs/adr/0003-the-sea-runs-on-a-shared-clock.md`) and a wave set that
remembers the wind (D12, `docs/adr/0012-the-sea-is-a-wave-bank-that-remembers-the-wind.md`).

## The waves

- `SeaWaves`: the sea as one function, a fixed wave set whose heights follow
  the wind's last minutes. Told by `GameClock.Now` (see `game-clock.md`).
  The sea's memory of the wind stays on the game clock, not the weather's
  pace. Check: `tools/sea.cs`.
- `Sea`: the surface. It mixes the wave set's energy; its mesh's place is the
  origin waves are measured from.
  - `Sea.Sample` asks about one place. `Sea.SampleMany` asks about many places
    at once on the worker threads (`SeaSampler`, a Burst job): use it for more
    than a few.
  - `SeaWavesForJobs.cs` holds the jobs' and the surf's Unity maths, apart
    from `SeaWaves.cs`, so the sea builds without Unity (`../../tools/CLAUDE.md`,
    "Without Unity").
- `SmallWaves`: every wave shorter than 3.5 m, three tiling squares summed by
  an FFT on the graphics card each frame (`SmallWaves.compute`), for looks
  only. Check: `tools/small.cs`.
- `SeaFoam`: foam that stays where crests have broken; a square round the view
  that lays foam where the surface folds and lets it fade to lace
  (`SeaFoam.compute`). `tools/foam.cs` prints how much of the sea is white.
- `Wake`: ripples and foam round the view from hulls, oar blades, the sailor
  and `Wake.Splash`, and a white track behind a fast hull; for looks only
  (`Wake.shader`: the ripples' step, and bodies and splashes drawn from above).
- `WindLines`: pale lines in the air round the view that ride the wind, more
  and faster the harder it blows (`WindLine.shader`).
- `Spray`: spray off crests and bows, rain and its sheets round the view
  (`Spray.shader`). From wind level 4 more spray is torn off the crests and
  blown low down the wind and the rain is driven flatter; a burst of spray
  when a sea comes over a deck (`Spray.Awash`).
- Under water: `Underwater` runs `Underwater.shader` and `Underwater.hlsl`
  (the water's colour by the way you look and how deep, and the sun's shafts),
  with bubbles and specks.
- `HullMask.shader` keeps the sea out of open hulls (a stencil).
- `Sea.shader` and `SeaWaves.hlsl` do the same maths as `SeaWaves.cs`.
  `Sea.shader` also shows the village's fires on the water (`_FireAt`, set by
  `Village`) and the first trip's gust as a dark ruffled band (`Squall`, from
  `_SeaSquall`; `../Assets/Boat/Scripts/Land/CLAUDE.md`).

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

## Checks

- `node tools/surf.mjs` (Play mode): the game begun wrecked on the starting
  island, then `tools/surf.cs`: the drawn surface (`Editor/SurfCheck.compute`,
  on the graphics card) against `Sea.Sample` at twenty places in the starting
  island's surf, at 1 m and 3 m waves, and how far out the waves break.
  `surf.mjs shots <folder>` takes the views of `tools/surf-views.txt`.
- `node tools/lagoon.mjs` (Play mode, by the home island): the significant
  height at a 1 m and a 3 m sea at five points across the home lagoon, the
  dock's head, the gap and 200 m outside, and the drawn against the
  floated-on surface there (1 cm); `raft` ties the raft at the dock in a 3 m
  sea for ten minutes (its greatest tilt and heave); `shots <folder>` the
  lagoon from the dock and the reef; `kinds` the share inside and outside
  the reef of an atoll, a cay, a high island and an islet (none for an islet).
- The sea's check, in Play mode: `unity command eval --timeout 300 -- "$(cat ../tools/sea.cs)"`
  prints the waves, the costs and the biggest jolt in the water over ten
  minutes of weather.
- Does a boat float on the drawn water: in Play mode,
  `unity command eval --timeout 300 -- "$(cat ../tools/float.cs)"`.
- The close water's look: `node tools/water.mjs <folder> [wind 0-6] [seconds] [views file]`
  shoots the views in `tools/water-views.txt`, each after the sea has run some
  seconds in it (foam needs the waves to move).
- A flicker in the water: `tools/film.mjs` (`../../tools/CLAUDE.md`). Two were
  found this way: the sea flickering at each step of its mesh, and the sail
  changing sides every frame before the wind.
- After changing the sea: `node tools/weather.mjs kept` (out of Play mode)
  writes the Editor's kept answers again; commit them with the change.
