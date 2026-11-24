# Real-time volumetric cloud rendering techniques (shipped games and engines)

Scope: how the rendering itself works (density model, lighting, ray march, reconstruction, performance). Not commercial Unity assets, not atmosphere LUT models. Primary sources were read as text pulled from the PDF/PPTX slides and speaker notes (downloaded 2026-11-14). Where a slide's formula was an image and could not be extracted, that is listed under Gaps.

Primary sources used:
- [S15] Schneider & Vos, "The Real-time Volumetric Cloudscapes of Horizon Zero Dawn", SIGGRAPH 2015 Advances: https://advances.realtimerendering.com/s2015/The%20Real-time%20Volumetric%20Cloudscapes%20of%20Horizon%20-%20Zero%20Dawn%20-%20ARTR.pdf
- [S17] Schneider, "Nubis: Authoring Real-Time Volumetric Cloudscapes with the Decima Engine", SIGGRAPH 2017 Advances: https://advances.realtimerendering.com/s2017/Nubis%20-%20Authoring%20Realtime%20Volumetric%20Cloudscapes%20with%20the%20Decima%20Engine%20-%20Final%20.pdf
- [S22] Schneider, "Nubis, Evolved: Real-Time Volumetric Clouds for Skies, Environments and VFX", SIGGRAPH 2022 Advances: https://advances.realtimerendering.com/s2022/SIGGRAPH2022-Advances-NubisEvolved-NoVideos.pdf (Guerrilla page: https://www.guerrilla-games.com/read/nubis-evolved)
- [S23] Schneider, "Nubis³ (Nubis Cubed): Methods (and madness) to model and render immersive real-time voxel-based clouds", SIGGRAPH 2023 Advances: https://advances.realtimerendering.com/s2023/Nubis%20Cubed%20(Advances%202023).pdf (Guerrilla page: https://www.guerrilla-games.com/read/nubis-cubed)
- [H16] Hillaire, "Physically Based Sky, Atmosphere and Cloud Rendering in Frostbite", SIGGRAPH 2016 PBS course notes: https://media.contentapi.ea.com/content/dam/eacom/frostbite/files/s2016-pbs-frostbite-sky-clouds-new.pdf
- [H20] Hillaire, "A Scalable and Production Ready Sky and Atmosphere Rendering Technique" / UE sky+clouds, SIGGRAPH 2020 PBS course slides: https://blog.selfshadow.com/publications/s2020-shading-course/hillaire/s2020_pbs_hillaire_slides.pdf
- [B19] Bauer, "Creating the Atmospheric World of Red Dead Redemption 2: A Complete and Integrated Solution", SIGGRAPH 2019 Advances (PPTX with speaker notes): https://advances.realtimerendering.com/s2019/slides_public_release.pptx
- [UE] Epic, Volumetric Cloud component properties: https://dev.epicgames.com/documentation/en-us/unreal-engine/volumetric-cloud-component-properties-in-unreal-engine
- [HDRP] Unity HDRP 17 docs, Volumetric Clouds: https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.0/manual/create-realistic-clouds-volumetric-clouds.html and override reference https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.0/manual/volumetric-clouds-volume-override-reference.html

---

## 1. Guerrilla's Nubis line (2015 to 2023): density model, weather map, lighting, ray march, reprojection, performance

### Takeaway
Nubis builds clouds from a **continuous 2D coverage field times a height profile chosen by a continuous "cloud type" value**, and then **erodes** that envelope with 3D noise through *remap* (not multiply), so clouds read as connected formations that inflate and shrink with coverage rather than as separate blobs. Lighting is an artist-tuned "attenuation" model (Beer plus a softer second Beer for multiple scatter, max of two HG lobes for the silver lining, and an in-scatter or "powder" probability that darkens edges and bases). It only fits the budget because of **temporal reprojection: 1 of 16 pixels in each 4x4 block traced per frame at quarter res**, plus adaptive cheap/expensive stepping, which together took the PS4 cost from ~20-22 ms to ~1.2-2 ms.

### Cited Findings

