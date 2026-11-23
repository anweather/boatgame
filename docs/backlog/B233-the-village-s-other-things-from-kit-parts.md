# B233. The village's other built things are made of the kit's parts

**Size:** M · **Milestone:** M1 · **Needs:** B232 · **The user's audit, 2026-11-21**

## Goal

The same audit: these take the kit's materials (or will after B232) but are still built from Unity's bare
cylinders, cubes and spheres, not the kit's parts (post, beam, lashing, plank, decking, pitch, wall panel, footing):

- the **flax rack** (`FlaxRack`: bare poles),
- the **loom** and its hearth (`Loom`: a cube of cloth, poles, sphere stones),
- the **village's new mast** (`VillageMast`),
- the **torches** and their holders (`Torch`),
- the **shrine** on the hill (`Shrine`: its own shell material too),
- the **hut walls** (`Village.Round`: a bare cylinder of woven mat) and the **doorway** (a dark cube on the wall),
- the **mould's tub** (`LooseThings`).

## Build

1. Each made from kit parts: poles as kit posts with lashings where they cross; the loom's frame of posts and beams,
   its cloth a kit panel; the hearth's stones as the kit's stone footing; the hut wall as woven panels round posts,
   the doorway a real gap framed by posts (inside or not is a separate question for the user); the shrine of kit
   stone and wood, its shells a kit look.
2. Parts the kit lacks (a carved tub, a stone setting) added to the kit, written in unity/docs/building-kit.md.
3. The forest island's old shrine (B154) is built from the kit from the start, in the forest palette.

## Done when

- Pictures of each before and after; tools/kit.mjs lists no bare primitive in a built thing.
- The check layers the change touches; frame rate within 7%.
