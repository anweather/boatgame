# B223. The building kit: the village's materials and parts, reused by every structure

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **The user, 2026-11-21, on B222**

## Goal

The user: "Let's make sure we have a 'design system' here too where we can reuse these assets and themes for future
structures." Built things in the world (the dock, the huts, the canoe yard, the raft, the shrine, the hearth, and
what comes later) are made from one set of parts and materials, each island and people with its own theme, so a new
structure is put together from the kit and looks like it belongs.

Today each structure has its own materials (Dock boards, Planking, Dark wood, Reed wall, Hearth stone, Bark ...) and
its own shapes built in its own builder.

## Build

1. **Materials, one set:** a small list of looks a builder picks from: worn plank, fresh-cut plank, round log
   (bark on or off), lashing rope, thatch and reed, woven mat, stone (pale coral and dark basalt), sail cloth. Each
   one material (or one shader with its colours), its colours from the island's palette (as GroundPalette does for
   the ground), wet and dark below the tide line, aged by a fixed choice (D2).
2. **Parts, one set:** code builders for the shapes every structure reuses: a plank (length, width, wear), a
   decking of planks with gaps, a round post, a bearer, a lashing where two pieces cross, a thatched pitch, a woven
   wall panel, a stone footing. A structure is a recipe of parts.
3. **Themes:** the home village's (pale weathered wood, coral stone, palm thatch, coir rope) and the forest island's
   (dark wood, basalt, bark) as two palettes over the same parts; a later island adds a palette, not new parts.
4. **Moved onto it:** the dock (B222 builds its planks from the kit) and the village huts (the user, 2026-11-21:
   "Add the huts to the kit"), each looking as now or better, frame rate within 7%. The huts' thatch is layered
   grass with no solid edge: each course's lower edge frayed and uneven like real grass, strands of different
   lengths hanging past it, light showing through the fringe (the user: "make sure the layered grass roof doesn't
   have a solid edge and is kinda frayed like real grass"); it stirs in the wind as the trees do.
5. **Written down:** a topic file `unity/docs/building-kit.md` (the parts, the materials, the themes, how to make a
   new structure from them), its line in unity/CLAUDE.md's map, an ADR for "built things come from the kit", and the
   glossary's word for it (**building kit**) before it is used.

## Done when

- Pictures of the dock and the second structure, before and after, and one new small thing (a drying rack or a
  bench) put together only from the kit to show it.
- A test that every structure's materials come from the kit.
- The check layers the change touches.
