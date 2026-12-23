# Rain by what it falls on (#1430)

**The question:** would the rain sound different by what it falls on near the ears (a patter of single drops on the
deck, the sail or a roof; a hiss on open water; a dull drumming on thatch overhead), so a crew hears where they stand,
where now one rain loop plays everywhere, only dulled indoors?

**What was built:** `core/Experiments/E1430` (`RainTrial.cs`), outside the game: four 30 s loops of near drops, each
drop's moment and size from the loop's seed (D2), the big drops rarer, the fall wandering about 35% over seconds:

- **Deck:** 220 drops a second, each a click ringing five plank modes (0.7 to 4 kHz, 2.5 to 10 ms).
- **Cloth** (the sail above): 160 a second, soft thumps of the cloth's modes (160 to 700 Hz).
- **Thatch** overhead: 1,400 small blows a second, low-passed at 800 Hz through two modes (220, 380 Hz): a drumming.
- **Water:** 6,000 tiny splashes a second and 35 bigger ones, 1.8 to 8 kHz: a hiss.

Each place is the `-sound-2` rain (light and heavy loops crossfaded at full fall) with what is near laid over it: on
the open deck the planks at 1.3 times the far rain's loudness and the sail at 0.35; swimming the water at 1.1; under a
thatched roof the far rain dulled as the game dulls it indoors (`Muffle`, 12 dB down through 450 Hz) and the thatch at
0.8 over it. Beside them the game's rain now (one loop everywhere, dulled under the roof) and behind `-sound-2`.

```sh
dotnet run --project core/Experiments/E1430 -- unity/Builds/sound/sounds2
```

## What was measured

Heavy rain, 12 s each; separate sounds a second by `tools/sound/picture.py`'s `events_per_s` (E1348's measure of what
the ear picks out of the middle band).

| | Drops a second | Over 2 kHz | Middle | Swing | Loudness |
|---|---|---|---|---|---|
| Now, deck or water (the same) | 0.6 | 78% | 4584 Hz | 1.0 dB | -17 dB |
| Now, under the roof | 0.7 | 3% | 703 Hz | 1.3 dB | -50 dB |
| `-sound-2`, deck or water (the same) | 8.9 | 37% | 2141 Hz | 8.7 dB | -21 dB |
| `-sound-2`, under the roof | 8.9 | 0% | 325 Hz | 8.5 dB | -41 dB |
| **New, on the deck** | 26.3 | 30% | 1864 Hz | 4.9 dB | -16 dB |
| **New, swimming** | 6.6 | 66% | 4127 Hz | 3.8 dB | -17 dB |
| **New, under the roof** | 2.8 | 0% | 223 Hz | 4.6 dB | -23 dB |

- **The places come apart as the video's rule says:** on the deck four times the separate drops of the water (26
  against 6.6 a second), and darker (30% over 2 kHz against 66%): drops stand out near a hard surface and melt into a
  hiss over water. Under the roof a dull low drumming (223 Hz), 27 dB louder than the game's dulled rain now
  (almost gone indoors, -50 dB) and 18 dB over `-sound-2`'s, but 7 dB under the open deck.
- **No real recording was measured here:** the T181 rain set holds two rains on a deck (`rain-deck-fs611421`,
  `fs727743`) and two on water (`rain-water-fs572429`, `fs827833`), kept beside the clone on the PC, not in this
  container; Freesound refused this container (403) and Wikimedia Commons rate-limited it. The comparison the issue
  asks for (the patter's drops a second and share over 2 kHz against the deck recordings, the hiss against the water)
  is still to be made with `node tools/sound/sound.mjs numbers` on those files.
- The near layers make the rain swing less (4 to 5 dB against `-sound-2`'s 8.7): their own fall wanders less than the
  far rain's squalls.

## Verdict

**Take it, if the ear can tell the places apart; then Unity.** The numbers say a deck, the water and a roof are
different sounds; the user's test is to listen to the three with eyes shut at `../sounds-listen/listen.html#1430`.

**If taken, the real task:** the four loops in `SeaRecipes` behind the switch (4 x 30 s, about 10 MB as floats, or
shorter loops); `SeaSound` reads what is within a few metres of the ears (on a deck, under a sail, under a roof, in the
water: the player already knows `Sheltered`, swimming and the deck it stands on) and eases each layer's loudness by it
and by how hard it rains, the far rain staying as now; check the deck's patter against the T181 deck recordings and the
hiss against the water ones; the user walks from the deck to the water to a hut in the rain.
