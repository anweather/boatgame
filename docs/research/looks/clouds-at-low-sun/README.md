# The clouds at a low sun: soft heaps, a real hole, the glow behind the deck

Brief 686, 31 December 2026, branch `look/clouds-at-low-sun`, from 680 (`look/deck-holes`) joined with 678 (`look/sea-from-high-second`). Issue #1762. **No Unity was here:** all pictures are the sky bench's, by the game's own shaders. Nobody has flown it and no frame was timed.

**In short.** After sunset a heap is one soft body, blue-grey at its foot and rose above, with no bright rims. The hole in the grey deck has a wide soft edge and quiet blue sky in it. The brown stain before the deck is gone. Noon and moonlight are the same to within 1 of 255. Six strangers, not told which was which, chose the new picture in every pair. **Not right yet:** at the very moment of sunset the heaps still have some waxy lumps, and half-covered skies close their gaps as dusk goes on.

![Heaps, before and now](1-heaps.jpg)

## 1. The heaps

One light drew the outlines: a "burning edge", a red light put only where the cloud is thin. Thin places are the rims of the folds, so every fold got a rim.

![One thing taken away at a time](3-one-thing-away.jpg)

An outline is a dot within a heap that is at least 7 % brighter than the dots on both sides of it.

| 12 minutes after sunset, 480x270 | Outlines |
|---|---|
| as it was | 7.5 % |
| **without the burning edge** | **1.7 %** |
| without the afterglow's own light | 6.5 % |
| without the violet breath | 7.2 % |
| without the darker foot | 7.5 % |
| without the day's light under it | 8.0 % |

I took that light out and wrote the heap's dusk light anew: one colour below, another above and toward the glow, going over across the whole heap. It also comes in sooner, so the gold rims of the day are gone by sunset.

| The heap of the pictures above, 800x450 | Before | Now |
|---|---|---|
| at sunset | 25.9 % | 9.2 % |
| 10 minutes after | 16.4 % | 2.3 % |

## 2. The hole, and 3. the deck

![The hole and the deck, before and now](2-hole-and-deck.jpg)

- **The edge** is 13.8 dots of the clouds' picture wide, from 3.4: **four times, not the 5 to 10 asked.** It was not only `CastDensity`: this hole lies between the heaps' flat decks and a storm's body, so all of them are softened, at a low sun only.
- **The brush strokes** were the high veils' fibres, drawn out long near the horizon. In a grey evening the veils are smooth now, and the sky in the hole is a little paler.
- **The brown stain** was the sun's haze laid before the deck. It shows only through the deck's thin places now, as does the rose. The deck has light and dark rolls, so it lies less flat.

## 4. Two hundred views

![Five covers, five times, four heights, two ways](5-two-hundred.jpg)

The most outlines in any of a row's eight views, in per cent (320x180):

| Cover | sunset | 10 min | 20 min | 30 min | first light |
|---|---|---|---|---|---|
| 0.2 | 2.7 | 0.6 | 0.7 | 0.2 | 1.4 |
| 0.5 | 7.0 | 2.4 | 0.0 | 0.6 | 1.2 |
| 0.65 | 2.8 | 2.3 | 3.0 | 0.4 | 0.9 |
| 0.8 | 1.5 | 1.1 | 0.1 | 0.2 | 0.5 |
| 0.95 | 0.9 | 1.1 | 0.2 | 0.0 | 0.7 |

Sunset is 18:00, first light 5:45. The hole and the 0.65 deck above are at 6:36, after sunrise, as in 680.

## 5. What it costs

Sums and texture reads for one dot of the screen, the whole sky:

| | Before (680 and 678) | Now |
|---|---|---|
| heaps at sunset | 13,328 and 201 | 11,109 and 172 (17 % less) |
| heaps, 10 minutes after | 12,350 and 181 | 10,133 and 153 (18 % less) |
| the hole | 8,811 and 134 | 8,654 and 133 (2 % less) |
| half cover, 10 minutes after | 3,455 and 52 | 2,739 and 44 (21 % less) |
| cover 0.65, just before sunset | 4,298 and 71 | 3,213 and 57 (25 % less) |
| noon | 7,559 and 107 | 7,584 and 107 (**0.3 % more**) |

Soft edges cost more by themselves. They are paid for at a low sun by longer steps through the cloud and by asking the light less often. Longer steps can show as grain in motion; that was not looked at.

## Beside photographs

![](4-beside-photographs.jpg)

NASA, KSC-02pd1118, 2 July 2002, and NASA/Jim Ross, ED04-0056-072, 6 March 2004, from NASA's image library (free to use by NASA's media guidelines; the library's entries name no licence). The real clouds are bluer and have more light and dark in one body than ours.

## Strangers

Three, twice, new ones the second time; A and B were mixed.

- **Both rounds:** all chose the new picture in all six pairs. The old heaps were "raw meat", "molten brass", "burnt popcorn"; the old hole "a ghost" or "a witch's hat" in torn paper.
- **Marks of 10, second round, old to new:** heap after sunset 2 to 3, now 7; at sunset 2 to 3, now 7 to 8; half cover 3 to 4, now 7 to 8; the hole 1 to 2, now 4 to 5; the 0.65 deck 2, now 5.
- **After the first round** I softened the storm's edge at the hole's right, made the lumps less waxy, and gave the morning deck some warmth.
- **After the second round** I lengthened the steps for the cost and slowed how the gaps close after sunset. **No stranger has seen that last change.**

## Not right yet, worst first

1. **Half cover closes as it gets dark.** From 10 to 30 minutes after sunset the clouds hide 71 % and then 93 % of the sky toward the glow. The soft edges thin the clouds, and they go before the moon takes over. The open skies are opened by the same rule as the sun sinks.
2. **At sunset** the heaps near the glow keep pale, waxy lumps. With the sun still up, 6 minutes earlier, the old gold rims are all there: the new light begins as the sun touches the line.
3. **In the hole** a dark spike hangs from above, and the strip of orange cloud under it has a hard slanting top. All strangers named both. The strip was there before.
4. Large dark heaps away from the glow are rather flat.

## What comes next

1. Fly it in Unity from 17:45 to 18:45 at half cover: does one see the gaps close, and is there grain?
2. Keep the clouds' size the same while their edges soften, so that nothing closes.
3. The gold rims in the last hour before sunset, by the same count.

## Proved

- `heaps-at-dusk.test.mjs` (new) fails on the old shaders (12.6 %) and passes now (2 %). `deck-holes.test.mjs` passes; it needed `SKY_BENCH_FAIR=30`, which 680 did not say, and sets it itself now.
- The sky bench's other tests pass, but for one: `no-scissor.test.mjs`, a shower at noon, 4.4 dots where 5.7 are asked. **It fails the same, 4.4, on the shaders of before.**
- In flight no dot of the clouds is a broken number or far too bright: `flight.test.mjs` (2 of 2), and two flights of 90 frames at dusk, 10 and 24 minutes after sunset.
- The sky's 830 .NET tests passed after the first piece; no plain code has changed since. All 88 assemblies and the 13 shaders compile for Windows and the Mac. The lint ends "no errors".

Again: `node tools/sky-bench/low-sun-views.mjs <folder> --sheet a.jpg --count` (some twelve minutes).
