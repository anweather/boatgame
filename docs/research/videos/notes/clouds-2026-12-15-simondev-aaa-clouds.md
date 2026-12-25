# Clouds: "How Big Budget AAA Games Render Clouds" (SimonDev)

- **Link:** https://youtu.be/Qj_tK_mdRcA
- **Channel:** SimonDev (237k followers), a former games graphics programmer; no note had read him yet.
- **Numbers:** 347,810 views, 18,585 likes (5.3%), 390 comments; 10:44; 2022-11-29.
- **Why this one:** the curator named the theme and the sky run left two gaps for it: dark cloud edges and the
  light bounced off the sea onto cloud bases. Three searches ("volumetric clouds real time rendering talk", "Horizon
  Zero Dawn clouds Nubis", "raymarched clouds shader"; "cloud lighting powder effect dark edges" found nothing
  useful). This one walks through Horizon's (Nubis) and Frostbite's cloud lighting step by step, the powder effect
  included, with a working result on screen, and has the best like ratio of the well-viewed ones. Sebastian
  Lague's "Coding Adventure: Clouds" (4QOcCGI6xOU, 1.38M, 4.6% likes) covers much the same ground at greater
  length; the NZGDC talk "Creating vast skyscapes using volumetric clouds" (FYs8mihcuYY, 2.4k, 50 min) is a
  conference talk but little watched. Both left for later runs.
- **Tags:** cloud-drawing, cloud-light, island-clouds

## What it teaches

- **Beer's law as fog and as a cloud (0:34 to 2:30).** `exp(-absorption * distance)` is the classic fog; inside a
  shape of uneven density you march the ray in segments, add up density times length, and apply it to the sum.
- **Light reaching each step (2:40 to 3:40).** From each step, a second short march toward the sun gives how much
  light gets there; without it the cloud is flat.
- **Forward scattering (3:40 to 4:40).** Droplets throw light mostly forward; a Henyey-Greenstein phase function
  gives the silver lining with the sun behind the cloud. Without it the cloud reads as smoke.
- **Dark edges, bright creases: the powdered-sugar effect (4:43 to 5:40).** Guerrilla's insight: a point just inside
  the sunlit surface has had little light scattered toward it yet; a point deeper, or in a crease, has gathered
  more. So rims look darker and creases lighter, like powdered sugar. Their fix: multiply Beer's law by a powder
  term, `exp(-d) * (1 - exp(-2d))` ("Beer's-Powder").
- **Frostbite's two lobes and Wrenninge's octaves (5:40 to 6:20).** A blend of a forward and a backward
  Henyey-Greenstein lobe for back-scatter; and the Oz paper's trick of summing a few scattering terms at lowered
  extinction so more light gets through (the multiple-scattering stand-in).
- **Shape from tiling noise (6:30 to 8:40).** Worley (cellular) noise inverted for billows, made to tile by
  wrapping cell offsets; Perlin fBm likewise; Frostbite's Worley fBm remaps Perlin for the cauliflower look, stored
  in a 3D texture and used to carve the shape.
- **Speed (9:00 to 10:20).** Big steps through empty air and a step back to fine steps on touching cloud; tracing
  at half resolution; Frostbite's temporal reprojection across frames.

## Against ours

- **Level: the march, the light toward the sun, the phase.** `Clouds` in `Scripts/Sky/Shaders/SkyCommon.hlsl` marches
  the cloud layer with steps that grow with distance, takes up to 6 samples toward the sun at each step
  (`TowardSun`), and uses two Henyey-Greenstein lobes (`lerp(Phase(mu, -0.15), Phase(mu, 0.7), 0.45)`): forward and
  backward, as in Frostbite.
- **Level: multiple scattering.** `max(exp(-od), 0.65 * exp(-0.22 * od))` is Nubis 2017's stand-in almost to the
  figure, plus a `seep` term for light scattered right through a thin sheet.
- **Level: the noise.** `CloudNoise.cs` builds tiling Perlin-Worley shape billows and finer detail cells from the
  world's seed, as the video describes.
- **Ahead: the speed.** The video stops where ours goes on: `CloudFeature.cs` traces at half resolution, one pixel in
  four each frame, into a history reprojected by the camera's turning and its moving (Horizon's and Red Dead's
  ways), and the march skips empty air in long strides and steps back on touching cloud (`EmptyStride`). The video's
  half-resolution composite has no history.
- **Ahead: what the clouds are.** Ours are a world's weather, not one shape: footprints, a type from fair-weather
  heaps to storm decks and rain sheets, clouds heaping over islands before the sea breeze (`LandTops`), lightning
  inside them, a far band that melts into the haze.
- **Behind: dark edges (the powdered-sugar effect).** Nothing in our march darkens a rim. The sun's share is
  largest exactly where the least cloud lies toward the sun (1 at a sunlit edge), and the sky's light is too
  (`0.45 + 0.55 * exp(-0.04 * od)`). Our `seep` term has the powder's shape, `1 - exp(-0.5 od)`, but is added, not
  multiplied, so it brightens the inside without darkening the rim. On screen: heaped clouds seen with the sun
  behind you read as evenly lit cotton rather than lobes with dark rims and bright creases. Named in
  `docs/design/reports/Realistic sky and weather.md` row 4 ("in-scatter probability falling at edges"), never built.
  Experiment #1108.
- **Behind, partly: the light from below.** The video leaves it out; ours has a stand-in. `Sky.cs`'s `Air` gives the
  base `ambientTopLight * 0.4` plus the sun through the air times its height times 0.06, a sea's albedo. That is
  one figure for the whole sky, in the sun's colour, not the sea's blue-grey; the same over sea, reef and land; and
  blind to the sea under a big cloud lying in that cloud's own shadow. Hillaire's single-scattered ground bounce
  (row 4's "dark sea ground bounce") would shade it from what is truly below. For us it is also a possible sign: a
  turquoise-tinted base over an atoll's lagoon is something Pacific navigators read to find land beyond the
  horizon. Experiment #1109.
- **Not for us: SDF shapes and sphere tracing.** Our clouds are a weather field, not modelled objects; there are no
  SDFs to trace, and the empty-air strides already do the job.

## Experiments

- #1108: would darkening a cloud's rims a little when looking away from the sun (Beer's-Powder) make heaped clouds
  read solid, keeping the silver linings toward the sun? (S)
- #1109: should a cloud base's light from below follow what is under it: dark blue-grey over open sea, darker in
  its own shadow, turquoise over a lagoon (a sign of an atoll)? (M; S for the sea and shadow alone)
