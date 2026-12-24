# Dry sand that runs at the ankles when it blows (#1731)

**The question:** would dry sand running over a beach (thin snakes, more of them in each gust, none where it is wet) show
someone ashore how hard it blows, from where, and a gust coming, where now our sand lies still in any wind?

**The answer: yes, take it.** `-running-sand`, on for everybody since the curator judged it (2026-12-24). Films beside this page
(`sheet.jpg` a moment of each): `landing-fresh`, `landing-strong`, `cay-noon`, `cay-low-sun`, `gust-coming-on` and `gust-sand-as-today`.

## Is it a sign?

Two strangers (agents told nothing of the game) were given stills of bare sand, no sky, palm or water, in opposite orders.

| | Really | The first | The second |
|---|---|---|---|
| 13 to 20 m/s, runs | blows from 10:30 to 4:30 on the clock | strong to gale, 16 m/s; 10 to 4 | strong, 13 m/s; 10:30 to 4:30 |
| 9 to 12 m/s, runs, a gust 1 to 3 s off | the same | fresh to strong, 10 m/s; 10 to 4; "stronger, within a second or two" | fresh, 8 m/s; 10:30 to 4:30; "stronger, within a second or two" |
| the same wind, today's sand | the same | none or light; no direction; no sign | none or light; no direction; no sign |

Both put the three in the right order. It is two readers, of stills and not of film; the issue asks for eight in ten people.
What they found wrong: ribbons that kinked like smoke, no grains, smeared streaks near the eye (all three mended after, and
not shown to them again), a paint-like flatness in the strong film, and a grass tuft that stands stock-still (the bench's; see below).

## What was built

- **On the ground** (`RunningSand.hlsl`): snakes some 0.2 m wide and a metre apart that ride the wind at 5 m/s, bent by a slower layer so that they writhe,
  begin, end, split and join; pale over sand a little darkened, their shadow beside them; lit as sand in the air is, so a low sun ahead makes them the brightest
  thing on the beach. They take the game's own gusts (`GrassWindAt`, once a corner). From 7 m/s; full at 15; from 12 to 22 a low sheet joins them. None on wet sand; more up a windward rise, fewer down a lee one.
- **A hand high:** none added. Sixteen soft cards 0.38 m high, tried at 16 m/s and taken out, moved 1% of the picture's dots at noon and 4% against a low sun by more than 3 in 255: sand
  before sand cannot be seen. The ground does it by being seen 5 cm up and thicker the flatter one looks through it. What only cards would give is sand passing before a leg or a log.
- **Shelter** (`SandShelter`): a small map round the eye, laid from the rocks, driftwood, the cay's logs and the huts, made again as the eye goes 10 m or the wind turns 5 degrees.
  The same map lays a little pale sand in their lee and at their foot: colour only, no height. Palms, chests and people shelter nothing.
- **Footprints** are smoothed over by blown sand: gone in about a minute at 13 m/s, two and a half at 9; the soft sand's shallow marks too, heaps never.
- **Heard:** the dry grass's own whisper (`WoodRecipes.Grass`), low and upwind, by the gust over the ears, only over dry sand.

## What it costs

- A calm beach, low detail, or the switch off: not compiled in (`SAND_RUNS`), nothing asked. The land has a word more to compile, which doubles its forms.
- When it blows: 1 texture read more (37 for 36) and at most 959 sums on the land's 18,805, counted once each, and only on dry sand within 70 m.
  On the software driver 120 frames of bare sand took 38 s with it and 38 s without. **Not measured on a graphics card.**

## What waits for Unity

- The time a frame, the hiss by ear, and the prints smoothing over in play: compiled for Unity and held by plain tests, never run there.
- In the films the grass, palms and sea are held still or left out: that is the bench, and in the game they move.
- The gusts travel with the clouds, not always with the wind. The films' wind blows the way the gusts go; where the two differ, the front of a gust crosses the snakes aslant.
- The bench has no beach at the dock itself: the "landing" is the home island's own beach beside the village.

## Found on the way

- The sea bench drew every beach but the village's as trodden village earth (a white map where there is no village), so none of the beach's own look showed: mended here. Pictures taken by it since that map came in are worth taking again.
- Its sun's shadows striped the sand at a low sun: its bias now grows as the sun sinks.

## Again

```sh
node tools/sea-bench/bench.mjs draw --beach cay --along 6 --inland 14 --up 1.65 --face 60 --pitch -9 --weather humidity=0.3,wind=3 --hour 16.9 \
  --world 2461 --set _BeachLook=1 --dry --foam held --foam-seconds 0.1 --size 640x360 --sand 12 --frames-filmed 120 --rate 10 --out film.png
```
