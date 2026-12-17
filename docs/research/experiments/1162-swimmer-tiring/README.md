# Experiment #1162: should the crew see a swimmer overboard tiring?

**Verdict: don't, as asked.** The question was whether to draw a swimmer tiring on the swimming body (slower strokes, the head lower, an arm raised and waved), so the helm can judge reaching them in time. From the ship's wheel at 60 to 150 m, the whole swimmer is 1 to 3 pixels on a 720-line screen. Every one of those cues is a fraction of that:
- the head lowered by 0.15 m is under one pixel;
- the stroke's splash halving is 3 pixels at 60 m;
- the raised arm is at most 4 to 14 pixels tall and about one wide.

The helm could not tell fresh from spent without being told. If the crew should know a swimmer is tiring, it has to be a sign that carries further than a body does, such as a cry heard across the water. That is a different idea (below).

## The question

When a player goes overboard far from the boat, should the crew see them tiring, so the helm can judge whether they will reach them in time? Now only the swimmer's own screen shows it. From "Keep it Together" (Patrick Redding, GDC; `docs/research/videos/notes/play-2026-12-16-gdc-keep-it-together.md`).

## What was built

**Outside Unity:** `core/Experiments/E1162/` (`dotnet run --project core/Experiments/E1162 -- <folder>`) writes `measure.txt`. It covers:
- the wash-up's clock (quoted from `WashUp`: the sign from 45 s, lost at 90 s, a boat within 60 m stops it);
- each cue's size on the screen from the helm's eye (`ShipPlan.HelmEye`, 3.82 m up; `Settings.FovDefault`, 60 degrees) at 60, 100 and 150 m, on 720 and 1080 lines;
- the share of a swell's time that the waves between hide the head.

**In Unity:** `core/Experiments/E1162/pictures.mjs <folder>` drives the open Editor's Play mode. It changes no game code. The ship is taken out to deep water, and a swimmer is posed by hand (`RobotBody.Pose`, swimming) 24 degrees off the bow, as the helm sees them after turning back. There are three states:
- fresh: the head 0.25 m up, the strokes at full pace;
- tiring: the head 0.17 m up, the strokes slower;
- nearly spent: the head 0.10 m up, an arm raised.

Each state is pictured from the helm's own eye (the player's camera at the wheel, turned to the swimmer, 60-degree view, 1280 × 720) at 77, 121 and 175 m. Those are the 60, 100 and 150 m from the ship's middle, plus the helm's place aft.

## What was measured and pictured

From `measure.txt`:

| cue, fresh → spent | 60 m | 100 m | 150 m |
|---|---|---|---|
| head over the water, 0.25 → 0.10 m (720 / 1080 lines) | 2.6 → 1.0 / 3.9 → 1.6 px | 1.6 → 0.6 / 2.3 → 0.9 px | 1.0 → 0.4 / 1.6 → 0.6 px |
| arm raised over the water, 0 → 0.92 m | 0 → 9.6 / 14.3 px | 0 → 5.7 / 8.6 px | 0 → 3.8 / 5.7 px |
| a stroke's splash across, 0.6 → 0.3 m | 6.2 → 3.1 / 9.4 → 4.7 px | 3.7 → 1.9 / 5.6 → 2.8 px | 2.5 → 1.2 / 3.7 → 1.9 px |

In a 2 m swell, the waves between hide a spent swimmer's head 19% of the time at 100 m and 40% at 150 m. In a 3 m swell it is 41 to 57%. The raised arm stays in sight in a 2 m swell.

The pictures: `zoom.jpg` crops each picture's middle at three times its size. The rows are 77, 121 and 175 m from the eye; the columns are fresh, tiring and spent. The full frames are `helm-<distance>m-<state>.jpg`.
- At 77 m the swimmer is a dot 3 pixels across, mostly the hat. At 121 m it is 2 pixels, and at 175 m one.
- The whitecaps around it are larger than the swimmer.
- The spent swimmer's dot is a pixel or two taller than the fresh one's. Nobody would read that without being told what to look for.
- The ship's own mast, shrouds, rail and wheel cross the line to the swimmer in four of the nine frames.

`close-spent.jpg` is the spent swimmer from 5 m. It shows what the far pictures shrink: the hat and the shoulders over the water.

**What was not pictured: the raised arm.** `RobotBody` lays a hand where it is told only in the frame after `Pose`. The animator's own swim takes the arm back in the frames before a still is captured. To picture it, the body would have to be posed every frame, which is game code that an experiment keeps out. The numbers above give the arm's size. It would be a mark one pixel wide and up to 10 tall at 60 m, in the waves and spray.

## Why not

- **D7 and D24 rule out a mark on the screen.** So a sign has to be read off the world, and a body 60 to 150 m off is a few pixels in a 60-degree view.
- **The helm's time is short.** The wash-up runs 45 s from the first sign to lost. The ship has to come within 60 m to stop it.
- **Waves hide a tiring head more than a fresh one** (19 to 57% of the time in 2 to 3 m seas). That is a cue in itself, but it can't be told apart from the swell.

## What could work instead (a new idea, not this task)

A sign that carries by sound, as the source's best rescue does (L4D's smoker: a sound everyone learns). A tiring swimmer could give a call or a splash heard across 150 to 200 m, louder and more often as the weariness grows. The players' voices already carry by distance (`NetVoice`), so a swimmer can already shout. Whether the game should add its own sign is the question for the curator.
