# The Visual Effects of inFAMOUS: Second Son (GDC 2014)

- **Link:** https://youtu.be/o2yFxPY2b1o
- **Channel:** GDC (555k followers). The talk is by Matt Vainio, a senior VFX artist at Sucker Punch.
- **Numbers:** 33,590 views, 845 likes (2.5%), 28 comments, 52:05, uploaded 2018-01-04 (the talk is from GDC 2014).
- **Why it was picked:** the fire theme already has the study `docs/design/studies/fire-rendering.md`, the tasks X36 to
  X40 (glow, baked flipbooks, a side-by-side test) and a Blender fire tutorial. This talk is a studio's own breakdown of
  smoke, ash and embers in a shipped game. It covers what those don't: how smoke and embers sit in the scene's light
  and shadow, how glowing effects stay readable from day to night in HDR, and how lights are spawned from particles.
  It is the first note from GDC's channel. Rejected: Nintendo's "Breaking Conventions with Breath of the Wild" (fire
  spreading over grass, 569k views), which has its captions turned off. Also rejected were "How to (Not) Create
  Textures for VFX" (overlaps the flipbook study) and short engine tutorials.
- **Tags:** smoke, embers, fire-light

## What it teaches

- **Smoke needs wind, turbulence and the scene's light (2:25).** When they studied real smoke, two things decided
  whether it read as real: turbulence and wind in its motion, and "lighting the particle system so that it acts
  correctly in the scene and didn't feel composited in."
- **Ash and embers carry the danger (3:30).** Smoke alone doesn't feel dangerous ("cigarette smoke in your face is
  annoying; a cigarette put out on your face hurts"). So their smoke carried a storm of hot, bright ash. The bright
  bits make it readable at any time of day.
- **Embers moved by curl noise, damped (5:02, 42:55).** Ash moves by curl noise, then eases back toward a target. Most
  curl-noise demos let particles gain energy forever. Damping them, so they slow as air would slow them, "led to a lot
  more believable results". Several octaves give large and small swirls. The noise is re-seeded each time, so no two
  firings match.
- **A rolling billboard without a flipbook (12:46).** The UVs are magnified so the texture scrolls faster at a card's
  centre than at its edge. A single smoke card then looks like a rolling ball. "I think we had maybe two animated
  flipbooks in the entire game."
- **Particles belong in the scene (34:09 to 40:09).** All particles go through one shader so that they sort and light
  alike. Particles cast shadows, built from one soft blob a particle in a particle shadow buffer, with a strength per
  emitter: low for water vapour, high for thick smoke. They receive the scene's shadows (a character flying through a
  plume shadows it). They take bounced light from the same light probes as the world, one about every 3 to 5 m, so a
  plume picks up the colour of the place it is in. A per-emitter weight on the sun shades steam lightly and smoke
  strongly.
- **Lights from particles (20:35, 36:09).** Any particle may carry a point light. Fewer, larger lights with a soft
  falloff gave a better total light than many small ones. A light that stands for many small sources gets a blurred
  highlight (its gloss turned down).
- **HDR brightness across the day (40:23).** When the effects were made physically right, a bolt balanced for day was
  "as bright as the surface of the Sun at night", and the eye adaptation turned the rest of the screen black. Balanced
  for night, it could not be seen by day. They fell back on a per-emitter brightness offset tuned for each time of
  day, by hand, and wanted it automatic next time.

## Against ours

(Read 2026-12-15 in the research worktree: `Land/CLAUDE.md` "How fire looks", `Land/Shaders/Smoke.shader`,
`Land/Village.cs` `Sparks`, `Land/Torch.cs`, and the study.)

- **Level: ember motion.** The bonfire's sparks rise on Unity's noise module with drag
  (`limitVelocityOverLifetime.drag` 0.6) and fade from yellow to deep red (`Village.Sparks`), and the torch's sparks
  do the same. That is the talk's damped noise. Ours has one octave and theirs has several, a small difference.
- **Level: fire's light on its surroundings.** `World/FireLights` has eight slots, each flickering, with a width
  (`FireLights.Hold(..., wide)`; the valley's front is 6 m wide). These are few large soft lights, which is the talk's
  finding.
- **Level: ambient on smoke.** Our smoke takes the sky's ambient light (`SampleSH(up)`), as theirs takes the probes'.
  Ours is the sky's light only, with no local probe, but our scenes are open air, so the difference matters little.
- **Behind: smoke in the sun's shadow and casting its own.** Our smoke takes `_MainLightColor * 0.45` with no direction
  and no shadow lookup. `Smoke.shader` has no ShadowCaster pass. A plume in a cliff's shadow or in the lee of the
  hull is as bright as one in full sun, and a big plume by day casts nothing on the sea. This would show most on the
  burning ship by day and the bonfire's plume. Filed as #1115.
- **Behind (to watch in X36 and X40): brightness from day to night.** We have no HDR on the screen yet. `Flame.shader`
  already varies its halo and edge by day (`day` from `_MainLightColor`), but X36 brings real brightness and glow, and
  their problem will arrive with it. Added to X40 as a comment rather than a new experiment.
- **Not filed, offered: the rolling billboard.** Our puffs already turn their billows with 3D noise from their own
  centre. The magnified UV is a cheap extra for X40's option D or for smoke, so it went into the X40 comment.
- **Not for us: the expression-based particle editor** (28:00 to 33:40). It is a studio tool. We build effects in
  code from numbers already.

## Experiments

- #1115: would smoke that takes the sun's shadow and its sun side, and casts a soft shadow on the ground and the sea,
  make a burning ship's or a bonfire's plume read as solid by day?
- A comment on #1100 (X40): one brightness setting across day and night for every option, the rolling-billboard trick
  for option D, and the few-large-lights rule.
