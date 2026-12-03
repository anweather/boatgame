# Detail at a distance: what changes with distance today, and where "distance" is flat

Audit of branch `u1-sailing-test` (tip f7c12f92), read only. Nothing was run: every finding is from reading the
code. Where a result on screen is predicted rather than read, it is marked **guess** or "from the code, not seen".
Paths are under `unity/Assets/Boat/` unless they start with another folder. "Flat" = measured in x and z only
(height ignored). "3D" = true distance from the eye. "The eye" = `Camera.main.transform.position`.

Numbers used below: the world is drawn as a ball of radius 600 km in a new game (`Scripts/Far/WorldShapes.cs:4`),
so the true horizon is sqrt(2 x 600 km x eye height) away: 1.4 km from a standing eye (1.7 m), 3.5 km from a mast
(10 m), 5.7 km from the home hill (27 m), 13.4 km from the forest island's peak (150 m), 24.5 km from 500 m up,
49 km from 2 km up (`Scripts/Far/SphereWorld.cs:14`).

## The short version

1. There is no shared plan. Each system reads the camera itself (62 reads of `Camera.main` in 36 files) and
   picks its own distance, its own way of measuring (flat or 3D) and its own switch (almost always a hard one).
   `Reach.cs` calls itself "the one place for the world's distances" but only holds the islands' and the sea's.
2. Shaders are mostly right (true 3D from the drawn camera). Scripts that decide **what exists** are mostly
   flat: the sea mesh, foam, wake, wet sand, the reef, fish shoals, crest spray, grass patch, the island
   hand-over, building and dropping islands, weather, rain, sound.
3. The world's curve is applied to far islands but not to the sea, the near islands or the village. That is
   fine from deck height and wrong from above: far islands sink under a flat sea.
4. The sea is a 12 km square under the eye. From high up it ends long before the horizon.
5. The clouds are a painting behind everything, made for an eye below them.
6. No LOD switch fades. No `LODGroup` has a fade mode set, though the URP asset allows cross-fade
   (`Assets/Settings/PC_RPAsset.asset:33`) and `Scripts/Look/Shaders/Palm.shader:99` compiles for it.
7. The menu's graphics level changes no distance at all; the Unity quality level's LOD bias (2 on PC) silently
   doubles four of them.

---

## 1. The table: every system that changes with distance

