# Experiment #1156: a fish's tail by its push, its body bent into its turns

## The question

Would a fish whose tail beats hard while it speeds up and rests while it coasts, and whose body bends into a
tight turn, read as a living fish, where now every fish wags steadily at a rate set by its speed and turns as a
stiff stick? (ABZU's art talk: the swim cycle driven by acceleration, "flickers of the tail ... then he'll coast".)

## What was built

Behind the flag `-fish-flick` (off, every number is as today):

- `Life/FishFlick.cs`: each fish's forward push (its change in speed) and turn rate, smoothed over 0.2 s. Its
  **drive** is the push (half a second's gain over its cruise), at least 0.35 in a bout while it is under its cruise,
  and rising with its speed from its cruise to 2.5 times its cruise (so a racing fish never glides). The tail's beat
  is 2.5 + 16 x drive radians a second and its strength 0.25 to 1.7 by drive.
- `Life/Fish.cs` feeds the swimmers' and the hunters' beat from it and hands (beat, strength, turn) to the shader.
- `Look/Shaders/Fish.shader` bends the body toward the turn: x += clamp(turn x 0.25, +-0.6) x (back - 0.3)^2,
  nose and tail toward the inside, a curve, not a hinge.

## Why the first films showed no fish

The first views were placed at schools found by `Shoal.Near` in the Editor's edit mode, which lays today's home
island. The views (and play) lay the **grown** home island, a plan centred near (-726, 192) about 1.2 km across,
so (61, 103) lay inside it: no open-sea school may sit within 60 m of an island's half-width, and the island's
own schools lay elsewhere. `Fish.Seen()` said "none near" through the whole film. The views now stand 6 m from
schools found by `Shoal.Near` inside Play mode (`views.txt`).

## What was measured

The beat against the speed over 67 s of the jacks' view (a jack pack beside a baitfish school, which strikes
from 58 s), every fish sampled about once a second of game time in the Editor's Play mode (`e1156-beats.py`
in the builder's scratchpad; the beat rate is radians a second of the tail's wave).

| | today | first try (racing from 1.3 x cruise) | kept (racing from 1 x cruise) |
|---|---|---|---|
| baitfish at 1.6 to 2.5 x cruise (88% of samples: a school swims well over its cruise) | 23.0 | 6.3 | 13.2 |
| baitfish at 1.3 to 1.6 x cruise | 18.9 | 4.4 | 8.9 |
| baitfish past 2.5 x cruise (bolting) | 41.3 | 15.2 | 17.8 |
| baitfish under cruise | 13.7 (median) | 6.9 | 7.7 |
| racing samples (1.3 x cruise or more) beating under 5 rad/s | 0 of 9,347 | **1,651 of 9,675** | 0 of 9,602 |
| jacks lurking at 1 to 1.3 x cruise | 10.1 | 2.7 | 2.9 (they coast) |
| jacks striking, past 2.5 x cruise | 35.6 | 18.2 | 18.1 |
| beat against speed (correlation), baitfish / jacks | 0.88 / 0.99 | 0.81 / 0.92 | 0.55 / 0.86 |

The first try failed the spec's own test ("no fish gliding on while it races"): a schooling baitfish swims at 1.6 to
2.5 times its kind's cruise almost all the time (the school's pull toward its middle and its heading add to the
cruise), so a racing floor from 1.3 times left a sixth of them coasting at speed. Kept: the racing beat begins at
the cruise.

## Fish were never drawn in a build

The second films, at the right schools, still showed no fish from the build, though the Editor drew them. Fish and
birds are drawn by `Graphics.DrawMeshInstanced` with materials made at run time; the build strips the instancing
variants of shaders no saved material uses (`m_InstancingStripping: 0`), so in every build both drew nothing. The
palms survive because the scene builder saves their materials with instancing on. Fixed here as its own commit (the
builder saves `Materials/Fish.mat` and `Bird.mat` with instancing on, and `Fish` and `Birds` copy them), and pushed
alone as `bugfix/fish-birds-drawn-in-builds`: the reef view from the build shows its fish after it.

## Pictures

`sheet.jpg` beside this file (full size `unity/Builds/pictures/E1156/for-user.jpg`): the baitfish and reef fish views
at 1, 4 and 7 s and the jacks at 30, 59 and 62 s (the strike), today on the left, the new tail on the right, from the
build. `zoom.jpg`: the reef fish and the baitfish three times larger, today above, new below. The films,
today and new side by side: `unity/Builds/E1156/<view>-side-by-side.mp4` (not in git).

## The verdict

