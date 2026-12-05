---
name: city-kind
description: Draw one kind of a great city's thing (a building type, a piece of furniture, a street's surface) from its kit recipe, check it against that city's design guide line by line, picture it with its variations, lay it in the city, and show the user before the next kind. Use whenever a builder works on how a city's buildings, furniture or streets look (C44, C45 and the nine cities after them). The user's rule, 2026-11-27: "follow the architecture guide for the city. Let's do one building at a time ... a dedicated scene per building type ... 4 variations of the common buildings ... We are gonna do this a lot."
---

# One kind of a city's thing at a time

The rule is `docs/work/RULINGS.md`, "How a city's buildings are drawn": the city's guide (`docs/design/cities/<city>/`)
wins over a recipe, and a difference is said. A kind is done, pictured and shown before the next one starts. Take the
kinds commonest first: the guide's architecture page gives each type's count on the city's seed (the bone city on seed
13: the rib house 222 of 328, the kelp hut 73, the rest one or two each); the city's scene counts the plan in play
(`CityScene.Instance.Plan.plots` by `type.kit`).

## A common type: four blueprints, each mirrored (the user, 2026-11-27, `docs/work/RULINGS.md`)

- **Four blueprints** that plainly differ in plan and outline: "two that are one storey and two that are two storey, or
  whatever the equivalent for that particular region of the world is". Find the city's equivalent in its
  `architecture.md` and say which lines each rests on; never invent a form the guide would not allow. If the guide gives
  fewer than four, say so and propose the lines it would need (the user decides). The bone city's rib house: low (two
  arches), tall (three, 3.6 m against 3 m), and each with or without its back room under two low ribs (the guide's
  "sometimes"). Its kelp hut: two forms (the user's answer), the single hut and a pair sharing one porch, by `KitBlueprints` as the rib house.
- **A blueprint is the variant's `tall` and `extra`** (`KitBlueprints`, `IslandMaker/City/`): `KitBlueprints.Fits` names
  each common type's rule for whether a blueprint fits a plot (the rib house's back room needs 8.4 m of depth inside its
  plot). The recipe must make each of the four plainly different from the street.
- **Each laid either hand:** eight. `KitMesh.Add(recipe, corner, turn, mirrored: true)` lays a recipe left for right.
  A symmetric house's mirror differs only where it is not symmetric (the rib house: its door's side): say so.
- **The seed's small differences on top** (the door's place, the roof's age, the courses, the width), so no two in a
  street look stamped.
- **A street picks** for each plot the seed's first blueprint and hand that fits it and that no neighbour of its type
  within `KitBlueprints.Beside` (12 m) has, where another fits (`KitBlueprints.Pick`; `CityBlocks.Recipe` in play).
- **Its sheet:** `kit.mjs ... --types "<type>" --blueprints`: the four and their mirrors side by side (`-blueprints`,
  `-blueprints-street`), then a street of twenty laid plot against plot as the city picks them (`-street20` from the
  quarter, `-street20-along` walking down it), the picks printed.

## A building is made to be entered (C59, the user: "let's do that now before we get too far on chalk buildings")

Every kind is entered, or says why not (`r.Shut("...")`: a store kept shut, a chimney, racks, a yard or a deck in the
open). Never a shell with a door painted on. A kind that is entered has, in its recipe:

