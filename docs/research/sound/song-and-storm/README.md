# The old song and the great storm, heard

#1628 and #1648. Everything here is made from numbers by the game's own files, with no recording and no Unity, behind the switch
`-song` (off: nothing in play changes). **Whoever made it could not hear it.** It was judged by pictures and by measures beside
106 recordings of real people singing and humming tunes, so your ear is the first ear on it.

## Listen to these three first

1. **`song-1-hummed-at-home`**: is it a person?
2. **`song-9-village-under-the-arch`**: is it an ending?
3. **`storm-1-on-the-beach`**: do you want to run, and then hold your breath?

Each is an MP3 and a WAV; the two storms' WAVs are in two halves, to stay under 6 MB. **The 24 sound files are
not here**, for they would add 47 MB to the game's history for good. They are in this same folder on the branch
`feature/1628-song-and-storm-heard` (commit 5cdecd585): on GitHub, or `git fetch origin feature/1628-song-and-storm-heard`, then
`git archive FETCH_HEAD docs/research/sound/song-and-storm | tar -x -C <a folder outside the repository>`. Headphones: the storm's low note is under what a phone can play.

## The song

![The song on one page](score.png)

> Sail to the morning until you see
> the sun come up inside a stone.
> Lower no sail: the door is high.
> Go in with the evening, and be home.

The words are the Evening Door's, as they stand on `feature/1625-islands-to-end-on`; if you choose another island, the words and the
turn go with it. The tune is `song.json`, and in the game `OldSong.cs`: a note is a pitch, a length and a syllable.

- **How it goes:** *mi re mi LA so mi SO mi RE* / *mi SO so LA (breath) so TI la MI* / *so mi re MI so LA la high DO* / *la SO mi so LA so mi re-mi-re DO*.
- **The turn:** "the sun come up", a short silence, "in-SIDE a stone". "Side" is on the one note heard nowhere else in the song. It
  wants to go up, and falls. The next line's "high" is where it wanted to go.
- **Home:** the first three lines never touch the low home note. It comes once, on the word "home".
- Six notes, one octave, sixteen bars, one pull of the oars a bar.

**Is it like a song that exists?** Three checks: each line and the whole slid along 12,977 folk tunes (German, Chinese, Irish,
Scottish, English, American) in any key at three speeds (`tools/sound/tune-check.py`, `tune-check.txt`); the opening notes of each line looked up
at RISM, the world's catalogue of old written music; and my own memory. The whole tune's nearest is 1.60 semitones off on average, about
what a stranger is (1.66 for tunes of the collection against each other). Single short lines have near neighbours, as every
short folk line does (the third is closest, 0.39, to a line in "Neal Gow's Wife"). RISM has no match for lines 1, 3 and 4, and one for
line 2's eight notes, in any rhythm. **Not checked: songs of the last hundred years.** Hum it to a phone's song finder before it is final.

## What to listen for

| File | Length | Listen for |
|---|---|---|
| `song-1-hummed-at-home` | 0:44 | One woman, unhurried, in a hut, surf far off. A breath before a line, small slides, no two notes alike |
| `song-2-shell-from-the-shrine` | 0:38 | The first line only, twice, on a shell horn, the falls beside it. It ends in the air, like a question; the cliffs give it back |
| `song-3-bone-city` | 0:57 | A bone flute; after each line a second flute, farther off, gives back its last two notes, as those people answer with your last words |
| `song-4-stilt-city` | 0:36 | Struck stilts, every note twice, the second softer and wetter: a lamp and its double |
| `song-5-cap-town` | 0:34 | Drums of cap skin, a little late, a wrong note leaning on many of them: they never say a thing straight |
| `song-6-lashed-hulks` | 0:48 | Plucked ropes over the hull's boom, fast, no gap left empty, twice round: hagglers |
| `song-7-giants-back` | 0:53 | Low pipes blown by the giant's breath, one breath a line, a drum of hide. Each line's last note bends up: they ask everything |
| `song-8-crew-at-the-oars` | 1:12 | Four strokes, then one man; a woman joins at the second line, an old man at the third, a girl at the fourth. The second time all four, never quite together |
| `song-9-village-under-the-arch` | 1:33 | One old voice, then more each line, sixteen the second time. The last "home" is held and opens into three notes, the arch ringing, the sea under it |
| `storm-1-on-the-beach` | 3:00 | See below |
| `storm-2-in-a-hut` | 3:00 | The same storm, the same moments, through walls that creak; at 0:57 the thatch goes and it is all let in |

