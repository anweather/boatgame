# Better water, and 60 frames a second

2026-11-14. Desk research, with the project's own code and settings read from disk. Nothing here was
measured in Unity: the Editor was in use. Costs marked "counted" are worked out from the code; costs
marked "from others" are other people's measurements on other hardware.

## The short answer

- **Water:** the small waves are what look bad, and the cause is how they are made: a still picture
  of ripples, slid across the sea in layers. Shipped oceans make the small waves the way the sea
  does, as hundreds of waves each moving at its own speed (an FFT), and light them by how rough the
  water is rather than by one bent normal. Do that for the small waves only, and keep the wave bank
  (D12) for the big ones that boats float on.
- **60 fps:** it has never been measured, so the first job is a frame-time readout and a build. From
  the code, the clouds are the likeliest to be the most expensive thing on the GPU by far, and the
  buoyancy the most expensive on the CPU. Both have known cures.

## Why the close water looks wrong

What the sea's shader does now (`Sea.shader`, `Sea.Detail`):

1. The big waves are the wave bank: 64 Gerstner waves, moved in the vertex shader. These are right.
2. The small waves are one 256-texel picture of 56 sine waves, laid at three sizes and five turns,
   each layer sliding at its own speed. A sliding picture never changes shape: real ripples of
   different lengths run at different speeds, so their pattern is always re-forming. The eye reads
   the difference as "texture", not water.
3. The light is worked out from one normal per pixel. Where the ripples are smaller than a pixel
   the normal is an average, so the far water is a smooth mirror with a guessed-at glitter added
   (`shine`, `rough`). Near, each pixel is either sky-bright or water-dark: the marbled look.
4. Foam is a threshold on the ripples' heights: blobs with hard edges, no trails.

## What shipped oceans do

