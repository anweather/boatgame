# The game's sounds beside real recordings: a first look (T179)

Every sound in the game is made from numbers. Nobody had compared them with the real thing. Here each was rendered to a
file with no Unity, by the game's own recipes and levels (`node tools/sound/sound.mjs render`), pictured as pitch against
time and measured, and set beside one or two freely licensed field recordings (public domain or CC0; kept outside the
repository, listed in `sound-refs/sources.md` beside the clone). The pictures were read by an agent, which cannot hear:
see the limits at the end. The sheets (ours above, the real ones below, on the same scales) and a page to play each pair
(`listen.html`) are in `unity/Builds/sound/T179/` after `node tools/sound/sound.mjs compare`.

## Worst first

| Sound | What differs, worst first | How sure |
|---|---|---|
| Water: sea, surf, stream, waterfall | The water's sound is a rumble and a hiss with nothing between; real water lives in the middle (300 Hz to 3 kHz) | sure (four sounds, five recordings) |
| Every background loop | Wind, rain, sea, stream, waterfall and fire repeat every 4 to 9 s, exactly | sure (measured) |
| Footsteps and wading | A deck step is a drum note, a sand step a tick, wading a steady rumble; real ones are scuffs, crunches and separate sloshes | fairly sure |
| Wind | Never gusts: its loudness hardly moves, where real wind swells and drops over seconds | fairly sure (microphone noise in the real ones) |
| Thunder | Hits at full at once and fades smoothly; real thunder builds and rolls in lumps for 10 s and more | sure |
| Oars | The same sound every stroke, a soft one-second swell in silence; real rowing is short sharp catches and drips over water | fairly sure |
| Rain | An even hiss with no drops, brighter than real rain | fairly sure |
| Sail flapping | An even fast buzz; a real sail cracks irregularly with heavy low thumps | fairly sure (one recording) |
| Mast creak | Groans on a clock every 1.5 s; a real hull creaks rarely and unevenly | fairly sure (one recording) |
| Knocks (doors, pegs, poles, games) | Pure low tones, not knocks: no click, no woody crack | fairly sure |
| Gong | No bloom: a plain strike that only fades | medium (the real one was rubbed) |
| Tern's cry | A clean whistle where a tern rasps; the same cry every time | medium |
| Fire | Crackle good, but even and repeating every 6 s | medium |
| Motor | Roughly right: the hum and overtones match; too steady | fairly sure |
| Under water | Roughly right: dark and murky as the real thing | medium |
| Hull, halyard, anchor, splash, bell, landing, whirlpool, the cries of booby and frigatebird, the charms, the ice, the hurry | Rendered and pictured, no good free recording matched; for the ear | not judged |

## What a player would hear

1. **The sea and all water sound muffled and fake.** The open sea's wash is a low rumble with no hiss of breaking water; the surf, the stream and the waterfall are a rumble and a high hiss with a hole where the gurgle and splash should be. This is the sound of the whole game.
2. **The weather loops.** The wind repeats every 4.6 s in a gale, the rain every 4 s, the sea every 7 s. Over minutes at sea a player will hear the seam.
3. **Feet sound wrong.** On a deck a soft drum, on sand a click, in the shallows a continuous rumble.
4. **The wind is dead.** A gale is a steady roar with no gusts, though the game's air has gusts.
5. **Thunder is a single boom that fades,** not a crack that builds and rolls round the sky.

**What looks right:** the motor's hum and overtones; the dulled murk under water and the bubbles' band; the fire's crackle as such; the tern's pitch band; the swell of the surf on the breaking waves' period (it follows the waves on the shore).

## A sound at a time

The numbers of every file are in `numbers.json` beside this (ours and the real recordings': loudness in dB, brightness as the middle of the energy in Hz, the share in six bands, how noisy 0 to 1, start and fade in ms, how far the loudness swings in dB, a rhythm's period, after how many seconds it repeats itself and how alike, and how its halves differ). Loudness between ours and the real ones means nothing (each recording was made at its own level); shape, bands, swing and repetition do.

### The wind in a gale (`wind-gale`)

- Ours is an even hiss centred near 1.3 kHz that never gusts (its loudness swings 2 dB; the real gales swing 9 to 12 dB over 3 to 5 s).
- Ours repeats itself every 4.6 s (its 6 s loop sped up); the real ones never repeat.
- The real ones hold most of their energy under 300 Hz (part of it the microphone buffeted), ours in 300 Hz to 3 kHz.
- Real: wind.

### The wind on a fair day (`wind-breeze`)

- Ours is steady and repeats every few seconds; the real breeze rises and falls slowly.
- Ours sits higher (300 Hz to 3 kHz) than the real one, which is mostly a low rush.
- The real recording may hold microphone rumble: trust the swing more than the bands.
- Real: wind.

### The open sea's wash in a gale (`sea-gale`)

- Ours is almost all rumble: 80% of it under 300 Hz, nothing over 1 kHz; a real sea has the hiss of breaking water up to 3 to 5 kHz.
- Ours repeats every 7 s; the real ones never repeat.
- The real recordings are from shores (no open-sea recording found free): the sea away from land may be lower, but not this dark.
- Real: sea, surf.

