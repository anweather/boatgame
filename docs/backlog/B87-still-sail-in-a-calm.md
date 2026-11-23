# B87. In a calm the sail hangs: no wind on it

**Size:** S · **Milestone:** M1 · **Needs:** B59 (calm)

## Goal

Found by B73: in a dead calm the weather's wind is 0.00 m/s, but the sail still feels about 1 m/s,
because the sea's wind table bottoms out at wind level 0 (`SeaWeather.Speeds[0]`, 1 m/s). The user's
words for a calm (B59): "the sail hangs; you row or wait". The curator's call: a calm is truly still on
the sail.

## Build

1. The wind on the sail (and the pennant, and anything else the wind pushes) follows the weather's own
   wind down to zero in a calm, without changing how the sea's waves are made from the wind levels.

## Done when

- By script on the glass sea (Shift F9, `tools/glass.mjs`): the wind the sail feels under 0.2 m/s; a
  raft under full sail slows below 0.2 m/s within a minute; the pennant hangs.
- The quick scripted run's lines unchanged but for this; the check layers the change touches.
