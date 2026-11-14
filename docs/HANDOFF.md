# Handoff

Where the work stands, for the next session. Updated 2026-11-14.

## Read first

1. `CLAUDE.md` (the rules: no chance D2, no combat D5, few actions D7, glossary words, LF) and
   `unity/CLAUDE.md` (folders, driving the open Editor with the `unity` CLI, tests, probes).
2. `reports/Realistic sky and weather.md`: the research report on clouds, the atmosphere and
   weather, with the five-phase plan this work follows. Its notes are in
   `research_notes/Realistic sky and weather/` (`cloud_rendering_techniques.md` has the Nubis,
   Frostbite and Red Dead formulas).
3. `docs/adr/0010-weather-is-regional-cells.md` (the weather, and phases 1 and 2), and
   `docs/adr/0009-boats-are-made-of-parts.md`.
4. The cloud code: `unity/Assets/Boat/Shaders/SkyCommon.hlsl` (`Density`, `Clouds`), `Sky.shader`,
   `CloudPass.shader`, `Scripts/Sea/Sky.cs`, `Scripts/Sea/WeatherCells.cs`, `Scripts/Sea/CloudFeature.cs`.

## The project

A co-op exploring and sailing game in Unity 6 URP: build boats, sail them across a seeded sea,
read the weather. The current work is the sky: realistic clouds and regional weather that the
player reads as signs (D2).

## What is built

All on branch `u1-sailing-test` (not merged to `main`).

- Boats from parts (D9: lashing, beams, masts break and mend, outrigger canoe), the carved canoe,
  arms in view. Probes: `tools/polar.sh --pair 2 | --outrigger`.
- Weather cells (D10, `WeatherCells`): about 10 cells that build, then storm or dissipate, from
  the seed and the shared clock; baked every 0.5 s into a regional texture round the camera
  (r humidity, g tower height, b storm, a grey sheet); the local weather sets the sea's wind.
- **Phase 1, the air (done, looks right):** Hillaire 2020 atmosphere (`Atmosphere.cs`, LUTs made on
  the CPU, sky marched per pixel), sun coloured by the air at each cloud's height, view adjusting
  at dusk, time of day keys `9` `0`. Also fixed: the sea never reflected the live sky (realtime
  probes were off in quality settings; `Sea.shader` lacked Forward+ probe variants).
- **Phase 2, the clouds' own pass (done, works):** `CloudFeature` (URP Render Graph) traces at half
  resolution with a per-frame interleaved-gradient start and resolves into a history reprojected
  by camera rotation, clamped to the neighbourhood; the skybox looks clouds up by direction. Grain
  is gone. Level of detail: steps 25-400 m by distance, a fine 150 m billow octave near, detail
  fading out far, 3 light samples far. GPU cost not measured (the Editor wasn't GPU-bound).
- **Phase 3, the density model (in progress, not right):** commit `fcb6e66` (WIP). The puff map is
  gone. `Density` now: smooth coverage = regional humidity times broad 6 km noise; continuous type
  (0 stratus to 1 cumulus) sets height and profile; 3D noise (Perlin-Worley, 4 km and 1.5 km) times
  the profile, cut at one minus the coverage (Nubis 2017); tops lean downwind; towers and storm
  cores from the regional fields (last change: soft ramps instead of hard steps, never looked at).
  Noise textures are stretched to fill 0..1 (they were bunched low: median 0.2).
  - Better: cumulus overhead are round, 3D, cauliflower-topped, and glow at dusk.
  - Still wrong: towers and storms read as shards, glass slivers or "factory chimneys"; fair
    weather has confetti; overcast regions are crowded puffs, not stratocumulus sheets; bodies are
    too white (phase 4 lighting not started).
  - What was tried and why it failed (so it isn't repeated): a 2D footprint noise as each cloud's
    outline extruded upward made columns and drips; pinning coverage to 1 for tall clouds made
    walls (the weather field's edge extruded); a hard `saturate(x*2.2-0.2)` storm core made
    cylinders and cakes; strong detail erosion after stretching the noise made torn, speckled edges.
  - The last good-looking commit for comparison is `b5054a8` (phase 2, the old puff map).

## Decisions from the user to keep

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

1. Fix phase 3 against the photos. Suggested order: get tall clouds right (one broad, billowing
   cumulonimbus with a flat anvil, not shards), then a real stratocumulus deck type (wide, flat,
   noise stretched sideways for low types, sheets that merge), then remove confetti. Consider
   Nubis 2022 (separate bottom and top type, `saturate(noise - (1 - profile*coverage))`) or HDRP's
   cloud map + LUT layout. Judge each change with screenshots before moving on.
2. Phase 4, lighting: in-scatter probability darkening edges and bases, height-graded ambient,
   dark sea bounce, back-scatter floor, two-octave multi-scatter (report, section on lighting).
3. Raise how much of the map is overcast (`WeatherCells.At`: the background `overcast` term).
4. Phase 5, the weather systems (pressure systems, fronts, convective cells): needs an ADR first.
5. Measure the cloud pass's GPU cost (a GPU timer, or a build).

## How to work here

- The Editor is driven with the `unity` CLI (see `unity/CLAUDE.md`). Tests: `unity command script
  eval --result-only --timeout 300 -- --code "$(cat ../tools/tests.cs)"` (19 pass).
- Screenshots: `tools/shots.sh <folder>` (aboard and overview). For the sky over time the session
  used scratch scripts (now likely gone): set `SeaClock.Source = () => T` and `Sky.Instance.hour`
  in Play mode through `unity command eval`, place `Camera.main` (after `helm.Aboard(false)` and
  disabling `overview` and `HelmHud`), tick a few seconds of evals, then `unity command capture
  --result-only -- game_view --output-path <win path>`. Rebuild those first; they are the only way
  to judge clouds.
- After editing `SkyCommon.hlsl`, force a reimport of `Sky.shader` and `CloudPass.shader`
  (`AssetDatabase.ImportAsset(..., ForceUpdate)`) or captures may show the old shader. Check
  `ShaderUtil.GetShaderMessages` for errors (the console keeps stale ones).
- Values the cloud pass reads must be set as globals: `Sky.cs` sets each through `SetF/SetV/SetT`
  (material and global). A uniform only given a default in a shader's Properties block reads 0 in
  the pass (this hid all sunlight on clouds once).
- Noise scales must divide 120 km (the clouds' wrap) or the drift wrap shows a seam.
- Long inline Python in a bash heredoc can mangle `\n` and apostrophes: write scripts to a file.
- Build the scene only with Play mode stopped. LF line endings (`sed -i 's/\r$//'`).
- Commit only when the user asks; the branch is `u1-sailing-test`.

## Loose ends

- Phase 3 is committed as WIP (`fcb6e66`), not finished; nothing is pushed unless this handoff's
  commit was.
- Screenshots and scratch scripts were in the session's temp scratchpad and may be gone.
- Open question for the user: whether to aim phase 3 straight at the overcast-deck photo before the
  tall clouds.