| System | Measured from, and how | Levels and where they switch | Fade or hard? Hysteresis? | Graphics level? |
|---|---|---|---|---|
| **Sea mesh** | The eye's x,z plus up to 20 m ahead, snapped to 1 m (`Scripts/Sea/Sea.cs:598-611`). **Flat.** | One mesh: 0.5 m squares within 48 m, each step 7% bigger, out to 6 km each way (`Sea.cs:45-47`, `Scripts/Far/Reach.cs:7`, `Sea.cs:664-675`). Spacing is by flat distance from the mesh's middle (`Scripts/Sea/Shaders/SeaWaves.hlsl:345-349`). | Continuous. | No |
| **Wave bands dropped** | Mesh spacing, so **flat** from the eye. | A wave fades out where it is shorter than 2 to 4 mesh squares (`SeaWaves.hlsl:288-290`; surf rollers `:338-339`). At 1 km flat the squares are 67 m, so only waves longer than about 130 m are left. | Fade. | No |
| **Sea's far edge** | **Flat** x,z from the drawn camera (`Scripts/Sea/Shaders/Sea.shader:415`). | The sea turns into the horizon's haze between 4.0 and 5.8 km (`Sea.shader:121`), and also where the look reaches the bent horizon (`Sea.shader:411-414`, uses eye height, correct). | Fade. | No |
| **Sea surface look** (ripples, glitter, foam texture, far whitecaps) | **3D** from the drawn camera (`Sea.shader:531`, `surf.z`). | Ripple picture steps at 40 m x 5.3^n (`:590`); smallest ripples gone by 70 m (`:596`); foam bubbles to lumps 20-80 m (`:835-837`); streaks 4-16 m in, out by 120 m (`:850`); far whitecap cover fades in 350-1050 m (`:863`); "far" look 0-400 m (`:562`). | Fades. | No |
| **Foam that stays** | Square centred on the eye's x,z. **Flat.** | 512 m square, 0.5 m texels (`Scripts/Sea/SeaFoam.cs:15-16`, `:99-103`). Outside it: foam only where a crest folds now. | Faded over the last twelfth of the square (`Sea.shader:843`). | No |
| **Wake and ripples round hulls** | Square centred on the eye's x,z. **Flat.** | 128 m square, 12.5 cm texels (`Scripts/Sea/Wake.cs:20-21`, `:131`). Outside it: no wake at all. | Hard edge (`Sea.shader:160-161`). | No |
| **Wet sand** | Square centred on the eye's x,z. **Flat.** | 154 m square (`Scripts/Sea/WetSand.cs:8-9`, `:74-77`). | Hard. | No |
| **Small waves (compute)** | Tiles that repeat everywhere; picked by pixel size in the shader. | Three squares 37, 7.3, 1.45 m (`Scripts/Sea/SmallWaves.cs:23`); blurred copy by screen footprint (`Sea.shader:608-610`). | Fade. Always computed. | No |
| **Crest spray** | Random spots within 90 m of the eye's x,z, at sea level. **Flat** (`Scripts/Sea/Spray.cs:16`, `:235-236`). | Specks under 12 m, mist past 25 m, by **flat** distance (`Spray.cs:32`, `:246-247`). Nothing near the eye: 0.5-3 m, spindrift 4-12 m (3D, `Scripts/Sea/Shaders/Spray.shader:60`). | Random mix; fades near the eye. | No |
| **Hull spray, seas over the deck** | **3D** hull to eye. | Bow and slam spray within 200 m (`Spray.cs:280`, `:317`); awash within 60 m (`:384`). | Hard. | No |
| **Rain round the view** | A 44 m box 4-16 m above the eye; sheets 12-82 m round it (`Spray.cs:369`, `:376-377`). How hard it rains is the weather at the eye's x,z (**flat**, `Scripts/Sky/Sky.cs:460`). | On or off with the weather. No check of height or of being under water. | Fades near the eye (1 m; sheets 6-8 m, `Spray.cs:21-23`). | No |
| **Far rain, storm towers, cloud deck** | Painted in the sky from the drawn camera's place and height (`Scripts/Sky/Shaders/SkyCommon.hlsl:786-790`). | Clouds traced to 60 km (`SkyCommon.hlsl:60`), steps 25 m near to 400 m far (`:794`); deck 25 km, scud 30 km (`:306`, `:345`); weather map 128 km square, 1 km a texel, round the eye (`Sky.cs:173`). No cloud for any look at or below level (`SkyCommon.hlsl:785`). | Smooth. | Level 2 traces whole each frame; else a quarter at a time (`Scripts/Play/Settings.cs:135`, `Scripts/Sky/CloudFeature.cs:53`). Clouds drawn at half size (`CloudFeature.cs:19`). |
| **Cloud shadows on sea and land** | 9 km square round the eye's x,z. **Flat** (`Sky.cs:810-811`, `:842`). | Inside: the picture. Outside: "as over the view" (`Scripts/Air/Shaders/CloudShadow.hlsl:18-20`). | Faded at the edge. | No |
| **Lightning** | **3D** to the eye for brightness and thunder's delay (`Scripts/Sky/Lightning.cs:122`, `:140`); **flat** for the far flash (`:173`). | Half bright at 4 km (`:19`); lights the sea 2.5 km round (`:21`); "far flash" from 6 km (`:37`); storms looked for to 60 km (`:330`). The bolt is a plain line with no far-off handling (`Scripts/Sky/Shaders/Bolt.shader:34-41`), so it is cut by the camera's 8 km far plane. | Smooth, but the bolt is cut. | No |
| **Fog bank's wall** | Sampled outward from the eye's x,z. **Flat** (`Scripts/Sky/SkyFog.cs:98-99`, `:124-131`). Wall stands -4 to 80 m high (`SkyFog.cs:9`). | Eased over 0.5 s. | Smooth. | No |
| **The air (haze)** | **3D** in every shader (`Scripts/Air/Shaders/Air.hlsl:31-34`). The air itself is the weather at the eye's x,z. | Clear day: half lost at 41 km; damp grey 12.5 km; storm's edge 913 m; storm 457 m (`docs/backlog/LOG.md:8122-8125`; `Scripts/Air/Air.cs:6`). | Smooth. | No |
| **Islands: built and dropped** | Each eye's x,z to the island's edge. **Flat** (`Scripts/Land/Islands.cs:370-374`, `:298`, `:313-314`). | Built within 3.2 km, dropped past 4.6 km (`Reach.cs:8`). | Hysteresis: yes (1.4 km). | No |
| **Islands: itself or its far shape (hand-over)** | Eye's x,z to the island's **centre. Flat** (`Islands.cs:175`). | Forest island 1.2 km, every other 2.0 km (`Reach.cs:8`, `:12-14`). | **Hard, no hysteresis** (one threshold; the old fade was removed, `unity/docs/islands-and-land.md:197`). | No |
| **Island ground** | Unity `LODGroup`: 3D from the drawn camera to the island's centre. | Fine grid to 800 m, coarse to 4.2 km, then nothing (forest island: coarse for ever) (`Reach.cs:9`, `Islands.cs:644-647`). On PC all x2: 1.6 km, 8.4 km. | Hard. | **Quality level:** LOD bias 2 on PC, 1 on Mobile (`unity/ProjectSettings/QualitySettings.asset:36,90`). Field of view is corrected for (`Islands.cs:185-194`). |
| **Palms** | `LODGroup` per palm, 3D. | Full to 140 m, simple to 2.52 km, then gone (`Reach.cs:9`, `Islands.cs:756-759`). On PC: 280 m, 5.04 km. | Hard. | LOD bias, as above. |
| **Far island shapes** | Wanted by flat distance **and eye height** (`Scripts/Far/FarShapes.cs:106-108`, `Reach.cs:40-54`); drawn out to where the top goes under the curve from the eye's height, or the air hides it, or 40 km (forest 60) (`Reach.cs:10`, `:34`). | 4 m grid (forest 8 m) with crowns (`Scripts/Far/IslandFar.cs:7`, `Scripts/Far/ForestFar.cs:7`). Past 7 km drawn nearer and smaller (`Air.hlsl:36-44`). Looked for again every 250 m moved or 25 m climbed (`FarShapes.cs:12`, `:108`). Two made at a time (`:11`). | Pops in when made. Dropped at 1.2x (hysteresis). | No |
| **Forest trees** | **3D**, eye to each 64 m square of trees (`Scripts/Land/ForestStand.cs:197`). | Whole tree and real shadows under 240 m, plain tree past it; undergrowth under 110 m; off-screen squares kept within 120 m for their shadows (`ForestStand.cs:7`, `:198-201`). No far limit while the island is shown as itself. | Hard. None. | No |
| **Beach and inland plants** | **3D**, eye to each 48 m square (`Scripts/Land/PlantStand.cs:123`). | Small kinds under 90 m, the rest under 220 m, then gone (`PlantStand.cs:9`, `:124-126`). | Hard. None. | No |
| **Grass** | Patch: within 30 m of the eye's x,z, **flat** (`Scripts/Look/GrassShells.cs:43-48`, `Scripts/Look/GrassPlan.cs:12`). Fade: **3D** from the drawn camera (`Scripts/Look/Shaders/Grass.shader:84-85`). | Fades 12 to 24 m. **Not drawn at all when the eye is above 120 m above sea level** (`GrassPlan.cs:15`, `GrassShells.cs:47`). Patch rebuilt every 6 m moved. | Fade; the 120 m rule is hard. | No |
| **Thatch on roofs** | **3D**, eye to the roofs' box (`Scripts/Land/BuildingKit.cs:52`). | Drawn under 600 m (`BuildingKit.cs:21`). | Hard. | No |
| **Village (huts, dock)** | `LODGroup`, 3D. | Gone under 1% of screen height (`Scripts/Land/Village.cs:144-148`); smoke and fire glow always drawn (`:142-147`). Not part of the island's hand-over. | Hard. | LOD bias. |
| **Shrine** | `LODGroup`, 3D. | Gone under 0.6% of screen height (`Scripts/Land/Shrine.cs:200-201`). | Hard. | LOD bias. |
| **Dug sand, footprints, sandcastles' ground** | The **body's** place when ashore, else the eye (`Scripts/Land/SandPatch.cs:214`). | One 32 m square (`Scripts/Land/SandPatchPlan.cs:7-9`), moved every 4 m; let go when the body is 30 m above the ground (`SandPatch.cs:217`). | Hard. | No |
| **Loose things, torches, flotsam** | Nothing: always drawn. Torch light reaches 22 m (`Scripts/Land/Torch.cs:42`). | - | - | No |
| **Birds** | Colonies: **flat** within 1.5 km (`Scripts/Life/Birds.cs:97`, `:106`). Each bird: **3D** (`:153`). | A bird gets a body within 1.5 km (`Birds.cs:23`). Drawn 1.7x life size. | Hard. | No |
| **Fish** | Shoals: **flat** within 70 m (`Scripts/Life/Fish.cs:98`). Drawing: **3D** within 100 m (`:231`). | (`Fish.cs:18`). | Hard. | No |
| **Reef growth** | Eye's x,z. **Flat** (`Scripts/Life/Reef.cs:73`, `:103-104`). | 28 m patches within 70 m (98 m at most); one new patch built a frame (`Reef.cs:21-22`, `:116`). | Hard; builds in over frames. | No |
| **Forest island's cloud cap and rain curtain** | Always drawn as shapes in the world (`Scripts/Sky/ForestBeacon.cs:86-123`); worked out within 70 km flat (`Scripts/Sky/SkyForestCap.cs:7`, `:16`). | One level. Drawn nearer past 7 km like far islands (`Scripts/Far/Shaders/FarCap.shader:64`). | None. | No |
| **Shadows** | 3D from the drawn camera (URP). | End at 50 m; two bands, split at 12.5 m (`Assets/Settings/PC_RPAsset.asset:57-59`). Mobile: one band. Beyond: only the tint baked into the ground under trees (`Scripts/Land/Shaders/Land.shader:255`, `:276`). | URP's own fade at the edge. | Quality level picks the asset. |
| **Camera** | - | Near 0.05 m, far 8 km (`Editor/SailingTestBuilder.cs:238-239`). | Hard cut. | No |
| **Underwater** | The body's depth when the eye is within 2.5 m of the body, else the eye's (`Scripts/Sea/Underwater.cs:165-172`). Off in third person (`:114`). | See about 22 m (`Underwater.cs:19`, `:35`); light falls off every 8 m down (`:17`). | Smooth. | No |
| **Sound** | The camera (the listener is on it, `SailingTestBuilder.cs:240`). Sea wash, wind and rain loudness: the weather and depth at the eye's x,z, **no height** (`Scripts/Sound/SeaSound.cs:137-144`). Surf: the bed at the eye's x,z (`Scripts/Sound/WorldSound.cs:124-125`). | Voices 1-26 m, horn 12-260 m (`Scripts/Net/NetVoice.cs:23`); fire 70 m (`WorldSound.cs:98`); bird cries 260 m, colonies looked for 2.5 km flat (`WorldSound.cs:7`); boat sounds 60 m (`SeaSound.cs:147`); other sounds 2-120 m by default (`Scripts/Sound/Voices.cs:78`). | Smooth curves. | No |
| **Other players and boats** | Nothing by distance. | Everything is sent to everyone (`Scripts/Net/NetSailor.cs:15-33`). Bodies always animate, even off screen (`Scripts/Look/RobotBody.cs:63`, `:102`). | - | No |
| **Physics** | Nothing by distance. No sleeping or far-off simplifying of boats was found (**guess** that none exists: searched `Scripts/Boats`, `Scripts/Play` for sleep/simulate). | - | - | No |
| **Wind lines** | 45 m round the eye, 3D (`Scripts/Sea/WindLines.cs:16`, `:137`, `:173`). | Fade. | Smooth. | No |
| **Swell bending round islands, storm swell** | Eye's x,z, looked again every 2 s or 250 m (`Sea.cs:176`, `:208-219`); storms every 5 s (`:185`). **Flat**, correctly (it is about the sea). | - | - | No |
| **Menu "Detail"** | - | 0: picture drawn at 75% size. 1: normal. 2: clouds traced whole (`Settings.cs:132-135`). **Changes no distance.** | - | - |

