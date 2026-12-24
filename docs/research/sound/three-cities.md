# What nobody has heard: the night's fourteen pages, measured

2026-12-24, for the user's headphones at 07:00. A machine heard this, not a person: it finds faults, never beauty.

**How it was heard.** The real pages ran in a headless browser with their drawing switched off, and a recorder in each page's own
audio graph took what goes to the headphones: 40 s at each of three places (standing, then walking where one can), at 44,100 Hz. The two
by-ear pages ran from the start: the deep whole, the dark all but its last 30 s. The way in and the river's mouth rendered slower than real time here (the way in at a quarter
to nine tenths), so what is timed by the clock on the wall lies closer together in those recordings than it does for a person. Loudness is LUFS (BS.1770), the peak is the true peak (four times oversampled), and *heard first* is the
Audio Spectrogram Transformer (`ears.md` says where to believe it: not for wind) beside the page's own list of what plays.
**Not heard:** a real card or phone, friends together, the bell's rope parting, a landing with the wing, and most of the talk between people.

## Mended and pushed, "sound:" in the first line

| Page | What was wrong | The mend | After |
|---|---|---|---|
| the-way-up, peak, peak-crown, wing, mountain | **Half of all calls, creaks, birds, drops and voices were silence**, the other half played two at once, and the loops jumped at the file's end (the wind's wave by 48 times its usual step) | the lengths in `sound-*.json` halved; the clips untouched | loops close at 22.0, 24.0 and 26.0 s, not 22.25, 24.25 and 26.25 |
| wing, mountain | the wing's wind went round every 3.0 s (0.65 alike), and peaked at -0.1 dB off the Lip | `wing-heard.js`: 3 s of noise is 19, gain 0.8 is 0.6 | no repeat under 19 s, peak -4.8 dB |
| black-river | the town's murmur (0.54 alike) and the rapids (0.37) went round every 6 s | `heard.js:20`: 6 is 23 | no repeat under 23 s |
| bell | the sea on the deck went round every 3.3 s (0.82 alike) | `sound.js:6`: 3 is 19 | none under 20 s |
| hollow-way-in | the sea went round every 6 s; 14 dB softer than the river | `heard.js`: 6 is 23, gain 0.8 is 1.6 | 8 dB from the river |
| hollow | the market peaked at -0.1 dB | `ears.js:29`: gain 0.9 is 0.7 | -2.4 dB |
| deep, the-third-note | a click when one hum gave way to the next | `voice.js:39`: the fade starts from now | none in the same 40 s |
| deep-by-ear | peaked at -0.8 dB | `under.js`: gain 1 is 0.85 | -2.2 dB (reckoned) |

The makers' own files have these mends too since the second round, below: a page made again keeps them.

## Faults left, worst first

1. **the-way-up: 16 dB from the quay to the high wood** (-23 to -39 LUFS). Perhaps meant; at a level that suits the quay, the wood is all but silent.
2. **black-river, bell: a compressor over the whole mix.** It took off 0.4 and 1.1 dB at most, so nothing is heard to duck; a hard knock or a splash was not tried.
3. **the-chair, `chair.js` `hushes`: everything, the water and one's own steps too, falls by 13 dB as the Light comes and as it goes.** Left: it is for the Light and not for a voice, and the curator asked for it.
4. **hold-the-rope: the button that makes the town quiet leaves the rope's own sounds on** (`tiedsound.js` goes past `townSound.ears.all`). Read, not tried.
5. **hold-the-rope: the rope's hum under a hard pull is taken by the machine for an animal** (0.25, a cat 0.10). A person should say.

## Mended in the second round (brief 391, the same day)

Every mend is on the page's branch and in its maker's own file. *Alone* is a page's own sound file rendered faster than time with
everything else unplugged; the rest is the whole page, as above.

