# The sound (B05)

Code in `Assets/Boat/Scripts/Sound/` and `Scripts/Sea/SeaSound`. All made from
numbers, no recordings (`Noise`: `Maker`, `Loop`, `Once`, fixed seeds, D2).
Nobody has listened to it yet: the levels are sane by number only.

## The voices (`Voices`)

- Keeps every sound the game plays: loops (`Voices.Loop`, turned up and down
  each frame by their owner) and one-shots from a pool of 40 (`Voices.Play`).
- Each is placed where it comes from and falls off with distance
  (`Voices.Fall`: full within its near distance, then near over distance, gone
  at its far) unless it is the player's own; or by a fall of its own
  (`Voice.fall`, a crew mate's voice by `NetVoice`'s curve) and made louder
  by `Voice.loud`.
- **Nothing ducks** (B64, the user: hard hearing in a storm is the point):
  the wind, wash, hull, rain, surf, thunder and sail are as loud whoever is
  speaking. A crew mate is heard by distance alone (`../Net/CLAUDE.md`).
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
    louder with the breakers' height, `Surf.Lee`; behind a reef the breakers
    are a fifth as high (`SurfBed.ShelterAt`, B53);
  - birds' cries from colonies within 260 m (`Colony.At`, each bird at moments
    from the seed and the clock, none roosting or sheltering).
- `DeedSound`:
  - this machine's player's footsteps (each 0.75 m walked, 1 m run): on a deck
    as aboard; on sand; on boards when 0.2 m over the island's ground; a jump's
    landing;
  - wading (B80, the user's playtest: the old step in the shallows "tinkled"):
    in water a step is a low swish and slosh (`Wade`, low-passed noise, no
    tones and no clicks), its clip by the depth (ankle under 0.3 m, knee
    under 0.7 m, waist), louder and lower the deeper (`WadeShallow` to
    `WadeDeep`);
  - into the water from a deck, a jump or a dive, and out of it onto a deck,
    with their bubbles and drips. A wave lifting a wader off its feet (deeper
    than `Sailor.swimDepth`, 1.25 m, for a moment) or a swimmer finding their
    feet is a deep slosh instead, at most once each 1.5 s (`WadeAgain`): it
    was "into" and "out of" the water with every wave, the tinkle;
  - a stroke each 1.1 m swum, a rumble under water;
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

`node tools/sound.mjs [levels] [voice] [alone] [wade] [record <folder>] [--seconds 10]`
(Play mode):

- the level at the ears worked out and heard at the starting island's beach
  standing and walking, the raft at the village by day and night, the open
  sea, the storm and under water, and each voice's level;
- `voice`: a still day, a fair day and a great storm with a crew mate's
  voice (a voice made from numbers at -18 dB, `Editor/SoundCheck.Speech`, a
  stand-in for one through Vivox; `SoundCheck.Speak(distance, horn)`) at 1,
  3, 8 and 20 m, and through the horn at 100 m too: a table of the voice's
  level and how far over the rest, and the rest with nobody speaking and
  with a crew mate speaking at 1 m (the same, but for the weather's own
  change from one stretch to the next);
- every sound alone at one metre at its loudest (`SoundCheck.Alone`);
- `wade`: wading along the starting island's shore ankle, knee and waist deep
  (`SoundCheck.Wade(depth)` finds the nearest ground that deep and walks along
  it), each voice's level, and the wading clips' level and spectrum
  (`SoundCheck.Bands`: energy above 4 kHz against below 1 kHz, and the shares
  above 4 kHz and from 1 to 4 kHz, where a tinkle sits);
- ten seconds of the beach, wading knee deep and the storm as wav files, for
  a person to listen to, each with its level and spectrum
  (`SoundCheck.BandsOfWav`).
