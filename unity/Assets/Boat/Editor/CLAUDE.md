# The Editor's own code (`Boat.Editor`)

Code in `Assets/Boat/Editor/`, outside its three folders with assemblies of their own (`Parts/`, `TestKit/`, `Tests/`):
the scene's builder (`SailingTestBuilder`, **Boat > Build Sailing Test**; `ModuleScenes`, `SceneIds`), the scene parts
that name the network or the measurers (`NetPart`, `NetBoatsPart`, `HelmPart`, the boat workbench's eye `WorkbenchEyePart`)
and the module scenes' stand (`StandPart`), the boat workbench's window (`BoatWorkbenchWindow`, **Boat > Boat Workbench**, C179),
the Windows build (`WindowsBuild`, `SkyBeforeBuild`; `VariantsMet`, which leaves out the shader variants no player meets, by `FormsBuilt` and the rules of `FormsNeverMet`; `VariantsTold`, which writes down what multiplies the rest, `Builds/shader-forms-<machine>.txt`; counted with no Unity by `tools/measure/shader-forms.mjs`), the materials kept as saved (`MaterialColorKept`, `SkyMaterialKept`),
the sound's checks (`SoundCheck`, for `tools/measure/sound/sound.mjs`) and the surf's compute check (`SurfCheck.compute`).

## As an assembly (R24)

- **Is:** `Boat.Editor`, Editor only, the top of the game's assemblies: since R24 nothing of ours compiles into
  `Assembly-CSharp` or `Assembly-CSharp-Editor`. It is no module to lift out (`tools/work/rules/modulefolders.mjs`): its
  scene parts, its compute shader and its core tests (`core/Tests/SceneIdsTests.cs`, `EditorNumbersTests.cs`) stay where they are.
- **Faces:** none; the builder finds every `ScenePart` itself (`TypeCache`), and the tools call its static methods
  by name through `unity command script eval` (`SailingTestBuilder.Build`, `WindowsBuild.Build`, `SoundCheck`).
- **May reference:** every game assembly, `Boat.Parts`, Netcode (the network's parts lay its manager and objects) and URP
  (`tools/work/modules.txt`'s row); named by nothing but its tests (`Tests/`, `Boat.Tests`).
- **Tests:** `Tests/` (`Boat.Tests`): `ScenePartTests`, `MaterialColorKeptTests`, `TestGroundSceneTests`.
- **Prove a change:** `node tools/make/compile.mjs build` and the scene unchanged in git; `node tools/check/tests.mjs`;
  `node tools/check/tour.mjs quick` (its hash); `node tools/work/lint.mjs`.
- **Gotchas:** the analyzers check it as any `Boat.*` assembly. A new scene part that names only cut modules goes in
  its module's `Editor/` (`Parts/CLAUDE.md`), not here.
- **Doc:** `../../../docs/editor-driving.md`.
