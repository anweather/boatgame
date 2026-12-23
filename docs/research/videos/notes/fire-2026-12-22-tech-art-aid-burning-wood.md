# UE5: Burning Wood Material (Tech Art Aid)

- **Link:** https://youtu.be/3pqqAWX7zlQ
- **Channel:** Tech Art Aid (29,400 followers), a technical artist's channel of shader and material tutorials, each with
  its result on screen. This one is an edited live stream.
- **Numbers:** 30,429 views, 925 likes (3.0%), 41 comments, 34:37, uploaded 2021-08-01.
- **Why it was picked:** fire had five notes: flames (Shader Sauce), smoke's light and embers (inFAMOUS), spreading
  (a fire chief), fire at sea (fireships) and how smoke moves (Sebastian Lague). None had read how a *burning surface*
  looks: wood that glows, chars and burns through, which is most of what a crew sees of a ship's fire. This is the
  best-liked tutorial on it found, with its result on screen, and no note has read this channel before. Rejected:
  Red Giraffe's "How I made a FIRE simulation" (12k views, 2.3% likes, a 6-minute devlog of a grid fire, ground our
  spreading note already covers); the PAX West talk on systemic fire (1k views); GreenBugGames' "Burned Wood (Unity)"
  (884 views); NW Primate's charred wood (real woodworking, not drawing); and torch-flicker tutorials (our firelight
  is already compared). The tag `char-and-glow` is new, added to the fire area by this note: no tag named the look of
  burning and burnt surfaces.
- **Tags:** char-and-glow, burning

## What it teaches

- **Heat painted, colour from temperature** (3:15 to 7:40). The heat on the wood is one number a vertex (painted by
  hand for the test; later from a texture or a simulation). It is multiplied by a top temperature (4,000 K, then
  tuned down to 2,500 to 3,000 K for a richer colour) and put through a blackbody function, which gives the glow's
  colour and brightness together: deep dark red, orange, yellow, near white. The heat is squared first so that the
  hottest spots stay rare, "light isn't linear" (6:20).
- **Hotter in the crevices** (7:40 to 13:20). The wood's height map, inverted and remapped, multiplies the heat, so
  the hollows glow first and hardest and the ridges only once the heat is high: "a dynamic cavity map". The remap
  is tuned so the highest ridges never glow and the lowest tenth are at full heat.
- **Partly hot wood turns to char** (13:30). Below glowing, the heat still darkens the base colour toward charcoal, so
  the edge of the fire reads as char before glow.
- **The heat stirs** (14:30 to 30:00). A blurry noise texture, laid on the wood from three sides by its position (not
  its UVs, which would run in different directions on each piece and show seams), drifts upward over time with a
  little sideways drift to hide that it is not true 3D noise. It changes the heat by up to a few tenths, blended so
  that the black, unheated parts stay black (a "height lerp", 24:50). At the end the noise is moved into the
  object's own frame so the glow moves with the object instead of sliding over it (32:30).
- **Heat that spreads along the surface** (0:52, 14:00). An earlier version of the same material spread heat from
  movable points through the scene, "without any fuel concept or burning out", and the author found working it out on
  the graphics card too costly in effort.

## Against ours

Ours: the ship's and huts' wood is drawn by the building kit's material, which reads the patches' 3D texture
(`unity/Assets/Boat/Scripts/Materials/Shaders/KitPatches.hlsl`, written by `Boats/PatchesShown.cs`); the village fire's
logs and coals by `Land/Shaders/Coals.shader`; the valley isle's burnt ground by `World/Shaders/ValleyCells.hlsl`.

- **Ahead: heat that spreads, burns out and harms.** The video's spreading had no fuel and no end, and was dropped. Ours
  passes heat patch to patch by each material's rate (twice as much upward), dries damp off first, burns each patch for
  its time and leaves it burnt through, the same on every machine (`Patches/Patches.cs`), and the burnt-through patch
  is drawn as a ragged charred hole or cut away.
- **Ahead: burnt ground ages.** The valley's burnt ground goes from black stubble with embers behind the front to grey
  ash drifts and bare earth over a minute, with singed tufts left standing; the video's wood has no after.
- **Level: char before glow.** Ours darkens a patch to scorched brown, then charred black, with a ragged char line, as
  its burnt share rises, before and around the glow; the video does the same with one lerp.
- **Level: the village's logs.** `Coals.shader` glows its logs and coals through the fire's ramp by their heat, in their
  cracks, breathing slowly, as the video does.
- **Behind: a burning plank glows one colour.** The patches' simulation keeps each patch's heat, but the picture is sent
  only none, glowing or burning, and the shader turns that into one fixed orange (`KitFlame`). A patch just caught and
  one about to burn through look the same; the video's glow runs from dull red to yellow with the heat, which would
  show a crew the fire's edge and heart at a glance.
- **Behind: the glow ignores the wood.** Our glowing cracks are a world noise that knows no plank; the video's heat is
  strongest in the hollows and seams and reaches the faces last. Our kit already knows where its planks' seams lie
  (`KitPlankCourse`).
- **Level: the stir.** Ours moves the hot spots slowly upward too, but in the world's frame, so on a sailing ship they
  slide over the planks; the video's last step (the object's own frame) is the fix.
- **Not for us: painting heat by hand.** Vertex painting is a test tool; our heat comes from the simulation.

## Experiments

- **#1540**: would a burning plank's glow coloured by its heat (dull red catching, orange-yellow at its height, dull red
  as it burns through), brightest in the seams, stirred in the ship's own frame, show a crew how far each part of a
  ship's fire has gone? (Tags: char-and-glow, burning.)
