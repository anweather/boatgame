# Oars with a catch, drips and a knock (#1340)

**The question:** would each stroke made as a short blade entry (under 20 ms), a few drips and a wooden knock of the oar
in its pin, a little different every stroke, over a soft water bed, sound like rowing, where the game's is the same soft
one-second swell every stroke in silence?

**What was built:** `core/Experiments/E1340` (`OarsTrial.cs`), outside the game: a stroke of eight takes, each from its
own seed: the catch (a splash 250 Hz to 2.4 kHz dying in 22 ms, with the hollow gloop of the air dragged under at 150
to 280 Hz), the pull's swirl (80 to 320 Hz, its loudness wandering), the blade leaving 0.4 to 0.9 s later with a
smaller brighter splash, the loom knocking in its pin (four modes 620 Hz to 2.3 kHz) at the catch and the release, and
3 to 17 drips a second running off as the blade swings forward. Each take starts up to 0.16 s late; which take, its
pitch (0.86 to 1.14), loudness (0.75 to 1.25) and each side's lag (up to 60 ms) by the stroke's count and side
(`Seeded`). Rowed 24 s, a stroke each 1.6 s, both oars, over the calm sea the game plays with it, beside the game's oars
now and behind `-sound-2` (E1338's five takes), the new scaled to `-sound-2`'s loudness.

```sh
dotnet run --project core/Experiments/E1340 -- unity/Builds/sound/sounds2
```

## What was measured

Over the calm sea (as the real recordings are over water), by `tools/sound/picture.py` (the measure the real ones were
taken with) and by stroke windows:

| | Repeats alike (picture.py) | One stroke against the next | Stroke builds in | Swing | Middle | Under 100 / 100-300 / 300-1k / 1-3k |
|---|---|---|---|---|---|---|
| Now | 0.81 | 0.96 | 13 ms | 9.0 dB | 422 Hz | 36 / 24 / 19 / 9% |
| `-sound-2` | 0.23 | 0.68 | under 1 ms | 5.2 dB | 638 Hz | 22 / 21 / 34 / 16% |
| **New** | 0.12 | 0.77 | 2 ms | 6.2 dB | 502 Hz | 22 / 27 / 33 / 11% |
| Real (T179's two) | 0.20, 0.26 | | | 9.0, 12.2 dB | 444, 910 Hz | 14-27 / 25-46 / 16-30 / 6-20% |

One stroke against the next: the correlation of the log spectrogram (20 bands, 100 Hz to 8 kHz) of each 1.6 s stroke
with the next.

- Against the issue's marks: the catch builds in 2 ms (under 20); but one stroke against the next is 0.77, **not under
  0.7**, and more alike than `-sound-2`'s 0.68: the takes differ in their parts' timing and size, yet share one shape.
  Over the whole minute it never repeats (0.12, real 0.20 to 0.26).
- The bands sit inside the real recordings' range but for 300 Hz-1 kHz (33% against 16 to 30); nearer than
  `-sound-2` at 100 to 300 Hz (27% against 21%, real 25 to 46%).
- It swings 6.2 dB over the sea (real 9 to 12): at the game's oar level the strokes stand too little over the water;
  that is a level for the mix, not the recipe.

## Verdict

**Needs the ear; not clearly better than `-sound-2` by the numbers.** It adds what `-sound-2` lacks in the low middle
(the gloop and the swirl) and is nearer the real bands, but its strokes are no more varied from one to the next. Listen
at `../sounds-listen/listen.html#1340` for whether the blade going in, the knock and the drips are heard as rowing.

**If taken, the real task:** `OarsTrial.Stroke` beside `DeedRecipes.Oar2` behind the switch (eight takes, 12.8 s of
clips), picked by stroke and side as `OarsTrial` does, the side's lag from `BoatRowing`'s own stroke; vary each take's
shape more (the pull's length and the catch's depth), try the oars 3 dB up against the sea; hold it in
`core/Tests.Sound/FeetOarsTests`; the user rows the raft on a calm day.
