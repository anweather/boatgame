# Boats: "The Physics of Sailing" (KQED Quest), with "How Does A Sailboat Actually Work?" (Veritasium)

- **Link:** https://youtu.be/yqwb4HIrORM
- **Channel:** KQED (379k followers), San Francisco's public broadcaster; its science series Quest, here with two NASA Ames
  aerodynamicists who sail, a water channel and a sailing school on the bay.
- **Numbers:** 3,536,437 views, 22,245 likes (0.6%), 925 comments; 9:32; 2008-10-01.
- **Read with it (short, the same question):** Veritasium, "How Does A Sailboat Actually Work?"
  (https://youtu.be/M4CQ4T_K8Hw), 21.5M followers; 1,022,253 views, 12,063 likes (1.2%), 787 comments; 4:37; 2012-08-06:
  passers-by's guesses, then a dinghy sailor's answers.
- **Why this one:** the boats notes before read buoyancy (Acerola) and cloth and ropes (DepthBuffer), both from game
  programmers; this run takes how a sail drives a boat at all, from people who know the field. Searches: "how a sail
  works lift explained", "outrigger canoe sailing shunting crab claw", "sailwind developer sailing physics", "sea of
  thieves ship gdc talk". KQED's is the most watched by far and a science film with a water channel on screen; its like
  rate is low only because it is old (2008, before likes were pressed much). The crab-claw and shunting videos were
  sailors' home clips (2k to 20k views, a minute or two, little said); Sailwind gave only reviews and trailers; Sea of
  Thieves's talks are read in the water notes. Left for later: The Efficient Engineer's "Understanding Aerodynamic
  Lift" (E3i_XHlVCeU, 2.1M, 14 min) and byteslider's sailing-model devlog (cbwYCrkRfsE).
- **Tags:** sailing-forces, reading-the-sail

## What it teaches

- **A square rig is a parachute, a modern sail a wing (KQED 0:45 to 1:50).** Square-riggers sailed mostly with the wind,
  their sails a drag device; a fore-and-aft sail is a wing stood on end, and its "lift" is a side force that can take
  the boat anywhere but straight into the wind.
- **Why a wing lifts (KQED 2:45 to 4:30).** In a water channel, dye lines bend round the curved foil; flow that curves
  speeds up, faster flow is lower pressure (Bernoulli), and the low side sucks the sail toward its curve: mostly to the
  side and a little forward.
- **The keel is the other wing (KQED 4:50 to 5:50; Veritasium 2:40 to 3:00).** The keel moving through the water
  makes lift too, mostly sideways; the two side forces cancel and only the forward part is left, "a watermelon seed
  squeezed between the fingers".
- **And it would turn over (Veritasium 3:00 to 3:15).** The sail's push high up and the centreboard's low down make a
  pair that heels the boat; the crew's weight and its leverage hold her up.
- **Trim shapes the lift (KQED 6:20 to 7:10).** Out of trim the sail gives less lift and the boat goes slower than she
  can; trimming its curve sets the size and place of the low-pressure zone.
- **Too deep or too hard and it stalls (KQED 7:10 to 7:45).** If the curve is too deep or the leading edge meets the
  wind too abruptly, the air can't follow the cloth and separates: a stall for a wing, and the sail stops driving.
- **The boat makes her own wind (Veritasium 3:15 to 4:00).** Moving across the wind adds to the wind over the sails,
  so a boat can beat the wind's speed; the hull's drag is the limit, and the fastest point is across the wind, not
  running before it, where the boat's own speed takes the wind out of the sail.

## Against ours

Ours (`unity/Assets/Boat/Scripts/Boats/`, `BoatPlan/`, their `CLAUDE.md`): `Sail.Apply` takes the apparent wind at the
sail's height, swings the boom on its sheet like a vane, and pushes square to the boom (a flat plate's normal force,
1.3 sin(min(2.2 alpha, 90)), 1.15 for a square sail, plus 0.05 along the wind) at the mast's height, so it heels her;
its forward part is taken four times (`Sail.Drives`, B362, the user's "about 2x faster"). The hull's lateral plane is
`Fin.LateralPlane`: strips of hull and keel, each a low wing with Helmbold's lift slope, a stall at 18 degrees and
induced drag. The crew's weight sits where each stands (`BoatAfloat`, `BoatWeight.CrewMass`).

- **Level, the keel as a wing.** Ours is the video's picture and more: every strip of the hull's side a foil, stalling
  past 18 degrees, so leeway, a turn's bite and a sliding raft all come from it.
- **Level, apparent wind and heel.** The sail feels the wind less the boat's own motion at its height, so running
  takes wind out of the sail and a reach gains it; its push acts at the mast's height and the crew's weight where they
  stand, so she heels and a crew to windward holds her up (Veritasium's point).
- **Level, the square sail's limits.** It can't be braced closer than 38 degrees and pushes less (1.15), so it points
  worse than the canoe's sail, KQED's parachute against a wing in small.
- **Behind, the stall.** Our plate's push is at its greatest from 41 degrees of attack all the way to 90, so hauling the
  sheet in too far only turns the push sideways and never weakens it: there is no separated flow, and what KQED calls
  the trimmer's craft (a best curve, worse on either side) is half there. A sail's polar with a stall near 20 degrees,
  as `Fin.LiftOf` already gives the keel, would make the trim a thing to find. Experiment #1174, which also asks
  whether a wing's better lift over drag (a plate's is cot alpha, about 2.7 at 20 degrees; a sail's 4 to 6) would let
  `Sail.Drives` come down toward 1 for the same speeds.
- **Behind, reading the trim.** A sailor reads the stall on tell-tales, wool on the luff; ours shows only a luffing
  shiver (alpha under 4 degrees) and the speed. D2 wants a sign for every danger; tell-tales are the sail's. Experiment
  #1175 (best with or after #1174).
- **Not for us, a flow simulation.** The water channel's circulation and starting vortices ("there's all kinds of
  controversies about sails") are below what play needs; a table of lift and drag against the angle is the whole
  of what reaches the boat.

## Experiments

- #1174: would a sail that lifts and stalls as a real one does (its lift greatest near 20 degrees and falling past it)
  make hauling the sheet in too far slow her and heel her more, and could `Sail.Drives` come down? (outside Unity, M)
- #1175: would tell-tales on the sail's luff let a player find the best trim by eye? (players, S)
