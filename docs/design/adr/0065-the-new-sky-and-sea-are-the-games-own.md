# D65. The new sky and sea are the game's own, with light clouds on weaker machines (2026-12-23)

**Status:** Accepted (the user, 2026-12-23, asked "Should the new sky and sea be on for everyone from the next version, with
the lighter clouds on weaker machines?": "Yea do that"). What it left off, D66 turned on the same evening: the combed high clouds drawn anew, the beach, the slow sun and every other new part.

- **Decision:**
  - **Sixteen looks of the sky and the sea are drawn with no switch,** each at the strength it was judged at on its sheet
    (`AllLooks`):
    - the clouds: fluffier heaps, golden and rimmed in a low sun, a sea of cloud seen from above, high wisps combed by the wind;
    - the sky: the blue kept in a sunset, the afterglow, a moonlit night in ink-blue and silver, fog with light and drifts in it;
    - the land: shade as dark as real shade, the evening's light, light coming through a leaf;
    - the sea: blue and seen into, foam torn from the waves, its own light at night, and the water under its surface clear and lit.
  - **A weaker machine draws the clouds light:** one pixel in sixteen a frame, not one in four. At the menu's middle detail the
    graphics card decides (`CloudsChoice`: light on Apple's, on one with no memory of its own or with under 6 GB). Memory alone
    lets some slow cards through, so a card that takes over 16 ms of its own a picture for 20 seconds with the full clouds goes
    over to the light ones by itself, once, and keeps them (`CloudsWatched`). The menu is over both: low detail is always light,
    high always full.
  - **Changed 2026-12-25 (the curator's ruling, easy to turn back; the user's RTX 4080 SUPER had gone over to the light clouds for good
    while flying at 3840x2160):** a card that stays over 16 ms gives up the picture first, down the same ladder, and the clouds only after
    the smallest; both for that session alone, tried anew at the next start. What is set in the menu stands.
  - **Under the light clouds a second net** (2026-12-24, #1647): a card that still takes over 22 ms of its own a picture for 15 seconds
    first gives up the four samples a pixel for URP's edge filter (a weak card, every Apple one, begins there: in a built game on the
    M2 Pro the samples cost 7 ms at sunset), then draws a smaller picture, 85, 75, then 67 in the hundred of each side, spread by URP (`PictureStepped`). The menu's
    "Picture size" is over it. Words and the menu stay at the screen's size.
  - **A first start begins small and grows** (2026-12-24, #1647, `PictureGrows`): a machine that has never chosen begins at 67 in the
    hundred of each side, and every two and a half seconds the card's own times say what a bigger picture would take; the biggest that
    stays under 13 ms is drawn as soon as the view turns, so nobody sees the change, or after six seconds all the same. A strong card
    has the whole picture some three seconds after the island stands, a weak one never has two slow minutes first. Three looks that
    want no more settle it, and that is kept as before.
  - **The screen's own rate, by one small step** (2027-01-01, the user's line of 120 pictures a second and the curator's brief;
    `PictureAim`): before that ladder, a card that cannot hold the screen's rate, up to 120, draws the picture at
    85 in the hundred of each side with everything else as it is, changed only while the view turns. Smaller steps (96, 92, 88) were
    built, measured at 3840x2160 and taken out: they save nothing. It is spread plainly and not sharpened, on every rung (2027-01-01, the curator, from pictures at full size:
    the sharpening put grit and hard lines on water), and comes back to whole after a minute in which the whole one would have fitted. What is set in the menu stands.
    A card with 11 GB or more of its own no longer begins small: on the user's the samples cost under 1 ms at 3840x2160, and the
    first start had settled it on the edge filter for good.
  - **A way back:** `-not all-looks` gives the sky and the sea of before, `-not` and a look's name leaves that one out. It is for
    the tools and for a machine that chokes, and is no setting in the menu.
  - **The high clouds combed by the wind** (`-cirrus-combed`) came with them the same evening, made anew (#1518): the user looked at
    the redone wisps on 2026-12-23 and said yes. Fine curved threads in loose bands, brought by the weather about a day before a
    front, none on a fair day; and under a closed sky the sea is slate, for everybody.
  - **Not with them:** the beach (`-beach`), the slow sun (`-slow-sun`) and every other part of `-all-new` stay behind their
    switches until the user is asked about each.
- **Why:** the looks were each judged against the user's own reference pictures and taken together on the sheets of
  `docs/research/looks/all-looks/`. What held them back was their cost, and the light clouds take most of that away. A frame of the built
  game on a Mac M2 Pro at 1920x1080 with the picture drawn whole, in thousandths of a second (measured 2026-12-24, #1647; the bench's
  five places):

  | where one stands | as on 21 December: the old sky, full clouds | the old sky, light clouds | **the new sky and sea,** light clouds | everything new, light clouds |
  |---|---|---|---|---|
  | a fair sea | 41 | 25 | **43** | 47 |
  | the sunset from the sea | 54 | 31 | **46** | 52 |
  | the beach, walking | 42 | 28 | **33** | 42 |
  | the beach, looking down | 21 | 22 | **28** | 39 |
  | the village at dusk | 54 | 39 | **47** | 52 |

  So against the game of two days before, the new sky and sea with the light clouds cost this Mac 2 on a fair sea and 7 looking down on the
  beach, and give back 7 to 9 at sunset, at dusk and walking the beach; against the old sky with the same light clouds they cost 5 to 18.
  (The table that stood here until 24 December was taken in the Editor, in a weather without clouds over the islands and with the
  reflection never drawn anew; it said the looks cost nothing at sunset. Before the clouds were marched by a job of the graphics card, the
  same built game took 78 at sunset.) On a PC with an RTX 4080 SUPER the whole frame with
  everything new takes 4.4 to 8.0 with the full clouds and 4.4 to 7.1 with the light ones. For sixty pictures a second in the
  dearest place the full clouds need 45% of that card and the light ones 30%, which is where the line above comes from.
- **What follows:**
  - A build holds the sky's shaders in three of their nine variants: the looks that are on, none, and any other mix
    (`SkyLooks.For`, `VariantsMet`). The Editor keeps all nine, and a build made with `--single-looks` does.
  - The golden views are the new sky's. The Mac's are taken with the light clouds and the PC's with the full ones, so each set
    watches over one (`cloudsMeant` in `tools/views/views.mjs`).
  - The fourteen are out of `tools/work/prototypes.txt`: their tidy-up is done (#1541).
- **Reopen if:** a machine the game is meant for cannot give 30 pictures a second even with the light clouds; the light ones are
  seen to swim or smear in play; a look that was good on its sheet is wrong in a weather nobody pictured.
