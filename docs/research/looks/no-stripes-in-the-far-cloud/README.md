# Level stripes in the far cloud over home's trees (#1795)

**The bench was wrong while this was measured** (`../no-stripes/README.md`): the mend is real, but the counts and pictures here are not exact. With the right bench: 12.5 % before, 3.5 % after.

All pictures are the sky bench's (the game's own shaders and weather, no Unity). The view is the user's: half past ten, home's shore, the turn's 60th frame.

![Before](before.jpg)
![Now](now.jpg)

![Close: before, now, and asked every 100 m](close.jpg)

**What it is.** The striped cloud is not a heap but the torn overcast's far bank, some 30 to 45 km off, seen almost edge on under the big heap's foot.

**The cause.** How much overcast there is (`CastShare`) was asked once every 1,500 m along a look and held until the next asking. Looks at one height enter the clouds at one distance, so all of them
jumped at the same places: a shelf every 1,500 m, one above the other. The places hang on where a look enters the layer, not on its shift from frame to frame, so nothing blurred them.

![One thing changed at a time](the-cause.jpg)

| one thing changed | level gaps |
|---|---|
| nothing | 7.5 % |
| asked every 3,000 m | 8.2 %, half as many stripes, twice as thick |
| asked every 100 m | 2.7 %, none to see: the hollows a whole cloud has |

Finer steps, no longer strides, no hurried steps, more steps in the far band, no clear air skipped, and the heaps' wobble, lumps, billows and foot, the rain, the storms' bodies and the islands' clouds taken away
one by one all left the stripes as they were (by eye).

**The count.** `node tools/sky-bench/level-stripes.mjs`: the share of dots darker than the lightest within a tenth of a degree on both sides. `level-stripes.test.mjs` holds it under 3.5 %.
Upright gaps: 0.04 %. The upright joints between the groups are too soft for the count.

**The mend.** What the map says (the two means of the overcast, the storm near by) is asked at both ends of a stretch and runs evenly between, and the share is worked out from that where a step looks at
the cloud. One stretch's end is the next one's beginning, so nothing jumps. A storm's clearing has too steep an edge for that: it is asked at the step, on stretches where it changes. No blur, no finer steps.
Because the readings are means over 7.5 km and more, a stretch may now be 2,500 m (`CastShareEvery`), which pays for most of the rest.

**Against the picture asked every 100 m,** which is the right one: 0.6 to 0.8 of 255 off on the mean in three places, 1.8 to 2.8 before. Stretches of 1,500 m would be nearer (0.3), but cost the village 3.6 %.

**What it costs** (the whole sky, sums and reads counted on the bench, before to now), in a new player's fair weather and in the weather of the pictures here:

| the eye | fair: sums | reads | as pictured: sums | reads |
|---|---|---|---|---|
| the village | +2.9 % | +2.4 % | +0.3 % | -0.1 % |
| the ridge | +0.3 % | +0.8 % | -0.6 % | -0.7 % |
| home's shore | +0.5 % | +0.6 % | -0.4 % | -0.5 % |
| 14 km from a storm, half overcast | | | +3.4 % | +0.2 % |

Most of the village's is cloud the old steps left out: a look there now asks 83 times for cloud, 82 when asked every 100 m, 76 before (counted with stretches of 1,500 m). The storm's place is over 3 %, and **its limit in
`fluff-cost.test.mjs` is raised from 3,300 to 3,350 sums a dot** (3,165 before, 3,313 now). These are counts, not milliseconds: no graphics card was here. Unity's older compiler takes the trace in 107 s under Wine, 109 before.

**24 places** (home's shore toward the bank; level gaps in per cent, before to now; full clouds, then light ones):

| hour | eye 2 m | 12 m | 150 m |
|---|---|---|---|
| 7 | 7.6 to 3.9; 6.2 to 3.9 | 7.7 to 3.9; 6.4 to 4.2 | 7.4 to 4.3; 6.0 to 4.8 |
| 10.5 | 7.4 to 3.3; 7.2 to 3.9 | 7.5 to 3.3; 7.4 to 4.0 | 7.8 to 3.2; 8.4 to 4.6 |
| 14 | 7.4 to 3.0; 6.6 to 3.6 | 7.3 to 2.9; 6.8 to 3.6 | 7.8 to 3.2; 7.7 to 4.1 |
| 17.5 | 7.0 to 3.2; 4.0 to 2.8 | 7.2 to 3.4; 4.0 to 2.9 | 6.0 to 3.6; 3.8 to 3.1 |

Four of the worst, asked every 100 m, have 3.9 to 4.4 %: what is left is the clouds' own form.

**The upright joints:** the ragged ends of the shelves, where each stopped short at a tear in the sheet; they went with them. What still stands upright in the bank, softly, are the sheet's own rolls seen edge on, and they are in the
picture asked every 100 m too. This is by eye: upright gaps were 0.1 % or less everywhere before the mend as well, so the count neither shows nor clears them.

**Is anything else held along a look?** By reading the code, not by trial: nothing that is drawn. The dampness round a place is asked at the same stretches and always ran evenly between. Held only to skip work, and erring toward asking:
whether the map is bare of storms (`MapBare`), how far off the next storm is (`StormsClearFor`, `BodyClearFor`), whether rain can fall within the next four steps (`RainWithin`, whose steps shift from frame to frame). The light toward the sun
takes the share at the step it is asked from, which now runs evenly.

**Turning,** 10 degrees a second, 60 frames, the same 24: the mean flicker (`flicker.mjs`, 2 is just seen) falls in every one, from 0.030 to 0.050 before to 0.026 to 0.045 now. The 99th percentile is the same or lower but in three
light-cloud places, where it rises by 0.01 to 0.03 (to 0.38 at the most).

The worst places, before and now: seven o'clock from 150 m, light ([before](seven-from-150-m-light-before.jpg), [now](seven-from-150-m-light-now.jpg)) and full ([before](seven-from-150-m-before.jpg), [now](seven-from-150-m-now.jpg));
half past ten from 150 m, light ([before](half-past-ten-from-150-m-light-before.jpg), [now](half-past-ten-from-150-m-light-now.jpg)); seven from 12 m ([before](seven-from-12-m-before.jpg), [now](seven-from-12-m-now.jpg)).

## The straight cut of the peak's cloud (9d1182853, merged in)

![From home's shore and from the sea at 7, 12 and 17:30, without and with it](peak-shore-and-sea.jpg)
![The streamer's end from the sea, close](peak-streamers-end.jpg)

From the sea the streamer ended on a faint upright edge, seen at 7 and 17:30; it is gone at all three hours, and the streamer tapers off, some hundred metres shorter. From the shore no straight cut was seen with or without it.
Nothing new stands there: the upright edge in the pale sheet behind it is the high cloud's own, and is there with the peak's cloud taken away.

## For the PC

1. `peak-turn`, frame 60 and the whole turn: a whole grey bank under the big cloud's foot, no level lines, no upright joints.
2. The same place at 7 and 17:30, and with the light clouds: the bank's left end was the most torn there.
3. Milliseconds at the village in fair weather and near a storm, three rounds before and after: the two places that cost more.

**On the bench:** hours with a low sun crash this machine's software driver (memory overrun in the driver, develop's shaders too); built with `SKY_BENCH_CC='cc|-fsanitize=address'` and `ASAN_OPTIONS=detect_leaks=0` it draws them, and
noon the same to the byte. `no-scissor.test.mjs` is red here with develop's shaders as well (a shower's rim 4.8 dots wide, 5.7 asked).
