# D4. Boats are their stats, sailed by one water model (2026-11-14)

**Status:** Proposed (built: the raft, canoes, the longship and the motor canoe on one physics, crew weighed where they stand; the boat speed table (`tools/measure/boats/polar.mjs`) measured again after every boat's inertia was put right, B20; see "As built")

- **Decision:** a boat is its **boat stats**: hull length, beam, depth, section
  and ends, keel, weight, rowers, rudder and sail (`BoatDesign`). How it
  handles comes out of one set of models every boat shares: the hull in the
  water (Kerner's per-triangle model plus wave-making drag), the sail on the
  rope that sets its angle (the sheet) in the apparent wind, oars and a rudder. No boat has a tuned top
  speed, turn rate or sideways drift of its own. No motors: oars and sails only.
- **Why:** it's what lets boats improve as resources are found (U3). Better
  wood, pitch, cloth or a keel timber changes a number in its stats, and the
  boat sails differently by itself. It's also what makes big boats trade off
  honestly: a longship is faster and steadier, but it draws a metre, turns
  slowly and needs a crew, all from its shape and weight. And a loss can be
  explained (D2): the boat did what its shape does.
- **Reopen if:** playtests want a handling quirk the models can't produce,
  or tuning a boat through its stats is so slow that hand-set numbers win.
  The answer then is a trim factor for each boat type, not per-boat behaviour.

## As built (2026-11-16)

- **Crew are weighed where they stand** (B27): 75 kg each, their middle 0.55 m over the deck (they kneel
  aboard), and the mass in a boat's stats less the one crew member it used to count in. Two at a canoe's gunwale
  heel it to 29 degrees; a raft hardly notices one at its edge.
- **A boat with nobody aboard spills its wind** (B04): its sail stays set and flaps and drives nothing, as
  a sail does when its rope is let go, so a raft does not sail away from whoever went over the side (it drifts some 13 m
  a minute at wind level 2).
