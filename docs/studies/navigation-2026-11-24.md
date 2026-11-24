# Finding your way: the navigation prototype (N1, 2026-11-24)

The family F3 of the backlog's refinement (`backlog-refinement-2026-11-24.md`): issues #228 (K07), #133 (B23),
#130 (B24), #129 (B12), #131 (H04), #40 (B67), #41 (B272), #39 (B111), #37 (B117), #207 (K01). The prototype is
`tools/nav/` (`docs/PROTOTYPES.md`, N1); every number below is `node tools/nav/nav.mjs` on seed 1's world (550
islands, 240 by 120 km, wrapping east to west).

## What it does

- Legs between real islands: 5 km by raft (1.7 m/s), 15 km by canoe (2.6), 40 km by ship (4), 100 of each (23 open-water
  40 km legs: no other island near the middle). The crew steers for where it believes the island is, from heading and time.
- The heading's error by aid, chosen (a prototype's guess, in `Errors`): nothing, 15° held plus 20° wandering every
  5 min; the swell, 4° at the start, 6° wandering, and the swell's own slow turn (up to 8°, H02 allows under 10° in 20
  minutes) followed unnoticed; two swells learned, 7° wandering; two swells not yet learned, the same but when the second
  swell is over 0.6 of the first (half the legs) the crew swaps to it once at some point of the leg, 50 to 130° off; the
  sun by eye, the hour misjudged by 0.75 game hours (38 s of play); the sun board, 2° plus 3°, only with the sun 5 to
  70° up; the pole star, 1° plus 2°, only at night; a compass, 2° plus 2°, always. Under cloud (30% of the time, in
  3-minute spells) or at night a sky aid falls back on the swell, which the last sky reading set right. Every aid: 3°
  of leeway and the speed guessed within 10%.
- Land is seen by the island maker's rule: its top (peak plus 16 m of trees) over the curve of the world from a 2.5 m
  eye (5 m on the ship), only by day. Bearings to two charted peaks (those seen from the start's summit) 30 to 150°
  apart fix the crew's place.

## What it showed

1. **Reckoning alone drifts about a tenth of the leg, whatever the aid; the aid changes the worst case.** After 5, 15,
   40 km the median miss is 1.0, 2.7, 7.6 km with nothing; 0.6, 2.0, 5.3 with the swell; 0.5, 1.4, 3.6 with sun and
   stars or a compass. The tenth that is left is the speed guessed, not the heading. The 90th percentile: nothing 18 km
   on 40, the swell 10, sky or compass 7.
2. **On the 2,000 km world a crew almost always sees where it is going.** Every 5 and 15 km leg, with every aid,
   found its island; on 40 km open-water legs 91% with nothing, 100% with the swell or better. No land was in sight for
   8% of the day's looks on 40 km legs and never on shorter ones.
3. **On the 600 km world the open ocean is a real crossing.** 40 km open-water legs: 61% found with nothing, 91%
   with the swell, 96% sun and stars, 100% with a compass or the pole star; no land in sight for 44 to 48% of the
   day. 15 km: 97% with nothing, 100% with any aid.
4. **Two swells not yet learned is the one aid that loses crews**: 81% found on 15 km legs (600 km world), 43% on
   40 km; the misses are 22 to 41 km. Learned, it is as good as one swell.
5. **The horizon by radius** (deck, clear air, none in sight / median): 600 km 27% / 2 everywhere, 53% / 0 in the
   open ocean, 1% / 4 scattered, 0% / 12 in archipelagos; 2,000 km 7% / 7, 13% / 3, 0% / 14, 0% / 36. A 40 m top is
   seen 8.7 km off on the smaller world and 15.8 km on the larger; the highest peak (350 m) 22 and 41 km. Damp air
   changes nothing: the curve hides an island before the haze does. The seascape here is the nearest island's
   (within 6 km), so the counts differ a little from D33's census.
6. **The sun by eye is fine morning and afternoon and useless near noon.** At latitude 15, misjudging the hour by
   0.75 h costs 3 to 7° before 9 and after 15, 13° at 10, 32° at 11 and 41 to 89° in the half hour round noon, when
   the sun stands near overhead. The sun board fails at the same hour (its shadow too short) but needs no hour.
   With 20-minute days, each sky aid holds the heading only 30% of a leg (cloud, night, the high sun); sun and
   stars together 59%; the swell carries the rest.
7. **The chart a crew draws** (canoe, 12 legs out and home, 8 voyages): about 60 islands charted; the median charted
   island is 16 km out with nothing, 6 km with the swell, 4 km with sun and stars or a compass (90th percentile 25,
   12, 7 to 11). Islands landed on are better (10, 3, 2 km); what is only sighted, far off, by a bearing and a
   guessed distance, is worst. Coming home the crew believes it is 18, 7, 5 km from where home is. Climbing each
   island doubles the islands charted (100 to 180) at about the same error (worse with nothing: 20 km).
8. **In fog, by the real world's loudness** (heard at 3 dB under the boat's own noise / clear enough to steer by at 3
   over; sailing in fog's light air, 48 dB): the horn 286 / 150 m, the dock's bell 767 / 432, the surf on a reef in
   the swell 1,160 / 685, in near calm 466 / 216, the village's voices 18 / 9, its fire 3 / 2. The fire is never
   heard at 300 m, in the world or in the game. The game's horn agrees with this reckoning (+8 dB at 100 m against
   +7); the game's surf at 150 m is 29 to 38 dB under the boat's noise where a real reef would be 5 dB over in a calm
   and 15 over in the swell. Steering in by sound from 300 m: the bell and the surf bring the raft in every time
   (about 3 minutes), the horn 44%, the village's voices 2%.
