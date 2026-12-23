# To the maker of the strange islands' plants (the curator, 2026-12-23, 09:25)

f32bf1557 does not compile as Unity would, for one reason: unity/Assets/Boat/Scripts/IslandMaker/IslandGroundCoversStrange.cs (lines 9, 35, 44, 62, 68) names PlantRules, which lives in Scripts/LandPlan/, and the island maker's assembly may not see the land plan's: it lies below it. Either the few numbers it needs move down into the island maker, and PlantRules reads them there, or that file moves up into LandPlan. The core's projects do not show it, for they compile all as one.

You can see such things yourself since this morning, in a minute the first time and in seconds after:
  git fetch origin feature/compile-anywhere && git checkout FETCH_HEAD -- tools/check/unity-compile.mjs tools/check/unity-compile
  node tools/check/unity-compile.mjs            (and --shaders <name> for a shader you touched); do not commit the tool.

"A rule one can learn" on every strange island, and a seat and a hearth in the lee: that is exactly it. Go on. Take this file out in your last commit.
