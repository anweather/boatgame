# The scene parts' common ground (`Boat.Parts`)

What every scene part is made with (R02, R25): `ScenePart` (a module's part of the scene, found by the builder itself),
`SceneBuild` (what the parts hand each other), `SceneKit` (materials, textures, folders), and every part of a cut module,
whose `Editor/` folder joins this Editor-only assembly by a `Boat.Parts.asmref` (the sea's, the sky's, the land's, life's).
It holds no part itself: the lint fails a part laid here.

- **May reference:** the cut modules whose parts it compiles (`tools/work/modules.txt`'s row) and URP; never the game's own
  assembly, so a part that needs the game's code lies in that module's `Editor/` folder outside the cut ones (the sea's sound:
  `Scripts/Sound/Editor/SeaSoundPart.cs`).
- **Prove a change:** `node tools/make/compile.mjs build` and the scene unchanged in git (a part moved or split lays the same
  things in the same order); `ScenePartTests` (every part in its order); the quick scripted run's hash.
- **Gotchas:** a part's class name must not be a type of a cut assembly (`KitPart` is the island maker's: the kit's part is
  `BuildingKitPart`); a part's `Order` keeps the components' order on a shared object (the sea's: 300, 305, 310, 320).
- **Doc:** `../../../../docs/editor-driving.md`.