9. **A fog bank seen rolling in**: its top (20 to 50 m) is over the horizon from 6.6 to 9.5 km on the 600 km world,
   12 km (grey lost on grey) on the 2,000 km one. At a drift of 2.4 m/s (light air) that is 46 to 83 minutes of
   warning; today the wall is drawn within 1 km and the fog forms at 12 m/s, 83 s, after 4 minutes of the wind
   falling light. A bank that drifts at 2.4 m/s and lasts today's 3 to 10 minutes at a place is only 0.4 to 1.4 km
   thick: a band, not a bank.

## What it suggests

- K01: the radius decides whether finding your way is a skill at all. At 2,000 km land is nearly always in sight
  and every aid works; at 600 km the open ocean asks for an aid, and the better aids pay. If navigation is meant
  to be a game of its own, 600 km (or the 2,000 km world with lower islands) gives it room; scattered seas and
  archipelagos stay full of land on either.
- B12, B24: by day the swell is the backbone; the sun board and the pole star correct it; a compass is only a
  little better than sun and stars together, so as a rare find it is a comfort (it works under cloud and at noon),
  not a step change.
- B117: a second swell is a fair thing to learn, as long as it can be told apart (its own period or height) and
  the sky catches a swap.
- K07, B23: the chart's error is mostly in islands sighted far off, by bearing and a guessed distance; bearings from
  two places cross well. A chart drawn by the crew is wrong by kilometres, not metres, so it is worth showing beside
  the true one.
- B272, B67: keep the fire silent; let the dock's bell be the village's voice in fog (heard 400 to 750 m); raise the
  reef's surf about 35 to 50 dB against the raft's own noise, so a reef is heard before it is hit.
- B111: show the bank from about 3 km (B111's ask) as it closes at its drift, which gives 10 to 20 minutes of
  warning, and either let it last longer where it lies or make it a narrow band; at today's 12 m/s a 3 km sighting
  gives 4 minutes, as long as today's signs.

## Its limits

- No currents; no swell bent or hidden in an island's lee (B114); a steady 10% speed error; islands seen only by day
  (a village's lights or a fire at night not counted); the fog's sound uses real-world levels, not the game's mix.
- The errors are this prototype's own choice; the numbers move with them. The ordering of the aids, and the radius'
  effect, are the findings.
- "Dead reckoning" is the sailor's word for knowing where you are from heading and time; it is not in the glossary.