**Do you hear the same tune in 3 to 7?** That is the question those five are for.

## The storm

![The storm's 22 minutes](storm-whole.png)

All 22 minutes were made at their true speed and measured every ten seconds, from both places (`storm-whole.tsv`). The mixes are three
minutes: the storm's clock runs faster in some stretches, the sounds never do, so the 25 seconds by which a roar leads its push are about eight here.

| Time | What happens |
|---|---|
| 0:00 | Nearly nothing, and one low note that only grows; thunder far off |
| 0:18 | The wall. The canoe shed goes at 0:22 |
| 0:38 | The first push. At 0:46 a lull, and the next roar rising in it |
| 0:55 | The second push, 1:10 the third |
| 1:20 | The door shuts |
| 1:22 | The eye. Drips, the sea heaving, someone old calling twice, thunder all round and none here |
| 1:40 | The hill begins to roar, behind you |
| 1:51 | The wind is back. 2:08 the last push, the longest |
| 2:20 | The wind dies before the rain does |
| 2:40 | Drips and the surf |

- A push is 5 to 8 dB louder than its lull on the beach; the eye is about 25 dB under a push, as quiet as the dawn before. Do not turn it up in the eye.
- Nothing clips: the highest peak in the 22 minutes is under the limit by 1 dB. The two mixes share one level, so the hut is as much quieter as it would be.
- The loudness follows the game's own levels for wind, rain and surf, but the balance of the new sounds is mine, not yet heard in play.

## What still sounds like a machine, as far as measures tell

What was measured against the real voices is in `voices.txt` (a star is outside what eight in ten of them do).

- **The hum is close but too clean.** It slides, swells, drifts and trembles as real ones do, but has less breath, and almost nothing over 2 kHz. The first try was nearly a pure tone.
- **The words are the weak part.** The rowers and the village sing vowels with soft consonants; you may catch "home" and "stone", not the lines. "S" and "t" are the most artificial. If it should be understood, a person must sing it.
- **The rowers are too steady on their notes,** about half a real singer's drift, and all sixteen villagers come from one throat resized.
- **The caller in the eye** is a voice's shape, not a word.
- **The thatch** crackles in separate small sounds in the hut's first half. You called something like that "weird" once, in the water. Say if it is here.

## What it costs in memory

As the game holds sound, 88 KB a second (`clips.tsv`): the song's twelve clips 39 MB if all were held, of which the village is 7.8, the hum 3.5, a city's
verse 2.2 to 4.8, the shell 1.3 and each rower 2.6. A place needs its own only. The storm's 17 MB, let go when it is past. Each clip takes under 2 s to make, the
village about 20 s: it must be made ahead on another thread (`Sounds.Ready`).

## For whoever builds it with Unity

1. Compile it: `Echoes`, `OldSong`, `SungVoice`, `SongPlayers`, `SongRecipes`, `StormHeard` in `Scripts/Sound/` have never been compiled by Unity.
2. With `-song`, ask by name: `Sounds.Once(SongRecipes.Hum, at, ...)` and the others. Start all four rowers' clips at the same catch of the oars, each at its own seat, late by
   `RowerLate`; the clip's first pull is 0.5 s in and a bar is 1.8 s, so either row to it or play it at the stroke's pace (the pitch goes with it, so within a tenth).
3. The storm: `StormHeard.At(shape, RuiningStorm.HereAt(...).since)` gives each layer's loudness, `StormHeard.Loops` its loops; wind, rain and surf are the game's own. Put the
   hill's roar at the hill and the wall's at `WallAt`. `core/SoundRender/StormPieces.cs` shows the whole mix, its moments and the hut's walls. The takes that share a name (drips, creaks) need a name each in `AskedSounds`.
4. The storm uses the second wind, rain and surf (`-sound-2`); with the first ones it was not tried.
5. The switch is listed under S08 with no tidy-up issue: the curator's to open if this goes on.

## Make it again

`node tools/sound/sound.mjs song` (about two minutes; ffmpeg, and Python with matplotlib named by `SOUND_PYTHON`). The recordings measured against are the sung queries of the Tararira set
(Zenodo 24750005, CC BY 4.0), not kept here: `python3 tools/sound/voice-numbers.py <wavs> --real <folder>`.
