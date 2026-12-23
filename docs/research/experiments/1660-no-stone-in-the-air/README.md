# #1660: no stone in the air

What a cliff cannot hold up has fallen, and what has fallen lies. In every sheet **before is above, after below**, from the same eye. Drawn by the experiment's
own ray tracer with plain paint, not by the game; nothing here has been seen in Unity.

1. [The Door's inner walls](1-the-door.jpg): the ten metre arm between two towers, the flakes on the left tower, a top beside its tower.
2. [The Door from above the arch and from the boat](2-the-door-from-above-and-from-the-boat.jpg).
3. [Home's foot](3-homes-foot.jpg), 1.6 m up, two metres from the stones.
4. [From the boat](4-from-the-boat.jpg): home, seed 5's moor, seed 2's jungle. Broken, not combed.
5. [Close in](5-close-in.jpg): the birds' rock and the moor from 40 m, the jungle's beach.

## The rule

1. Rock with rock under it all the way down stands, and so does the heart of the mass, 3 m in from any air.
2. All else juts out. It is followed from its tip inward; at each section the weight beyond it, times how far out that weight lies, is set against the faces the
   section shares and how tall it is. A shelf 2 m thick stands out about 2 m, one 8 m thick about 4 m.
3. Where a section fails, all beyond it falls and weighs no more; a block that lost two fifths of itself goes whole, along its cracks (the Door only).
4. Asked again of what is left, nothing more falls. What fell near by is gone from the far shapes.
5. A loose stone sinks or tips until it touches in three places or more with its middle between them, and lies a hand deep in no other.

## Numbers

SEEDSTABLE

A stone without a hold is counted on the drawn rock as cubes: half a metre on the islands, one metre on the Door. On an island that is a stretch 128 m
wide round its tallest face, on seeds 1 to 20: home and four made islands each, the highest of four of the five rocks. `core/Tests.Landplan/NoStoneInTheAirTests` holds it.

## Again

```sh
dotnet test core/Tests.Landplan -c Release --filter "FullyQualifiedName~NoStoneInTheAirTests"      # all twenty seeds, about 25 minutes
dotnet build core/Experiments/E1660Stands -c Release                                               # e1660stands door | stand | eyes | see
node core/Experiments/E1660Door/run.mjs make <a folder for its steps> sheaf 1 <out> unity/Assets/StreamingAssets/EveningDoor   # the Door's file, about 8 minutes
node core/Experiments/E1660Door/run.mjs from <folder of rock.bin> <pictures> <name:eye,look,lens>
```
