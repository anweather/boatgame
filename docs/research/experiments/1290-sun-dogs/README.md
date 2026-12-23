# #1290: sun dogs and the upside-down rainbow

**The question:** would sun dogs either side of a low sun (and, rarer, the upside-down rainbow over it) give a crew a
bright sign of a front at dawn and dusk?

**Verdict: needs Unity to tell, and the sun dogs are worth sending on. Don't build the arc.** Dogs are plainly brighter
than anything the ring does at a low sun. But they are only an honest sign if they are lit by the veil **overhead**, the
fix #1289 needs too. Drawn as the issue describes, they would mostly appear with no front near.

## What was measured (`numbers.md`)

**They stand out.** The dog against the sky round it, in steps of 255, veil at 0.7:

| sun's height | today's ring at that place | with dogs |
|---|---|---|
| 25 | 19 | 34 |
| 15 | 11 | 26 |
| 5 | 15 | 28 |

**Where the veil is read decides whether they mean anything.** At a sun 2 to 32 degrees up, a dog's place in the veil is
14 to 258 km away, in other weather than the crew's:

| | read where the dog stands | read overhead |
|---|---|---|
| looks where the line names a halo that have a dog | 4 to 24% | 74 to 86% |
| a grey veil, rain or a storm there within 5 minutes | 17% | 53% |
| the same after any low-sun look | 11% | 11% |

So overhead, dogs are followed by worse weather five times as often as usual. Read far off, hardly more than usual.
The first row's ranges are over four bands of sun height. The followed-by shares come from 88 and 159 looks.

**The arc is out of sight.** Ice puts it 57 to 84 degrees up. Looking level, the view ends at 30. A crew would have to
look nearly straight up, and nothing tells them to. The dogs sit at the sun's own height, 22 to 30 degrees to each side,
inside a level view.

![Today (left) and with dogs (right): the sun at 25, 15 and 5 degrees, veil held at 0.8](dogs.jpg)

![Looking up with the sun at 20 degrees: the dogs, the ring and the arc](arc.jpg)

The pictures are the game's own sky shader, drawn without Unity. The dogs' angles are ice's own (they move out as the
sun climbs); their size and brightness are chosen by eye.

## What it would cost

Small, on top of #1289: about ten lines in `Veils`, already in `core/Experiments/SkyTrial/halo-trial.hlsl` under
`HALO_DOGS`, and nothing for sky with no veil. Moon dogs were not tried.

## What a builder with Unity must still do

1. Build #1289's ring lit by the veil overhead first, then the dogs behind their own switch.
2. Take the views at 25, 15 and 5 degrees in the build and set them beside photographs. That was not done here.
3. Run the short play: a crew at dawn under the veil, on the raft and on the ship. Do they notice, and ask what it means?
   Play it 30 km or more from home: 1.5 km off home there was almost never a veil.

## Running it

`dotnet run -c Release --project core/Experiments/E1290 -- <folder> [folder for scenes]`, about 10 s.
Pictures: see "Drawing the pictures" in `../1289-veil-halo/README.md`.
