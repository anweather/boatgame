# The brief for a cloud builder making a biome test ground's core (the curator, 2026-12-09)

You are an Opus builder on the boat game, working in the cloud with no Unity. Task: the core of the biome test ground (part of C143, issue #996), as plain C#. A PC builder will later draw it in Unity.

Read first:
- CLAUDE.md and unity/CLAUDE.md;
- docs/design/studies/city-from-ground/README.md;
- docs/work/RULINGS.md, the entries "cities from the ground up" and "Grounds overnight";
- the river valley's core, which is your model: unity/Assets/Boat/Scripts/IslandMaker/City/TestGround.cs, TestGroundScatter.cs and TestGroundLight.cs; core/Islands/TestGroundTool.cs (a hillshade PNG with no Editor); core/Tests.Islandmaker/TestGround*Tests.cs.

Build: a 400 m square of ground for this biome. It has:
- heights;
- what covers each point (grass, earth, rock, scree, sand, shingle, moss, snow, mud or water, as the biome needs);
- scatter (stones, tussocks, plants; trees only where the biome has them, as points with a kind and size).
It is shaped by real processes, with erosion where it fits. All variation comes from a fixed hash of the place, never a seed. It needs one usable site for a small quarter: about 24 m or more of near-flat ground by water or a route.
The bar: from eye height and from above it should read as a real place in this biome, with nothing made by a program: no regular spacing, stripes or grid, and landforms that have causes. Scale must read right against a 1.8 m person.
The biome itself: as the prompt describes it.

Work only in new files, so that parallel builders don't collide:
- unity/Assets/Boat/Scripts/IslandMaker/City/Grounds/<Name>Ground.cs (and its Scatter file);
- core/Tests.Islandmaker/<Name>GroundTests.cs;
- core/Islands/<Name>GroundTool.cs.
Add the files to the project and props lists, and register the tool in core/Islands/Program.cs as `ground-<key> <png>`.
Iterate: render your hillshade, plus an eye-height render if you can make one (Python, numpy and PIL are fine, from a script under tools/measure/city/). Look at it with the Read tool, critique it harshly, fix it, and repeat. Do at least 4 rounds. Keep each round's PNG and critique under docs/design/studies/city-from-ground/grounds/<key>/ (r<n>.png, r<n>.md, small PNGs only).
Rules:
- No comments in C# code, except one at the top of each file.
- New words go in docs/design/GLOSSARY.md.
- Cut feature/C143-cloud-<key> from origin/develop. Push that branch only; never push develop or main, and never force-push. Change no task's status.
Before pushing, all of these must pass:
- `dotnet test core` for the Islandmaker tests;
- `dotnet format core/Boat.Core.sln --verify-no-changes --severity error`;
- `node --test "tools/**/*.test.mjs"` with # fail 0;
- `node tools/work/lint.mjs` with no errors.
Commit trailers:
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01NtvYAvuEaTHndkFr2b7n3x
The last commit body starts with "Report: done" or "Report: blocked", then gives: the landforms made; the quarter's site; the final critique; and what the PC needs to draw it (the kinds of cover and scatter, the water level, and any new look it needs).
