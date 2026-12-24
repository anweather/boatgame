# The brief to copy

Fill the places in <angle brackets>, name the newest branch that has the kit bench and the example to beat, and send it to one worker for one
place. Several at once do well, each its own place and branch. This is the text that made the town in the caps and the stilt city
(2026-12-22), with their own words taken out.

---

Build one quarter of <THE PLACE> fresh, and picture it as a person arriving there sees it (anweather/boatgame).

Why. The user is not attached to how the great cities look today ("we can start over if it's faster") and wants one quarter made right on one ground before any whole city. The villages and the fjord town made that way are the bar: meet it or beat it. Node needs NODE_USE_ENV_PROXY=1 NODE_EXTRA_CA_CERTS=/root/.ccr/ca-bundle.crt to reach GitHub.

Read first: docs/design/cities/<place>/ (the whole guide is the word on what this place is), docs/design/cities/README.md (what a main road is for), docs/design/studies/city-from-ground/README.md (the ground decides the city), docs/design/research_notes/town-design-five-ingredients.md; then the branch origin/feature/quarter-cap, the bar to meet: its log, docs/design/studies/city-from-ground/quarters/cap/ (its study and every picture; look at them all at full size), how its plan, its recipes, its grown skins and the kit bench's "scene" with lamps, shade and sky work; .claude/skills/city-kind/SKILL.md, Scripts/Kit/CLAUDE.md, tools/kit-bench/README.md, CLAUDE.md, docs/design/GLOSSARY.md.

The quarter: <WHAT IS IN IT: the landing, the way in, the market or its like, where people live, the great building or the first sight of it. Say what the user has already ruled about it>

1. The ground: one hand-shaped height map for this quarter, by the test grounds' way, with the slopes, water and stone the guide gives the place. No seed.
2. The plan on it, 25 to 45 buildings, by the one settlement plan (D56): name its five (path, edge, district, node, landmark). Hold it to every line of .claude/skills/make-a-place/town.md (streets and flow, quarters, markets and squares, a children's green in each quarter, fresh water near every home, the works, lamps, the edge), with its key map, its flow map and its table. Every street has a reason and leads somewhere; widths differ; nothing ends at a cliff; steps, walls, posts or decks join each building to the ground it stands on; every door is walked to from the quay.
3. The kinds, four to six, one at a time, each its own recipe from this city's own materials and forms, entered by a real door, checked line by line against the guide, pictured with its variations before it is laid in the quarter. Nothing that could stand in another city.
4. Life: what these people make, dry, mend, sell and leave lying; boats at the landing (still things); lamps; wear where feet go; something overhead in the narrow ways. Placed by plain rules, nothing in a doorway or across a way.
5. The pictures, at a person's eye height, 1600 wide, at noon and in a low sun: from a boat 300 m out; on the landing; the market or its like; the narrowest lane; where a family lives; the great building or the first sight of it; and out over it all from the highest place one can walk to; and from inside: a home from its door and from its bed or hearth, its upper room reached by a real stair, a workshop, the great building's hall. Each home is furnished by who lives in it, no two alike. Look at each at full size, write down what is wrong in it, mend, and take the whole set again: at least four rounds, more while each gains. <WHAT ONLY THIS PLACE HAS, and the one or two extra pictures that show it: its tide, its dusk, its height, its movement>

What makes such a place good, learned the hard way: an outline from the sea that could be no other city; no rows of equal houses; big shapes first, then a few middle ones, then small things in clusters, not spread evenly; two or three colours that belong to the place and one that is rare; places to be sheltered in and places to look out from; a look round each corner that pulls you on.

Leave the old cities' code (CityLayouts, CityThemes, the City/*Kit.cs) as it is; yours stands beside it. Branch feature/quarter-<place>, cut from origin/feature/home-village-made (it has the newest bench: sky, haze, lamps, shade, mirrored water), pushed in parts; the study in docs/design/studies/city-from-ground/quarters/<place>/. Never end your turn while anything still runs: run tests in the foreground, a class at a time, for a worker that ends its turn to wait is never woken again. Never merge, never push develop or main. No Unity is here; install .NET 8 with dotnet-install.sh if dotnet is missing. Never run a tool with --help. No comments in code but one at the top of a file. Prove with dotnet test on what you touch and node tools/work/lint.mjs (ends "no errors").

Report in your last commit's message, plain words: what a sailor sees coming in and walking up; the two pictures the user should see first; what is weak; the counts of triangles whole and plain; what in the guide you would change, for the user to decide; what a builder with Unity does next. End every commit message with:
Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>

