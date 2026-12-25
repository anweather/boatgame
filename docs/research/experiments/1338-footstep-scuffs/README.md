# Footsteps as scuffs (#1338)

**The question:** would steps made as a heel and a toe 40 to 80 ms apart with a scuff after, shaped by the ground
(wood rings at a few hundred Hz with a click to 3 kHz, sand a dull crunch at 100 Hz to 1 kHz), sound like feet, where
the game's sound like a drum and a tick?

**What was built:** `core/Experiments/E1338` (`FeetTrial.cs`), outside the game, six takes each, which take, its pitch
(0.94 to 1.06) and loudness (0.8 to 1.2) by the step's own count (`Seeded`):

- **Deck:** the heel's blow and the toe's 40 to 80 ms later ring eight plank modes (95 Hz to 1.9 kHz, 4 to 60 ms) and
  click; between them and after the toe the sole scrapes (friction noise 0.7 to 2.5 kHz).
- **Sand:** no ring: tiny grain slips (up to 3,200 a second) whose rate follows how hard the heel and then the toe
  press, through a two-pole low-pass at 380 to 560 Hz, over a soft thud at 130 to 240 Hz.

The same program walks 8 s at 1.5 m/s with the game's steps now and behind `-sound-2` (E1338's `Boards2`, `Sand2`),
the new takes scaled to `-sound-2`'s loudness, the game's creak under every fourth deck step in all three.

```sh
dotnet run --project core/Experiments/E1338 -- unity/Builds/sound/sounds2
```

## What was measured

| | Middle | Under 100 Hz | 100-300 | 300 Hz-1 kHz | 1-3 kHz | Starts in | Hits in a step |
|---|---|---|---|---|---|---|---|
| Deck now | 126 Hz | 63% | 32% | 5% | 0% | 11 ms | 1 |
| Deck `-sound-2` | 361 Hz | 5% | 52% | 38% | 4% | under 1 ms | 3 (74 ms apart) |
| **Deck new** | 341 Hz | 12% | 40% | 46% | 2% | under 1 ms | 2 (76 ms apart) |
| Deck real (T179; E1338's 412 to 525 Hz) | 404 Hz | 13% | 38% | 39% | 7% | | heel, toe |
| Sand now | 1530 Hz | 8% | 20% | 31% | 25% | 9 ms | 2 |
| Sand `-sound-2` | 509 Hz | 18% | 39% | 31% | 10% | 30 ms | 2 |
| **Sand new** | 316 Hz | 10% | 53% | 34% | 3% | 7 ms | 3 |
| Sand real (T179; E1338's 350 Hz) | 364 Hz | 5% | 53% | 40% | 1% | | |

Hits: peaks in the first 150 ms of a step's loudness (1 ms frames, smoothed over 9 ms) within 12 dB of its loudest,
25 ms or more apart, after a dip of 6 dB.

- Against the issue's marks: the bands are within 10 points of the real recordings' for both (deck 12/40/46/2 against
  13/38/39/7; sand 10/53/34/3 against 5/53/40/1), each starts under 10 ms, and a deck step shows two hits, heel and toe.
- Against `-sound-2`: the deck is about as near (its low end now matches, its 1-3 kHz scrape is fainter: 2% against
  real 7%); the sand is nearer (316 Hz against 509, real 364; 3% over 1 kHz against 12%).
- Wading and the knocks (also in #1338's write-up) were left as `-sound-2` has them: they already met the marks.

## Verdict

**Needs the ear.** By the numbers both are as near the real steps as anything so far, the sand clearly nearer than
`-sound-2`. Whether the deck's scrape is heard and whether the sand reads as dry sand is the ear's. Listen at
`../sounds-listen/listen.html#1338`.

**If taken, the real task:** put `FeetTrial.Deck` and `Sand` beside `DeedRecipes.Boards2` and `Sand2` behind the
switch (six takes each, about 4.5 s of clips), pick the take, pitch and loudness by the step's count as `FeetTrial`
does (`StepSeed` belongs in `Seeded`'s use as `DeedRecipes.StepSeed` does); hold the bands in
`core/Tests.Sound/FeetOarsTests`; the user walks the deck and the beach.
