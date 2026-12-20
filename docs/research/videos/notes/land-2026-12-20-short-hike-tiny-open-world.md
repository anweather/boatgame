# Crafting A Tiny Open World: A Short Hike Postmortem

- **Link:** https://youtu.be/ZW8gWgpptI8
- **Channel:** GDC Festival of Gaming (555k followers); the speaker is Adam Robinson-Yu, who made A Short Hike alone.
- **Numbers:** 525,900 views, 24,700 likes (4.7% of views, very high for a GDC talk), 469 comments, 31 min,
  2020-03-27.
- **Why picked:** land had the fewest notes (tied, first in the table's order). The four land notes read mountain
  shapes, Far Cry's cliffs and plants, coastal landforms and a flank collapse: all how an island looks, none how it
  plays on foot. This is the best-received land talk found, from a channel no land note has read, on one small island
  shaped to be walked, climbed and got lost on, by its maker. Also seen: Embark's landscape creation (Houdini, 31k),
  Ari Danesh's terrain generation (Houdini, 14k), Far Cry 4's virtual textures (29k), Journey's sand (81k, kept for a
  later land run on sand's look).
- **Tags:** walking-climbing, vantages, cliffs, ground-layers, island-outlines

## What it teaches

About half the talk is the studio side (scope, three monthly milestones, Twitter, the release); the land is
14:24 to 25:40 and the look 4:38 to 8:40.

- **A slope picks its own ground (12:19 to 12:50).** The terrain is painted by a triplanar shader that takes the
  ground's colour from its slope, so reshaping a valley never means repainting it; beaches and paths are painted
  over it by hand, with the blends made hard-edged to fit the style.
- **Sculpt for fun first, then plan the way (14:24 to 16:20).** The island was sculpted where it felt good to climb
  and glide, then a main path was drawn on it: a cabin, a town that teaches, a first cliff you pass only with a
  golden feather, then left or right up the mountain to one meeting point near the top, where seven feathers are
  needed. Short cuts up odd slopes were left in on purpose: following your own way is the fun.
- **Players swim off first (16:58 to 18:20).** Many players tested the edges by swimming straight out and round the
  back of the mountain, missing the teaching. He put islets out there, and a cave on the back side that draws the
  curious through and back to the start; those who ignore it come round anyway, "it's an island".
- **Gentle guidance, strongest last (18:30 to 19:44).** Curiosity (a cave, a landmark) first; a trail of coins;
  every path leads back to a main place; signs last, since few read them. And the goal is the top, so going up any
  incline is never wrong.
- **Natural gates (19:48 to 20:34).** No locked doors: every gate is a cliff too high for the feathers you have. A
  cliff says "come back later", and also "maybe there's another way along its edge", and the feather that gets you up
  it is plainly the key.
- **Silent repetition (20:42 to 22:27).** The first tool lay at five places round the start; take one and the rest
  vanish, so it is always found and feels found. A hint on climbing shows at the top only to those who haven't climbed.
- **Priming (22:27 to 23:38).** Players didn't learn to climb from being told; a climbers' club where others are seen
  climbing fixed it.
- **The last climb as a puzzle (23:38 to 25:40).** Feathers freeze near the top and thaw only at hot springs and
  fires, so the ascent is planned. The obvious route goes almost to the top and runs out of feathers, so you see the
  goal and work back. Feathers were made plentiful: hunting the island for one more hurt the pace.
- **The look (4:38 to 8:40).** Big pixels from a tiny render target; colours sampled from photos of the Canadian
  Shield; a mostly unlit shader with a stepped light ramp pushed toward white so the palette holds; fog to quiet the
  distance, then an edge line on far silhouettes, then a blue push in the shadows.

## Against ours

Ours: the land's paint (`unity/Assets/Boat/Scripts/Land/Shaders/Land.shader`, `GroundLayers`), walking
(`Play/Footing.cs`: any grade below 1.5 is walked, a 0.45 m ledge scrambled), the home island's hill path
(`HillPath`), views and their tells (D36, `IslandMaker/Sights.cs`, `Views.cs`), and `unity/docs/islands-and-land.md`.

- **Level (the ground by its slope):** our land shader already chooses turf, sand and bare rock from the slope and
  height, with the cover laid by `GroundLayers`; and ours needs no hand painting at all, the beaches and the worn path
  coming from the plan.
- **Ahead (curiosity that pulls you round):** the cave on the back side is one hand-placed lure; D36 makes it a rule
  on every island: each sight is seen from a reachable vantage or has a tell (a plume, birds, a sound) that reaches a
  trail or beach, and every vantage shows something out of reach, all from the seed.
- **Ahead (the edge is the game):** his players swimming off was a problem to patch; in ours the sea is where the game
  goes, and what you see from a summit is the next island.
- **Behind (an island laid out for the feet):** nothing measures how a made island plays on foot. Walking takes any
  grade below 1.5, so a made island may be one open slope, or cut apart by cliffs, and its uphill may end on a lower
  knoll (the home island's path finder got stuck short of a saddle on 16 of 50 seeds, B88). Experiment #1475
  measures it.
- **Behind (natural gates):** his cliffs are the island's structure: a wall you can see and come back to, with a way
  round its edge. Ours has no high ground held back by a band of cliff with a break to find; a made island's top is
  reached by walking at it. Experiment #1476 (no item key: a break is ground, a cliff a cliff).
- **Level (gentle guidance, no signs):** our home island's hill path leaves the village and winds to the shrine; a
  wild sight's trail hides it until the last stretch (D36). Signs and coin trails we don't use.
- **Not for us:** the feathers as a key that lets you past (a stamina meter by count is a number on the screen, and
  D7 has no ability unlocks; a held thing such as a rope would be the way, a separate idea); silent repetition by
  making the other copies vanish (a thing that disappears when another is taken breaks a world fixed by the seed, D2);
  big pixels, an unlit stepped ramp and edge lines on far silhouettes (our look is lit, not drawn; the far islands'
  outline problem, `island-outlines`, is their shape, #1274, not a line round them).

## Experiments

- #1475: on each made island, the land a walker reaches from its beaches, whether the top is among it, and where
  walking uphill ends (S, the core).
- #1476: a made island's high ground ringed by a cliff band with one or two breaks, each with a tell, timed in play
  (M, after #1475).
