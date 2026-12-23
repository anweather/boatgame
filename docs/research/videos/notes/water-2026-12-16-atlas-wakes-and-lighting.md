# Water: "Wakes, Explosions and Lighting: Interactive Water Simulation in Atlas" (GDC 2019)

- **Link:** https://youtu.be/Dqld965-Vv0
- **Channel:** GDC (555k followers); the talk is by Atlas's engine programmer (Grapeshot Games) and an NVIDIA
  developer-technology engineer, the people who built it.
- **Numbers:** 14,527 views, 352 likes (2.4%), 37 comments; 48:34; uploaded 2021-06-25 (given at GDC 2019).
- **Why this one:** the two water notes read Acerola's FFT ocean and Sea of Thieves's foam; this is the studio talk
  both of them lean on (Acerola takes the JONSWAP spectrum and the scatter formula from it), on a different question:
  how the sea is lit at a distance and how a boat's wake is drawn. Searches: "shoreline waves breaking rendering game"
  (only short clips), "GDC ocean rendering water talk", "water color absorption scattering shader shallow deep",
  "Assassin's Creed ocean technology" (no tech talk with captions). Far Cry 5's water talk (4oDtGnQNCx4, 56k) is
  mostly rivers and lakes; left for hydrology.
- **Tags:** swell, foam-and-spray, wakes, surf, sea-light

## What it teaches

- **Four frequency bands (5:00 to 7:15).** One FFT square either repeats or lacks detail; split the spectrum into four
  bands, each its own small FFT over its own size of sea, and add them. The smallest band's repeats hide because the
  bigger bands' sideways push distorts it.
- **Two JONSWAP spectra (7:16 to 10:05).** Phillips assumes a sea the wind has blown on for ever; JONSWAP (North Sea
  buoys) adds fetch, the peak's sharpness, spread and a low-pass. Two at once: the local wind sea and a long swell from
  a storm far off.
- **A float from a fitted plane (10:13 to 14:40).** Forces summed at points along the hull were noisy at the server's
  slow tick, hard to tune and made players seasick; instead fit a plane through the sampled heights and follow it with
  a spring. Heights at a place found by a few Newton steps, since the FFT sea is pushed sideways (14:46 to 15:55).
- **The sea as a rough surface, lit by its statistics (16:40 to 27:05).** The waves too small to draw are a
  distribution of facets: store the slopes and their squares per band (LEADR mapping), so the variance along each axis
  and their covariance mip down right and give an anisotropic roughness. With it: an analytic sun glint that stays
  smooth at any distance; the sky's reflection from a few cones instead of one noisy ray; Walter's masking and shadowing,
  so the far glitter isn't too bright (the moonlight shot at 25:40 shows it best); and a Fresnel for rough water, so the
  far sea doesn't turn to a pure mirror.
- **Scatter by fudge (27:06 to 29:45).** More scatter near the crests, looking toward the sun, and looking straight
  down into the water, plus bubbles and a shallow, diffuse-like term; the scatter is what gives the water its colour.
- **Foam as energy (30:10 to 31:15).** Where the Jacobian says the surface is squeezed, inject "turbulent energy" into
  a texture that spreads and dies; add the bands' energies and use them to blend foam textures; foam is rougher.
- **Close-ups and distance (31:18 to 33:45).** Bilinear magnification breaks the variance-from-moments formula: fade
  the variance to zero when magnifying (a mirror close to) and filter the slopes bicubically. Each band's
  displacement is faded out past about 30 of its tiles, where the mesh is too coarse to carry it.
- **Whitecap particles (34:05 to 36:45).** Seed tracer particles over the view's triangle on the sea; each wakes up
  only if the foam texture says it sits on a whitecap, else dies unseen.
- **Wakes with dispersion (37:42 to 42:20).** Their shipped wakes were decals; the prototype is Tessendorf's eWave: a
  1k grid of heights and velocity potentials taken to the frequencies by FFT, each turned by its own dispersion, back
  again, damped at the square's edges. A moving point makes a near-perfect Kelvin wake; long waves outrun short ones;
  the waves run on after the boat stops. Foam from the same Jacobian rule; the slopes added to the wind sea's. Both
  simulations together barely a millisecond.
- **Explosions (42:24 to 43:10):** a shock ring of random displacement, a crater, falling debris.
- **The shore (47:00 to 48:15):** they taper the sea to the shore so rafts can moor and sleep on the server; a
  Gerstner breaking-wave prototype was left out for play's sake.

## Against ours

Ours: `unity/Assets/Boat/Scripts/Sea/` (`Wake.cs` and `Wake.shader`, `Sea.shader`, `SeaFoam`, `Surf`, `Spray`,
`SprayClouds`, `SeaKeptOut`) and `unity/docs/sea-and-waves.md`.

- **Ahead, the swell.** Their two spectra are a wind sea and one swell; ours has the far swell, a kept island's bent
  swells (B114) and a storm's swell arriving before it (B115), each with its own way and memory of the wind (D12).
- **Ahead, the shore.** They taper the sea flat at the shore; ours breaks surf on each island's bed (`Surf`, B06) with
  the wash up the sand (B179).
- **Level, distant light.** `Sea.shader` already takes a roughness from the slopes the pixel can't see (`mss`, less
  what each mip of the small-wave squares still shows: their LEADR idea for one number), GGX with a Smith-like
  visibility (`seenBoth`) for the glints, and Bruneton's mean Fresnel for rough water.
- **Level, foam, spray and the hull kept dry.** Foam from the fold kept and decayed in a texture (`SeaFoam`); spray and
  clouds off breaking crests (`Spray`, `SprayClouds`); the sea kept out of a hull (`SeaKeptOut`, their distance field).
- **Level, explosions.** `Wake.Splash` rings the water and bursts foam where a thing falls in; we have no gunpowder.
- **Behind, the wake's shape.** `Wake` carries the hulls' push with a plain wave equation at one speed (1 m/s), so the
  wake is a Mach cone: about 42 degrees each side at 1.5 m/s, 14 at 4 m/s, 7 at 8 m/s, with no waves across the track.
  A real wake (and their eWave) keeps about 19.5 degrees at every speed, with feathered arms and transverse waves behind
  the stern, and runs on after the boat stops. From the deck a sailor watches the wake more than anything else on the
  water. Experiment #1172.
- **Behind, the glitter's shape.** Our roughness is one number, the same up, down and across the wind; theirs keeps a
  variance per axis and their covariance. Cox and Munk measured the slopes along the wind rougher than across it, so a
  real glitter path stretches along the wind and changes as the boat turns against the sun. Experiment #1173.
- **Not for us, the FFT bands and the Newton height search.** Our big waves are a sum asked anywhere as one function
  that the boats float on (D3); the first water note and #1102 settled that.
- **Already open, the fitted-plane float.** That is #1105; a comment there names this talk as its source.

## Experiments

- #1172: a wake with water's real dispersion, to see whether it opens into a Kelvin wake.
- #1173: a rougher sea along the wind than across it, to see whether the sun's glitter reads truer.
