# Sky: "Green Flash and Belt of Venus" (Deep Sky Videos), with "The Geometry of Twilight" (Bob the Science Guy)

- **Link:** https://youtu.be/LWw8z75AXwU
- **Channel:** Deep Sky Videos (251,000 followers), Brady Haran's astronomy channel with the University of Nottingham's
  astronomers; filmed at the Paranal observatory in Chile, over the Pacific.
- **Numbers:** 201,516 views, 3,665 likes (1.8%), 315 comments; 8:59; uploaded 2013-08-21.
- **Second, on the same question:** "The Geometry of Twilight: What Sunset Reveals About Earth",
  https://youtu.be/XVnt_LnejC0, Bob the Science Guy (30,900 followers): 2,674 views, 282 likes (10.5%), 29 comments;
  19:59; 2022-03-11. A retired science teacher's lecture with his own photographs of each twilight.
- **Why these:** the two sky notes so far read a talk on the air's physics (Hillaire, SIGGRAPH) and a studio's
  photographed skies (Forza Horizon 3, GDC). This run asks a different question, from a channel no note has read: what
  a real sunset and dusk *look like* to someone watching from a sea horizon, and what of it the game shows. The first
  video is astronomers waiting for, and catching, a detached green flash over the sea, then the Earth's shadow and the
  Belt of Venus. The second names the three twilights and what each lets you see. Searches: "belt of venus earth shadow
  twilight explained", "blue hour twilight colors why sky blue after sunset ozone", "moon phases earthshine moonlight
  rendering", "night sky rendering milky way game talk", "twilight sky colors explained astronomy civil nautical
  twilight". The moon and night-sky searches gave only classroom demos (CrashCourse's moon phases, 4.3M, nothing on
  how it looks) and photography or relaxation films. Ian Lauer's "Shooting the Milky Way from Every Light Pollution
  Level" (sRuLSFmBIFs, 5.5M, 1.7% liked) is fine but about light pollution, which our world doesn't have. EarthSky's
  101-second "How to See Earth's Shadow and the Belt of Venus" (sxfj7qvM8Io, 10k) says less than the first video.
- **Tags:** low-sun, twilight

## What it teaches

- **The sun's green and red rims (0:54 to 1:30).** The air bends light a little more for green than for red, so the
  low sun has a thin green rim on top and a red one below. When the sun is very low, through the thickest air, the
  green can come away from the disc and hang there a moment as the last of it goes: the green flash. To the eye it is
  "vividly green", "a little emerald star on the horizon" (5:33 to 6:05).
- **The low sun is not a round ball (4:20 to 5:15).** In the last minutes it does "amazing contortions": the air,
  layered by heat over the sea, bends it into shapes, and its top detaches before the flash.
- **It wants clear air and a sea horizon (1:40 to 1:50, 5:40, 6:10).** He wanted it "over the Pacific"; the air was
  "very clear up here". From the UK he had only seen small ripples of green through a telescope; this one, a detached
  flash, was bright enough to see by eye. A camera exposed for the bright sun clips it to yellow (6:04).
- **The Earth's shadow and the Belt of Venus (6:19 to 6:40).** Opposite the sunset a dark grey-blue band rises from
  the horizon: the Earth's own shadow on the air, "night approaching, like a blanket being pulled over us". Above it
  a pink glow, the red sunset's light scattered back by the air still lit: the Belt of Venus. The stars come out as
  the blanket is pulled over.
- **At the pole it all slows (7:40 to 8:50).** Where the sun meets the horizon at a shallow slant the flash lasts
  minutes, not a second. How long a sunset lasts is the sun's slant against the horizon.
- **The three twilights, by what you can see (second video, 3:15 to 8:00).** Civil (sun 0 to 6 degrees down): no
  shadows, enough light to read and to catch a ball, only Venus and Jupiter out. Nautical (6 to 12): the navigation
  stars are out while the line between sea and sky still shows, "the time you do your evening star sights"; shadow
  under trees becomes hiding. Astronomical (12 to 18): all but the faintest stars, no sea horizon left, trees turn to
  silhouettes.
