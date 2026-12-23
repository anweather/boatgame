# #1321: a shark that warns before it comes

**The question:** would a shark that answers a swimmer with a display (a slow look pass, then the fins dropped, the back
hunched and the head swinging, then a fast close pass) read as a warning a player can learn and swim away from?

**Verdict: needs Unity to tell, with two of the issue's rules changed first.** The pose shows plainly at the distance it
would be given, but by the issue's own numbers nobody can swim clear in time, so a player who read it right would be
passed anyway and learn that the sign means nothing. And no swimmer would meet today's shark at all. Whether someone
who was never told swims away is a question for a play, which can't be answered here.

## What was built

`core/Experiments/E1321/` (`dotnet run -c Release --project core/Experiments/E1321 -- <folder> [<folder for the film's frames>]`):

- `WarningTrial.cs`: the shark as fixed steps from when it notices a swimmer at 25 m. It comes to 7 m, looks for 6 s,
  displays, passes at 6 m/s and leaves. No chance in any step (D2).
- The display's pose, on the game's own shark shape and swim, drawn with the game's under-water haze. The game's shark
  has **no pectoral fins**, so the trial adds two (a triangle each).

## What was measured

**Can a swimmer who reads it get clear?** They swim straight away; the shark, at 0.8 m/s, keeps circling them.

| rule | steady swim (1.2 m/s) | hard swim (1.62 m/s) |
|---|---|---|
| the issue's: display 4 s, ends past 15 m | passed, even if they leave at once | passed |
| the issue's: display 6 s, ends past 15 m | passed | passed |
| display 9 s, ends past 15 m | passed | clear if they leave within 1 s |
| **display 6 s, or ended by 2 s of swimming away** | **clear, leaving up to 3 s late** | **clear** |

From 7 m to 15 m is 8 m: 6.7 s at a steady swim with the shark standing still. The sign has to answer the swimmer's
turning away, not the distance they reach. That is also the better lesson: the shark is seen to break off because they left.

**Does the pose show?** On a 1080 line screen, side on:

| distance | the shark | the pose changes | the shark's own colour left by the water |
|---|---|---|---|
| 8 m | 396 x 167 px | 55% of its area | 83% |
| 15 m | 214 x 88 px | 57% | 51% |
| 20 m | 160 x 66 px | 57% | 30% |
| 25 m | 128 x 53 px | 57% | 16% |

`poses.jpg` (columns 7, 15, 20 and 25 m; rows cruising and display side on, then cruising and display at an angle):
the display is plain at 7 and 15 m, can be made out at 20 m if you are looking for it, and is lost at 25 m, where the
shark itself is a faint smudge. So the issue's "must read at 20 to 25 m" is half met. It matters little: the display is
given at 7 m. The dropped fins and the hunched back do the work; the fins alone change only 7 to 14% of its area.
`warning.mp4` is the whole meeting from a swimmer who stays (29 s). No reference footage was to hand to set beside it.

**Would anyone meet it?** Not today. Over 85 islands of three worlds, 36 with a shark, its home is 204 m from standing
depth at the nearest and 300 m in the middle case. It lurks within 32 m of that. A swimmer off a beach or a reef
never comes near. It never hunts either (#1322 found why).

## What it would cost

Medium, as the issue says: about 100 lines of plain steps with tests, two fins on the shark's shape, one more value for
each fish in the shader. Two things the issue doesn't count:

- the steps start from a swimmer, not the clock, so with several players one copy (the host) must decide which swimmer
  it noticed and when, and send that; today nothing about the fish is sent;
- the shark must live where people swim (the move in #1322).

## What a builder with Unity must still do

1. Do #1322's move of the shark first.
2. Behind a flag, build the trial's fourth rule and the pose, with the two fins.
3. Film it from a swimmer's eye in the game's light beside real footage of a grey reef shark's display.
4. The play: someone never told what it means, twice. Take it if they swim away at the display, and sooner the second time.