- **A real doorway** a 1.9 m figure walks through (`KitRecipe.HeadRoom`): no dark `CityLooks.Opening` slab in it (a wall's
  opening box is taken out, the bone city's `EnterBy`), its frame in the city's stuff, and a **door leaf** of the
  city's stuff (C62, `KitLeaf`; the bone city's `BoneDoors`: baleen plates on a rib frame, a hut's rye mat, a store's
  driftwood planks), hung at one jamb by the city's kit (`InAFrame`, `InAWall`, `Store`) where the doorway is made:
  swinging inward, never over the street (out only under the building's own porch), folding back flat clear of all the
  recipe draws, its rest out of the room's walking space and the threshold, a pair of leaves where one will not fold
  (`KitLeaf.Choice`); its latch cord hung out on its street face while unlocked and a bar across outside when locked with
  nobody in; a store's always barred. When it is open, shut or locked is the people's days' (`CityDoors`, Talk).
- **A threshold** (`r.Threshold(lo, hi, face)`): the way from outside the door's face to the room, at least 0.45 m
  across and clear to the lintel; a door on the street side, along z.
- **Rooms** (`r.Room(lo, hi, walled)`): the floor a person's feet may stand on, a body's width (`KitRecipe.Body`, 0.3 m)
  in from every drawn thing up to a 1.9 m head, at least 0.6 m each way; several rectangles make one room's outline
  (the bone house's rooms either side of a middle arch, the narrow way under it). Walled (a house, a shop) or open (a
  hall, a market's aisle, an awning).
- **A floor** at the threshold's height (`FloorTop`, 0.02 m) drawn in `r.within` (drawn only near, a shade darker,
  `KitMesh.Indoors`), walls with thickness and the roof seen from inside: thin boxes are seen from both their faces, a
  solid cone or dome is not (a hut's heap is boxes in rings, not a cone).
- **What only the city knows:** the shell (`KitShell.Of`: the footprint and a 0.4 m ring round the walled rooms, less the
  thresholds) is the building's collider in place of its box; its floor is raised to clear the ground under its rooms
  and a ramp of its floor's stuff runs from each door to the ground (`CityBlocks.Hold`), never a step a walker cannot
  take (a rise of 8 cm in a frame stops a walker); its rooms go to the town's people (`TownGround.indoors`).

Checks: `KitRoomTests` (core: every kind entered or shut, every room reached from a door, clear to the head and a body
in, every threshold clear, each with every leaf open and shut and unlocked, the shell holds a walker in, the floor not
in the far shape); `KitDoorTests` (a leaf in every walled kind's doorway, its swing clear and never over the street, its
rest out of the way, its signs outside, its stuff the city's); `kind <city> "<type>" --doors <folder>` (core: each
variation's leaves shut, barred, open and from inside, below); `kit.mjs <folder> <city>
--types "<type>" --inside` (each variation from before its door, inside looking in and from its back looking out, and
walked into and out of on the workbench, pushed against each wall); `city.mjs <folder> --walk-in` (the player's own feet
into and out of one of each kind in the city, never stuck, never through a wall).

## A room is furnished by who lives there (C63, the owner: "variety in interior layout and choice furniture")

An entered kind's walled room is furnished in the core (`KitRoomPlan`; the bone city's `BoneRooms` and `BoneFurniture`
are the pattern for the next city: a `<City>Rooms` and `<City>Furniture` beside its kit, not in it):

- **Every piece three forms of the guide's own stuff**, plain to fine; the household's standing picks among them. Read
  `materials.md` first: what the city lacks it does not furnish with (the bone city has no wood and no hide).
- **Layouts by zone, not by coordinates** (back, sides, middle, by the door, by the hearth), three or more a kind (four for
  the commonest house), either hand; the seed picks. Let the grid find the spot: the kit's roofs come down to the ground,
  so only the headroom over each cell says where a bed (low, by the wall) or a shelf (where a figure stands) goes.
- **The household decides the pieces** (sleeping places for everyone first, then the hearth, then by how well off) and its
  home craft's thing stands by the door when it is worked there.
- **Keep the way and the door:** every place at a piece reached from the door, no walking floor cut off, nothing in a
  threshold or the door's keep. The smallest kind tells you whether the guide's house is big enough to live in (the kelp
  hut is not, quite): say so to the owner, do not shrink the people's needs silently.
- **Check and picture from the core:** `KitFurnishTests`' rules for the new city, `core/Islands rooms` for the pieces
  and four rooms a kind from above with the roof off and from the door.

## Shape first, from the core (T112)

Judge a kind's shape, proportion and variation from the core before Unity: `dotnet run --project core/Islands -c Release --
kind <city> "<type>" [--furniture] [--doors] [--variants a,b,c,d] [--afar 100] <folder>` draws the recipe with no Unity, in about a
second, on any machine (a cloud job too): the four variations kit.mjs lays (seed 1 + n, variation n; `--variants` lays
other variation indices) side by side from the street, a corner and 100 m (at a 1080-row screen's 60 degrees, each pixel
drawn 2 x 2), and each close, on a pad beside a red 1.8 m post, flat-shaded by a noon sun and sky light in each look's
guide colour (`KitMesh.ColourOf`), outlined where the depth or the face turns: `<city>-<kind>.png` (the sheet), `-street`,
`-corner`, `-afar` and `-1` to `-4`. Beside them `<city>-<kind>.md` and `.json`, the facts to check against the guide
without eyes: each variation's built width, depth and height, its doors' middle, size and place, its parts and solids by
look, its triangles as drawn and as reckoned, and a fingerprint of its shape (two variations with one fingerprint are one
shape). Mend the recipe here until its shape reads as the guide's lines; then Unity (step 3) for the look: textures, the
game's light, the kind in its city. The drawing is `core/Islands/KitRaster.cs`, the tool `KindPicture.cs`, the tests
`core/Tests.Islandmaker/KindPictureTests.cs`.

## A city's five come first (C120, the user, 2026-12-05)

A city is read, remembered and found the way round by five ingredients: its **paths** in order, its **edges**, its
**districts** and what sets each apart, its **nodes** and its **landmarks** (`docs/design/research_notes/town-design-five-ingredients.md`;
the compendium's README, "A city's five"). Its `plan.md`'s "The five" names each, pointing to its task or ruling, its
gaps written as gaps. **A city missing one is not done**, however good its kinds.

- **Read the five before a kind**, and say which of them the kind serves: a house that lines the main street or a lane
  (a path's rank is read by what lines it), a bank, gate or tower (an edge), a quarter's own house (a district), a
  square's or market's piece (a node), the great building or a tall work (a landmark). A kind that weakens one (a house
  that hides the great building from the market, a lane front that looks like the main street's) is said, not hidden.
- **A city's plan with a line "not yet" is filled before its city is called done**, from what it holds; a gap found
  on the way goes in the line's gaps and the report's "Found on the way", never invented to close it.

## Each kind

1. **Read its lines in the guide.** The plan's "The five" first (above), then `architecture.md` for a building type (its row in the table and any paragraph on
   it), `furniture.md` for a piece or the street's things, `materials.md` for what each part is made of and its colour.
   Copy the lines that describe the kind: they are the checklist, one line each, read back at step 5.
2. **Find its recipe.** The kit city's types and furniture are in
   `unity/Assets/Boat/Scripts/IslandMaker/City/<Theme>Kit.cs` (`KitBuildings.City("<kit id>")`, `.types` and
   `.furniture`; a type's name is the recipe's, e.g. "rib house", "kelp stall"; its method is the `KitType`'s last
   argument). Read which of its variant's fields it uses (`r.variant`: `tall`, `door`, `extra`, `age`) and whether
   it reads `r.seed`. Its sheet without Unity: `dotnet run --project core/Islands -c Release -- buildings <city> <folder>`.
3. **Pictures before, on the city's workbench:**
   `node tools/measure/city/kit.mjs unity/Builds/pictures/<task>/<kind>/before <city> --types "<type>"`. It opens the
   city's workbench (`Scenes/Modules/CityWorkbench.unity`: the kit, a sun as the game's by day, a bare pad, a 1.8 m figure,
   a camera; no sea, sky, boats or player) in the Editor without Play mode, lays the four variations a street of them
   takes from the city's seed (`KitBuildings.Variants`, `--seed`; `--mirrored` each mirrored beside it) side by side, and
   renders in seconds the row from
   the quarter, its street side (`-street`) and 100 m off (`-100m`), and each variation close (`-<n>`) and from its
   corner (`-<n>-corner`); it prints what each variation is, its triangles and looks. Furniture: `--no-types
   --furniture "<piece>,<piece>"`. Look at every picture yourself.
4. **Mend the recipe** (the core: plain C#, no Unity), by the checklist. What the first two kinds needed, to look for
   first in the next:
   - **The four were one.** A recipe that reads none of its variant's fields, or whose field changes nothing seen
     (bone's rib house never read `age`; its `extra` back room never fitted the plot), draws one building four times.
     Make every field change the silhouette from the street, and size it by the seed too
     (`Seeded.Unit(r.seed, <a new number>)`: the low rib house 0.78 to 0.95 of its plot's width and 5.4 to 6.8 m
     long, the tall one the whole plot), so a street of them varies and the guide's taller kind is plainly bigger.
   - **The door could not be seen.** A dark opening on a dark panel, or inside a sloped roof or a cone, vanishes:
     frame it in a light part where the guide allows (the rib house's white rib jambs and lintel) and stand it in front
     of the slope (the kelp hut's opening at the heap's foot); its porch against it, not a step away.
   - **A dark panel read as one flat slab.** Split it into the guide's own pieces with gaps over something paler (the
     baleen plates over a rye mat), ragged tops and a light rail across, so the pieces show at 10 m by day.
   - **A part shown where the guide covers it, or hidden where the guide shows it.** The kelp is laid over the ribs:
     only the end arches show; the kelp hut's rib tips cross above its point.
   - **A smooth solid where the guide says courses or heaped:** a few proud bands or stacked layers (`KelpCourses`, the
     hut's layer cones), counted by `age`.
   Where the guide is silent (how a door is framed, what holds the plates), the recipe chooses: say so in the commit.
   Then `dotnet test core/Tests.<the city's project>` (the island maker's: `CityBuildingsTests`, `KitMeshTests`, the
   likeness bound) and `node tools/check/picked.mjs <base> --run` before the push.
5. **Pictures after**, the same command into `.../<kind>/after`; `python tools/views/sheet.py <folder>` in each makes
   `sheet.png`. Read the checklist back against them: each line kept, missed or different, and why. Picture again until
   it holds; two or three rounds is usual.
6. **Lay it in the city:** add its type's recipe name to `CityBlocks.FromRecipe` (`unity/Assets/Boat/Scripts/City/`):
   every plot of it is then drawn from its recipe in place of its block, seeded by its place, its block kept as its
   collider. Picture the city before and after (`node tools/measure/city/city.mjs <folder> --only
   main-street,house-lane,quay,sea-300m`; `house-lane` is the lane with the most houses along it: the plan's
   `back-lane` and `mora-lane` may have none), walk it (`--walk`: still reaches its end), count what is drawn from
   recipes and their triangles in Play mode (`CityScene.Instance.Blocks.kits`, the "Buildings from their recipes"
   meshes), and time it in a build: `node tools/make/build.mjs`, then `node tools/measure/city/stand.mjs
   unity/Builds/<task>/stand.log` (the main street and 300 m off, 20 s each, against 16.6 ms). For a before that is
   blocks, take the type out of `FromRecipe` for that run only.
7. **Commit and push** the task branch: one commit for the kind's recipe, one for laying it in the city, each saying
   the guide's lines it keeps and those it does not; the pictures' folders named in it. Put a note on the task's issue
   (`node tools/work/backlog.mjs report <id> <file>`) with the pictures' paths first, and wait for the user's word when
   the curator says so.

## What a kind's change runs (T111, the user's rule)

A change only to the city's look (`Scripts/City/Look/`, the recipes in `Scripts/IslandMaker/City/`, their tests, `kit.mjs`,
the guide) runs the island maker's test project (`dotnet test core/Tests.Islandmaker/Tests.Islandmaker.csproj`; `node
tools/check/picked.mjs` picks it alone), the lint and the kind's pictures; not the scripted runs, the two-player runs, the
guards or the golden views. The city's look is its own assembly (`Boat.CityLook`): only `Scripts/City/` may name it (the
lint's `assembly` rule). Report each kind's cost from its commits' cost lines with its pictures.

## Kept the same each time

- Pictures under `unity/Builds/pictures/<task>/<kind>/before|after` and `.../city/before|after`, never in git.
- `KitMesh`, `KitDrawn` and `KitParts` serve both machines: a fault in them (the kit roof's dark slivers where its
  facets meet, `KitParts.ShingleRoof`: each facet a box exactly its length, so the outer corners of every bend and the
  ridge leave a thin V open) goes to the curator, not mended in a kind's task.
- Opening the Editor on another branch re-saves some of the kit's materials (`unity/Assets/Boat/Materials`): put them
  back (`git checkout -- unity/Assets/Boat/Materials`) before a commit.
- A script edited while a tool has the Editor in Play mode stops that tool: edit between runs.
- The pictures are the Editor's Play mode; the frame time is the build's.

## What a city needs beyond its buildings (C51 to C54, the bone city; start the chalk city with these)

A street of good buildings still read as "a camp on a lawn" until these were laid. Each is in `Scripts/City/CLAUDE.md`.

- **Footings.** Every part that stands on a recipe's floor is carried down to the lowest ground under it in its own
  stuff (`CityBlocks.CarryDown`: a bone as stacked vertebrae, kelp or baleen as itself), the floor at most 0.3 m over the
  ground at the front; `city.mjs` prints the largest gap left under a foot: keep it 0. No plain plinth.
- **Street fronts.** Between the houses of a row, along a street of four houses or more and along the major roads, the
  city's own front pieces end to end off the street's edge (`CityFronts`: fences, yard walls, drying lines, middens,
  racks), off doors, paths and other streets; none along a lane with no plot within 15 m (C54: a fenced lane through
  empty ground reads wrong).
- **Door paths and plants.** A path from each door that stands back from its street; the city's own plant at about half
  the houses by the seed, in a few schemes (a tuft, a pair, a pot, a row), never on a street.
- **The street's surface.** A picture made from numbers laid on the paving's UVs (`BoneCobbles`), no geometry: small
  pieces alike in size, pale joints, low contrast (C51's large, contrasty setts read as crazy paving); a major road's
  middle worn smoother; the grass kept 4.5 m off every street (it is drawn on the ground's 4 m grid).
- **Open ground.** Leave plots open with uses from the city's life (yards, gardens, middens); a play green reads as a
  children's place from the street only with its play things together by the street, sand only round them, grass and
  the city's plants over the rest, a worn path, a fence round it and a bench (C54). Every open surface's edge soft: a
  1 m grid, each point sunk under the ground by its distance from the edge against a noise (`CityPaving.Rect`), never a
  straight line; the open ground just under the streets, so a soft edge never laps over one. Pave only the market's own
  floor; the rest of a square is worn earth with things round it.
- **The wall** (the user: walls on the landward side only, never the waterfront). Draw the plan's runs in stretches,
  each sheared to the ground's fall along it and carried down (no steps, no gap), gates at the roads at their width,
  solid (an open recipe's collider), kept in the far shape. Build its recipe of single bones: a 6 m course as one box
  in a bone look is drawn as one stretched bone.
- **The far shape thinned.** Past a tile's quarter of the screen the pieces between the buildings (the furniture role)
  are left out of the far mesh; what makes the skyline (the wall, the great building) stays. From the sea at 300 m a
  part thinner than about 0.9 m is a pixel: broaden what must read (the rib hall's ribs, C54); a plume of smoke
  stands the city up off the horizon.
- **A triangle budget.** `city.mjs` prints the pieces' near triangles by kind; check it after each kind. Mawas: 3.6
  million at C51 and C53, 4.7 million with the wall (the wall 0.75 million, the rib fence 0.43, the yard wall 0.28);
  the middle frame stayed 3.4 to 3.5 ms on the main street at 1440p on the PC (C53 to C54), as only the near tiles draw
  the round bones.
