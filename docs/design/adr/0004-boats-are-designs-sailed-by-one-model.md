# D4. Boats are their stats, sailed by one water model (2026-11-14)

**Status:** Accepted (in force, every boat sails by it, the ship too, D21; built: the raft, canoes, the longship and the motor canoe on one physics, crew weighed where they stand; the boat speed table (`tools/measure/boats/polar.mjs`) measured again after every boat's inertia was put right, B20; see "As built")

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
- **Kerner's coefficients scaled** (2026-11-14): the hull's pressure drag and suction (Kerner's C_PD1, C_PD2, f_P and
  C_SD1, C_SD2, f_S, `Hull`) are scaled so a face square-on to the flow feels about a flat plate's push (0.5 rho Cd v^2,
  Cd near 1) and a face at a fine angle (the bow) very little (falloff 2, as in Newtonian flow). His suggested numbers
  left the sides far too weak against sliding sideways: every boat crabbed on the measurer's first run.
- **The raft slips through the water**, the trim factor "Reopen if" names: the log raft feels a tenth of its shape's
  pressure drag and suction (`BoatDesign.Raft`'s `slips`), so it is easier through the water than a real raft of logs,
  which would take an hour to make a mile: the first boat of the game has to get somewhere (the user, 2026-11-15:
  "getting the raft away from the island is really hard", "leaving the village was hard too"). Made quicker again for a
  first crossing of six minutes (B22): about 1.5 m/s under sail off the wreck beach, the oars a little slower than that
  in a fair wind.
