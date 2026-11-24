# Unity sky, cloud and weather packages for a Unity 6 URP game (build vs buy)

Researched 2026-11-14. Asset Store listing facts (version, date, price, compatibility table) were read straight from the store pages. Those pages' Description and Technical Details sections came back empty when fetched, so feature claims rely on publisher docs, forums and press. Marketing claims are labelled as such.

## What each candidate provides for Unity 6 URP (Render Graph), how realistic it is, and whether clouds and weather can be set from script

### Takeaway
No asset is confirmed to work on Unity 6.3 URP with Render Graph on (the default, and Compatibility Mode is about to be removed). Weather Maker is the only one whose store table lists 6000.3 URP. Enviro 3 is the strongest realistic, raymarched, all-in-one option with zones and networking, but its store table still lists only 2020.3. COZY is stylised by design, Expanse is HDRP-only and stale, and UniStorm needs Render Graph off for its fog and sun shafts. Every candidate must be tested in 6000.3 before buying in.

### Cited Findings

**Background: Render Graph in Unity 6.3**
- From Unity 6.3, Render Graph is on by default. URP Compatibility Mode (Render Graph off) is hidden behind a `URP_COMPATIBILITY_MODE` define. Unity calls it "intended only as a temporary solution", says it "will be removed in a future release very soon", and says effects not upgraded to `RecordRenderGraph` won't run. Post dated 2025-07-17. — [Unity Discussions: Render Graph updates in Unity 6.3](https://discussions.unity.com/t/render-graph-updates-in-unity-6-3/1668122)
- So any asset that needs Compatibility Mode is a dead end for a 6000.3 project. (Inference drawn from the post above.)

