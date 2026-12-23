# Boats: "Sea Trials of the Trireme Olympias" (BRLSI)

- **Link:** https://youtu.be/ZcsrNrRkQis
- **Channel:** BRLSI, the Bath Royal Literary and Scientific Institution (208 followers): the trials' own film, made
  at Poros in August 1990 by the Trireme Trust, narrated over the 170-strong volunteer crew rowing the full-size
  reconstruction of an Athenian warship (37 m by 3.7 m, 45 t manned), its designers John Coates and John Morrison
  aboard, and a team logging speed, stroke rate and helm.
- **Numbers:** 140,513 views, 1,628 likes (1.2%), 218 comments; 14:17; uploaded 2011-08-18.
- **Why this one:** the five boats notes before read floating, cloth and ropes, how a sail drives, a jury rig and
  many hulls; none reads rowing, and the `rowing` tag was judged only from our own docs. The ship rows with 24 oars
  from one station, and boats now ram (D24): the trireme is the one rowed ship whose whole design was rowing to ram,
  and this is a primary record of a real ship rowed, with its numbers. A new channel for the notes. Searches: "rowing
  boat physics game dev" (devlogs of a few hundred to a few thousand views, none a breakdown), "oar rowing simulation
  game", "steering oar sculling how it works", "ship physics game GDC talk", "physics of rowing lecture", "trireme
  Olympias rowing reconstruction", "viking ship rowing crew reconstruction sea trial", "yuloh sculling oar stern".
  Passed over: Living Antiquity's "I got to ROW on the world's only TRIREME!" (WnRFDMLTZSg, 226k, 3.3% likes; a
  rower's impressions of a 2025 outing, less measured); Deconstructed's "Inside an Ancient Greek Warship" (1.3M, an
  animated tour of the hull, not the rowing).
- **Tags:** rowing, ramming

## What it teaches

**Timing is the first skill (3:58).** The oar blades are only 30 cm apart in the water, so the crew must keep time or
the blades clash; it is the first thing a new crew learns. The rowing master gives the time; in the trials by
loudspeaker, in antiquity by voice and pipe. The rowers below cannot see where they are going and cannot feel the
boat move (10:06): everything they know comes from the call.

**The stroke rate is the throttle, and a sprint is short (4:10, 12:01 to 13:09).** Steady rowing is well under the
sprint's rate; for the last sprint the master calls "a minute and a half, last chance", the rate climbs to 45 strokes
a minute, speeds are called out to drive the crew on, and she averages 8.5 knots with a peak of 8.8. Then "the sprint
is finished and the crew is exhausted". Each rower needs about a litre of water an hour (5:39).

**Turning by working the sides differently (7:01 to 8:30).** With oars and both rudders together she turns in about
twice her own length, which "no modern warship can do"; parts of the crew can pull ahead while others back. This
agility under oar was what the Athenians rammed with.

**Small things that show a rowed ship working (5:00, 12:17).** An oar breaks after a spell of hard rowing (a flaw in
the grain), and the ship carries spares (thirty were allowed). In the sprint only half of one rudder is left in the
water, to cut its drag; when moored the oars are drawn in with only the blades out and the rudders hoisted.

## Against ours

- **Ahead:** one player at the ship's rowing station commands all 24 oars (B349): the trireme needs 170 trained people
  and two weeks to row in time; our oars always keep time, a fit for few actions (D7) and a small crew.
- **Ahead:** our blades are real plates in the water, each pushing only while wet, with the station's power solved
  against the water's speed past them (`Oars.ApplyBlades`), so the top speed and the slowing in a head wind come out of
  the physics, as the trial's logged speeds do.
- **Level:** turning. The trireme turns in about two lengths with oars and rudders together; our ship (28 m) turns 90
  degrees by the wheel within about 39 m, the wheel backing the oars on the inside while she is slow (B343,
  `tools/measure/boats/wheel-oars.mjs`), and pulling one side and backing the other turns her on the spot.
- **Level:** speed for her kind. 8.5 knots from 170 rowers in a 45 t racing hull; our 143 t merchant ship rows 4.3
  knots in a calm from one station's 24 kW, the raft 2.7, the dugout 4.4. A heavy round ship should be slower.
- **Level:** her oars shipped. Moored or under sail they lie in a rack on her lower deck (T116, B366), as Olympias
  draws hers in.
- **Behind:** the stroke never changes pace. Each boat's stroke period is fixed by her design (the ship 2.2 s, 27 a
  minute) and the crew never tire, so there is no sprint: rowing at a rammer, away from one, or through a reef gap
  before a set is the same steady pull as a day's passage. On the trireme the rate is the throttle, the sprint is the
  weapon and it lasts a minute and a half. A quickening stroke would also be the sign another crew reads before a ram
  (every danger has a warning sign, D2), where now a rowed boat's oars look the same before a ram as at any time.
- **Not for us:** blades clashing when out of time, and a rowing master calling the stroke to a crew below: our one
  station rows every oar in time. An oar breaking from a hidden flaw in its grain is chance out of sight (D2); one
  that snapped from a sprint held too long would be a learnable cause, but it is left to the experiment's result. Half
  a rudder raised for a sprint is too fine to matter in play. Water for the rowers is for provisions, not this tag.

## Experiments

- #1525: a sprint at the oars that quickens the stroke and tires the crew, seen from another boat.
