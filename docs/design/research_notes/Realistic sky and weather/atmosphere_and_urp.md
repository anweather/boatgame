# Physically based atmosphere and volumetric clouds in Unity 6 URP (17.x, Render Graph)

Research date: 2026-11-14. Scope: atmosphere models, URP plumbing (Render Graph, history textures, low-res + temporal), open-source URP projects, temporal techniques, performance. Commercial Asset Store packs are out of scope.

## Atmosphere models: which one fits, its parameters, and how to light clouds with it

### Takeaway
Hillaire 2020 (the Unreal Engine sky) is the best fit for a small URP team. It uses four small LUTs, needs no multi-iteration precompute, can rebuild every frame for a moving sun, handles sunset and twilight, and has an MIT-licensed reference implementation with Earth parameters you can copy as they are. Its transmittance LUT gives the sun colour at any altitude, cloud tops included, which is the gold/pink you want at low sun. Its multiple-scattering LUT and sky-view LUT give the cloud ambient. Bruneton is the more expensive, more accurate alternative. Preetham and Hosek-Wilkie are analytic daytime fits and suit sunset/twilight badly.

### Cited Findings
**Hillaire 2020 technique**
- The paper is "A Scalable and Production Ready Sky and Atmosphere Rendering Technique" (Computer Graphics Forum / EGSR 2020). It proposes a set of simple LUTs and parameterisations for the sky and aerial perspective, plus a multiple-scattering method that does not depend on scattering order — [EG Digital Library](https://diglib.eg.org/handle/10.1111/cgf14050)
- The reference repo is the "sky only + path tracer" demo. It compares against Bruneton 2017 and a GPU volumetric path tracer. It is MIT-licensed (Copyright (c) 2020 Epic Games) and the last commit was 2022-09-11, so treat it as finished reference code, not a maintained library. The core shaders are `Resources/RenderSkyRayMarching.hlsl` (LUT building and raymarch), `RenderSkyCommon.hlsl` and `RenderWithLuts.hlsl` — [sebh/UnrealEngineSkyAtmosphere](https://github.com/sebh/UnrealEngineSkyAtmosphere) (files and licence checked through the GitHub API and raw files)
- LUT sizes and formats in the reference code ([Game.cpp](https://github.com/sebh/UnrealEngineSkyAtmosphere/blob/master/Application/Game.cpp), [SkyAtmosphereCommon.h](https://github.com/sebh/UnrealEngineSkyAtmosphere/blob/master/Application/SkyAtmosphereCommon.h), [Game.h](https://github.com/sebh/UnrealEngineSkyAtmosphere/blob/master/Application/Game.h), [RenderSkyRayMarching.hlsl](https://github.com/sebh/UnrealEngineSkyAtmosphere/blob/master/Resources/RenderSkyRayMarching.hlsl)):
  - Transmittance LUT: 256x64, RGBA16F.
  - Multiple-scattering LUT: 32x32 (`MultiScatteringLUTRes = 32`), RGBA16F.
  - Sky-view LUT: 192x108, R11G11B10F.
  - Aerial-perspective ("camera volume") froxels: 32x32x32, scattering in RGBA16F and transmittance in R11G11B10F. The volume has 32 slices (`AP_SLICE_COUNT 32`) at 4 km per slice (`AP_KM_PER_SLICE 4`), so it covers about 128 km, with a squared slice distribution.
- Earth parameters, copied exactly from [SkyAtmosphereCommon.cpp](https://github.com/sebh/UnrealEngineSkyAtmosphere/blob/master/Application/SkyAtmosphereCommon.cpp). All units are km and 1/km.
  - Bottom radius 6360 km. Top radius 6460 km, a 100 km atmosphere.
  - Rayleigh scattering (0.005802, 0.013558, 0.033100), with density exp(-h/8.0 km).
  - Mie scattering 0.003996 (grey), Mie extinction 0.004440 (so absorption is 0.000444), with density exp(-h/1.2 km) and phase g = 0.8.
  - Ozone absorption extinction (0.000650, 0.001881, 0.000085). Its density is a tent: it rises from 10 km to a peak at 25 km and falls to zero at 40 km (layer 0 below 25 km is h/15 - 2/3, layer 1 above it is -h/15 + 8/3).
  - Sun angular radius 0.004675 rad. Ground albedo 0 by default.
- Ozone matters for the sunset look. HDRP 17 added an ozone layer and notes it is "most noticeable when the sun is near the horizon" — [HDRP 17 what's new](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.0/manual/whats-new-17.html)
- Performance from Hillaire's SIGGRAPH 2020 talk, on an NVIDIA GTX 1080: rendering the sky and atmosphere at 720p costs 0.14 ms, for a total of 0.31 ms. The slide also shows "Lut cost = 1.03ms" against a "Mobile" column, which reads as the mobile LUT cost, though the extracted slide text leaves that layout unclear. The talk says the transmittance LUT can go lower-res or use fewer samples on mobile — [Hillaire s2020 slides](https://blog.selfshadow.com/publications/s2020-shading-course/hillaire/s2020_pbs_hillaire_slides.pdf)
- A secondary summary of the talk lists "Transmittance 256x64 0.53 ms, Sky-View 96x50 0.27 ms" and about 1 ms for the whole system on iPhone 6s (Fortnite mobile). These are mobile figures, and this source is not primary — [Notion summary](https://jojo-lyu.notion.site/s2020-Scalable-Atmospheres-in-Unreal-Engine-6cbf50aae15f4701a4c01b589f63c2c1)
- The multiple-scattering LUT stores isotropic multiple scattering as a 2D function of altitude and sun direction. The high-quality build integrates 64 uniform directions. A cheap mode samples only top and bottom and multiplies by 2. Caveats: it diverges slowly as the phase function becomes anisotropic, and hue drifts at very high coloured scattering coefficients — [Hillaire s2020 slides](https://blog.selfshadow.com/publications/s2020-shading-course/hillaire/s2020_pbs_hillaire_slides.pdf)
- The model assumes a perfect terrestrial atmosphere as in Bruneton 2017: Rayleigh scattering, Mie scattering and absorption, and ozone absorption — [Hillaire s2020 slides](https://blog.selfshadow.com/publications/s2020-shading-course/hillaire/s2020_pbs_hillaire_slides.pdf)
- The talk compares cloud temporal strategies: Schneider 2015/2017 updates 1 pixel per 4x4 tile ("16 frame latency but looks full-res"), while Bauer 2019 traces at quarter resolution with TAA upsampling ("instant result but looks blurrier"). The atmosphere is applied to clouds as aerial perspective, and clouds occlude the atmosphere — [Hillaire s2020 slides](https://blog.selfshadow.com/publications/s2020-shading-course/hillaire/s2020_pbs_hillaire_slides.pdf)

**Bruneton**
- Hillaire's talk lists the limitations of Bruneton-style precomputed scattering:
  - Artefacts sometimes appear at the horizon, and they become unavoidable in a thick atmosphere.
  - The high-dimensional scattering LUT is expensive to update and needs N iterations for N scattering orders.
  - Soft volumetric shadows from clouds are not directly supported.
  - Source: [Hillaire s2020 slides](https://blog.selfshadow.com/publications/s2020-shading-course/hillaire/s2020_pbs_hillaire_slides.pdf)
- Bruneton 2017 LUT sizes, as configured in Hillaire's comparison code:
  - Full-precision set: transmittance 256x64, a 4D scattering table of R32 x MU128 x MU_S32 x NU8 (stored as a 3D texture of 256x128x32), and irradiance 64x16.
  - Low set: transmittance 64x16, scattering 16x16x16x4, and irradiance 32x8.
  - Source: [SkyAtmosphereCommon.h](https://github.com/sebh/UnrealEngineSkyAtmosphere/blob/master/Application/SkyAtmosphereCommon.h)
- Bruneton's reference code is BSD-3-Clause, has about 1.08k stars and was last pushed 2025-10-05 — [ebruneton/precomputed_atmospheric_scattering](https://github.com/ebruneton/precomputed_atmospheric_scattering) (GitHub API)

**Analytic models (Preetham 1999, Hosek-Wilkie 2012)**
- Hosek-Wilkie is described as a physically based analytical model of the *daytime* sky — [Sky Dome Appearance Project](https://cgg.mff.cuni.cz/projects/SkylightModelling/)
- Blender closed a report of odd below-horizon colours from the model as a known limitation of a fitted model — [Blender T50458](https://developer.blender.org/T50458)
- Maxon's Redshift docs say the newer PRG Clear Sky model (Wilkie et al., "A Fitted Radiance and Attenuation Model for Realistic Atmospheres") better represents scenes with the sun very near or below the horizon, and that it improves on Hosek-Wilkie — [Redshift Physical Sky](https://help.maxon.net/c4d/2025/en-us/Content/_REDSHIFT_/html/Physical+Sky.html)

**Cloud lighting from the atmosphere (artist model)**
- Nubis colours clouds this way: ambient sky contribution increases with height, direct light is dominated by the sun colour, and the atmosphere occludes clouds over depth. Ambient and direct are summed, then attenuated toward the atmosphere colour by the cloud depth channel. Time of day then updates the colours with nothing baked — [Schneider, SIGGRAPH 2015](https://www.advances.realtimerendering.com/s2015/The%20Real-time%20Volumetric%20Cloudscapes%20of%20Horizon%20-%20Zero%20Dawn%20-%20ARTR.pdf)

### Inferences
- **Sun colour at the cloud.** Sample the transmittance LUT at the cloud sample's radius r = R_ground + altitude and at mu = dot(up, sunDir), then multiply by the sun illuminance. A cumulonimbus anvil at about 10-12 km sees much less atmosphere than the sea-level observer, so it stays gold/pink after the boat's horizon has gone dark. Because the LUT covers 0-100 km altitude, you get this for free; it is the "lit anvil, dark base" look. A per-pixel lookup for the march is cheap, and a coarser option is a per-step lookup only at the start and end of the cloud layer. This approach is my inference; the reference code uses the LUT the same way for terrain and ground.
- **Sky ambient for clouds.** Options from cheapest up:
  - Use the multiple-scattering LUT value at the cloud altitude times the sun illuminance. It is isotropic ambient, as Hillaire uses it.
  - Integrate the sky-view LUT into a tiny SH or a 2-colour (top and bottom) ambient once per frame, as the jiaozi158 clouds package's "dynamic ambient probe" does.
  - Blend toward a darker ambient at the cloud base for the blue-grey underside.
- **Aerial perspective on a distant cumulonimbus** (for example 30-80 km away) is important for the right desaturated blue haze. The 32-slice, 128 km froxel volume covers it. Alternatively, apply aerial perspective once per cloud pixel using the cloud's weighted depth, which is what Nubis's depth channel does.
- **Units.** The game is first-person at sea level, so a camera-space "planet" simplification (camera always at ground level) is acceptable. Keep km units in the shaders to match the parameters above.

### Gaps
- I could not retrieve the EGSR paper PDF (sebh.github.io was over 10 MB; diglib returned 403). So I did not verify its Table of LUT sizes or its per-LUT PC timings beyond the slide figures above.
- I found no direct statement of Preetham's or Hosek-Wilkie's valid sun-elevation range; the "daytime only, poor below horizon" conclusion is indirect.
- I did not find a maintained, standalone Unity URP port of Hillaire's method other than jiaozi158's PB Sky, which is a port of HDRP's sky (see below). Shadertoy ports exist, but I did not check their licences, and Shadertoy's default licence is CC BY-NC-SA unless the author states otherwise. Verify before copying.

## Unity 6 URP specifics: built-in support, Render Graph plumbing, history, reflection/ambient

### Takeaway
URP 17 ships no physically based sky and no volumetric clouds. As of February 2026, Unity lists "physical sky and dynamic sky manager" as planned for URP, with no date, and URP volumetric clouds are still only "under consideration". You build it yourself with a ScriptableRendererFeature. In Unity 6 the pass implements `RecordRenderGraph`, allocates the low-res cloud target, and keeps per-camera history with the `CameraHistoryItem` API. You can also hold persistent RTHandles yourself and import them with `renderGraph.ImportTexture`.

### Cited Findings
**Built-in status**
- Unity's 2026 render-pipelines strategy post (Oliver Schnabel, Unity, 2026-02-23) lists "physical sky and dynamic sky manager" among planned URP visual features. It says "no new features are planned for HDRP" and that unification work makes it easier to bring HDRP learnings into URP over time. The first page of the thread says nothing about URP volumetric clouds — [Render Pipelines strategy for 2026](https://discussions.unity.com/t/render-pipelines-strategy-for-2026/1710004)
- A Unity Discussions thread says URP volumetric clouds sit "Under Consideration" on the roadmap, alongside ray tracing, SSR and blob shadows. A Unity reply confirms they are still under consideration. The thread date is not visible in my results — [Ray Tracing in URP and Volumetric Clouds](https://discussions.unity.com/t/ray-tracing-in-urp-and-volumetric-clouds/1617180)
- The Unity roadmap card "Sky: atmospheric scattering and ozone simulation" exists, with Unity's standard "not committing to deliver" caveat — [Unity roadmap card](https://activation.unity3d.com/roadmap/2542-sky-atmospheric-scattering-and-ozone-simulation)
- HDRP 17 has both features:
  - Its PBR sky multiscattering was optimised by removing precomputation steps, so sky settings can update every frame.
  - Ozone and aerial perspective (on distant mountains and clouds) were added, and planet settings were unified in the Visual Environment override.
  - Clouds are no longer clipped by the far plane.
  - Source: [HDRP 17 what's new](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.0/manual/whats-new-17.html)
  - None of this is in URP.

**Camera history API (Render Graph)**
- URP 17 added camera history: per-camera colour and depth textures from earlier frames, which custom passes can read and to which you can add your own textures — [URP what's new](https://docs.unity3d.com/6000.1/Documentation/Manual/urp/whats-new/urp-whats-new.html)
- To add your own history texture ([Add textures to camera history](https://docs.unity.com/en-us/engine/current/manual/render-pipelines/universal-render-pipeline/customizing-urp/render-graph/frame-data/add-textures-to-camera-history), [old URL](https://docs.unity3d.com/Manual/urp/render-graph-add-textures-to-camera-history.html)):
  1. Derive from `CameraHistoryItem`. In `OnCreate(BufferedRTHandleSystem owner, uint typeId)`, call `base.OnCreate` first, then `m_Id = MakeId(0)`.
  2. Allocate with `AllocHistoryFrameRT(m_Id, 2, ref desc, name)`, giving a current and a previous texture. Read them with `GetCurrentFrameRT(m_Id)` and `GetPreviousFrameRT(m_Id)`.
  3. Release with `ReleaseHistoryFrameRT` in `Reset()`. Reallocate when the descriptor changes; the doc compares a `Hash128` of the descriptor.
  4. In `RecordRenderGraph`, call `cameraData.historyManager.RequestAccess<T>()`, then `GetHistoryForWrite<T>()`, which may return null.
  5. Wrap the texture with `renderGraph.ImportTexture(rtHandle)` and set it as the render attachment.
  - The doc's rule: "You must write to the texture before you read from it."
- Reading previous frames means requesting access and then fetching from `UniversalAdditionalCameraData.history`. The method name differs between versions: the Unity 6.0 docs show `history?.currentTexture(multipassId)`, while the 6.6 docs show `GetPreviousTexture(0)`. Check your exact 6000.3 API — [Get previous frames (6.0)](https://docs.unity3d.com/ja/6000.0/Manual/urp/render-graph-get-previous-frames.html), [6.6](https://docs.unity3d.com/Manual/urp/render-graph-get-previous-frames.html)
- Render Graph forbids using one TextureHandle as both input and output attachment in a single pass, so temporal accumulation needs ping-pong or a copy to an intermediate texture — [Screen Space Outlines / TAA write-up](https://emmyvoita.github.io/posts/Unity-URP-Screen-Space-Outlines)

**How a working Unity 6 URP clouds feature does it** (jiaozi158 `VolumetricCloudsURP.cs`, about 2000 lines, read from source)
- Render Graph support: the code has `#if UNITY_6000_0_OR_NEWER` paths and `RecordRenderGraph` overrides for three passes (clouds, ambient probe, shadows). It keeps persistent `RTHandle`s, reallocated with `RenderingUtils.ReAllocateHandleIfNeeded`, for cloud lighting, cloud depth, history and accumulation. They are imported per frame with `renderGraph.ImportTexture`, and some history uses `UniversalRenderer.CreateRenderGraphTexture`. The older `ReAllocateIfNeeded` is kept for pre-Unity 6 builds — [VolumetricCloudsURP.cs](https://github.com/jiaozi158/UnityVolumetricCloudsURP/blob/main/Assets/VolumetricClouds/VolumetricCloudsURP.cs)
- Settings and pass scheduling — [same file](https://github.com/jiaozi158/UnityVolumetricCloudsURP/blob/main/Assets/VolumetricClouds/VolumetricCloudsURP.cs):
  - Resolution scale ranges 0.25-1.0, default 0.5.
  - The bilateral-upscale keyword is enabled when the scale is below 1.
  - Temporal accumulation runs when `temporalAccumulationFactor >= 0.01`.
  - The ambient-probe pass runs at `BeforeRenderingTransparents - 1`.
  - Reflection-probe cameras (`CameraType.Reflection`) are detected and skip the dynamic ambient pass.

**Feeding reflection and ambient**
- jiaozi158's PB Sky URP calls `DynamicGI.UpdateEnvironment()` to update the ambient probe. It runs an `AmbientProbePass` each frame for non-reflection cameras when sky ambient mode is Dynamic and `RenderSettings.skybox` is set — [PhysicallyBasedSkyURP.cs](https://github.com/jiaozi158/UnityPhysicallyBasedSkyURP/blob/main/Runtime/PhysicallyBasedSkyURP.cs)
- The clouds feature reads `RenderSettings.ambientProbe` (SphericalHarmonicsL2) for its static ambient mode — [VolumetricCloudsURP.cs](https://github.com/jiaozi158/UnityVolumetricCloudsURP/blob/main/Assets/VolumetricClouds/VolumetricCloudsURP.cs)

### Inferences
- Suggested pass layout for this game, all in one ScriptableRendererFeature:
  1. **LUT passes**: transmittance (256x64) and multi-scatter (32x32) rebuild only when the sun or atmosphere parameters change. Sky-view (192x108) runs per frame. Use compute or a fullscreen raster blit; both are allowed in Render Graph via `AddComputePass` and `AddRasterRenderPass`.
  2. **Cloud trace**: render into a ¼-res texture (½ width x ½ height), or 1/16 of the pixels per frame Nubis-style. Output RGB in-scatter plus transmittance A, and a cloud depth for reprojection.
  3. **Temporal resolve**: reproject the previous history using the previous frame's view-projection, since clouds are at "infinity" relative to the boat. Blend, clamp and write the new history (ping-pong).
  4. **Upsample and composite**: blend at full res after opaques and before transparents, depth-tested against `_CameraDepthTexture`, so the boat, sails and sea occlude clouds. Run it before the sea's transparent pass if the sea is transparent.
  5. Draw the sky itself from the sky-view LUT in the skybox material, or in the composite pass where depth equals the far plane.
- Because clouds are mostly sky-only (far plane), reprojection is mostly rotational. For pixels with no opaque geometry, reproject with `prevViewProj * worldDir` and the camera position ignored. The rocking boat is then handled exactly, without per-pixel camera motion vectors. Only the near geometry edge (masts, sails) needs depth-aware upsampling.
- **Reflection probe for the sea.** Rendering the full temporal cloud pipeline into a realtime reflection probe is costly. History is per camera, and the 6 probe faces each lack a stable history. Skip temporal for `CameraType.Reflection`, as jiaozi158 does. Instead, either render the probe with a cheap low-step cloud pass, or build a low-res sky + cloud cubemap or panorama yourself every N frames (for example from the sky-view LUT plus a cheap cloud layer) and assign it as the custom reflection. Then call `DynamicGI.UpdateEnvironment()` (or compute SH from it) for ambient.

### Gaps
- I did not confirm whether URP 17's camera history works for reflection-probe cameras or Scene view cameras.
- I did not verify the exact 6000.3 previous-frame accessor name, which differs between the 6.0 and 6.6 docs.
- I did not look up the Unity docs for `ReflectionProbe.RenderProbe` / `RenderSettings.customReflectionTexture` on Unity 6 URP. Their exact behaviour with a URP custom sky is unverified here.
- I found no Unity statement on whether the planned URP "physical sky" will include clouds or arrive within the Unity 6.x cycle.

## Open-source URP volumetric cloud and atmosphere projects for Unity 6

### Takeaway
jiaozi158's two MIT packages are the closest off-the-shelf fit. Volumetric Clouds URP and Physically Based Sky URP are both ports of HDRP's systems, and both have Unity 6 Render Graph code paths. They have been quiet since May 2025, though, with open issues. Use them as working references or a starting point, not as maintained dependencies.

### Cited Findings
- **UnityVolumetricCloudsURP (jiaozi158)** — [GitHub](https://github.com/jiaozi158/UnityVolumetricCloudsURP)
  - Licence and status: MIT, 531 stars, 17 open issues, 3 open PRs. Last commit 2025-05-16 (GitHub API).
  - Origin and requirements: rendering is "ported from HDRP". It needs Unity 2022.2 / URP 14 or above and SM 3.5 or above.
  - Limitations: no orthographic cameras, cloud shadows override the main light's cookie, and custom cloud maps are a work in progress.
  - Planet radius and centre need the PB Sky package.
  - Shaders include `VolumetricCloudsUpscale.hlsl` and `VolumetricCloudsShadows.hlsl`.
  - The code has Unity 6 `RecordRenderGraph` paths (see above).
- **UnityPhysicallyBasedSkyURP (jiaozi158)** — [GitHub](https://github.com/jiaozi158/UnityPhysicallyBasedSkyURP)
  - Licence and status: MIT, 161 stars. Last commit 2025-05-16.
  - Features: physically based sky, atmospheric scattering, height fog, dynamic sky reflection, and dynamic ambient (PB Sky only).
  - Requirements: Unity 2022.3 / URP 14 or above. Perspective cameras only.
  - Setup: add the renderer feature, then the Visual Environment, Physically Based Sky and Fog volume overrides. The README suggests Sun Intensity of about 3 and Exposure 0.
  - The source has `SkyViewLUTPass`, an atmospheric scattering pass, an ozone layer (start, width, extinction), a half-resolution LUT quality option and `RecordRenderGraph` overrides — [PhysicallyBasedSkyURP.cs](https://github.com/jiaozi158/UnityPhysicallyBasedSkyURP/blob/main/Runtime/PhysicallyBasedSkyURP.cs)
- **Reference only**: Hillaire's DX11 demo is MIT and Bruneton's code is BSD-3, as above. Neither is Unity code.

### Inferences
- HDRP's PB sky is the lineage of jiaozi158's sky, and HDRP 17 adopted sky-view-style optimisations. Porting only Hillaire's four LUTs yourself (a few hundred lines of HLSL from sebh's `RenderSkyRayMarching.hlsl`) may be smaller and easier to own than adopting the whole HDRP-port package, which is about 2300 lines of feature C# plus its volume framework. That fits the project's "copy what's good" stance.
- MIT licensing on both jiaozi158 repos allows copying parts with attribution.

### Gaps
- I did not check the other projects named in the brief: Fewes' work, other "Unity-URP-Volumetric-Clouds" repos, or other "PhysicallyBasedSky URP" ports. I ran out of my tool-call budget, so their licences, maintenance and Render Graph status are unknown.
- I did not verify that jiaozi158's packages compile cleanly on 6000.3 specifically. The repos show no Unity 6.3-specific notes, and open issues may cover breakages.

## Temporal techniques in practice: jitter, reprojection, history rejection

### Takeaway
The proven recipe is Nubis's: a quarter-res buffer that updates 1 of every 16 pixels per 4x4 block each frame, with reprojection elsewhere. That took Nubis from about 20 ms to about 2 ms on PS4. The alternative is quarter-res tracing every frame with TAA-style accumulation, which gives an instant result but looks blurrier. Use blue-noise ray-start jitter instead of white noise, but note that NVIDIA's STBN SDK has a Non-Commercial licence on its sample code.

### Cited Findings
- **Nubis (Horizon Zero Dawn, Schneider and Vos)** — [Schneider, SIGGRAPH 2015](https://www.advances.realtimerendering.com/s2015/The%20Real-time%20Volumetric%20Cloudscapes%20of%20Horizon%20-%20Zero%20Dawn%20-%20ARTR.pdf):
  - The unoptimised approach cost "around 20 milliseconds".
  - "Every frame we could use a quarter res buffer to update 1 out of 16 pixels for each 4x4 pixel block within our final image. We reproject the previous frame…" Where reprojection fails, as at screen edges, they substitute a low-res buffer result. This made the shader "10x faster or more", for a target of about 2 ms.
  - The march takes 64-128 potential samples, with 6 light samples per step in a cone toward the sun; the last sample is far away, to catch distant-cloud shadows.
  - It takes cheap large steps until it hits a cloud, then steps back once and switches to full detail. It exits early when alpha reaches 1.
  - Switching the light samples to the cheap shader once alpha passes 0.3 made it about 2x faster.
  - Lighting is Beer's law with Henyey-Greenstein, plus a view-dependent "powder" term.
- The Guerrilla page states the target GPU budget of 2 ms on PS4 — [Guerrilla Games](https://www.guerrilla-games.com/read/the-real-time-volumetric-cloudscapes-of-horizon-zero-dawn)
- Hillaire compares the trade-off: 1 pixel per 4x4 tile has 16-frame latency but looks full-res, while quarter-res tracing with TAA upsampling (Bauer 2019) gives an instant result but is blurrier — [Hillaire s2020 slides](https://blog.selfshadow.com/publications/s2020-shading-course/hillaire/s2020_pbs_hillaire_slides.pdf)
- **NVIDIA STBN** — [NVIDIA-RTX/STBN](https://github.com/NVIDIA-RTX/STBN), [License.txt](https://github.com/NVIDIA-RTX/STBN/blob/main/License.txt):
  - The repo contains pregenerated textures (`Assets/STBN.zip`) and generator code. It was last pushed 2025-02-05.
  - `License.txt` begins with an "NVIDIA Source Code License for Spatiotemporal Blue Noise Texture Generation" marked **Non-Commercial Use**, meaning "research or evaluation purposes only". It is followed by a separate "Commercial Use License" section, the NVIDIA RTX SDKs licence. GitHub reports the licence as "Other".
  - Background: [NVIDIA blog part 1](https://developer.nvidia.com/blog/rendering-in-real-time-with-spatiotemporal-blue-noise-textures-part-1), [EGSR 2022 paper](https://research.nvidia.com/publication/2022-07_spatiotemporal-blue-noise-masks), [arXiv 2112.09629](https://arxiv.org/abs/2112.09629)
- **jiaozi158's clouds** expose a temporal accumulation factor and a bilateral upscale mode. The upscale tooltip says it "blurs the cloud details but reduces the noise that may appear at lower clouds resolutions" — [VolumetricCloudsURP.cs](https://github.com/jiaozi158/UnityVolumetricCloudsURP/blob/main/Assets/VolumetricClouds/VolumetricCloudsURP.cs)

### Inferences
- **D2 "no chance" check.** Blue-noise or Bayer jitter is a deterministic rendering pattern (a fixed texture indexed by pixel and frame), not gameplay randomness, so it does not conflict with D2. The current white-noise jitter could simply be swapped for a fixed blue-noise texture plus a golden-ratio frame offset, or for a 4x4 Bayer ordering of which pixel updates.
- **Licence choice for blue noise.** STBN's non-commercial source terms make shipping it awkward. Read the full licence or get legal advice before shipping it. Christoph Peters' free blue-noise textures, or generating your own, are the usual alternatives; I did not verify their licences here. A 4x4 Bayer pixel-update order needs no texture at all.
- **History rejection for a rocking boat and moving clouds.**
  - Because cloud reprojection is rotation-only (sky at infinity), camera rocking is handled exactly by the previous view-projection.
  - The remaining error sources are cloud motion (wind advection) and lighting change (sun moving).
  - Clamp the reprojected history to the min/max neighbourhood of the current low-res samples, as in TAA. Use variance clipping, and re-fetch fully off-screen pixels from the low-res buffer as Nubis does.
  - For sky pixels newly uncovered behind the mast or sails, depth tells you there was opaque geometry last frame, so take the current sample.
- **Mode choice.** With a slow wind and a distant cumulonimbus, 16-frame latency is barely visible, so the Nubis 1-in-16 scheme gives the best cost. If fast cloud scrolling smears, fall back to quarter-res every frame with accumulation.

### Gaps
- I did not check Nubis 2017/2023 (Nubis Cubed) changes to the reprojection scheme.
- I did not establish the precise terms of the STBN "Commercial Use License" section for the textures.

## Performance figures on mid-range PC GPUs

### Takeaway
Atmosphere cost is negligible: about 0.3 ms total on a GTX 1080 at 720p in Hillaire's figures. Clouds dominate. Nubis's published budget is about 2 ms on a base PS4 after 1/16 reprojection, down from about 20 ms brute force, and a PS4 is far weaker than a current mid-range PC GPU. I found no published Unity URP-specific timings.

### Cited Findings
- Hillaire's sky and atmosphere on an NVIDIA GTX 1080: 0.14 ms to render at 720p, 0.31 ms total — [Hillaire s2020 slides](https://blog.selfshadow.com/publications/s2020-shading-course/hillaire/s2020_pbs_hillaire_slides.pdf)
- A secondary summary gives about 1 ms for the whole atmosphere system on iPhone 6s (Fortnite) — [Notion summary](https://jojo-lyu.notion.site/s2020-Scalable-Atmospheres-in-Unreal-Engine-6cbf50aae15f4701a4c01b589f63c2c1)
- Nubis clouds cost about 2 ms on PS4 with 1-in-16 reprojection and about 20 ms without it — [Schneider, SIGGRAPH 2015](https://www.advances.realtimerendering.com/s2015/The%20Real-time%20Volumetric%20Cloudscapes%20of%20Horizon%20-%20Zero%20Dawn%20-%20ARTR.pdf); [Guerrilla Games](https://www.guerrilla-games.com/read/the-real-time-volumetric-cloudscapes-of-horizon-zero-dawn)
- Hillaire's scalability slide marks clouds as available on XB1/PS4 and up, and not reasonably achievable on mobile — [Hillaire s2020 slides](https://blog.selfshadow.com/publications/s2020-shading-course/hillaire/s2020_pbs_hillaire_slides.pdf)

### Inferences
- A full-res per-pixel raymarch inside a skybox shader, as the current approach does, is roughly the "20 ms class" Nubis started from. Moving to ¼-res, or to 1/16 updates with reprojection, should cut cloud cost by an order of magnitude. The 10x figure comes from Nubis and is not measured in Unity.
- Measure in-game with the Unity Profiler or the GPU frame debugger. The repo already has probe tooling (`PolarProbe`, `tools/shots.sh`), which could be extended with a GPU-time probe.

### Gaps
- I found no published GPU timings for jiaozi158's URP clouds or PB sky, and no Unity URP volumetric-cloud benchmarks on mid-range GPUs (for example RTX 3060 or RX 6600).
- I could not access the EGSR paper's per-LUT PC timing table.
