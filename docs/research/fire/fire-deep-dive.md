# What makes real-time fire look great, and why ours doesn't yet (T162)

The user has seen the five fire options of X40 side by side (`unity/Builds/pictures/X40/for-user.jpg`: A today's
tongues, B the baked flipbook, C a volume, D noise cards, E the flipbook carved by D) and says none is what they want:
"getting the fire to look good is a huge part of this game; everything else looks amazing and if the fire looks like
crap we're not gonna have a good time." Their target is **Red Dead Redemption 2's fire** for campfires, torches,
lanterns and buildings, and **Ghost of Tsushima's** for grass and field fires, embers and the smoke over them. This
study reads how the professionals build fire, measures our pictures against frames of those two games, and says
plainly what it would take. It builds nothing.

- **As read:** the earlier study `docs/design/studies/fire-rendering.md` (X35); issue #1100's last comment (X40's
  scores and notes); on `origin/feature/X40-fire-experiments-today-s-tongues-with`: `Land/Shaders/Flame.shader`,
  `Land/Shaders/FireOptions.hlsl`, `World/FireHeat.cs`, `World/FireOption.cs`, `Look/FireRecipe.cs`,
  `core/FireBake/Program.cs`, the baked sheet `Resources/Fire/Fire bonfire.png`, and `Land/CLAUDE.md` "How fire looks";
  the notes `docs/research/videos/notes/fire-2026-12-15-infamous-second-son-vfx.md` and
  `light-2026-12-15-ghost-of-tsushima-tonemapping.md`; experiment #1113 (the tone curve) and bug #1133 (B420: the
  glow's post-processing squashes 255 to 208).
- **Pictures:** our X40 finals (`X40/final/{a..e}/`) and clips (`X40/bonfire-3m-{a..e}.mp4`); game frames grabbed from
  YouTube footage, kept local only (studio copyright, never committed), in the scratchpad's `fire-refs/` folder, with
  the comparison sheet `fire-refs/compare.jpg` (rows: case | best game frame | best real photo | our best option).
- **Marked** *(measured)* where a number comes from a script over the frames, *(source)* where a talk or article says
  it, and *(my reading)* where it is my judgement from looking.

## In short

Our fire's shapes are not the main problem. Its **light** is. Five things, most important first:

