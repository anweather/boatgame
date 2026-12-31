# Worn land in the real game

29 and 30 December 2026, on the PC, 2560x1440, midday, world 1, `-all-new` with and without `-old-land`. In every sheet today is left and the new land right, from the same eye. The full-size sheets lie on the PC beside the build, in `unity/Builds/old-land-1/pictures/`.

**In short: better on all five islands, but not ready to switch on for everybody.** On the pine island the sea shows through holes in the new hillside (below).

## Each island

| Island | From the raft | From the beach | From the highest view | From above | Verdict |
|---|---|---|---|---|---|
| Moor `538247296` | a little better: a real hill with a valley in it | better: a hill stands where nothing rose | better: a stepped path, a valley, a stream | better: ridges and hollows; the stream shows as pale blocks | **better** |
| Jungle `537591808` | much better: dark ledges through the trees | the same, a little rock above the trees | better: trees on a crag with the sea behind | much better: bands of rock round the hill | **much better** |
| Rust ridge `539033568` | much better: a crag with a flat green shoulder | the same, the crag is hidden | better, though the path that lay below is gone | much better | **better** |
| Palms `537591840` | better: a taller hill with a shape | better, but the rock patches look like bites out of the grass | the same | better, with the same bites and jagged rock hems under them | **better, the rock needs work** |
| Pines `537460770` | better: a crag in the middle | better: grey rock above the trees | better: a stepped path, a valley with water | much better | **better, but it has the holes** |

![Moor](unity-moor.jpg)
![Jungle](unity-jungle.jpg)
![Rust](unity-rust.jpg)
![Palms](unity-palms.jpg)
![Pines](unity-pines.jpg)

The first rust island tried was a tableland (`538902560`), and there the new land was **worse**: a grand flat top became a small broken peak. Rust tablelands now stay as they are today.

## Mended here

- `f0e5265f1`: a rust tableland stands as today. Green ground is no longer worn down to sand (the palm island's second isle had become a wide ring of sand). No lake spills over a gorge's wall.
- `9c702b48b`: the broken cliffs leave the path to the view alone. They had cut it on the pine island and a walker could not get up.

The five sheets were taken on the first of these, before the second; the walks, the timing and the two pictures below on both.

## Still broken

1. **Holes in the pine island's hill: the sea shows through beside the path.** Eye `190 48 74`, looking at `160 46 46` in the island's own frame. They are there after 70 seconds, so nothing is still arriving. The rock as the core makes it (`BrokenSkin`, 1 m) covers all the ground taken out, with and without the second mend, so the loss comes after: where the pieces are cut, joined with the gorge's (`JoinedRock`) or shown. Not proved which. Only this one spot was found, but nobody has looked at every worn cliff.
2. **The palm island's rock** reads as bites out of the grass, with a jagged hem.
3. **Streams** are paint on the ground: a pale smear where one crosses the moor's beach, pale blocks from above. Today's streams look so too; there are more of them now.
4. **From far off** an island first shows a crude pale hill. Around 1.6 km the jungle's new land had pale sheets of it standing through the trees when the raft went away quickly; given half a minute at 2.3 km it melted into the right hill. The rust island still had the crude one after that time. Today has the crude hill too, but no sheets were seen through its trees.

![The path up the pine island](unity-pines-path.jpg)
![The holes](unity-pines-holes.jpg)

No house or plant was seen floating or sunk, and no stream running uphill.

## Walked

By script from the landing to the view: the moor, 91 m up, and the pine island, 94 m up after the second mend. Today's walker reaches the moor's view; on the pine island it ran into a boulder and stopped, for it cannot walk round things.

## Frames a second

One pass each way, twelve places, nothing else running. The line is 120.

| Place | Today | New |
|---|---|---|
| moor, beach | 72 | 80 |
| moor, view | 163 | 123 |
| jungle, raft | 210 | 200 |
| jungle, beach | 190 | 180 |
| jungle, view | 159 | 122 |
| rust, view | 189 | 144 |
| rust, above | 181 | 181 |
| palms, beach | 200 | 179 |
| palms, view | 209 | 161 |
| pines, beach | 147 | 146 |
| pines, view | 148 | 120 |
| pines, the farm | 126 | 122 |

The high views cost most, and three of them now lie on the line with nothing to spare. The moor's beach is under it both ways.

## How long an island takes to stand

Made afresh, nothing kept from before; the eye is put there at once, it does not sail.

| | moor | jungle | rust | palms | pines |
|---|---|---|---|---|---|
| Today | 15.4 s | 14.1 s | 16.4 s | 17.5 s | 19.1 s |
| New | 21.3 s | 20.8 s | 23.6 s | 19.4 s | 25.3 s |

About 2 to 7 seconds more, far more than the 0.24 s measured for the wearing alone. Not looked into; the jungle has three and a half times as much broken rock as today, which is one likely reason.

## Memory

After the same flight over the five islands Windows shows 19.8 GB with the new land and 19.5 GB without; the game's own share is 6.6 and 6.3 GB. About 17 GB is there within the first minute, before any of these islands. In a ten-minute flight it was level from about the fourth minute. So it belongs to the game's start, not to this switch, and it was not seen to keep growing. The cause was not looked for.

## Again

```sh
dotnet run --project core/Experiments/E1770Old -c Release -- try 1 538247296 > eyes.isle.txt      # the eyes; `walk 1 on <key>` the path, `leave 1 <key>` going off
node tools/measure/land/home-try.mjs eyes.isle.txt out/ --minutes 20 --all --build <Boat.exe> -- -old-land
```
