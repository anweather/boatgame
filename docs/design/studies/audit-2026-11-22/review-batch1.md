# Review of the PC's batch: T52, T55, T56, F03, T53, F01, T54

Commits 533f8dda..aad9f019 on u1-sailing-test. Read only: committed content by `git show aad9f019:<path>`, and the
builder's own kept take `unity/Builds/horizon/takeC1` (read, not changed). The picture sums and three tool libraries
were copied to `C:\Users\Andrew\Audit\2026-11-22\work\review1\` and run there on tampered copies
(`holes.py`, `t.mjs`; the tampered pictures `A.png` .. `S1.png` are beside them). No Unity, no build, no guard run.

CONFIRMED = traced in the code and, where said, run on a copy. PLAUSIBLE = read, not run.

## Summary

The pictures do come from the built game's own final frame, and the horizon row beside each is right. The weak part
is the four horizon rules: as written they pass a black sea, a sea with no texture, a pale gap under the line, every
fault at sunrise and sunset, and a real fault that is in the tip's own pictures today. Several checks also still pass
when the thing under them crashed or took fewer pictures than asked.

## Findings, ranked by harm

### 1. A black sea by day passes all four horizon rules. CONFIRMED (run)
- `tools/guards/horizon_rules.py:55` (never black): the dark limit is `min(haze / 3, the sea band's median / 2)`.
  When the black covers more than half of the band 0.5 to 3 degrees under the line, the median is itself black, the
  limit falls under it, and nothing counts.
- `horizon_rules.py:71` (never flat): a pixel darker than `FLAT_DARK` 24 is never flat, so a black block is exempt.
- `horizon_rules.py:114` (meets the haze): the gap is `(total - step) / total`; a band darker than the far sea makes
  it negative, which passes. The rule has no upper bound on the step and ignores its sign by day.
- Run on the take's own `hz-1200-fair`: a black band from the line to 3.2 degrees under it, full width: black 0.0000,
  flat 0.0000, gap -0.70, all pass. The same to 6 degrees, and the whole sea black: all pass.
- The builder's second condition (half the sea's own middle) is what opens this. The spec's sum alone (a third of the
  haze) would catch it. The builder's reason (a dark sea under a low sun read 0.31) is real, but the cure removed the
  rule's worst case. A black wave-shaped patch does fail only while it stays under half the band.

### 2. At sunrise, sunset and night nothing can fail but "sea 40 brighter than sky". CONFIRMED (run)
- `tools/guards/horizon-rules.mjs:22` day is `sun > 0.05`. In the take, 17.9 h has sun 0.025 and 5.5 h is below zero,
  so 20 of the 40 hour-by-weather views, the four sunset near-thing views and two detail-0 views are "night".
- Night has no never-black (`horizon-rules.mjs:28`), and never-flat skips pixels under 24, which is most of a night
  picture. The night haze rule is one-sided: `brighter <= 40`.
- Run: the task's own black-wave tamper painted on `hz-1754-fair` (sunset): flat 0.0000, night -97.9: passes.
  A black void from 3 degrees over the line to 10 under it on `hz-0000-fair`: passes.
- The limit 40: the tip already reads 26 to 31 at midnight in fair, storm and wind (the sea plainly brighter than the
  sky in `hz-0000-fair.png`). The spec's rule is "the sea not brighter than the sky at night". The limit was set
  1.3 times above the worst existing picture, so the rule as built approves what the spec's rule forbids. The builder
  asked the user about this in the log; until answered the rule guards nothing at night (a night sea of flat grey 46
  against a sky of 7 reads 38.6 and passes the haze rule).

### 3. A real fault in the tip's own pictures passes three rules; the near rule's one failure may be the rig. CONFIRMED (picture) / PLAUSIBLE (cause)
- `takeC1/near-figure-noon-3.png` and its `-without.png` both show pale sky-coloured rectangular blocks standing on
  the horizon (crops: `work/review1/crop-near-figure-noon-3*.jpg`). They are there without the figure too.
- The main picture reads flat 0.0021 and gap 0.128: pass. The `-without` picture judged as a plain view: black 0.0000,
  flat 0.0031, gap 0.133: pass. Never black is not judged at all when a near thing is in the view.
