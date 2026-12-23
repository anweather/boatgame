# The giant landing: where a sailor steps onto the sleeping giant

A beast asleep in the sea, its head to the west, its tail curled round to the south, one arm stretched out in the lee of its jaw. The
sailor ties up beside the hand, walks up the arm between two great ropes to the shoulder, and from there along the girths, down into the
nape where the market is, and up the neck to the brow house. 39 buildings, 22 stalls, 12 boats, 35 ropes (5.5 km of them). No seed: every
choice is written in `GiantLanding.cs` or is a fixed hash of a place.

`plan.png`: the quarter from above, 0.25 m a pixel, north up, a dark line every 2 m up. Girth houses pale, flank huts green, the inn yellow,
the store brown, the well blue, the brow house red, a white dot at each door's step; ways pale, the Fold orange; ropes gold; stalls purple;
boats white. `whole-giant.png`: the whole beast.

## The pictures

At a person's eye height, 1600 wide, drawn by the kit bench with no Unity: `from-the-sea` (300 m off the head), `landing`, `the-arm`, `market`,
`the-fold` (the narrowest lane), `family` (the Lap), `brow-house` (from the climb), `from-the-watch` (the highest place one can walk to),
`girth-close` and `hide-close` (the ground close, with a house's lashings), each `-noon` and `-low`; `-dusk` for the sea, the landing, the
market and the Fold.

## The five

- **Paths, in order.** The Pontoon (5 m wide, the only straight line) and its gangway. **The Arm** (4.6 m between two ropes as thick as a
  thigh, poles laid across like a ladder), 135 m from the hand to the shoulder, steepest 1 in 3.5. The **girths** (3.8 m, the same ladder),
  five of them down the flank from the **Spine Walk** (4 m, bare worn hide along the top). **Nape Way** (4.2 m) down to the market, the
  **Brow Climb** (3 m, rungs and knotted hand lines) up the neck. The **High Ledge** (2.5 m) and **Low Ledge** (2 m) along the flank, with one
  small rope. The **Fold** (1.6 m), down in a wrinkle of the neck.
- **Edges.** The barnacle shore; the great ropes, which one crosses only by boards; the lips of the Fold; the line where bare hide turns to weed;
  the folds of the neck, past which nobody builds but the watch.
- **Districts.** The hand (boats, fish lines, the store, the inn). The girths (houses in rows, facing each other over the ladder). The Fold
  (the poor: huts on tall posts, washing overhead). The nape (the market). The brow (bare hide, the one hall).
- **Nodes.** The Palm, where the gangway, the Finger Path and the Arm meet; the shoulder, where the Arm, the first girth, Nape Way and the High Ledge
  meet between two knots as high as a man and a half; the market round the blowhole; the forecourt with its drum.
- **Landmarks.** The shut eye and, over it, the brow house with its open one; the spout-guard, like a flower of scales; the two great knots; the
  tail's fin across the water.

## Why each way is there

The Arm is the way up from the boats. Each girth holds its houses; the Spine Walk joins their heads, the High Ledge their middles and the Low Ledge the
first four lower down, so nobody climbs to the top to call next door. Nape Way and the Spine Walk both come down to the market. The Fold is the short way
from the Arm to the market, sheltered from the wind. The Finger Path goes to the boats drawn up between the fingers. The Watch runs along the brow's edge
to a place over the eye.

## The ground

`GiantLandingGround`: a 600 m square of sea holding one beast about 530 m from its nose to the bend of its tail, laid limb by limb as the test grounds are shaped
by hand: a flat snout, a steep cheek, the brow at 37 m, the nape at 18 m, the shoulder at 28 m, the back's knobs, five fingers. Nothing is cut or
levelled (a test holds it): every house stands on posts, each on a pad of barnacle crust, its floor clear of the hide.

## What checks it

`core/Tests.Islandmaker/GiantLandingTests.cs`: nothing overlaps, stands in a way or over a great rope; no pad is levelled and every foot reaches the hide; every
house has a rope within reach and its four lashings; every door and way is walked to from the pontoon; no way in the water or off a cliff; the brow highest,
and the quay seen from the Watch; nothing left lying in a way or doorway; every room entered by a real door and clear; the same twice; triangles counted.

## Rounds

1. **The beast.** A low hump that could be any hill. The snout drawn out, the cheek made steep, the brow raised, a shut eye, a mouth and a fin.
2. **First houses.** Weed walls nearly black; roofs like camouflage; pads like crabs with eyes; the ear inside out; ladders hanging in the air; the
   market in a pit. All mended; the ropes laid in three strands that run on without a seam.
3. **The way up.** The climb to the brow was a wall: a tendon of the neck now carries it at 1 in 2.6. Rails on the Watch; the goats redrawn (they were tapirs).
4. **Life and light.** The market opened toward the sailor who walks in, a rope round it and garlands to the well; bundles set down on the hide; the haze
   thinned so the face reads in a low sun.
5. **The last set.** The huts' walls closed under their mats; every picture taken again.

## What is weak

- **It is dear:** 3.83 million triangles whole, 1.23 million plain. The bar is 150,000 for a settlement (D53).
- **From the sea the houses are small:** the face carries the arrival, the town is a scatter of pale shells beside it.
- **The eight flank huts are one form** with small differences; they want a second.
- **Rooms are bare:** a hammock and a bundle each, two rows of hammocks in the hall. No picture is taken from inside.
- The two huts on the Fold's upper lip have ladders of over 4 m; the pictures are the better for it, the widow might not be.
- The breath, the spout and the giant's hour are not shown: the pictures are still.
- Beyond the last girth the back is bare ropes, goats and thicket: the rest of the city would stand there.
- The thickets, the grass and the sea are the bench's stand-ins.
