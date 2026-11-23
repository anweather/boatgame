# B64. Voices carry by distance alone; the storm drowns them out

**Size:** S · **Milestone:** M1 · **Needs:** B05 (sound)

## Goal

The user, 2026-11-17, on sound (B05): "Part of the point of the storms is
to make it so that it's harder to hear people, so I don't want to have a
12 dB drop just to hear people. That's the point. And if we're using
proximity voice chat, let's just have it: if people are closer together,
then it's louder."

B05 turned the weather down 12 dB while a crew mate within 8 m speaks.
Take that out. How well a crew mate is heard depends only on how near
they are (and on the speaking horn, which carries a voice several times
as far), against whatever the sea and the weather are doing. In a storm a
crew has to get close, or use the horn, to be heard.

## Build

1. Remove the weather's duck under a nearby voice (B05's 12 dB): the wind,
   sea, rain, surf, thunder and sail stay as loud whoever speaks.
2. A voice's level falls with distance from the speaker (Vivox's
   positional voice, `NetVoice`), steeper than today if needed so that
   nearness matters: loud at arm's length, ordinary at a few metres,
   faint by 15 to 20 m on a still day. Settings for the curve.
3. The speaking horn is unchanged: with it a voice carries several times
   as far (heard at a hundred metres and more on a still day).
4. Nothing on the screen; no new button (D7).

## Done when

- `tools/sound.mjs voice` with B05's stand-in voice (-18 dB): its level over
  the background at 1, 3, 8 and 20 m, on a still day, a fair day and in a
  great storm, with and without the horn (a table). With no duck. In the
  great storm without the horn: over the storm at 1 m, under it by 8 m.
  On a still day without the horn: over the background to 15 m at least.
- The weather's levels unchanged whether anyone speaks (a number).
- The two-player voice test (`net.mjs ... online`) still carries a voice.
- The scripted run's sound lines unchanged but for the duck's removal; the
  check layers the change touches (`docs/backlog/README.md`).

## Not in this task

- The real Vivox voice level (B05 assumed -18 dB): measured when two
  people play.
