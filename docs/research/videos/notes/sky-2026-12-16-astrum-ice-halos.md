# Sky: "If There's a Ring Around the Sun, Find Shelter" (Astrum)

- **Link:** https://youtu.be/y4Nbyopwvww
- **Channel:** Astrum (2,930,000 followers), Alex McColgan's astronomy and space channel.
- **Numbers:** 414,176 views, 14,636 likes (3.5%), 821 comments; 11:43; uploaded 2022-12-05.
- **Why this one:** the three sky notes so far read the air's physics (Hillaire), a studio's photographed skies
  (Forza Horizon 3) and the green flash and twilight (Deep Sky Videos). This run takes the curator's fourth question,
  the sky's optics as a sailor's weather sign, from a channel no note has read. Halos matter to us because the weather
  line already says "a milky veil, a halo round the sun: a front coming" (`WeatherHere.Summary`), and the glossary
  gives cirrostratus a halo: is what the sky draws worth the words? Searches: "22 degree halo sun dogs explained",
  "halo around the moon weather sign rain", "ice crystal halos atmospheric optics", "sun dogs halo rendering shader".
  Swegle Studios' "Rare Atmospheric Optical Phenomena Ranked" (fa24LVNbjoY, 681k, 3.1% liked) is broader but ranks
  rarities we would never draw; the halo explainers from weather stations were under two minutes and said less; the
  rendering search found nothing on halos. A sponsor's spot runs from 10:27 to the end.
- **Tags:** halos

## What it teaches

- **The 22-degree halo (2:00 to 2:40).** A ring round the sun whose radius is 22 degrees as seen from the eye (an
  outstretched hand's span); a fainter, rarer one at 46. The same ring forms round the moon, the "moon ring" (2:40 to
  2:55).
- **The hole in the sky (3:00 to 3:25).** The sky inside the ring is often darker than outside it: the crystals turn
  no light through less than 22 degrees, so nothing comes from just inside. That darker disc is much of what makes a
  thin ring stand out against a milky sky.
- **Why ice and why 22 (3:45 to 5:30).** The ring is made by the hexagonal ice crystals of cirrus and cirrostratus,
  5 to 10 km up, so it shows in any climate, even a hot one. The crystals are tiny and all share the same angles
  between faces, so millions of them turn light by the same angle: a ring, not a glow.
- **Colour (5:30 to 5:45).** The ice bends red and blue a little differently, so a halo can be coloured; from
  photographs, red sits on the inside edge and it fades to white outward.
- **Sun dogs (5:45 to 6:40).** Flat plate crystals settle level as they fall, and make two bright coloured spots
  either side of the sun at its own height (parhelia). Wobbling plates stretch them taller.
- **The circumzenithal arc (6:40 to 7:45).** The same level plates make an upside-down rainbow near the top of the
  sky, with cleaner colours than a rainbow, only while the sun is under 32 degrees up (and over about 5). Round a
  bright low moon it can show at night.
- **The warning (9:00 to 9:50).** Look for cirrus first, then near the sun or moon (a rainbow sits opposite the sun, a
  halo by it). Halos come in fair weather but often at the front of an approaching storm system: "if you see one,
  it's better not to linger outside".

## Against ours

- **Level, unchecked: the ring itself.** `Veils` in `SkyCommon.hlsl` already adds a ring 22.5 degrees from the light
  under the high veil (`w.r`), dropped under the grey veil (`1 - w.g`, as a real altostratus shows none): a Gaussian
  1.1 degrees wide and a soft tail outward, warm white at 0.2 of the veil's sunlight. At night the light passed in as
  `_SunDirection` is the moon's (`Sky.cs` returns `MoonDirection` when moonlit), so the same ring should form round the
  moon. It comes where the warning signs' order puts the high veil (cirrus, high veil, grey veil, towers;
  `unity/docs/weather-and-storms.md`), so the sign is in the right place in the weather. But no picture or check in
  `unity/docs/sky-and-light.md` ever looks at it.
- **Behind: the ring has no colour and no dark inside.** It is one warm white, the same inside and out; real halos
  have a red inner edge and a darker sky within, which is what makes them catch the eye. A warning a crew must learn
  to read (D2) is only as good as it is seen. Experiment #1289.
- **Behind: no sun dogs, no arc, the same ring at every height of the sun.** The low sun of dawn and dusk, when a crew
  most often looks at it, gets nothing more than the noon sun. Sun dogs would be a bright sign of a front just where
  the green flash (#1176) is a sign of clear air. Experiment #1290.
- **Ahead, for us: the halo is tied to the weather, not decoration.** Many games' halos and lens flares are a camera
  effect; ours is drawn only by the veil that comes ahead of a front and goes when the grey veil thickens, which is
  the video's own advice turned into the world's rule.
- **Not for us: the 119 kinds of halo, the 46-degree halo, and halos on Mars.** Rare, faint or off our world; the
  22-degree ring and the sun dogs are the common ones a sailor would know.

## Experiments

- #1289: does the ring our high veil draws round the sun and moon read as a halo, the front's warning the weather line
  names, and would a red inner edge and a darker sky inside it make it one? (S, pictures)
- #1290: would sun dogs either side of a low sun (and, rarer, the upside-down rainbow over it) give a crew a bright
  sign of a front at dawn and dusk, where now a low sun shows only a faint white ring? (S to M)
