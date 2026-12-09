# Furniture and things: inside the cottages and out in the yards (C146, C147, C148)

The user, 2026-12-09: "Let's also be thinking about interior and furniture. In some cases we'll have furniture
outside. Shovels. Tables. Chairs. Balls and toys."

The villages on the test grounds (`village-brief.md`) have houses, walls, fences, racks and boats, but nothing a
household owns. This study fills them: the things a poor household has, inside its cottage and out in its yard,
placed by who lives there and what they do, never by a seed's whim.

## The bar

- **Used, not arranged.** A shovel leans by the door where it was dropped, with earth on its blade. A stool sits
  where someone got up from it, pushed back from the table. A ball has rolled into the nettles by a wall. Nothing
  sits square in the middle of a room or a yard.
- **Made by hand from what is near.** Split logs, rough planks, rope, wicker, cloth and clay. No turned legs or
  paint, except on a toy.
- **The household decides what is there.** Children mean toys, often outside. A fisher has nets, floats and
  baskets. A smith has an anvil block. A farmer has spades, hoes and a barrow. A widow alone has one stool. What
  each household is comes from the village plan (its trade and how many live there), so the same plan gives the
  same things everywhere.
- **Outside as much as in.** In fair weather people work and eat outdoors: a table and a bench by the door, a
  wash tub, a chopping block with the axe in it, a woodpile, a bench against the sunny wall.
- **Sized by the body.** Seat 0.45 m, table 0.75 m, a door 1.8 m. One rule of sizes for every piece.
- **Built into the ground too** (the ruling of 2026-12-09): legs sink a little into earth, a barrel sits in a worn
  ring, and the ground is trodden round a well-used bench.
- **No chance.** Everything comes from the plan and `Seeded`. Nothing is rolled at load.

## The catalog (fixed here so the three parts agree)

`ThingKind`, one name a piece:

- **Furniture:** Table, Bench, Stool, Chair, BoxBed, Cradle, Chest, Shelf, Dresser, Hearth, Pot, Kettle, Loom,
  SpinningWheel.
- **Stores:** Barrel, Basket, Sack, Crock, Woodpile, PeatStack, Bucket, WashTub, WaterButt.
- **Tools:** Spade, Shovel, Hoe, Rake, Pitchfork, Scythe, Axe, ChoppingBlock, Barrow, Ladder, Anvil, Oar, NetHeap,
  NetFloat, CrabPot, FishBasket, Broom.
- **Toys:** Ball, Hoop, SpinningTop, Doll, ToyBoat, Swing, Kite, Skittles.
- **Yard life:** Washline, HenCoop, Trough, Bench against a wall (Bench with a wall flag).

A builder may add kinds at the end of the list, but never renames or reorders one.

## The parts

1. **The furniture kit** (C146, core, cloud). One plain recipe for each `ThingKind`: its pieces as boxes,
   cylinders and planks in the kit's looks (`KitLook`), its sizes from the body rule, and 3–4 variations each (worn,
   mended, a different joint, a missing slat). There is a hand-drawn line picture of each kind and its variations
   from a tool that needs no Editor.
2. **The interior plan** (C147, core, cloud). Given a cottage from a village plan (its footprint, door, windows,
   walling and household), lay out its one or two rooms:
   - the hearth on the gable wall;
   - the box bed in the warm corner;
   - the table under the window;
   - stools and a bench;
   - a shelf with crocks, a chest at the bed's foot, and the household's trade things by the door.

   Each thing gets a place, a turn and a use-offset (pushed back, tipped, left open). Tests prove that paths from
   the door stay clear, nothing passes through a wall, and the household rules are kept.
3. **The yard plan** (C148, core, cloud). For each plot in a village plan, place the outside things by household
   and trade:
   - the work things near the door;
   - the woodpile against the house's lee wall;
   - the washline between two posts or the house and a fence;
   - toys where children live, strayed toward lanes and corners;
   - a table and a bench by the door on the sunny side.

   Tests prove that nothing blocks a lane or a door, nothing sits on a steep slope unless it is chocked, and a
   household without children has no toys.
4. **Drawn and entered** (the PC, after 1–3 land). The kit is drawn with the kit's material. Cottages become hollow:
   thick walls, a floor, an open doorway with a step, and windows you can see in through. Golden pictures are
   taken inside a cottage and of its yard, at noon and golden hour, in the fishing quarter first and then in each
   village. The dark windows of today should show a lit hearth and the shapes of furniture.

## A cloud builder's brief for one part

Read `CLAUDE.md`, `unity/CLAUDE.md`, `unity/docs/building-kit.md`, this file and `village-brief.md`. Look at what
exists (`City/Look/CityFurniture.cs`, `City/Game/CityIndoors.cs`, the village plans in
`IslandMaker/City/Grounds/*Village*` and `QuarterPieces.cs`). Reuse whatever fits, but don't change those files.

- **New files only,** under `unity/Assets/Boat/Scripts/IslandMaker/City/Things/`, with tests in
  `core/Tests.Islandmaker/` and a picture tool in `core/Islands/` registered as `things-<part>`. Add the files to the
  core's props as the earlier grounds did.
- **The shared catalog:**
  - The kit part (C146) owns `ThingKind.cs`.
  - The interior and yard parts write their own copy of the enum, exactly as listed above, in a file named
    `ThingKindDraft.cs` under a `Draft` namespace. The merger drops it for the real one.
- **Branch:** `feature/C14x-cloud-<part>` (C146 kit, C147 interior, C148 yard), cut from develop. Push it, and never
  merge it.
- **Pictures:**
  - top-down plans and line pictures go to `docs/design/studies/city-from-ground/things/<part>/`;
  - at least one sheet showing the fishing quarter's cottages furnished (interior and yard parts) or the whole
    catalog (kit part).
- **Rules:**
  - no comments in C# except one at the top of each file;
  - LF line endings;
  - `dotnet test core` passes;
  - `node tools/work/lint.mjs` shows no errors;
  - never push to main or force-push.
- **End with "Report: done" or "Report: blocked"**, then list:
  - what was made;
  - the sheets' paths;
  - which catalog kinds were used and how often;
  - what the PC must do to draw it.
