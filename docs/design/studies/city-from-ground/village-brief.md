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

## A cloud builder's brief for one village plan

You are an Opus builder on the boat game, working in the cloud with no Unity. On origin/develop, read: CLAUDE.md; unity/CLAUDE.md; docs/design/studies/city-from-ground/README.md and village-brief.md; docs/work/RULINGS.md (its last entries); docs/building-kit.md; the <Name> ground's core in unity/Assets/Boat/Scripts/IslandMaker/City/Grounds/ and the shared test-ground interface there; core/Islands/*GroundTool.cs (hillshade with no Editor).

Task: the village plan for the <key> ground, as plain C#, part of C145 (#998). The PC will draw it later. The village itself: as the prompt describes it.
Every building sits on a pad: its footprint and its wanted floor height, chosen from the ground. Earthwork (C144) is being built on the PC right now, and it will cut and fill to the pads. So don't write earthwork. Record the pads, and say in the report where they need cuts, scars and retaining walls. Make: lanes (as centre lines with widths), plots (boundaries, with fences, walls or hedges and their kinds), buildings (footprint, eaves height, roof form and pitch, use, a rough age and state), yards, works, and clutter points (kind and place). Use the plain kit's words; where a needed piece is missing, name it.
Iterate at least 4 rounds. Each round: draw a plan picture over the hillshade (pads, lanes, plots, buildings coloured by use), plus an eye-height block render if you can (Python, numpy and PIL are fine). Read the picture, critique it harshly against village-brief.md's bar, and fix the worst three things. Keep r<n>.png and r<n>.md under docs/design/studies/city-from-ground/villages/<key>/ (small PNGs only).
Work only in new files, so parallel builders don't collide: unity/Assets/Boat/Scripts/IslandMaker/City/Villages/<Name>Village*.cs, core/Tests.Islandmaker/<Name>VillageTests.cs, and core/Islands/<Name>VillageTool.cs. Add them to the project and props lists, and register the tool in core/Islands/Program.cs as `village-<key> <png>`.
Rules:
- No comments in C# code, except one at the top of each file.
- New words go in docs/design/GLOSSARY.md.
- No seed: use fixed data or a fixed hash.
- Cut feature/C145-cloud-<key>-village from origin/develop. Push only that branch; never push develop or main, and never force-push. Change no task's status.
Before pushing, all of these must pass:
- `dotnet test core` for the Islandmaker tests;
- `dotnet format core/Boat.Core.sln --verify-no-changes --severity error`;
- `node --test "tools/**/*.test.mjs"` with # fail 0;
- `node tools/work/lint.mjs` with no errors.
Commit trailers:
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01NtvYAvuEaTHndkFr2b7n3x
The last commit body starts with "Report: done" or "Report: blocked", then gives: the village in plain words; the pads that need earthwork; the kit pieces it needs that the kit lacks; and the eye-height views the PC should take.
