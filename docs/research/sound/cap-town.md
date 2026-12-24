# The town in the caps' sounds, measured

Nobody has heard these yet. Each clip was measured beside recordings of the real thing (`tools/sound/town.py measure`, the
fingerprint of T181), and three walks through the town as the browser plays them (`tools/sound/walks.mjs`).

**How to read it.** *From the real* is the clip's distance from its real set; in brackets, how far the real ones lie from each
other: under that, it passes for one of them. Strokes are compared by their spectrum alone. *Seam* is the jump where a loop closes, as a
share of the loop's own largest steps: over 1 would click. *Tone* is the highest line over its surroundings; ten real markets'
stretches had 5 to 18 dB. *Beat* is how much the loudness swings at one steady pace.

| Clip | From the real (they from each other) | Farthest off | Seam | Tone | Beat |
|---|---|---|---|---|---|
| market | 2.7 (5.2) | band_kurtosis -0.2 | 0.31 | 6.3 at 3517 Hz | 8% at 1.02 Hz |
| voices | 2.4 (4.3) | band4k -0.8 | - | - | - |
| quern | - | - | 0.37 | 7.5 at 1192 Hz | 55% at 0.81 Hz |
| boards | 1.8 (2.9) | band2k +0.6 | - | - | - |
| hollow | 11.4 (5.4) | band1k -3.1 | 0.46 | 6.4 at 855 Hz | 8% at 0.91 Hz |
| gills | 3.2 (3.3) | band125 -0.5 | 0.36 | 2.3 at 409 Hz | 1% at 0.69 Hz |
| drops | 9.0 (2.4) | band250 -1.6 | - | - | - |
| brook | 1.4 (8.8) | crest -0.2 | 0.2 | 3.9 at 253 Hz | 6% at 6.91 Hz |
| quay | 2.7 (1.3) | band_kurtosis -0.2 | 0.2 | 4.3 at 6564 Hz | 5% at 0.66 Hz |
| adze | 1.4 (9.7) | band2k +0.4 | - | - | - |
| inn | 3.1 (3.0) | spread -0.6 | 0.22 | 8.8 at 7620 Hz | 9% at 0.8 Hz |
| cups | 24.3 (1.3) | band250 -4.3 | - | - | - |
| drum | - | - | - | - | - |
| children | 4.7 (2.7) | spread -0.9 | - | - | - |
| lanterns | 3.7 (5.2) | band1k +0.6 | - | - | - |
| tuff | 1.2 (1.9) | band125 -0.3 | - | - | - |
| moss | 12.6 (1.3) | band4k -3.3 | - | - | - |
| sand | 3.8 (3.9) | centre +1.7 | - | - | - |
| legs | - | - | - | - | - |
| moths | - | - | 0.06 | 2.3 at 7652 Hz | 6% at 0.65 Hz |
| night | 9.9 (9.0) | band4k -3.2 | 0.45 | 3.8 at 2527 Hz | 2% at 1.1 Hz |

- **Meant to be off:** `hollow` and `night` are only the low part of real recordings, `moss` has its crackle taken off, `quern`
  swings once a turn of the hand.
- **The set does not fit:** `cups` and `drops` are held to whole rooms and caves, low rumble and all, so their number says little.
- **No set at all:** `quern` and `legs` have one recording each, `moths` and `drum` are made from numbers.

**The recordings** come from the Radio Aporee sound map as archive.org keeps it, each marked public domain by the one who
recorded it. Freesound, the source of T181, now refuses Claude's reader in its robots file, so it was left alone; so were
OpenGameArt (the same) and BigSoundBank, whose sound files are closed to every machine. The real people in `voices`, `children` and
the beds said real things: near voices have their syllables shuffled so that they say nothing; in the beds many talk at once,
and a word may still be caught.

## The three walks

Sixty seconds from the quay's end by the market into the flour seller's house and up on to the bridge, at a jog (3.5 m/s: the way is
154 m). In dB as an ear weighs it. The mp3s and their picture are on the branch `films/town-sound`.

| | the quay | under the gate caps | the market | the home | the bridge | Highest peak | Clicks |
|---|---|---|---|---|---|---|---|
| noon | -40 | -42 | -38 | -48 | -41 | 0.28 of 1 | 0 |
| dusk | -38 | -36 | -27 | -41 | -37 | 0.43 of 1 | 0 |
| two in the morning | -41 | -42 | -48 | -55 | -46 | 0.19 of 1 | 0 |

- **The market is 21 dB louder at dusk than at two in the morning,** and 13 dB quieter from inside the house beside it.
- Beside real places over a minute: a market street in Tel Aviv keeps within 7 dB, a quiet lane in Acre 6, a forest at night in
  Kenya 7; the walks range over 13 to 16 dB because the walker goes from place to place. The steady swing at 2.9 a second is their own feet at a jog.
- No tone stands higher than in the real markets, and nothing clicks (single jumps of one sample; a knock is not one).

## What is weakest

1. **The late-morning market** is one murmur and a few voices: nobody stands at the stalls by day in the plan, so there is little to hear.
2. **The voices** are few: 12 phrases for 23 places. By the numbers they are voices; whether shuffled syllables sound like people or like a fault only an ear can say.
3. **The quern** is a windmill's stone, given only the swell of a hand's turn; the lantern works is an accordion mender's bench.
4. **Hills and stems** do not stop sound, only rooms do.
5. **The clicking in the litter** stands at five fixed places. The game has no centipede there yet: tie the two together before it is believed.
6. The levels against the game's own sea, wind and steps are not tried: that needs Unity.
