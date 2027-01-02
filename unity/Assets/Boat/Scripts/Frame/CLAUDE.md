# What a frame may do (`Boat.Frame`)

What one frame may hand to the card and what it draws (#1788, out of the base): the drawing distances, the shades too small to see, the count of
draws, work cut in steps. The one budget that all share (`FrameShare`) and the threads for work that may wait (`LowWork`) are the base's.

- **Faces:** `DrawsTold` (a thing drawn many at a time says what it draws, when somebody counts).
- **May reference:** `Boat.World`, nothing else.
- **Shaders:** none.
- **Tests:** `core/Tests.Frame/`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, the lint, `node tools/make/compile.mjs`.
- **How far a thing is drawn:** `StandIns` (D53, `docs/design/lod-standins.md`: whole, plain, as its block), `SmallLevels` and `SmallStandIns` (F51: the small things), `TrueSize` (#1745, off: birds and trees as large as they are).
- **Shades:** `SeenFrame` (what a camera takes in), `ShadeThrown`, `ThinShade` and `ThinShades` (#1647: a shade thinner than two dots of its map is dropped).
- **What was drawn:** `DrawsByKind`, one frame at a time, by kind.
- **One budget, and nobody has his own beside it (brief 696):** what is brought in step by step asks `FrameShare.Now.Begin` under a name of its own and hands it back by `End`, or lays by `InTurn.Lay`
  (which also knows the hurry while a player waits for the place). Ask only when there is something to do. `PictureRoom`, told by `Play/FramePhases` when each picture starts, gives less in a picture that is long already.
  `CoresLeft`: how many threads work beside the game once one plays.
- **A thing left out:** `MadeApart` (#1784) makes a place's things one by one; what cannot be made is left out alone, and said once.
- **A mesh's main-memory copy (`MeshCopies`, X50, experiment #1278):** `LetGo(root, kept)` lets go (`Mesh.UploadMeshData(true)`) of every mesh on a `MeshFilter` under the root that no `MeshCollider` under it uses, none in `kept` and none marked `Rewritten` (a mesh a script writes again, as the city's window panes); a let-go mesh can be drawn and its counts read, but not its vertices, nor be baked for a collider or combined. What a step draws with no `MeshFilter` it names in `DrawnApart` (the fall, the farther shapes of a square). Called when an island is raised (`Islands.Later`, its steps' `Solids` kept) and when a great city is laid (`CityScene.Done`, `CopiesLetGo`).
- **Nothing on the frame's thread past 2 ms (#1647):** what a mesh or a picture needs is worked out on `LowWork`; what only the frame may do is cut in steps:
  `TurnsAhead` (named things, a step a call, the wanted one first), `FrameTurn` (a share of a frame for an iterator), `HandedOver` (0.35 ms a megabyte handed to
  the card, by the ice wall's measured hand-over; slices). A new thing handed over gets its bytes a step in a `...HandedOverTests` (people, ice, islands have theirs), which
  fails past 2 ms. The log's last line names the session's longest frame (`Play/LongestFrame`). Each stop over 100 ms has a `STOP` line as it happens
  (`Play/StopsSaid`, `unity/docs/first-met.md`).
