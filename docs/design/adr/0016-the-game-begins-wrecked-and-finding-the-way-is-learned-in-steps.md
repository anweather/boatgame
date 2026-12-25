# D16. The game begins wrecked, and finding the way is learned in steps (2026-11-15)

**Status:** Accepted (in force: the beginning is built, see "As built", and so are step 2's signs in the sky and the sea;
steps 3 and 4, a mark you make and a compass you find, are not). Amended by D50 (words that belong to the world)

- **Decision:** the game begins with the crew **wrecked on a small island**,
  with nothing but what the sea threw up after them. They build a raft from
  it and sail to the **smoke** they can see over the water: the village
  (D6), which is home from then on. (The user, 2026-11-15: "Start game
  shipwrecked on an island. You build raft and sail to the smoke as step 1.")
  This answers the open question in `docs/design/IDEAS.md` (start in the village,
  or washed up alone): washed up.
- **Finding the way is learned in steps** (the user: "maybe we can graduate
  up? You can find a compass later. First could be smoke you can see in the
  distance"):
  1. **Smoke and fire.** Steer at what you see: a village's smoke by day,
     its fire's glow by night.
  2. **The sky and the sea.** The pole star, the sun's rising and setting,
     birds going home at dusk, the cloud that stands over land (D11, D14,
     D15).
  3. **A mark you make.** Something of the village's making to hold a
     heading by the sun. Not designed yet.
  4. **A compass you find**, late, on a far island. It says which way you
     point, never where you are, so the chart keeps its work. Not designed
     yet.
- **The crossing has a middle** (the user: "a point where you can't see the
  island in front and the island behind fades to the haze"). An island is
  lost in the haze at about 2 km, and islands are 6 km apart (D13), so a
  crossing between them has such a middle. The first crossing, to the
  village, has none, on purpose: the smoke is in sight from the beach.
- **Why:** it gives the first minutes a goal with no words on the screen
  (D7's hands, and the rule that the game puts no text up), it teaches the
  two hands, and it makes the village something you arrive at.
- **Decided since (the user, 2026-11-15):**
  - **The first crossing is about six minutes** ("let's make first crossing
    like 6 minutes"). So the village's island is in sight from the beach
    under its smoke; the middle with nothing in sight belongs to the
    crossings after. To be built: B22's issue, https://github.com/anweather/boatgame/issues/524.
  - **Smoke means a village.** "Islands shouldn't smoke except if there is
    a village. Except maybe a volcano with a large plume of smoke /
    eruption." The crew lights no beacons (that was proposed and not
    chosen). An island nobody lives on is found by step 2's warning signs.
- **Not decided:**
  - A volcano as a far landmark: "maybe".
  - Whether the fire's glow should carry further by night than the smoke
    does by day.
- **Paper first?** `docs/design/PROTOTYPES.md` would have this tried on paper (P2,
  the crossing). It was built straight in Unity at the user's word ("Build
  it"), as U1 was.

## As built (2026-11-15)

- **The starting island** (`IslandPlan.Wreck`): a low cay with no reef, at first 1.5 km
  east of the village, which is upwind of it in the weather the world
  starts with (the wind blows westward for the whole first hour, so a raft
  runs before it to the village's dock, which faces east; the home island's
  gap was turned east to match).
  **Since B22 (2026-11-16):** the first crossing is about six minutes (the
  user's answer to Q1). The starting island's beach is 650 m from the dock's
  head (`WreckAway`), on a bearing of 35 degrees (`WreckBearing`): dead
  upwind of the dock in the wind of the world's first quarter hour, which
  blows toward the south-south-west. The raft is quicker (`slips` 0.1, a
  12 m2 sail, the oars 150 a rower) and, with so little grip on the water,
  can only run within some 20 degrees of dead before the wind: laid at any
  other angle the crossing carried it past the island. The scripted run's crossing
  (test scene 9, its sail trimmed) arrives in about six minutes. The smoke stands
  some 140 m, not 250.
- **The start** (`Land/Castaway`): a played build starts on the beach
  facing the smoke. The raft's frame lies in the shallows ahead (its two
  outer logs and cross beams, a spar with a strip of sailcloth stood beside
  it); four logs lie round the island's shore and the wreck's mast and sail
  on its far side. A hand takes up a part
  looked at, carries it while the hand stays closed, and lays it by letting
  go at the logs in the water (the logs first, then the mast). With all of
  it laid, the raft is there, afloat, its sail down. Parts are counted, not
  tracked: one let go anywhere else is back where it lay. In a session the
  count is shared and any of the crew can carry.
- **Seen from afar** (`Land/Village`): the smoke stands some 250 m high (140 m since B22) and
  is hazed half as much as the land, so it shows over the horizon from the
  starting island by day; at night the fire is a point of light out to 2.7 km.
- **The Editor and the tools still begin aboard the raft off the village**
  (a build too, with `-aboard`): the sailing test as it was.
- **Not built:** steps 3 and 4, beacons, anything to do at the village on
  arriving.
- **Not tried:** the whole of it by hand. By script: a log taken up by a
  hand and laid, the rest laid by the count, the raft afloat and sailing;
  two copies beginning wrecked together. The raft made well under 1 m/s in
  the first minute with no one steering: the crossing may be far too long.

## As built (B39, 2026-11-16): the first trip ends at the village

- The starting wind (B35) holds until you have landed: the raft tied to a dock post, or one of the crew on
  the home island's ground or the dock (`Castaway.Landed`); not by distance.
- The first trip's gust: the first time the raft comes within 120 m of the dock's head with the starting wind
  blowing, 8 s of warning sign (a dark ruffled band coming down the wind from astern, the wind's sound rising, the
  mast creaking), then the starting wind blowing a gale for 4 s. It breaks the raft's mast through the mast's own
  load if the sail is up; a crew who lowers it in time keeps the mast (`GustSparesLowered`, on, the user's to
  confirm). After it the starting wind blows at half. The same in every game begun at the start; the skip points
  skip it. The scripted run's mast breaks about 103 m out and it is rowed to the dock in about a minute.
- The raft carries no spare spar at the start; the village has a new mast by its dock, carried and stepped as a
  spar is.

## Built beside it, off (2026-12-23)

- The starting island made as a place, behind `-cay-made`: `docs/design/studies/the-cay/README.md`. The crossing, its bearing, the wind and
  the launch are as they were.

## No arrow out of sight of known land (the user, 2026-12-23, #1670)

- The crew's chart shows where the boat is only while land it knows is in sight. Out of sight of it there is no arrow: the last sure place
  stays, small and pale, with the hour and the heading, and the way sailed since is drawn when known land is seen again. The sun, the stars,
  the swell, birds and clouds are how one steers between (`-no-arrow-at-sea`; `docs/design/studies/no-arrow-at-sea/README.md`).
- **For the user still to say:** counted as worded, any charted land in sight, the arrow is almost never gone: islands lie so thick, and each
  is charted at first sight, that on an 80 km passage it is missing 1% of the time. If only land known from near counted
  (`-no-arrow-at-sea 2`) it would be 38% by raft and 6% by ship. The first is what is on.
