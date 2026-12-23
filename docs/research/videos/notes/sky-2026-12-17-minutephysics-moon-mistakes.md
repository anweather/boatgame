# Sky: "Common Moon Mistakes" (minutephysics)

- **Link:** https://youtu.be/yY7ZUIbWTyc
- **Channel:** minutephysics (5,990,000 followers), Henry Reich's physics explainers, drawn by hand.
- **Numbers:** 1,136,704 views, 49,689 likes (4.4%), 2,200 comments; 5:08; uploaded 2025-10-03.
- **Why this:** the four sky notes so far read the air's colour (Hillaire), photographed skies (Forza Horizon), halos
  (Astrum) and the sunset and dusk (Deep Sky Videos); none has looked at the moon, which our sky draws every hour of
  the day with its own small moon (D15). This is a short, well-liked science explainer, from a channel no note has
  read, on exactly how a drawn moon goes wrong. Searches: "rendering night sky stars moon game", "day night cycle GDC
  talk", "procedural sky moon phases shader", "moon phases explained moonrise moonset", "physically based night sky
  rendering stars moon SIGGRAPH", "how bright is moonlight". The game-making searches gave only one-minute engine
  tutorials (a moon texture on a sphere); CrashCourse's moon phases (4.3M) is a classroom lesson from a channel a note
  has read; timeanddate's "Moon Phases Explained" (795k, 1.0% liked) says less than this one.
- **New tag:** `moon`, added to the sky area by this note: nothing named the moon's drawing (its phase, shape and
  place); `night` is how dark the night is by it.
- **Tags:** moon, night

## What it teaches

- **A crescent's outer edge is always half a circle (0:27 to 1:20).** The moon is a ball half lit by the sun; seen
  from any side, the lit part's two horns sit at opposite ends of the disc. Two arcs drawn freehand make a moon that
  can't be; only an eclipse makes other shapes (the Earth's shadow on the moon, the moon over the sun).
- **No stars inside the crescent (1:24 to 2:00).** The dark part is still a solid ball: it hides the stars behind it.
  What can show there is something nearer (a cloud, a firefly) or earthshine, the rest of the moon faintly lit by
  sunlight off the Earth.
- **The bright side points at the sun, and the phase is the moon's distance from it (2:02 to 2:27).** The fuller the
  moon, the further from the sun in the sky; the thinnest crescent is next to it.
- **The moon is not only a night thing (2:27 to 2:55).** A full moon rises at sunset and sets at sunrise; a crescent
  rides with the sun, up by day and setting just after sunset; a half moon is 90 degrees from the sun, up half by
  day and half by night.
- **The crescent's tilt tells the latitude (2:59 to 3:30).** The moon's path lies near the Earth's equator, so near
  the poles a crescent points sideways, near the equator it lies like a cup, and between, between.
- **All five at once (3:30 to 4:20):** the Lion King's moon is too thin, horizontal (North America's, not
  equatorial Africa's), and out in a starry night when its phase puts the sun only 40 to 50 degrees away, still in
  twilight. The trick to always get it right (4:25): hold a ball up toward the moon on a sunny day and see how it is lit.

## Against ours

- **Ahead: the moon's shape, hiding and pointing.** `Body` in `Sky.shader` draws the moon as a lit ball, its lit side
  from the true sun (`_TrueSun`), so the horns are always opposite and the bright side always faces the sun; the stars
  are cut by the whole disc, lit or not (`1 - bodies` in `Night`); the moon trails the sun by its share of the 8-day
  month (`Sky.NightSky`), so phase and place agree, a crescent near the sun and the full moon opposite; and its path
  comes from the eye's latitude (`SunDirection`), so the crescent lies as a cup at the sand coast (0 degrees) and
  leans over toward the ice wall (60). Each of the video's five mistakes is avoided by the sums, not by hand, and the
  small moon, lit by the same sun, shows its own matching phase. Few games' moons do this.
- **Level, unchecked: the moon by day.** It is drawn at every hour, but by day its light is held to 0.3 of the
  night's (`_MoonLight`), and nothing in `unity/docs/sky-and-light.md` pictures a day moon or the evening crescent in
  the afterglow. On our 8-day month half the playing hours have the moon up in daylight. Experiment #1347.
- **Behind: earthshine.** The dark part gets a flat 0.012 at every phase; the real earthshine is plain on a thin
  crescent and gone by the half. Folded into #1347.
- **Behind (not in the video, but read off it): the moon's light by phase.** Our moonlight grows straight with the
  lit share of the disc (`MoonLit`), so a half moon gives half the full's light; the real half moon gives about a
  tenth. Nights away from the full should be much darker. Added as a comment to the open experiment on dark nights,
  #1137, rather than filed again.
- **Not for us: the true size.** Ours is drawn four times the real moon's size (D15's choice, so it reads at play
  size); the video's rules don't depend on size.
- **A side finding, small:** the moon's monthly swing north and south is made by shifting the latitude handed to
  `SunDirection` (`latitude + 14 sin(...)`), not by a declination, so it always rises due east and is up 12 hours
  whatever its swing; the real one rises north or south of east. No one would see it in play unless steering by
  the moon's rising; left as a note, no experiment.

## Experiments

- #1347: is our moon seen when the real one is, a pale half moon in the afternoon sky and a thin crescent low in the
  west after sunset with earthshine on its dark part, or does its dim day light leave it only a night thing?
  (Tags: moon, night.)
- A comment on #1137 (the darker moonless night): the real moon's light falls to a tenth by the half, not a half.