### The open sea's wash on a fair day (`sea-breeze`)

- Ours on a fair day is a dull low rumble with no hiss or lap; a real sea's wash has its life in 300 Hz to 3 kHz.
- Ours swells on a fixed 4 s and 8 s beat; the real one comes and goes unevenly.
- Same caveat: the real one is a beach.
- Real: sea.

### All a sailor hears in a great storm (`mix-storm`)

- Together the storm is a wide, even roar that hardly moves (swing 2 dB) and repeats every 4.6 s.
- Real storms come in gusts and squalls; ours has no gust and no rhythm.
- The rain's hiss sits on top of everything, steady.
- Real: wind, rain.

### Surf on a shore (`surf-swell`)

- Ours is a low rumble plus a high hiss with a hole between them (1% of its energy in 300 Hz to 1 kHz); real surf fills 100 Hz to 3 kHz, its middle strongest.
- Ours crashes once every 9 s by the rule and is otherwise even; the real surf's loudness is fuller and less clean.
- Ours is brighter (3.2 kHz middle against 0.3 to 0.8 kHz).
- Real: surf.

### Heavy rain (`rain-heavy`)

- Ours is a perfectly even hiss (swing 1 dB) centred at 4.6 kHz, repeating every 4 s; no single drop is heard.
- Real rain is darker (1.2 to 3.4 kHz middle), with drops and splats that come and go.
- Real rain has a low patter and splash that ours lacks (ours has nothing under 300 Hz).
- Real: rain.

### Rowing (`oars`)

- Ours: every stroke is the very same sound (alike 1.0) with silence between; real rowing has a bed of water sound and each stroke differs.
- Ours is a soft one-second swell of noise; the real catch is short and sharp (a blade going in, drips, a knock of the oar in its pin).
- Ours is too loud against its quiet (swing 23 dB against 9 to 12).
- Real: oars.

### Walking on sand (`steps-sand`)

- Ours is a sharp tick that reaches 5 kHz; a real step on sand is a soft dull crunch, 100 Hz to 1 kHz (middle 0.4 kHz against ours 1.5 kHz).
- Ours: each step clean in silence; the real beach steps blur into the sound around them.
- The real recording has surf behind it: the bands are surer than the loudness.
- Real: steps-sand.

### Walking on a deck (`steps-boards`)

- Ours is two low tones (95 and 240 Hz) like a soft drum, 95% under 300 Hz; a real step on wood is a knock and scuff from 100 Hz to 3 kHz.
- Real steps have two hits (heel, then toe) and a scrape; ours one thump.
- The real deck was snowy: it may be a little duller than a dry deck, which makes ours worse, not better.
- Real: steps-boards.

### Wading knee deep (`wade-knee`)

- Ours is a continuous low swish (swing 6 dB, 70% under 300 Hz); real wading is separate sloshes and splashes with quiet between (swing 32 dB).
- The real sloshes are bright (1 to 3 kHz) and short; ours have none of that.
- Ours steps every 0.5 s by the stand-in pace; the pace may differ in play.
- Real: wade.

### Water along the hull (`hull-fast`)

- The real recording is inside a sailboat's cabin, a poor match; the picture says little.
- Ours repeats every 4 s.
- Ear needed.
- Real: hull.

### A sail flapping (`sail-flap`)

