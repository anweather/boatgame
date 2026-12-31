# Gravel by the streams of every island (#1819, briefs 540 and 546)

Behind `-gravel-streams`, off. Each picture is a pair at full size (1920x1080): today above, the new one below.

**No Unity was here. These pictures are the benches'** (the game's own shaders and islands, a stand-in sea). Nobody has seen this in the game yet, and nothing was timed.

## Brief 546, piece by piece

1. **Rocks far from home stay whole** (`13-rocks-far-from-home`, 40 km out: before on the left, now on the right). A commit of its own, no switch. The slope of a rock's grain was worked out from its place in the world, which past some 12 km is the same from one dot to the next. Leaves cut from their sheet and drifting ice had the same fault and are mended too; the cliffs, the broken rock and the houses were looked through and have nothing of the kind that turns black. A rock's markings lie a little elsewhere on it than before, at home as well.
2. **The torn white cloth was the bench's**: its stand-in sea and its foam. But the game's own sea stood in the same place, as a grey wedge with cut edges, wherever a stream's last metres dip below sea level (`14-the-sea-in-the-stream`: the island laid in the sea bench, before and now; the ground there is a plain stand-in). With the switch the sea now gives way to the stream. What floats is told nothing new. It costs everybody two sums a dot close to a shore.
3. **Cheaper.** Over the same dots, at nine places by the chalk island's streams: 9 to 22% more sums than today, 16% in the mean; it was 11 to 79%. On three ordinary islands 7 to 14%. It reads 1.9 to 5.4 textures a dot more, as before. The picture is the same but for the finest ripples.
4. **The crease** (`04-in-the-wood`) is softer and not gone. The ground there really drops 40 cm from one facet to the next, and no height may move. The water now runs quick and breaks white at such a lip and lies calm between, so the streams have rapids and pools; a straight edge can still be found where the near side hides the far one.
5. **Every island's streams.** Of the 60 islands nearest home, 23 have one in world 1 and 22 in world 2. The lines are asked for through the island's ground, so the worn land of brief 544 works with them unchanged: tried by joining its branch to this one in a copy that was thrown away (`ordinary/13-on-worn-land`; the game's code joined by itself, four lists and tools clashed).

| `ordinary/` | New beside today |
|---|---|
| `01-steep-jungle`, `03-pines-by-a-path`, `08-bamboo` | better: today blue specks in the grass; a path that crosses is now a ford |
| `02-downs-to-the-sea`, `04-big-downs`, `06-palms`, `09-tree-ferns`, `10-cold-grass` | better: today the stream is all but hidden by grass |
| `05-big-jungle`, `07-moor`, `12-rust` (9 m up) | better: today a flat blue stain |
| `11-gorge` | better: today bright blue halfway up the rock |
| `13-on-worn-land` | better; both halves are on the worn land |

None is worse, by my eye. The chalk island's own twelve pairs are brief 540's; only `04` and `07` were taken again.

## What is not right, worst first

1. **Not seen in the game, not timed.** Ripples and white water were seen in still pictures only.
2. **Bushes, ferns and reeds stand in the water** as they do today (`06`, `12`). Now that one sees the water, one sees that too.
3. **Where a stream meets a lake** it stops as today. The game's grass grows over a lake's surface near the eye, streams or not: a fault of today's, not touched here.
4. The gravel is much the same pale stone on every kind of island but for a quarter of the island's own rock.
5. Past 300 m, and at low detail, a stream is still a blurred line, only paler.
6. Of two islands within some 300 m of the eye only the nearer draws its streams.
7. Below a waterfall a stream begins narrow and widens over 24 m.

## What comes next

- The PC: build with `-gravel-streams`, stand by the stream of the jungle island 6 km from home (world 1, key 537067520), walk down it to the sea, and take the frame time with the switch and without. Then the chalk city with `-land-first -life-first`.
- Keep plants out of the water, and grass off the lakes.

## What it costs to make

On this machine's 4 cores 2 to 60 ms an island and 0.2 to 4 MB of pictures for the card; the largest seen (1.7 km, eleven kilometres of stream) 0.2 s and 12 MB. Off: no map is made, no word is compiled in, and nothing of the ground differs.

## Checked

`StoneFarFromHomeTests` (0, 12, 40 and 80 km), `GravelStreamsTests`, `StreamsOnOrdinaryIslandsTests`, `LandFirstTests`; all of `Tests.World`, `Tests.Look`, `Tests.Land`, `Tests.Leaves` and `Tests.Ice`; of `Tests.Islandmaker` the 30 about gorges, valleys, lakes and made islands (the whole of it did not end in the time I gave it), of `Tests.Sea` the 17 about surf and wash. `unity-compile.mjs` compiles all 79 assemblies and the shaders touched; the older compiler takes the painted pass of `Sea`, `CutLeaf`, `IceDrift` and `Grass` in every form asked, and of `Land` two forms with streams (two minutes for the larger, as without them). The lint ends "no errors".

## Again

```sh
node tools/ashore-bench/bench.mjs draw 1 537067520 <folder> --plants --trodden --underfoot --whole --size 1920x1080 --gravel-streams --eyes "run0:20%:4:1.7:12"
dotnet tools/ashore-bench/build/laid/ashorelaid.dll streams 1 60 -gravel-streams      # which islands have streams, and what their maps cost
BENCH_GAME_WIND=1 BENCH_GAME_STREAMS=1 node tools/ashore-bench/bench.mjs draw 21 fresh <folder> --city lived --houses --land-first --life-first --plants --trodden --underfoot --whole --size 1920x1080 --gravel-streams --eyes "run1:120:3:1.7:8,run0:315:5:1.7:14"
```

The other islands of `ordinary/`, in order: world 1 536674352 `run0:40%`, 537460770 `run2:50%`; world 2 536805344 `run0:75%`, 537198560 `run0:35%`, 537067472 `run0:40%`, 536805488 `run0:40%`; world 1 537591776 `run0:30%`; world 2 537460688 `run2:50%`; world 3 536281200 `run2:50%`; world 2 537329760 `run1:40%:7:1.7:14`; world 3 536018944 `run3:50%:6:9:20`; all but the last two with `:4:1.7:14`.
