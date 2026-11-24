# Audit of the boat game, 2026-11-22

Audited at `f7c12f92` on `u1-sailing-test` (the tip's two later commits are docs only). Nothing in the repo was
changed. Six helpers read the history and the code; I built the tip, ran the frame-rate bench on the build, ran the
horizon and "how far you see" guards, and took 137 pictures in the Editor's Play mode (the horizon at 14 hours in 5
weathers, flying from 1.7 m to 8 km up, and below the surface).

Where the detail is:

| File | Holds |
|---|---|
| `notes\releases.md` | every release's size, kind, churn; the regressions table |
| `notes\horizon-history.md` | the 46 horizon tasks in order, the chains, the guard |
| `notes\horizon-pipeline.md` | how a horizon pixel is made today, file and line |
| `notes\distance-lod.md` | every system that changes with distance, flat or 3D |
| `notes\code-health.md` | the grades and their evidence |
| `notes\process.md` | the process numbers and twelve proposed changes |
| `pictures\` | the contact sheets and the pictures named below |
| `work\` | scripts, raw numbers, every picture taken |

A word on evidence: "shown" means a commit, a file and line, a number or a picture is given. "Guess" means it is
not shown.

---

## 1. Summary

**Is it healthy?** The code is, for nine days' work: grade B-. The way it is checked is not. The game is 84,000
lines, almost none of it rewritten, with no dice, little copy-paste and a sound two-player design. But nothing in
the process ever looks at the picture the built game draws, and the picture is the game. So the sea and sky are
judged only when you play, and each fix is closed without anyone having seen the fault go.

The horizon itself has one structural fault under all three of your complaints, and it has been patched seven times
without being removed.

### The five biggest problems

1. **The far sea has no colour of its own; it copies one off the screen.** The sea is a flat square 12 km across.
   The sky and the far islands are drawn for a round world. Where the flat sea stands above the round horizon, the
   sea shader throws its own colour away and copies a pixel from a thin strip the sky paints just under the horizon
   (`Sea.shader:408-437`, `Sky.shader:142-170`). Under that strip the sky paints a dark fill, trusting the sea to
   cover it. Black wave shapes, the grey band and the mud behind a near thing are all failures of this one pairing.
   Seven tasks patched it; sixteen special cases on the seam are alive today. (Shown: `notes\horizon-pipeline.md`
   sections 1 and 2, `notes\horizon-history.md` part 2.)
2. **No check looks at the built game's picture.** Of 271 finished tasks, 116 closed on pictures or films, none from
   a build. The golden views are taken in the Editor, and `docs/golden/` has never existed, so all 24 "wait" and
   count as passed. The nightly's "golden views as approved" and "two players agree" cannot fail. (Shown:
   `tools/golden.mjs:38`, `tools/lib/reports.mjs:105-128`.)
3. **Tasks are closed without the fault having been seen.** The black gaps in the waves (B192), the muddy horizon
   (B239) and the flickering rafts (B246) were never reproduced. Two are marked done. B192's own log says its proof
   "proves nothing". No task has ever been reopened; a fault that returns gets a new number.
4. **Detail at a distance has no owner, and everything assumes an eye at deck height.** 36 files read the camera for
   themselves. Fly above about 250 m and the picture breaks: smeared streaks under the horizon, then white and blue
   blocks (pictures below). Flying is in the game now.
5. **Frame rate has halved in a week with no alarm.** Aboard in fair weather went from 443 to 236 frames a second,
   the island view from 333 to 158, each step "within 7%" of the one before. Still far above the 60 target on this
   PC, but nothing would say when it is not. (Shown: `notes\code-health.md` section 6.)

### The five changes I'd make first

1. **Give the far field one owner and take the screen copy out** (section 3). One function answers "what colour is
   the haze in this direction" for the sky, the sea and every far thing. The sea ends at the round horizon, so the
   copy and its fall-backs go.
2. **Take the look checks from the built game.** A fixed set of horizon views at many hours, weathers, heights and
   detail levels, written to disk by the build itself, compared every batch. You approve the first set once.
3. **Make four horizon rules into tests** that fail on a picture: never black, never flat, never brighter or darker
   than the haze by more than a set step, the same with and without a near thing.
4. **One table of distance bands** (near, middle, far, sky), measured from the eye in 3D, that every system reads,
   with a budget per band (section 5).
5. **Three process rules:** a fault must be seen wrong before its fix is done, or the task is blocked; a look
   measure must fail on the old code first; frame rate is held against a fixed line, not against yesterday.

---

## 2. The releases

Full tables: `notes\releases.md`.

| Release | Commits | Kind of change | Fixes and rework, share of code commits | What the next playtest found |
|---|---|---|---|---|
| 0.0.1 to 0.0.4 (11-15) | 83 | nearly all new | 0 to 20% | nobody played; an autopilot run measured boat speeds |
| 0.0.5, 0.0.6 (11-17) | 225 | new things, the tools rebuilt in Node | 17%, 25% | you, in the Editor: "worked pretty well", 6 problems |
| 0.0.7 (11-18) | 138 | new, with fixes rising | 38% | no playtest; you saw black shapes on the horizon on 11-20 |
| 0.0.8 (11-21) | 313 | the largest: +23,000 lines | 42% | 12 problems, 5 at the horizon or far sea and sky |
| 0.0.9 (11-21) | 156 | mostly fixes | 43% | no playtest on file |
| 0.0.10 (11-21) | 55 | tooling and land | 12% | "We have a LOT of problems": 6 problems, 4 new asks |
| since | 84 | tooling (guards, golden views, nightly), the ship | 20% | nobody yet |

- **Size:** 1,054 commits; code from 12,400 lines at 0.0.1 to 84,350. 55% of commits change only the backlog and log.
- **Churn is low.** 96% of the lines standing at each release still stand. Only 12% of code ever added was later
  removed. The code is piled up, not rewritten.
- **But fixing is a large share of the work.** From 0.0.7 to 0.0.9 about four in ten code commits were fixes,
  carrying a fifth to a third of new lines (judged from task names, so within about ten points).
- **Put together:** a fix here does not replace what was wrong. It adds a rule beside it. The six horizon fixes of
  11-20 and 11-21 added 1, 2, 3, 11, 2 and 29 lines.
- Between your first and second playtests there were 451 commits and 39,763 new lines of code.

### The ten most-churned places

| # | Place | Commits, tasks | Why it keeps moving |
|---|---|---|---|
| 1 | The function that colours every sea pixel (`Sea.shader` `Frag`) | 38, 17 | every look of the water is a branch in one function |
| 2 | `Sky.cs` | 70, 36 | where weather, clock, light, fog and rain all hand numbers to the shaders |
| 3 | The sky's drawing (`Sky.shader`, `SkyCommon.hlsl`) | 21, 15 | the horizon is drawn here; 4.4 times its size written and removed |
| 4 | The scene builder's one function | 56, 24 | every new thing is registered in it; both builders meet here |
| 5 | The player (`Sailor.cs`) | 53, 20 | moving, jumping, diving, carrying, hands and the view in two functions |
| 6 | The boat (`Boat.cs`) | 58, 29 | each boat feature adds to the same step; five lines added per one removed |
| 7 | The two-player test switches (`NetSession.cs`) | 32, 21 | each task adds its own switch and test class; none is removed |
| 8 | The islands (`Islands.cs`) | 31, 29 | each land feature adds a step to raising an island |
| 9 | The debug panel (`HelmHud.cs`) | 37, 11 | each skip point and dial added by hand |
| 10 | The start and the skip points (`Castaway.cs`) | 39, 23 | test skip points live in the file the real start runs in |

Also: the scripted run's expected answers were re-recorded in 176 commits. A check whose answer is rewritten every
task cannot show slow drift.

### The regressions

29 problems from your playtests:

| Class | Count | Which |
|---|---|---|
| Had been right, broken by a later task (diff shown) | 4 | black shapes on the horizon, the grey band, streaked far clouds, the body in the mast |
| Probably broken, never reproduced (guess) | 3 | black gaps in the waves, muddy horizon, flickering rafts |
| Never right; the first time a person looked | 10 | among them far foam and too much fog |
| Built as specified, disliked on play | 4 | |
| Not built yet | 8 | |

- Three of the four shown breaks were committed on one day, 11-19, by tasks that were themselves fixing the
  horizon's look, in the same three shader files.
- **No check that existed at the time could have caught any of them.** The first picture comparison and the first
  guards were committed about two hours after the 0.0.10 playtest was written up.
- So "regressing" is partly the wrong word. Ten of 29 were never right, and nobody had looked. The true regressions
  are few and are concentrated at the horizon.

---

## 3. The horizon

### How it is made today

In the order things are drawn (shown in `notes\horizon-pipeline.md` section 1):

1. **Solid things** (islands, boats, players, palms) draw first and write depth. Grass, the reef, birds and fish do
   not appear in the depth picture.
2. **The sky** draws the dome, the clouds and a thin haze strip just under the round horizon. Below that strip it
   paints a flat dark fill, because the sea is expected to cover it. That skip was a speed-up on 11-16 with no task
   (`176dbb5a`).
3. **Far islands, far rain, fog walls** draw at a fixed 7,000 m, each with its own haze sum.
4. **The sea** draws last among these: one flat square following the eye, fading at 4 to 5.8 km. Any sea pixel that
   stands above the round horizon line drops its own colour and copies the picture drawn so far, from a spot just
   under the horizon on its bearing. If a near thing covers that spot, it falls back to one mean fog colour
   (`Sea.shader:427`).
5. **Foam, spray, wake**, then tone mapping.

What each reads: the sea reads the screen, the depth picture, the weather at the camera and the round world's dip.
The sky reads the weather and a number saying where the sea will hide it. There are seven different sources for
"the far colour" and three fog laws; boats, players, palms and sails use Unity's own, which agrees with ours only at
1.5 km.

Who owns it: nobody. `Sky.cs` sets most of the numbers; `Air` owns how much haze but not which colour or where the
horizon is. The horizon's dip is worked out in three places with different floors.

### Why it keeps breaking

- **Two shapes of world.** A flat sea and a round sky do not meet. From the raft the round horizon is about 1.5 km
  off and the flat sea stands a few pixels above it. Everything else is filling that gap.
- **The sea and the sky depend on each other's output.** The sky skips what the sea will cover. The sea copies what
  the sky drew. Change either and the other shows a hole.
- **A copy off the screen copies whatever is there.** A player, a palm, a sail, a dark fill. Each of your three
  complaints is this:
  - **Black wave shapes:** a near crest rising over the horizon line is replaced wholly by the copy; where the copy
    lands in the sky's dark fill, the crest is black. B192 recoloured the fill from black to dim grey-blue.
  - **Grey band:** five separate makers. B127, B185 and B199 each fixed one.
  - **Mud behind a near thing:** the fall-back to one grey for all bearings, with a hard depth test and a smoothed
    colour, which gives the fringe.
- **Each fix set up the next.** `176dbb5a` → no bright band (B127) made the grey band → no false reflection (B139)
  moved the copy spot into the black → B178 added an exception → B192 repainted the black → B185 and B199 put clouds
  back into the strip B139 had cleaned → B239.
- **Far foam** is whitened past 350 m by a wind formula with no wave under it, on purpose (`Sea.shader:862-863`).

### What I reproduced

All in the Editor's Play mode. The build's own pictures were spoilt (see "not reached").

- **At deck height the horizon held.** 74 pictures: 14 hours by fair, grey, fog, a storm's edge and a fresh wind.
  No black, no flat patch, no band (`pictures\horizon-sheet.jpg`, numbers in `work\me\horizon.csv`). So today's
  faults need a moving camera, a near thing or a wave over the line, as the history says.
- **Two things the numbers show at deck height:**
  - By day the sea just under the line is far darker than the haze just above it: 134 against 231 of 255 at noon, a
    hard edge with no fading into the air (`pictures\hz-noon-crop.jpg`). This follows the fog fix, which doubled how
    far you see.
  - At night the sea under the line is brighter than the sky above it by 14 to 29 of 255, in 20 of the night and
    dusk pictures.
- **The horizon guard passes at 0.12 against a limit of 1.** It is sound for what it does. But it is a still, level
  camera on a fair day in the Editor, and it averages, so a thin line cannot fail it. It passes while the muddy
  horizon is still not reproduced.
- **The "how far you see" guard passes at 2.0 times.** It reads the code's own setting, not a picture.
- **Flying breaks the horizon badly** (`pictures\altitude-sheet.jpg`):
  - at 60 m: fine;
  - at 250 m: a band of vertical smears under the horizon, and faint upright sheets across the sea
    (`pictures\altitude-sea-250m-in-small.jpg`);
  - at 1,000 m: the smears are a wall a fifth of the picture high;
  - at 3,000 m: the lower half of a level view is blank white, with orange or cyan blocks
    (`pictures\altitude-sea-3000m-level-small.jpg`);
  - at 8,000 m: a level view is half pure blue (`pictures\altitude-sea-8000m-level-small.jpg`); looking down over
    the village at 4 km the picture is white and one's own body is drawn in negative.
  This is the same screen copy, stretched: the higher the eye, the more of the sea is "above the round horizon".
- **Below the surface while flying** the underwater look is not switched on, and from 3 m down every picture is
  smears, flat pale blue, flat orange at sunset or black at night (`pictures\under-sheet.jpg`). This is not what a
  swimmer sees; it shows what any eye under the sea plane gets when the underwater state is not set.

### The structure I propose

**One owner of the far field.** Call it the far field: everything beyond the middle band, in every direction.

- **One function, `FarHaze(direction)`**, gives the haze colour for a view direction, from a small ring of colours
  by bearing that the sky's own sums fill once a frame. The sky's under-horizon fill, the sea's far edge, far
  islands, far rain, fog walls and storms all call it. No shader works out a far colour for itself.
- **One `HorizonDip()`** for eye height, in place of three.
- **The sea ends where the world does.** Bend the sea mesh down with the round world, or cut it at the round
  horizon. Then no sea pixel stands above the line, and the "copy the screen" rule, its fall-back grey and the
  sky's dark fill all go.
- **One fog law.** Boats, players, palms and sails use the same air as the land and sea.
- **No far shader reads the screen or the depth of near things.** Lint can hold this: a far-field shader that
  samples the opaque or depth picture fails the commit.
- `Air`, `AirInPlay` and `Air.hlsl` are the nearest thing to this owner today and are where it should grow.

**Invariants as tests**, on pictures the build writes:

| Rule | How measured |
|---|---|
| Never black | no pixel within 3 degrees of the line darker than a share of the haze there, by day |
| Never untextured | no patch of sea over a set size with no variation |
| The sea meets the haze | the step across the line is under a limit, by day and by night |
| The same with a near thing | the horizon round a player, a palm, a sail and a mast, with the camera rocking |
| The same from any height | the rules above at 2 m, 15 m, 60 m, 500 m and 3 km |

**A fixed set of horizon views**, compared each batch: 8 hours by 5 weathers by 3 heights by 2 detail levels, with a
moving camera for a few. About 60 pictures; my sweep of 137 took under 20 minutes in the Editor.

**A build-only check.** The build needs one switch that goes to each view and writes a picture, as the bench
already goes to each view. The spec for the golden views (T43) asked for this and the tool was built for the Editor.

### What each would have caught

| Break | One owner | Never black | Meets the haze | Same with a near thing | Views by hour and weather | From the build |
|---|---|---|---|---|---|---|
| Black shapes on the horizon (B178) | prevents | catches, with a moving camera | | | | |
| Black gaps in the waves (B192) | prevents | catches, in a swell | | | | |
| Grey band by day (B185) | | | catches | | catches (it was fine at sunrise) | |
| Thin grey strip (B199) | prevents | | catches | | | |
| Mud behind a player or tree (B239) | prevents | | | catches | | |
| Streaked far clouds (B194) | | | | | catches, once approved | |
| Too much fog (B242) | | | | | catches, once approved | |
| Far foam with no wave (B193) | | | | | only by your eye, once | |
| Smears and blocks when flying (found today) | prevents | catches | catches | | catches, with heights | |

"Once approved" matters: the views catch nothing until you have approved a first set.

---

## 4. Code health

Evidence for each: `notes\code-health.md`.

| Area | Grade | Why |
|---|---|---|
| Size and shape | B- | Only 32% of game code is on the tested plain side. Net 0%, Play 8%, Land 17%. `LooseThings.cs`, `Boat.cs`, `Sailor.cs` and `NetSession.cs` hold rules no test reaches, and three of them are among the most-changed files |
| Duplication and dead code | B | 1.7% copy-paste, no unused shader or class. But the wave sums exist four times with nothing holding the drawn sea equal to the one boats float on; 62 of 90 tools are run by nothing |
| Tests | C+ | The core's tests are real: 505 passed, 1 failed (a stopwatch test). The guards and golden views alone are C-: three nightly headlines cannot fail, two guards fail by chance, two read the code's own setting |
| Determinism | B- | No dice; one seeded random. But the scripted run repeats only on one build, and the PC and Mac agree on 3 of 19 scene lines |
| Two players | C+ | Sound design: the host owns boats and things, the sea comes from seed and clock. But players far apart ride one machine's sea, there is no version check on joining, and no test touches the net code |
| Performance | C+ | Fast today. Measured on a build, with costs by system. But held only against yesterday, so it has halved unnoticed |

**Healthy for nine days at this speed?** The code, yes. The untested Unity-side files are the weak part.

**What hurts first if nothing changes:**

1. A real two-player or looks break goes through a green nightly.
2. A guard list that is always partly red stops being read.
3. The next hard bug lands in `Boat.cs`, `Sailor.cs` or `LooseThings.cs`, where no test reaches.
4. Frame rate reaches the target from above with no warning.

---

## 5. Distance and detail

Full table of every system: `notes\distance-lod.md`.

### What changes with distance today

- **There is no shared plan.** 36 files read the camera themselves, 62 times. `Reach.cs` is the only shared table
  and holds only the islands' and the sea's numbers.
- **Shaders measure in 3D. The scripts that decide what exists mostly measure flat.** Flat today: the sea mesh,
  foam, wake, wet sand, the reef, fish shoals, crest spray, the grass patch, the island hand-over, island build and
  drop, weather, rain and sound.
- **No switch fades.** No level-of-detail group has a fade. The island hand-over to its far shape is hard, with no
  slack either way: 1.2 km for the forest island, 2 km for the others, flat to the island's centre.
- **Switch distances that disagree**, over the home island looking down: plants go at 220 m, palms at 280 m, thatch
  at 600 m, the ground at 1.6 km, palms are gone at 5 km leaving a bald island, and everything real is gone at 8 km,
  the camera's far limit.
- **The menu's graphics level changes no distance.** Unity's own detail bias silently doubles four of them on PC.
- **The fog fix uncovered a switch:** near a storm's edge about 30% of an island is now visible at the 1.2 km
  hand-over, where under 1% was before.

### Where flat should be 3D, and what breaks

| What | Breaks when | Seen today? |
|---|---|---|
| The sea is a 12 km square, fading at 4 to 5.8 km flat | flying: the horizon is 24 km off from 500 m and 49 km from 2 km | yes, pictures above |
| The world's curve bends far islands only, not the sea or near islands | from above, far islands sit under a flat sea | yes, an island floats with a cliff edge at 100 m up, 700 m off (`altitude-sheet.jpg`, row 1) |
| Clouds are a painting for an eye below 1.5 km | above that, nothing is drawn at or below level | yes at 3 km and 8 km |
| Rain, sea sound and storm light follow the flat place | 2 km up under a rain cloud you are still rained on | not tested |
| Grass keyed to eye height over the sea, not the ground | none on the forest island's peak above about 118 m | not tested |
| The reef fills only within 70 to 100 m flat of the eye | hovering over the reef | not tested |
| Underwater look is a state of the swimmer, not of the eye | an eye below the surface by any other route | yes, pictures above |
| Third person: plants are culled against the eyes' view | plants blink out at the screen's lower corners | not tested |

### One plan for detail at a distance

**One owner: a table of bands**, in the core so it is tested without Unity, read by every system.

- **Distance is one thing:** from the eye, in 3D. One function. A script that needs "where the player is" for the
  rules of play asks for that by name, so the two are never confused.
- **Four bands:**

| Band | Reach | Holds |
|---|---|---|
| Near | to about 30 m | hands, deck, one's own body, the raft |
| Middle | to about 2 km | islands, boats, other players, plants, huts, surf |
| Far | to the horizon | the far sea, far islands, storms, haze |
| Sky | every direction, above and below | clouds, stars, sun, rain seen from afar, and the sea seen from the air |

- **Each system declares what it draws in each band** and where it hands over, with a fade and slack on every
  hand-over.
- **A budget per band**, in triangles, draw calls and milliseconds, read by the bench. I have not set the numbers:
  they should come from a measured run on the target card, which the bench cannot yet give by band.
- **For what is coming:** a new island, ship or creature is added by filling in its row. Flying and diving are the
  same table read from a different eye. More players add to the middle band's count, which is where the budget bites.

**Move in first:** the sea's reach and far edge, the island hand-over, palms and plants, the far limit. These are
the ones seen wrong today. **Can stay:** sound, physics sleep, wet sand and footprints, until diving is built.

### The visuals' boundaries

Today there are 25 places where one layer reaches into another (`notes\horizon-pipeline.md` section 3). The worst:

- the sea (far) reads the picture and depth of near things;
- the sky (far) skips drawing by a number the sea sets;
- the fog colour is one global written by the weather at the camera and read by near, middle and far;
- ambient occlusion forces a depth pass that grass, reef, birds and fish are missing from.

Proposed boundaries:

- **Far and sky** read only the eye, the clock, the seed and the weather. Never the screen, never near depth.
- **Near and middle** take their air from the far field's one function and write nothing global.
- **One writer per global.** A lint rule names the owner of each.
- **Each testable alone:** the build's picture switch takes a flag per layer. Far only (no boats, players or
  islands): the horizon rules run on this. Near only (the raft and body on flat grey): the body and hands checks
  run on this. Each has its own approved pictures, so a far change that moves a near picture is a failure by
  definition.
- **How a task knows what it touches:** each folder and shader carries its layer in one small file. A tool lists
  the layers a branch's changed files belong to and the checks for those layers. A task whose spec says "far" and
  whose diff touches "near" stops.

### Performance by system

From today's build of the tip, 2560 by 1440, RTX 4080 Super, one round, with the Editor open beside it (which costs
about 8%). Table: `work\me\bench\bench-1.txt`; costs by system: `bench-1.costs.txt`.

- **Range:** 87 to 375 frames a second. Most sea views 190 to 225. Sunset 150. Arriving at each island at 60 m/s:
  269 to 287 at 1080p, worst frame 22 ms.
- **The island view was 87, with frames of 54, 82 and 95 ms.** This morning's batch had it at 158. One round, with a
  Windows Firewall prompt on screen, so treat it as a flag to measure again, not a finding.
- **On the main thread, of our own code:** boats floating (`Hull.FixedUpdate`, 0.5 to 1.9 ms) and birds (0.7 to
  1.3 ms) are half or more of it in every view. Then the sky (0.2 to 0.6), spray, wind lines.
- **On the graphics card:** 2.4 to 6.2 ms a frame; the sunset, fog over the island and the forest are the dearest.
- **Not measured by anything:** three players, flying fast, diving, the skip points, memory, a storm arriving.
- **No budget and will grow worst:** boats floating (each raft and the three-masted ship adds hull sums; three
  players have a raft each), birds, and the forest when more islands come. The network has no cost line at all.

---

## 6. Process

Numbers and all twelve proposals: `notes\process.md`.

| Change | Problem it fixes | Cost |
|---|---|---|
| Golden views and look guards taken from the built game | nothing looks at the build's picture | one medium task, then 3 to 5 minutes a batch |
| You approve a first set of golden views | the comparison has compared nothing since it was written | half an hour of your time |
| A playtest fault must be seen wrong before its fix is done; else blocked | B192, B239 and B246 closed or worked unseen | builder time on reproducing; some tasks will block |
| A look measure must fail on the old code first | B178 closed at 382 near-black pixels against 32 before the break | minutes a task |
| "Not proved" lines become tasks or are struck by you | 80% of tasks list something; at least eight later broke | a few minutes of the curator's a batch |
| Sea and sky specs carry a number with a limit again | 10 of 11 did up to 11-18; 4 of 34 since | curator time per spec |
| A release step that runs the nightly set on the release build | releases were tagged 0 to 70 minutes after the last code commit, with no check | about 50 minutes unattended |
| Frame rate held against a fixed line per view | halved in a week, each step within 7% | none |
| Fix or drop the two guards that fail by chance | a red list stops being read; the last batch ran the 22-minute set three times | already tasks (B258, T51) |
| The scripted run's answers are not re-recorded by the task that moved them | rewritten in 176 commits; cannot show drift | the curator approves a move |

Other measures:

- **Sizes mean nothing yet:** small and medium tasks both take a median of about 105 minutes from start to done.
- **Batches** (28, covering 103 tasks) caught no fault. Three bisects were run, all for moved numbers, all ending
  "understood". At least two regressions reached a release through a batch.
- **Two machines:** 11 conflicts and one real fault found by the Mac. Little breakage, steady friction over kept
  numbers.
- **191 questions "for the user"** are in the log with no record of an answer.

---

## 7. Never tested

What the game claims and nothing proves:

- That the built game looks as the Editor does. Not one comparison exists.
- That the horizon is right with a moving camera, in a swell, from a mast, a hill or the air, or at the lower
  detail level.
- That the sea drawn is the sea the boats float on. Four copies of the wave sums; no check between the shader and
  the physics.
- That two players far apart see the same sea (the decision that each player is master of their own sea is not
  built).
- That two machines on different versions refuse to join.
- That the PC and the Mac play the same game: 3 of 19 scripted lines agree.
- Three players, beyond the dock.
- Anything about flying or diving beyond one two-player fly test at 25 m.
- That a save from an older release loads in a build (the core tests cover the format, not the build).
- Frame rate on the target card, an RTX 4070. Every number is from a 4080 Super.
- Sound, by anything but levels.

---

## 8. Decisions for you

1. **Stop features until the far field has one owner?** I'd say yes for sea and sky work, and let land, boats and
   play go on. It is one large task and it removes the cause, where another patch adds a seventeenth special case.
2. **Bend the sea or cut it at the round horizon?** Bending keeps one mesh and works from the air. Cutting is
   smaller. I'd bend, because flying and height are things you want.
3. **How round is the world?** 600 km makes the horizon 1.5 km from the raft, which is why the gap is so visible.
   A larger world shrinks the problem but changes how islands rise over the horizon.
4. **Will you approve a first set of golden views**, knowing today's pictures have faults in them? Without it the
   comparison stays empty. An approved picture can carry a note of what is wrong in it.
5. **Is flying a player's mode or a debug tool?** If players fly, the far field must be right to several km up now.
   If debug only, 500 m is enough for the first pass.
6. **Reopen B192 and B239 as "not reproduced"** in place of done and blocked?
7. **The frame-rate line:** hold today's numbers, or name a floor per view on the 4070?

---

## Not reached

- **Pictures from the build.** My grabs of the build's window during the bench were covered by a Windows Firewall
  prompt for the new `Boat.exe` and by the Editor's window (`pictures\build-bench-sheet-spoilt.jpg`). I left the
  prompt for you. So every picture finding above is from the Editor's Play mode, and whether the build draws the
  horizon differently is still unknown.
- **Films.** I took stills only. The moving-camera faults (black shapes, mud) were not reproduced.
- **Flying and diving in a build**, and diving as a swimmer: the build has no way to be put at a place without new
  code. Flying below the surface does not turn on the underwater look.
- **The films you complained about** are not in the repo.
- **Detail levels and the Mac.** Everything was at the PC's default level.
- **Three players, a storm arriving, the skip point** under the bench.
- Four of the eight distance tests the helper listed (rain aloft, grass on the peak, the reef's disc, the hand-over
  circle).
- The frame rate was one round with the Editor open, not the median of three.