- Only the near rule fails it (33.9), and only in moment 3 of 3 (moments 1 and 2 read 1.1 and 1.9). Moment 3 is the
  one where the synthetic rocking puts the camera at 1.27 m (`ViewTaker.cs:396-398`) and the figure's eyes 0.1 m under
  that (`ViewTaker.cs:475`), so the figure stands waist-deep in a wave. The log calls this "B239 found". What the
  pictures show is a blank block at the horizon from a low, rolled eye, with or without a figure, which the figure
  happens to cut a hole in. The later horizon work would be chasing the wrong thing if it reads this as a fault
  "round a near thing".

### 4. Never flat passes a sea with no texture, a thin band, and a late-starting sea. CONFIRMED (run)
- `horizon_rules.py:71`: flat means no change from one row to the next (under 0.5 of 255 at 640x360). Any smooth
  vertical gradient is "not flat". Run: the whole sea replaced by a smooth untextured gradient: flat 0.0000, passes
  (gap 0.34, passes). "Never untextured" is not measured.
- The limit is a share of the whole picture (0.018 = 4,147 small pixels), so a uniform band right across the line
  passes up to about 8 rows of 360. Run: a flat grey band 1.2 degrees thick: 0.0167, passes; gap 0.32, passes.
- Meets the haze passes a sky-coloured gap up to about 1 degree (run: sky repeated 0.9 degrees under the line: gap
  0.44, limit 0.55), and averages across the width (`horizon_rules.py:99-106`), so a block of sky 3 degrees tall over a
  quarter of the width reads 0.37 and passes. This is the fault of finding 3.
- A clean picture that fails: any honestly smooth water. `under-3m` and `under-10m` fail for being one colour; a glass
  calm or thick fog view would too (none is in the set). A view with land or a boat on the line cannot use never
  black: the clean `near-palm-noon` reads 0.14, 35 times the limit, and is spared only by its `with` column.

### 5. The near-thing rule cannot see a halo at the outline, or a change everywhere. CONFIRMED (run)
- `horizon_rules.py:150`: the ring starts 2 small pixels out, 4 pixels at full size. Run: a 3 pixel halo 90 brighter
  all round the figure (2,076 pixels): value 1.1, unchanged, passes.
- `horizon_rules.py:160`: the value is the ring's 99th percentile less the same far from the thing. The spec said the
  worst. Run: the whole picture 40 darker with the figure than without: value 0.1, passes.
- The task's own tamper smear is placed 6 pixels from the outline (`horizon_rules.py:207`), inside the ring.
- Limit 8 has no clean set behind it. `near-sail-sunset-2` reads 6.29 on a clean picture, and the rocking raft is not
  the same from take to take (the log: its sea moves up to a 95th percentile of 37 between takes), so this view can
  fail by chance.
- `horizon_rules.py:154`: with no ring (an outline picture all magenta or all not), the result is `None` and the view
  is not judged at all.

### 6. A crashed or short take passes the horizon guards, the golden views and the frame rate. CONFIRMED (read; bench and nightly run)
- `horizon-rules.mjs:86-87`: the guard takes `seconds` from `takeViews` and ignores `asked`, the exit code and
  `views.txt`. It judges whatever is in `pictures.json`. A view that cannot be placed (`ViewTaker.cs:138-142`, no
  picture, no error), an exception in `Take` (the coroutine dies, the game is killed after 40 minutes), or a crash
  after three views gives "3 views judged, 0 over the limit": pass. There is no least count (`horizon-rules.mjs:67`).
- `ViewTaker.cs:151-155, 188`: when the far shapes or islands are not made after 60 s the picture is taken anyway and
  "NOT all made" is written in `views.txt`. No tool reads it.
- `tools/golden.mjs:77, 88`: `take` ignores missing views; `compare` drops any view with no picture (this line was
  there before the batch, and still is). Ten of 24 taken reads "10 of 10".
- `tools/bench.mjs:36, 47` and `lib/benchlines.mjs:24`: the game's exit code is not read and only views present in
  the table are judged. The table is written after each view (`FrameMeter.cs:309`), so a crash after one view passes
  (run: one view of two measured, 1 row judged, none failed).
