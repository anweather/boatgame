# B207. Sand that looks like sand: the wash's ridges on the beach

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **The user, 2026-11-21**

## Goal

The user: "The water coming up the sand looks good, but the sand itself doesn't look like sand." A beach the sea runs
up is drawn by it: subtle ridges and lines lying along the beach, parallel to the water's edge, where each wash
stopped and dropped its sand and its bits; a low step (the berm) at the top of the wash; small ripple marks in the
wet sand below. The sea does not have to move sand; the ground's look should show that it has.

## Build

1. In the beach's ground look, from the distance to the water's edge the wash already uses: faint ridges along the
   shore, a few cm high in the shading (normals, not geometry), broken and wandering by fixed noise (D2), denser
   and sharper low on the beach, softer and wider up the dry sand; the berm a soft step at the highest wash.
2. Grain: the fine speckle of sand up close (many tiny lights and darks), fading out at distance so it never
   shimmers.
3. Ripple marks in the wet sand below the wash line, short-crested, across the slope.
4. The forest island's black sand gets the same, in its own colours.

## Done when

- Pictures of the home beach and the forest cove from standing height and from the hill, before and after, in
  fair light and low sun.
- The four frame-rate views within 7%.
- The check layers the change touches.
