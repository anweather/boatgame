# Shader Sauce: How to Use Shaders to Create Stylized VFX (GDC 2021 VFX Summit)

- **Link:** https://youtu.be/pqdVG_qcKok
- **Channel:** GDC Festival of Gaming (555k followers). The talk is by Veer Sharma, a VFX artist at ProbablyMonsters.
- **Numbers:** 43,846 views, 1,701 likes (3.9%), 53 comments, 60:50, uploaded 2022-11-02 (the talk is from 2021).
- **Why it was picked:** fire's two notes cover smoke, embers and firelight (inFAMOUS) and spreading (a fire chief).
  The `flames` tag had never been compared with a talk ("no talk has been read on flames themselves"). This is a VFX
  Summit talk on the few shader tricks most game fire is built from: scrolling, alpha erosion, UV distortion,
  gradient maps and vertex offset. It has the best like rate of the fire talks found. GDC's channel has been read
  once before (inFAMOUS), but no flame-specific talk with captions ranked higher. Rejected: "How to (Not) Create
  Textures for VFX" (GDC, 88k views, overlaps the flipbook study); Gabriel Aguiar's Unity Shader Graph flames (208k
  views, a single-shader tutorial, less to compare); Be Smart's "What Is Fire?" (12.8M views, 3:38, flame chemistry
  that the study's blackbody ramp already uses).
- **Tags:** flames

## What it teaches

- **Stylised is a design space, not a line (2:14 to 4:14).** You can stylise colour and keep realistic motion, or
  the reverse. The same few shader tricks serve Breath of the Wild and Assassin's Creed alike. Nothing in his demo is
  hand-drawn or simulated.
- **Scroll a texture along a strip's UVs (5:16 to 10:24).** A strip or ring mesh with flat UVs carries a scrolling
  texture. Wrap mode loops it (Gears 5's waterfall, Spyro's lava falls). Clamp mode plays it once from A to B (a sword
  slash, a tracer). A ring with its UVs from the inside out sends ripples or a shockwave outward.
- **Alpha erosion, not a fade (11:25 to 14:29).** Subtract a rising threshold from a greyscale mask and clamp it, so
  the thing is eaten away from its dark parts first rather than going uniformly see-through. Breath of the Wild's
  smoke and Assassin's Creed's blood go out this way.
- **UV distortion brings a still card to life (14:29 to 21:39).** Add a scrolling noise, remapped to -1..1, to the UVs
  where another texture is read. A low frequency gives lobes, and a high one gives fizz. "If we take a look at Legend
  of Zelda once again, you can see these fires. They were all done using the UV distortion shader... You do not need
  to simulate them in a software like Houdini" (19:38). He points to Simon Trümpler's talk on Rime's fire for more.
- **Vertex offset (21:39 to 26:00).** Push vertices along their normals by a scrolling noise for a blobby, flowing
  shape. It drives Abzû's and The Pathless's fish and birds without bones, grass in the wind, and a pouring stream.
  A black-to-white mask (head to tail) says where it acts.
- **Gradient mapping (27:00 to 28:40).** Read a greyscale value into a colour ramp. One texture then gives many
  colours, and the ramp can be tuned live in the engine (Unreal's curve atlases). Clamp the ramp, or its last pixel
  wraps (47:59).
- **Drive it all from the particle (30:44, 51:00 to 57:10).** Expose offset, erosion and distortion as per-particle
  values, then curve them over each particle's life: the slash scrolls from -1 to 1 and erodes from 0.35 s.

## Against ours

(Read 2026-12-19 in the research worktree: `Land/CLAUDE.md` "How fire looks", `Land/Shaders/FireOptions.hlsl`,
`Land/Shaders/Flame.shader`, and the study `docs/design/studies/fire-rendering.md`.)

- **Ahead: the colour ramp.** The talk's gradient map is a ramp painted by eye. Ours (`World/FireHeat`) is the
  blackbody's colour from 1000 to 4000 K, kept in linear light (X38) and handed to every shader, with a floor on the
  edge's heat and cooling up the card. That is the talk's trick with physics behind it.
- **Ahead: the flame's motion itself.** The talk makes motion by distorting a still card. Ours is a fluid simulation
  of our own, baked into 64 frames, with its own motion vectors. Two frames are slid along that motion and blended
  (`Baked`), which is the step past both a plain flipbook and a distorted card.
- **Level: erosion.** Our flame is eaten by thresholds, never faded whole. Age raises the cut (`eaten`, from
  `i.uv.w`). By day, noise bites the cool rim (`TornByDay`), and the tops tear away up the card (`_Torn`, `rises`).
  In X31's tongues, a fading flame is eaten from its root up (X34). That is the talk's alpha erosion, curved over
  life as his particle curves are.
- **Level: values from the particle.** Each flame carries a stable random and its age in `TEXCOORD0.zw`
  (`FireOption.Streams`), and the shader curves its erosion by them. This matches the talk's dynamic parameters.
- **Behind: no distortion on the baked sheet.** The sheet is read at the card's own UVs, bent only by its baked
  motion. It loops every 4 s (64 frames at `_FireFps` 16), and only the starting frame differs from flame to flame.
  With the bonfire's 3 particles living long, a crew sitting at the fire may catch the repeat, and no wind sways
  the tongues inside the card. A small rising distortion, its own seed per flame and pushed downwind, is the talk's
  cheapest fix. Filed as #1433.
- **Not filed: scrolling strips for falls and slashes.** The forest island's waterfall (B151) and a thrown spear's
  trail could take the talk's strip scroll. They belong to the hydrology and combat areas and have their own looks,
  so they are named here, not filed.
- **Not for us: hand-painted textures and Unreal's tools** (curve atlases, Cascade). Our textures are made from
  numbers by our own tools (D-rules), and the engine work is Unity's.

## Experiments

- #1433: would a little rising noise that bends where the flames' baked flipbook is read hide its 4-second loop and
  give each big flame its own flicker and lean, where now every flame repeats exactly every 4 s?
