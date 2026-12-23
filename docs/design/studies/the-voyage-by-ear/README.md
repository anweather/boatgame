# The voyage by ear

Twenty minutes of the game's own sound at fourteen places, from waking on the cay to the arch of the Evening Door, rendered with no
Unity and measured. **Nobody has heard it. Who made it cannot hear.** Open `hear.html`: ten places, 40 seconds each, today beside new.

**Why it is needed.** Today the quiet night at anchor is louder than the crossing in a breeze, because the surf plays as loud 200 m
off as at one's feet. The surf is what one notices first at eight of the fourteen places, a hut in the rain among them.

![Loudness over the twenty minutes](loudness.svg)

| | today | the chosen recipes (`-sound-2 -sound-3`) | with `-ears` |
|---|---|---|---|
| from the quiet to the loud parts (5% to 95%) | 17 dB | 15 dB | 26 dB |
| the night against the breeze | 2.6 dB louder | as loud | 14.5 dB quieter |
| what one is doing is noticed first or second | 11 of 20 | 13 of 20 | 17 of 20 |
| of the three things one should notice, those that are | 27 of 42 | 27 of 42 | 35 of 42 |
| three seconds that were heard before | 32% | 4% | 1% |
| the highest peak before the speakers | 9.3 dB over full | 9.0 dB over full | 1.5 dB under |

"Noticed" is worked out by sums (`tools/sound/voyage.py`): how far a sound stands clear of the rest in the ear's 24 bands, with what
goes on unchanged let slip by degrees. It does not know that people listen for voices. What should be noticed, and why:
`first-heard.json`.

## What it does

- **How loud things truly are** is one table (`Truly`), and the game plays them so, at half the span a loudspeaker lacks. Nothing is
  turned down for a voice: the old 3 dB for whoever is spoken to is gone under the switch.
- **The surf** is loudest within 18 m and falls off from there. In the breeze the reef is heard
  third at 380 m, behind the hull and the wind, second at 220 m and first at 70 m.
- **No loop comes round:** each is read as stretches from other places in it.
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
