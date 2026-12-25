# The first charm cast while standing aboard (T153, 2026-12-07)

The user saw a hitch casting a spell standing on a boat in the 12-04a playtest. B378 and B385 measured the casts from a
bench view over open sea, with the cast called directly: no charm in a hand and no boat near. Here the casts are made
the way a player makes them, on the PC (Direct3D 11, 1920x1080 in a window, no Editor open), develop's build at
c0f5dd1f: `node tools/measure/meteor/cast-aboard.mjs <folder>` (`Measure/CastAboard`). For each boat (the raft off the
village; the ship laid at her pier, the player by her wheel) and each charm, the game starts afresh (cold), the charm is
put in the right hand, the look goes to the sea 60 m off, the left hand closes (the gather) and opens once it is full
(the cast); 15 s later, once the charm is ready again, a second cast 50 degrees round. Each frame is timed from the take
(2 s before the gather in the first round) to 3 s after each cast, with the frame's phases, our dearest costs, the
collector's collections and the bytes made. The window below is 2 s before the gather to 3 s after the cast.

## The table

"Before" is develop's code; "after" has the one fix below (the raft's runs do not reach it, so they are not run again).
The bar is 16.6 ms. "Aim 8+" counts the frames where the held charm's own update took 8 ms or more.

| Boat | Charm | Cast | Worst frame, before / after (ms) | Frames over 16.6, before / after | What took the worst frame |
|---|---|---|---|---|---|
| raft | meteor | first | 21.3 | 8 of 896 | the sea's once-a-second mix (`Sea.Mix`, 10.7 ms) |
| raft | meteor | second | 34.0 | 41 of 807 (38 with aim 8+) | the held charm's aim (`SpellCharm.LateUpdate`, 18.7 ms) and the sea's mix (9.5) |
| raft | wave | first | 22.1 | 11 of 867 | the held charm's aim, 16.0 ms |
| raft | wave | second | 35.6 | 22 of 1049 | the held charm's aim, 19.7 ms, and the sea's mix, 9.7 |
| raft | lightning | first | 22.7 | 11 of 855 | the sea's mix (9.5 ms) and the aim (8.1) |
| raft | lightning | second | 33.9 | 43 of 808 (40 with aim 8+) | the held charm's aim, 18.5 ms, and the sea's mix, 9.7 |
| raft | iceberg | first | 23.4 | 11 of 858 | the sea's mix (9.6 ms) and the aim (8.6) |
| raft | iceberg | second | 19.5 | 6 of 846 | the sea's mix, 10.0 ms |
| ship | meteor | first | **101.6** / 21.9 | 21 / 18 of about 530 | before: its landing, 85 ms making the ship's patches' view (`Meteors.Update` 88.9); after: the landing 8.9 ms, the aim 7.7 |
| ship | meteor | second | **102.2** / 21.8 | 16 / 16 of about 570 | before: its landing, as the first; after: the sea's mix, 10.2 |
| ship | wave | first | 25.7 / 22.2 | 20 / 18 of about 540 | the sea's mix (10 to 12 ms) and the aim (7) |
| ship | wave | second | 27.9 / 22.9 | 17 / 14 of about 560 | the sea's mix, 9.8 to 12.4 ms |
| ship | lightning | first | 24.7 / 22.3 | 20 / 19 of about 535 | the sea's mix, 10 to 12 ms |
| ship | lightning | second | 21.3 / 22.8 | 12 / 13 of about 580 | the sea's mix, 9.7 to 10.1 ms |
| ship | iceberg | first | 25.1 / 24.4 | 19 / 19 of about 526 | the sea's mix, 12.2 to 12.3 ms |
| ship | iceberg | second * | 23.6 / 23.8 | 21 / 20 of about 500 | the sea's mix, 9.7 to 10.6 ms |

\* The ship's second iceberg was gathered and let go but refused at the release (too near the first berg or a boat),
so it was a cancel, not a cast; its frames are the gather's.

- **No collection and no shader's first use makes a long frame.** The collector ran 12 to 14 times in each window,
  incrementally (its 1 ms slice, T92); 24 of the 437 frames over 16.6 held a collection, each explained by our own
  code's time in it. Every frame over 16.6 has its time in our code on the main thread: the drawing's own share
  (`render`) is at most 4.0 ms (the take's frame) and the wait for the screen at most 1.3 ms. Shader compiles are not
  counted in a release build (the profiler's markers are a development build's); none is inferred.
- **After the ship's landing frame** the next one took 24 to 28 ms catching up 8 physics steps (before the fix only).
- **Taking the charm**: the frame after it comes into the hand takes 12 to 19 ms (its first aim, its icon's first
  draw, `SpellCharm.OnGUI` 3 ms), 2 s before the gather.

## What causes a cast's long frames aboard

1. **A meteor landing near the ship: 85 ms in one frame. Fixed.** Every landing within about 90 m of the ship
   (`MeteorTargets.Reached`: her length twice and 10 m) makes her patches' view for the strike (`MeteorTargets.Of`,
   `PatchedBoat`), which asks each of her 15,708 patches whether it is a floor (`BoatPatches.RoleOf`): six string tests
   a patch, culture-aware, about 5 microseconds each in the build. Over open sea, with the ship stowed or far, no
   landing reaches her, which is why B378 and B385 never saw it. The fix: the tests are ordinal
   (`System.StringComparison.Ordinal`, the same answers for the ships' plain names: the same 5,705 patches found
   "other"); `MeteorTargets.Of(ship)` 85 ms to 3.4 ms in the Editor, the landing's frame 102 ms to 21.9 in the build,
   its `Meteors.Update` 85 to 8.9 ms.
2. **The held charm's aim: 3 to 7 ms a frame, and about 19 ms whenever the look meets no sea within 400 m.**
   `SpellCharm.Aim` runs every frame a charm is held (before, during and after the gather): `MeteorAim.Point` walks the
   look out in 0.5 m steps, a sea height each, to 400 m (`MeteorAim.Farthest`), then 48 ground heights for its ring.
   Looking 60 m off it is 120 steps, 3 ms on the raft and 6 to 7 on the ship; looking at the horizon or over it (the
   look 1 to 2 degrees up: on the raft the rocking deck lifts it there again and again) it is 800 steps, 18.5 to
   19.7 ms, and with the frame's own 10 ms that frame is 25 to 36 ms. The second rounds' 33 to 43 long frames on the
   raft are this (the look passing over the horizon as it turned). Not a line or two: **a task to file**, below.
3. **The sea's once-a-second mix**, 10 to 14 ms in one frame (`Sea.Mix`, `Sea.Remember`, in `Sea.Update` or in the
   physics step as `HullsAhead.FixedUpdate`), puts most of the remaining long frames over the bar, cast or not. Not the
   casting's: it is T110 (#705, the sea's memory of the sky taken off the frame), already filed.

## Proposed follow-ups

- **A held charm's aim within 1 ms a frame** (a new task): `MeteorAim.Point`'s steps grow with the distance (the last
  step refined to a centimetre as now), or it stops once the look climbs past the highest the sea can stand there, or
  the aim is worked a few frames apart while the look barely moves; the ring's 48 ground heights only when the aim
  moved. Judged by `cast-aboard.mjs`: no frame over 16.6 that the aim's own time puts there, the raft's look over the
  horizon included.
- T110 (filed): the sea's once-a-second mix off the frame.
- The take's frame, 12 to 19 ms: the charm's first aim and its icon's first draw.
