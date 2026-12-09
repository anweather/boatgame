# The brief for a builder making a village on a test ground (the curator, 2026-12-09)

The user, 2026-12-09, on the seven test grounds: "the world looks really good here ... now let's shape the earth and create a village or part of a town in those areas." Read README.md beside this file first: the ground decides the village.

## The bar
A still from eye height reads as a real lived-in place that grew on this ground, with nothing that looks made by a program:
- Buildings sit on ground shaped for them. On a slope, a level pad is cut into the hill, which leaves a raw scar uphill; the fill below is held by a retaining wall. Terraces stack. Nothing floats and nothing is buried.
- Lanes follow the ground: along contours, along the water's curve, zig-zagging up steep slopes. There are few main roads, and they meet where it makes sense.
- Plots are uneven and fit the land. Fences, walls and hedges mark where my land starts.
- Who lives where: the poor are crowded near the works (boats, nets, a quarry); better houses stand apart on good ground.
- The works shape the ground: a slipway, boat sheds, net racks, a quarry face with spoil, terraced fields on hills.
- Lived in, not clean: things left out, wear, worn paths between doors, woodpiles, carts, barrels.
- A plain look: no city kind yet. Use the building kit's plain parts and the material library.
- No seed. Everything is fixed data or a fixed hash of the place.

## The parts
1. **Earthwork (C144):** a request is a footprint plus a wanted floor height. It returns the changed ground: a cut, a scar face, a fill, a retaining wall's line and height, and the stacking of terraces. It is plain C# with tests, and every ground and village uses it.
2. **A village plan per ground:** lanes, plots, buildings (footprint, height, roof, use), yards, fences and walls, works, and clutter points. It is plain C# with tests, and every building is set on an earthwork pad.
3. **Drawn in Unity (the PC only):** the earthwork in the ground's mesh and look, the buildings from the kit, the views and a walk film; then critique and iterate.

## Each round
Build, picture, critique the result harshly against the bar in writing, then fix the worst three things.
