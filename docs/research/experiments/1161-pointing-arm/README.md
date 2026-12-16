# Experiment #1161: the pointing arm

**Verdict: take it.** The arm as built points about 7 degrees to the side of what the
pointer looks at, and about 3 to 4.5 degrees upward. Its line never comes down to the sea,
so it points into the sky. With the sign off the bow, the helm sees it 1.8 to 4.5 degrees off the arm's line
(5.6 for the left arm reaching across), so a helm usually misses it on the first glance.
An arm held along the look (yaw and pitch) brings every one of those numbers under
0.2 degrees, with no range needed. The two-player picture in Unity is the last check, and it
belongs to the task below.

## The question

When a crewmate holds an arm out at a sign (a fin, white water over a reef, a sail), can the
helm read from that arm which way to look and steer? Or does the arm as built
(`FreeHands.Hand`, `Ahead`: `(±0.12, 0.05, 1)` in the body's turn, from a shoulder 0.2 m to
the side) point too far off to trust?

## What was built

`core/Experiments/E1161/`, a console program that reads the core and changes nothing:

```sh
dotnet run --project core/Experiments/E1161 -- docs/research/experiments/1161-pointing-arm
```

- The pointer stands at the bow with eyes 3.12 m over the sea (a 1.5 m deck plus
  `RobotBody.EyeHeight`). The body is turned to the look's yaw, as a standing sailor's is.
  The shoulder is `Sailor.Shoulder`'s offset and the reach is `FreeHands.Reach × 0.95`, as
  `NetSailor` draws it.
- The arm as built is the game's own `FreeHands.Hand(FreePose.Ahead, …)`. It is compared with
  three other arms:
  - **aimed**: the shoulder-to-hand line goes through the looked-at point;
  - **yaw-aimed**: turned to the sign, but keeping the built rise;
  - **along the look**: parallel to the look, from the shoulder.
- The helm's eyes are at the same height, 5, 10 or 15 m astern. The sign lies on the sea
  100 m, 500 m or 2 km off, dead ahead, 30 degrees to starboard, or abeam. Round 4 adds a wheel
  2 m off the middle and a sail's top 8 m up.
- What is read, for each case:
  - **arm**: where the arm points, against where the sign lies from the shoulder.
  - **rise**: how far the arm's line runs above the line to the sign.
  - **sea**: where the arm's line meets the sea.
  - **steer**: the arm's direction, against the helm's own bearing to the sign.
  - **look**: how far from the sign the helm's eye lands, looking along the arm's line at the
    sign's range.
  - **offline**: how far the sign lies off the arm's line in the helm's view.
  - **seen**: how long the arm looks from the wheel.
  - **slop**: how far off the line the sign would seem if the helm judged the arm's slant on
    screen 2 degrees wrong.
  - **first glance**: offline within 2 degrees (yes), within 5 (edge), or more (no).
- All the numbers are in `measure.txt`.

## What was measured

Round 5, the worst over three bearings and three wheel places, with the starboard arm (the
built left arm across the body is in brackets):

| arm | range | arm off | steer off | sign off the line | first glance (of 9) |
|---|---|---|---|---|---|
| as built | 100 m | 6.96 | 15.37 | 4.35 (5.6) | 2 |
| as built | 500 m | 6.87 | 8.56 | 3.31 (4.5) | 2 |
| as built | 2 km | 6.85 | 7.27 | 3.48 (4.3) | 3 |
| yaw-aimed | 500 m | 0.00 | 1.70 | 3.19 | 3 |
| along the look | 100 m | 0.11 | 8.53 | 0.15 | 9 |
| along the look | 500 m | 0.02 | 1.72 | 0.03 | 9 |
| along the look | 2 km | 0.01 | 0.43 | 0.01 | 9 |
| aimed | 500 m | 0.00 | 1.70 | 0.00 | 9 |

- **As built, the arm is about 6.9 degrees out at every range, and its line rises 2.9 to
  4.5 degrees.** For a sign on the water the line meets the sea "never". Looking along the
  arm to the sign's range, the helm's eye lands 7.3 to 8.3 degrees from it in every case.
  With the sign 30 degrees off or abeam, it sits 1.8 to 4.5 degrees below and to one side
  of the line as the helm sees it (the left arm across the body: up to 5.6). Dead ahead the
  number is 0.1 to 3.5, and every "yes" in the built arm's first-glance count is one of
  these cases. They pass only because the arm points almost straight away from the wheel:
  it looks 0.3 to 0.8 degrees long there, too short to read a slant from.
- **The rise matters as much as the turn.** Correcting only the yaw still leaves the sign
  about 3 degrees off the line in the helm's view, so the first glance stays at 3 in 9.
  Pitch is half the fix.
- **An arm along the look is as good as one aimed at the point.** The shoulder's 0.2 m offset
  costs 0.15 degrees at 100 m. The game needs no range and no ray: only the look's rotation
  applied to the arm.
- **What stays, whatever the arm.** "Steer" up to 8.4 degrees at 100 m abeam is parallax:
  the bow and the wheel see a near sign at different bearings. It shrinks to 1.7 at 500 m and
  0.4 at 2 km. The helm's own reading of the arm's slant (slop, 0.8 to 3 degrees, largest
  abeam where the sign is far across the view from the arm) is the true limit once the arm
  points right. Neither is the arm's fault, and a helm who looks along the line in their own
  view still lands on the sign.
- A sail's top 8 m up hides the fault: the rise happens to line up with it. On the
  sea, where most signs are (fins, breakers, a buoy), the fault shows in full.

## Pictures

- `plan-30deg-500m.png`: from above, a buoy 500 m off at 30 degrees. Each arm's line is
  drawn out. Round the buoy, the built right arm passes about 60 m to one side, the left arm
  about 60 m to the other, and the aimed arm passes through it.
- `helm-view-30deg-500m.png`, `helm-view-90deg-500m.png`, `helm-view-0deg-500m.png` and
  `helm-view-30deg-100m-15m.png` show the helm's view from the wheel. Each has three panels:
  the built right arm, the built left arm and the aimed arm. The arm's line is drawn on in
  yellow, and a 2-degree ring is drawn round the buoy. With either built arm the line runs
  above the horizon and past the buoy. With the aimed arm it ends on the buoy.

## What isn't answered here

- How a helm really reads an arm on screen. Slop is a modelled 2 degrees, and an end-on arm
  (a sign dead ahead, with the wheel astern) is hard to read with any arm.
- The real arm is bent at the elbow by `RobotBody`'s reach. Only the shoulder-to-hand line is
  measured here.
- Whether it reads on a rolling deck. Unity's two-player picture says that.

## The real task

`FreeHands.Hand` for `Ahead` takes the look's rotation (yaw and pitch) instead of the body's
yaw. The way becomes `look * (0, 0, 1)` from the shoulder, or the built `±0.12` turn dropped
and the pitch added. `NetSailor` already carries the look's pitch to every machine (it passes
`pitch` to `robot.Pose`), so the change shows on every machine without new data. Add a core
test that the arm's line passes within a fraction of a degree of the looked-at point 100 m
off. Then take the two-player picture: the bow and the wheel, a buoy at 500 m, the old arm
against the new.
