# Coding Adventure: Simulating Smoke (Sebastian Lague)

- **Link:** https://youtu.be/Q78wvrQ9xsU
- **Channel:** Sebastian Lague (1.41M followers), a game developer's well-made coding videos, each with its result on
  screen.
- **Numbers:** 694,508 views, 31,986 likes (4.6%), 1,300 comments, 41:39, uploaded 2025-10-11.
- **Why it was picked:** fire had four notes, on flames (Shader Sauce), on smoke's light and embers (inFAMOUS), on
  spreading (a fire chief) and on fire at sea (fireships). None had read how smoke *moves*. Our smoke is particles
  pushed by one wind, and our flames come from a fluid simulation of our own (X37) that no note had compared with a
  reference. This is the best-liked smoke video found by far, a tutorial with its result on screen, and no note has
  read this channel before (it was only named among the rejected). Rejected: WIRED's "How to Start a Fire in a
  Survival Situation" (2.3M views, 2.2% likes; making fire by hand, which the game doesn't have yet: a `play` question
  more than a fire one), EmberGen-to-Unreal (42k views, a tool's workflow), Wt FX's sea smoke for House of the Dragon
  (83k views, 2 minutes, no technique).
- **Tags:** smoke, flames

## What it teaches

- **A grid of cells, not particles (0:30 to 2:00).** Air is held as speeds on a grid, kept "incompressible": what
  flows out of a cell must flow in elsewhere. The speeds are stored on the cells' edges, which makes the balance easy to
  check and the pressure easy to apply (2:38 to 6:20).
- **Pressure is solved, then subtracted (7:56 to 10:42).** Each cell's pressure is its neighbours' average less what
  flows out of it, solved by going over the grid again and again (Gauss-Seidel). Subtracting the pressure's slope from
  the speeds removes the imbalance, and at once the flow curls back on itself and "gives the feeling of a fluid".
  Walls are cells the flow can't cross (10:49 to 12:22).
- **Move things by looking back (18:38 to 21:40).** Pushing values forward along the flow oscillated and blew up. The
  steady way is semi-Lagrangian: for each cell, step back along the flow to where its stuff came from and take what is
  there. It runs in parallel, which forward-splatting doesn't.
- **Cheaper solving (23:26 to 30:20).** Over-relaxing the solve by about 1.7 cuts its error most. On the GPU, the
  cells are solved in a red and black checkerboard, half at a time, so each pass has fresh neighbours.
- **What the cheap method costs (25:38, 27:11).** The flow loses energy and the smoke is "gradually eaten away" by the
  interpolation; more cells need a smaller time step and many more solving passes. He wants sharper interpolation and
  "vortex confinement" next to get the fine swirls back (39:34).
- **Obstacles and eddies (31:30 to 33:30).** Smoke streaming past a round obstacle splits, then starts shedding swirls
  from alternate sides, the street of swirls "that can form in the clouds over islands".
- **Heat makes it rise (37:40 to 40:20).** A temperature carried with the smoke, compared with the air's own, lifts hot
  air and sinks cold; the smoke's weight drags it down. Two walls channel the plume; a row of cold balls makes the air
  round them sink.

## Against ours

(Read 2026-12-20 in the research worktree: `Look/FireFlow.cs`, `Land/VillageFires.cs` (the smoke's `Carry`),
`Land/CLAUDE.md` "How fire looks" and the village's smoke (B128), `Land/Shaders/Smoke.shader`'s head, and
`unity/docs/weather-and-storms.md` on the breezes and the wind everything feels.)

- **Ahead: the flames' simulation.** `FireFlow` is the video's method with the two steps he leaves for next time
  already in it: a MacCormack step that sharpens the heat, fuel and soot so they aren't eaten away by the
  interpolation, and vorticity confinement that keeps the swirls up. It also burns fuel into heat and soot and is
  stirred by a seeded noise. It is baked offline into a flipbook, so its cost never touches the frame. The `flames`
  tag stays at 3; its open fault is the 4-second loop (#1433), not the simulation.
- **Level: smoke that rises, cools and leans with the wind.** The village's puffs leave the fire with no speed of
  their own, rise at 3 m/s falling to a tenth as they cool (`SmokeRising`), and take a growing share of the wind as they
  leave the fire's shelter (`SmokeDrifting`), wavered by noise. That is the video's buoyancy as a fixed curve. It
  reads right in one weather.
- **Behind: the smoke's rise ignores the air.** The curve is the same at a calm dawn, a hot afternoon and before a
  front. Real smoke rises against the air's own warmth, so under a lid of cool still air at dawn it flattens into a
  lying sheet, and before rain it hangs low. A crew could read both from the anchorage, and our rules want such signs.
  Filed as #1470.
- **Behind: the smoke goes through things.** Every puff drifts on one wind (`theSea.WindAt` at the fire), so the
  plume passes through huts, the hillside and a burning ship's own sail without bending. The video's smoke splits
  round an obstacle, curls in its lee and sheds eddies. On screen it would show a crew where the lee of a hill or a hut
  lies. We already have the solver for it in `FireFlow`. Filed as #1471, beside #1183 (an island's wind shadow on the
  sea), the same idea at the island's scale.
- **Not for us: a full 3D smoke field drawn by ray marching.** He stays in 2D, and even there 1920 by 1080 runs at 10
  frames a second. The study (`docs/design/studies/fire-rendering.md`) already judged a volumetric fire not worth its
  cost, and the same holds for a plume.
- **Not for us: the paint toy and image smearing** (35:00 to 37:40). Fun, but no part of the game.

## Experiments

- #1470: would the village's smoke rising by its heat against the air's (flattening into a sheet under a lid of cool
  air at a calm dawn, tall on a fair afternoon, beaten low before a front) make the smoke a weather sign a crew reads
  from the anchorage?
- #1471: would the village's and a burning ship's smoke carried by a small flow solved round the ground, the huts and
  the hull (dipping into the lee, curling behind huts, shedding eddies downwind) read as real air and show a crew where
  the shelter is?
