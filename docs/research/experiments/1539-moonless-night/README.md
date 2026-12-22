# #1539: how bright should a moonless night be?

**The question (the user's to judge):** at a moonless midnight, the sky's ambient light (`SkyAmbient`, from the sky
probe) is about 0.056 linear, while the drawn sky is about 0.005 (measured for #1537). Should the ground, the deck and
the sea take the sky's light as it is now, at half, or matched to the sky they stand under?

**The sheet:** `sheet.jpg`, five places at midnight (hour 0), each three ways:
- the ambient as it is;
- at half;
- matched to the drawn sky (0.09 of it).

**The places:** the raft's deck looking forward, the sail, the beach under the palm, a storm sea (a storm 12 km north,
as `hz-0000-storm` has it), and the sea from 250 m up looking away from the sun. Mac, 2026-12-22, the views in `views.txt`.

**No game change.** The three ways were taken from a build with a throwaway change, never committed: SkyAmbient's
probe times a number read from `-ambient-scale`.

| place | as it is | at half | matched to the sky |
|---|---|---|---|
| deck | 32.8 | 28.5 | 23.1 |
| sail | 33.5 | 29.6 | 24.8 |
| beach | 19.5 | 12.4 | 4.0 |
| storm sea | 34.0 | 27.8 | 19.8 |
| from 250 m up | 30.1 | 27.9 | 25.8 |

The numbers are the picture's mean brightness, out of 255.

**What the sheet shows:**
- **As it is:**
  - The storm sea's foam glows white against a dark sky. That is #1537's fault, and #1537's fix eased it only part way.
  - The beach's sand and plants read plainly, as at dusk.
  - The sail is lit warm, though the sky is dark.
- **At half:**
  - The foam is grey and the sand is dim but readable.
  - The deck and the sail still read, by the stars and the sky's glow.
- **Matched to the sky:**
  - The beach under the palm is nearly black.
  - The storm sea is a dark plane with only a faint line of foam.
  - The deck and the sail keep their outline against the stars, so you can still find your way aboard.
  - From 250 m up, the sea is black under a starlit sky.
- **The moon:** the log, read when the game started, had the full moon just under the horizon (its height -0.03, 99% lit).
  It is not in any picture, but its glow may still lift the sky near the horizon.

**When it is settled:** the known lines #1537 added to `tools/check/guards/horizon-known.txt` (`hz-0000-storm`,
`hz-0530-grey`, `hz-1600-storm` and the six midnight views from a height) come out, and the horizon set is taken again.
