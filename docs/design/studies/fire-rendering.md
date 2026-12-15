# How to draw convincing fire: a study (X35)

The fire has had four rounds of work (X31 to X34). The best case, the village bonfire at night, now scores about 8 out
of 10 against a photo. Most cases score 6 or 7, and the user is "still not happy". The flames still look like separate,
stylized teardrops and petals, not like fire. This study looks at how shipped games and good real-time demos draw fire
and why their fire looks real. It then says why ours looks stylized and recommends one path, with steps a builder
can take one at a time, each checked with a picture against a photo.

- **As read:** `develop` at `f195650c4`, 2026-12-15: `Land/CLAUDE.md` ("How fire looks"), `Land/Shaders/Flame.shader`,
  `Land/Shaders/Smoke.shader`, `World/FlameLife.cs`; the reports on issues #1089 (X31), #1090 (X32), #1093 (X33) and
  #1095 (X34); the sheets `unity/Builds/pictures/X31` to `X34` (`for-user.jpg`) and their photos in `refs/`.
- **Marked** *(checked)* where I read it in our code or a source, and *(inferred)* where it is my reading.

## In short

Our flames are drawn one particle at a time. Each particle is a whole flame shape (a root, a taper and a torn tip)
painted by noise in `Flame.shader`. Many of these whole shapes overlapping read as a bunch of petals, because real
fire is not made of flame-shaped pieces: it is one sheet of burning gas whose outline is torn by the flow at every
scale at once. On top of that the game has **no bloom and no tonemapping**, so the fire's brightest parts are cut off
flat at white-yellow and nothing glows past their edges. Real fire in a photo blows out to white in its core and
glows into the air around it.

**Recommendation:** first give fire real brightness, a colour taken from the temperature of a hot body, and bloom.
Then draw the flames from **flipbooks we bake ourselves**: our own small fluid simulation of a fire, run in a tool from
numbers and the seed, saved as a sheet of frames, and played on a few large particles. This is how most shipped games
draw fire, and it fits our rule that textures are made from numbers. A volumetric fire (one drawn by stepping through a
3D cloud in every pixel) is not worth its cost for us now. The build plan is at the end.

## The words used here

- **Particle:** one small picture, usually a square always turned to face the camera (a *billboard*), drawn many times
  by Unity's particle system. Ours are drawn by `Flame.shader` and `Smoke.shader`.
- **Additive blending:** a particle's colour is added to what is behind it, so it can only brighten. **Premultiplied
  blending** (`Blend One OneMinusSrcAlpha`) lets one particle both add light and cover what is behind it. Our flames use
  premultiplied blending since X33.
- **HDR (high dynamic range):** colours brighter than white (above 1.0) are kept in the picture, not cut off.
  **Tonemapping** squeezes those values back into what a screen can show, softly, as a camera does. **Bloom** spreads
  light from the brightest pixels into their neighbours, as a lens and the eye do.
- **Flipbook (or sprite sheet):** a texture holding many frames of an animation in a grid, such as 8 by 8 frames. A
  particle plays it by stepping through the frames.
- **Motion vectors:** a second texture saying, for each pixel, which way the picture moves to reach the next frame.
  With them, a shader can slide one frame into the next instead of fading between them, so few frames play smoothly.
- **Fluid simulation:** a grid of cells, each holding the speed, heat and smoke of the gas there, stepped forward in
  time. Hot gas rises, swirls and cools. Baked offline, its frames become a flipbook.
- **Ray marching (volumetric):** for each pixel, step along the ray from the eye through a 3D box and add up the
  glow and the smoke met at each step.
- **Blackbody colour:** the colour a hot object glows at a given temperature: dull red near 1000 K, orange near 1500 K,
  yellow near 2000 K, white near 6500 K. Soot in a flame glows close to this.
- **Soft particles:** a particle fades where it meets the ground or a wall, so no hard line shows where the flat
  picture cuts into the scene. We have this (`SoftOnTheGround`).
- **Overdraw:** many see-through particles stacked on one pixel. Each costs the frame, so big fires are cheaper drawn
  with a few large particles than with many small ones.

## What we have now

*(Checked)* Every flame is a camera-facing particle drawn by `Flame.shader`:

- The flame's shape is a formula: a width that is wide at the root and narrows up (`width`), a sideways sway, and
  three layers of *value noise*. Value noise is random numbers on a grid, smoothly blended (`FlameNoise`, a hash
  of each grid corner). The noise rises through the particle and tears its edge (`torn`, `lick`, `wisp`).
- The noise is laid out in each particle's own space (`FlameLocal`: its centre and size from screen derivatives), so
  every flame has its own pattern, scaled to its own size.
- Colour comes from a hand-picked ramp from dark red through orange to pale yellow (`hot`), times 1.7, by how "hot" a
  pixel is (`heat`, mostly how far in from the edge and how low).
- A faint halo, a heat shimmer pass within 40 m (`_Shimmer`), and `_Cover`, which darkens a little behind a flame by day.
- `World/FlameLife.cs` (X34): each flame is born whole at its root and shrinks and fades as it rises, half its size
  a little past halfway, so no whole flame floats off.
