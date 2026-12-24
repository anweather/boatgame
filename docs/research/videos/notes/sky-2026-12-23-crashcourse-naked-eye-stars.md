# Sky: "Naked Eye Observations" (Crash Course Astronomy #2, Phil Plait)

- **Link:** https://youtu.be/L-Wtlev6suc
- **Channel:** CrashCourse (17.3M followers). A world note has read its geography series; this is another, written and
  given by Phil Plait, an astronomer.
- **Numbers:** 2,335,050 views, 40,335 likes (1.7%), 1,200 comments; 11:16; uploaded 2015-01-22.
- **Why this one:** every theme but water and boats had six notes, and sky comes first of them in the table. Its six
  read the air's colour, filmed skies, the sunset, halos, the moon and rainbows. None had looked at the stars, though
  the user has since chosen a moonless night as dark as its sky (#1632), where they are most of what there is to see.
  This is an astronomer's short answer to exactly that: what one notices first, looking up from a dark place.
  Searches: why stars twinkle; star colours to the naked eye; the darkest skies; rendering a night sky; how true
  games' skies are; the aurora; the red sky at night; the Vikings' sunstone. The game-making searches gave only short
  engine tutorials again, and what there is on real games' night skies is footage with nothing told.
- **How it was read:** YouTube refused the transcript (it is blocking this address, as on the run before). The words
  are from the full transcript the Nerdfighteria wiki keeps, with its times
  (https://nerdfighteria.info/v/L-Wtlev6suc/).
- **Read beside it, named where used:** "Indigenous use of stellar scintillation to predict weather and seasonal
  change" (Hamacher, Barsa, Passi and Tapim, 2019, https://arxiv.org/abs/1903.01060), written with elders of the
  Torres Strait; and the Yale Bright Star Catalogue (http://tdc-www.harvard.edu/catalogs/bsc5.html), the real sky as
  numbers.
- **New tag:** `stars`, added to the sky area by this note: `night` is how dark the night is and `star-compass` is
  steering by them, and nothing named how the stars themselves look.
- **Tags:** stars, star-compass, sun-and-pole-star, seeing-the-wind, calms

## What it teaches

- **How many (1:04).** A few thousand at any one time; six to ten thousand over the whole sky that an eye can find.
- **They are not alike (1:19 to 2:27).** The first thing one sees after their number. "A handful are very bright, a
  few more are a bit fainter but still pretty bright, and so on", and the faintest are the most by far. The brightest,
  Sirius, gives about 1,000 times the light of the faintest.
- **Colour is for the bright ones (2:45 to 3:09).** Vega looks blue, Betelgeuse red, Arcturus orange, Capella yellow.
  The fainter ones have colours too, but the eye's colour cells need more light than they give, so they look white.
- **They make shapes (3:09 to 4:34).** They "aren't scattered evenly". The shapes are mostly chance, and people see
  figures in them all the same: five small stars are enough for a dolphin.
- **The Milky Way goes first (5:43).** A faint glowing streak, the light of billions of stars, lost under even a
  little light from a town.
- **Twinkling is the wind (6:39 to 6:51).** Moving air bends a star's light, so it shifts and flickers several times a
  second.
- **The ones that don't twinkle are planets (6:39 to 7:25).** They are near enough to be small discs, so the flicker
  evens out. Venus is the brightest thing up there after the sun and the moon; Jupiter and Mars often outshine every
  star.
- **The sky turns (7:25 to 9:34).** Once a day, stars rising in the east and setting in the west, round a pole star of
  middling brightness that is itself a little off the pole.
- **Where you stand decides which stars you have (9:34 to 10:19).** The pole star is overhead at the pole and on the
  sea's line at the equator.

From the study, not the video:

- **People who live by the sea read the wind in the twinkling.** "When they twinkle, it heralds the wind picking up"
  (Alo Tapim). In a flat calm they look at the top stars; when those twinkle more quickly, "It's gonna blow shortly".
  Fishers on the reef choose by it between going home and camping there. Hawaiian navigators, Fijians and the Yup'ik
  do the same. The physics agrees: the quicker the wind up there, the quicker the flicker, and low stars always
  twinkle, so one reads the ones overhead.
- **Blurred stars mean damp air:** "When stars become a muddle, Earth becomes a puddle."

## Against ours

Read in the research worktree: `NightStars`, `StarCompass`, `StarField.hlsl`, `Sky.shader`, `Starlight.hlsl`,
`SeaNear.hlsl`, `ToneCurve`, `Sky.NightSky`, `CalmWater`, `Sights`; D15, D57, D60; the answers to #1126, #1285 and
#1295; the golden view `night-north`. What is marked (worked out) comes from small throwaway programs, not kept: our
scatter for seeds 1 to 3 beside the catalogue's 9,096 stars.

- **Ahead: the sky they stand in.** It turns once a day the way the sun does, tips as the crew goes north or south,
  and its pole star is a little off the pole, all by sums. In a dead calm the sea mirrors every star. Sixteen groups
  to steer by are planned from the seed (#1598).
- **Level: how many.** 6,100 to 6,200 over the whole sky.
- **Behind: ours are all alike.** At home 18 to 34 stars at least half as bright as the brightest stand over the deck
  at once. The real sky has none to two (worked out). The brightest is 60 times the faintest, not 1,000, and the tone
  curve brings the brightest 74 to 83 out the same white. So there is no star to point at and call by a name. #1713.
- **Behind: no knots, and a pattern nobody meant.** Of the real sky's 1,000 brightest 46 stand in a knot of five or
  more within 3 degrees; of ours 2 to 13 (worked out). Ours are laid on a cube, and crowd toward its eight corners 3.3
  times as thickly as at the middle of its faces. The real ones crowd toward the Milky Way, twice as thick there as
  far from it; ours take no notice of it. #1713.
- **Behind, small: colour.** Every star of ours has a tint, however faint, between pale blue and pale orange. #1713.
- **Behind: nothing twinkles.** Our stars only turn. They never flicker, and they say nothing of the wind. By day a
  crew in a calm sees the wind come back as a dark band on the water; on a night with no moon they see nothing. #1714.
- **Behind: nothing wanders.** The user asked for "planets, meteor showers, comets" on fixed dates (D15). None is
  built, and since the stars' yearly drift went out (W21) only the moon tells one night from the next. #1715.
- **Not for us: a pole star of middling brightness.** Ours outshines its neighbours by choice (H03), so that it is
  found.
- **Not for us:** 88 constellations with borders, numbers for brightness, and light pollution, which our world doesn't
  have.

**An idea that did not hold.** I first thought twinkling could warn of a cold front's squall, which strikes with under
a minute's notice half the time on a dark night (#1285). It can't. In that experiment's kept passages low cloud hides
the stars for 83% of the minutes before a cold front, and half of those before a warm one (worked out). #1714 says so,
and asks about calms and storms instead.

## Found on the way, for the curator, not filed

- **The test that the stars lie evenly can't see that they don't.** `WeatherAsFeltTests.StarsLieEvenlyAllRoundTheSky`
  counts round six places, the middles of the cube's six faces, which are alike by the way the scatter is made. #1713
  would end the fault; if it is not taken, the fault is still there.
- **The steering groups' colours would come out white.** They are told apart by amber and red, but the tone curve
  eases a bright star's middle to white and leaves the colour only at its rim (worked out). Said on #1599, where they
  are to be drawn.
- **An aurora is listed and never drawn.** `Sights` gives the ice and moor islands "the aurora over the north" by
  night. Nothing in the sky draws one, as nothing drew the green flash before #1176.

## Left for later sky runs

- **The aurora,** for that sight: what it looks like to the eye and not to a camera. "Northern lights: what they don't
  tell, but you need to know!" (Jan Jelle, https://youtu.be/mLEd_s3arh4, 1.5M, 5 min); "What is an aurora?" (TED-Ed,
  https://youtu.be/czMh3BnHFHQ, 1.0M, 4 min).
- **The sunstone.** D6 promises "a found sunstone opens navigation" and no issue holds it. The blue sky's light is
  polarised, most of all in a band a quarter of the sky away from the sun, and a clear crystal turned in the hand is
  said to show by it where a hidden sun is. "Not Everyone Can See Haidinger's Brush" (The Action Lab,
  https://youtu.be/d3E7aFdHVK4, 2.2M, 3.5% likes, 8 min) for the light itself; "Did Vikings Use Sunstones for
  Navigation?" (Skjalden, https://youtu.be/UPD1RdecW48, 15k, 3.6% likes, 20 min) for the use.
- **"Neil deGrasse Tyson Explains Why Stars Twinkle"** (StarTalk, https://youtu.be/nnBpnv2OH3c, 612k, 3.6% likes, 20
  min), once YouTube answers.

## Experiments

- #1713: would our night sky be taken for a real one if its stars were as unlike each other as real ones? (S for the
  pictures, M into the game; no Unity for the answer.) **The one to do first:** it needs nothing decided, and every
  clear night shows it.
- #1714: would stars that hang still in a dead calm, twinkle before the wind comes back and twinkle hard ahead of a
  blow tell a crew by night what the wind will do? (S for a page, S for the count; no Unity for the answer.)
- #1715: would an evening star show a newcomer west at dusk and east before dawn, and give a crew dates to sail by
  when it meets the thin moon? (S for the sums, S for a page; no Unity.)
- A comment on #1599 (the steering groups drawn): their colours, and the table of near stars it shares with #1713.
