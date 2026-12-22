# Light: "Lighting a NIGHT-TIME exterior in Unreal" (William Faucher)

- **Link:** https://youtu.be/1LfiYtKDsac
- **Channel:** William Faucher (273,000 followers), a cinematographer and Unreal lighting artist who teaches lighting
  from film practice.
- **Numbers:** 594,398 views, 16,037 likes (2.7%), 616 comments; 29:22; 2022-02-22.
- **Why this one:** the light theme's two notes are tonemapping and sky light (Ghost of Tsushima) and ambient
  occlusion (Zenteon); neither asks how a night should be lit so it reads. This is the best-received video on that
  question by far, from a channel no note has read, and he says up front that it is about lighting, not the engine
  (0:05 to 0:30). Searches: "night lighting video games moonlight readable", "eye adaptation exposure game rendering
  talk" (only how-tos and a URP asset), "how dark should night be in games" (only GTA 6 brightness fixes), "purkinje
  effect night rendering games" (asset-store trailers), "night time lighting game environment GDC", "AgX filmic tone
  mapping explained" (photo-editing tutorials), "day night cycle lighting GDC talk exposure". Also seen and left:
  Unite 2022's "Lighting tutorial: 4 techniques to light environments in Unity" (DlxuvvYZO4Q, 158k, 2.6%; baked
  lighting, not our case), Unreal's "Volumetric Fog and Lighting" (Xd7-rTzfmCo, GDC 2018, 384k; the engine's
  feature, not night), Tobias Ritschel's "Temporal Glare" (5ewKMOodT1Y, 10k; the eye's glare round lights).
- **Tags:** night, moonlight, fire-light

## What it teaches

- **Films don't light night with moonlight (1:10 to 2:05).** Sunlight is about 100,000 lux, moonlight 0.25 to 1, so
  no camera gets a clean picture by it. Film nights are big artificial lights, often from two directions at once, or
  "day for night": shot in sun and graded dark and blue (3:55 to 4:35). "It's all a huge hack."
- **Moonlight is not blue (2:05 to 3:00).** It is a little warmer than sunlight, about 4000 K. Night looks blue
  because of the Purkinje effect: in dim light the eye's rods take over and its peak shifts toward blue. Films keep
  the blue because audiences read it as night. His own full-moon photograph, exposed right, looks like an overcast day
  (3:10 to 3:40).
- **Silhouette first (9:00 to 9:40, 20:10).** The moon, his key light, is turned until it rims the subject's edges:
  "silhouette is probably the most important thing" at night. Shape, not detail, is what shows.
- **Light in the air gives the depth (10:00 to 16:40).** Height fog with volumetric scattering "went from looking like
  total crap to this in one click", and the shafts through gaps in the trees are what make it: he places a big shadow
  caster over the scene to shape them, a "window" for the light. The phase setting chooses whether the shafts show
  from the side (near 0) or only looking toward the light (near 0.9). In his summary the fog "took us 80% of the way
  there" (27:32).
- **Lift the shadows with the sky (17:00 to 18:00).** A sky light at half strength so the shade is not black; then a
  slight blue on the moon, "be very careful not to overdo it" (18:00 to 18:25).
- **Warm practical lights against the blue (18:25 to 19:45).** Candles in lanterns, low and orange: "that nice teal and
  orange look when combined with the blue fog".
- **Fill and rim lights to keep shapes (19:45 to 27:00).** Small lights placed only to lift a dark side or rim an
  edge, kept off everything else (lighting channels), and one aimed up to fake the moonlight bounced off the ground.
  He says plainly it is not for a game's frame budget.

## Against ours

- **Level: a night shown far brighter than the real one.** The video's case for "day for night" is ours: the full
  moon's light is 0.02 of the sun's (`Sky.cs`, `moonBright`; the real one is about 1/400,000) and the view adjusts up
  to 8 times (`adapt`), so a moonlit night is lit like a dim day, which is what films do. How dark a moonless night
  should be is already asked by #1137.
- **Level: the moonlit sky is the day's air lit by the moon.** By moonlight `Sky.NightSky` hands the moon's way and
  light to the air (`_SunDirection`, `_SunColor`), so the sky round the moon brightens by the same scattering as round
  the sun, the sea mirrors the moon as sharp as the sky shows it (`unity/docs/sea-and-waves.md`), and the night's glow (`NightGlow`) keeps the shade from black: the
  video's sky light.
- **Behind: no light in the air by moonlight.** The video's 80%. Our rays (the clouds' shadows in the air, B62, B68)
  and the sun breaking through a deck are switched off whenever the moon is the light: `RaysShown` and
  `SunBreaksThrough` in `SkyCommon.hlsl` return 0 when `_SunDisc` is 0, and the rays allow only a body 6 degrees below
  to 15 up (`unity/docs/sky-and-light.md`, "none by moonlight"). On screen a moonlit sky full of heaped cloud has no
  bands and no shafts to the sea, the depth the same sky has at dusk. Experiment #1186.
- **Behind: the night's blue is painted on the moonlight, not seen by the eye.** `MoonTint` (0.62, 0.74, 1) tints the
  moon's light by hand, the same at every brightness, so a red sail keeps its colour at midnight, only darker and
  bluer, and the firelight beside it is untouched. The eye's night vision (blue and colourless in dim light, full
  colour in a lantern's pool) would give the warm pool in a blue night the video builds with lights, by the light's
  own level. The Ghost of Tsushima note called this Level and left it for a run on night; the end of the frame now has
  its own pass (`ToneCurve.shader`, default since #1113), so it costs one step. Experiment #1187.
- **Level: warm fire against a blue night.** Fires and lanterns are warm, and the night round a fire is darkened by the
  fire's glare (X42, the fire's dimming, `FireDim`), so teal and orange already arise; #1187 would sharpen it.
- **Ahead, for us: no hand-placed fill or rim lights.** His fill lights and shadow blockers are placed per shot and
  would break in a game where the moon moves and the crew sails anywhere; ours lights everything from the sky and the
  moon alone, and his rims come for free whenever the moon is behind a boat or an island.
- **Not for us: the volumetric fog itself.** His shafts come from a froxel fog lit by every light; ours are
  worked out per pixel from the clouds' shadows over the open sea (see the Ghost note's "haze without a grid"), so
  #1186 turns on what we have rather than adding his.

## Experiments

- #1186: moonbeams, the rays and the shafts through a deck with the moon as their light (S).
- #1187: the eye's night vision at the end of the frame, against the hand-tinted moonlight (S).
