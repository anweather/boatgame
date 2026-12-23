# The Seventh Starling: the Wonders of Collective Animal Behaviour

- **Link:** https://youtu.be/zH_5uTJmcPE
- **Channel:** Institut Henri Poincaré (Andrea Cavagna, physicist, CNR Rome, whose group filmed starling flocks over
  Rome in 3D and found the seven-neighbour rule), 34k followers
- **Numbers:** 2,395 views, 27 likes (1.1%), 77 min, uploaded 2015-04-19
- **Why picked:** the curator asked for a life question the two earlier notes (plants in the wind, ABZU's fish) did
  not ask, and named flocking birds among the candidates; an audit had just found each of our birds checks every other
  bird of its colony each frame (#1261). A science lecture by the man who measured real flocks, given to a hall of
  physicists as a public talk, so plain in words and exact in numbers. Low views for a lecture, but the field's
  primary source; no note has read this channel. The others were short explainers (SciShow's murmurations, 395k, 4
  min, which retells this work), Iain Couzin's Cosyne lecture (6k, on fish and decisions, nearer to #1157), and
  seabird and wayfinding searches that found only children's clips and short narrations.
- **Tags:** birds

## What it teaches

- **Why flock at all (3:30 to 5:30).** Starlings gather over Rome at dusk before roosting, under a peregrine's
  constant attack; sticking together dilutes the risk. Why they fly at all instead of sitting in the trees is unknown.
- **A bird's nearest neighbour sits beside it (19:00 to 21:30).** Mapped round each bird, the nearest bird is to its
  side, rarely ahead or behind; by the tenth nearest the pattern is gone. The keep-apart distance fitted from the data
  is a wingspan (64:30). Flocks are not flat but are thinner one way, and change shape constantly (65:30). In the
  tracks each bird zigzags a little with its wing beat (14:00).
- **Seven neighbours, counted, not measured (23:30 to 31:00).** In every flock, dense or loose, a bird's interaction
  falls off over the same number of birds, about seven, not the same number of metres: a rule by count. Simulated
  against a rule by distance under a falcon's attack, the rule by count keeps the flock whole, the rule by distance
  leaves stragglers, who are the ones eaten.
- **A turn crosses the whole flock (32:00 to 43:00).** Though each bird answers only seven, the way the birds' turns
  match spreads across the whole flock however big it is (it grows with the flock's size: "scale-free"). A falcon
  arrives at one side, the birds there turn, and every bird in the flock feels it. Their speeds are matched too: each
  holds loosely to its own cruising speed (about 12 m/s) and the rest follows its neighbours (69:00).
- **Order is not the sign of a group (48:00 to 58:00).** A swarm of midges round a marker looks like random dots, but
  midges near each other fly together for a moment: correlated without being ordered. (Midges go by distance, not
  count.)

## Against ours

- **Ahead: what the birds do is the world's, and a sign.** Each bird's place and doing comes from its colony's
  arithmetic (`Colony.At`): terns near land, boobies further, all streaming home at dusk on a bearing, frigatebirds
  over others' fishing, the hawk circling a high island (`BirdKind`). A crew reads land and fish from them (D14, D2).
  The lecture's flocks have no "where", only "how".
- **Level: keeping apart.** `Birds.Fly` pushes a bird off any of its colony within `kind.apart` (a tern's 2.2 m is
  about its drawn span, 0.75 m times `larger` 1.7), as the data's hard core of a wingspan.
- **Behind: no bird matches its neighbours, so the alarm cloud is no flock.** In alarm each bird circles the roost on
  its own ring, 10 to 38 m, at its own height, and turns one way or the other by the seed's coin
  (`Colony.cs:192` to `:206`); the bodies add only keeping apart and a push straight away from a hawk within 40 m. The
  cloud is two crowds crossing through each other, where a real flock flushed by a falcon turns as one and the turn
  runs out from the birds attacked. Experiment #1271.
- **Behind, small: neighbours by radius against every bird.** Ours checks every bird of the colony each frame (#1261,
  being fixed by five fixed partners as the fish do). The lecture's count of seven nearest says the partners should be
  the near ones; commented on #1261.
- **Behind, small: the neighbour beside.** Our keep-apart is the same all round, where a real bird keeps its
  neighbours to its sides. Not filed: it would come with #1271 if the flock reads too round.
- **Not for this run: the dusk gathering.** Starlings murmurate over the roost before settling; our seabirds stream
  home and sit. Whether terns or noddies wheel over the roost at dusk is a question for a seabird source, not this
  lecture.
- **Not for us: flocks for their own sake.** The lecture's long-range order is the flock's own; ours keeps each bird
  tied to its plan point so every player sees the same birds (D14). A flocking rule can only steer the bodies round
  those points, as #1271 proposes, never replace them.

## Experiments

- #1271: would the roost's birds going up in alarm when the hawk stoops read as a real flock (each matching its seven
  nearest, the cloud turning as one), where now each bird circles the roost on its own ring, half one way and half the
  other? (M)
- Comment on #1261 (the birds' cost): keep apart from the nearest few found by a grid, not five fixed partners.
