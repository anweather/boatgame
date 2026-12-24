# A night sky one remembers: `-many-stars` (#1713, #1715, #1599)

Off by default, on the list `-all-new` turns on. Drawn on the sky bench and the sea bench, never yet in Unity.

## What one sees, in the order one notices it

1. **After sunset, one light in the west,** before any star: the evening star. It is brighter than any star and does not flicker.
2. **Then the stars come out one by one,** the brilliant first, the Milky Way last (`first-stars-out.jpg`).
3. **At midnight a few brilliant stars,** each with its own colour and a soft glow, and between them ever more and ever fainter ones, down to
   single points. No two quarters look alike (`midnight-east.jpg`, `midnight-north.jpg`).
4. **Shapes:** four to six knots, and the sixteen steering groups, drawn for the first time.
5. **Low down** they are dimmer, redder and flicker softly. Overhead they hardly do.
6. **Under a half moon** only the brighter ones are left (`half-moon.jpg`). In a dead calm the sea holds them all, colours too (`glass-sea.jpg`).

`from-a-hill.jpg` and `thin-haze.jpg` are the other two places judged. In each picture today is on the left.

## The strangers

Fresh agents, not people, judging unnamed pictures by eye. The real sky was the Yale Bright Star Catalogue to magnitude 6.25, mirrored and turned so its Milky Way
lies on ours, drawn by the same brush. The catalogue is not in the repository.

| Asked | Answer |
|---|---|
| Real, today's and ours: which is the real one? (6 strangers, 18 sets) | the real one 18 times; ours came second 15 times, today's 3 |
| Real or ours, after the groups were loosened (4 strangers) | the real one in 13 of 16 pairs with our groups, 6 of 8 without them |
| One quarter seen, then four an hour later: which is it? (6 strangers) | ours 6 of 6, 97 to 99% sure, "at once"; today's 6 of 6, 45 to 85% sure, by measuring spaces |

- **So #1713's first test is not passed:** ours is not picked as often as the real one. It is no longer far off: without the groups most
  answers were 52 to 57% sure, which is next to a guess. What gave ours away was the steering groups: rows of three in one colour, small rings.
- **That is a choice, not a fault to mend blindly:** what gives them away is what makes them remembered and steered by. They were
  loosened round their own places (`ManyStars.Loosened`). The rows were loosened once more after the last strangers and not asked about again.
- **The memory test is weaker than it looks:** the strangers still had the first picture before them.
- Two rounds of 24 pairs were thrown away: the bench had drawn the real sky with an older, dimmer brush. `bench.mjs` now builds its
  inputs again when the sky's plain code changes.

## Can one still steer?

- The pole star, its pointers and the groups' middles are where they were, so what #1598 proved holds. Nothing brighter than
  magnitude 3.6 stands within 4 degrees of a group, and the pole star outshines all within 19 degrees by a quarter.
- #1126's program (`e1126 <folder> many`), which looks only at the 20 brightest: at home the north is held all night in every seed, as today; the widest stretch of
  horizon with none is 145, 60 and 72 degrees in seeds 1 to 3, against 94, 63 and 82 today. Its own pass (45) comes from the groups, as before.

## Steady, and what it costs

- A film with the view turning and tipping as in a swell (90 frames, pixels as at 1080 lines), 63 stars followed: the light of a faint star varies by 0.8%,
  0.9% today. By the shader's own sums over ten seconds: 0.6% at 1440, 1080 and 800 lines.
- **Off:** not compiled in. The skybox and the sea are the shaders they were.
- **On, sums a pixel** (SPIR-V counted by hand from its blocks, the star part alone): about 185 today, about 105 now, and between one and two reads of the table more. Over half the cells
  are empty and stop after one read.
- **By Mesa's compiler for an AMD card**, the whole skybox: 4,624 to 4,514 instructions, but 18,542 to 20,406 cycles (it weighs the loop
  as if it always ran), registers the same; the sea 19,645 to 19,095 and 187,902 to 189,564. So the sums are fewer and the compiler's guess is a tenth more: **only a build can say which.**
- The table is under 1.2 MB, made once a world. A build has three more variants to compile of the skybox's lines and one of the sea's.

## The evening star

- One, not two: a second bright wanderer would spoil "the brightest one is west at dusk".
- Its place is the clock's and the seed's alone (`EveningStar`): never over 46 degrees from the sun, once round in 30 days, about 13 days of evenings, a few lost,
  13 of mornings. In 200 seeds it stands 12 to 38 degrees up between bearings 250 and 275 at 18:48 on each of the first four days.
- The village calls it **the Lamplighter**. One line, for Famer, the old net-mender, not in the game: nothing yet tells a line that the star is up, and
  without the switch he would point at nothing. *"The Lamplighter is out, look. First up, and it follows the sun home. So did I, once."*

## What the builder with Unity should look at first

1. **The frame's time at midnight,** `-many-stars` on and off, looking up: the cycles above.
2. **The glow on top:** Unity's own (`GlowLook`) was not drawn here. The stars are held under its threshold, so it should add nothing.
3. **The evening star at sunset**, against a real evening sky, and the first minute after it: is it a star, or a lamp?
4. **The glass sea** (Shift F9 at night): the bench has no calm, so the ripple was set by hand.
5. **The flicker's pace in play:** `ManyStars.HighFlicker` takes the wind where the eye is; #1714 would give it the wind to come.

Not done: a town's lamps do not put stars out, since no sum of their light on the sky exists to use.
