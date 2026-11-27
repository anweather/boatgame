---
name: city-kind
description: Draw one kind of a great city's thing (a building type, a piece of furniture, a street's surface) from its kit recipe, check it against that city's design guide line by line, picture it with its variations, and show the user before the next kind. Use whenever a builder works on how a city's buildings, furniture or streets look (C44, C45 and the nine cities after them). The user's rule, 2026-11-27: "follow the architecture guide for the city. Let's do one building at a time ... a dedicated scene per building type ... 4 variations of the common buildings ... We are gonna do this a lot."
---

# One kind of a city's thing at a time

The rule is `docs/work/RULINGS.md`, "How a city's buildings are drawn": the city's guide (`docs/design/cities/<city>/`)
wins over a recipe, and a difference is said. A kind is done, pictured and shown before the next one starts.

## Each kind

1. **Read its lines in the guide.** `architecture.md` for a building type, `furniture.md` for a piece or the street's
   things, `materials.md` for what each part is made of and its colour. Copy the lines that describe the kind into the
   task's notes: they are the checklist.
2. **Find its recipe.** The kit city's types and furniture are in
   `unity/Assets/Boat/Scripts/IslandMaker/City/<Theme>Kit.cs` (`KitBuildings.City("<kit id>")`, `.types` and
   `.furniture`; a type's name is the recipe's, e.g. "rib house", "kelp stall"). Its sheet without Unity:
   `dotnet run --project core/Islands -c Release -- buildings <city> <folder>`.
3. **Draw it in play, alone, with its variations:**
   `node tools/measure/city/kit.mjs <folder> <city> --types "<type>"` (four variations as a street of them takes them
   from the city's seed, the row from the quarter, its street side and 100 m, each close from the quarter and its corner,
   all beside a 1.8 m post; it prints what each variation is: look that the four really differ, as a recipe that reads
   none of its variant draws one house four times) or
   `--no-types --furniture "<piece>,<piece>"` (each beside a 1.8 m post). It lays them on a bare pad over the sea in the
   city's own scene and prints each kind's triangles and looks. The recipe is drawn by `City/KitDrawn` from
   `IslandMaker/City/KitMesh` (`unity/Assets/Boat/Scripts/City/CLAUDE.md`, "Drawing a kit recipe").
4. **Check it against the guide's lines**, one by one, from the pictures: each line kept, missed, or different (and
   why). Mend the recipe where it differs and it is the recipe's fault (the core: `CityBuildingsTests` and
   `KitMeshTests` must still pass); say where the guide is silent.
5. **Pictures for the user:** the kind's sheet (`python tools/views/sheet.py <folder>` or a sheet of the kind's own
   pictures), sent with the checklist's result. Wait for the user's word before the next kind when the curator says so.
6. **Then in the city:** the kind laid where the plan puts it (`CityScene`), pictured in place
   (`node tools/measure/city/city.mjs <folder> --only <views>`), its count and its cost (triangles, the frame on the main
   street in a build: `-city -city-stand`).

## Kept the same each time

- One commit a kind, saying the guide's lines it keeps and those it does not.
- Pictures under `unity/Builds/pictures/<task>/`, never in git; the sheet sent to the user.
- A change to `KitMesh` or `KitDrawn` serves both machines: say it to the curator.
