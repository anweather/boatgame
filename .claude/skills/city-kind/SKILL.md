---
name: city-kind
description: Draw one kind of a great city's thing (a building type, a piece of furniture, a street's surface) from its kit recipe, check it against that city's design guide line by line, picture it with its variations, and show the user before the next kind. Use whenever a builder works on how a city's buildings, furniture or streets look (C44, C45 and the nine cities after them). The user's rule, 2026-11-27: "follow the architecture guide for the city. Let's do one building at a time ... a dedicated scene per building type ... 4 variations of the common buildings ... We are gonna do this a lot."
---

# One kind of a city's thing at a time

The rule is `docs/work/RULINGS.md`, "How a city's buildings are drawn": the city's guide (`docs/design/cities/<city>/`)
wins over a recipe, and a difference is said. A kind is done, pictured and shown before the next one starts.

## Shape first, from the core (T112)

Judge a kind's shape, proportion and variation from the core before Unity: `dotnet run --project core/Islands -c Release --
kind <city> "<type>" [--furniture] [--variants a,b,c,d] [--afar 100] <folder>` draws the recipe with no Unity, in about a
second, on any machine (a cloud job too): the four variations kit.mjs lays (seed 1 + n, variation n; `--variants` lays
other variation indices) side by side from the street, a corner and 100 m (at a 1080-row screen's 60 degrees, each pixel
drawn 2 x 2), and each close, on a pad beside a red 1.8 m post, flat-shaded by a noon sun and sky light in each look's
guide colour (`KitMesh.ColourOf`), outlined where the depth or the face turns: `<city>-<kind>.png` (the sheet), `-street`,
`-corner`, `-afar` and `-1` to `-4`. Beside them `<city>-<kind>.md` and `.json`, the facts to check against the guide
without eyes: each variation's built width, depth and height, its doors' middle, size and place, its parts and solids by
look, its triangles as drawn and as reckoned, and a fingerprint of its shape (two variations with one fingerprint are one
shape). Mend the recipe here until its shape reads as the guide's lines; then Unity (step 3) for the look: textures, the
game's light, the kind in its city. The drawing is `core/Islands/KitRaster.cs`, the tool `KindPicture.cs`, the tests
`core/Tests/KindPictureTests.cs`.

## Each kind

1. **Read its lines in the guide.** `architecture.md` for a building type, `furniture.md` for a piece or the street's
   things, `materials.md` for what each part is made of and its colour. Copy the lines that describe the kind into the
   task's notes: they are the checklist.
2. **Find its recipe.** The kit city's types and furniture are in
   `unity/Assets/Boat/Scripts/IslandMaker/City/<Theme>Kit.cs` (`KitBuildings.City("<kit id>")`, `.types` and
   `.furniture`; a type's name is the recipe's, e.g. "rib house", "kelp stall"). Its sheet without Unity:
   `dotnet run --project core/Islands -c Release -- buildings <city> <folder>`.
3. **Draw it on the workbench, alone, with its variations:**
   `node tools/measure/city/kit.mjs <folder> <city> --types "<type>" [--mirrored]` (four variations, seeds 1 to 4, each
   mirrored beside it with `--mirrored`, and each close) or `--no-types --furniture "<piece>,<piece>"`. It opens the
   city's workbench (`Scenes/Modules/CityWorkbench.unity`: the kit, a lit pad, a 1.8 m figure, a camera; no sea, sky,
   boats or player) in the Editor without Play mode, draws the kind and renders its pictures in seconds, and prints each
   kind's triangles, looks and seconds. The recipe is drawn by `City/KitDrawn` from
   `IslandMaker/City/KitMesh` (`unity/Assets/Boat/Scripts/City/CLAUDE.md`, "Drawing a kit recipe").
4. **Check it against the guide's lines**, one by one, from the pictures: each line kept, missed, or different (and
   why). Mend the recipe where it differs and it is the recipe's fault (the core: `CityBuildingsTests` and
   `KitMeshTests` must still pass); say where the guide is silent.
5. **Pictures for the user:** the kind's sheet (`python tools/views/sheet.py <folder>` or a sheet of the kind's own
   pictures), sent with the checklist's result. Wait for the user's word before the next kind when the curator says so.
6. **Then in the city:** the kind laid where the plan puts it (`CityScene`), pictured in place
   (`node tools/measure/city/city.mjs <folder> --only <views>`), its count and its cost (triangles, the frame on the main
   street in a build: `-city -city-stand`).

## What a kind's change runs (T111, the user's rule)

A change only to the city's look (`Scripts/City/Look/`, the recipes in `Scripts/IslandMaker/City/`, their tests, `kit.mjs`,
the guide) runs the island maker's test project (`dotnet test core/Tests.Islandmaker/Tests.Islandmaker.csproj`; `node
tools/check/picked.mjs` picks it alone), the lint and the kind's pictures; not the scripted runs, the two-player runs, the
guards or the golden views. The city's look is its own assembly (`Boat.CityLook`): only `Scripts/City/` may name it (the
lint's `assembly` rule). Report each kind's cost from its commits' cost lines with its pictures.

## Kept the same each time

- One commit a kind, saying the guide's lines it keeps and those it does not.
- Pictures under `unity/Builds/pictures/<task>/`, never in git; the sheet sent to the user.
- A change to `KitMesh` or `KitDrawn` serves both machines: say it to the curator.