---

## 2. Where they disagree, near to far

On one scale (PC, LOD bias 2, 60 degree view). **F** = flat, otherwise 3D.

| Distance | What switches |
|---|---|
| 12-24 m | grass fades out |
| 12-25 m F | crest spray becomes mist |
| 12.5 m / 50 m | shadow bands; shadows end |
| 20-80 m | foam bubbles become lumps |
| 32 m | dug sand square |
| 48 m F | sea's finest mesh ends |
| 64 m F | wake ends (hard) |
| 70-98 m F | reef ends (hard); fish shoals 70 F / 100 |
| 77 m F | wet sand ends |
| 90 m | small plants end (hard) |
| 110 m | forest undergrowth ends (hard) |
| 220 m | all beach and inland plants end (hard) |
| 240 m | forest trees become plain (hard) |
| 256 m F | lasting foam ends |
| 280 m | palms become simple (hard) |
| 350 m-1 km | far whitecaps fade in |
| 600 m | thatch ends (hard) |
| 1.2 km F | forest island becomes its far shape (hard, no hysteresis) |
| 1.5 km | birds |
| 1.6 km | island ground becomes coarse (hard) |
| 2.0 km F | every other island becomes its far shape (hard, no hysteresis) |
| 3.2 / 4.6 km F | island built / dropped |
| 4.0-5.8 km F | sea fades into haze |
| 4.5 km F | cloud shadows end |
| 5.0 km | simple palms end (never reached level: far shape took over at 2 km) |
| 6 km F | sea mesh ends |
| 7 km | far shapes drawn nearer |
| 8 km | camera's far plane |
| 8.4 km | coarse ground would end (past the far plane) |
| 25-60 km | cloud deck, scud, clouds, far shapes, clear air |

