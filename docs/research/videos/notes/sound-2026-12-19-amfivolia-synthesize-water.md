# How to synthesize realistic water (Amfivolia)

https://youtu.be/jW1YvzHvCrU, Amfivolia (26k followers), 2025-01-13. 149k views, 12.9k likes (8.7% of views, very
high), 405 comments, 20:37.

Picked as the second note of the sound theme, the least covered: a well-made tutorial with its result playing all
through it, very well received for its kind, from a channel no note has read. It builds flowing water and rain from
nothing but tones and noise, which is the very thing our sounds are (made from numbers, `Noise`), and the thing the
user's ear rejected once (the bubbles of #1335 sounded "weird"). It is a sound designer's craft in a DAW, not physics,
so its numbers are by ear and by matching recordings.

- **Tags:** sea-and-wind-sound, world-sounds, sound-in-space

## What it teaches

- **Listen first, in three bands (1:06 to 2:10).** Water recordings are taken apart into lows, mids and highs, and in
  each the drops' density, loudness, spread of pitch and length are noted. Every later step is matched to that,
  band by band. A recording's own background noise is part of its sound, and a soft noise floor of its own imitates
  where it was recorded.
- **The drop (5:20 to 7:55).** A drop striking water traps a bubble; the bubble shrinking makes the plink, its pitch
  rising as it goes. Made as a pure tone with a real drop's loudness envelope and a rising pitch curve; then each of
  the start pitch, loudness, length and curve drawn from the spread of a set of real drops, a resonant high-pass
  moved at random over each, and a short burst of noise under its start.
- **When drops fall (2:26 to 5:08).** A trigger chain decides the moments: random rates, a density knob (the share of
  triggers let through), and echoes of the triggers with random time, loudness and pitch, their feedback gated on and
  off so echoes never pile into a machine-like buzz.
- **Flow is nine bands of drops (8:00 to 11:50).** Nine chains run side by side, each making drops for its own band
  (three from 2 to 16 kHz, four from 250 Hz to 2 kHz, two from 25 to 250 Hz) with its own density, filtered so each
  band's drops roll off at its edges, plus a tenth of background noise. The water's colour is set by turning the
  bands' densities, each matched to recordings in that band.
- **The rougher the water, the more noise (12:00 to 13:55).** Turbulence and water hitting things make a noise whose
  slope over the spectrum is the water's signature; the more chaotic the water, the more of its sound is that noise
  and the less are distinct bubbles. A waterfall starts as white noise shaped to a recording; rain is the same noise
  under countless drops, and the share of distinct drops depends on where the ear is: near a hard surface the drops
  stand out.
- **Stack one clip (14:10 to 16:40).** The trick that made his water full: the same clip played several times, each
  copy from another start offset and with its own pitch or frequency shift, gain compensated. Denser and less
  "singular", and far cheaper than more generation.
- **The place (16:40 to 19:20).** Far water is quieter, loses its highs first and narrows from wide to a point in
  stereo; reverb of the space, convolution for a real place's response together with an algorithmic one for control.

## Against ours

- **Ahead:** ours makes every water sound at run time from a seed in plain code (`SeaRecipes`, `WorldRecipes`), held
  to real recordings by measured numbers and a fingerprint (E1335, E1348, T181), where his is tuned by ear in a DAW
  and rendered once. And ours already reads the game: the surf crashes and runs up the sand on the breaking waves'
  own phase (`SurfHeard`), the wind and the rain swell with the game's own gusts heard 1.5 s early.
- **Level:** the -sound-2 stream is already his idea of flow as many tiny events (about 750 a second, `StreamGrains`),
  its middle band filled to the real stream's share; the waterfall is broad noise shaped to recordings, as his;
  all fires share one clip each from its own start, a small case of his stacking (`WorldRecipes.FireStart`).
- **Behind, the drop:** our first bubbles (E1335 round 1) were one kind of drop over one band and read as blips and
  fizz; his are nine bands each with a density matched to that band of real water, each drop varied over a real
  set's spread, with a noise transient and a wandering high-pass. We swapped the bubbles for noise instead of trying
  that. Comment on #1335.
- **Behind, rain by place:** our rain is one mix of a light and a heavy loop wherever the ears are, only dulled
  indoors (`SeaSound.Sheltered`); his rule says it should be a patter of drops on the deck or under the sail and a
  hiss on open water. A crew would hear where they stand and how the rain lies on the boat. #1430.
- **Behind, water by its roughness:** one stream clip plays at every point of the stream, though we render both a
  babble and a plain noise (`StreamPlain`) and could crossfade them by how steep the bed is there. #1431.
- **Behind, cheap density:** our -sound-2 loops are 238 s (about 21 MB as floats) to stop them repeating; his stacking
  of one clip at offsets and detunings might do it with a short clip. Comment on #1336.
- **Behind, distance:** besides losing highs (#1414, open), a far sound narrows in stereo; ours keeps each voice's
  spread whatever its distance. Comment on #1414.
- **Not for us:** the MIDI tooling and the physical piano model's sound field (19:00) are DAW tricks; convolution reverb
  of recorded rooms rests on recordings, against made from numbers unless T181's recordings rule (D58) stretches to it.

## Experiments

- #1430 rain heard by what it falls on near the ears: a patter on the deck, the sail or a roof, a hiss on open water.
- #1431 a stream's sound by how rough its water is there: babble on a slow run, broad hiss where it drops.
- Comments on #1335 (the drop done his way), #1336 (stacking one clip at offsets) and #1414 (stereo width by distance).