- `tools/lib/nightly.mjs:74` (new in T55): when lines are kept, a `bench` step that ended 1 is no longer a failure.
  Run: bench crashed with no table gives no failures and the headline "all passed ... frame rate held to its lines".
  Before T55 this night read "step bench ended 1".
- `tools/views.mjs:122`: a view counts as taken if any picture starts with its name and a hyphen, so one of three
  rocking pictures, or `--keep` leftovers, is enough.

### 7. Two players: copies that share nothing still "agree"; a walker 5 m behind passes. CONFIRMED (run)
- `tools/lib/reports.mjs:149, 158, 168`: a boat or player not named by both copies is skipped, and `ok` needs only one
  moment in both, not one comparison. Run: each copy seeing only its own player: "agree". The joiner holding the raft
  under another name 300 m away: "agree". "host sees 2 players, client sees 1" is printed and not judged.
- `reports.mjs:160` (from e5bd97ff): a player is set against the line between the host's two reports, about 1 s
  apart, not the point at the same clock. Run: a player walking 6 m/s whose copy trails 5 m behind: 0.00 m, "agree".
  Across the way the 2 m limit still holds, and the kept netwarp run still fails. The boat is still compared at the
  same clock, so a player can be metres off its raft along the track and pass.
- The hour (`reports.mjs:162`) passes anywhere inside the host's span for that one interval only; sound.
- ad5de4b0 (`reports.mjs:141, 158`) leaves out only the first interval after a player first appears; sound.
- The spec's "the sail" is not compared. The pennant verdict is still printed and thrown away (the builder says so).

### 8. The four under-sea views are not a swimmer's, and only two show water. CONFIRMED (code and pictures)
- `tools/horizon-views.txt` `under-*` are camera views, not `as=flown`. `Underwater.cs:166-172`: a camera more than
  2.5 m from the player takes the sea's height over the camera; a diving player takes `sailor.Under`. The set tests
  the first path. The builder says a flown player under the sea sees no water, so the swimmer's path has no view.
- `under-0.5m.png` is an ordinary picture of sky and sea from above. `under-30m.png` is near black, under every
  rule's floor. `under-3m` and `-10m` fail never flat for being one colour. All four are judged for never black and
  the haze at a horizon row worked out for an eye 0.5 m above the sea (`ViewTaker.cs:198-199`), which means nothing
  there.

### 9. Three guards are red at the tip, so a new failing view changes nothing. CONFIRMED (read)
- `horizon-flat` (10 views), `horizon-haze` (3) and `horizon-near` (3) fail by design until F02 to F06. A guard's
  value is a count against 0 (`horizon-rules.mjs:67`): an eleventh view failing leaves it FAIL, and the nightly's
  "broken since last night" does not fire. There is no kept list of the views expected to fail.

### 10. The picture sums have no automatic test. CONFIRMED (read)
- `tools/guards/horizon-rules.test.mjs` tests `judge` on made-up numbers. Nothing runs `horizon_rules.py`. The tamper
  proof (`horizon-rules.mjs:130-156`) does go through the same `measure` and `judge`, but only by hand with
  `--tamper` on a take from a build. A change that makes a sum return 0 passes the tools' tests and turns the guards
  green.

### 11. Layers: whole-picture changes ask for no horizon check. CONFIRMED (read)
- `tools/lib/layers.mjs:29`: anything outside `unity/Assets/Boat/` is "outside the drawing" with no checks. That
  includes `unity/Assets/Settings/` (the render pipeline asset, the renderer, the post-processing profile) and
  `unity/ProjectSettings/`.
- `tools/layers.txt`: `Scripts/Play/` is all near, so `ViewTaker.cs` (how every picture is taken), `Settings.cs` (the
  picture's scale and the clouds' detail) and `FrameMeter.cs` ask only for the body and hands guards.
- `layers.mjs:11`: shared asks for the quick scripted run and the golden views. `SeaWaves.hlsl`, `Storms.cs`,
  `WeatherCells.cs`, `Scenes/` and `Materials/` are shared: a change to the sea's waves never asks for the horizon
  set, and the golden views compare nothing while none is approved.
- near's checks (body and hands) do not look at `SmallWaves`, `SeaFoam`, `Wake`, `Spray` or `Underwater`.
- A new file in `Scripts/Sea/` or `Shaders/` does fail (`layers.test.mjs`); elsewhere it takes its folder's layer
  silently. `layers.mjs` is run by hand; lint and the commit hook do not call it.