The mismatches:

- **Shadows end at 50 m, but trees are told to cast them out to 240 m** (`ForestStand.cs:199-205`), and plants to
  220 m. The work past 50 m shows nothing. (**Guess** on cost: each stand is one draw with the whole island as
  its box, `ForestStand.cs:222`, so Unity cannot drop the far ones from the shadow pass.)
- **Grass ends at 24 m; its neighbours end at 90, 110, 220 and 240 m.** A meadow's edge is 24 m from you while
  ferns beside it run to 90 m.
- **On the same island, four hard switches at four distances:** plants 220 m, trees 240 m, palms 280 m, thatch
  600 m. None fades. Each is a visible pop on its own; together they are a rolling line of pops as you walk.
- **Plants vanish at 220 m but the island does not hand over until 1.2 or 2 km.** Between 220 m and 2 km a low
  island has palms and ground but no bushes, no undergrowth, no rocks' companions. From a boat 300 m off the beach
  the island is barer than it is from 2.1 km (the far shape carries crowns, `IslandFar.cs:12-21`).
- **Forest trees have no far limit** while the island is itself (`ForestStand.cs:195-202`); the hand-over at
  1.2 km is what ends them. Flat hand-over, 3D trees: see section 3.
- **The hand-over is measured to the island's centre, the ground's LOD to the island's centre, build and drop to
  the island's edge.** Three rules for one island.
- **The far shape is bent by the world's curve; the island itself, the village and the sea are not**
  (`Scripts/Far/Shaders/FarIsland.shader:60` uses `EarthBent`; `Scripts/Land/Shaders/Land.shader`, `Scripts/Sea/Shaders/Sea.shader`,
  `Scripts/Look/Shaders/ForestTree.shader` do not). So at the hand-over the island steps down: 3.3 m at 2 km, 1.2 m at 1.2 km
  (distance squared / 1,200 km). **The village is not part of the island's parts** (it has its own `LODGroup`,
  `Village.cs:144`), so past 2 km the huts and dock stay at their true height over an island drawn lower: 5 m
  too high at 2.5 km, 21 m at 5 km. From the code, not seen; at 5 km a hut is under a pixel, but the fire's glow
  is always drawn (`Village.cs:142-147`).
- **Reef 70 m, underwater sight 22 m, clear shallows seen from above far further.** Under water the reef's edge
  is hidden. From a boat or a hill it is not.
- **Wake 64 m, hull spray 200 m.** Another boat 100 m off throws spray but leaves no wake.
- **Birds 1.5 km, their island's hand-over 2 km.** Fine. Bird cries 260 m. Fine.
- **Lightning bolts are cut at 8 km** while the flash in the cloud and its thunder reach 60 km.
- **Cloud shadows 4.5 km, sea 6 km, islands 40 km.** Past 4.5 km the sea and far islands are lit "as over the
  view": under a cloud, every far island is dull, in sun every far island is bright.