- Ours is a fast even buzz of small snaps (about 6 a second, all alike, repeating every 2.6 s); a real luffing sail cracks irregularly with heavy thumps.
- Real flapping holds a third of its energy under 100 Hz (the cloth's thump); ours 6%.
- Ours never slows or bunches as a real sail does in a gust.
- Real: flap.

### A strained mast creaking (`mast-creak`)

- Ours groans on a clock, every 1.45 s, each groan alike; a real ship creaks rarely and irregularly, with knocks and long quiet between.
- The real creak is darker and mixes a low thud with the squeal.
- The picture of the creak's own tone looks plausible.
- Real: creak.

### The sail hauled up (`halyard`)

- The real recording is pulleys, not rope through hands: a weak match.
- Ours repeats every 2 s exactly.
- Ear needed.
- Real: halyard.

### The anchor dropped (`anchor`)

- Ours: a splash and then a soft even hiss of line; the real chain running out rattles loudly and unevenly.
- The real recording is a chain; the game's anchor runs a rope, so this is a weak match.
- Ear needed.
- Real: anchor.

### Into the water (`into-water`)

- No free recording of a jump into water was found in time.
- Ours: a burst and then a few bell-like bubble tones.
- Ear needed.
- Real: none found.

### Under water in a storm (`under-storm`)

- Close: both are dark (almost nothing over 1 kHz) and murky; ours bubbles rise in a plausible band.
- Ours has a steady 70 Hz hum the real one lacks.
- Looks right in kind; ear needed for the bubbles.
- Real: under.

### A motor (`motor`)

- Close in pitch: a hum near 120 Hz with its overtones, as the real motorboat.
- Ours is too steady (swing 0.5 dB) and too clean: no splash or rattle.
- Looks roughly right.
- Real: motor.

### The waterfall (`falls`)

- Ours is a rumble under 300 Hz plus a hiss, with a gap between (7% in 300 Hz to 3 kHz); the real fall is a broad roar strongest at 1 to 6 kHz.
- Ours repeats every 9 s.
- The real recording is cut below 300 Hz (a made loop): it hides a real fall's low thunder, so this match is weak.
- Real: falls.

### The stream (`stream`)

- Ours is only a high hiss (62% over 6 kHz, nothing under 1 kHz); a real stream gurgles in 300 Hz to 3 kHz with bubbling tones.
- Ours repeats every 7 s and never changes (swing 0.4 dB).
- Clear in both real recordings.
- Real: stream.

### A village fire (`fire`)

- Ours crackles well (sharp pops over the bed), but the pops are too many and too even, and the loop repeats every 6 s.
- Ours has a low roar and a high hiss with little in the middle; the close campfire is mostly 1 to 6 kHz.
- The second real fire is a forest fire's roar: a different size of fire.
- Real: fire.

### A tern's cry (`cry-tern`)

- Ours is a clean falling whistle at 2 to 3 kHz; a real tern's call is a harsh, rasping call 1 to 3 kHz with many overtones.
- Ours is the same cry every time (a little pitch change only).
- The gull from the park is a different bird; only a pointer.
- Real: tern, gull.

### Thunder, a near strike (`thunder-crack`)

- Ours hits at full at once and fades smoothly over 8 s; real thunder builds over 1 to 2 s and rolls in lumps for over 10 s.
- Ours is mostly under 100 Hz (57%); real thunder's roll is in 100 Hz to 1 kHz.
- Ours ends at 8 s while the real roll still goes.
- Real: thunder.

### The bell (`asked-bell-rung`)

- No free recording of a ship's bell was found in time.
- Ours: a struck tone at 392 Hz with three overtones fading in 2 s.
- Ear needed.
- Real: none found.

### The gong (`asked-gong`)

- Ours is a plain strike of fixed low tones (100 to 300 Hz) that only fades; a real gong blooms after the strike, its shimmer rising into 0.3 to 3 kHz over seconds.
- Ours is almost all under 300 Hz (99%); the real one 75% in 300 Hz to 1 kHz.
- The real gong was 'whirled' (rubbed), a different playing: medium sure.
- Real: gong.

### A plank door's knock (`asked-door-planks`)

- Ours is two pure low tones (150 and 340 Hz) that die in 0.1 s; real knocks on wood are short broad clicks with a woody ring, up to 2 to 3 kHz.
- Ours is the same knock every time.
- Likely true of every knock the game makes (door, peg, pole, game pieces): they are tones, not knocks.
- Real: knock, pole.

## The maturity view's sound tags, judged again

The board's ontology (on the research branch) has every sound tag at level 1, rough, checked unknown. With this evidence, for the curator to set:

- **The sea and the wind:** stays 1 (rough), checked read: the wash has no hiss, the wind no gusts, both loop audibly.
- **Sounds of what hands do:** stays 1, checked read: steps, wading, oars and knocks are behind on basics (tones for knocks, one sound for every stroke).
- **Sounds of the world:** 1, checked read: the stream and waterfall miss their middle, thunder does not roll; the fire's crackle and the motor work.
- **Sound under water:** 2 (works), checked read: dark and murky as the real thing; only the ear can say more.

## Limits

- **A picture is not an ear.** It cannot say whether a sound is pleasant, whether a loop's seam is heard over the rest of the mix, how a sound sits beside the others in play, or how it moves with distance and the voices' placing. Every finding here is a reason to listen, not a verdict.
- **The settings are stand-ins in part:** the pace of walking (1.5 m/s), swimming (1 m/s), the raft's stroke (1.6 s) and the surf's period (9 s) are fixed numbers, not play; a loop's pitch is read by a straight line between samples, as a stand-in for Unity's mixer; the 3D falling-off, the panning and the hurry's lift are not applied. Everything else is the game's own sums and levels.
- **The real recordings are few and free:** short park clips and 64 kbit/s previews; several are poor matches (a beach for the open sea, a cabin for the hull, pulleys for the halyard, a chain for a rope, a rubbed gong, a gull for the booby and frigatebird). No free recording of a ship's bell, a jump into water or a hull landing off a crest was found in time.
- Microphone wind noise in the real gales puts energy low that the ear would not call wind.

## Experiments filed

Each `experiment` and `sound`, for the board:

- #1335: does filling the middle band (300 Hz to 3 kHz) with bubbles and gurgles make the sea, surf, stream and waterfall sound like water?
- #1336: do longer loops, or loops layered at unrelated lengths, stop the wind, the rain and the sea from audibly repeating?
- #1337: does a wind that swells and drops with the game's own gusts sound like real wind?
- #1338: do footsteps (and knocks) made as short scuffs sound like feet on a deck and on sand?
- #1339: does thunder that builds and rolls in lumps, longer the farther the strike, sound like real thunder?
- #1340: do oars with a short sharp catch, drips and a knock in the pin, each stroke a little different, sound like rowing?
