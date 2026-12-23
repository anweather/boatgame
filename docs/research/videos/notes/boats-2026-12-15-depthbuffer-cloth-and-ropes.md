# Boats: "How Games Simulate Cloth & Ropes" (DepthBuffer)

- **Link:** https://youtu.be/qEp70jK8Az0
- **Channel:** DepthBuffer (17.6k followers), a graphics student building a rope and cloth simulator for a course and
  showing each step on screen.
- **Numbers:** 84,279 views, 3,958 likes (4.7%), 87 comments; 12:15; 2022-11-11.
- **Why this one:** the boats note before it read buoyancy (Acerola); this one takes the rig's other half, a sail's
  cloth and its lines. Searches: "sea of thieves ship physics gdc", "assassin's creed IV black flag naval gdc", "sail
  physics game development", "ship destruction game dev breaking apart", "sailing game devlog sail aerodynamics", "rope
  physics game development verlet", "ship naval combat game design talk", "skull and bones ship sailing developer". No
  studio talk on ships' sails or rigging turned up with a transcript (Sea of Thieves's technical art is read already in
  the water notes; Atlas's GDC talk, Dqld965-Vv0, 14.5k, is on wakes and water, left for a water run; Black Flag and Skull
  and Bones gave only trailers and play). Of the rest this has the best reception for its kind and a new channel; the
  next were byteslider's researched sailing model (cbwYCrkRfsE, 18.7k, 3.2% likes, 6 min, a devlog) and Sasquatch B's
  Verlet rope tutorial (bxG3XP4MVzk, 21k). It is a student's explainer, not a studio's talk: thin on games, clear on the
  one technique nearly every game's cloth and rope is built on.
- **Tags:** sails-and-lines

## What it teaches

- **Springs make rope too soft and they blow up (0:00 to 2:20).** His first rope was points joined by Hooke's-law
  springs: it stretched long and soft, and a long frame (switching tabs) made it explode. Stiff springs need tiny steps.
- **Euler's step gains energy (2:20 to 5:00).** Moving a point by its velocity times the step drifts: his orbiting moon
  climbs away. The error shrinks with the step but never goes.
- **Verlet's step (5:00 to 8:40).** Keep this frame's position and last frame's; the next is twice this one less the
  last plus the acceleration times the step squared. The velocity is never stored: it is the gap between the two
  positions, so moving a point directly (a collision, a pinned end dragged) gives it a velocity for free, and it bounces
  and carries on as it should.
- **Lengths held by relaxing constraints, not springs (8:40 to 11:00).** After Jakobsen (Hitman, 2001): for each link
  longer than it should be, move its two ends half the error toward each other (all of it onto the free end if the other
  is pinned). One pass leaves the first links stretched again; run a few passes a frame and it settles. A pull at one end
  reaches every point at once, where springs pass it on one link a frame; this is what made his rope stop being soft.
- **Cloth is the same rope woven (11:00 to 11:30).** A grid of points, each tied to its four neighbours, moved by
  Verlet and held by the relaxation.

## Against ours

Ours (`unity/Assets/Boat/Scripts/Boats/`, `BoatPlan/`, their `CLAUDE.md`): the sail's forces are sums on a flat plate
(`Sail`); its cloth is drawn by `SailShape.Shape` on a 25 x 19 grid as a closed-form shape: bellied by how full it is,
folds when slack, a shiver of two travelling sines while it luffs, panels bulging between seams, the square sail held
off its mast aback; the boom adds a sine flutter while luffing (`BoatRig`). The sheets are `LineRenderer`s cleat to clew
(`BoatRig.Through`, bent only at a hand holding them); the painter and the anchor lines sag by a sine scaled by their
slack (`BoatGear`); the pennant is a rigid vane that droops in light air.

- **Ahead, the sail's set when drawing.** A full sail's shape is not a physics problem worth paying for: ours is
  designed (belly, panels, the square sail clear of its rigging, aback) and costs a few sums a point, can't blow up on a
  long frame, and comes out the same for every player (no state to keep in step over the network). A Verlet cloth would
  have to be held to that shape by many passes and would wander from what the forces say.
- **Level, the lines' sag at anchor.** A sine dip scaled by the slack reads as a hanging line from a distance, which is
  where the anchor line and a moored painter are mostly seen.
- **Behind, a luffing or let-go sail.** Ours shivers by sines over a fixed shape: it never feels the boat's roll or a
  gust's jerk, and its folds don't travel aft from the luff as a flogging sail's do. A Verlet cloth on the same grid,
  pinned at the mast and yard, would give that motion where it matters, only while the sail is slack; the drawing sail
  stays ours. Experiment #1134.
- **Behind, a let-go sheet and a slack line.** A sheet nobody holds is still drawn taut from cleat to clew; a real one
  streams, swings with the roll and trails over the side. A painter with slack sags by a sine and passes through the
  water. A short Verlet rope (12 to 16 points, pinned where ours is drawn, the deck and the sea's height as floors) would
  fix the look without touching the forces. Experiment #1135.
- **Not for us, simulated rigging under load.** Shrouds and stays as ropes would cost and could fight the hull's
  physics; ours are fixed lines on a mast that breaks by sums (`MastBroken`), which is enough for play.

## Experiments

- #1134: would a luffing or let-go sail drawn as a small Verlet cloth flog and swing with the roll like a real one,
  where now its shiver is sums of sines over a fixed shape? (outside Unity, M)
- #1135: would the boats' lines drawn as short Verlet ropes hang, swing with the roll and lie in the water, where now a
  let-go sheet is a straight line and the painter a sine sag? (in Unity, S)