| Page | What was wrong | The mend | Measured |
|---|---|---|---|
| black-river, hollow-way-in | left and right swapped | z turned at the listener and every panner | a sound exactly right on the screen is now in the right ear, and left in the left (the town on both pages, the sea at the way in; alone and dry, the other ear is silent) |
| black-river | the rapids sounded like static (0.22) | the dark by ear's stream (CC0); hiss and rain end at 6,000 Hz | surf 0.49, stream 0.14; static gone from the first five |
| black-river, hollow-way-in | nobody was heard at the town | the hollow's own market (public domain) | speech 0.70 and 0.57 near the end; 6 to 11 dB louder |
| hollow-way-in | the rills sounded like static and a hair dryer | the same stream | water 0.26, a bath filling 0.53 |
| hollow-way-in | 24 echoes ran all the time | only those with a share are plugged in, and until they have rung out | 1.2 times real time is 8 to 15 |
| the-third-note | people fell silent, and one's heart by 80% | they turn and look, and hum on a third softer; the heart is left alone | their loudest notes with the town humming: 0 is 0.53 to 0.63, of 0.72 to 0.95 |
| rumours | a voice at night 20 dB over the sea; wind on a still noon; bubbles were sine notes nobody ever played | 1.5 is 0.8 (`loud` in the talk's file, this page only); the palms are out; the deep's `bubbles`, one with each breath seen; the sea goes round in 19 s, not 4 | the night's voice peaks at -5.7 dB, not -1.1 |
| bell | no sound had a side | the sea is wide (its two sides had been alike, now 0.0); rope, capstan, cord, barrel and crew each from where they are | a barrel at the right is 18.5 dB louder there |
| peak-crown, mountain, wing | calls and voices under the wind | they carry further (`near` 5 is 9, 2 is 4; voices 0.5 is 0.7) | peak 5 dB up at 25 m, 4 dB at 14 m, no more beside one. *A level of 1.2, as first proposed, reached -0.4 dB beside a caller* |
| hold-the-rope | half of all calls and drops silent; the wind went round every 3 s; the caught water was static (white noise 0.37) | the mended list; 19 s; the town's own spout and runnel; 0.9 is 0.7 | pour 0.69; the page peaks at -4.2 dB |
| the-chair | the market's gain as it was in the hollow | 0.9 is 0.7, in `ears.js` and `chair.js` | -2.4 dB |
| `hear.mjs` | the next city half silent | the length by the file's own rate | 8 s of 44,100 Hz is 8 s, not 16 |

`hear.mjs` is mended here and on the four branches of the city above the clouds and the way up; `stack/1224-next` gets it with this branch.

**For the user to say:** the harbour's bell under the cloud (the-way-up, peak). It is low (131 Hz, nothing over 480), far and seldom, and no chime; but it rings.

## The rules, clip by clip

- **No chimes, pings, tinkles, sparkles:** every struck clip of the pages was measured for one tone that rings on. None does above 1,000 Hz. The drops die in 2 to 17 ms. The only one that rings is the harbour's bell, above.
- **Nothing ducks for a voice:** kept everywhere, the third note too since the second round. In the dark by ear the town falls quiet once (`walk.js:75`), as part of the tale.
- **Public domain only:** kept. Every recording named in `peak.json`, `cap-town.json`, `dark-by-ear.json`, `deep.json` and the pages' credits is Public Domain Mark 1.0 or CC0 1.0. The rest is made from numbers: all of black-river, bell, wing and hollow-way-in, every hum, the calls, hooves, hollow boards, the lift, the harbour's bell.
- **Looked for and not found:** clipping, one side silent (but for the river's), a tone over 6,000 Hz that stands out loud enough to hurt (the loudest lay 34 dB under its page), lows under 30 Hz that eat headroom (their peak never passed -11 dB), silence where the page says there is sound (after the mends).

**Jumps over 6 dB in 5 ms** are there by the hundred on every page and are steps, drops and gusts, not faults; a click was counted where one sample breaks from
its neighbours on both sides. The deep's was the one plain click.

## The table

After the first round's mends. Peak and loudness are over the three places together; hold-the-rope and the-chair are one place each, after their mends.

| Page | LUFS | True peak dB | Heard first, at each place |
|---|---|---|---|
| the-way-up | -23.7 | -3.2 | quay: rain; high wood: rain, drops; over the cloud: wind, drops |
| peak | -23.5 | -4.9 | basket: wind and the rope in near silence; street: gutter; market: people |
| peak-crown | -23.7 | -6.4 | landing: wind; green: people, drops; kites' edge: wind, the kites' lines |
| wing | -20.1 | -3.2 | Lip: wind; off the Lip: wind; in the cloud: the wing's rush |
| mountain | -23.1 | -2.3 | quay: rain; hanging bench: wind, the lift; crown's bowl: wind |
| hollow | -26.4 | -2.3 | ledge: drops, voices; market: people; smithy: the hammer, voices |
| hollow-way-in | -27.6 | -11.9 | mouth: steps, the sea; stream: drops, hiss; towards the town: steps |
| black-river | -19.6 | -6.8 | mouth: wind, a low roar; rapids: white noise; town: white noise |
| deep | -26.6 | -5.8 | the bell going down: water, drips; the homes: one's heart; the street: one's heart, hums |
| the-third-note | -22.3 | -7.8 | child: hums; net: hums; alone: hums, one's heart |
| bell | -29.9 | -10.1 | deck: surf; in the bell: surf; deep in it: surf |
| rumours | -27.6 | -1.1 | first dawn: surf, wind; still noon: surf, wind; deep night: a voice, then surf |
| dark-by-ear | -27.7 | -1.6 | nothing named for certain: thumps, water, breath |
| hold-the-rope | -20.9 | -4.2 | the rope's edge: rain, drops, somebody speaking |
| the-chair | -26.7 | -2.4 | the quay: people |
| deep-by-ear | -24.5 | -2.2 | boat: water; middle: talk, one's heart; street: one's heart, hums |

hollow, hollow-way-in and deep-by-ear are reckoned from the recording and the new gain. The loudest page and the softest now lie 10 dB apart (black-river
and bell); before, 14.