### What the "much less fog" change (B242) uncovered

B242 doubled how far you see (`docs/backlog/LOG.md:8116-8125`; `Air.cs:6`). Half of a dark shape is now lost at:
clear day 41 km (was 20.6), damp grey day 12.5 km (was 6.2), storm's edge 913 m (was 457), storm 457 m (was 229).

- **Storm's edge / grey day:** the 1.2 km and 2 km hand-overs used to be inside the murk (under 1% of the island
  left at 1.2 km); now about 30% is left at 1.2 km and 4% at 2 km. The swap is now seen in the very weather that
  used to hide it.
- **Damp grey day:** the sea's own fade into haze (4-5.8 km) and the coarse ground (1.6 km) used to sit at or past
  "half lost"; now they are well inside clear sight.
- **Clear day:** islands at 20-40 km are plainly seen. Their far shapes pop in two at a time as they are made
  (`FarShapes.cs:11`, `:159-167`), and the sea they should stand in ends at 6 km (see below).
- **Never hidden by fog, before or after:** grass 24 m, plants 220 m, trees 240 m, palms 280 m, thatch 600 m.

---

## 3. Spherical distance: where flat measuring goes wrong high up or deep down

Ranked by how visible. All from the code, not seen in a build.

### A. The sea ends before the horizon (worst)

The sea is one 12 km square under the eye (`Sea.cs:627`, `Reach.cs:7`) and fades to haze between 4 and 5.8 km of
**flat** distance (`Sea.shader:121`, `:415`). That was sized for an eye a few metres up, whose horizon is 1.4 to
3.5 km off. Past the square the sky shader paints "the horizon's colour" for every look below level
(`Scripts/Sky/Shaders/Sky.shader:170`), and a flat dark shade below a steeper angle (`Sky.shader:168`,
`CloudFeature.cs:78-87`).

| Eye height | True horizon | Sea is drawn to | What you see |
|---|---|---|---|
| 27 m (home hill) | 5.7 km | 4-5.8 km | about right |
| 150 m (forest peak) | 13.4 km | 4-5.8 km | a thin pale band (about 0.2 degrees) under the horizon |
| 500 m | 24.5 km | 4-5.8 km | pale band 2.5 to 5 degrees deep |
| 2 km | 49 km | 4-5.8 km | a disc of sea below you; a pale band 14 to 22 degrees deep round it |
| over 8 km | - | nothing | the far plane cuts the sea, the islands and everything real; only sky colour and far shapes are left |

