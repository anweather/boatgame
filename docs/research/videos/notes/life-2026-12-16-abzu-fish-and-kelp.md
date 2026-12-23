# Creating the Art of ABZU

- **Link:** https://youtu.be/l9NX06mvp2E
- **Channel:** GDC (Matt Nava, art director, Giant Squid; before that Flower and Journey), 555k followers
- **Numbers:** 93,350 views, 3,874 likes (4.2%), 86 comments, 27 min, uploaded 2017-09-22
- **Why picked:** the curator asked for a different question from the first life note (plants in the wind): fish,
  schooling and creatures. A studio's own talk on a game whose whole world is schools of fish (10,000 on screen, 200
  kinds, no animator on the team), with a high like rate for a GDC talk. The other candidates were tutorials or
  essays: Sebastian Lague's boids (1.7M, a coding tutorial, nearer to what we have), t3ssel8r's procedural
  animation (3.2M, springs for characters), the Rain World animation talk (431k, 2D creatures), Subnautica's biology
  essays (Curious Archive, about the fiction, not how it is made); the searches for seabirds at sea found only
  children's and history clips.
- **Tags:** underwater, fish-motion, fish-schools, birds, reef-life

## What it teaches

- **Thousands of fish as instanced meshes, not skeletons (2:30 to 4:40).** A skinned fish needs 60 to 100 joints; with
  10,000 fish that was 30 on screen. They drew every fish as an instanced static mesh with a few numbers each, and
  moved its points in the shader.
- **A swim cycle from three motions (4:40 to 7:10).** A sine side to side, a yaw about the pivot, and a roll and a yaw
  that travel along the spine, offset in time; the travelling ones masked to the back half of the fish. One number
  drives it all, and they drive it by the fish's **acceleration, not its speed**: the tail flicks while it speeds up
  and the fish coasts after, which is how real fish swim. Every fish has its own timing.
- **Bites and small creatures from blend shapes played in a row (7:40 to 9:45).** A bite is open, push forward,
  close, pull back, squashed and stretched so it reads when the fish is small on screen. A crab's walk (four poses)
  and a bird's wing beat (eight) the same way, the poses made on a full rig and baked.
- **The body curls into a turn (9:49 to 11:40).** Without it a shark in a tight turn "spins around like a board". Four
  curled poses blended by the turn's direction, with a corrective pose so a diagonal turn doesn't double the bend.
- **Kelp on the same instancing, driven by ropes (11:50 to 13:10).** 350,000 leaves, each on a simple rope simulation
  hung on a longer rope for the stalk, so every leaf moves with the surge and parts round the diver and big creatures.
- **Terrain from moved, scaled and turned height patches (13:16 to 16:10)**, and colour laid with movable stamps, so
  level design never switches to painting.
- **Fog that leaves silhouettes (16:20 to 18:20).** Plain linear fog with its far distance and fall-off stored in 8 m
  cells; in a "silhouette range" before full fog the lights are dimmed, so far shapes show as dark outlines past where
  you could see their colour. "Portal cards" (a plane that fades by depth near geometry) brighten a doorway or ridge to
  lead the player. Caustics are a scrolling light texture (23:20).
- **Schooling (21:50 to 23:05, in the questions).** Each fish knows the fish near it (sorted in space, and moved in
  memory so near fish sit near each other), and only aligns, avoids or chases; the spiralling schools emerge, "and
  this is kind of how fish actually swim".

## Against ours

- **Level: fish drawn many at once with a shader swim.** `Fish.cs` draws each kind with `DrawMeshInstanced`, each fish
  its own beat and strength (`_FishSwim`), and `Fish.shader` runs a wave from nose to tail, bigger toward the tail
  (`FishShape` stores how far back each point is). The same idea as ABZU's, with fewer motions (no yaw about the
  pivot, no roll).
- **Level: birds' wings.** `Bird.shader` beats a wave out along the wing, shallow in a glide and folded in a dive, and
  `Birds.cs` banks a bird into its turns; ABZU baked eight poses for the same end.
- **Ahead: what a school does is the world's, and a sign.** Where each school and pack is, and when a pack strikes, is
  pure arithmetic from the seed and the clock (`Shoal`), the same on every machine, and it feeds the signs a crew reads
  (`FishSigns`: birds working, boiling water) and the line's bite (`FishingLine`). ABZU's ecosystem is for looks.
- **Behind: the tail is driven by speed, and turns are stiff.** Our beat runs at `5 + 9 * speed / cruise`, so a fish
  wags steadily and never glides; it faces its velocity, so a bolt or a turn swings it round straight. ABZU's
  acceleration-driven flick-and-coast and the curl into turns are what make its fish read alive up close, and our
  swimmer meets schools at arm's length. Experiment #1156.
- **Behind: the school's shape is set, not grown.** Ours pulls each fish to the school's middle and round it by a
  fixed circling term, keeps it apart only from five fixed partners (`(i + 7k) % n`, rarely its real neighbours), and
  has no matching of heading with the fish beside it; under a strike each fish flees alone, so the school opens. ABZU's
  fish steer by their true neighbours and the school streams and spirals on its own; real baitfish under attack ball
  up and are driven to the surface, which is the boiling water a crew watches for. Experiment #1157.
- **Behind, small: no bite.** A pack's strike shows only as speed; ABZU's exaggerated squash-and-stretch bite is
  what lets a strike read from far off. Not filed: try it after #1156 if a strike still doesn't read.
- **Behind, small: the reef doesn't part.** `Reef.shader` sways sea grass and weed by the surge, but nothing moves for
  the swimmer; ABZU's kelp parts round the diver. Not filed: our reef has no tall kelp, and short sea grass pushed by
  a swimmer is a small sight.
- **Not for this theme: under-water light.** We have no caustics on the bed (`Underwater.shader` gives the water's
  colour and the sun's shafts), and ABZU's silhouette range lets far shapes read past the fog. A question for the
  `water` or `light` runs, not filed here.
- **Not for us: terrain from placed patches, portal cards.** Our islands are made from numbers (`IslandMaker`), not
  laid by hand, and a hand-placed card to lead the eye is against a world where every sign comes from the world itself.

## Experiments

- #1156: would a fish's tail beating as it speeds up and resting as it coasts, and its body bending into turns, make
  our fish read as living fish? (S)
- #1157: would schools steered by their true neighbours, balling and rising when struck, read as a real school and a
  bait ball, and be a sign a crew could read? (M)
