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

**These mends are on the pages' branches only.** A page made again from its maker's branch brings each fault back until the maker's own file has it
(`tools/walk-page/hear.mjs`, `tools/walk-page/page/wing-heard.js`, `tools/bell-page/page/sound.js`, `tools/hollow-way-page/page/heard.js`,
`tools/hollow-page/page/ears.js`, `tools/reef-people/page/voice.js`, `tools/deep-by-ear/page/under.js`, and the black river's `heard.js`).

## Faults left, worst first

1. **black-river, `heard.js:111-112`, `:35`, `:100`: left and right are swapped.** With the town exactly to the right on the screen it is 16.5 dB louder in the left ear. The browser's ears count z the other way from our picture. Mend: `-eye[2]`, `-way[2]`, `-p.at[2]` and `-at[2]` in the z of the listener, its forward and both panners.
2. **hollow-way-in, `heard.js:112-113`, `:35`, `:88`: the same swap,** read in the code, not measured. The town at its end is right, so the sides change over at the door. The same mend.
3. **`tools/walk-page/hear.mjs:10` (also on `stack/1224-next`): `secondsOf` divides by 44100,** which is right only for 22,050 Hz files. The next city made with it is half silent again. Mend: divide by the file's own rate, `readFileSync(file).readUInt32LE(28)`.
4. **black-river, `heard.js:64-65`: the rapids sound like static** (heard first: white noise 0.24, static 0.17). `hiss` and `rain` have a floor and no ceiling. Mend: a lowpass near 6,000 Hz after them, or a recorded stream (the dark by ear has one, public domain).
5. **black-river, `heard.js:5`: the town at the river's end is 17 dB under the rapids and is not heard as people** (white noise and wind first). Mend: `loud: 0.55` to about 1.4, and better the hollow's own `market` clip, which is heard as speech.
6. **the-third-note, `third/third.js:220` and `ear/under.js:181`: things duck for a voice.** Everybody else's hum fades out within 16 to 6 m of the three, and one's own heart falls by 80% while one hums. The user's rule is that nothing does. Mend: `hush` returns 1, and `0.8` is 0. Left, for it is the maker's idea and not a slip.
7. **hollow-way-in, `heard.js:21-29`: 24 echoes run all the time.** Alone they render at 1.5 times real time on this machine (four cores, no card), so a phone may crackle. Mend: connect only those `step` gives a share (`:116`), the rest unplugged. hollow has 7 (3.3 times): safer.
8. **rumours, `talk.js:253` (`* 1.5`): a voice beside one in the deep night is some 20 dB over the sea,** peak -1.1 dB. Mend: 1.5 to 0.8. The same line is in all the walking pages; beside a market it is right.
9. **rumours, `sound-still-noon.json`, "wind in the palms": wind on a noon with "no wind since morning".** Mend: `level` 0.06 to 0.
10. **bell, `sound.js:19` on: no sound has a side** (left and right are alike to 0.0 dB): the sea sits in the middle of the head. Mend: a panner for the rope, the barrel and the crew.
11. **peak-crown, mountain, wing: voices and calls lie under the wind** at the moment looked at: a call on the crown's green 6 dB under in its best band, voices at the hanging side's bench and on the Lip 15 to 19 dB under. Mend: `level` of `call` 0.8 to 1.2 and `voices` 0.5 to 0.9, or leave it as weather.
12. **rumours, `diver.js:33-42`: one's bubbles are plain sine notes** gliding up in 0.08 s, near to a ping. Read, not heard. Mend: the deep's own `bubbles` clip.
13. **the-way-up: 16 dB from the quay to the high wood** (-23 to -39 LUFS). Perhaps meant; at a level that suits the quay, the wood is all but silent.
14. **black-river `heard.js:14`, bell `sound.js:19`: a compressor over the whole mix.** It took off 0.4 and 1.1 dB at most here, so nothing is heard to duck; a hard knock or a splash was not tried.

**For the user to say:** the harbour's bell under the cloud (the-way-up, peak). It is low (131 Hz, nothing over 480), far and seldom, and no chime; but it rings.

## The rules, clip by clip

- **No chimes, pings, tinkles, sparkles:** every struck clip of the pages was measured for one tone that rings on. None does above 1,000 Hz. The drops die in 2 to 17 ms. The only one that rings is the harbour's bell, above.
- **Nothing ducks for a voice:** kept everywhere but the third note (6). In the dark by ear the town falls quiet once (`walk.js:75`), as part of the tale.
- **Public domain only:** kept. Every recording named in `peak.json`, `cap-town.json`, `dark-by-ear.json`, `deep.json` and the pages' credits is Public Domain Mark 1.0 or CC0 1.0. The rest is made from numbers: all of black-river, bell, wing and hollow-way-in, every hum, the calls, hooves, hollow boards, the lift, the harbour's bell.
- **Looked for and not found:** clipping, one side silent (but for 1), a tone over 6,000 Hz that stands out loud enough to hurt (the loudest lay 34 dB under its page), lows under 30 Hz that eat headroom (their peak never passed -11 dB), silence where the page says there is sound (after the mends).

**Jumps over 6 dB in 5 ms** are there by the hundred on every page and are steps, drops and gusts, not faults; a click was counted where one sample breaks from
its neighbours on both sides. The deep's was the one plain click.

## The table

After the mends. Peak and loudness are over the three places together; *left* is the numbers above.

| Page | LUFS | True peak dB | Heard first, at each place | Left |
|---|---|---|---|---|
| the-way-up | -23.7 | -3.2 | quay: rain; high wood: rain, drops; over the cloud: wind, drops | 3, 13 |
| peak | -23.5 | -4.9 | basket: wind and the rope in near silence; street: gutter; market: people | 3 |
| peak-crown | -23.7 | -6.4 | landing: wind; green: people, drops; kites' edge: wind, the kites' lines | 3, 11 |
| wing | -20.1 | -3.2 | Lip: wind; off the Lip: wind; in the cloud: the wing's rush | 3, 11 |
| mountain | -23.1 | -2.3 | quay: rain; hanging bench: wind, the lift; crown's bowl: wind | 3, 11 |
| hollow | -26.4 | -2.3 | ledge: drops, voices; market: people; smithy: the hammer, voices | - |
| hollow-way-in | -27.6 | -11.9 | mouth: steps, the sea; stream: drops, hiss; towards the town: steps | 2, 7 |
| black-river | -19.6 | -6.8 | mouth: wind, a low roar; rapids: white noise; town: white noise | 1, 4, 5, 14 |
| deep | -26.6 | -5.8 | the bell going down: water, drips; the homes: one's heart; the street: one's heart, hums | - |
| the-third-note | -22.3 | -7.8 | child: hums; net: hums; alone: hums, one's heart | 6 |
| bell | -29.9 | -10.1 | deck: surf; in the bell: surf; deep in it: surf | 10, 14 |
| rumours | -27.6 | -1.1 | first dawn: surf, wind; still noon: surf, wind; deep night: a voice, then surf | 8, 9, 12 |
| dark-by-ear | -27.7 | -1.6 | nothing named for certain: thumps, water, breath | - |
| deep-by-ear | -24.5 | -2.2 | boat: water; middle: talk, one's heart; street: one's heart, hums | - |

hollow, hollow-way-in and deep-by-ear are reckoned from the recording and the new gain. The loudest page and the softest now lie 10 dB apart (black-river
and bell); before, 14.