- Smoke (`Smoke.shader`) is soft billowing puffs, sheets and stretched columns lit warm from below by `FireLights`.
- Fires light the ground, grass and smoke through `World/FireLights` (eight slots, each flickering).

*(Checked)* **The game has no URP post-processing** (`unity/docs/sky-and-light.md`, "A storm's own light"). The
storm's colour grade is a pass of our own (`StormGradeFeature`). The default volume profile has Bloom at intensity 0.
The PC render pipeline asset keeps HDR on (`m_SupportsHDR: 1`), but with no tonemapping, every value over 1.0 is cut
off at 1.0 when the frame reaches the screen. A flame's core of `(1.0, 0.94, 0.75) × 1.7` therefore reaches the screen
as flat (1, 1, 1) white, with no gradation inside it and no glow past its edge.

*(Checked)* **The volumetric try (X31).** It was a 32-step march through a box over the village fire. The builder found
it "smoother but one lump with a flat top" and costly, as it marched for every pixel the box covered. Its code was not
kept; the pictures are in `X31/volume-trial/`.

*(Checked)* **Scores** (X33 round 10): torch by day 6, torch by night 7, village fire 8 and 8, meadow at 30 m 6 and 7,
at 150 m 6 and 7, burnt meadow from above 7, ship by day 6, ship by night 7. Frame rate: about 210 to 260 fps at
2560x1440, with the bench's kept lines at village-night 218 and torch-night 217.

## How games and demos draw fire

### 1. Flipbooks baked from a fluid simulation

This is the most common way shipped games draw realistic fire. An artist runs a fluid simulation of a fire in a tool
(Houdini, EmberGen, Blender's Mantaflow, or Unreal's own Niagara), renders it from the front, and packs the frames into
a flipbook. The game plays it on a few large particles or cards.

