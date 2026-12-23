# Weather: "The Fog Is Lifting: Volumetric Rendering in Enshrouded" (Keen Games, Graphics Programming Conference)

- **Link:** https://youtu.be/ERcUNJ7_s_s
- **Channel:** Graphics Programming Conference (6k followers), Breda's graphics programmers' conference; the speaker is
  Philipp Krause, senior graphics programmer at Keen Games, on the reworked fog of Enshrouded, a survival game whose
  name and play rest on a fog. No note had read this channel or Keen Games.
- **Numbers:** 3,342 views, 66 likes (2.0%), 2 comments; 55:03; 2026-04-10.
- **Why this one:** weather was the first of the themes with the fewest notes in the table's order. The four weather
  notes read rain, squalls, the wind and weather systems; none read fog, and the `fog` tag said "no reference has been
  read". Searches: "volumetric fog rendering games", "sea fog rendering game", "Lagarde dynamic rain". This is the
  makers' own talk on a fog the player must see coming and keep out of, the nearest thing to a sailing crew's fog bank.
  Left for later: the same game's earlier talk, "Volumetric Fog in Enshrouded" (OR8HbFnQdlk, GPC 2024, the first
  system and its dynamic fog volumes), Digital Foundry's "Tech Focus: Volumetric Lighting" (G0sYTrX3VHI, 141k, god
  rays and fog across games), "Better fog in Unreal, Unity, Godot and Blender" (Boars In Rome, Wc9Zspy16YI, 12k).
- **Tags:** fog, haze, seeing-the-wind

## What it teaches

- **What fog does to light (1:00 to 5:00).** Fog is many tiny particles: they absorb light, scatter it out of a ray and
  scatter other light into it. How the scattered light spreads is the phase function: even every way, or (the
  Henyey-Greenstein one) mostly forward or back by one number, g. Extinction is absorption plus scattering;
  transmittance is what is left over a distance. With no closed form for uneven fog, you sample along the ray.
- **Two ways to march (5:00 to 7:00).** Ray marching: step along each view ray, sum light and transmittance. Froxels
  (frustum voxels): a coarse 3D grid fitted to the view, filled once a frame and summed front to back, so any pixel
  reads its fog in one lookup; cheap, soft, good for thin media (the air, a height fog). Enshrouded uses both: froxels
  for the air, the weather fog and the height fog; a fine ray march only for its dense, dangerous shroud (24:00).
- **A danger fog must have a readable edge (7:00 and 14:10).** The shroud hurts and kills, so "the shroud border must
  be clearly visible so that the player can avoid it". The world-wide fog is stored coarse (60 m voxels in a sparse
  virtual texture over the playable area), so near the player they add a fine 128-cube signed distance field (one for
  dangerous, one for deadly fog) built each frame on the GPU, and march by it. A design rule before a technique.
- **Fog from the weather (17:00 to 19:30).** Sky by precomputed tables (sun and moon through the air, Rayleigh and
  Mie); a "high fog" with an exponential falloff with height for depth in the image; and a weather fog under the
  clouds where it rains or snows, a top-down 512-square map of density and its top height, made at run time from the
  weather's cloud and rain maps, so the fog stops where the cloud starts.
- **Shadows in fog (20:30 to 23:00).** A coarse 3D volume of the sun's transmittance (32 m a voxel) swept along the
  light each frame, starting from the clouds' shadows, so fog and clouds shade the fog below them; plus the cascade
  shadow map near.
- **Fog that moves (35:30 to 36:30).** The fog's density is eroded by a tiling 3D detail noise scrolled along the
  global wind and cross-faded between two noises over time, "to create the illusion of moving and wobbling fog".
- **Lighting the fog (36:30 to 38:00).** Two Henyey-Greenstein phases mixed (one forward, one back) for the sun;
  four short steps toward the light for fine self-shadow; the flat look of fog in shade fixed by raising its ambient
  and albedo by its own density, an artist's cheat to bring back contrast.
- **Cost tricks and what failed (31:00 to 35:00, 54:00).** March a quarter of the pixels, rebuild the rest from the
  last frame with careful depth-weighted clamps; clouds one ray in 16 a frame. They tried one system for every medium
  (fog, clouds, water) and gave it up: each has its own scale and look. Temporal accumulation is "not ideal" for fog,
  but needed. Underwater god rays by epipolar sampling (44:00 to 53:00).

## Against ours

- **Ahead: when and where fog comes, and its signs.** Theirs is placed by artists and by a rain map. Ours is the
  weather's own (`Fog.cs`, `weather-and-storms.md` "Fog"): banks on a seeded lattice drifting with the wind, coming
  after rain or at dawn, deeper where warm air crosses cold sea, with its signs in order (the wind falling light, a
  haze, a grey wall seen from kilometres off) and a crew's ears to steer by in it. That is what a sailing game needs
  and their talk never asks.
- **Level: a fog's edge seen in time.** Their rule that a danger fog's border must read is ours: the grey wall
  (`FogWall`, `sky-and-light.md` "Fog as it looks") stands where `Fog.At` says the fog is, from 4.5 km off, its foot on
  the curved sea, its sides and top softened. Ours is a drawn band, not a volume, but at sea, where the fog is the
  only thing between you and the horizon, it does the same job far cheaper.
- **Level: one air for every shader.** Their froxel sum is the air for everything; ours is one closed-form air
  (`Air.hlsl`, B167) that every shader draws by, with a fog bank's density folded in. No march, no froxels, and no
  banding or ghosting; enough while our fog is one density at a time round the eye.
- **Behind: fog has no height.** `Fog.At` takes a place on the map, not a height, and `SkyFog` sets one density from
  where the camera is, so on a hilltop or up the mast you see 40 m as on the deck. Real sea fog is a shallow layer
  (mostly 50 to 300 m), and climbing out of it is how a sailor finds the land and the sun; Enshrouded's height fog
  and its weather fog with a top are both the shape we lack. Experiment #1459.
- **Behind: fog is one grey every way.** In a fog the scene's colour goes to "a flat grey of the same brightness"
  (`SkyFog.ShowFog`) and every shape greys toward one `unity_FogColor`; only the sun's strength is cut by it. Real
  fog glows toward the sun (droplets scatter forward), and their mixed phase draws that. For us it would be a heading
  clue in fog, where now there is none but sound. Experiment #1460.
- **Behind: fog stands still.** Inside a bank the fog has no shape and no motion, so a boat running and a boat becalmed
  look the same at 40 m. Their wind-scrolled noise makes the fog drift; ours could show the wind and the boat's way
  through it. Experiment #1461.
- **Not for us: the full volumetric machine.** A sparse virtual texture of the world's fog, froxels, quarter-rate
  marching with reconstruction, a light volume swept each frame: built for a dense fog you walk into among buildings
  and caves. Ours is a sea and a sky seen across kilometres at a frame budget already spent on the waves; each of the
  three things above can be had in the closed-form air with a few lookups, without a volume.
- **Not for this theme: underwater god rays by epipolar sampling.** Our underwater look is the water theme's; noted
  for it, not tried.

## Experiments

- #1459: would a sea fog with a top (gone about 100 m up) let a crew who climb the mast or a hill see out over it?
- #1460: would a fog lit by the sun's bearing let a crew find the sun, and their heading, in a fog?
- #1461: would wisps of fog drifting past at the wind's speed let a crew feel the boat move and read the wind in a fog?