### 12. The shader-global lint misses five writes. CONFIRMED (grep)
- `tools/lib/globals.mjs:17` does not match `builder.SetGlobalTextureAfterPass(next, CloudsId)` and
  `(raysNext, RaysId)` (`CloudFeature.cs:221-222`), and drops a name it cannot resolve without a word:
  `Shader.SetGlobalVector(i == 0 ? StreakAId : StreakBId, ...)` (`Sea.cs:457`) and
  `Shader.SetGlobalTexture(SquareIds[i], ...)` (`SmallWaves.cs:145`). A second writer of those globals is not found.
  An id held in another class, or a name in a string constant, would be dropped the same way (none today).

### 13. A take uses the machine's saved settings. CONFIRMED (read)
- `tools/views.mjs:53` passes no `-detail` and does not set the saved settings aside. `Settings.cs:55-57` reads
  detail and third person from the registry; `ViewTaker.cs:64, 124` uses that detail for every view without
  `detail=`. `Pace.cs:86` reads a kept `pace.json` for every run but `-tour`. After the user changes detail in the
  menu of a build on this PC, the 76 views with no `detail=` are taken at it, and `pictures.json` does not say which.
  There is no `pace.json` on this PC today.

### 14. Smaller
- F03, `FarIsland.shader:23`: the eye's floor went from 0.05 m to 0.5 m, so a swimmer's far islands are cut by the
  sea as from 0.5 m. Said in the log, not pictured. The other two callers had 0.5 already; `Earth` is `WorldShell()`
  (`SkyCommon.hlsl:58`), so the rain's reach is unchanged.
- F03, `core/Tests.Far/HorizonDipTests.cs`: a real test of the C# dip against the shape's own `Horizon` and `Drop`, but
  the only game caller of the C# dip is the view taker. The three callers are HLSL, held only by two regexes.
  `lib/dips.mjs` misses a copy written `sqrt(h * 2.0 * ...)`.
- F01: a kept `pace.json` holds every setting (`Pace.cs:55`), so a machine with one keeps 600 km for new games. The
  save test goes through the core's writer only. The frame rate's lines were measured at 600 km.
- F01, PLAUSIBLE: at 2,000 km the horizon passes the sea's hazed edge (`Sea.shader:121`, 4,000 m) from an eye of 4 m
  (13 m at 600 km). The set has 2 m and 15 m and nothing between (a hut floor, a low hill).
- T52: "far only" keeps the raft's foam on the sea (`pictures/T52/deck-noon-far.jpg`) and drops the fog wall and far
  islands; "near only" draws the sail solid where the whole picture has it see-through. Not the whole picture's
  layers exactly.
- T52: rocking deck views are not repeatable (the raft floats on physics the held clock does not hold), hence
  `loose=3`.
- T55: with nothing approved `golden.mjs compare` still exits 0 and the nightly line still begins "all passed", then
  "golden views 0 of 24 as approved, 24 NOT APPROVED". Visible, as the spec asked.

## What is sound

- The picture is the game's own final frame: `ScreenCapture.CaptureScreenshotIntoRenderTexture` at end of frame
  (`ViewTaker.cs:539-554`), after post-processing, in a 1280x720 window, not the screen and not the Editor; the same
  code in the Editor. The clock is held (`GameClock.Source`), the hour and weather set, and no `Time.*` in new code.
- The horizon row is from the game's camera and the one dip, read at the end of the same frame, and is right for a
  rolled or pitched camera (three points; the error from roll is a few pixels at most).
- `-views` changes nothing in normal play (`FrameMeter.cs:36-37`). No chance, no new comments below a file's top.
- Never black does fail a black wave of 51 by 12 pixels at noon; a white band and a smeared line 1.4 degrees deep
  fail flat and haze. The 250 m and 500 m views fail as the spec required.
- The frame rate's lines fail a view 7% under (when the view is measured); the two-player limits fail the moved
  boat, rudder, player, hour and clock of the tests, and the kept netwarp run.
- F03 is one sum in C# and one in HLSL, with one floor. F01's two numbers and the 600 km save test hold.
- T53 has the 86 views the spec lists, but for the swimmer (finding 8).
