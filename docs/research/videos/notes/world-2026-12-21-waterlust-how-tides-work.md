# How the tides REALLY work (Waterlust)

- **Link:** https://youtu.be/bPhhYhN0FAc
- **Channel:** Waterlust (45.6k followers), a marine scientist's channel that funds ocean research and teaching.
- **Numbers:** 2,514,000 views, 35,800 likes (1.4% of views), 2,200 comments, 14 min 2 s, uploaded 2022-10-17.
- **Why picked:** the fifth `world` note (`world` and `sound` tied at four; `world` comes first in the table). The others
  read wayfinding, precision far from the origin, Breath of the Wild's landmarks and the gyres; none read the tide, and
  the game has none (`unity/docs/sea-and-waves.md`: "there is no tide yet"), though ADR 0015 names the moon's pull and
  reefs drying at low water as wanted. Three searches (how tides work, tides and the moon, tidal streams for sailors)
  turned up TED-Ed's two tides a day (611k, a channel already read), CrashCourse Astronomy (2.0M, a channel already
  read), PBS Space Time (2.1M, on the physics alone), minutephysics (1.8M, two minutes), and sailing schools' tidal
  diamonds (under 90k, chart work for real waters). Waterlust's is the best received from a channel no note has read,
  long enough to go past the textbook picture, and the only one that goes on to why the tide differs by place: the
  question a made world has to answer. Nothing named the tide, so this note adds the tag `tides` to the `world` area.
- **Tags:** tides, on-rails, reefs, moon

## What it teaches

- **The textbook picture is half wrong (1:00 to 2:05).** "The moon pulls the water toward it" can't explain the bulge
  on the far side, and that hole has left most people not knowing how the tide works.
- **The tide is a stretch, not a pull (2:16 to 6:01).** Gravity weakens with distance, so the near side of a planet is
  pulled harder than its middle and the middle harder than the far side: a ring of loose bits falling toward another
  body is drawn out into an oval. That stretch is the tidal force.
- **Two bulges, held toward the moon (6:42 to 7:33).** The water on the near side runs ahead of the rock, the far side's
  is left behind; the earth turns under the two bulges, which stay facing the moon.
- **The moon beats the sun (8:20 to 8:52).** The stretch falls with the distance faster than the pull does, so the near
  small moon matters more than the far big sun.
- **A tide is a sum of waves (8:58 to 10:00).** The level at any shore is a sum of sine waves, the tide's constituents:
  the moon's (M2), two highs in a moon's day of 24 h 50 min; the sun's (S2), two in 24 h; dozens more (yearly, daily).
- **Springs and neaps (10:19 to 11:00).** When the sun and moon line up (new and full moon) their highs add: high
  highs and low lows. At the half moons they work against each other: a small range.
- **Lakes have tides too small to see (11:03 to 11:22).**
- **The coast's shape sets the size (11:50 to 12:50).** A bay whose slosh matches the moon's beat resonates, as a bath
  does with a paddle in time: the Bay of Fundy rises and falls 15 m, while the open coast a short way off moves 2 m.
- **Every place is its own (12:49 to 13:30).** Range, timing and the streams a tide makes are a fingerprint of the
  coast and the depths, which is why sailors and fishers still go by local knowledge.

## Against ours

Ours is the shared clock (D3, `GameClock`), the sky's moon (D15, `Sky.cs`: a 20-minute day by default, a month of 8
days, a small moon round the moon every 2.6 days, the hour by place, W21), the reefs (`IslandRecipe`, `IslandPlan`: the
reef's top 0.45 m under, the lagoon 3.2 m) and the whirlpools, whose pull waxes and wanes on a seed's own phase with a
foam spiral as warning (`unity/docs/sea-and-waves.md`).

- **Ahead (a tide would cost nothing to share):** the video's "a sum of sine waves fixed by the sky" is how our world
  already runs: the moon's place and phase are sums of the shared clock, the same on every machine, so a tide would be
  two more terms and no syncing. The moon's phase already shows in the sky, so springs and neaps would come with a
  warning sign a crew can read (D2) and the moon would become something to plan by.
- **Level (a stream that waxes and wanes on the clock):** the whirlpools already do in small what a tidal race does:
  strength from slack to full and back on a fixed beat, seen coming by the foam. Their beat is their own, not the
  moon's.
- **Behind (the sea's level never moves):** no high and low water. The reefs never show at low water, the lagoon's gaps
  carry no stream in or out, no wet band or line of wrack marks a beach, and nothing at a shore changes with the moon.
  A tide of half a metre would put the home reef's top awash at spring lows and give the gap a stream a raft would wait
  out. Experiments #1509 (the tide on the clock, its range by place) and #1510 (the stream through a reef's gap).
- **Not for us (most of the real tide):** dozens of constituents, the year's tide, and resonance in bays worked out by
  simulation; the moon's and the sun's parts are enough to make springs and neaps, and a range set by the seed for each
  place (bigger in a sound, small round an open island) stands in for the coast's fingerprint. Real ranges of metres
  would drown docks and beaches built for a fixed sea; an open Pacific island's half metre is both true and safe.
  The small moon's pull would be far too small to see; a rule may leave it out.

## Experiments

- #1509: would a small tide on the world's clock (the moon's and the sun's parts, springs and neaps every 4 days at the
  default pace, the range by place) give the reefs a low water when they show and the crossings a time worth waiting
  for? Measured in node over a month at the home island and five seed islands. S.
- #1510: would a lagoon filling and emptying through its reef's gap make a stream that turns with the tide, strong at
  spring ebb and still at slack, with steep waves where the ebb meets the swell, so a crew learns to take the gap at
  slack? Numbers first, against the raft's 1.1 m/s. M.