**Needs the user's eye on the films; the numbers say it works.** Measured, the new tail does what was asked: jacks
lurking at their cruise coast (2.9 rad/s against 10.1), every fish beats hard when it pushes or races, and no racing
fish glides (0 of 9,602 samples). Seen, at the distances a swimmer meets a school (6 to 15 m, a fish 10 to 30 pixels
long at 1280x720) the difference does not show in a still: a still holds one pose, and the body's bend is at most
0.6 of the shape's width at the tail in the tightest turn. In motion the baitfish's slower, steadier beat and the
lurking jacks' coast are what changes; whether that reads as more alive is the question only an eye on
`<view>-side-by-side.mp4` can answer. The builder's lean: take it, cheaply, since it costs nothing per fish
(two smoothed numbers a fish) and the old beat was too fast for a cruising school (23 rad/s, near 4 beats a second).

## For take it, the real task

If the user says take it: make the flick the default (drop `-fish-flick`, keep `FishFlick`'s numbers, the racing beat
from the cruise), move `FishFlick`'s sums into the core with a test that no fish faster than 1.3 times its cruise beats
under 5 rad/s and a lurker at its cruise beats under 4, and picture the shark's strike close (the jacks' strike here
is 15 m off). Before any of it: the build's missing fish (above) must be merged, or nobody sees any fish at all.

## The outside half (added later, on `chore/T162-e-fishlife`)

**Verdict: don't turn the flag on as it stands.** For a school as it swims today, the thing asked for, bouts of beating
with glides between, never happens: baitfish and reef fish glide 0% of the time, because their steering never lets one
drop under its cruise. What the flag does to them is slow the tail while the fish goes just as fast, which makes it
slide more. Take the idea with two numbers changed (below), after the schooling of #1157, where baitfish do glide.

`core/Experiments/E1156/` (`dotnet run -c Release --project core/Experiments/E1156 -- <folder> [<folder for the films' frames>]`)
runs the game's own `FishFlick.cs` on copies of `Fish.Swim` and `Fish.Hunt`, 90 s at 60 steps a second, with a swimmer
coming into the school at 1.2 m/s. It agrees with the films' measure above (baitfish 22.7 rad/s today, 12.8 with the
flag; there 23.0 and 13.2). A third tail, `FittedTrial.cs`, keeps the flag's push, strength and glide, but

- sets the beat's rate so each beat carries the fish 0.7 of its length (the figure usually given for real fish, from
  memory, not looked up here), held between 1.5 and 25 rad/s;
- sets the bend to the curve the fish is really swimming (turn x length / (2 x speed), the same 0.6 limit).

| | gliding: flag | lengths swum a beat: today / flag / fitted (real about 0.7) | flag's bend over the true curve |
|---|---|---|---|
| baitfish | **0%** | 2.1 / **3.8** / 1.9 | 3.7 x |
| baitfish schooling by #1157's rules | 52% | 1.8 / 5.9 / 1.1 | 2.1 x |
| reef fish | **0%** | 0.74 / 1.3 / 0.70 | 1.3 x |
| jacks | 51% | 0.76 / 1.8 / 0.70 | 0.6 x |
| shark, given bait to strike | 1% | 0.24 / 0.38 / 0.70 | 0.4 x |
| shark, lurking (all it ever does today) | 0% | 0.22 / 0.38 / 0.70 | no hard turns |

- **The issue's own test passes for all three tails:** no fish at 1.3 times its cruise or more stops beating.
- **Today's beat is not too fast for a school, as said above; the school is too fast.** Baitfish cruise at 7.5 of their
  drawn lengths a second. Even the fitted tail, at its 25 rad/s limit, slides there.
- **The shark is the other way:** today it beats three times too often for its speed, and the flag bends it less than
  half as much as its own turn. It is the fish most helped by the fitted numbers.
- **The bend needs the length and the speed.** One number for every kind overbends a baitfish and underbends a shark.
- **A thing seen on the way:** at the far end of a strike the shark stops and turns on the spot (0.16 m/s, 14 rad/s).
  No tail hides that; its path wants a turning circle.

Pictures, rows today, flag, fitted: `outside-shark.jpg` (3 s before a strike, 3 and 4 s in, and its tightest turn at
speed, from 7 m), `outside-baitfish.jpg` (from 3 m, the swimmer coming in from the second picture on), and the films
`outside-shark.mp4` and `outside-baitfish.mp4` (8 s, columns today, flag, fitted). They are plain shaded faces, not the
game's light. In stills the three can't be told apart but for the beat's moment, as in the build. All the numbers are in
`outside-numbers.txt`. No clip of a real school was to hand to set beside them.

**The cost:** small, as before: two smoothed numbers a fish and one division. No drawing cost.

**What a builder with Unity must still do:** put the fitted rate and bend into `FishFlick` (it needs the fish's drawn
length), film the shark and jacks close, and the baitfish after #1157 is in, and show the user those films beside a
real school's. Whether it reads as alive is still theirs to say.
