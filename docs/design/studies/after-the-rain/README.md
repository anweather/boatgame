# After the storm the island runs with water (#1748, #1749)

`-after-the-rain`, on for everybody since 26 December 2026 (`-not after-the-rain` leaves it out). When rain has fallen on a high island, thin white falls hang in the gullies of its cliffs, its streams run brown and
high, and the sea before their mouths is stained. How much, and for how long, follows from the clock and the weather's own past.

| Look at | |
|---|---|
| `four-km.jpg` | an island of 313 m from 4 km: before the rain and during it; as it ends and 10 minutes after; 90 minutes after |
| `one-side.jpg` | from 1.5 km: rained on all over; rained on at one side only, 2 minutes after |
| `ford.jpg` | a broad island's stream before, and 10 minutes after the rain has gone |
| `brown-fan.jpg` | the stain from a mast, and from 140 m up |
| `evening-door.jpg` | the Evening Door in the great storm, drawn before the last round: only the lower halves show (below) |

The pictures take 18 minutes of full rain (the Door 38), a middling storm of ours. In the fan's picture the mouth was set by hand on the
bench's rough outline of the island.

## Would a crew turn the boat?

Three strangers told nothing saw the island rained on at one side: **all three said rain, by the falls alone**, two would change course and
the third might steer closer. All three told the island before from after. None could say how long ago better than "lately" or "some hours".
Their complaints were that the falls were ruler-straight and alike, the stream could be a dirt road, and the stain a reef; the curator's, that
falls began in the middle of a wall, the stain was a carpet and the ford a cloth.

After that every fall comes from the rim, wanders and spreads at its foot; the stain is a tongue pulled aside by the drift, sharp and foamed on
one side and frayed on the other; the stream has wet banks and shines. A fifth stranger saw this last round (a fourth the one between): the
ford is "a brown, muddy stream, rain or a flood upstream", and they would wait or wade with care; the falls are "heavy rain"; the stain from a hill is "muddy
run-off after heavy rain". **From the mast it is still first a sandbank and only then mud.** Still said to be fake: no spray where the
falls land, no river seen feeding the stain, no deep bed under the stream.

## The rule (`LandPlan/RunOff.cs`)

- 75 mm of rain an hour at full strength, half of it running off, each patch as late as its way down is long and flat. A quarter seeps out
  of the soil over some ten minutes. That is mine and not the note's: it is what leaves some falls ten minutes after.
- `Gullies` finds, on the island's ground, where 500 m2 or more drains together down a slope over 12 m high, and follows it up to the rim: 96 falls at most.
- The rain is asked at five places of an island, so a storm's edge crosses it.

| falls that run after 10 minutes of rain, seed 1 | as it ends | 5 min | 10 | 30 | 90 |
|---|---|---|---|---|---|
| home | 96 | 37 | 31 | 8 | 0 |
| the forest island | 66 | 7 | 5 | 0 | 0 |
| the Evening Door | 96 | 39 | 25 | 0 | 0 |
| jungle table mountain, 313 m | 96 | 73 | 59 | 26 | 10 |
| cone with valleys, 252 m | 96 | 28 | 9 | 5 | 1 |

- A broad island's stream (1.5 km2, a bed of 5 m) by this rule and by the note's sums. Mine comes later after a short rain, because the test's
  ground lies mostly far up the valley:

| rain | highest after the rain's end | the note | how deep | the note | over the knee, minutes from the first drop |
|---|---|---|---|---|---|
| 9 minutes | 32 min | 14 | 49 cm | 41 | 36 to 42 |
| 18 | 23 | 8 | 70 | 64 | 13 to 51 |
| 38 | 3 | 2 | 97 | 96 | 13 to 71 |

- A ford (`RunOff.Ford`): dry, wet, to the knee, wait; how much it hinders a walker (`Hinders`). Only a rule: nobody is slowed or carried yet.
- Its sound (`RunOffHeard`, `Sound/StreamsHigh`): the world's running-water loop, heard up to 220 m off, before the water reaches the knee.
- **Home's waterfall** (always, no switch): it is as full as the mean of the last four minutes asked for (`FlowPast`), so whoever joins sees
  what the others see. Before, it crept from whatever it was when one began to look.

## What it costs

Counted here, on no graphics card: 1,000 to 4,000 triangles an island for the falls, one mesh and one draw, none while it is dry. The sums run on a
worker: up to 2.8 s to find the gullies of the largest island once, under 2 s for the first look at its past rain, about 0.5 ms a second after. The sea's part
is compiled in by `SEA_MET`, the sea's one word for what is met (`LooksCompiled.RunOff`), on only while a stain is in the picture and within 3 km, fading over the last 600 m; its own word doubled the sea's variants in a build and is gone.
Frame time, in the game: `docs/research/looks/brown-water/`.

## Not done, and known

- Seen in the built game since: `docs/research/looks/brown-water/`. There the stream over home's beach was a grey strip that ran on up among the trees; a stream with no bed of its own is now a shallow
  brown rill on the sand alone, and the stain's front is thin and frayed with a few short threads of foam.
- **From 8 km the haze hides the falls.** They show from 4 km and nearer.
- The Evening Door: 96 falls are found, but the bench draws an older stand-in for its rock, which hides their upper halves. Look at it in Unity, and
  join it with that island's own blown falls (`look/1660-how-high-the-door-is`).
- A weather held by hand (a forced storm) makes no run-off: only the world's own rain does.
- No foam or leaves on the water, no wood at the mouth; the falls have no spray where they land.
- The river painted on the ground stands at its full height in dry weather, as before.

Again: `dotnet run --project core/Experiments/E1748 -c Release -- falls 1`; pictures: `node tools/ashore-bench/bench.mjs draw 1 537591792 out/ --eyes off4000:200~near --rained 18 --since 10`;
the stain: `--fans`, and falls on a `--land` of the sea bench: `--run-off` (both in `tools/sea-bench/README.md`).

**Tests:** the whole suites of the sea, the world, the sound, the materials and the land pass; the islands' plan has two failures
(`TheWallBesideItIsTheRingsRock`, `TheRockIsWetWhereTheWaterFalls`) that the base, `stack/1224-after`, has just so. The sky's whole suite was
not through in the time given: its new and its nearest tests pass.
