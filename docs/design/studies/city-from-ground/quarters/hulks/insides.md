# Inside the hulls

The first five rounds had no picture from inside. When one was taken the rooms were nearly bare and all alike, daylight showed between
the planks, and the flagship's great cabin had no stern wall at all. All of it is made again.

- **Code:** the rooms themselves `City/HulkCabins.cs`, the furniture `City/HulkFurniture.cs`, who lives how `City/HulkHomes.cs` (a line a home).
- **The pictures** (`insides/`): the lamp trimmer's home from the door, from the hearth and upstairs; the net mother's from the door and upstairs;
  the inn; the old captain's; the widow's half hull; the sail loft, below and up in the turned hull; the great cabin; and `every-home.jpg`, all 33
  from their doors on one sheet. **Look first at `lamp-trimmer-from-the-door.jpg` and `great-cabin.jpg`.**
- **To take one:** `hulk-landing where "the pilot's stern" 3.6,1.6,1.6 3.6,1.1,7` gives an eye and a mark in that hull as the ground's metres, for
  the kit bench's `scene`.

## What a visitor finds

- **A room below deck** between the ship's sides: ribs' knees and beams overhead, the lining limewashed, ochre, blue, brown or bare by who lives there;
  windows in deep frames; a rag rug of old sail; a lantern on a beam; a fire on brick, in iron or in a box of sand.
- **A trade in every home:** the lamp trimmer's jars and lamps, the bell ringer's six bells, the knot judge's board of knots and high chair, the
  figure carver's half-cut lady, the old captain's model ship, the rag sorter's heaps by colour. 33 homes, 33 trades.
- **A companion stair** up through a hatch, to the deckhouse or the stern cabin: a bed, hammocks, a cradle that is a small boat, a window seat under
  the stern windows.
- **The poor** have one room under a patched sail, a bed on the floor or a hammock, and what they work with.
- **The works:** the sail loft's bench and stove below, a sail laid out on the floor inside the upturned hull above; the net loft and the rope walk the same way; the tar
  boiler's casks and ladles.
- **The great cabin:** benches for those who come to be heard, two long tables, the high seat under the knotted hawser, the berths' board, the bells, the hulls' flags.

## What checks it

`HulkLandingTests`: each home has its own line, its own trade, and no two are furnished alike; from the middle of every room, 700 looks all round find no
way out but the door (the half hulls are tents, the lofts open sheds, so neither is held to it); every companion stair of the 28 can be climbed with
headroom and stepped off; the way in is clear.

## What is weak

- The deckhouse door and the stern cabin's door on the deck are drawn shut: one goes up by the stair inside.
- Windows glow but show nothing outside; the flames are plain shapes.
- The broadside rooms are 8 m long and their middle is rather empty.
- The stairs have no colliders yet, and nobody is drawn at home.
- The kinds' sheets were taken before this: their deckhouses are now about 0.25 m taller.
