# The lashed ships from inside

38 homes, the inn, five works and the flagship, each furnished by who lives there. **Look first at `hall-lost-low.jpg`, `net-mother-cabin-low.jpg`, `ferryman-hearth-night.jpg`.**

## Whose homes a player will remember

- **The harbour court's hall**: the flagship's whole hold, open 4.5 m high to the beams under the market. Down either side stand the figureheads of twelve lost ships, a
  lamp lit before each and her name on a board; at the end the court's round table, under a knot of hawser as thick as an arm.
- **The widow**: one bunk, a desk under two shelves of logs, and a ship's log she still keeps every day.
- **The ferryman** with five children: hammocks slung across the ridge, a bed for three, five little oars from short to long.
- **The net mother**: a cradle made of a boat, a net half made, a stern cabin with a seat under the windows.
- **The figure carver**: a figurehead with no face yet. **The old captain**: a model of his last ship, and her wheel. **The knot judge**: a rope with every knot of a year.

Who everyone is, what they do and the one thing that is only theirs: a line each in `IslandMaker/City/HulkHousehold.cs`.

## How a hull is lived in

- **Below deck**, behind the street door: the work, the children's bunks, water, stores, oilskins on pegs. Lined with plank, limewashed, or her ribs left showing.
- **Up a ship's ladder** through a railed hatch: the deckhouse or the stern cabin, with the stove on its bed of sand, and a table hung on four ropes. Its door on deck is a
  real opening, its leaf hooked back.
- **The half hulls**: one room under a sail. **The lofts**: a second floor under the turned hull. **The works**: a hold, and a ladder up to the kettle or the smoke tower.
- Every floor leans with its hull (up to 2 degrees, 3 in a half hull); lamps hang true.

## What holds it (`HulkInsideTests`)

Nothing a home wants is left out and all of it is reached from the door by a body 0.6 m wide; 32 ladders are climbed step by step with 1.72 m of head room and a
floor at foot and head; a lamp in every room; none of it in the plain quarter. This found a beam at head height over two ladders, lofts whose ladder ended under
the slope of the hull, and a deck rising through the floor of the flagship's upper cabin.

## What is weak

- Things are flat colour close to. No person is in the rooms.
- Seen from the street through an open port, a room is dark on the bench: its indoor light is worked out only when the picture is taken inside.
- The game has floors to walk on (`rooms`) for the rooms at the street door only; the upper floors, the hall and the ladders need colliders.

Pictures: `node tools/kit-bench/scenes.mjs docs/design/studies/city-from-ground/quarters/hulks/inside/views.json <folder> [--only name] [--fine 1]`.