**Layers, extent, budget (HZD, 2015)**
- HZD clouds rendered in "about 2 milliseconds, takes 20 mb of ram" on PS4, replacing asset-based skies. — [S15](https://advances.realtimerendering.com/s2015/The%20Real-time%20Volumetric%20Cloudscapes%20of%20Horizon%20-%20Zero%20Dawn%20-%20ARTR.pdf)
- Ray marched through a *spherical* atmosphere shell so clouds "properly descend into the horizon"; shrinking the atmosphere radius is used to "force the scale of the scene". Low-altitude volumetric strato-class clouds between **1500 and 4000 m**; alto and cirro clouds above 4000 m are **2D scrolling textures**, not ray-marched. — [S15]
- "We draw the cloudscapes within a **35,000 meter radius** around the player... Starting at a distance of **15,000 meters**... we start transitioning to cumulus clouds at around 50% coverage" so the horizon is always interesting. — [S15]

**Noise textures**
- Shape texture: **128³, 4 channels**: R = Perlin-Worley, GBA = Worley at increasing frequencies. Detail texture: **32³, 3 channels** of Worley at increasing frequencies. Plus a **128², 3-channel curl-noise** 2D texture used to distort the detail noise ("fake fluid motion", turbulence). — [S15]
- Perlin-Worley = inverted Worley fBm used "as an offset to dilate Perlin noise", keeping Perlin's connectedness while adding billows. Formula published in 2017: `perlin_worley = remap(perlin, 1.0 - worley, 1.0, 0.0, 1.0)`. Hillaire's open-source generator: https://github.com/sebh/TileableVolumeNoise. — [S15]; [S17](https://advances.realtimerendering.com/s2017/Nubis%20-%20Authoring%20Realtime%20Volumetric%20Cloudscapes%20with%20the%20Decima%20Engine%20-%20Final%20.pdf)
- Tip: "If you invert the Worley noise at the base of the clouds you get some nice whispy shapes" (wispy bottoms, billowy tops). — [S15]
- 2022/2023 noise: still one **4-channel 128³** texture (uncompressed, 2 bytes/texel, 4.194 MB): low-freq Perlin-Worley, low/med/high-freq Worley, combined into a "wispy" and a "billowy" composite, blended by type: `noise_composite = lerp(wispy_noise, billowy_noise, detail_type)`. — [S22](https://advances.realtimerendering.com/s2022/SIGGRAPH2022-Advances-NubisEvolved-NoVideos.pdf); [S23](https://advances.realtimerendering.com/s2023/Nubis%20Cubed%20(Advances%202023).pdf)

**Density model (2017 formulation)**
- `remap(v, lo, hi, nlo, nhi) = nlo + ((v - lo) / (hi - lo)) * (nhi - nlo)`. Height gradient for stratus: `stratus = remap(height, 0.0, 0.1, 0.0, 1.0) * remap(height, 0.2, 0.3, 1.0, 0.0)`. Other types (stratocumulus, cumulus) shift the in/out points, and **type in [0,1] drives the in/out points** so that type 0 = stratus, 0.5 = stratocumulus, 1 = cumulus. — [S17]
- Base shape: `base_cloud = remap(low_freq_noise, high_freq_noise, 1.0, 0.0, 1.0)`. Remapping is used instead of multiplying because it "prevents a loss of too much density at the core of the base cloud shape". — [S17]
- Coverage as erosion: `cloud_with_coverage = remap(noise, cloud_coverage, 1.0, 0.0, 1.0)`, so clouds "appear to expand or contract over a gradient of coverage values in space" (they "inflate" as coverage rises). — [S17]
- Wind and skew: `p += wind_direction * time_offset; p += height_fraction * wind_direction * 500.0;` In the art-directed version, the noise is animated but the **coverage signal is not**, so formations keep their large shape while detail churns. — [S17]
- Anvil: `coverage = pow(coverage, remap(height, 0.7, 0.8, 1.0, lerp(1.0, 0.5, anvil_bias)));` inflates coverage near the top of the layer, and a wind-vector variation skews anvils. — [S17]
- Rain clouds: "artificially darken the rain clouds by increasing the light absorption where they exist." — [S15]

**Density model (2022 "vertical profile" formulation, HFW)**
- NDF ("Nubis Data Field") 2D map covers **16 km x 16 km**. Vertical-profile NDF channels: Cloud Min Height, Cloud Max Height, Cloud Coverage, Cloud Bottom Type, Cloud Top Type. Height range on the slide is 256 m to 2048 m. **Separate bottom and top type** control base and top shape independently. — [S22]
- `dimensional_profile = vertical_profile * cloud_coverage;` then `cloud_density = saturate(cloud_noise_composite - (1.0 - dimensional_profile));` (a "value erosion": the noise subtracts from the envelope). — [S22]
- Early out: `if (dimensional_profile < density_threshold) return 0.0;` after only 3 texture reads (1 coverage + 2 profile). — [S22]
- A separate **2.5D model** for cirrus/high clouds: `density = ValueRemap(type, 0.5, 1.0, ValueRemap(type, 0.0, 0.5, cr_streaky, cr_wispy), cr_round); density = pow(density, 1.0 - ValueRemap(coverage, 0.0, 1.0, -0.9, 0.9)); density *= ValueRemap(pow(coverage, 3.0), 0.0, 0.5, 0.0, 1.0);` — [S22]

**Weather or cloud map**
- HZD 2015 weather map: **R = coverage, G = precipitation, B = cloud type**. Precipitation transitions the map "to cumulonimbus clouds at 70% coverage". — [S15]
- 2017 cloud map: an RGB buffer covering "about 100 square kilometers". **R and G = coverage** (R built from Perlin for *connected* formations, G from Perlin-Worley for "more isolated island like shapes with connective tissue"), **B = type** (0 stratus, 0.5 stratocumulus, 1 cumulus). Recipe: a **low-frequency noise** modulates coverage "to simulate those large regions where air masses overlap", composited with several higher-frequency noises for individual cloud footprints; another low-frequency noise drives type. — [S17]
- Art direction: weather states blend over **10-30 s** with a lerp; "I want a hole right here" was done by painting black on the cloud map. HZD had 10 regional zones plus 70 local zones. — [S17]

**Lighting model**
- 2015: Beer's law + HG + "powder sugar" effect (dark edges facing the light, view-dependent, strongest when looking away from the sun) + extra absorption for rain clouds. — [S15]
- 2017 phase: `Energy = max(HG(cos, eccentricity), silver_intensity * HG(cos, 0.99 - silver_spread))` with base eccentricity **0.6**. The second lobe gives a controllable silver lining near the sun without darkening clouds 90° from the sun. — [S17]
- 2017 multiple-scatter stand-in: `Energy = max(exp(-density_along_light_ray), exp(-density_along_light_ray * 0.25) * 0.7)`, ramped down as the view-light angle decreases. (This is close to the developer's current max(exp(-d), 0.65*exp(-0.22d)).) — [S17]
- 2017 in-scatter probability (replaces 2015 powder): `depth_probability = 0.05 + pow(lodded_density, remap(height, 0.3, 0.85, 0.5, 2.0)); vertical_probability = pow(remap(height, 0.07, 0.14, 0.1, 1.0), 0.8); in_scatter_probability = depth_probability * vertical_probability;` where `lodded_density` is a low-LOD density sample around the point. It darkens edges (less material around to scatter in) **and cloud bottoms** (no strong scattering source below). — [S17]
- "We do not clamp any values in our lighting model" (HDR). — [S17]
- 2022 model: `Light Energy = Direct Scattering + Ambient Scattering`; `Direct = (Transmittance * PrimaryPhase) + (MultipleScattering * SecondaryPhase)`. Multiple-scatter volume: `ms_volume = Remap(dimensional_profile * step_size, 0.1, 1.0, 0.0, 1.0) * pow(cloud_coverage * cloud_type, 0.25); ms_volume *= pow(attenuated_light, cMultipleScatteringDepthPower); ms_volume *= pow(height_fraction, cMultipleScatteringHeightPower);` — [S22]
- 2022 ambient: `ambient_scattering = pow(1.0 - dimensional_profile, 0.5);` i.e. ambient strongest at the envelope's edge and weak deep inside. Voxel version (2023) multiplies by `exp(-summed_ambient_density)` from precomputed summed density. — [S22]; [S23]
- 2022 integration: `light_absorption += sampled_density * (1.0 - light_absorption); light_intensity += light_energy * sampled_density * (1.0 - light_absorption); color = direct_intensity * sun_color + amb_intensity * amb_color; alpha = light_absorption;` — [S22]
- Colour model (2015): ambient sky contribution increases with height, direct light dominated by sun colour, atmosphere occludes clouds with depth; ambient + direct then blended to atmosphere colour by depth. — [S15]
- Superstorm (HFW, 2022): optical-depth scale shown as T = e^-5d, e^-10d, e^-20d; ambient settings blended to a separate "superstorm" set inside the storm radius; internal lightning glow `potential_energy = pow(1 - d1/radius, 12); glow = potential_energy * height_gradient * (1 - saturate(fine_density * 5))`. Anvil built from a cirrus NDF centred on the storm. — [S22]

**Light samples**
- HZD: **6 light samples in a cone toward the sun**; the cone "smooths the banding" and blends in neighbouring density (a cheap ambient effect). **The last sample is placed far away** to catch shadows from distant clouds. Light samples switch to the cheap (low-detail) density once view-ray alpha reaches **0.3**, which made the shader **2x faster**. — [S15]
- 2017: **5 cone samples**, lowering the LOD per sample. — [S17]
- PS4 vs PS5 (HFW, 2022): light-ray samples **6 (PS4) vs 10 (PS5)**; view-ray samples **60-90 (PS4) vs 96-180 (PS5)**; max resolution **960x540 (PS4) vs 1920x1080 (PS5)**; noise MIP level 1 vs 0; blur scale 2x vs 1x; budget **<= 4 ms (PS4) vs <= 2-3 ms (PS5)** for the superstorm VFX case. — [S22]

**Ray march and step sizes**
- HZD: "an initial potential **64 samples** and end with a potential **128** at the horizon". Cheap (low-frequency-only) samples at a large step until density > 0, then **step back one step** and switch to full-detail small steps; after several consecutive zero samples go back to cheap; stop when alpha reaches 1. — [S15]
- 2017: **54 to 96 samples** depending on view elevation; switch back to cheap after **10 zero-density samples**. — [S17]
- 2022 distance-based step: `step_size = 3.0 + (60.0 * distance_from_camera) / 16384.0` (metres; 3 m near, ~63 m at 16 km). — [S22]
- 2023 voxel/SDF step: `adaptive_step_size = max(1.0, sqrt(distance_from_camera) * 0.08); step_size = max(sdf_cloud_distance, adaptive_step_size) + jitter_offset;` with `jitter_offset = distance_from_camera < 250 ? animated_hash : static_hash`. — [S23]

**Temporal reprojection and post**
- "Every frame we could use a quarter res buffer to update **1 out of 16 pixels for each 4x4** pixel block... We reproject the previous frame... where we could not reproject, like the edge of the screen, we substitute the result from one of the low res buffers." This made the shader "**10x faster or more**" and is "pretty much the whole reason" it shipped. — [S15]
- Hillaire's characterisation: Schneider's scheme = "Update 1 pixel per 4x4 tile, 16 frame latency but looks full-res"; Bauer's = "Trace at quarter resolution with TAA upsampling, instant result but looks blurrier". — [H20](https://blog.selfshadow.com/publications/s2020-shading-course/hillaire/s2020_pbs_hillaire_slides.pdf)
- 2017 PS4 cost breakdown (clouds ~half the screen): baseline + reprojection **22 ms** → adaptive step + LOD **8.1 ms** → light samples only in nonzero density **3.34 ms** → cull below the horizon (vanishing point of the cloud sphere) **1.81 ms** → depth culling with a max() of low-LOD depth for thin occluders **1.2 ms**. — [S17]
- Output buffer RGBA: R = direct light intensity, G = atmospheric blend factor, B = ambient intensity, A = alpha. Atmospheric blend uses the depth where **alpha reached 0.5**; 2022 uses an opacity-weighted mean distance `weighted_sum = distance_sum / opacity_sum` to lerp cloud colour to atmospherics colour. Light shafts: radial blur of an unoccluded sun highlight, used as a mask on the Mie term. — [S17]; [S22]

**What changed in Nubis Evolved (2022) and Nubis Cubed (2023), and why**
- 2022 split into three models: the **vertical profile model** (tropospheric skies, evolving), the **envelope model** (orographic clouds the player can fly through on PS5), and the 2.5D cirrus model. The trigger: the vertical-profile early-out test (3 reads) was too costly and too coarse for near, flyable clouds. — [S22]
- Envelope model: `height_fraction = Remap(height, min_h, max_h, 0, 1); top = pow(1 - hf, 1.5); bottom = pow(hf, 2.0); edge = Remap(sample_height, 0, 35, 1, 0); dimensional_profile = bottom * top * edge;` density `= height_fraction * pow(saturate(noise_composite - (1 - dimensional_profile)), 0.27)`. Ray marching used **sphere tracing / cone step mapping** on distance data: **4.2 ms → 1.3 ms**. — [S22]
- Feature table (2023): vertical profile method supports evolution, time of day, lightning, high frame rates, not flight; envelope method supports flight but only "pseudomotion". Memory per cloudscape: vertical profile **0.541 MB**, envelope **9.437 MB**, voxel **25.166 MB**. — [S23]
- Nubis³ voxel clouds (Burning Shores DLC, 2023): clouds grown with fluid sims and composited ("Frankencloudscapes") into voxel grids. Modelling NVDF **512x512x64** (BC6, 1 byte/texel, 16.777 MB) holding dimensional profile, detail type and density scale, plus a separate **512x512x64 signed-distance field** (BC1, 0.5 byte/texel, range -256 m to 4096 m). A dense 4096x4096x512 grid would be 17.2 GB uncompressed, which is why the low-res voxels are "up-rezzed" with noise. — [S23]
- Up-rez: `uprezzed = ValueErosion(dimensional_profile, noise_composite) * density_scale; uprezzed = pow(uprezzed, lerp(0.3, 0.6, pow(saturate(density_scale), 4)))` ("sharpen result and lower density close to camera to both add details and reduce undersampling noise"). Noise MIP chosen by distance: `mip = log2(1 + abs(distance * scale))`. New "Curly-Alligator" and "Alligator" noise channels replace Perlin-Worley for voxel clouds. — [S23]
- Voxel cost: "**10 ms @ 960x540**" for the density sampler (dense grid sampling 30+ ms); precomputed summed light density "0.1 to 0.2 ms every 8 frames" cut render time **40%** and gave long-distance shadows. Rendering resolutions on the slide: 960x540 / 480x270. — [S23]

### Inferences
- The developer's "separate puffs" problem maps directly onto the difference between their cloud map of discrete gaussian puffs and Nubis's coverage *field*: Nubis's coverage is low-frequency noise (air-mass regions) times higher-frequency noise (footprints), and the 3D noise is subtracted from that continuous envelope. Replacing puffs with a noise coverage field (Perlin for connected decks, Perlin-Worley for island-like cumulus) and eroding with `saturate(noise - (1 - coverage*profile))` is the most direct fix.
- "Cylinders and cakes" for storms are what you get when a vertical gradient is a box with a flat top and the coverage is a disc. Nubis avoids it with the anvil `pow(coverage, ...)` term near the top, wind skew proportional to height, separate bottom/top type, and wispy-at-bottom / billowy-at-top noise.
- The "dark grey bodies with silver edges" look comes from three terms the developer lacks or has crudely: a strong second HG lobe combined with max() (silver lining), in-scatter probability or ambient that **falls off inside the cloud and at the base** (dark bodies), and an ambient term that grows with height. Their current multi-scatter max() already matches Nubis 2017; the missing parts are the depth/height-dependent in-scatter and ambient terms.
- Nubis budgets assume quarter-res + 1/16 temporal update; the developer's 50-180 full-res steps per pixel without temporal accumulation is roughly the "22 ms baseline" regime of the 2017 table.

### Gaps
- The exact GPU Pro 7 (2016) formulas (Beer-Powder `E = 2·exp(-d)·(1 - exp(-2d))`, the cumulus/stratocumulus gradient constants, the light-cone offsets) are in the paywalled chapter (CRC Press, pp. 97-128). The 2015 slides show them only as images. The commonly quoted Beer-Powder form is unconfirmed here (a hobbyist port on [Blender Artists](https://blenderartists.org/t/cloud-rendering-in-cycles-study-using-the-horizon-zero-dawns-volume-rendering-techniques/1392665) gives it as Beer times `(1 - exp(-2σt))`).
- The 2022 "NoVideos" PDF has no speaker notes, so constants like `cMultipleScatteringDepthPower` / `HeightPower` and HFW's full-screen PS4/PS5 sky cost (beyond the superstorm table) are not given.

---

## 2. Hillaire / Frostbite 2016 (and UE 2020): energy-conserving integration, multiple-scattering octaves, ambient, temporal

### Takeaway
Frostbite treats clouds as a physically based medium (albedo ≈ 1, extinction 0.04-0.12 m⁻¹) and uses the **analytic per-step integral `(S - S·exp(-σt·ds)) / σt`**, which converges with ~21 samples where naive integration needs ~512. Multiple scattering is **Wrenninge's octaves: for octave n, scattering × aⁿ, extinction × bⁿ, phase anisotropy × cⁿ, with a ≤ b**. Ambient is an SH probe's DC term, scaled, desaturated and weighted by a bottom-to-top gradient. Clouds use a single pass at half res with jittered samples and an exponential-moving-average history, at 0.9-1.6 ms on Xbox One.

### Cited Findings
- Measured cloud media: single-scattering albedo ≈ 1, extinction σt in **[0.04, 0.06]** for stratus and **[0.05, 0.12]** for cumulus (per metre, 550 nm), so σs = σt can be assumed. — [H16](https://media.contentapi.ea.com/content/dam/eacom/frostbite/files/s2016-pbs-frostbite-sky-clouds-new.pdf)
- Weather texture: **R = 2D projected cloud density (coverage), G = cloud type index**. Type indexes a small artist-painted **cloud type texture** (x = type, y = normalised height): **R = density over height, G = erosion amount** (0 smooth, 1 fully eroded). This lets artists paint multiple layers or anvil profiles. Keep these textures small for cache. — [H16]
- Noise: low-frequency = Perlin-Worley + Perlin octaves; high-frequency = Worley octaves. Frostbite **collapses each to a single-channel 3D texture** (pre-combined), which was "a lot faster" thanks to less bandwidth for the same look. — [H16]
- Ambient: SH global probe, **DC term only**, no ambient occlusion; artist scale in [0,1] because it is often too bright; desaturation control (sky ambient can make clouds blue without multi-scattering); **linear gradient weight [0,1] from bottom to top of the layer**; optional ground-bounce tint for the lower hemisphere. "Not physically based but allowed our game teams to reach their visual target." — [H16]
- Sun shadow: **4 shadow samples** along a straight line toward the sun from the jittered sample, with distance growing by a constant factor per sample; together with temporal jitter this gives soft shadows. — [H16]
- Temporal: single pass; "samples are randomly offset within their sampling step/depth range"; blended with the reprojected previous frame "according to a constant blend factor" (exponential moving average). Figure: 14 samples with vs. without temporal integration. — [H16]
- Integration: naive `L += σs·S·T·ds; T *= exp(-σt·ds)` is non-energy-conserving (S before T) or too dark (T before S). Energy-conserving form: `Sint = (S - S·exp(-σt·ds)) / max(σt, 1e-7); L += T·Sint; T *= exp(-σt·ds);`. Naive needs **512 samples** to converge; the analytic form converges at **21**. — [H16]
- Phase: dual-lobe `p = lerp(HG(θ, g0), HG(θ, g1), w)` so back-lit views keep detail (a single strong forward lobe leaves only ambient when the sun is behind the camera). — [H16]
- Multiple scattering (Eq. 19-20): `L_ms = Σ_{n=0}^{N-1} L_scat` with substitutions **σs → σs·aⁿ, σe → σe·bⁿ, p(θ) → p(θ·cⁿ)** (in practice the HG eccentricity is scaled per octave); **energy conserving only if a ≤ b**. All octaves are integrated in the same march. Figures show N = 1, 2, 3. — [H16]
- Aerial perspective on clouds: compute a transmittance-weighted mean cloud depth `Σ T(xn)·depth(xn) / Σ T(xn)` (skipping samples with T = 1) and apply aerial perspective once at that depth as a post step. Clouds also affect the sky: aerial-perspective sun scattering is attenuated by mean cloud transmittance plus cloud luminance. — [H16]
- Performance (Xbox One, worst case looking at horizon, 3/5 of screen covered, **16 samples per pass**, multi-scatter **N = 2**, main view at **half resolution**, planar reflection at quarter res): 720p main **0.91 ms**, 720p reflection **0.14 ms**, 1080p main **1.60 ms**, 1080p reflection **0.20 ms**. — [H16]
- UE (2020): multiple scattering via Wrenninge octaves; with **2 octaves** light "penetrates deeper", more cloud-like. For dark edges UE avoids Beer-Powder ("Option 1") and instead lets artists **lower albedo near the edges where density decreases** in the material graph, "like ambient occlusion: it is wrong but it works", warning against a "dirty cotton like look". Phase: MiePlot water-droplet phase on single scattering only (fogbow, glory), HG for the other orders. — [H20](https://blog.selfshadow.com/publications/s2020-shading-course/hillaire/s2020_pbs_hillaire_slides.pdf)
- UE also proposed a linear-shadow analytic integral (different S0, S1 per segment) but does not use it ("a bit unstable" from division by σt²). — [H20]
- **Beer Shadow Map (BSM)** for cloud shadows: R11G11B10F storing R = front depth, G = mean extinction behind front, B = max optical depth; `OpticalDepth = min(B, G·max(0, d - R)); T = exp(-OpticalDepth)`. Better than ESM, whose constant extinction makes shadows converge to black with distance. Can replace secondary self-shadow marching (faster, longer range, but grey and less accurate). — [H20]
- Optional extras: secondary trace **toward the ground** for single-scattered ground bounce ("very important to help with the perception of the cloud shape"), and per-step atmospheric transmittance for more realistic sunsets. — [H20]

### Inferences
- The developer's crude max(exp(-d), 0.65·exp(-0.22d)) is a two-octave Wrenninge sum collapsed with max. Moving to a proper 2-3 octave sum (a = 0.5, b = 0.5, c = 0.5 matching UE's defaults, see §3) integrated with Hillaire's analytic step should brighten shadowed sides without the flat, milky look, and keeps energy bounded (a ≤ b).
- Per-step analytic integration directly reduces dependence on step count, which helps against grain at low step counts.
- A bottom-to-top ambient gradient plus ground bounce from the sea (dark blue-grey albedo) is a cheap path to the "grey underside" in reference photo (a).

### Gaps
- Hillaire's 2016 notes do not give numeric a, b, c values; the 0.5 defaults come from UE's material node, not Frostbite.
- No Frostbite numbers for step size, layer altitude defaults or temporal blend factor.

---

## 3. Other shipped implementations: RDR2, UE5, Unity HDRP, MSFS, Sea of Thieves, Ghost of Tsushima

### Takeaway
RDR2 (2018) is the most detailed shipped alternative: a **512² two-layer cloud map over ~32x32 km**, a **1x128 height LUT** per weather, one 3D noise displaced by two 2D lookups, a **2-octave HG phase with a 1/π back-scatter clamp**, an ESM cloud shadow map, **half-res tracing with 1-of-4 rays per 2x2 tile, history AABB clamp and blue-noise offsets**, at ~1.3 ms of ray march on PS4. UE5 and HDRP both expose the same building blocks (cloud map R = coverage, G = rain/darkness, B = type; height LUT; Wrenninge multi-scatter controls; temporal accumulation). I found no primary technical talks for MSFS, Sea of Thieves or Ghost of Tsushima clouds.

### Cited Findings

**Red Dead Redemption 2 (Bauer, SIGGRAPH 2019)**
- Cloud map: cloud dome covers the world map (**~32x32 km²**); **512x512 R16G16**, **RG = density of cloud layer 1 and layer 2**; generated by modulating mask and noise textures with weather and time-of-day parameters. — [B19](https://advances.realtimerendering.com/s2019/slides_public_release.pptx)
- Height LUT: altitude-based shape for (alto)cumulus and stratus; the weather's slice is copied from an atlas into a **1x128 RGBA8** strip so LUTs blend during weather transitions. — [B19]
- Detail: carved out of the low-frequency shape [Schneider15]; **2x 2D displacement samples** at the xy and xz coordinates make a quasi-3D vector that, with wind, offsets **1x 3D Perlin/Worley noise** lookup. Code: `density = smoothstep(g_CloudShape.xz + lut.xy, g_CloudShape.yw + lut.xy, c.xy); density = rescale(noise, lut.z, density);` where `rescale = saturate((v - min)/(max - min))` and LUT.z controls noise softness. — [B19]
- Rain fog below rain clouds, derived from the cloud map with a height falloff connecting it to the cloud. — [B19]
- Shading: single scattering, wavelength-independent transmittance, "**two direct light octaves to approximate multi scattering** [Wrenninge13]". Phase: M HG lobes with g reduced each octave, weighted by artist weights and extinction; **settled on M = 2**; cloud g = **0.8**. Back scattering is faked: `max(phase, 1/PI * rescale(BACK_SCATTER_MIN, BACK_SCATTER_MAX, extinction))`. — [B19]
- Visibility on cloud samples: a single extinction lookup toward the sun/moon at a weather-controlled distance (for large, small or flat clouds), plus shadow maps. Ambient: average sky (Rayleigh + Mie) rendered into a low-res paraboloid then parallel-reduced, **weighted toward the sun direction**, with visibility reusing the secondary density sample. — [B19]
- Cloud shadow map: ESM, **768x768 R16F, 6 mips**, from a light-space march storing transmittance-weighted depth (`depth = lerp(depth, t, pow(transmittance, 4))`), blurred; updated **1 ray per 4x4 tile** per frame (time-sliced). — [B19]
- Near field (<160 m) is a froxel grid **160x88x64**; far field is ray marching. Ray length limited by depth, ground plane and cloud dome. Step refinement: when the base shape is hit, **halve the step and move back**, repeated i_max = 3 times, returning to the base step on exit (risk: jumping over thin clouds). — [B19]
- Main view: ray origin offset with **blue noise**; target **half resolution**; cast **1 of 4 rays per 2x2 half-res tile** and reproject the rest; history clamped to the **3x3 neighbourhood colour AABB**, excluding neighbours with large depth differences; no history → nearest valid ray; checkerboarded min/max depth downsampling with ray placement chosen to cover under-represented depths. Upscale to full res with a **4-tap blue-noise-dithered** filter (kernel width from transmittance-weighted depth) plus TAA. Lighting itself is not temporally blended in the froxel volume (ghosting from strongly anisotropic scattering). — [B19]
- Cirrus: a single 2D density texture at **~8 km**, same lighting model. — [B19]
- PS4 timings: cloud/fog map 0.04 ms, cloud ESM 0.156 ms, shadow volume 0.204 ms, material volume 0.33 ms, scattering volume 0.34 ms, **raymarch 1.31 ms, reconstruction 0.232 ms**. Sky irradiance probes ~0.22 ms; camera reflection cube ~0.15 ms; water reflections dedicated **512x256** ray march with heavy temporal blend ~0.19 ms. Fully compute-based with async compute. — [B19]
- Hillaire's comparison: RDR2's quarter-res + TAA upsampling gives an "instant result but looks blurrier" than HZD's 16-frame 4x4 update. — [H20]

**Unreal Engine 5 Volumetric Cloud**
- Layer defined by Layer Bottom Altitude and Layer Height (km); tracing controls: Tracing Start Max Distance, Tracing Max Distance (km), mode "from point of view" vs "from layer entry"; **Stop Tracing Transmittance Threshold**; sample counts are scales clamped by cvars `r.VolumetricCloud.ViewRaySampleMaxCount`, `...ReflectionRaySampleMaxCount`, `...Shadow.ViewRaySampleMaxCount`. — [UE](https://dev.epicgames.com/documentation/en-us/unreal-engine/volumetric-cloud-component-properties-in-unreal-engine)
- Material is a Volume-domain material graph (default `m_SimpleVolumetricCloud_Inst`); clouds can be any shape (not fixed noise). — [UE]; [H20]
- Volumetric Advanced output: Phase G, Phase G2, Phase Blend (dual HG, defaults 0); **Multi Scattering Approximation Octave Count 0-2 ("a single octave is recommended")**; **Multi Scattering Contribution 0.5, Occlusion 0.5, Eccentricity 0.5** (defaults; these are Wrenninge's a, b, c); Ground Contribution (shadowed ground light to the cloud base, extra cost); Ray March Volume Shadow off = use cloud shadow map (faster, infinite-length, grey); **Conservative Density** input (X > 0 to evaluate, else skip ahead, e.g. a top-down 2D density texture) for empty-space skipping. — [UE]
- Art-direction aerial perspective on clouds: Rayleigh/Mie start distance and fade distance (km). Cloud shadow map base resolution 512 (scale), cloud sky AO map with aperture control. — [UE]
- Hillaire 2020 lists for UE: "Sample count adjusted based on the distance". — [H20]

**Unity HDRP Volumetric Clouds**
- Modes: **Simple** (sliders generate a cloud map using an internal LUT), **Advanced** (separate textures per type: Cumulus, Alto Stratus, Cumulonimbus maps + multipliers, Rain Map, Cloud Map Resolution), **Manual** (user cloud map + LUT). Simple presets: **Sparse** (smaller, spread-apart clouds), **Cloudy** (medium, partial cover), **Overcast** (light layer covering the whole sky with varying density), **Storm Clouds** (large dark clouds covering most of the sky), Custom. — [HDRP override reference](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.0/manual/volumetric-clouds-volume-override-reference.html)
- **Cloud Map channels: R = coverage, G = rain (lighter or darker clouds), B = cloud type (x-axis of LUT). Cloud LUT: R = profile coverage over height, G = erosion/shaping susceptibility, B = ambient occlusion.** Import without sRGB and without compression. — [HDRP]
- Shape controls: Density Multiplier, Shape Factor (higher = less coverage, smaller clouds), Shape Scale, Shape Offset, Erosion Factor, Erosion Scale, Bottom Altitude (m), Altitude Range (m), Fade In Start/Distance; Simple-mode Density, Erosion and AO curves over height. — [HDRP]
- Lighting controls: Ambient Light Probe Dimmer, Sun Light Dimmer, Erosion Occlusion, Scattering Tint, **Powder Effect Intensity**, **Multi Scattering**. Quality: **Temporal Accumulation Factor** (higher = less noise but ghosting), Ghosting Reduction, Perceptual Blending, Num Primary Steps (cost linear), Num Light Steps (cost rises "more steeply than linearly"). Shadows: cloud shadow map with resolution, distance, opacity. — [HDRP]
- Rendering Space World vs Camera (clouds wrap the planet vs stay above the camera). Recommended to lower Temporal Accumulation Factor while editing. — [HDRP setup page](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.0/manual/create-realistic-clouds-volumetric-clouds.html)

**MSFS, Sea of Thieves, Ghost of Tsushima, other Frostbite titles**
- Hillaire 2016: Frostbite volumetric clouds first shipped in Need for Speed Payback (and used in Anthem). — [H16]
- MSFS (Asobo): only forum/press material found (e.g. "32 individual layers of clouds" claim, voxel-density settings); no Asobo technical talk located. — [PC Gamer](https://www.pcgamer.com/flight-simulators-volumetric-clouds-are-stunning-in-new-images-and-in-motion); [MSFS forum](https://forums.flightsimulator.com/t/investigating-how-msfs-draws-clouds-for-weather/482387?page=9)

### Inferences
- RDR2's two-layer cloud map and 1x128 per-weather LUT is close to what the developer already has (2D map + regional weather texture); the main gap is that RDR2's map is a continuous noise-modulated density, not discrete puffs.
- RDR2's 1/π back-scatter floor is a cheap fix for flat-looking clouds when the sun is behind the camera (low sun at sea, looking away).
- For a URP project, HDRP's cloud-map/LUT channel layout is a good, already-documented format to copy (the developer can author or generate it in the same way).
- UE's guidance to use 1 multi-scatter octave and its 0.5/0.5/0.5 defaults are a sensible starting point.

### Gaps
- HDRP docs did not list numeric defaults (step counts, bottom altitude, altitude range, shape scale) or GPU timings. I found no HDRP-internal technical talk in this pass.
- UE docs give no numeric defaults for layer altitude/height, sample counts or ms costs.
- No primary sources found for Sea of Thieves, Ghost of Tsushima or MSFS 2020/2024 cloud rendering (not searched exhaustively for SoT/GoT due to budget).

---

## 4. Getting the "deck" look: stratocumulus with holes, large-scale coverage, horizon, draw distance, far field

### Takeaway
Decks with holes come from **coverage as a multi-octave noise field** (a low-frequency "air-mass" noise modulating higher-frequency footprints), **stratocumulus-type height profiles** (type ≈ 0.5), and **remap-based erosion** so increasing coverage merges cells into a continuous sheet. Rows compressing toward the horizon come from **marching in a spherical shell** out to tens of km (HZD 35 km radius, RDR2 a ~32 km dome), with distance-growing steps, below-horizon culling and aerial perspective applied at a weighted cloud depth.

### Cited Findings
- Perlin-based coverage gives "connected cloud formations"; Perlin-Worley coverage gives "more isolated island like shapes with connective tissue"; a low-frequency noise modulates coverage "to simulate those large regions where air masses overlap and clouds are allowed to form". — [S17](https://advances.realtimerendering.com/s2017/Nubis%20-%20Authoring%20Realtime%20Volumetric%20Cloudscapes%20with%20the%20Decima%20Engine%20-%20Final%20.pdf)
- Stratocumulus is type 0.5 on the type axis between stratus (0) and cumulus (1); morning cloud maps used type 0 (stratus) and afternoon maps a higher type. — [S17]
- Coverage erosion makes clouds "inflate" as coverage rises across the sky. — [S17]
- Spherical atmosphere marching makes clouds descend into the horizon "when you are on a 'flat' surface such as the ocean"; shrinking the radius forces scene scale. — [S15](https://advances.realtimerendering.com/s2015/The%20Real-time%20Volumetric%20Cloudscapes%20of%20Horizon%20-%20Zero%20Dawn%20-%20ARTR.pdf)
- HZD: clouds within a 35 km radius; beyond 15 km, bias toward cumulus at ~50% coverage so the horizon stays interesting. Step count 64 (up) → 128 (horizon). — [S15]
- Cloud sphere below the vanishing point "begins to tile noticeably" and is culled (3.34 → 1.81 ms). — [S17]
- HFW step size grows linearly from 3 m to ~63 m at 16 km. — [S22](https://advances.realtimerendering.com/s2022/SIGGRAPH2022-Advances-NubisEvolved-NoVideos.pdf)
- Aerial perspective at a transmittance-weighted mean depth (Frostbite, RDR2) or alpha-0.5 depth (HZD); without it there is a visible discrepancy between clouds and the horizon. — [H16](https://media.contentapi.ea.com/content/dam/eacom/frostbite/files/s2016-pbs-frostbite-sky-clouds-new.pdf); [B19](https://advances.realtimerendering.com/s2019/slides_public_release.pptx); [S17]
- High clouds as cheap 2D layers: HZD above 4 km, RDR2 cirrus at ~8 km, HFW 2.5D model. — [S15]; [B19]; [S22]
- Reflections and probes use simplified low-res marches (RDR2: 512x256 water reflection pass ~0.19 ms; low-res reflection cube ~0.15 ms; Frostbite planar reflection at quarter res 0.14-0.20 ms). — [B19]; [H16]

### Inferences
- For a sea-level camera, almost all of the sky's pixel area is clouds 5-50 km away, so the distant field dominates the look. Larger steps with distance, a lower noise mip at distance (Nubis³ `mip = log2(1 + d·k)`) and aerial perspective toward the horizon colour together give the "rows compressing toward the horizon" look and also cut cost.
- Static sea-level camera plus slowly moving clouds favours aggressive temporal reuse (HZD-style 1/16 update), since reprojection error is small when the view is mostly sky.

### Gaps
- No primary source found describing a shipped game rendering distant clouds into a separate low-res "cloud skybox" cubemap for the far field, except RDR2's low-res reflection cubemap and probe passes. The far field in HZD/RDR2 is the same march with larger steps.
- No shipped figure for the maximum march distance beyond HZD's 35 km radius and RDR2's ~32 km world dome.

---

## 5. Removing grain: blue noise, temporal reprojection, low-res tracing, step schemes

### Takeaway
Every shipped system hides undersampling with **temporal accumulation**: HZD/Nubis traces 1/16 of pixels per frame at quarter res and reprojects; Frostbite jitters samples per frame and blends with a reprojected EMA history; RDR2 uses **blue-noise ray offsets, half-res 1-of-4 tracing, a 3x3 AABB history clamp and a blue-noise-dithered upscale + TAA**. Step schemes are **cheap-then-expensive** (low-frequency only until a hit, step back, full detail, return after N empty samples) with distance-growing steps; at near range Nubis³ adds a density-dependent sharpening that also reduces noise.

### Cited Findings
- HZD: quarter-res, 1 of 16 pixels per 4x4 per frame, reproject, low-res fallback off-screen; "10x faster or more"; "your cloud ray march must be fast enough so that all of the threads can produce pixels fast enough to prevent artifacts." — [S15](https://advances.realtimerendering.com/s2015/The%20Real-time%20Volumetric%20Cloudscapes%20of%20Horizon%20-%20Zero%20Dawn%20-%20ARTR.pdf); [S17](https://advances.realtimerendering.com/s2017/Nubis%20-%20Authoring%20Realtime%20Volumetric%20Cloudscapes%20with%20the%20Decima%20Engine%20-%20Final%20.pdf)
- Frostbite: random per-frame offset within each step, constant-factor EMA blend with reprojection; 14 samples look clean with temporal integration. — [H16](https://media.contentapi.ea.com/content/dam/eacom/frostbite/files/s2016-pbs-frostbite-sky-clouds-new.pdf)
- RDR2: blue-noise ray origin offset; half res; 1 of 4 rays per 2x2 tile; 3x3 neighbourhood colour AABB clamp with depth-aware exclusion; 4-tap blue-noise dithered upscale + TAA. — [B19](https://advances.realtimerendering.com/s2019/slides_public_release.pptx)
- UE: "per-pixel tracing + jitter + TAA" for sharp shadow evaluation; HDRP exposes Temporal Accumulation Factor and Ghosting Reduction. — [H20](https://blog.selfshadow.com/publications/s2020-shading-course/hillaire/s2020_pbs_hillaire_slides.pdf); [HDRP](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.0/manual/volumetric-clouds-volume-override-reference.html)
- Nubis³ jitter: animated hash within 250 m, static hash beyond; `pow(density, lerp(0.3, 0.6, ...))` near the camera "to both add details and reduce undersampling noise". — [S23](https://advances.realtimerendering.com/s2023/Nubis%20Cubed%20(Advances%202023).pdf)
- Light-sample noise: HZD's cone sampling with decreasing LOD "smooths out the artifacts that you would normally get from taking only 5 light samples". — [S17]
- Step counts: HZD 64-128, Nubis 2017 54-96, HFW PS4 60-90 / PS5 96-180, Frostbite 16 per pass (worst-case perf figure), RDR2 base step + 3 halvings. Light samples: HZD 6 (5 cone + 1 far), Nubis 2017 5, HFW 6/10, Frostbite 4. — [S15]; [S17]; [S22]; [H16]; [B19]

### Inferences
- The developer's "grainy/furry edges" are expected with white-noise jitter and no accumulation: shipped titles never show a single frame's jitter. The minimum fix is blue-noise (or interleaved-gradient) jitter plus an EMA history with neighbourhood clamping; the bigger win is tracing at quarter or half res and reconstructing (HZD-style 4x4 is very suitable for a mostly-sky view).
- "Furry" edges also come from high-frequency detail noise eroding at full strength right at the edge at low step counts. Nubis's remap erosion (keep the core, erode edges), distance-based noise mip and per-step analytic integration all reduce it.

### Gaps
- No primary source gives a numeric temporal blend factor (e.g. 0.9 / 0.95) for clouds in Frostbite or RDR2.

---

## 6. Typical performance budgets and resolutions

### Takeaway
Shipped budgets cluster around **1-2 ms** on PS4/XB1-class GPUs for sky clouds (HZD ~2 ms, later 1.2 ms in a typical scene; Frostbite 0.9-1.6 ms; RDR2 ray march 1.3 ms + 0.23 ms reconstruction), and **2-4 ms** for heavy cases (HFW superstorm ≤4 ms PS4, ≤2-3 ms PS5). All use reduced resolution: quarter res with 1/16 update (HZD), half res (Frostbite, RDR2 with 1/4 rays), 960x540 PS4 / 1080p PS5 (HFW). Voxel/flyable clouds cost far more (Nubis³ 10 ms at 960x540 for the sampler, before optimisation).

### Cited Findings
- HZD: 20 ms naive prototype → ~2 ms target with reprojection; PS4; 20 MB RAM. — [S15](https://advances.realtimerendering.com/s2015/The%20Real-time%20Volumetric%20Cloudscapes%20of%20Horizon%20-%20Zero%20Dawn%20-%20ARTR.pdf)
- Nubis 2017 PS4 typical-scene breakdown: 22 → 8.1 → 3.34 → 1.81 → 1.2 ms. — [S17](https://advances.realtimerendering.com/s2017/Nubis%20-%20Authoring%20Realtime%20Volumetric%20Cloudscapes%20with%20the%20Decima%20Engine%20-%20Final%20.pdf)
- HFW scaling: PS4 960x540, 6 light / 60-90 view samples, ≤4 ms; PS5 1920x1080, 10 light / 96-180 view samples, ≤2-3 ms. Envelope model with cone/distance step mapping 4.2 → 1.3 ms. — [S22](https://advances.realtimerendering.com/s2022/SIGGRAPH2022-Advances-NubisEvolved-NoVideos.pdf)
- Nubis³: density sampler 10 ms @ 960x540 (dense grid 30+ ms); precomputed light density 0.1-0.2 ms every 8 frames, −40% render time; optimisation table shows cloud cost 10 → 6.1 (units ms, partially extracted). — [S23](https://advances.realtimerendering.com/s2023/Nubis%20Cubed%20(Advances%202023).pdf)
- Frostbite (Xbox One, half-res main, 16 samples, N = 2): 0.91 ms at 720p, 1.60 ms at 1080p; reflections 0.14-0.20 ms. — [H16](https://media.contentapi.ea.com/content/dam/eacom/frostbite/files/s2016-pbs-frostbite-sky-clouds-new.pdf)
- RDR2 (PS4): ray march 1.31 ms, reconstruction 0.232 ms, cloud ESM 0.156 ms, plus froxel volumes ~0.9 ms total. — [B19](https://advances.realtimerendering.com/s2019/slides_public_release.pptx)
- UE: "Only cloud rendering is not reasonably achievable on mobile. For now." (2020). — [H20](https://blog.selfshadow.com/publications/s2020-shading-course/hillaire/s2020_pbs_hillaire_slides.pdf)

### Inferences
- On a modern PC GPU, a quarter-res trace with 1/16 temporal update and 64-128 steps should land well under 1-2 ms at 1080p-1440p. The developer's full-res 50-180 steps with 6 light steps and no reuse is in the 10-20x more expensive regime the HZD team started from.

### Gaps
- No published Unity HDRP or UE5 cloud GPU timings found in official docs.
- No PC or desktop-GPU timings from the Guerrilla, Frostbite or RDR2 talks (all console).