- **Tessendorf's FFT** is the standard: Sea of Thieves' ocean "is an implementation of the FFT
  technique described in [Tessendorf 2001]"
  ([Ang et al., SIGGRAPH 2018](https://history.siggraph.org/wp-content/uploads/2022/09/2018-Talks-Ang_The-Technical-Art-of-Sea-of-Thieves.pdf)).
  A grid of waves (say 256 by 256) is summed every frame; each wave turns at its own speed.
- **Cascades** stop it tiling: several grids at different sizes (for example 5 m, 37 m, 250 m)
  layered, so no one repeat shows
  ([GodotOceanWaves](https://awesome.ecosyste.ms/projects/github.com%2F2retr0%2Fgodotoceanwaves),
  [Vincevičius, Unity](https://80.lv/articles/real-time-physically-accurate-ocean-surface-simulation-in-unity)).
- **Foam from the Jacobian, kept over time:** where the surface folds, foam is added to a texture
  and fades slowly, so foam lies in trails behind the crests that made it
  ([Roblox write-up citing Sea of Thieves](https://devforum.roblox.com/t/fft-phillips-ocean/2950964),
  [Pham 2025](https://phuongpham7112.github.io/2025/09/10/ocean-simulation)).
- **Light by roughness:** the Atlas talk's model (GGX microfacets) is the one the open projects
  copy; the roughness of a pixel comes from the slopes of all the waves too small to see in it.
  The real sea's slope statistics are Cox and Munk's
  ([Ocean Optics Web Book](https://oceanopticsbook.info/view/surfaces/cox-munk-sea-surface-slope-statistics)),
  which the shader already uses for how steep the ripples are.
- **Cost, from others:** a Unity GPU FFT with 3 cascades of 256 texels took 1.65 ms on an RTX 4070
  ([Vincevičius](https://80.lv/articles/real-time-physically-accurate-ocean-surface-simulation-in-unity)).
  That is an unoptimised hobby project on a fast card: a number to beat, and a warning for slower ones.
- **In Unity:** Unity's own water system is HDRP only. For URP there is no built-in ocean; open
  FFT projects exist ([kacper119p/OceanFFT](https://mygithub.oilgas.workers.dev/kacper119p/OceanFFT):
  URP, compute shaders, JONSWAP spectrum). The decision to build in-house (D1, the sky report)
  stands: these are references to read, not dependencies.

## What I'd do for the water, in order

1. **Light the water by roughness (no new simulation).** Keep the ripples as they are for now.
   Store, beside the ripple picture, how much slope each blurred copy of it has lost (one number a
   mip level), and feed it to a GGX highlight and to the sky's reflection as roughness. Use the
   rough-surface Fresnel (a rough sea reflects less at a glancing angle than a mirror does). This
   removes the marbling and gives a true glitter path, and is a day's work. It should come first
   because every later step needs it.
2. **Small waves from an FFT, as a second bank.** Two or three cascades (about 4 m, 20 m, 90 m
   tiles) of 128 or 256 texels, run on the GPU each frame: height, slopes and the Jacobian. Each
   wave keeps a fixed phase from the seed and takes its height from the wind, exactly as the wave
   bank does (D12), so the wind can change without a jump. They are for looks only: boats float on
   the wave bank, so D3 holds. The cascades overlap the bank's short end (under about 6 m), which the
   shader then stops drawing as geometry.
   - A cheaper fallback, if compute shaders are a problem on some target: bake each cascade once as
     a looping film of 32 frames and blend between frames. No cost per frame, about 25 MB, but one
     wind only (it could not follow the weather).
3. **Foam that stays.** A foam texture round the view (the wake's texture already is one): the FFT's
   Jacobian adds to it, it fades over tens of seconds and drifts with the surface. Whitecaps become
   trails; the hand-made lace and patches go.
4. **Light in the water.** The green glow through a wave's thin crest toward a low sun, scaled by
   the wave's height and the view (Sea of Thieves' look); and the bed's rippling light in the
   shallows, from the same small waves.
5. **Reflections of things.** The sea reflects only the sky now. A short screen-space march in the
   sea's shader would put the island, the palms and the boat in the water near them.

Steps 1 and 3 are cheap and safe. Step 2 is the big change in look and the one with a GPU cost.

## 60 frames a second

A frame is 16.7 ms. A workable split: CPU main thread under 8 ms (so the GPU is never waiting),
GPU under 13 ms (headroom for a slower card).

### What the code says each part costs (counted, not measured)

| Part | What it does a frame | Verdict |
|---|---|---|
| Clouds (`CloudFeature`, `SkyCommon.hlsl`) | Half resolution; each pixel marches up to 220 steps; each step reads about ten textures and marches 3 to 6 more toward the sun | **Likely the biggest GPU cost by far.** Others measured half-res at 8 steps at 7.5 ms on a GTX 1080, and quarter-res at 2.4 ms ([Högfeldt](https://arxiv.org/pdf/1609.05344)); Horizon's ran under 2 ms on a PS4 ([Guerrilla](https://www.guerrilla-games.com/read/nubis-evolved)) |
| Sky (`Sky.shader`) | The air marched per pixel, 24 steps, full resolution | Moderate; can come from a small table instead |
| Sea, vertices | About 154,000 points, each summing 64 waves | Probably fine on a desktop GPU; halve the far mesh if not |
| Sea, pixels | About 24 texture reads a pixel (9 ripple, 5 wake, 3 depth and colour behind, 4 weather, the rest foam and sky) over half the screen | Moderate; several reads can be shared or dropped far off |
| Solid things | Island ground up to 350,000 triangles near, 100 to 240 palms, shadows in 4 cascades of 2048 with soft edges | Moderate; shadow cascades are the dial |
| Wake | A 1024-texel texture stepped up to 3 times | Small |
| Buoyancy (`Hull`, `SeaWaves.Sample`) | 249 hull corners, each 5 passes over 64 waves, 80 times a second | **About 2 ms a physics step for one raft** (6 microseconds a corner was measured at 48 waves). Fine for one boat, not for four |
| Birds (`Birds`) | Every bird of every colony in reach asks where it should be, every frame | Small now (tens to a few hundred birds) |
| Islands | Built on other threads | A hitch only when the meshes are handed over |
| Now and then | The sky's reflection redrawn every 2 s; the ambient light every 5 s; the weather map 16 rows a frame | Each is a spike, not a steady cost: these cause stutter |

### What to do, in order

1. **Measure before changing anything.** A readout line of CPU and GPU frame time
   (`FrameTimingManager`), and a Windows build: the Editor's numbers mislead. Decide the machine to
   hit 60 on: which graphics card is the target?
2. **Clouds:** cap the march (far fewer steps with a longer stride far off, and stop early in thick
   cloud), trace at quarter resolution with the history doing the rest, and skip pixels the sea or
   an island covers. This is where most of the GPU time is likely to be won.
3. **Buoyancy:** move the sampling to a Burst job (the maths is already plain arithmetic), and
   sample fewer points for hulls far from the view. Physics at 50 a second instead of 80 is a
   further third off, if the boats still feel right.
4. **The spikes:** spread the reflection redraw over six frames (a face a frame) and the ambient
   update likewise.
5. **Shadows:** two cascades, not four, with the sea not receiving beyond the first.
6. **Then the sea's pixels and the island's triangles,** if the measurements say so.

Any water work in the list above has to be paid for out of what the clouds give back: the FFT
cascades are about 1 to 2 ms on a fast card.

## Measured (2026-11-15)

A Windows build now exists (`Boat > Build Windows`, `tools/build.sh`) with a benchmark of ten fixed
views (`tools/bench.sh`; `FrameMeter`, F3 shows the line in play). At 2560 by 1440 on the RTX 4080
Super (table: `reports/bench-2026-11-15-1440p.csv`):

- **The steady rate is already well over 60:** from 128 fps (fair weather, small cumulus over the
  whole sky: 7.5 ms on the graphics card) to 460 fps (looking down at the water). On the island
  160 fps. The main thread takes 1.6 to 3.5 ms.
- **On the target card** (an RTX 4070 is about 1.6 times slower than this one; a guess from public
  benchmarks, not measured) the worst view would take about 12 ms of the 16.7: inside the target,
  with little to spare. The clouds are the biggest cost, as counted, but not the emergency the
  count suggested.
- **The real fault was a hitch:** an 85 ms frame every 2 seconds, in every view. It was not the
  reflection redraw (the report's guess) but the birds: every 2 s they worked out afresh where every
  island in reach has its roosts. Kept now once worked out; the worst frame is 10 to 16 ms.

So the water plan has room: about 4 ms on this card in the worst view before 60 fps on the target
is at risk, and the cloud cuts would buy more.

## Built so far (2026-11-15)

- Step 1, light by roughness, and step 2, the small waves from an FFT (three squares of 37 m,
  7.3 m and 1.45 m, 256 texels), are built: see D12's "As built". The benchmark shows no
  measurable cost (the old ripple picture's nine reads went; three came).
- Step 3, foam that stays, is built (`SeaFoam`): about 0.2 ms a frame.
- Step 4, the light in the water, is built (no measurable cost).
- Step 5, reflections of things, is built (no measurable cost).
- After all five, the benchmark at 1440p on the RTX 4080 Super is 142 to 377 fps
  (`reports/bench-2026-11-15-1440p-water.csv`): the water work cost nothing overall, because the
  old ripple picture's texture reads went.

## Decided by the designer (2026-11-15)

- **The machine to hold 60 fps on is a tier down from the one this is built on.** That one is an
  RTX 4080 Super with a Ryzen 7 7700X, on a 4K 60 Hz screen. A tier down is taken to mean an
  **RTX 4070 class card** (or a Radeon RX 7800 XT). Agreed: 60 fps at 1440p drawn
  in full on that card, and 4K by drawing at about two thirds and scaling up. The 1.65 ms measured
  by others for three FFT cascades was on exactly that class of card.
- **Realistic water, not stylised:** "more realistic water to set it apart since we did the same
  for the clouds". So step 4 (light in the water) is the physical kind: light absorbed and scattered
  by depth and by what is in the water, not a painted glow.

## Sources

- [The Technical Art of Sea of Thieves (SIGGRAPH 2018)](https://history.siggraph.org/wp-content/uploads/2022/09/2018-Talks-Ang_The-Technical-Art-of-Sea-of-Thieves.pdf)
- [Real-time physically accurate ocean surface simulation in Unity (80.lv)](https://80.lv/articles/real-time-physically-accurate-ocean-surface-simulation-in-unity)
- [GodotOceanWaves](https://awesome.ecosyste.ms/projects/github.com%2F2retr0%2Fgodotoceanwaves)
- [FFT Phillips ocean (Roblox developer forum)](https://devforum.roblox.com/t/fft-phillips-ocean/2950964)
- [Relaxing Ocean Simulation (Pham, 2025)](https://phuongpham7112.github.io/2025/09/10/ocean-simulation)
- [kacper119p/OceanFFT](https://mygithub.oilgas.workers.dev/kacper119p/OceanFFT)
- [Cox-Munk sea surface slope statistics (Ocean Optics Web Book)](https://oceanopticsbook.info/view/surfaces/cox-munk-sea-surface-slope-statistics)
- [Optimisations for Real-Time Volumetric Cloudscapes (Högfeldt)](https://arxiv.org/pdf/1609.05344)
- [Nubis, Evolved (Guerrilla)](https://www.guerrilla-games.com/read/nubis-evolved)
