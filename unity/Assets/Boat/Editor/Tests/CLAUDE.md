# The Editor's own tests (`Boat.Tests`)

The Unity tests that name the Editor's own code (R24): `ScenePartTests` (every scene part in its order, each module
scene's parts, a part added only here laid without the builder changed), `MaterialColorKeptTests` (T41) and
`TestGroundSceneTests` (C143: the test ground's built scene against the core's ground). Editor only,
`UNITY_INCLUDE_TESTS`; it references `Boat.Editor`, `Boat.Parts`, `Boat.CityScene`, `Boat.IslandMaker` and Unity's test runner.
`tools/check/tests.cs` takes it with every `Boat.*.Tests` assembly, and fails when it is not loaded.

A test that names only the cut modules goes in that module's `Tests/` (`tools/work/rules/modulefolders.mjs`, R26).
Prove a change: `node tools/check/tests.mjs --only ScenePartTests,MaterialColorKeptTests,TestGroundSceneTests` (the long one too).
