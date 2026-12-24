# #1661: old scars, and here and there a fresh one

The user, of how old the scars on our cliffs should look: most are centuries old, darkened and grown over; here and there one is fresh, pale and sharp with
loose rubble, and one learns not to stand or anchor under it. In every sheet **before is above, now below**, from the same eye. Drawn by the sea bench: the rock's
paint is the game's own shader; the trees, the bushes, the ground and the light on the land are stand-ins. Nothing here has been seen in Unity.

1. [From the sea](1-from-the-sea.jpg), 600 m off: three fresh ones on home's south face.
2. [Morning](2-morning.jpg), [noon](3-noon.jpg), [evening](4-evening.jpg), 110 m off.
3. [From the beach](5-from-the-beach.jpg), a person's height, 35 m from the wall.
4. The Evening Door: [a kilometre off](6-door-a-kilometre.jpg), [600 m](7-door-600.jpg), [under its fresh scar](8-door-fresh.jpg).

## How one learns it

- **Pale over pale.** A clean hollow with square edges, and right below it a grey heap with nothing growing on it. Everything else is dark, streaked and mossy.
- **It drops pebbles.** Heard first. Now and then in a calm, some seven times as often in rain or a gale, and for ten seconds after a gong or a bell within 350 m.
- **It cracks before it lets go.** About every 45 minutes a block of 1 to 2 m comes down. Six seconds before there is a crack, then pebbles rattle, then a second crack. Then it
  drops, strikes the heap, rolls out, at most 22 m from the wall's foot, and lies there until the next one.
- **What a block does:** lays down whoever it meets while it moves; holes a boat it comes down on.

Two agents told nothing, asked where not to stand or moor: under the pale scars, for "rock fell recently and more will follow". They gave them weeks to a few years, and the
wall centuries. At the Door from 600 m and a kilometre the second saw only a pale blotch and would not have read it as danger. They called the bench's trees
plastic, the Door's mass from afar clay or crumpled paper, the close rubble broken polystyrene.

## The rule

- An island's cliffs are cut in stretches of 40 m. A stretch may be fresh where the face is steep and 14 m tall or more, cracked through, best undercut by the sea, with no way, camp or
  landing within 26 m of its foot. The seed ranks them; at most one in 30 is taken, 150 m apart or more (`FreshScars`). At the Door one in 14 or fewer.
- Its hollow is cut in blocks, each to a depth of its own, measured from the wall as it stands (`FreshScar.Bite`, `BrokenCliffs.At`).
- When: the world's clock, cut in slots, and the seed (`ScarFalls`). The same on every machine, however the clock is stepped.

## Numbers

| world 1 | stretches | fresh |
|---|---|---|
| 547 made islands | 11,370 | 227, on 92 of them |
| home, the same in every world | 369 | 3 |
| the Evening Door, the same in every world | 112 | 7 |

**The nearest to home is on home:** its south face, 1.2 km from the village dock on the map, at (-1069, -364), (-862, -371) and (-1228, -311). The next is on the jungle island 6.8 km off.

| triangles drawn | the arch's branch | one basalt | now |
|---|---|---|---|
| the Door, a kilometre off | 39,218 | 37,608 | 22,068 |
| 330 m off | 108,373 | 98,990 | 80,124 |
| in the bay | 150,203 | 140,838 | about 125,700 |
| under the arch | 238,258 | 256,107 | 203,199 |
| **the way up** | 191,031 | 258,924 | **195,975** |

`rock.bin` 5.8 MB, was 7.9. The way up lies where it lay (at most 0.31 m off, no step over 0.84 m); nothing over 1.5 m long touches nothing; all 16,094 stones lie on three places.
To get there the finest shape begins 68 m from the eye away from the arch, where it began at 90 (`DoorRock.ShownTo`).

Home's cliffs: rock triangles from the three eyes of these sheets 1 to 3% more; the plan and all chunks at 4 and 2 m take as long as before, within the noise (about 6 and
2.6 s, 4 cores). The paint's cost in a frame, and the falling stones', are not measured.

## Not right yet

- At the Door the lower part of a fresh heap is a smooth cone with a cobbled paint, for few stones find rest there.
- From 300 m out the Door's mass over the columns is smooth, and close by it is still lumpy clay.
- The sheets of home were drawn before the last small change to the paint of a fresh heap.
- A small dark star, a hole some half a metre wide, shows in the hollow of home's third scar.
- From 600 m the steps of a hollow are few large flat faces.
- A fallen block is drawn, not solid: one walks through it once it lies.
- Old edges are not rounded in shape, only by paint.
- The bushes on the steps (`LedgePlants`, up to 2,000 an island) were seen only as plain balls. Few show from the sea.

## Again

```sh
dotnet build core/Experiments/E1661Scars -c Release
dotnet core/Experiments/E1661Scars/bin/Release/net8.0/e1661scars.dll eyes unity/Assets/StreamingAssets/Cliffs 1:home     # where they are and where to stand
node core/Experiments/E1661Scars/pictures.mjs <out> 1:home <an eye of those> --hours 8,12.4,17.4 --fine
dotnet core/Experiments/E1661Scars/bin/Release/net8.0/e1661scars.dll census unity/Assets/StreamingAssets/Cliffs 1 0 547     # 15 minutes
```
