# The city under the sea: what it sounds like

What an ear has from the boat down to the deep street, in the bells of air, and what the people hum (brief 336). All of it is *proposed*, and nothing in the game plays it yet.
**Nobody has listened to it:** it was made by numbers and pictures of sound (`heard.jpg`, a row a minute). Only an ear can say if it is right.

To hear it: the page on the branch `pages/deep-by-ear`, with headphones. Seven minutes with the light off, then nine places to stand at any hour, and what they say.

## How one hears under water

| What a person has | What we do | From |
|---|---|---|
| Best near 500 Hz; only a coarse idea of where from | left and right shrink to about a third, and both ears share most of what comes | [Sørensen and others 2022](https://www.sdu.dk/en/nyheder/hvem-hoerer-bedst-under-vand). By their account the air in the middle ear does it more than the skull; the older view is the skull |
| The reef crackles at 2 to 5 kHz, most at dusk and dawn | loudest at half past six in the evening and near six in the morning, half as strong at noon | [Lillis and Mooney 2018](https://www2.whoi.edu/site/amooney/wp-content/uploads/sites/31/2018/06/Lillis_Mooney_2018_CR.pdf) |
| It is about 10 dB louder on the reef than at the next place off it, at dawn | it falls with metres from the edge, high notes first | [Kaplan and Mooney 2016](https://pmc.ncbi.nlm.nih.gov/articles/PMC4994009) |
| Between breaths: far surf, fish that scrape and grind the stone, static | the top of the reef | [a diver of the Living Oceans Foundation](https://www.livingoceansfoundation.org/kavachi-submarine-volcano) |
| A loud low sound is felt in the chest | the hum lies at 80 to 1,000 Hz | the same |
| A bubble of one size sounds higher the deeper it is (by the root of the pressure) | 1.4 times at 10 m, 2.3 times at 43 m: **one's own bubbles tell the depth** | Minnaert's sum; the number is ours |
| A heart slows on a held breath | 74 beats a minute at the top, 48 at 34 m, and louder as the rest goes; it settles after a minute | common to divers; the numbers are ours |
| Hardly anything crosses from water into air | 29 dB less, and only the low half | the two stuffs' own weights |

What each ten metres changes:

| Depth | What has gone | What has come |
|---|---|---|
| 0 to 3 m | the wind, the world | the swell overhead, hulls, a chain, rain |
| 8 m | small waves | crackle, fish biting |
| 20 m | half of the crackle, most of the swell | one's heart |
| 33 m | nearly everything | a whale, far off; the first hum |
| 43 m | | the street and its people; bubbles more than twice as high |

Freer than the truth: a real wall crackles on far down, and rain is heard nearly as well deep as shallow. Here it grows quiet, so that a hum can be heard.

## The bell of air

At once: the low roar stops, water runs off one's head, one breathes out, then in. **One ear clears in a quarter of a second, the other after two.** Then drops, one's own breath, somebody a
metre off. What comes back is worked out from the bell's own rock (`CaveEcho`): it dies in half a second. **Bare wet rock would ring for 2.6 s, like a bathroom,** so the roof is taken to be hung with dry kelp.

## What they say

A family's chord has three notes. One throat hums two at once, as a toadfish can, and **leaves a place for the third. Whoever answers puts it in.** All chords come from one row of five
plain steps, so every family fits every other (`Sound/ReefSpeaks.cs`).

| | |
|---|---|
| **first heard** | one throat, two notes, 13 m off, nobody to be seen, no answer. It is the family that lacks a note at the lamps |
| **greeting** | two notes, and another puts the third in; ten families, ten chords |
| **warning** | two notes that rub, three short knocks, twice |
| **sorrow** | two notes falling, and nobody in the place. Twice. The third time three neighbours come |
| **joy** | two of them skipping into each other, then all at once |
| **lullaby** | in slow threes, slower and softer each verse; it stops in the middle of a line, for she sleeps |
| **at the net** | one calls, all pull; the last pull is the long one |
| **the hour the lamps are fed** | family after family for half a minute. Then all fall silent for one house that lacks a note, and seven neighbours give it. Nobody has sung that note until then |

## What was measured

As an ear weighs it, against the sea beside the boat (-23 dB): the reef's top 7 dB less, the wall 23 less, before the first hum 34 less, the whole town at its loudest 6 less. Nothing is louder than the sea above. Highest peak -1 dB.
A greeting stands 22 dB over the rest at 4 m, 16 at 10 m, 6 at 25 m, and 5 in the current. Fish biting can be told at 7 m (2.5 dB) and not at 40.
The crackle beside the real one (Madeira): 22 snaps a second against 21, and the same balance of high and low; its loudest snaps are held back, or they would hurt (a crest of 107 against 1,690).

Two fresh agents judged pictures and numbers. Mended after them: the grotto rang like a gong, the deep kept its rumble, the way down into water took two seconds, the note that is given had been sung before, and four of the
ten chords were too alike. Not taken: keeping the heart out after its first minute; it is only softer.

## What the game would play, and where

| What | Where, when |
|---|---|
| everything in the water | one narrow, dulled way for all of it. `UnderEar` (12 dB less, 450 Hz) stays for a dip; this takes over below some 3 m, from `DeepHearing` |
| the first hum | once a voyage, the first time one is under 19 m; for 13 s nobody else hums |
| greetings | at each house, by the clock, no dice: every 75 to 120 s |
| net, joy, sorrow, lullaby | the net mender and the loom hall by day; the pair just wed; the lamp keeper's mother from four; the one who hums for babies from seven |
| the whole town | 18.6 hours. All else is silent for it because everybody is in it |
| the great grotto | gives back only their own low notes, for about a second |
| a warning | not placed yet: it belongs to a danger, before it is seen |

The hums take seconds to make, so they are made ahead or kept as clips.

## For whoever builds the page or the place

- The deep's page plays it already on this branch: two lines in `tools/deep-page/page/main.js`, the hour in a third, three in `make.mjs`. Who hums where: `Hummers` in `tools/deep-by-ear/page/heard.js`, by the name of the house.
- The hum of a line somebody says to one is still `tools/reef-people/page/voice.js`, and is not dulled by the water.

```sh
python3 tools/sound/town.py fetch docs/research/sound/deep.json <raw>        # the recordings; numpy, scipy, soundfile, ffmpeg
python3 tools/sound/town.py make docs/research/sound/deep.json <raw> <cut>
dotnet run --project core/SoundRender -c Release -- deep <sums>              # what is made from numbers
node tools/deep-by-ear/clips.mjs <cut> <sums>                                # both into page/clips-*.json
node tools/deep-by-ear/rules.mjs                                             # after a change to DeepHearing.cs
node tools/deep-by-ear/make.mjs                                              # the page, in out/; --publish "<what changed>"
node tools/deep-by-ear/listen.mjs way.wav && python3 tools/deep-by-ear/measure.py way.wav way.png --json docs/research/sound/deep-by-ear.json
python3 tools/deep-by-ear/masks.py <folder> <raw>/reef-madeira               # what stands over what
node --test tools/deep-by-ear/deep.test.mjs
```

## Where the sounds come from

Recordings from archive.org, public domain or CC0, each named in `docs/research/sound/deep.json`: the reef's crackle (alfa00, Funchal), drops in a lava cave, water, bubbles, breath and an anchor going down (the USC
Optical Sound Effects Library). The voices in the bell are the cap town's. All else is sums.

## What is weakest

1. Whether the purr of a hum is warm, or a motor, only an ear can say.
2. Phones cannot play the low half of it.
3. The voices in the bell are shuffled syllables of real people and may sound like a fault.
4. In the grotto and the town the sound comes from one place, not from each house.
5. No whale was recorded for it: the whale is the game's own, made from numbers.