1. **The picture can't get bright, and has no tone curve.** Every one of our fire frames peaks at exactly 208 of 255
   *(measured; it is bug B420, #1133)*, and with no tonemapping each colour channel clips on its own. So the fire is
   never the brightest thing on screen, its hot core can't roll off to cream-white the way RDR2's and Ghost's do, and
   bright orange turns to flat yellow.
2. **One colour everywhere.** Our flames are the same yellow-orange from core to edge. The dimmest visible tenth of our
   bonfire has a green-to-red ratio of 0.70, the same as its middle. In RDR2's campfire it is 0.33 to 0.42, a deep
   red-orange, against 0.67 to 0.74 in the hot parts *(measured)*. Real and great game fire shifts hue with
   brightness: a hot centre with deep orange-red sheets around it.
3. **The night is too bright, so the fire can't pop.** The scene round our bonfire averages a brightness of 47 to 54 of
   255; round RDR2's campfire, 19 to 26 *(measured)*. The firelit sand is broad, even and yellow-beige. In RDR2 the
   pool of light is small, deep orange and falls off fast into a dark, cool scene, and the fire casts shadows.
4. **Many averaged, see-through layers in place of a few bold sheets.** B plays eight overlapping, half-transparent
   copies of one flipbook, so the licks average into a hairy yellow haze; the ship and the meadow are hundreds of small
   identical cones. Our flames change about half as fast as RDR2's: 0.11 to 0.15 of their brightness per tenth of a
   second against 0.18 to 0.23 *(measured)*. RDR2 draws a few large, crisp, opaque-bodied flame sheets.
5. **The fire doesn't touch its world.** Our sticks are clean dark cylinders with no glowing coals; the grass doesn't
   burn on its blades; the smoke is a thin brown smear apart from the flames; the sparks are long orange dashes. In
   the references the wood glows in cracks, the ember bed is red-hot, the smoke is thick and dark and lit from
   below, and the embers are tiny, many and bright.

**Recommendation:** fix the picture first. Clear B420, then choose a tone curve (#1113) with fire as one of its test
views, and darken the night. Then recolour the fire so its visible body is a bright orange running to a cream core and
a deep red edge. Then draw near fires with two to four large flipbook sheets in three layers: an opaque body, licks and
a glow. Feed them a better flipbook (our simulation run in 3D at 512 pixels a frame, or, if the user allows it, an
EmberGen or CC0 Houdini sheet, at least as a yardstick). Add glowing fuel, embers and smoke that grows out of the
flames, and group big fires into a few big sheets. Tonemapping must come first: every colour judgement made before it
will be made again after it.

## Words

- **Flipbook:** a texture holding the frames of an animation in a grid (ours: 8×8 frames of 256 pixels on 2048²). A
  particle plays it frame by frame.
- **Tone curve (tonemapping):** the last step of the frame, which squeezes brightness above white into what a screen
  can show. A good curve rolls the brightest colours softly toward white. With no curve each of red, green and blue
  is cut at 1.0 on its own, so a bright orange (red past 1, green rising) turns yellow.
- **Bloom (the glow):** light spread from bright pixels into their neighbours. We have it since X36, from a threshold
  of 1.1.
- **Premultiplied blending:** one particle both adds light and covers what is behind it. Ours do.
- **Blackbody colour:** the colour a hot body glows at a temperature: dull red near 1000 K, orange near 1500 K,
  yellow near 2500 K.
- **Overdraw:** many see-through particles stacked on one pixel.
- **Erosion:** a mask's edge eaten away by a threshold that rises over a particle's life, so it breaks up instead of
  fading evenly.

## Sources read

Talks and tutorials, picked by how good the result looks and how well each was received:

| Video | Channel, numbers | What it is |
|---|---|---|
| [How to (Not) Create Textures for VFX](https://youtu.be/KaNDezgsg4M) | GDC, Simon Trümpler; 87.8k views, 3.6k likes, 54:34, 2022 | how VFX textures are made, and how little needs to be made from scratch |
| [Technical Artist Bootcamp: The VFX of Diablo](https://youtu.be/UJI7vPiu-g4) | Julian Love (Blizzard), GDC 2013, re-upload; 47:39 | multiplied scrolling textures in place of flipbooks; fire filling a third of the screen |
| [Unity VFX Tutorials 08: Basics (Fire)](https://youtu.be/5Mw6NpSEb2o) | Sirhaian; 315k views, 7.0k likes, 17:16, 2018 | the layers of a fire: dark body, bright additive core, glow, sparks |
| [Fire VFX in Unity, Part 1: main flame](https://youtu.be/vWAys_I7zsQ) | Pierrick Picaut; 16.9k views, 25:17, 2021 | three layers of detail; UV distortion from RiME (Unreal Fest 2018); a dark scene and bloom |
| [EmberGen Tutorial #0005: Creating Flipbooks for Games](https://youtu.be/JrBjEoX28-c) | JangaFX (Nick Seaver); 34.7k views, 16:42, 2020 | the flipbook pipeline: emissive channel, motion vectors, exposure, tone mapping on export |
| [FIRE AND SMOKE with Unity VFX Graph](https://youtu.be/R6D1b7zZHHA) | Brackeys; 390k views, 11.2k likes, 13:56, 2019 | 8×8 flipbook blend, drag and size over life |
| [How the Visual Effects in Games Actually Work](https://youtu.be/gPiRUmVFZ1o) | Mental Checkpoint; 143k views, 10.4k likes, 15:56, 2022 | shape, contrast and the intensity curve as the pillars of effects |
| [Red Dead Redemption 2: The Digital Foundry Tech Analysis](https://youtu.be/Dnzuh6I8gnM) and [Every Graphics Setting Tested](https://youtu.be/D1iNSyvIPaY) | Digital Foundry; 730k and 922k views | RDR2's lights, shadows from fires, particles |
| [The Visual Effects of inFAMOUS: Second Son](https://youtu.be/o2yFxPY2b1o) (read in an earlier note) | GDC, Matt Vainio (Sucker Punch, later Ghost's lead VFX) | smoke in the scene's light, embers on damped curl noise, lights from particles |
| [Real-Time Samurai Cinema](https://youtu.be/GOee6lcEbWg) (read in an earlier note) | SIGGRAPH, Jasmin Patry (Sucker Punch) | Ghost of Tsushima's tonemapping |

Written sources: a frame study of RDR2's renderer ([imgeself, "Graphics study: Red Dead Redemption 2"](https://imgeself.github.io/posts/2020-06-19-graphics-study-rdr2));
Matt Vainio on Ghost's effects ([PlayStation Blog, "How stunning visual effects bring Ghost of Tsushima to life"](https://blog.playstation.com/?p=345372));
and those the earlier study cites (Naughty Dog's GDC 2012 effects talk, the 80.lv UE4 campfire breakdown, loronsodev's
UE5 explosion breakdown, GPU Gems' Vulcan fire). I found **no first-hand breakdown of RDR2's or Ghost's fire** by
Rockstar or Sucker Punch. What follows about how those games draw fire is read from their frames *(my reading)*,
except where a source is linked.

Footage the frames come from (all kept local): RDR2's campfire cooking ([T3VBCCOLKAM](https://youtu.be/T3VBCCOLKAM), 0:10 to 2:00),
Braithwaite Manor burning ([QHdG7gy98SQ](https://youtu.be/QHdG7gy98SQ), 11:12), a house set alight ([K4El899ltQc](https://youtu.be/K4El899ltQc)),
a grass ring from a Molotov ([UzxtZTNb_U8](https://youtu.be/UzxtZTNb_U8), 0:54), lanterns at night ([jJMcnDs1P9s](https://youtu.be/jJMcnDs1P9s)),
camp ambience ([r3jiSISaOXA](https://youtu.be/r3jiSISaOXA), [BoH9OjjPZZI](https://youtu.be/BoH9OjjPZZI));
Ghost of Tsushima's house fires ([yygPIHHHoy4](https://youtu.be/yygPIHHHoy4), [v8EAj9nv984](https://youtu.be/v8EAj9nv984), both cut as VFX reference by the VFX artist Julien Denamur),
pampas set alight by fire arrows ([agbpW2pYDDM](https://youtu.be/agbpW2pYDDM)), and the opening battle's torches and
burning beach ([i4Z5EUjLgKc](https://youtu.be/i4Z5EUjLgKc), 2:00 and 6:00).

## 1. The anatomy of convincing real-time fire

### The layers

Every good fire in the sources is built from separate layers, each simple, which together read as one thing.
Pierrick Picaut puts it as three levels of detail: "the heart of the effect, with the main fire; a secondary layer
made with sub-elements that complement the first, with smokes and little flames; and finally a sublayer of subtle
effects, such as ashes, bloom and a light" ([7:31 to 7:48](https://youtu.be/vWAys_I7zsQ?t=451)). The 80.lv UE4 campfire
the earlier study read had 14 emitters along these lines. In order of how much each carries the look:

| Layer | What it is | How the references draw it |
|---|---|---|
| **Core** | the hottest part, at the fuel, near white | a few bright sheets; in Ghost the core rolls to cream-white (saturation 0.21 in its hottest tenth, *measured*); in RDR2 it stays a pale orange-yellow (0.60) |
| **Flame body** | the mass of burning gas | **few, large, crisp-edged sheets**, opaque enough to hide what is behind; RDR2's campfire is three or four big sheets, its grass ring a band of short sharp licks |
| **Licks and tongues** | the torn tops that rise and pinch off | sharp-tipped, fast, breaking off and vanishing within a fraction of a second; deep orange to red at the tips |
| **Glow** | light scattered in the air and the lens round the fire | bloom plus fog lit by the fire: Braithwaite's air is an orange haze; Ghost's torch wears a wide soft halo |
| **Embers and sparks** | tiny burning bits | many, tiny, brighter than the flame's edge, drifting on turbulent paths (Ghost: dozens in frame round a house; RDR2's campfire: a few) |
| **Smoke** | soot from the flame's top | grows out of the flame tips; by a big fire **thick, dark and opaque**, lit orange from below (Ghost's house) |
| **Fuel and scorch** | what burns | logs with glowing cracks and a red ember bed (RDR2), rafters glowing (Ghost), grass blades burning and a black burnt patch (RDR2's ring) |
| **Light on the world** | the fire's light on ground, people and walls | a strong warm pool, falling off fast, with shadows; DF: "torches, gas lights and bonfires can even produce appropriate real-time shadows" ([10:06](https://youtu.be/Dnzuh6I8gnM?t=606)) |
| **Heat haze** | the air shimmering over it | barely visible in any still; low value *(my reading)* |

Sirhaian's order of building is a good model of how the layers stack: a darker, alpha-blended base of flame shapes
first, then a brighter additive layer of the same shapes on top, then a large soft glow, and "now we can make this a
lot darker, that's a lot better, to get some nice contrast" ([8:47 to 11:54](https://youtu.be/5Mw6NpSEb2o?t=527)).
The dark base is what gives the bright layer something to stand out against. Our flames have no such layer: every
flame is all glow.

### How each moves

- **Speed.** Flame gas is fast. In the steady part of a fire the gas rises at about 6.8 × √(height in metres) m/s, so
  about 4.8 m/s half a metre up ([McCaffrey, "Purely Buoyant Diffusion Flames", NIST 1979](https://nvlpubs.nist.gov/nistpubs/Legacy/IR/nbsir79-1910.pdf);
  the constant as I remember it from the fire-engineering handbooks, *my reading*). A lick crosses a 1.5 m bonfire in
  a third of a second. The whole fire also pulses, or "puffs", at about 1.5 / √(width in metres) times a second (the
  earlier study, from NIST): five times a second for a torch, 1.5 for a 1 m bonfire, 0.7 for a 5 m deck fire.
  *Measured:* RDR2's campfire changes by 0.18 to 0.23 of its brightness in a tenth of a second; ours by 0.11 to 0.15
  (B 0.12, E 0.15, C only 0.04).
- **Size over life.** Flames are born big at the fuel and shrink as they rise (X34's `FlameLife` already does this);
  smoke is born small and grows; embers shrink: "sparks do not grow as they move up, like fire and smoke"
  ([Sirhaian 13:29](https://youtu.be/5Mw6NpSEb2o?t=809)).
- **Turbulence.** Embers on damped curl noise, several octaves, slowing as air would slow them (Vainio, inFAMOUS,
  5:02 and 42:55, in the earlier note). Smoke takes the wind and more turbulence as the wind rises (Vainio on Ghost:
  "we also sample the speed of the wind to add additional turbulence as the wind speed increases", [PlayStation Blog](https://blog.playstation.com/?p=345372)).
- **Big pieces against small.** Few large pieces carry the fire; the complexity is inside them, not in their number.
  Julian Love on Diablo's fire filling a third of the screen: "look how little the particles are actually doing ...
  all of the complexity is happening inside the particle at the shading level" ([33:43 to 33:57](https://youtu.be/UJI7vPiu-g4?t=2023)).
  Naughty Dog said the same of Uncharted 3's burning chateau (the earlier study). EmberGen's founder adds a warning
  about flipbooks: a sim with "one long piece that kind of comes out" is a problem, because "if you had this on a
  flipbook and then you have, say, ten sprites, you'd see this arm as it sticks out a lot" ([1:19 to 1:35](https://youtu.be/JrBjEoX28-c?t=79)).
  The same feature repeated on every copy is what makes a field of identical cones.
- **Never repeating.** Love's reason for avoiding flipbooks in Diablo: "once you stare at any flip book for just a few
  minutes, the illusion is broken because eventually you'll see some repeats" ([24:28 to 24:43](https://youtu.be/UJI7vPiu-g4?t=1468)).
  His answer is texture 1 × texture 2 × 2, the second at half the scale and scrolling at another speed, a third at
  twice the scale, and a fourth as a mask ([25:05 to 27:41](https://youtu.be/UJI7vPiu-g4?t=1505)). A flipbook played on
  several particles with random start frames, mirrored, at slightly different rates hides its loop the same way.
- **Spawn rate.** Enough overlap that no gap opens, not so much that the shapes average out. Our B bonfire keeps
  eight alive at once (`FireOption.Bonfire`), every one the full size of the fire.

### Colour and brightness

- **Temperature, steeply.** A blackbody ramp is the standard (the earlier study; loronsodev; Battlefront II). We have
  one (`World/FireHeat`, 1000 to 3200 K, brightness the cube of temperature).
- **But the visible body must be bright orange, not dim red.** In every reference the orange and red parts are bright
  enough to read, not near black. In RDR2's campfire half the flame pixels brighter than 140 of 255 are red-orange
  (green-to-red below 0.55), in Braithwaite's windows two thirds *(measured)*. Ours has almost none: the steep
  brightness of our ramp makes everything we can see yellow and everything orange-red too dim to see.
- **Grey ramp, colour by lookup.** Trümpler: keep the flipbook grey and colour it with "a little lookup gradient",
  which "is better for performance and memory and also gives you as a VFX artist more flexibility" ([38:47 to 39:26](https://youtu.be/KaNDezgsg4M?t=2327)).
  We do this already (the bake holds heat; `_FireRamp` colours it).
- **HDR into the glow and the curve.** EmberGen bakes the fire's emissive channel separately and lets you multiply it
  ("five hundred, or fifteen hundred if you really want to blow out the emission") with tone mapping that "you probably
  want to keep on in most cases" ([6:00 to 6:19](https://youtu.be/JrBjEoX28-c?t=360)). RDR2's bloom takes the whole
  frame with no threshold, in the Call of Duty: Advanced Warfare way (seven half-size steps of a 16-bit float target),
  and "the bloom intensity increases at far distances to get more glow in foggy areas"; the volumetric lighting
  already puts a glow round lights in the fog ([imgeself](https://imgeself.github.io/posts/2020-06-19-graphics-study-rdr2)).
- **The tone curve decides the core.** With a curve, a flame two or three times past white rolls off to cream with an
  orange rim (Ghost). Without one, each channel clips: Ghost of Tsushima's renderer lead shows per-channel clipping
  sends saturated colours toward yellow and changed their curve because "sunsets tended towards this yellow"
  (Patry, 48:27 to 50:58, in the earlier note). That is our fire's flat yellow.
- **Contrast with the scene.** Picaut darkens the scene so "a dark scene adds to bring our bright VFX, making them the
  shining star" ([5:22 to 5:28](https://youtu.be/vWAys_I7zsQ?t=322)); Mental Checkpoint: "contrast is the answer"
  ([6:14 to 6:26](https://youtu.be/gPiRUmVFZ1o?t=374)). RDR2 at night is dark and cool blue-grey; the fire is the only
  warm, bright thing.

### Blending

A darker alpha-blended base under a bright additive top (Sirhaian), or premultiplied blending, which does both in one
draw (ours, since X33). The base must actually **cover**: the flame body is near opaque in every reference, so the
background does not show through the fire. Ours covers little (`_Cover` keeps it faint by night), so the huts and the
dark show through the flames, which reads as a transparent ghost of fire.

### Texture shapes that read well

- **Silhouette first.** Sirhaian paints "a very simple silhouette of what we want the fire to look like", then cuts the
  negative space to "exaggerate some shapes" ([0:53 to 1:59](https://youtu.be/5Mw6NpSEb2o?t=53)). Flame shapes are
  pointed, flame-like tongues with sharp tips and sharp gaps between them, not soft blobs or hair.
- **Sharp edges, soft glow apart.** He blurs the flame with a motion blur upward, not a Gaussian, because a Gaussian
  "blurs absolutely everything" and loses "the edges of the fire" ([3:26 to 3:58](https://youtu.be/5Mw6NpSEb2o?t=206)).
  The glow comes from its own layer and bloom, never from a soft texture.
- **Big sources.** Trümpler: make source textures large and size them down in the engine ([18:38 to 19:08](https://youtu.be/KaNDezgsg4M?t=1118)).
  A 3 m bonfire seen from 3 m stands 600 to 900 pixels tall at 1080p; a 256-pixel frame is stretched three times.
- **Erosion for the fade.** A mask eaten by a rising threshold breaks into pieces as it dies, which "fakes complexity"
  ([39:52 to 40:32](https://youtu.be/KaNDezgsg4M?t=2392)). Our flames fade evenly and are eaten from the root (X34).
- **Reality over from-scratch.** Trümpler, of making effects textures from scratch: "learning simulation takes forever
  ... doing the simulation itself also takes forever ... and then the rendering also takes forever" ([5:59 to 6:15](https://youtu.be/KaNDezgsg4M?t=359)),
  and of his own procedural fire: "why should I do everything from scratch, why not take a flame from a photo"
  ([31:24 to 31:52](https://youtu.be/KaNDezgsg4M?t=1884)). He points to Unity's free CC0 flipbooks, which "have some nice
  flames and some smoke" ([17:28 to 17:41](https://youtu.be/KaNDezgsg4M?t=1048)).

## 2. What the reference games show

Frames in `fire-refs/compare.jpg`. Numbers from two small scripts over the frames: among pixels that read as fire
(brighter than 140 of 255, red over blue), the saturation and green-to-red ratio of the hottest tenth and the dimmest
quarter, the frame's peak, and the whole frame's mean brightness *(measured)*.

| Frame | Peak | Hottest tenth: saturation, G/R | Dimmest quarter G/R | Scene mean |
|---|---|---|---|---|
| RDR2 campfire, two frames | 246, 224 | 0.60, 0.74; 0.62, 0.67 | 0.42; 0.33 | 25; 19 |
| RDR2 Braithwaite Manor | 255 | 0.78, 0.66 | 0.46 | 26 |
| Ghost house fire (outside) | 255 | 0.21, 0.88 | 0.70 | 56 |
| Ghost house fire (inside) | 255 | 0.23, 0.86 | 0.65 | 52 |
| Ghost pampas fire (dusk) | 255 | 0.21, 0.94 | 0.85 | 84 |
| **Ours A bonfire 3 m** | **208** | 0.57, 0.85 | 0.70 | 51 |
| **Ours B bonfire 3 m** | **208** | 0.64, 0.78 | 0.70 | 53 |
| **Ours E bonfire 3 m** | **208** | 0.64, 0.84 | 0.70 | 47 |
| **Ours B ship by night** | 228 (a spark) | 0.50, 0.86 | 0.74 | 34 |

**RDR2** *(my reading, from the frames)*:

- **Campfire at night** (row 1 of the sheet): three or four big flame sheets with crisp, detailed edges and sharp
  licks, the look of a high-resolution flipbook of a real or simulated flame. Pale yellow-orange inside, deep orange
  to red at the edges and tips. The logs are charred and glow red in their cracks; the bed is red-hot. A tight pool of
  deep orange light on the ground, dark a few metres off; Arthur lit hard on one side, his shadow thrown. Few, tiny
  sparks, little visible smoke. The rest of the frame is a dark, cool blue-grey.
- **Ground light barely flickers.** A patch of the firelit ground varies by 0.8% over six seconds in RDR2, against
  4.7% at 1.7 Hz in ours *(measured)*. The life is in the flames, not the light. Ours is not short of flicker.
- **A burning building** (Braithwaite, row 3): flames lick out of every window and up the facade in sheets that
  follow the openings, deep orange, never yellow; the whole air is an orange haze lit by the fire; embers drift; the
  columns and the wagon are black silhouettes against it. The fire reads through light and haze more than through
  flame detail.
- **A grass ring** (row 6, by day): short, sharp flipbook licks laid continuously round the edge of a black burnt
  patch, bright yellow-orange with orange tips; burnt ground behind, untouched grass ahead.
- **Lanterns:** a small bright source with a wide pool of warm light and real shadows; the flame itself is tiny.

**Ghost of Tsushima** *(my reading)*:

- **The core goes to white.** Ghost's hottest fire pixels are nearly unsaturated, cream-white (0.21), with orange left
  only at the rims and in the thin, see-through tails *(measured)*. That is a filmic tone curve at work on a flame many
  times past white, the look Patry's talk describes.
- **Smoke is a wall.** Above the house a thick black-brown column, opaque, as big as the house, lit orange-pink at its
  root and full of embers.
- **Embers are many and tiny**, short motion-blurred streaks and dots, brighter than the flame's edge, filling the air
  over and downwind of the fire.
- **Grass burns on its blades.** Pampas set alight by fire arrows: a bright band of flame rising from the grass itself,
  the blades glowing and catching along the front, sparks thrown off; then black. On the beach, low wide sheets of
  flame lie along the ground with smoke lit warm above them.
- **Torches** (row 2): a bright cream-white flame with a wide soft halo in the air and big, out-of-focus embers.

Two good looks, then: RDR2's **deep, saturated orange in a dark scene**, and Ghost's **white-hot core with orange rims
and heavy smoke**. Both have a strong change of colour with brightness, a fire that is the brightest thing in frame,
and a dark world round it. Ours has neither.

## 3. An audit of ours, element by element

On the X40 branch, at the sheet's views. A to E share everything but the flame body, so most findings apply to all.

### The picture (all options)

- **Capped at 208.** No pixel of any fire view goes past 208 of 255 except a spark on the ship *(measured)*. That is
  B420 (#1133): post-processing, turned on for the glow, squashes the top of the range. Every fire picture since X36
  has been judged 18% too dim at its brightest, and the brightest white in our frame is a dull cream. Our scores were
  given under this fault.
- **No tone curve.** Each channel clips alone, so a bright orange becomes yellow; there is no roll-off to a cream
  core. Our hottest pixels are still strongly coloured (saturation 0.57 to 0.64), like RDR2's, but without RDR2's red
  edges they read as yellow throughout.
- **The night is twice as bright as RDR2's** (mean 47 to 54 against 19 to 26). The sand round the bonfire is lit a
  broad, even yellow-beige, the huts and trees stay visible, and the flames have little to stand out against.

### The flame body

- **A, tongues:** a bouquet of separate teardrops and petals with soft round lobes. Each particle paints a whole flame,
  so many whole flames overlap (the earlier study's diagnosis, still true). Flat yellow, no core, no dark gaps.
- **B, the flipbook:** the best at 3 m, and still wrong. Eight overlapping, half-transparent copies of the bake, each
  the size of the fire, so the thin hot filaments of a 2D simulation pile into a hairy, wispy haze with the huts
  showing through. The bake's own frames (row of `Fire bonfire.png`) show why: six forced fuel columns (`Licks = 7`,
  `LickDepth 0.8`) rising as parallel candle flames, mushroom-cap curls at their tops, the swirling smoke of a coarse 2D
  smoke solver, and a heat field that is bright only low down. At 256 pixels a frame stretched three times on screen,
  the edges are soft. The licks never break off sharply.
- **C, the volume:** a soft glowing spindle with no structure, the slowest to change (0.04 per tenth of a second).
  Not a path.
- **D, the noise cards:** one blobby body with torn edges; the thin sheets show only at the edges; reads as moving
  cloud. On the ship, cones.
- **E, the hybrid:** the most detail near, but busier and flickery, and the same cones on the ship.
- **Speed:** all change about half as fast as RDR2's campfire. The licks drift up rather than shoot up and snap off.
- **Repeats:** B, D and E on the ship and the meadow draw one shape hundreds of times, so the eye sees cones, the
  EmberGen founder's "arm that sticks out" times a hundred.

### Colour

- **One hue from core to edge** (dimmest quarter's green-to-red 0.70, like the middle's), against RDR2's deep
  red-orange edges (0.33 to 0.46). The reason is in `FireHeat`: brightness rises as the cube of temperature, so heat
  below about 0.4 (under 1500 K) comes out at a tenth of white or less and vanishes against the night, and what we see
  is only the yellow upper part of the ramp. The red-orange body that makes RDR2's fire look like fire is there in the
  ramp but too dim to show.
- **Additive pile-up:** eight overlapping layers add their light, and per-channel clipping turns the sum yellow.

### Glow, light and shadow

- **Glow:** bloom exists (threshold 1.1), but with the 208 cap little passes it, and there is no lit haze in the air
  round the fire (RDR2's Braithwaite, Ghost's beach). The torch has no halo worth the name (row 2).
- **Firelight on the ground:** broad and even; it lights a big disc of sand almost uniformly, instead of a bright pool
  falling off fast. No shadows from the logs, the stones or the player (`FireLights` is unshadowed by design; the
  player and kit get Unity point lights).
- **Flicker:** more than RDR2's, not less. Not a problem.

### Embers and sparks

Long, thick orange dashes, few of them, the same colour as the flame (`Sparks`, stretched by speed). Ghost's are tiny
bright points and short streaks, many, white-yellow at the core, on wandering paths. Ours read as falling straws.

### Smoke

- **Bonfire:** a muddy brown, see-through smear above the flames, apart from them; it does not grow out of the flame
  tips, and is not lit from below strongly enough to read.
- **Ship:** A has dark round puffs over the flames, the best of the five; B to E have thin grey wisps. Neither has
  Ghost's thick dark column the size of the ship.
- **Meadow:** a single pink-brown blob of a column at 30 m (all options); the photo's wall of smoke is missing.

### Fuel and scorch

- **Bonfire:** a tepee of clean, smooth, dark cylinders with bright orange cut ends; no charring, no glowing cracks,
  no red bed of coals. The fire stands behind a stick sculpture instead of burning the wood. This matters more than it
  looks: in RDR2's campfire the glowing logs are a quarter of the fire's picture.
- **Meadow:** the burning strip glows on the ground, and the burnt ground behind is good (X33). But the grass blades
  don't burn; flame particles sit over the strip.
- **Ship:** the burning planks glow in cracks (X33), which is right; the flames don't hug the structure.

### Heat haze

We have it (`_Shimmer`). It does not show in stills, nor much in the references. Leave it.

## 4. What it would take to reach "great"

Ranked by how much each changes the picture, each judged against a frame on `compare.jpg`. Every step ends in the
same views as X40's sheet, photo and game frame beside it, and the two measures used here (hue by brightness and
change per tenth of a second), so "better" is a number as well as a look.

**Does tonemapping have to come first? Yes.** Steps 1 and 2 change what every colour on screen turns into; tuning the
fire's ramp, brightness and blending under today's clipping and then adding a curve would mean tuning it all again.
The flame-body work (steps 3 and 4) can start alongside, but no colour or brightness in it should be settled before
step 1 lands.

1. **Let the picture get bright, and give it a tone curve** *(largest; every view)*. Fix B420 so post-processing
   passes colours through untouched. Then choose a curve (#1113), with the bonfire, the torch and the burning ship by
   night added to its test views beside the sunset and the sea. The bar: a flame two to four times past white comes
   out cream at its centre with an orange rim, a bright orange stays orange, nothing turns lemon yellow. URP's ACES
   bends reds toward yellow (Ghost moved its red primary to stop this), so try Neutral, ACES and a hue-keeping curve of
   our own through URP's grading LUT. Compare against Ghost's house (row 4).
2. **Darken the night and tighten the firelight** *(large; every night view)*. Lower the night's ambient and exposure
   so the scene round a fire sits nearer RDR2's mean (about 20 to 30 of 255 at the sheet's bonfire views). Make the
   fire's light fall off faster and redder, so the sand is a tight deep-orange pool and dark beyond. Give each big fire
   one shadowed light (RDR2 renders shadow cubes for "campfire shadows and shadows from Arthur's lantern",
   [imgeself](https://imgeself.github.io/posts/2020-06-19-graphics-study-rdr2)). Compare with row 1.
3. **Recolour the flame: a bright orange body, a red edge, a hot centre** *(large; near views)*. Change `FireHeat` so
   brightness falls more gently than colour reddens: the visible body 1300 to 2000 K at about full brightness, the core
   two to four times past white, the edge a bright deep orange before it goes dark. Target: the dimmest visible
   quarter's green-to-red at or below 0.45 (RDR2), the hottest tenth's saturation below 0.65 for RDR2's look or 0.3 for
   Ghost's. The user picks which of the two; RDR2's is the one they named.
4. **Few, bold sheets in three layers** *(large; the bonfire and torch first)*. Draw a near fire as two to four large
   flipbook sheets, not eight: a near-opaque body layer that covers what is behind it (raise `_Cover` by night), a
   brighter lick layer, and a big soft glow particle. Random start frames, mirroring and slightly different play rates
   on each, so no loop or repeated lick shows. Erode the fade instead of fading evenly. Play the licks fast enough that
   the change per tenth of a second reaches RDR2's 0.18 or more. Compare with row 1.
5. **A better flipbook** *(large; near views)*: section 5. Without it, steps 3 and 4 make a better-lit version of the
   same hairy candle flames.
6. **Glowing fuel and an ember bed** *(medium-large; the bonfire, the torch head, the ship, the meadow)*. Char the
   bonfire's sticks and logs and give them glowing cracks and a red-hot bed of coals by the same heat ramp (the ship's
   planks already do this, `KitPatches.hlsl`); let the meadow's burning grass blades glow and blacken along the front.
   Compare with row 1 (RDR2's logs) and row 5 (Ghost's blades).
7. **Group big fires into a few big sheets** *(large for the ship and the meadow)*. X38's plan: gather the burning
   patches into a handful of regions, each drawn with a few large sheets playing a big-fire bake, side tongues only
   where planks burn through; the meadow front as a continuous band of overlapping sheets, fewer and bigger with
   distance. Compare with rows 3, 4 and 6.
8. **Smoke that grows out of the flames** *(medium; large for the ship by day)*. Start the smoke at the flame tips
   (the bake already holds a soot channel; use it for the top of each sheet), thick and dark for big fires, lit orange
   from below, shadowed by the sun (#1115), and big: the ship's column as large as the ship. Compare with row 4.
9. **Embers like Ghost's** *(medium)*. Many more, much smaller, HDR-bright with a white-yellow centre, short streaks
   only when fast, on damped multi-octave curl noise, more of them downwind and over big fires. Compare with row 4.
10. **Air glow round big fires** *(medium, at night)*. A haze lit by the fire round the ship and the meadow front
    (our fog taking the `FireLights`, or a big soft glow card), as in Braithwaite. Compare with row 3.

Not worth doing now: more light flicker (ours already flickers more than RDR2's), heat haze, a volume (C).

## 5. Would a hand-made flipbook beat our own simulation's bake?

**What the games use.** Nearly every shipped realistic fire is a flipbook baked offline in Houdini or EmberGen, or
filmed, played on a few large particles (the earlier study's survey; Trümpler; EmberGen; Naughty Dog). RDR2's and
Ghost's flames look like this *(my reading)*: crisp, high-resolution sheets with the tearing and pinching-off of a real
flow.

**Why our bake falls short.** X37's bake is a coarse 2D smoke solver at 256 pixels a frame, with forced fuel columns
(`Licks`), heat that cools fast, and vortex curls. Its frames look like rising smoke with candle flames in it: parallel
columns, mushroom caps, soft heat, wisps. A 2D solver also has no depth: the sheets don't fold over each other as real
flame does. On top, the game plays eight copies at once. The bake is a fair first pass, not an artist's flipbook.

**Three ways forward:**

| | Look it can reach | Work | Fits "made from numbers" |
|---|---|---|---|
| **Our sim, baked with an artist's eye**: 3D (about 128×128×256, run offline, minutes of bake time), rendered front-on with emission and soot absorption, 512 pixels a frame, combustion that burns fuel to heat in a thin sheet, no forced licks, vorticity kept up, frames picked and looped with care | likely 8/10 near, after several rounds | M to L, uncertain: tuning a fire sim takes the pros weeks (Trümpler 5:59) | yes |
| **EmberGen** (a fire preset tuned by eye, exported with emissive, motion vectors and soot) | 8 to 9/10 near, in a day or two | S to M, plus a licence | no: the bake can't be rebuilt by the scene builder |
| **CC0 flipbooks** (Unity Labs' Houdini fire and smoke) | 7 to 8/10 near, at once | S | no, but free to ship |

**Plainly:** the rule that textures are made from numbers does not cap how good our fire can get, but it costs time
and risk, and for flame quality specifically it is the most expensive place to hold to it. The steps that matter most
(1 to 4, 6 to 9) don't depend on it at all. My recommendation:

1. Do steps 1 to 4 with today's bake, so the flipbook question is judged on a fixed picture.
2. Then run **one yardstick round**: Unity's CC0 fire flipbook in the same shader, the same views, not to be shipped
   unless the user says so. Beside it, our bake. That shows in a day how much frame quality is worth.
3. If the yardstick is clearly better, the user decides: allow imported (or EmberGen) flipbooks for fire, or fund the
   3D bake with the yardstick as its target. If they are close, keep ours.

This is the user's call. If the bar is RDR2 and the schedule matters, an imported flipbook for flames only is the
faster road, and nothing else in the fire needs to change for it.

## Experiments this suggests

Not filed here (the curator decides): (a) B420 fixed, the X40 sheet taken again, before any score is trusted; (b) the
tone-curve experiment #1113 with fire views added; (c) the hue-by-brightness and change-per-tenth measures added to
`boat-fire-look.mjs`, so every fire round reports them beside its pictures; (d) the CC0 yardstick round.

## Reference frames

Kept only in the scratchpad's `fire-refs/` (`raw/` frames, `sheets/` contact sheets, `compare.jpg`), never committed:
they are Rockstar's and Sucker Punch's copyright, grabbed from the YouTube videos listed under "Sources read" for
study only. The real photos on `compare.jpg` are X31's Wikimedia Commons set (`unity/Builds/pictures/X31/refs/`, its
`sources.txt` gives authors and licences).