Far island shapes are still drawn in that band (they reach 40 km and are rightly tested against the bent sea
using the eye's height, `FarIsland.shader:19-28`), so from high up they stand in haze with no sea round them.

### B. Far islands sink under a flat sea when seen from above

The far shape is lowered by distance squared / 2R (`Air.hlsl:36-39`); the sea mesh is flat. From deck height
that hides an island's foot behind the horizon, as meant (`unity/docs/islands-and-land.md:214-217`). From above
there is no horizon to hide behind: the island is simply drawn under the water. Lowered by 3.3 m at 2 km, 7.5 m
at 3 km, 13 m at 4 km, 21 m at 5 km. A 10 m cay is wholly under the flat sea past 3.5 km; the home island
(27 m, `Scripts/Sea/IslandPlan.cs:108-109`) past 5.7 km.

### C. The clouds are made for an eye below them

Cloud base 1.5 km, tops to 11 km (`Scripts/Sky/SkyFigures.cs:14`). The clouds are painted on the sky behind
everything. No cloud is drawn for a look at or below level (`SkyCommon.hlsl:785`), so from above the base
there are no clouds beneath you. Above the base the march starts **behind** the eye (`SkyCommon.hlsl:788`,
`:795`: the distance to the base's shell is negative from outside it), so cloud that is below and behind you is
painted ahead and above (**guess**, read from the arithmetic). You can never fly into a cloud; a storm tower
never passes in front of an island or another player.

### D. Weather round you ignores height and depth

Rain falls round the eye whatever its height (`Spray.cs:356-371`, weather read flat at `Sky.cs:460`): above the
clouds, and under water (drops are placed 4-16 m above the eye with no test for the surface). The sea's wash
and the rain are as loud at 2 km up as on deck (`SeaSound.cs:137-144`). The sun is dimmed by "the cloud over
the view" (`Sky.cs:806-807`) even when the eye is above that cloud. Wind lines are drawn round the eye under
water too (`WindLines.cs:95-100`, no test).

### E. Straight up over an island (flat hand-over, 3D parts)

Hand-over is flat to the centre (`Islands.cs:175`), so over the island it never hands over, while its parts
drop out by 3D distance: thatch at 600 m, plants 220 m, palms simple at 280 m and **gone at 5 km**, ground to
8.4 km (cut at 8 km by the far plane). The far shape is not drawn because the island counts as "shown near"
(`FarShapes.cs:114`). So from 5 km up the island is bald; on the Mobile quality level (bias 1) palms go at
2.5 km and **the whole low island vanishes at 4.2 km** with nothing in its place (`Islands.cs:647`,
`QualitySettings.asset:36`).
The other way: an island 2.1 km off flat but seen from 2 km up is 2.9 km away and gets the far shape, fine.

### F. Grass: the 120 m rule

Grass is skipped when the eye's height **above sea level** is over 120 m (`GrassShells.cs:47`), not above the
ground. The forest island's peak is 150 m (`IslandPlan.cs:582`, `:192`). Standing on ground above about 118 m,
there is no grass. And flying 30 to 120 m over grass, all eight layers of the patch are drawn under you and
faded to nothing by the shader's 3D fade (`Grass.shader:84-85`): full cost, nothing seen.

### G. Reef, wake, foam, wet sand, fish: discs under the eye

All centred on the eye's x,z. From a mast or the air you see their edge as a circle or square under you: reef
within 70-98 m (`Reef.cs:103-104`), wake within 64 m (`Wake.cs:131`), wet sand 77 m, lasting foam 256 m. From
100 m up, each still runs at full detail (12.5 cm wake texels, 0.5 m sea mesh, `Sea.cs:45`) that cannot be
seen. Spray is still thrown on the sea 90 m round the point below you (`Spray.cs:235-236`).

### H. Keyed to the body or the eyes, not the drawn camera

- Every script reads the camera in `Update`, when it is at the **eyes**. Third person moves it 3 m back and
  0.45 m up only while it draws (`Scripts/Play/ThirdPersonView.cs:34-49`, `Scripts/Play/ThirdPerson.cs:6`).
  Distances are off by at most 3 m: harmless. But **plants are culled against the eyes' view** before the camera
  moves back (`PlantStand.cs:118`, `:124`): a 48 m square of plants wholly behind your eyes is skipped though
  the drawn camera, 3 m back, can see its nearest plants at the screen's sides. Forest trees have a guard
  (always drawn within 120 m, `ForestStand.cs:198`); plants do not.
- Underwater is switched off whenever third person draws (`Underwater.cs:114`), and the third-person camera is
  held 0.35 m above the sea (`ThirdPerson.cs:19`, `Sailor.cs:695`). A diving body in third person is under an
  opaque sea, seen from above.
- Underwater uses the **body's** depth while the eye is within 2.5 m of it (`Underwater.cs:169-170`). Flying
  sets that depth to 0 and never updates it (`Sailor.cs:358`, `:474-478`), so **flying below the surface does
  not show the underwater look**. Flying is not a way to test diving.
- Dug sand follows the body, not the camera (`SandPatch.cs:214`). Right for now.
- The overview camera (`Scripts/Play/BoatCamera.cs:9-10`, up to 80 m from the boat) moves the real camera, so
  everything follows it, including the 128 m wake square: at 80 m back the boat is near the square's edge.

### The 8 to test in a build

Flying: debug menu, "Fly"; jump rises, run is 60 m/s (`Scripts/Play/Flight.cs:6`). The home island's centre is
x 0, z 300; the forest island is 6 km from the dock on bearing 025 (about 2.5 km east, 5.4 km north)
(`IslandPlan.cs:108`, `:169`, `:178`). Clear day unless said.

1. **The sea's edge.** Over open water off the dock, rise to 500 m, then 2 km. Look at the horizon all round.
   Expect: the sea fades to a pale band 4 to 6 km out, far short of the horizon; at 2 km it is a disc under you.
   Far islands stand in the band with no water round them.
2. **Drowned islands.** From 1 km above the dock, look at any low island 3 to 5 km off, and at the forest
   island. Expect: beaches and low ground under the water; a small cay gone. Sink to deck height: it comes back.
3. **Clouds from above.** On a cloudy day rise past 1.5 km to 3 km. Look down: expect no clouds below, only
   sea and haze. Look up and around: expect cloud that does not match where you are (**guess**).
4. **Rain and sound in the sky.** Under a rain cloud, rise to 2 km. Expect: rain still falling round you above
   the cloud base, the sea's wash and rain as loud as on deck, the light still storm-dim.
5. **Straight up over the home island** (x 0, z 300). Watch as you rise: plants gone at 220 m, palms change at
   280 m, thatch gone at 600 m, ground coarsens at 1.6 km, **palms gone at 5 km (bald island)**, everything real
   gone at 8 km. Each is a pop, not a fade.
6. **Grass on the forest island's summit.** Land on the peak (150 m). Expect no grass above about 118 m of
   ground height; walk down and it snaps on.
7. **The reef's disc.** Hover 60 to 100 m over the home island's reef (190 m out from x 0, z 300). Expect reef
   growth only in a rough circle 70 to 100 m round the point below you, filling in a patch a frame as you move;
   likewise from the home hill the lagoon's far side has no reef.
8. **The hand-over.** Sail or fly low along a circle 1.2 km from the forest island's centre (about 600 m off
   its shore), and 2 km from the home island's centre. Expect: the island flicking between itself and its
   plainer far shape as you cross the line, stepping 1 to 3 m down, with no fade; worst on a grey day near a
   storm, which used to hide it. At 2.5 km from home look for the dock and huts sitting higher than the land.

Also worth a look in third person: walk on a planted beach and watch the screen's lower corners for plants
blinking out as you cross a 48 m grid line.

---

## 4. How flying and third person are built, and who follows what

**Flying** (B243): `Scripts/Play/Flight.cs` is plain arithmetic (move where you look, 12 m/s, 60 m/s running, no
floor, no ceiling). `Sailor.Fly` and `Sailor.FlyAbout` move the **body** (`Sailor.cs:350-379`); the camera is
set at the body's eyes as always (`Sailor.cs:826`). So in flight the eye and the body are one place: nothing
is "left behind". What breaks in flight is height, not eye-versus-body.

**Third person** (B244): `Sailor.PlaceDrawnView` works out a point 3 m behind and 0.45 m over the eyes, pulled
in by walls and sails, kept 0.35 m over the sea (`Sailor.cs:672-696`, `ThirdPerson.cs:6-19`).
`ThirdPersonView` moves the camera there just before it draws and puts it back after
(`ThirdPersonView.cs:34-49`). So:

- **Follow the drawn camera** (right): everything in shaders (`_WorldSpaceCameraPos`: haze, sea look, grass
  fade, spray's near fade, far shapes' bend), Unity's own culling, every `LODGroup`, shadows.
- **Follow the eyes** (at most 3 m off): the sea mesh's place, foam, wake and wet-sand squares, grass patch,
  reef, fish, birds, trees and plants (their distance and their culling), rain box, far shapes, weather, sound.
- **Follow the body:** dug sand (`SandPatch.cs:214`), underwater depth (`Underwater.cs:169-170`).
- **Helpers that know about it:** only `ThirdPersonView.DrawnAt`, `.Seen`, `.Draws`
  (`ThirdPersonView.cs:28-63`), used by the screen marks (`Scripts/Play/HelmHud.cs:295-339`) and the
  underwater switch (`Underwater.cs:114`). No drawing system asks where the picture is drawn from.

---

## 5. Raw material for one plan of detail at a distance

### What is shared today

- `Scripts/Far/Reach.cs` (plain C#, in the core, `core/World/World.csproj:18`, tested by
  `Editor/Tests/ReachTests.cs`): the sea's reach, the islands' distances, `Share` (distance to share of screen
  for a field of view), `Horizon`, `OverHorizon` (eye height and top height), `SeenTo`. The right seed for a
  shared table, and it already takes eye height.
- `Scripts/Air/Air.cs` / `Scripts/Air/Shaders/Air.hlsl`: one model of how much of a thing is left at a 3D distance
  (`Air.Seen`, `AirSeen`), used by every shader. `Reach.AirSeenTo` turns it into "how far until 1/255 is left"
  (`Reach.cs:24-30`). This is the natural "the air hides it by here, so stop drawing" rule; only far shapes use it.
- `Islands.Eyes` (`Islands.cs:370-380`): a list of eyes, but as flat x,z.
- `ThirdPersonView.DrawnAt(camera)`: where the picture is drawn from.
- **Missing:** a single "the eye" (place, height over sea, height over ground, under water or not, drawn-from
  point); a 3D distance helper; band names; any budget (counts or milliseconds per band); any fade helper; any
  hysteresis helper. 36 files each call `Camera.main` and do their own arithmetic.

### Candidate constants for one table

**Near (hands and deck, under about 30 m)**

| Name | Value | Where |
|---|---|---|
| grass fade from / to | 12 / 24 m | `Scripts/Look/GrassPlan.cs:12` |
| grass patch moved by | 6 m | `GrassPlan.cs:12` |
| grass highest eye | 120 m above sea | `GrassPlan.cs:15` |
| spray clear / full | 0.5 / 3 m | `Scripts/Sea/Spray.cs:30` |
| spindrift clear / full | 4 / 12 m | `Spray.cs:26` |
| rain clear; sheets clear / full | 1; 6 / 8 m | `Spray.cs:21-23` |
| crest mist from / all | 12 / 25 m | `Spray.cs:32` |
| rain box | 44 m wide, 4-16 m up | `Spray.cs:369` |
| shadow split / end | 12.5 / 50 m | `Assets/Settings/PC_RPAsset.asset:57-59` |
| foam bubbles to lumps | 20-80 m | `Scripts/Sea/Shaders/Sea.shader:835-837` |
| smallest ripples gone | 70 m | `Sea.shader:596` |
| underwater sight; light falls | 22 m; 8 m | `Scripts/Sea/Underwater.cs:17-19` |
| torch light | 22 m | `Scripts/Land/Torch.cs:42` |
| voice near / far | 1 / 26 m | `Scripts/Net/NetVoice.cs:23` |
| dug sand square; leaves above | 32 m; 30 m | `Scripts/Land/SandPatchPlan.cs:7-9`, `SandPatch.cs:217` |
| third person back / over | 3 / 0.45 m | `Scripts/Play/ThirdPerson.cs:6` |
| camera near plane | 0.05 m | `Editor/SailingTestBuilder.cs:238` |

**Middle (islands and boats about, 30 m to about 3 km)**

| Name | Value | Where |
|---|---|---|
| sea fine step / half / growth | 0.5 m / 48 m / 1.07 | `Scripts/Sea/Sea.cs:45-47` |
| wind lines reach | 45 m | `Scripts/Sea/WindLines.cs:16` |
| awash; boat sound | 60 m; 60 m | `Spray.cs:384`, `Scripts/Sound/SeaSound.cs:147` |
| wake square | 128 m | `Scripts/Sea/Wake.cs:20-21` |
| reef patch / within | 28 / 70 m | `Scripts/Life/Reef.cs:21-22` |
| fish within (+30 drawn) | 70 m | `Scripts/Life/Fish.cs:18`, `:231` |
| wet sand square | 154 m | `Scripts/Sea/WetSand.cs:8-9` |
| crest spray reach | 90 m | `Spray.cs:16` |
| plants small / all; square | 90 / 220 m; 48 m | `Scripts/Land/PlantStand.cs:9` |
| forest undergrowth / shadows kept / whole; square | 110 / 120 / 240 m; 64 m | `Scripts/Land/ForestStand.cs:7` |
| palm full to | 140 m (x LOD bias) | `Scripts/Far/Reach.cs:9` |
| hull spray | 200 m | `Spray.cs:280`, `:317` |
| foam square | 512 m | `Scripts/Sea/SeaFoam.cs:15-16` |
| bird cries; horn far; whirlpool | 260; 260; 260 m | `Scripts/Sound/WorldSound.cs:7`, `NetVoice.cs:23`, `Scripts/Sea/Whirlpools.cs:9` |
| sea "far" look | 400 m | `Sea.shader:562` |
| far whitecaps | 350-1050 m | `Sea.shader:863` |
| thatch | 600 m | `Scripts/Land/BuildingKit.cs:21` |
| ground fine to | 800 m (x LOD bias) | `Reach.cs:9` |
| hand-over tall / low | 1.2 / 2.0 km | `Reach.cs:8` |
| birds | 1.5 km | `Scripts/Life/Birds.cs:23` |
| palms simple to | 2.52 km (x LOD bias) | `Reach.cs:9` |
| sea flash reach; colonies heard | 2.5 km; 2.5 km | `Scripts/Sky/Lightning.cs:21`, `WorldSound.cs:7` |
| village / shrine cut-off | 1% / 0.6% of screen | `Scripts/Land/Village.cs:148`, `Scripts/Land/Shrine.cs:201` |
| LOD bias | 2 (PC), 1 (Mobile) | `unity/ProjectSettings/QualitySettings.asset:36,90` |

**Far (horizon, storms, 3 km and beyond)**

| Name | Value | Where |
|---|---|---|
| island built / dropped | 3.2 / 4.6 km | `Reach.cs:8` |
| sea edge hazed from / to | 4.0 / 5.8 km | `Sea.shader:121` |
| lightning half bright | 4 km | `Lightning.cs:19` |
| coarse ground to | 4.2 km (x LOD bias) | `Reach.cs:9` |
| cloud shadow square | 9 km | `Scripts/Sky/Sky.cs:810` |
| sea reach | 6 km | `Reach.cs:7` |
| far flash from | 6 km | `Lightning.cs:37` |
| bounds shrunk from; drawn at | 6.5; 7 km | `Reach.cs:7` |
| camera far plane | 8 km | `SailingTestBuilder.cs:239` |
| storm spacing; cloud radius | 8 km; 5.2 km | `Scripts/Sky/Storms.cs:37`, `:41` |
| far shape look again: moved / higher | 250 m / 25 m | `Scripts/Far/FarShapes.cs:12` |
| far shape step low / forest | 4 / 8 m | `Scripts/Far/IslandFar.cs:7`, `Scripts/Far/ForestFar.cs:7` |
| far shape seen to low / tall | 40 / 60 km | `Reach.cs:10` |
| air reach clear / damp | 60 / 18 km | `Scripts/Air/Air.cs:6` |
| forest cap worked out to | 70 km | `Scripts/Sky/SkyForestCap.cs:7` |
| world radius | 600 km | `Scripts/Far/WorldShapes.cs:4` |

**Sky**

| Name | Value | Where |
|---|---|---|
| cloud base / top | 1.5 / 11 km | `Scripts/Sky/SkyFigures.cs:14` |
| cirrus height | 11.5 km | `Scripts/Sky/Shaders/SkyCommon.hlsl:912` |
| cloud march farthest; steps | 60 km; 25-400 m, 220 at most | `SkyCommon.hlsl:60`, `:794`, `:806` |
| deck reach; scud farthest | 25; 30 km | `SkyCommon.hlsl:345`, `:306` |
| rain to horizon | 50 km | `SkyCommon.hlsl:908` |
| weather map | 128 texels, 1 km each | `Sky.cs:173` |
| cloud flash reach / farthest | 1.5 / 5.5 km | `SkyCommon.hlsl:20`, `:25` |
| clouds drawn at | half size; whole or a quarter a frame | `Scripts/Sky/CloudFeature.cs:19`, `:53` |
| sea hides sky below | from 2.4 km out | `CloudFeature.cs:85-86` |
| fog wall low / high | -4 / 80 m | `Scripts/Sky/SkyFog.cs:9` |

### What a single plan would need to settle (from the findings above)

1. One "eye": drawn-from place, height over sea, height over ground, under water or not; every system asks it.
2. One rule for distance: 3D from that eye, with the sea's and weather's own flat questions kept apart.
3. The sea reaching the horizon for the eye's height (or a far strip past the mesh), and one choice about the
   world's curve: bend everything or nothing.
4. Named bands with one switch distance each per kind of thing, a fade at every switch, and hysteresis.
5. The air as a cut-off ("hidden by here") for more than far shapes.
6. A sky that has an inside and an above.
7. The graphics level actually moving the table (today it moves none of it).
