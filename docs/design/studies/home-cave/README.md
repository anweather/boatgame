# The home island's cave, from the core (#211)

A cave of two chambers in the rock beside the pool under the home falls, planned in plain C#; nothing of it is in the game
yet (#210 opens the ground and draws it). One shape in every world, as the grown home is. Drawn by
`dotnet run --project core/Islands -c Release -- cave <folder> [seed]`; another seed is the same numbers varied.

![The sheet](cave-sheet.png)

The sheet, from the top left:

- **The floor plan** on the hillshade, contours every 5 m, the bar 10 m. Blue: the stream and the pool. The door at the
  bottom, the way in and its bend, the outer chamber with three fallen blocks, the narrow way up a step (paler is higher), the
  inner chamber: red dots the painted hands, black the hearth, blue dots the four pots on their shelf. The red dotted line is
  where the section is cut.
- **The section** along that line, unrolled, the bar 10 m, a body 1.8 m high standing every 4 m.
- **The hands** from 1.7 m by a torch.
- **By a torch, nothing else lit:** just inside the door; in the outer chamber toward the narrow way; in the inner chamber.
- **The door by day** from the slope below it.

| | asked | got |
|---|---|---|
| The door | 3 by 2.5 m, dry | 3 by 2.5 m (2.90 by 2.55 as cut), 0.42 m over the pool's water, 10.1 m from its middle |
| The way in | 8 m | 7.7 m along its line, bending 40 degrees after 3.5 m |
| The outer chamber | 9 by 7 m, 4 m high | 8.4 by 6.3 m, 4.4 m high |
| The inner chamber | 6 m across | 5.9 by 5.8 m, 3.5 m high, 0.6 m over the door's floor |
| Rock over it, more than 3 m from the door | 2 m | 3.27 m at the least straight up, 3.26 m over twenty seeds; the shortest way out through the rock is 1.8 m, near the door, and 3.1 m from 5 m in |
| Triangles at 0.5 m cells, at 1 m | under 10,000 | 3,546, 898 |
| Planned and meshed, one thread | under 200 ms | 50 to 70 ms once warm; 195 ms the first time, .NET compiling it as it runs |
