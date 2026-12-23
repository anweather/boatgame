# Sky: "What is a rainbow?" (Physics Explained)

- **Link:** https://youtu.be/M90XEREe66s
- **Channel:** Physics Explained (424,000 followers), worked physics lectures with drawn diagrams.
- **Numbers:** 97,273 views, 3,331 likes (3.4%), 232 comments; 19:14; uploaded 2021-01-05.
- **Why this:** sky ties with eleven other themes at five notes and comes first in the table. The five sky notes read
  the air's colour, photographed skies, ice halos, the sunset and the moon; none has read the rainbow, which our game
  draws only in the waterfall's mist and never on the showers at sea. Searches: "rendering stars night sky game"
  (only one-minute engine tutorials), "rainbow physics explained", "milky way stars shader procedural sky", "GDC sky
  rendering talk" (talks already read). Veritasium's rainbow video (24GfgNtnjXc, 10M, 2.5% liked) is the best
  received, but its channel was read today (the rogue waves); this one works the angles out step by step, with the
  bright inside, the second bow and the dark band between, from a channel no note has read, and is well liked for
  its views.
- **New tag:** `rainbows`, added to the sky area by this note: nothing named the bow (the falls' bow sat only in
  `waterfalls`).
- **Tags:** rainbows, waterfalls, rain

## What it teaches

- **Three conditions (2:03 to 2:24).** The sun behind you, raindrops in front (miles away or a few metres), and
  sunlight reaching those drops unblocked by cloud. A bow is a statement about where the sun, the rain and the gaps
  in the cloud are.
- **Why the colours split (1:49 to 5:44).** Light slows in water by an amount that depends on its colour (red 1.33,
  blue 1.34), so each colour takes a slightly different path through a drop: in, reflected once off the back, out.
- **The rainbow angle (5:54 to 12:10).** Sum the turns a ray takes through a round drop against where it strikes:
  the turn has a minimum, about 138 degrees at a strike of 59. Near that minimum many rays leave at nearly the same
  angle, so light piles up there: a bright ring, 42 degrees from the point straight away from the sun (the shadow of
  your head).
- **Red outside, blue inside (12:30 to 13:20).** Blue's ring is at 40 degrees; at its own ring each colour wins, and
  red alone reaches 42, so red is the bow's outer edge.
- **Bright inside, dark outside (14:00 to 14:40).** Every drop sends light back at all angles under its ring but none
  beyond it; inside the bow the mixed colours make white, so the sky inside the bow is brighter than outside it.
- **The second bow (15:07 to 18:30).** Light reflected twice inside the drop leaves with its own minimum turn, giving
  a ring at 51 (red) to 54 (blue) degrees, colours reversed, and fainter, because light leaks out at each extra bounce.
- **Alexander's band (18:30 to 18:55).** The first bow sends nothing outside 42 and the second nothing inside 51, so
  the sky between them is the darkest part.

## Against ours

- **Level: the falls' bow.** `FallsMist.shader` colours the mist between 40 and 42.5 degrees from the point straight
  away from the sun, red outside, strongest with a low bright sun behind the eye: the video's angles and order.
- **Behind: the bow's surroundings.** Nothing else in the falls' mist changes with the angle: no brighter mist
  inside the bow, no second bow, no dark band, the three things that make a photographed bow look real rather than a
  ring painted on (#1529).
- **Behind: no bow at sea.** A shower's rain (`RainWithin`, `SkyCommon.hlsl`) is lit only by the grey under the cloud;
  the sun never reaches it, so sunlit rain never shines and no bow ever stands on the about 22 showers in sight from
  home. A bow is one of a sailor's oldest weather signs ("a bow to windward, rain is coming"), fixed by the world, and
  it would show only when the video's three conditions hold (#1528).
- **Not for us: the drop's maths in the game.** The game needs only the two angles and the order of colours; tracing
  rays through drops would cost much and show nothing more.

## Experiments

- #1528: would a rainbow on a sunlit shower at sea, opposite the sun, tell a crew where the showers are and which way
  they go, where now every rain curtain is the same dull grey whatever the sun does?
- #1529: would the falls' rainbow read as a true one with the sky inside it brighter, a faint reversed second bow
  above it and a darker band between, where now it is a lone coloured ring on the mist?
