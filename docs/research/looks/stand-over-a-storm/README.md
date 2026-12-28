# Stand over a storm (brief 354)

The game's own clouds, drawn by the sky bench from 2,250 m (`node tools/sky-bench/above.mjs take <folder> --set stand`). **[Twelve seconds of the night, with its thunder](twelve-seconds-of-night.mp4)** ([frames of it](night-film-frames.jpg)).
The last round at full size: [far at sunset](round-6/far-sunset.jpg), [far by night, a flash](round-6/far-night.jpg), [near at noon](round-6/near-noon.jpg), [over the mountain](round-6/over-the-mountain.jpg),
[under one's feet](round-6/under-ones-feet.jpg), [gone](round-6/gone.jpg). The rounds before are in `round-1` to `round-5`; round 6 mends what the curator's note of 05:30 and the last stranger found. Rounds 1 to 3 have "over the mountain" at four in the afternoon, the later ones at half past nine with the sun behind the storm.

## What was wrong, and why

| Seen | Cause | Now |
|---|---|---|
| Two boxes beside the tower | The weather map's coarse heaps, left standing in a ring round the storm and cut where the clearing round it ends | Cleared. Behind the tower a line of six younger ones, each lower and farther out, leaning with the wind |
| A dark hole in the tower | One of those heaps, standing before it | Gone with them |
| (Found on the way) No storm past 22 km from above | The far drawing is made for the sea alone, and the near one ended there | Drawn out to 42 km, fading to 56 |
| Pale rags at night, a flat sheet | The old picture's flash was set where no tower stood. The game's own would hardly have shown either: the kept picture from above gave way to 6% of a new one a frame | Three places in the tower light up one after another, low to high; the picture gives way at once for 0.6 s |
| No anvil | A thin veil only, and flat grey sheets of the map | Thick, with an underside, over one's head from 15 km, frayed downwind |

**What one sees from above of the shelf and the rain:** nothing of the rain, which is all under the floor. The shelf cannot be seen either, but what lifts it can: the floor stands up in an arc before the storm, 620 m at the most.

## Where a flash glows

Looked at, not kept: three NASA photographs from the space station, `iss047e009593`, `iss036e022863` and `iss071e606709`. In all three a small core burns white, a blue-violet skirt lies round it, and the rest of the storm
stays dark. No film from an aeroplane was found that a program may read, so how the light runs from stroke to stroke is the game's own timing of its lightning, not a measurement.
Here: white within about 850 m of the glow, violet outside; the folds glow and the heads before them stay darker; the floor takes light from a glow above it on the sides that face it, and from one below it where it is thin.

**The thunder in the film** is the game's own (`ThunderSound`). The flash under the floor at 1.0 s is 2.4 km off, so it is heard at 7.9 s. The other flashes are 13 km off and more: theirs would come after 40 s, past the film's end.

## The storm that comes over the mountain

The floor darkens in the storm's shade, its arc rises, and **as the arc comes over a town at 2,250 m the town is in the cloud**: the floor closes. Two towers spring up ahead, to 4,200 m. No picture is made from inside the cloud: it is white all over.
**The torn floor afterwards is the weather's, not a new rule:** `gone` was drawn with the overcast set by hand to 0.33. Whether the game's own weather clears so after a storm was not looked into.

## From the sea, nothing

Six views from the sea are the same to the byte before and after (`above.mjs same`): all of it is behind the keyword `SKY_STORM_ALOFT`, set only while the eye is over the clouds' base and a storm stands near.

## What it costs

Texture reads a ray, on the mean, 1280 x 720:

| View | before | after |
|---|---|---|
| far at sunset | 970 | 929 |
| far by night, a flash | 1,119 | 789 |
| near at noon | 1,416 | 744 |
| over the mountain | 2,306 | 776 |
| gone | 1,506 | 1,166 |

No milliseconds: no graphics card was here.

**On Windows,** by `fxc.mjs`, on this machine, three programs at once: `march-storm-above` 15.1 s, `march-storm-within` 16.4, and beside them `march-whole-above` 9.4. The same tool gave the three 11.9, 14.1 and 7.5 an hour before, so it swings by a quarter.
The storm's march is 1.6 times the plain one's. By the tool's own rule that is 8.4 to 11.6 s on the user's PC: **over the 8 s asked.** But the curator timed the plain march there at 3.6 s, and 1.6 times that is about 6. Only the PC can say.

## Strangers

Three fresh agents, not people, told nothing; two saw round 3 and one round 5. All knew they were high over cloud and that it was a storm.

- **Would they stay?** Longest at the sunset (two of three) or when it is gone. At the night flash: yes, "for the next flash". Over the mountain, round 5: yes, "the nearness gives real size and some fear". Under one's feet: only briefly, every time.
- All three first thought of an atom bomb or a volcano at the far tower, by night or at sunset.
- After round 3 were mended: hard black patches in the lit tower, paper cut-outs, tower feet of another colour than the floor. Better, but not gone.

## Still false, by the last of them

These were said of round 5. Round 6 has mended the hard patches in the lit tower, the mask in the dying anvil, the dents at the anvil's root and the flat bright cloud under one's feet, as far as I can see; no stranger has looked since.

- Small loose crumbs of cloud by the tower's neck and on its face.
- In the film a flash still shows the tower's bulges as steps, one behind another, each with an edge; the anvil's underside is smooth at noon, over a tower with a cap like a mushroom's.
- "Under one's feet" is the weakest of the six: the tower behind is a flat curtain.
- The near tower "over the mountain" is burnt white at its top and soft close by.
- The floor at sunset looks like rock to all three. It is brief 337's floor, not touched.
- The sea in the holes is the bench's stand-in.

## For whoever takes it

- **The game:** `CloudFeature`, `Sky`, `Lightning` and `StormAloft` do it by themselves. It compiles as Unity would (`unity-compile.mjs`); nobody has seen it run in Unity.
- **Not done, from the curator's note** (docs/work/CURATOR-rounds-1-2.md, point 4): joining this with `look/the-peak-under-the-great-clouds`, and the storm on `pages/clouds`. The brief says never merge and that the page is another's, who was
  pushing to both that hour. The two branches part in five files written by hand: `cloudkinds.mjs`, `clouds.js`, `HeapsDensity.hlsl`, `SkyParts.hlsl`, `SkyParts.cs`; the rest is made anew by `clouds.mjs`.
- **The page:** `tools/walk-page/page/clouds` is made again from these shaders with the clouds that open at once, and its lightning is the new one. Opened in this machine's browser at noon, at sunset and in a flash: it runs. By night a flash
  has stair-stepped edges there, for the page asks one pixel in sixteen. `pages/clouds` was not pushed.
- On the page, the storm seen from the sea has lost the map's flat sheets too, for all its views share one map. The game does not have this: its map is made for each eye.
- If another storm becomes the nearest, the line of younger towers goes over to it at once.
