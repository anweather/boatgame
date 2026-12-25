# The interior plan's pictures (C147)

Made by `dotnet run --project core/Islands -c Release -- things-interior docs/design/studies/city-from-ground/things/interior`
(no Editor). Each sheet shows the cottages of one place from above, each in its own frame: the front wall is at the bottom,
the hearth's gable is marked red, doors are white gaps, windows are blue, and the brown lines are the trodden ways from the
door. The things are boxes in their kind's colour with a two-letter code (`legend.png`). Dark boxes stand on the floor; pale
ones hang on a wall (the shelf) or sit on another thing (crocks, the pot and kettle on the hearth).

- `valley-quarter.png`: the fishing quarter's 65 cottages, all furnished (the sheet the brief asks for).
- `valley-quarter-stretch.png`: 64 x 40 m round the quarter's middle, every cottage furnished where it stands, with the road
  and lanes.
- `coastal-village.png` (21), `field-village.png` (17), `fjord-village.png` (18), `forest-village.png` (8),
  `mountain-village.png` (6), `tundra-village.png` (6: the headman and two reindeer herders as farmers of the herd,
  three sealers as fishers).

141 cottages in all, nothing a household needs left out.

## Rounds

1. **First lay.** 56 needed things did not fit. Cottages were given more children than their beds could hold, so the extra
   box beds were the first things lost. Chests, cradles and fishing gear had too few places to try. Fix: the household is
   bounded by the box beds that actually fit (laid again with one bed fewer until everything fits), and each piece got more
   fallback places.
2. **Empty chambers, a bare hall.** In two-room cottages the chamber often held nothing. The hall (18 m) was one bare room,
   because its door stands too far down the house to leave a chamber beyond it. The sheet's fixed grid wasted most of the
   page. Fix: a chamber gets the best bed, a chest and a stool. A long house whose door is far from the hearth gets an
   **outer room** the door opens into (wash tub, barrel, sacks, ladder, a work bench). The sheet now flows the cottages in
   rows.
3. **The last few.** Two cottages still lacked a stool or a table, and a widow had a second stool at her spinning wheel.
   Fix: when two rooms crowd out something the household must have, the cottage is laid as one room. A stool may be tucked
   half under the table. One person alone keeps exactly one stool.
4. **Read against the bar.**
   - Hearth on the gable: 135 of 135.
   - Box bed in the warm corner: 126 of 135. The rest are pushed along by a window or the door.
   - Table under a window: 127 of 135. The rest have no window in the hearth room.
   - Movable things: 92% stand off square and 93% are pushed back from their neat place.
   - Leaning tools: every one is tipped against its wall.
   - The middle of the floor: nothing stands there unless it is by the table, hearth or bed.

   What is left to judge at eye height: the quarter's cottages all share one plan (bed back left of the hearth, table under
   the front window), which is right for one-room cottages of one kind, but may read as repeated through open doors.

## What the PC must do to draw it

- Draw each `ThingKind` with C146's kit at `InteriorThing.world`:
  - set it at the cottage's floor plus `lift`;
  - turn it by `worldFacing` (its front faces into the room, its back against the wall);
  - tip it `tipped` degrees toward the wall behind it (tools lean; a knocked-over stool lies on its side at 90);
  - sink it `sunk` metres into the earth floor;
  - open its lid by `open`.
- Make cottages hollow (part 4): thick walls, an earth floor, the doorway with its step.
- Draw the board partition with its doorway gap: `InteriorPlan.Partition` and `Gap`, in the cottage's frame.
- Darken the earth floor along `trodden` (from the door to each place a person uses) and round each `worn` point (the hearth's
  front, the table's side, the bench's front, a barrel's ring).
- Light the hearth, so the windows show a fire and the shapes of furniture.
- Tall houses (two storeys) are furnished on the ground floor only.
