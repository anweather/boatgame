# B05. Sound: what is missing, and levels by number

**Size:** M · **Milestone:** M1 · **Needs:** nothing (but only a person can say it is good)

## Goal

The places of the demo each sound like themselves, nothing is silent that
should not be, and nothing is far too loud. An agent cannot hear: this task
gets the sounds in and their levels sane by measurement, and leaves the
judging to the user.

## Now

- `Sea/SeaSound.cs`: six voices, each a loop of noise made from numbers
  (`Loop(name, seconds, seed, make)`: no audio files): wind, the sea's wash,
  water along the hull, rain, the motor, and one-shots for a landing and a
  slam. One `volume`. **Nobody has ever listened to it** (the handoff).
- `Sea/Lightning.cs` makes thunder, delayed by distance.
- Voices: Vivox taps (`Net/NetVoice.cs`).
- Silent now: the village's fire, the surf on a beach, footsteps (the
  robot's animation calls `OnFootstep`, which does nothing), a log dropped,
  a splash going into the water, swimming strokes, the sail (filling,
  flapping, the rope that raises it), oars, the anchor going down, the dock's boards,
  under water (the world should go dull), birds.

## Build

1. **A meter**, for tests: a component on the listener that keeps the level
   (RMS and peak over the last second, in dB) of what reaches the ears, as
   `VoiceMeter` does for a voice (`NetVoice.cs`), and can say which voices
   were playing. The measurer (`Play/Probe.cs`) reports "sound: -23 dB, peak -9 dB".
2. **The sounds that are missing**, each made from numbers in the way
   `SeaSound` makes its own (so nothing is added to the repository but code),
   each placed in the world where it comes from (3D, falling off with
   distance) unless it is the player's own:
   - Fire: a crackle and a low roar, at each fire (`Village`), by its size.
   - Surf: a wash that rises and falls with the breaking waves' period, along the
     nearest shore, louder with the sea's height (`Sea.shader`'s `Roller`
     has the period; B06 will change it: read it from one place).
   - Footsteps: on sand, on boards (the dock, a deck), in shallow water; from
     `OnFootstep` for the robot, or by distance walked.
   - Into the water and out; a swimming stroke; under water, a low-pass over
     everything else and a faint rumble.
   - The sail: a flapping sound when it flaps (`Sail.Luffing`), a creak when it fills.
   - Oars: a dip and a pull each stroke (`Oars`' period).
   - The anchor: a splash, the line running.
   - A log: a thud on sand, a knock on another log, a splash.
   - Birds: a cry now and then from a colony near the view (`Life/Birds`),
     by the seed and the clock (D2).
3. **Levels:** in each of the scripted run's test scenes, the level stays between -35
   and -12 dB RMS with peaks under -3 dB; the storm is the loudest test scene
   and a calm beach the quietest, by at least 10 dB between them; no voice
   is more than 15 dB over the rest together for more than a second.
4. **The voice over the storm:** a crew mate's voice at 3 m must be over the
   storm's noise by at least 6 dB at the ears (duck the weather a little
   while someone near is speaking: `VoiceMeter.Speaking`).

## Done when

- The scripted run prints a sound level for every test scene, inside the bounds of
  step 3.
- A list in the log of every sound added, what triggers it, and its level
  alone at one metre.
- Two ten-second recordings (the starting island's beach on an ordinary day; the storm)
  saved as wav files in `docs/backlog/pictures/B05/` for the user to listen
  to (capture with an `OnAudioFilterRead` writer; not over 2 MB each).
- The frame time is not worse (`Cost.Of` on every new update; the scripted
  run's slowest frame).

## Not in this task

- Music. Recorded sound files. Judging whether it sounds good.

## Notes

- Mark this `Done` only as "built and measured". Say in the log, and in the
  tracker's row, that it waits on the user's ears.