- **How long they last (second video, 14:30 to 16:30).** The sun sinks 15 degrees an hour; on the equator at the
  equinox the disc goes in just over 2 minutes, and further from the equator it slants in, so each twilight takes
  longer (about 30 minutes each at 45 degrees north).

## Against ours

- **Level, unchecked: the Earth's shadow and the Belt of Venus.** Our sky (`AirSkyAt` in `SkyCommon.hlsl`, Hillaire's
  air with ozone) lights each step of the march with `AirTransmittance`, which is 0 where the sun's ray meets the
  ground, so the Earth's shadow on the air should rise in the east after sunset, with the reddened light above it. But
  the multiple scattering (`AirMulti`) is not shadowed, the view brightens up to 8 times as the horizon dims (`adapt`
  in `Sky.cs`), the air is held under white (`UnderWhite`), and since X47 the sky is read from its small table. No
  picture or check in `unity/docs/sky-and-light.md` looks away from the sunset; the dusk views and the rays (B62 to
  B414) all face the sun. Experiment #1177.
- **Ahead, for us: the low sun's shape and colour.** `SinkingSun` squashes the disc at the line, reddens and dims its
  lower part and cuts it by the sea's dipped horizon (`SeaCutsTheSun`, `HorizonDip`), tuned to the user's eye (B235,
  B238). The video's "contortions" by the layered air are more than this, but the squash and the red underside are the
  same thing simply drawn.
- **Behind: no green flash, though an island lists one.** `Sights.cs` has a sight "the green flash as the sun goes",
  shown at dusk from a headland or summit on palm, thorn and glass islands (from the gameplay-loop study). The sky
  draws no green rim and no flash: the sinking sun goes from pale gold to orange-red at its edge and is cut by the
  sea. A sight the journal can name but no one can see. Experiment #1176.
- **Behind, for play: dusk is over in under a minute.** The clock is even (`PaceSettings.HourAt`, a 20-minute day,
  `GameDay.Minutes`) and at home's 15 degrees the sun sinks about 14.5 degrees a game hour, so sunset to 6 degrees down
  takes about 21 seconds of play, to 12 degrees about 41, to 18 about a minute. The night's light takes over at 10
  degrees down (D15). So the nautical twilight, when the steering stars (H03, `NightStars`) and the sea's line both
  show, is about 20 seconds, and a green flash at our pace would last a tenth of a second. The videos show dusk as a
  time of its own, with its own work (star sights, going home). Experiment #1178, a play.
- **Level: the sun's slant decides the dusk's length.** `SunDirection(hour, latitude)` already gives a longer dusk by
  the ice wall (60 degrees) than on the sand coast (0), as the second video says.
- **Not for us: the year's change in twilight (second video, 16:50 to 18:20).** W21 took the seasons out of the sky
  (`SeasonTilt` is 0); white nights come back only with seasons.
- **Not for us now: the bent, layered sun of a mirage.** Real, but it depends on the warm and cool layers over the
  sea, and the flash alone is a cheaper first step.

## Experiments

- #1176: would a green rim on the last of the sinking sun, and a short green flash as it goes, drawn only in clear dry
  air (fixed by the weather, never a roll), give the island's listed green-flash sight something to see, held long
  enough to see at our pace? (S to M)
- #1177: does our sky show the Earth's shadow rising as a dark blue band opposite the sunset with the pink Belt of
  Venus above it, as in photographs, or do the unshadowed multiple scattering, the view's brightening and the sky table
  wash it out? (S)
- #1178: would a slower dusk and dawn (the same 20-minute day, its hours spent unevenly) make twilight a moment a crew
  notices and uses, the horizon and the steering stars both out for a few minutes, where now it passes in about 20
  seconds? (S, a play)
