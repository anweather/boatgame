# The sound (B05)

Code in `Assets/Boat/Scripts/Sound/` and `Scripts/Sea/SeaSound`. All made from
numbers, no recordings (`Noise`: `Maker`, `Loop`, `Once`, fixed seeds, D2).
Nobody has listened to it yet: the levels are sane by number only.

## The voices (`Voices`)

- Keeps every sound the game plays: loops (`Voices.Loop`, turned up and down
  each frame by their owner) and one-shots from a pool of 40 (`Voices.Play`).
- Each is placed where it comes from and falls off with distance
  (`Voices.Fall`: full within its near distance, then near over distance, gone
  at its far) unless it is the player's own.
- The weather's voices (wind, wash, hull, rain, surf, thunder, the flapping
  sail) duck `DuckDb` (12 dB) over 0.3 s while a crew mate within 8 m is
  speaking (`VoiceMeter.Speaking`, or `SeaSound.TestSpeaker`).
- Thunder (`Lightning`) and `SeaSound` play through `Voices` too.

## What plays

- `SeaSound`: wind, wash, water along the hull, rain, landings, the motor,
  each a loop of noise made from numbers; the mast's creak (at a mast strained
  past 55%, and in the first trip's gust, `../Land/CLAUDE.md`); the dulling under
  water.
- `WorldSound`:
  - each village fire (a crackle and a roar by its size, a third by day);
  - the surf at the shore nearest the ears, placed there, crashing and running
    out with the breaking waves' period (`Surf.Behind` at 25 m off the shore),
    louder with the breakers' height, `Surf.Lee`;
  - birds' cries from colonies within 260 m (`Colony.At`, each bird at moments
    from the seed and the clock, none roosting or sheltering).
- `DeedSound`:
  - this machine's player's footsteps (each 0.75 m walked, 1 m run): on a deck
    as aboard; on sand; on boards when 0.2 m over the island's ground; in the
    shallows when in water; a jump's landing;
  - into and out of the water, a stroke each 1.1 m swum, a rumble under water;
  - from the boat nearest the ears: its sail flapping while it is not pulling, filling,
    the rope that raises the sail as it is hauled, the oars' dip and pull each
    stroke, the anchor's splash and its line running;
  - the raft's free logs and mast thudding on sand, knocking on each other,
    splashing in.
- Voices of players: `NetVoice` (`../Net/CLAUDE.md`).

## The meter (`SoundMeter`)

On the listener (put there by `SeaSound` with the dulling under water).

- Heard: the mix as sent to the speakers, RMS and peak over the last second
  of real time (`HeardDb`, `HeardPeakDb`), and `Record(path, seconds)` to a
  wav.
- Worked out, while `Measuring`: the voices mixed again on the game clock at
  the settings' own sound level (0.7) and the speakers' pan (-3 dB), so the
  scripted run's numbers are the same every run (`LevelDb`, `PeakDb`,
  `GroupsDb` each voice, `Playing()`).
- A test scene's sound: `BeginStretch`, `Stretch()`; the line the scripted run
  prints: its level, the quietest and loudest second, the peak, the loudest
  voice over the rest, and any voice 15 dB over the rest for two seconds or
  more. The scripted run's lines end with each test scene's sound.

## Check

`node tools/sound.mjs [levels] [voice] [alone] [record <folder>] [--seconds 10]`
(Play mode):

- the level at the ears worked out and heard at the starting island's beach
  standing and walking, the raft at the village by day and night, the open
  sea, the storm and under water, and each voice's level;
- the storm with a crew mate's voice 3 m off (a voice made from numbers at
  -18 dB, `Editor/SoundCheck.Speech`, a stand-in for one through Vivox), with
  the duck and without;
- every sound alone at one metre at its loudest (`SoundCheck.Alone`);
- ten seconds of the beach and the storm as wav files, for a person to
  listen to.