- **Frame counts and size.** Common sheets are 32 to 64 frames in 8×4 or 8×8 grids. On a 2048×2048 texture, 8×8
  frames leaves 256×256 pixels a frame ([community rule of thumb on realtimevfx.com](https://realtimevfx.com/t/bruno-afonseca-sketch-48/19028);
  [a UE5 explosion breakdown](https://loronsodev.github.io/posts/explosion-fx)). Naughty Dog's Uncharted 3 effects
  pipeline lists flipbooks of 64 and 32 frames at 512×512 ([Keith Guerrette, "The Tricks Up Our Sleeves", GDC 2012,
  slide 17](https://www.sambuz.com/doc/the-tricks-up-our-sleeves-ppt-presentation-976328)).
- **Motion vectors** let fewer frames look smooth and so give each frame more pixels. One breakdown went from 121
  frames on an 11×11 grid to 32 frames on 6×6, "close to double the resolution per frame". It packs motion X and Y,
  the glow and the alpha into one texture's four channels ([loronsodev, "Creating optimized, convincing explosions
  for Unreal Engine 5"](https://loronsodev.github.io/posts/explosion-fx)).
- **Colour from temperature, not baked in.** The same breakdown keeps the fire's glow as a single channel and maps it
  in the engine through a blackbody colour ramp, "which controls color and intensity based on real-world properties".
  Battlefront II's explosions likewise split fire and smoke into two flipbook layers, one alpha for the smoke's
  cover and one for the fire's glow, coloured by a lookup ramp ([engineered.at, "Battlefront II layered
  explosion"](https://engineered.at/articles/battlefront-ii-layered-explosion)).
- **The oldest example is still instructive.** NVIDIA's Vulcan demo (2004) filmed real flames on video, used two
  64-frame loops on sprites, and varied each sprite's size, start frame, decay rate and flip so the loops did not
  repeat visibly. It moved from additive to alpha blending, because additive blending "saturates color" and made the
  flames look cartoonish. It drew the flames at a quarter of the screen's resolution to save cost, and kept a glow
  pass as the most visible after-effect ([GPU Gems, ch. 6, "Fire in the Vulcan Demo"](https://developer.nvidia.com/gpugems/gpugems/part-i-natural-effects/chapter-6-fire-vulcan-demo)).
- **Unity's own material:** Unity Labs released free fire and smoke flipbooks (CC0) rendered in Houdini, with an Image
  Sequencer to pack them ([Unity blog, "Free VFX image sequences and flipbooks"](https://unity.com/blog/engine-platform/free-vfx-image-sequences-flipbooks)).
  The VFX Graph samples include a bonfire built from flame, spark and smoke flipbooks ([Unity 6 VFX Graph getting
  started](https://discussions.unity.com/t/getting-started-with-the-vfx-graph-in-unity-6/1617550)). URP's own particle
  shaders only cross-fade between frames ([Particle Shader Graph samples' flipbook blending subgraph](https://discussions.unity.com/t/shuriken-particles-shader-graph/1669355/11)),
  so blending with motion vectors would go in our own shader. That is a few lines.
- **Smoke from flipbooks can be lit.** Unity's "six-way lighting" bakes how the smoke looks lit from six directions
  into two textures and blends them by the scene's light, "a cost-effective way to approximate the volumetric feel
  of smoke" ([Unity blog](https://unity.com/blog/engine-platform/realistic-smoke-with-6-way-lighting-in-vfx-graph);
  [docs, URP and HDRP](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.6/manual/six-way-lighting.html)).

**Why it looks real:** every frame is the outline of a real gas flow, so the tearing, the pinching-off of pieces, the
thin bright sheets and the dark gaps are all right at every scale, and they move together. The costs are texture
memory (a 2048² sheet with its mips is about 5 MB compressed), a visible loop if it is played carelessly, and sharp
edges where a flat card cuts through the scene, fixed by soft particles.

### 2. Shader-only procedural fire

The flame is drawn by a formula in the shader: a rising coordinate, *fractal noise* (several layers, or *octaves*, of
noise at doubling detail), a mask that narrows the flame upward, and a colour ramp. The step that makes this read as
flame rather than as rising cloud is *domain warping*: the noise is read at a place that is itself pushed by another
noise, `f(p + fbm(p))`, which gives the stretched, curling, licking look
([Inigo Quilez, "Domain warping"](https://iquilezles.org/articles/warp/);
[Shader Lab, "fire": a rising coordinate, warped noise, a vertical fade and a colour ramp](https://easymaking-site.pages.dev/shader-lab/31-fire.html)).
Most Shadertoy fires are this. Games use it mostly for small or stylized fires, such as Diablo III's effects, built
from panning and eroding textures ([Julian Love, "The VFX of Diablo", GDC 2013](https://gdcvault.com/play/1017660)).

**Why it falls short of real fire:** the noise has no flow in it. It rises, but it never pinches off, rolls over or
breaks into the separate licks of a real fire. Its detail is the same everywhere, and it repeats. It can look good on
one small, steady flame (a candle, a torch head), but large fires drawn this way look like moving cloud or like neat
tongues. This is the path our four rounds took.

### 3. Volumetric fire

The fire is a 3D field of heat (and often smoke) inside a box. For each pixel, a shader steps through it and adds the
glow it meets. Done from a live 3D simulation, this is the most convincing option. It is also costly:

- **NVIDIA FlameWorks** (2014) ran a live 3D simulation of a 512×256×256 grid and ray-marched it, with temperature
  mapped to colour by a lookup or a blackbody model. It needed tricks to be affordable: skipping empty space, drawing
  at lower resolution and scaling up. It ran at more than 30 fps on a top GPU of its day
  ([NVIDIA FlameWorks demo](https://developer.nvidia.com/content/nvidia-flameworks-fire-demo-gtc-2014)).
- **GPU Gems 3** ray-marches fire from a simulation's *reaction coordinate* (how long since the gas lit), coloured
  by an artist's 1D colour texture, and keeps "a ball of fuel" fed at the bottom of the volume
  ([GPU Gems 3, ch. 30](https://developer.nvidia.com/gpugems/gpugems3/part-v-physics-simulation/chapter-30-real-time-simulation-and-rendering-3d-fluids)).
- **Unreal 5's Niagara Fluids and heterogeneous volumes** draw simulated or cached 3D fire, but users report the cost
  as too high for most games ("skip the fancy Niagara fluid sim stuff if performance is even remotely a concern"),
  and the docs tie the cost directly to the volume's resolution
  ([Epic docs](https://dev.epicgames.com/documentation/unreal-engine/heterogeneous-volumes-in-unreal-engine);
  [forum report](https://forums.unrealengine.com/t/low-performance-with-cached-gas-simulations-niagara-fluids-3d-gas-sim/2177751)).
- **Procedural volumes, no simulation.** Fuller and others (I3D 2007) shape a fire from a 2D *profile*: a picture of
  one flame's cross-section, spun round the vertical axis into a cylinder. A curve bends it, and noise tears it. Their
  key step is that the noise **moves where the profile is read**, upward, by an amount that grows with the square root
  of the height. It does not multiply the density. This is what breaks the top into rising tongues
  ([Fuller et al., "Real-time Procedural Volumetric Fire"](https://www.cs.ucdavis.edu/~hamann/FullerKrishnanMahrousHamannJoyFirePaperFor_I3D2007AsSubmitted11012006.pdf)).
- **2D simulation, drawn with depth tricks.** Ignitement (Unity, 2026) runs a 2D fluid simulation of fire on the GPU
  each frame (density and reaction 1024², velocity 512²), and gives it depth with a parallax trick rather than a true
  volume, "comparable in cost to a few post-processing effects". It also blurs the fire into a light map that lights
  the scene ([Unity blog, "Making fire feel alive"](https://unity.com/blog/real-time-fluid-simulation-fire-vfx-ignitement-breakdown)).

**Why our try was a flat lump** *(inferred: the code was not kept)*. A box filled with density × noise gives a lump
shaped like the box and the falloff: its top is flat where the box or the falloff ends, unless the noise pushes the
shape upward. Real flames get their shape from rising, cooling gas: hot at the bottom, breaking into tongues where it
cools and mixes, gone where it falls below glowing temperature. Adding glow along 32 steps also piles up into a
uniform bright core, so the middle reads as one bright mass (the picture shows a white, grainy middle). What would fix
it: a cone or profile shape, noise that displaces upward more with height (as Fuller does), a temperature that falls
with height and with the noise, and a steep blackbody brightness. Even then a ray march costs its steps in every
covered pixel, and a 3 m bonfire at 3 m covers a large part of the screen.

### 4. Mesh and card fire

Flat cards (two or three crossed planes, or a curved sheet) carry a scrolling, distorting fire mask, often a flipbook.
These are placed along logs, beams and roofs. Naughty Dog burned down Uncharted 3's chateau, with fire over walls,
floor and ceiling at 30 fps, by using **fewer, larger particles and putting the motion into the material**: "Less
particles = less overdraw = better frame rate", but "all of the motion has to come from the material" and "texture
resolution is important/visible" ([Guerrette, GDC 2012, slides 70 to 78](https://www.sambuz.com/doc/the-tricks-up-our-sleeves-ppt-presentation-976328)).
A UE4 campfire breakdown builds 14 emitters: six of flames, four of them spawning from the logs' own mesh so the
fire clings to the wood, three of embers, two of smoke, one of heat haze, two of light, plus a flickering fake
shadow. It found that switching to "a less noisy noise texture" was what finally made it read as real, and that
particles spawn invisible and fade in fast so none pops ([80.lv, "Creating a campfire VFX in UE4"](https://80.lv/articles/creating-a-campfire-vfx-in-ue4)).

### 5. Colour, light and the things around the flame

- **Temperature to colour.** A blackbody ramp is the standard: the glow's colour and brightness both come from one
  temperature ([loronsodev](https://loronsodev.github.io/posts/explosion-fx); [FlameWorks](https://developer.nvidia.com/content/nvidia-flameworks-fire-demo-gtc-2014)).
  Unity has `Mathf.CorrelatedColorTemperatureToRGB` (1000 to 40000 K). Below about 1900 K, blackbody colours fall
  outside what a screen can show and clip toward red ([colour temperature table](https://en.wikipedia.org/wiki/Template:Color_temperature)).
  So a fire's edge is deep orange-red, not pink. The brightness rises steeply with temperature (by its fourth power),
  so the core is many times brighter than the edge. In HDR the core blows out to white-yellow and the edge falls away
  fast to a thin red rim. That steep fall is a large part of what a photo of fire looks like.
- **HDR, bloom and tonemapping.** Breath of the Wild's fire has "an orange bloom around it", its brightest parts
  "more white", and it casts an orange light ([a student's analysis](https://ncwarren96.github.io/GameGraphics163-hw1/partD.html)).
  Vulcan kept glow as its most visible after-effect. One UE4 campfire's maker said a function that brightens the
  fire's colour into HDR "makes a big difference" ([80.lv](https://80.lv/articles/creating-a-campfire-vfx-in-ue4)).
  In URP, bloom's cost is set by its first downsample, its iterations and its filter, and Unity advises starting it at
  quarter resolution with fewer iterations ([URP Bloom docs](https://docs.unity3d.com/6/Documentation/Manual/urp/post-processing-bloom.html)).
  I found no published millisecond figure for 1440p, so we would have to measure it.
- **Additive versus premultiplied.** Pure additive fire saturates and looks cartoonish against bright backgrounds,
  and cannot hold smoke ([Vulcan](https://developer.nvidia.com/gpugems/gpugems/part-i-natural-effects/chapter-6-fire-vulcan-demo)).
  Premultiplied blending lets one particle be part glow and part cover, so fire and smoke mix in one draw
  ([NVIDIA, "Transparency or translucency rendering"](https://developer.nvidia.com/content/transparency-or-translucency-rendering);
  [NVIDIA, "Alpha blending: to pre or not to pre"](https://developer.nvidia.com/content/alpha-blending-pre-or-not-pre)).
  We already do this.
- **Flicker in rhythm.** A fire's whole body pulses, or "puffs", as a ring of swirling gas forms above the fuel and
  pinches off a blob that rises and burns out. The rate goes as about 1.5 / √D times a second for a fire D metres
  across ([Cetegen and Ahmed, pool-fire puffing, via NIST](https://firedoc.nist.gov/article/LncyXYQBWEcjUZEYkZ_8);
  [a review of flicker scaling](https://ira.lib.polyu.edu.hk/bitstream/10397/106470/1/Xia_Vortex-Dynamical_Scaling_Theory.pdf)).
  That is about 5 a second for a torch (8 cm), 1.5 for a 1 m bonfire, and 0.7 for a 5 m deck fire. The light it casts
  pulses with it. A flipbook baked from a simulation has this pulse in it. Independent particles at a steady rate do not.
- **Heat haze** is a refraction pass with a soft mask over the flame, fading as it rises ([80.lv](https://80.lv/articles/creating-a-campfire-vfx-in-ue4)).
  Vulcan built one and then dropped it, because its scene was too dark to show it. We have one (`_Shimmer`).
- **Embers and sparks** rise on the fire's own flow: Ignitement's embers read the simulation's velocity
  ([Unity blog](https://unity.com/blog/real-time-fluid-simulation-fire-vfx-ignitement-breakdown)). Ours rise and drift
  (`Sparks`).
- **Soft particles** hide where the flat card cuts the ground ([Unreal forum on DepthFade](https://forums.unrealengine.com/t/i-can-see-the-edges-of-particles-in-the-default-fire-asset-soft-particles/277918)).
  We have them.

### 6. What particular games did

I looked for first-hand sources for each game the brief named. Where I found none I say so, rather than guess.

- **Uncharted 3** (Naughty Dog): flipbook materials, 32 to 64 frames at 512²; the burning chateau drawn with few
  large particles, the motion in the material ([Guerrette, GDC 2012](https://www.sambuz.com/doc/the-tricks-up-our-sleeves-ppt-presentation-976328);
  [Marshall Robin, "Effects Techniques Used in Uncharted 3", GDC 2012](https://gdcvault.com/play/1015479/contactUs)).
  The press described the fire as spreading along "programmed oxygen" and eating the wood ([Gematsu](https://www.gematsu.com/2011/02/naughty-dog-on-uncharted-3-fire-and-locations)).
  The Last of Us Part II is the same studio; I found no fire breakdown for it.
- **Far Cry 2** (Ubisoft Montreal): the grass fire is a 2D grid laid on the terrain, each cell with hit points and a
  burn time, spreading faster downwind. Its emitters are moved from behind the camera to in front, placed more densely
  near the player and less far off, "like LOD", and **when emitters run short, particles are made bigger** so the fire
  still fills the screen. Burning cells are grouped into boxes that merge and split. The system is usually limited by
  the GPU before the CPU ([Jean-François Lévesque, "How the fire burns and spreads"](https://jflevesque.com/2012/12/06/far-cry-how-the-fire-burns-and-spreads/)).
- **Battlefront II** (DICE): flipbook fire and smoke in separate layers, the fire's glow in its own alpha, colour by
  lookup ([engineered.at](https://engineered.at/articles/battlefront-ii-layered-explosion)).
- **Zelda: Breath of the Wild:** a stylized fire whose look a student's analysis puts down largely to an orange bloom
  round it, its brightest parts whiter, and the orange light it casts ([CMPM 163 homework, "part D"](https://ncwarren96.github.io/GameGraphics163-hw1/partD.html)).
  This is a careful look from outside, not from Nintendo. I found no source on how its grass fire is drawn.
- **Ghost of Tsushima, Red Dead Redemption 2, Hunt: Showdown, Sea of Thieves:** I found no first-hand breakdown of
  their fire. Sucker Punch's talks are on wind and grass ([80.lv on its VFX](https://80.lv/articles/insights-into-building-vfx-for-ghost-of-tsushima/)).
  Rockstar's published work is on volumetric fog and light, not fire. Hunt's burning enemies use a glow ("emittance")
  map on the body ([Hunt: Showdown, "The making of the Immolator"](https://huntshowdown.com/news/the-making-of-the-immolator-a-new-ai-class)).
  Sea of Thieves' ship fire spreads across the deck and has a quality setting that changes how many particles spawn
  ([release notes 2.0.9](https://www.seaofthieves.com/release-notes/2.0.9)), which says it is particle based. Seen in
  play, all four look like flipbook or card fire with strong bloom and firelight, not ray-marched volumes
  *(inferred, from the outside)*.
- **Unreal's samples:** the Niagara Flipbook Baker bakes Niagara's own 3D gas simulation into a flipbook, which is the
  same workflow as option 1 inside the engine ([Epic docs](https://dev.epicgames.com/documentation/en-us/unreal-engine/niagara-flipbook-baker-quick-start-guide-in-unreal-engine)).
  The Niagara Examples Pack has a smoke and fire sprite material ([Epic forum](https://forums.unrealengine.com/t/tutorial-niagara-examples-pack-smoke-and-fire-sprites-material/2695585)).
- **Unity's VFX Graph samples:** a Bonfire prefab from a 16×5 flames flipbook, sparks and smoke
  ([issue tracker naming the flipbook size](https://issuetracker.unity3d.com/issues/vfx-graph-samples-flipbook-properties-are-not-properly-assigned-when-importing-samples-from-the-package-manager)).

The pattern across all of them: **real-time fire that reads as real is nearly always a simulation baked into a
flipbook, played on few large particles, coloured by temperature in HDR, with bloom, firelight that flickers, embers
and smoke.** Live volumes are a showpiece, not common practice.

### 7. Grass-fire fronts and smoke at a distance

What reads at 30 to 150 m, from the photos (`X31/refs/grass-fire-30m.jpg`, `grass-fire-far.jpg`,
`grass-fire-far-dusk.jpg`):

- **At 30 m** the front is a long, low, continuous line of flame, brightest at its foot, broken into tall licks every
  metre or so, with dark burnt ground behind it and a wall of smoke rising and leaning downwind. Individual flames
  matter, but the line must be **continuous**: gaps and separate blobs read as several small fires.
- **At 150 m** the flame is a thin, very bright orange line a few pixels tall. What carries the picture is its
  brightness (overexposed in the photos), the glow it throws on the underside of the smoke, and the smoke bank: wide,
  lit warm underneath at dusk, its top grey or purple against the sky. The shape of a single flame does not show at
  all at this distance.
- **Far Cry 2's lesson:** fewer, bigger emitters with distance, and bigger particles when emitters run short, so the
  coverage holds ([Lévesque](https://jflevesque.com/2012/12/06/far-cry-how-the-fire-burns-and-spreads/)).

### 8. A large structure on fire (the burning ship)

From the photos (`X31/refs/boat-burning-galley*.jpg`, and in X35's `refs/`, `bonfire-midsummer-close.jpg` and
`boat-fire-fremantle.jpg`):

- A big fire is **one roaring mass** of flame, many metres tall. Its body is a few huge sheets that merge, wrap round
  the structure, and tear into licks only at their tops and edges. Inside, it is near-white where it is thickest. The
  structure shows only as black silhouettes against it.
- **By day the smoke tells the story**: a thick black column rolling up from the fire, with flames only a low orange
  band at its foot (`boat-fire-fremantle.jpg`). **By night the flames** do, lighting the smoke from below.
- Uncharted 3's answer for its burning chateau was fewer, bigger particles carrying their motion in the material
  ([Guerrette](https://www.sambuz.com/doc/the-tricks-up-our-sleeves-ppt-presentation-976328)). For a ship that means
  grouping the burning patches into a handful of fire regions (as Far Cry groups its cells) and drawing each region
  with a few flipbook particles sized to it, not one flame for every patch.

## Why ours looks stylized

In order of how much each costs the look *(inferred, from the code, the sheets and the photos)*:

1. **Each particle is a whole flame.** `Flame.shader` paints a complete flame shape on every particle: a root, a
   taper and a tip. A fire made of many complete flame shapes overlapping is a bouquet of teardrops and petals. In a
   real fire no piece has a flame's shape. The shapes come from one gas flow. Four rounds have refined the shape of
   one tongue (rooted, ragged-topped, eaten from the root), but the problem is that there are tongues at all.
2. **No flow, so no real tearing.** The noise is three octaves of smoothed value noise rising at a steady speed,
   laid out per particle (`FlameLocal`). It gives soft round lobes (petals), not the thin bright sheets, sharp licks
   and pieces pinching off that a real fire's turbulence makes. It does not pulse in the fire's rhythm, and
   neighbouring flames don't share their motion.
3. **The brightness is clipped and there is no bloom.** With no tonemapping and no bloom, everything above white is
   cut flat. The core is a flat white-yellow fill, and nothing glows into the air around the fire. This is the single
   biggest difference against the photos at night, and at 150 m it is almost the whole difference.
4. **Hand-picked colour bands, not temperature.** The ramp steps evenly from yellow to orange to red by distance from
   the edge, which reads as a drawing's colour bands. In real fire the brightness falls very steeply with temperature:
   a large blown-out core and a thin, dim red rim, with dark see-through gaps between the sheets.
5. **An even fill inside the shape.** `lick` is close to 1 all through a flame's body, so a flame is a flat cut-out.
   A real flame's inside varies: bright folds, darker gaps, soot.
6. **Many small particles for a big fire.** The ship and the meadow are drawn as hundreds of small tongues, one per
   patch or per few cells, so they read as many little fires rather than one big one, and they cost overdraw.

What works and should be kept: the firelight on the ground, grass and smoke with its flicker (`FireLights`), soft
particles, the heat shimmer, sparks, premultiplied blending with `_Cover`, the rooted life (`FlameLife`), the smoke
columns and sheets, and the burnt ground.

## Weighing the options for our cases

| | Shader-only (what we have, improved) | Flipbook from our own simulation | Volumetric ray march |
|---|---|---|---|
| **Look** | ceiling reached: 6 to 8 after four rounds; neat tongues | real tearing, pulse and sheets; the industry's usual answer | best for a hero fire if shaped well; a lump if not |
| **Frame cost** | about 5 value-noise calls (8 hashes each) a pixel, many small overlapping particles | 2 to 4 texture reads a pixel, few large particles: likely cheaper | a march of 16 to 64 steps for every covered pixel; a bonfire at 3 m covers much of the screen |
| **Fits our rules** | yes | yes, if the simulation and the bake are our own code, from numbers and the seed | yes |
| **Work** | small steps | a bake tool (plain C# in `core/`, tested), a shader mode, retuning each fire | a new shader, careful shaping, cost work |

**The rule on textures** *(checked)*. No ADR forbids imported art outright. But the project's way is clear and
written in several places: textures are "painted from numbers" (D18: every look of the building kit; D12: the sea's
ripples and foam; `Boat.Look`: "shapes and textures from numbers"; `Boat.Sound`: every sound "made from numbers"), and
scenes and their textures are made by the builder (D1; `Editor/Parts/SceneKit.Tex` writes each painted texture as a
PNG under `Assets/Boat/Textures/`). So:

- **Allowed:** a flipbook baked by our own tool from our own fluid simulation, its inputs numbers and the seed, run by
  the scene builder (or a `dotnet run` tool) and written as PNGs as `SceneKit.Tex` does. It is no different in kind
  from the planks' and the bark's textures.
- **Not in keeping:** flipbooks exported from EmberGen or Houdini, bought packs, or Unity's CC0 flipbooks. These are
  outside art the code cannot remake. They are useful only as references to look at, never shipped. Blender's
  Mantaflow is free, but a bake made by hand in Blender cannot be rebuilt by the builder either.
- **Worth asking the user** if the bake tool stalls: whether a CC0 flipbook may stand in for a test round only, to see
  how much a flipbook gains before ours is built. I don't recommend it as a first step.

**Per case:**

- **A torch at 2 m:** a small flipbook flame (a narrow fuel source, fast flicker, about 5 puffs a second) on two or
  three overlapping particles with different start frames, plus sparks and a thin smoke. At 2 m a 40 cm flame stands
  about 300 to 400 pixels tall at 1440p, so this needs 256 to 512-pixel frames. Shader-only can be acceptable here, but
  the flipbook is better and shares the work.
- **The bonfire at 3 to 10 m:** the flipbook's best case. Six to twelve large particles, each about the size of the
  whole fire, rooted at the bed, playing a bonfire bake at about 1.5 puffs a second, coloured by temperature in HDR,
  with bloom. Keep the sparks, smoke, shimmer and firelight, and make the firelight pulse in time with the bake's
  brightness.
- **The meadow front at 30 m:** a continuous strip of flipbook particles along the burning edge (the "wall" bake: a
  wide, low source), each overlapping the next, with start frames varied. Fewer and larger with distance, as in Far Cry.
- **The meadow front at 150 m:** the strip as above but fewer and larger. What matters most here is HDR brightness and
  bloom on the flame line, and the smoke bank lit from below. The flipbook barely shows.
- **Burnt ground:** not a flame problem. Its embers should glow by temperature in HDR, so that they bloom a little at
  night. Otherwise keep it as it is.
- **The burning ship at 20 m:** group the burning patches into a few fire regions. Draw each region with three to six
  large flipbook particles playing a "big fire" bake (a wide source, about 0.7 puffs a second) so the fire merges into
  one roaring mass. By day, a thick black smoke column from a smoke flipbook or our columns; by night, smoke lit from
  below. Small side tongues stay where planks burn through.

**Frame cost.** The bench runs at about 210 to 260 fps at 2560x1440 (4 to 5 ms a frame), with a 7% allowance against
its kept lines. *(Inferred)* A flipbook flame is cheaper a pixel than today's noise, and a few large particles in place
of a hundred small ones should cost about the same in overdraw or less. Texture memory is about 5 MB a bake with
mips, two textures each (colour channels and motion), for three or four kinds of fire: 30 to 40 MB, which is fine on PC.
The open question is bloom. URP's bloom adds a full-screen chain at the end of the frame. At quarter resolution with
few iterations it might cost 0.2 to 0.4 ms here, which is 4 to 8% at 220 fps and close to the allowance. That is why
it is step 1 and measured on its own. If it is too dear, a bloom of our own that only fire feeds (drawn at a quarter
of the screen's size and blurred, as Vulcan did), added as a renderer feature as `StormGradeFeature` is, costs only
where fire is on screen.

## Recommendation

One path: **HDR, temperature colour and bloom first; then flipbooks from our own fluid simulation, played on few
large particles; no volumetric fire.**

Why: it is what shipped games do. It removes the main causes at their root: the flame shapes come from a real flow,
the brightness from a real temperature, and the glow from bloom. It costs the frame about what we pay now, or less.
It fits the rule that textures are made from numbers, because the bake is our own code. Shader-only work has reached
its ceiling after four rounds, and a volume costs too much for what it adds at our distances.

## Build plan

Each step can be pictured against the same photos as X33 (photo | before | after, scored 1 to 10), with the bench's
fire views each step. The steps are in order, and each ends in something the user can see.

1. **Brightness, temperature colour and bloom.** Flames output HDR values from a temperature: a blackbody ramp made
   from numbers (a small 1D texture painted from Planck's law or `Mathf.CorrelatedColorTemperatureToRGB`, about 900 to
   2000 K), brightness rising steeply with temperature, with exposure set so the core passes 1.0 by two to four times.
   Turn on URP Bloom (threshold about 1.1 so only fire, lightning and the sun bloom, quarter-resolution start, no
   tonemapping change), or, if that costs more than about 4%, a fire-only glow feature. Embers on the burnt ground take
   the same ramp. *Picture:* every case by night and by day. *Expect:* the night cases and the 150 m front gain most;
   the flame shapes stay tongues.
2. **The bake tool.** A seeded 2D fluid simulation of a fire in plain C# in `core/` (with tests): velocity, heat, fuel
   and smoke on a grid of about 256×512, buoyancy, swirl kept up by *vorticity confinement* (a standard step that
   puts back the small swirls a coarse grid loses), and a fuel source shaped by a recipe (torch, bonfire, wall, big
   fire). It writes a looping flipbook: 64 frames, 8×8 on 2048², one texture with temperature, smoke and alpha, one with
   motion vectors. The loop is made by blending the last frames of a longer run into the first. Run by the scene
   builder or `dotnet run`, written as `SceneKit.Tex` writes textures. *Picture:* the sheet itself, and one particle
   playing it on a black background, beside `campfire-night-close.jpg` and `bonfire-midsummer-close.jpg`.
   *Expect:* the frames look like fire on their own; if they read as swirly smoke, tune the fuel, cooling and swirl
   before going on.
3. **The flipbook in `Flame.shader`.** A new mode that plays the flipbook, slides between frames by the motion
   vectors, colours by step 1's ramp, and keeps soft particles, `_Cover`, the shimmer and the fog. The bonfire moves to
   six to twelve large particles playing the bonfire bake, roots at the bed. The firelight pulses with the bake's
   brightness. *Picture:* the bonfire at 3 m and 10 m by night, plus X34's 10 s film at 3 m. *Bench:* village-night
   against its 218 line.
4. **The torch.** A torch bake on two or three particles at the head. *Picture:* the torch at 2 m by day and night,
   and X33's carried-torch film. *Bench:* torch-night against 217.
5. **The meadow front.** A wall bake on a continuous strip of particles along the burning edge, fewer and larger with
   distance. *Picture:* the meadow at 30 m and 150 m by day and night. *Bench:* valley-fire and valley-blaze.
6. **The ship.** Group burning patches into fire regions. Each region gets a few large big-fire particles. Black smoke
   by day, smoke lit from below by night, side tongues kept. *Picture:* the ship at 20 m by day and night, and the
   grown-fire film. *Bench:* ship-fire, whose 4.4% from X31 is not to grow.
7. **Smoke from the same simulation** (if steps 3 to 6 leave the smoke the weakest part). The bake's smoke field as a
   flipbook for the bonfire's and the ship's smoke, lit by the sun from above and the fire from below (two baked
   lighting directions, a cut-down version of six-way lighting). *Picture:* the ship by day, the bonfire's plume.
8. **Clear out.** Remove the tongue code paths no fire uses any more, update `Land/CLAUDE.md` "How fire looks", and
   take the golden views again.

If step 2's 2D bake reads too flat or too swirly next to the photos, the same tool can run a coarse 3D simulation
(about 64×64×128) and render it front-on into the flipbook. It costs more bake time, but the game's cost is the same.
That is the only place a volume should come in.

## Reference pictures

Saved in `unity/Builds/pictures/X35/refs/` (not in git). They are all from Wikimedia Commons, under the licence shown:

| File | What it shows | Source | Author | Licence |
|---|---|---|---|---|
| `campfire-night-close.jpg` | a campfire at night, close: yellow flames from small branches, thin bright sheets and dark gaps | [Commons](https://commons.wikimedia.org/wiki/File:Campfire_flames_at_night.jpg) | Marc-Lautenbacher | CC BY-SA 4.0 |
| `campfire-flames-cc0.jpg` | campfire flames close by day | [Commons](https://commons.wikimedia.org/wiki/File:Campfire_Flames.jpg) | Free Nature Stock | CC0 |
| `bonfire-midsummer-close.jpg` | a big bonfire close by day: one merged mass of flame, torn licks only at the top, black wood silhouetted, near-white core | [Commons](https://commons.wikimedia.org/wiki/File:Midsummer_bonfire_closeup.jpg) | Janne Karaste | CC BY-SA 3.0 |
| `bonfire-large.jpg` | a large bonfire, its flame mass over the pile | [Commons](https://commons.wikimedia.org/wiki/File:Large_bonfire.jpg) | Fir0002 | CC BY-SA 3.0 |
| `boat-fire-fremantle.jpg` | a boat burning by day at a harbour mouth: a thick black smoke column, flames only a low orange band along the gunwale | [Commons](https://commons.wikimedia.org/wiki/File:Boat_fire_at_Fremantle_Fishing_Boat_Harbour,_August_2026.jpg) | James Henstridge | CC BY-SA 4.0 |
| `boat-burning-lent-bumps.jpg` | a rowing boat burnt in celebration at night: a wooden boat inside a flame mass | [Commons](https://commons.wikimedia.org/wiki/File:Lent_Bumps_boat_burning_2007.jpg) | RichardB | CC BY 2.5 |

X31's photos (`X31/refs/`, listed in its `sources.txt`) cover the torch, the campfire by day and night, the grass fire
at 30 m and far off, the burning galleys, burnt grassland, smoke and heat haze. I found no freely licensed stills of
game fire, as game screenshots are the studios' copyright. The sources above link to the talks and breakdowns that
show them.
