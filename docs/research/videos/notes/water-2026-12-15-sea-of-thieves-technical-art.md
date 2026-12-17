# Water: "The Technical Art of Sea of Thieves" (Rare, SIGGRAPH 2018)

- **Link:** https://youtu.be/y9BOz2dFZzs (the talk's page: https://history.siggraph.org/learning/the-technical-art-of-sea-of-thieves/)
- **Channel:** iamarugin (844 followers), a re-upload of Rare's tech-art team's own SIGGRAPH 2018 talk.
- **Numbers:** 58,298 views, 1,991 likes (3.4%), 27 comments; 41:11; uploaded 2023-03-23.
- **Why this one:** the first water note (Acerola's FFT ocean) named it as left for a later run; a studio's own talk
  on the sea game nearest ours, high for a talk (the Far Cry 5 water talk on GDC's own channel has 56k and 1.9% likes,
  and is mostly rivers and lakes). Searches: "ocean foam whitecaps shader", "Sea of Thieves water rendering", "boat
  wake shader game", "shoreline waves shader". Its water part is the first 15 minutes; the rest (clouds, ropes,
  tentacles, lightning) is noted briefly for the other themes.
- **Tags:** foam-and-spray, wakes, sea-light, water-aboard

## What it teaches

- **Realistic water under a stylised world (5:10 to 6:25).** They tried simplifying the sea's shape and highlights
  to fit the art and it looked worse; they kept the Tessendorf FFT sea's detail and stylised only the foam, and
  pushed the light through the waves past realistic.
- **Light through the waves' sides (6:25 to 6:50).** The FFT's sideways push marks where the sides of the waves
  are; a dot of the light and the view there gives the scatter.
- **Foam from the fold, blurred frame by frame (6:50 to 8:15).** Foam is laid where the surface folds on itself
  (the Jacobian below a bias, lower in a storm), into a square that tiles the sea, then the square is blurred a
  little each frame, so crests stay sharp and the foam spreads and dies. Two painted foam textures: a fine one at the
  crest, a coarse one as it fades. The same crests throw particles.
- **Cost (8:26 to 9:05).** The sea is the dearest thing they draw: about 8 ms of a 20 ms frame when the screen is all
  water, on the Xbox One; the surface's pixels are most of it.
- **Water on the deck (9:08 to 11:45).** A leaky deck, so volume needn't be kept: a 512 x 1024 height field of the
  deck with the gaps between the planks, two passes of a shallow-water step (outflow to lower neighbours, biased by
  the deck's tilt so the water rolls with the ship; then inflow), drained a little each step, with a wetness channel
  that dries slower. The deck's material blends to the water's normal, gloss and colour by depth. Fed by sensors on
  the bow when she ploughs into a wave. 0.2 ms a ship, one ship at a time.
- **Foam where the water meets things (11:47 to 14:40).** Draw the water into a square round the player; for each
  texel compare its distance from the camera with the scene's depth there: where a solid is within a hair of the
  water, write foam. Blend with the frame before, carry it along a flow, blur it: foam that flows off piles,
  waterfalls' rocks and islands, and trails behind anything moving through the water. Under 0.1 ms.
- **Other themes, briefly.** Clouds (14:42 to 26:00): meshes lit per vertex, drawn to a quarter-size target,
  blurred by depth, warped by a noise cube map, composited on a quad 500 m out; storms carry two cylinders of rain
  sheet with a hole punched toward the sun. Ropes as hanging chains solved per vertex in the shader (26:05 to 34:25).
  Lightning as an L-system thresholded along its length (38:10).

## Against ours

- **Level: the foam from the fold.** `SeaFoam.compute` lays foam where the surface folds, keeps it in a square round
  the view and spreads it to its neighbours each step (`spread`), as their blur does; our fresh foam drawn bright
  then thinning to lace (F54) is their fine-then-coarse textures by other means.
- **Ahead: what the foam does after.** Ours is drawn into streaks along the wind (`FoamStreaks.hlsl`), drifts down
  the wind, is laid only on the waves the mesh draws (B193), and turns from near bubbles to soft cover far off (B136);
  theirs is a blur and two textures. Our whitecaps also rise with the wind as measured (B218).
- **Level: light through the waves.** `Sea.shader` sends the sun through a crest's thin top and through a steep
  storm face, coloured by the water crossed; theirs is a cheaper dot product on the sides of the waves.
- **Level: foam behind moving things.** `Wake` draws hulls, oar blades, the swimmer and splashes into a square round
  the view, with ripples (a wave equation) as well as a trail and a burst of foam; theirs has no ripples.
- **Behind: foam where the sea meets something still.** Nothing still in the water lays foam: `Wake` takes only
  moving bodies, the surf only the island in hand's bed, and `SeaNear.hlsl` reads the scene's depth only to see
  through the water. A dock's piles or a rock off a shore stand in the swell with a clean edge and a wet sleeve.
  Experiment #1131.
- **Behind: water on the deck, seen.** Our `Bilge` is better physics (the water is mass, runs to the low side,
  swamps her) but it is drawn as a level surface below deck, and a sea coming aboard is a burst of spray
  (`Spray.Awash`); no water runs across a deck. Experiment #1132.
- **Not for us: the FFT sea and the one tiling square.** Our sea is a sum of waves asked anywhere as one function
  (D3), which the boats and every machine share; the first water note and #1102/#1103 settled that.
- **Not for us (other themes): the clouds' blurred meshes.** Our clouds are marched through the air
  (`unity/docs/sky-and-light.md`), with rain shafts under storms; the sun-side hole in the rain sheets is a nice
  touch, but our sun already breaks through a gap toward it (B138).

## Experiments

- #1131: foam where the sea meets a pile, a rock or a still hull, laid from the scene's depth in the wake's square.
- #1132: water that comes over the deck running across it as she rolls, draining and leaving the planks wet.