**Enviro 3 - Sky and Weather (Hendrik Haupt)**
- Store listing:
  - Version 3.3.2b, released 2026-03-26, $80.
  - Standard Asset Store EULA, "Extension Asset" licence type.
  - 453 reviews, 1,076 favourites.
  - The compatibility table lists only 2020.3.48f1 (Built-in, URP and HDRP all compatible). It says nothing on Unity 6 or Render Graph.
  - [Asset Store](https://assetstore.unity.com/packages/tools/particles-effects/enviro-3-sky-and-weather-236601)
- Features at launch (marketing, January 2023): a sky system, "dual-layer volumetric clouds" plus "performant 2D clouds", and time of day with a calendar, with sun and moon positioned from latitude and longitude. Weather is an optional preset-based system with biome zones, seasons, temperature and wetness, snow, procedural lightning storms, an event system and a modular design. Supports Built-in, URP and HDRP, Unity 2020.3.36+. — [80.lv](https://80.lv/articles/enviro-3-a-robust-volumetric-clouds-and-weather-system-for-unity)
- On URP, the Enviro URP Render Feature must be added to the renderer before clouds and fog render. 3.0.7 fixed a URP WebGL build failure (January 2024). — [Unity Discussions: Enviro 3 release thread](https://discussions.unity.com/t/released-enviro-3-sky-and-weather-system/930064)
- Known URP issues from that thread:
  - The light intensity jumps when switching from sun to moon, because URP supports only one main directional light. The workaround is "moon mode", which gives up the real moon position.
  - Light bleeds through terrain at sunset (URP deferred, VR).
  - It does not work in VRChat.
  - The publisher recommends it on mobile only for "newer faster mobile devices".
  - [Enviro 3 release thread](https://discussions.unity.com/t/released-enviro-3-sky-and-weather-system/930064)
- Weather zones: a default zone applies everywhere the camera isn't inside another zone. Extra zones are GameObjects with an "Enviro Zone" component, each with its own weather list and active weather. Zones switch the weather when the player enters them. (This guide may describe Enviro 2 or 3; it is not clearly versioned.) — [Scribd copy of the Enviro documentation](https://www.scribd.com/document/514789754/Documentation)
- A Reddit buyer said weather zones were hard to set up because there are "no videos or documentation". (Cited second-hand through a search snippet.) — [r/unity mirror](https://axebps-redlib.hf.space/r/unity/comments/1kdb776/enviro_sky_and_weather)
- Networking: a project repo containing Enviro 3 has `ThirdPartySupport` scripts for Mirror (`EnviroMirrorPlayer`, `EnviroMirrorServer`) and Photon (`EnviroPhotonIntegration`). A forum user reported trouble getting clients to see the server's weather through Mirror, with no resolution in the thread. Forum posts also say older APIs changed, for example `StartAsServer()` is gone. (Search snippets; I did not read the files.) — [GitLab project listing](https://git.wolflabstudios.com/wolflabstudios/puppydog-online-mpw/-/blob/main/Assets/Enviro%203%20-%20Sky%20and%20Weather/Documentation.pdf?ref_type=heads); [Enviro 3 thread, page 4](https://discussions.unity.com/t/released-enviro-3-sky-and-weather-system/930064?page=4)
- Scripting: time settings live under `EnviroManager.instance.Time.Settings`. — [Enviro 3 thread, page 4](https://discussions.unity.com/t/released-enviro-3-sky-and-weather-system/930064?page=4)
- Crest Ocean lists Enviro 3 as an asset that has "provided instructions to integrate with Crest". — [Crest integrations](https://crest.readthedocs.io/en/latest/about/integrations.html)

**COZY: Stylized Weather 3 (Distant Lands)**
- Store listing:
  - Version 3.6.23, released 2026-09-04, $50.
  - Single Entity and Multi Entity licence options, Standard EULA.
  - 110 reviews, 1,453 favourites.
  - The compatibility table lists only 2022.3.62f1 (Built-in, URP and HDRP).
  - [Asset Store](https://assetstore.unity.com/packages/tools/utilities/cozy-stylized-weather-3-271742)
- The look is stylised by design; "Stylized" is in the product name.
- Volumetric clouds come from a separate paid module, COZY: Plume. Plume is a "particle-based cloud solution" with cell-based procedural clouds, chunk culling and pooling, noise spread across frames, five profiles (Default, Tall, Thin, Tiny, Performant), wind animation, cloud shadows and optional colliders. URP needs a separate URP package from the Custom Render Pipelines folder. — [Plume docs](https://distant-lands.gitbook.io/cozy-stylized-weather-documentation/how-it-works/modules/plume-module)
- The Plume listing also shows only 2022.3.62f1. — [Asset Store: Plume](https://assetstore.unity.com/packages/tools/particles-effects/plume-volumetric-clouds-for-cozy-2-243905)
- Biomes run in global mode, or in local mode where a biome's weight depends on distance to a trigger collider. They can be paired with local atmosphere, for example a red sky near a volcano. — [COZY biomes docs](https://distant-lands.gitbook.io/cozy-stylized-weather-documentation/how-it-works/biomes)
- COZY: Link syncs "weather, ambience, and time" across players with no extra setup. It supports Mirror, PUN, Netcode for GameObjects and FishNet. The docs don't say how it syncs, or whether it is host-authoritative or deterministic. — [COZY Link docs](https://distant-lands.gitbook.io/cozy-stylized-weather-documentation/how-it-works/modules/link-module)
- Crest lists COZY 3 as an integration. — [Crest integrations](https://crest.readthedocs.io/en/latest/about/integrations.html)

**UniStorm (Black Horizon Studios)**
- Store listing:
  - Version 5.4.1, released 2026-05-25, $59.99.
  - Standard EULA.
  - 493 reviews, 4,024 favourites.
  - Compatible with Built-in and URP up to 6000.0.21f1. Not compatible with HDRP on the store, although HDRP setup docs exist.
  - [Asset Store](https://assetstore.unity.com/packages/tools/particles-effects/unistorm-volumetric-clouds-sky-modular-weather-and-cloud-shadows-2714); [UniStorm HDRP docs](https://bhs-2.gitbook.io/getting-started/setting-up-a-project-with-unistorm-hdrp)
- From the publisher (marketing): UniStorm 4.0 brought "AAA procedural, self-shadowing, PBR, volumetric clouds" at Low, Medium, High and Ultra quality. — [Gumroad listing](https://tigerlily157.gumroad.com/l/UniStorm)
- From the same listing: Unity 2023 and Unity 6 on URP "require Compatibility Mode (Render Graph Disabled)" for UniStorm Fog and Sun Shafts, and "a solution is currently being worked on". — [Gumroad listing](https://tigerlily157.gumroad.com/l/UniStorm)
- A review says UniStorm throws many errors in Unity 6. Another reviewer got the clouds working on Unity 6 URP after changing the pipeline asset. (Search snippets of store reviews.) — [UniStorm reviews](https://assetstore.unity.com/packages/tools/particles-effects/unistorm-volumetric-clouds-sky-modular-weather-and-cloud-shadows-2714/reviews)

**Weather Maker (Digital Ruby, Jeff Johnson)**
- Store listing:
  - Version 8.1.4, released 2026-11-10, $49.
  - Standard EULA.
  - 177 reviews, 3,921 favourites.
  - The compatibility table lists Built-in and URP for 6000.3.10f1, 6000.3.19f1, 6000.3.21f1 and 6000.0.68f1. HDRP is not compatible.
  - This is the only candidate whose table lists 6000.3 URP.
  - [Asset Store](https://assetstore.unity.com/packages/tools/particles-effects/weather-maker-sky-weather-water-volumetric-light-60955)
- It is still actively updated, and I found no deprecation notice. Some user reviews complain about URP support, and one calls it "obselete". (Search snippet.) — [Weather Maker reviews](https://assetstore.unity.com/packages/tools/particles-effects/weather-maker-volumetric-clouds-and-weather-system-for-unity-60955/reviews)

**Expanse (Three M's Creative)**
- HDRP only. The publisher says support for other pipelines "will likely never come". — [Asset Store](https://marketplace.unity.com/packages/tools/particles-effects/expanse-volumetric-skies-clouds-and-atmospheres-in-hdrp-192456)
- Version 1.7.6, last release 2024-08-20, $39.99, 30 reviews. Compatibility is listed up to 2022.3.11f1, with no Unity 6 entry. — [Asset Store](https://assetstore.unity.com/packages/tools/particles-effects/expanse-volumetric-skies-clouds-and-atmospheres-in-hdrp-192456)

**Massive Clouds / Massive Clouds Atmos (mewlist)**
- Massive Clouds renders "3D clouds with volume rendering in screen space" and has 60+ presets. A separate "Massive Clouds Atmos - Volumetric Skybox" listing exists. Neither page gave URP or Unity 6 compatibility. — [Massive Clouds reviews](https://assetstore.unity.com/packages/vfx/shaders/fullscreen-camera-effects/massive-clouds-screen-space-volumetric-clouds-131898/reviews); [Atmos listing](https://assetstore.unity.com/packages/tools/particles-effects/massive-clouds-atmos-volumetric-skybox-173160)

**URP-native volumetric cloud assets and open source**
- Altos (OccaSoftware) is "designed specifically for Unity URP". It has volumetric clouds, 2D and skybox clouds, a day/night cycle, sun, moon, night sky and fog.
  - Scripting goes through a helper that overrides cloud shader parameters; the article warns these "are not an official API and may change without notice".
  - No weather system is mentioned.
  - The article dates from 2022, so its Unity 6 status is unknown.
  - [Wayline blog](https://www.wayline.io/blog/altos-standalone-volumetric-cloud-rendering-in-unity-urp)
- UnityVolumetricCloudsURP (jiaozi158, GitHub) is MIT-licensed; "the rendering is ported from HDRP".
  - Requires Unity 2022.2+ and URP 14+.
  - Has global clouds and cloud shadows. The shadows override the main light's cookie.
  - Local clouds are not included, and the custom cloud map override is still a work in progress. Orthographic cameras are not supported.
  - 531 stars, 17 open issues, no releases. The README does not mention Render Graph.
  - [GitHub](https://github.com/jiaozi158/UnityVolumetricCloudsURP)
- Other URP listings exist: "Procedural Volumetric Clouds - URP" (about $49.90), LUMINATE (volumetric fog, clouds and physically based sky for URP) and "Volumetric 2D Clouds URP". I did not verify their details. — [Procedural Volumetric Clouds URP](https://assetstore.unity.com/packages/tools/particles-effects/procedural-volumetric-clouds-urp-395954); [LUMINATE](https://assetstore-fallback.unity.com/packages/vfx/shaders/luminate-volumetrics-215100)

**Atmospheric Height Fog (BOXOPHOBIC)**
- Fog only, with no clouds or weather. Crest lists it as an integration. — [Crest integrations](https://crest.readthedocs.io/en/latest/about/integrations.html)

**HDRP built-in Volumetric Clouds and Physically Based Sky**
- HDRP volumetric clouds are a Volume override (`UnityEngine.Rendering.HighDefinition.VolumetricClouds`), so script can drive them the same way as any Volume component. — [HDRP 17.0 API](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.0/api/UnityEngine.Rendering.HighDefinition.VolumetricClouds.html)
- Cloud Control modes are Simple, Advanced and Manual. Manual "uses the cloud map and lookup table you supply". The cloud map is a top-down view of the scene that defines "which areas of the cloud volume have clouds and what kind of cloud they are". Unity warns these maps "are not trivial to author". — [HDRP 17.0 Volumetric Clouds reference](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.0/manual/volumetric-clouds-volume-override-reference.html)
- Older HDRP versions had a dedicated cumulonimbus map for "anvil shaped clouds distribution in the advanced mode". — [HDRP 16.0 API](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@16.0/api/UnityEngine.Rendering.HighDefinition.VolumetricClouds.html)
- A forum thread covers animating HDRP volumetric clouds to change the weather. — [Unity forum](https://forum.unity.com/threads/animating-hdrp-volumetric-clouds-to-change-weather.1314630/)

### Inferences
- **Cloud technique:**
  - Enviro 3, UniStorm, Weather Maker, Massive Clouds, Altos, Expanse, HDRP and the jiaozi158 port all describe raymarched or volume-rendered clouds.
  - COZY Plume is particle-based. COZY's sky is stylised, a poor fit for a realistic brief.
- **Fit with a custom ocean shader and Render Graph:** an all-in-one weather asset adds a second sky, fog and lighting authority that has to be reconciled with the custom ocean shader and fog. Every candidate except Weather Maker also needs Render Graph checked in 6000.3. That supports writing the cloud renderer in-house, using the HDRP or jiaozi158 approach (a cloud map plus a type LUT) as the reference.
- **Weather Maker** is the lowest-risk asset to try first on 6000.3 URP. I found no evidence on whether it can show realistic cumulonimbus with anvils.
- **Authoring cloud cover:** a top-down cloud map that sets coverage and type per region (HDRP Manual mode) maps naturally onto a seeded regional weather model. The game would write the map from its weather cells each frame or tick.

### Gaps
- Time of Day (Andre Martins / plyoung) was not researched. I don't know its 2025-2026 status or URP Render Graph support.
- There is no primary source on whether Enviro 3.3.x supports Render Graph, Unity 6.3, or its full scripting API (setting coverage and weather type per frame).
- I could not read review text or YouTube comparisons from 2024-2026; the Asset Store pages fetched without reviews.
- I found nothing on star ratings or on per-seat versus per-entity licence terms beyond the Single/Multi Entity labels (Standard EULA).
- I could not confirm Massive Clouds Atmos's URP or Unity 6 compatibility.

## Do any support regional or local weather rather than one global state?

### Takeaway
Yes, but only as player-centred zones. Enviro has weather zones and COZY has local biomes: the weather changes when the camera or player is inside a zone or near a trigger. None is shown to render different weather visibly in different parts of the sky at once, such as a storm on the horizon under clear skies overhead. HDRP's Manual cloud map is the only documented way to place cloud types spatially.

### Cited Findings
- Enviro has a default zone plus "Enviro Zone" components, each with its own weather list. The weather switches when the player enters a zone. — [Enviro documentation (Scribd)](https://www.scribd.com/document/514789754/Documentation); its biome zone support is described by [80.lv](https://80.lv/articles/enviro-3-a-robust-volumetric-clouds-and-weather-system-for-unity)
- COZY biomes in local mode are weighted by distance to a trigger collider. — [COZY biomes docs](https://distant-lands.gitbook.io/cozy-stylized-weather-documentation/how-it-works/biomes)
- The HDRP cloud map defines which areas have clouds and what type they are, as a top-down map. — [HDRP 17.0 Volumetric Clouds reference](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.0/manual/volumetric-clouds-volume-override-reference.html)

### Inferences
- Zone-based systems blend one global weather state from the viewer's position. On an open ocean the player needs to see a storm building in the distance, so the game needs spatially varying cloud coverage, such as a world-space coverage and type map. That leans toward a custom renderer, or at least a custom coverage-map input.

### Gaps
- I could not confirm whether Enviro's or UniStorm's clouds accept a world-space coverage texture.

## Multiplayer: do any provide networked or deterministic sync, and how does it work?

### Takeaway
COZY Link (Mirror, PUN, NGO, FishNet) and Enviro's Mirror and Photon integration scripts exist. Both appear to replicate the host's weather and time state over the network, not reproduce it deterministically from a seed. Neither documents how it works.

### Cited Findings
- COZY Link syncs "weather, ambience, and time" and supports Mirror, PUN, Netcode for GameObjects and FishNet. The mechanism is not documented. — [COZY Link docs](https://distant-lands.gitbook.io/cozy-stylized-weather-documentation/how-it-works/modules/link-module)
- Enviro 3 ships Mirror and Photon integration scripts (`EnviroMirrorServer`, `EnviroMirrorPlayer`, `EnviroPhotonIntegration`). A user reported clients not matching the server under Mirror. — [GitLab listing](https://git.wolflabstudios.com/wolflabstudios/puppydog-online-mpw/-/blob/main/Assets/Enviro%203%20-%20Sky%20and%20Weather/Documentation.pdf?ref_type=heads); [Enviro 3 thread](https://discussions.unity.com/t/released-enviro-3-sky-and-weather-system/930064?page=4)

### Inferences
- For a host-run deterministic world, the simplest approach is to drive any sky asset from the game's own model each frame: set time, weather or coverage and wind from seed plus clock. The asset's own networking and preset transition timers would be bypassed. Whether each asset lets you set its parameters directly, rather than only "change weather to preset X over N seconds", is the key thing to test.

### Gaps
- I have no primary documentation of Enviro's or COZY's sync protocol (what is sent, how often, and whether randomness is seeded).

## What do users and reviewers say about quality and performance on URP (2024-2026)?

### Takeaway
I found little hard evidence. What exists points to Unity 6 URP friction: UniStorm errors and its Compatibility Mode requirement, Enviro's URP moon-light limitation, and URP complaints about Weather Maker. I found no benchmark or comparison video.

### Cited Findings
- UniStorm: many errors reported in Unity 6, and fog and sun shafts need Render Graph off. — [UniStorm reviews](https://assetstore.unity.com/packages/tools/particles-effects/unistorm-volumetric-clouds-sky-modular-weather-and-cloud-shadows-2714/reviews); [Gumroad listing](https://tigerlily157.gumroad.com/l/UniStorm)
- Enviro 3: the publisher steers mobile users to fast devices only, and URP lacks a proper moon light. — [Enviro 3 thread](https://discussions.unity.com/t/released-enviro-3-sky-and-weather-system/930064)
- Weather Maker: user complaints about URP. — [Weather Maker reviews](https://assetstore.unity.com/packages/tools/particles-effects/weather-maker-volumetric-clouds-and-weather-system-for-unity-60955/reviews)

### Gaps
- I found no frame-time numbers, and no side-by-side YouTube or forum comparisons from 2024-2026 that I could verify.

## What would switching from URP to HDRP cost, and where is HDRP heading in Unity 6?

### Takeaway
Switching to HDRP for its clouds is a bad bet. Unity's 2026 strategy puts HDRP in maintenance with "no new features planned", and invests in URP, including a physical sky with a dynamic sky manager but not volumetric clouds. The unified renderer from Unite 2024 has been quietly dropped.

### Cited Findings
- On HDRP, Unity says "no new features are planned for HDRP" and maintenance focuses on "stability, regressions, and critical issues". Official HDRP support for Nintendo Switch 2 arrives in 6.5. — [Unity: Render Pipelines strategy for 2026](https://unity.com/topics/render-pipelines-strategy-for-2026)
- URP is "heavily investing in enhancing its visual capabilities". The named features are physical light units, pre and auto exposure, "physical sky with a dynamic sky manager", real-time GI, SSR and on-tile post for mobile. Volumetric clouds are not named. — [same page](https://unity.com/topics/render-pipelines-strategy-for-2026)
- The Built-in RP is deprecated in 6.5, stays available in 6.7 LTS, and is supported until the end of 2028. — [same page](https://unity.com/topics/render-pipelines-strategy-for-2026)
- At Unite 2024, Unity said URP and HDRP "will be replaced by a single unified renderer". The 2026 strategy does not mention it, and reportedly Unity avoided a disruptive migration because of cost and risk. — [Unite 2024 roadmap thread](https://discussions.unity.com/t/unified-rendering/1519264); [Automaton (Japanese)](https://automaton-media.com/articles/newsjp/unity-20260225-424178/); [GameFromScratch, "The Unity HDRP is Dead"](https://gamefromscratch.com/the-unity-hdrp-is-dead/)
- A Unity staff comment says "our long term focus is on URP". — [Render Pipelines strategy thread](https://discussions.unity.com/t/render-pipelines-strategy-for-2026/1710004/9)
- From Unity 6.3, URP and HDRP share the same Render Graph compiler and API. — [Unity Discussions: Render Graph updates in Unity 6.3](https://discussions.unity.com/t/render-graph-updates-in-unity-6-3/1668122)

### Inferences
- **What switching would cost a small team** (not sourced; based on how the pipelines are known to work):
  - The custom ocean shader and all materials must be rewritten or ported.
  - The renderer features must be rewritten.
  - Low-end hardware support gets worse.
  - The team would be betting on a frozen pipeline.
- **The likely better path:** stay on URP and port the HDRP cloud algorithm, as jiaozi158 shows is feasible under MIT, into a Render Graph renderer feature. Then watch for URP's upcoming physical sky.

### Gaps
- Unity's URP physical sky has no release version or date in the strategy page.
- I found no official cost figures for migrating from URP to HDRP.
