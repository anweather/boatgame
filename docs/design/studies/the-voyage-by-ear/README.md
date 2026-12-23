# The voyage by ear

Twenty minutes of the game's own sound at fourteen places, from waking on the cay to the arch of the Evening Door, rendered with no
Unity and measured. **Nobody has heard it. Who made it cannot hear.** Open `hear.html`: ten places, 40 seconds each, today beside new.

**Why it is needed.** Today the quiet night at anchor is louder than the crossing in a breeze, because the surf plays as loud 200 m
off as at one's feet. The surf is what one notices first at eight of the fourteen places, a hut in the rain among them.

![Loudness over the twenty minutes](loudness.svg)

| | today | the chosen recipes (`-sound-2 -sound-3`) | with `-ears` |
|---|---|---|---|
| from the quiet to the loud parts (5% to 95%) | 17 dB | 15 dB | 27 dB |
| the night against the breeze | 2.6 dB louder | as loud | 16 dB quieter |
| what one is doing is noticed first or second | 11 of 20 | 13 of 20 | 17 of 20 |
| of the three things one should notice, those that are | 27 of 42 | 27 of 42 | 34 of 42 |
| three seconds that were heard before | 32% | 4% | 3%, mostly one wave on a shore like the last |
| the highest peak before the speakers | 9.3 dB over full | 9.0 dB over full | 1.5 dB under |

"Noticed" is worked out by sums (`tools/sound/voyage.py`): how far a sound stands clear of the rest in the ear's 24 bands, with what
goes on unchanged let slip by degrees. It does not know that people listen for voices. What should be noticed, and why:
`first-heard.json`.

**What a listening machine says** (`feature/ears-for-the-deaf`, its first version, told nothing; 20 seconds of each of the page's ten):

| | today | with `-ears` |
|---|---|---|
| taken for noise first of all (pink noise, white noise) | 8 of 10 | 1 of 10 (the reef) |
| the others | speech (the hut), rain (the fire at home) | ocean (crossing, night, storm, arch), rain (hut, wood), speech (market), nothing it is sure of (home) |
| nearest to "static hiss" of all our words | 8 of 10 | none |

It takes the beach at dawn for a train or a jet engine **while one walks on it**, and for waves when one lies still. Leaving out one
sound at a time shows the steps on sand are to blame: they are made from numbers and fall evenly.

## What it does

- **How loud things truly are** is one table (`Truly`), and the game plays them so, at half the span a loudspeaker lacks. Nothing is
  turned down for a voice: the old 3 dB for whoever is spoken to is gone under the switch.
- **The surf** is loudest within 18 m and falls off from there; a small swell breaks wave by wave, a big one roars. In the breeze the reef can be
  heard from 400 m, behind the hull and the wind, and is noticed first from about 110 m. Today it is noticed first at every distance.
- **At home the fire** is 4 dB over the surf; today the surf is 11 dB over the fire. Indoors the surf is dulled as the wind is.
- **No loop comes round:** each is read as stretches from other places in it, and the thumps in the recorded sea and wind are taken down.
- **Forty voices:** the quietest gives way, and what cannot be heard never starts. In the voyage no more than seven one-shots play at
  once, so nothing is ever cut. In a jam made for the test (3,300 one-shots in a minute) today's rule cut 52 sounds for one nobody
  could hear, some of them the loudest there; the new rule never does.
- **A soft ceiling** at 1.5 dB under full. Only the storm reaches it (it holds it down by 4 dB at most).
- **The old song was broken up:** a line's samples run to 13 times full scale and half of them are over it. With `-ears` it fits.
  Without the switch it is as it was, and needs mending there too.

## How to make it again

`git fetch origin feature/town-sound:refs/remotes/origin/feature/town-sound` for the town's clips, then
`node tools/sound/voyage.mjs` (25 seconds; `repeats` adds what comes round), and `node tools/sound/voyage.mjs page` for the sounds
here. `town.tsv` is what `TownHearing` on that branch hears at two spots in the town in the caps; today's game has no town
sounds yet, so "today" is silent there but for the wind, talk and steps.

## Stand-ins

Panning, falling off and the steps between samples are written after Unity's, not Unity's own. The places are told as numbers (wind,
waves, how far the surf is), not sailed. The levels in `Truly` are set from what such things usually measure, not from a measurement of ours.

## Joining the other parts of `-ears`

Checked against what had been pushed by 23 December, 22:20 UTC. The branches meet in `NewSounds`, `AllNew`, `CommandLine`,
`GameModules.props` and `Program.cs` (keep every line; one `-ears`), and in these:

- **The lift.** With `-ears` the listener lifts all by 14 dB. Whoever sets an `AudioSource`'s volume with their own hand multiplies
  it by `NewSounds.Unlifted`; whoever plays by `Voices.Play` need not. Without that their part is 14 dB too loud. So
  `SeaByEarSound.Turn` (the sea), and `PlacesSound` and `TownSound` (places, the town), each one line.
- **The sea by ear** then sits right as it is. Its first round and this table, made apart, agree on how loud the open sea is within
  4 dB at every place both have: at the oar the same, at anchor 2.7 dB apart, in the gale 0.6, in the great storm 3.4, below deck 2.3.
  With it in, `Creak` and `Sail` in `Truly`'s shares go to 0 dB: they were set for the old recipes.
- **`Voices.Play`** is changed by three. Keep the order: a sound that cannot be heard never starts (here), then what matters least
  (`what-one-hears`), then what is quietest (here); then `places-by-ear` places it. `EarLevels` (the bench's sliders) multiplies on top.
- **`WorldSound`:** `places-by-ear` plays the surf and the wood itself, so this branch's surf and wood levels go into its own.
