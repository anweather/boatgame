# Craft: "Optimize high-end games for Apple GPUs" (Jonathan Metzgar and Dustin, Apple, WWDC 2021)

- **Link:** https://youtu.be/faiS6rFkQHY (read on Apple's own page, which prints every word with its time:
  https://developer.apple.com/videos/play/wwdc2021/10148/)
- **Channel:** Apple Developer (336k followers); the speakers help game studios with Apple's graphics cards and make
  the tools that time them. No note had read it
- **Numbers:** 4,229 views and 118 likes (2.8%) on YouTube, where Apple put it only in February 2025; its own page
  shows none; 32:27; given in June 2021
- **Why this one:** craft and sound had five notes each; craft comes first in the table, and next after the last run's
  world. The five read making a world as it runs, the frame rate, memory, shader stutter and automated tests. None
  asked why one shader is slow on one maker's card, and the game has that fault open: on the Mac the sky is far slower
  than its card should make it, and no new look goes on by default until that is mended (#1647). It was the second
  choice. YouTube refused the captions of the first (below) at the first ask, so this run took a talk whose words its
  maker prints. It is light on views, and here for who tells it: the card's makers, on three games they made fast on
  it. Searches: fast iteration and tools; made places that feel different; "Inventing on Principle"; small studios'
  prototypes; upscaling; a heavy frame on a weak card (nothing)
- **Read beside it, named where used:** "Learn performance best practices for Metal shaders" (Srividya Karumuri, of
  Apple's shader compiler, 26 min, https://developer.apple.com/videos/play/tech-talks/111373/)
- **New tag:** `slower-machines`, in the craft area: nothing named how the game runs on a modest card
- **Tags:** slower-machines, frame-bench

## What it teaches

Times are the first talk's unless another is named.

- **Find the dearest thing first (1:31 to 2:56, 5:36 to 6:13, 17:53).** Choose what to measure and where to get to,
  mend one or two things, measure again, and keep the trace from before beside the one from after. It starts the same
  way each time: capture one frame, list its shaders by the time each takes, begin at the top.
- **A shader pays for what it could draw, not only for what it draws (6:13 to 8:20).** Baldur's Gate 3 had one shader
  for every case: over 4,500 instructions ("quite a lot") and up to 120 textures, of which 6 to 12 were used nine
  times in ten. Such a shader "can reserve more registers than necessary". Registers are the few numbers a card keeps
  at hand for each pixel; the more a shader reserves, the fewer pixels are worked on at once. The mend is small
  shaders, the right one picked when the work is sent. Theirs, used nine times in ten, had 84% fewer instructions, 92%
  fewer texture reads and 25% fewer registers. It gave back 8 ms a frame.
- **Numbers half as wide where the eye can't tell (28:08 to 30:48).** In Divinity: Original Sin 2 a shade pass worked
  only in 32-bit numbers. With 16-bit ones wherever full precision isn't needed it went from 3.7 to 2.6 ms, and the
  card worked on almost twice as many pixels at once. Changing between the two widths is free (Karumuri, 13:16), but
  one number written at full width makes its whole sum wide (Karumuri, 14:05).
- **The sign to look for (27:01 to 27:43).** Many sums and few pixels at work together: the shader has run out of
  registers and is using slow memory.
- **Change, press, read the time (29:28 to 30:25).** Apple's tool shows what each line costs in a captured frame. He
  rewrites the shader there, presses reload, and the same frame is timed again. No game is built.
- **A setting nobody had looked at (18:28 to 20:38).** Metro Exodus's tools compiled every shader with the quick
  arithmetic switched off. One flag: 21% off the frame.
- **Smaller things.** A picture marked as writable by shaders loses the card's compression (8:39 to 10:33). The shadow
  maps drawn earlier, so that their corners are worked beside another pass's pixels: 1 ms (10:50 to 11:45). No copy
  between frames where card and processor share memory: 1 to 2 ms (12:11 to 16:09). The same pictures bound over and
  over: 15% (20:38 to 22:50).
- **What it came to (16:33).** Baldur's Gate 3's frame, a third shorter.

## Against ours

Read: #1647 and its comments, `docs/research/looks/look-clouds-light/`, the sky's and the sea's shaders,
`CloudFeature`, `SkyLooks`, the three benches, and the reports of the sky's branches up to this morning. What is
marked (counted) is instructions in the compiled shader, on `stack/1223-places-all` as it stood on 2026-12-23 at 13:51
UTC, by the compiler the benches use (Unity's copy, run by itself). It says how much is there, not how long it takes.

What a player on a Mac sees at sunset, at 1280x720 in the Editor: 36 frames a second with nothing new on, 12 with
every new look, 33 with every look and the light clouds.

- **Level: the sky's looks left out.** What mended Baldur's Gate 3 the Mac's builder found alone on 2026-12-22: with
  every new look off, the frame still paid 22 of its 54 ms at sunset for them. Now the compiler leaves a look out
  unless it is on. With the two steps after it, 54 ms became 28.
- **Ahead: proved without a card.** Each step's work is counted a ray and its ten pictures compared pixel by pixel, on
  a machine with no graphics card. Theirs is judged by the benchmark.
- **Behind: a time is slow to get.** In the talk a changed line is timed in seconds. Ours takes an Editor, about three
  minutes the first time a changed shader compiles, and ten for one look's table in one view, on the one Mac. The
  cloud builders can only count, and their reports say so ("These are reads, not time"). Experiment 1.
- **Behind: the sea still pays for its looks.** The four new ones (the blue, the torn foam, the glow, the moon's
  silver) are skipped by a number inside one shader, the very thing that cost the sky 22 ms. All switched off, they
  are 7,101 of the sea's 14,051 instructions, the torn foam alone 5,107 (counted). When the Mac was timed part by part
  the sea had 6,934. It has doubled since, and nobody has timed it by itself.
- **Behind: the sky is ready for everything at once.** With every look off, nearly half of the clouds' shader (7,309
  of 15,554 instructions, 150 of its 319 texture reads) is lightning and a low sun's rays (counted). The rays are
  drawn only while the sun stands between 6 degrees under the line and 20 over it. Low light is 9% of an evening, 28%
  with the slow sunset, by that branch's own count. The lightning is there only during a flash. And three quarters of
  the skybox's shader (9,049 of 12,180) is a second whole march through the clouds, which only the reflection's small
  camera uses. Experiment 2.
- **Behind: every number is 32 bits wide.** The clouds' march holds no 16-bit number at all, just where Apple's
  example began. All the game's shaders together write `half` 970 times, and on a Mac each is still 32 bits: Unity's
  manual ("Use 16-bit precision in shaders") says `half` has no effect there until the project's Shader Precision
  Model is set to Uniform. Ours is at its default. Experiment 3.
- **Behind: the card has never been asked.** The Mac's table switches one thing off at a time, in two views, and its
  reading (a shader so large that few pixels fit at once) is marked as not measured. Apple's tool says it outright. It
  was opened here once, on 2026-12-09: on the raft in a fair sea at 2560x1440, leaving the clouds out altogether
  gained nothing, and what does hold that view to about 26 frames a second was never named. At that size the Mac's
  kept views run at 16 to 35 frames a second, the PC's at 178 to 315. None stands in any of the nine towns, at the
  first landfall or at the Evening Door.
- **Level: the settings.** No shader of ours switches the quick arithmetic off. The clouds' pictures keep their
  compression: only squares of sea and sand, never the screen, are written by compute shaders.
- **Not for us:** pictures bound twice, copies between frames and how variants are built are Unity's own doing. Ray
  tracing, the second half of Karumuri's talk, we have none of.

## Found on the way, for the curator, not filed

- **The sea's looks left out by the compiler while they are off** needs no experiment: it is the sky's own mend over
  again, and the next step of #1647. It takes the sea from 14,051 instructions to 6,950 (counted). The looks are on
  `develop` already, so the Mac's next bench may well fall.
- **One capture in Apple's tool** of the raft in a fair sea, a sunset, the village and a great storm would name the
  dearest shader in each before anybody lightens another. It is the talk's first step, and needs only the Mac's build.
- The clouds' trace reads nothing else drawn that frame, so it could begin while the shadow maps' corners are worked,
  as Baldur's Gate 3 moved its shadows.
- At low detail the picture is drawn at three quarters and stretched plainly (`m_UpscalingFilter` 0), though Unity has
  two better ways behind the same setting. Not looked into.

## Left for later craft runs

- **Kate Compton's "Practical Procedural Generation for Everyone"** (GDC, WumyfLEa6bU, 446k views, 2.8%, 31 min): how
  to keep a thousand made places from reading as one. This run's first choice, and with nine towns and the made
  islands waiting, the one to read once YouTube answers. Its searches and numbers still work; only captions are
  refused.
- Mark Barrett's "Hitchhiker's Guide to Rapid Prototypes!" (GDC, sYWkiv1hTPM, 158k, 2.9%, 26 min).
- Apple's "Boost performance with MetalFX Upscaling" (WWDC 2022,
  https://developer.apple.com/videos/play/wwdc2022/10103/): drawing small and building the picture up.

## Experiments

The curator files these. The first goes first: it makes the other two, and every look after them, quick to time.

1. **The benches on a real card.** Can the sky's and the sea's benches draw on a real graphics card with no Unity, so
   that a lighter version is timed in seconds, where now it takes an Editor and minutes?
   - *Build:* the bench's drawing program is plain Vulkan and takes the first card it finds. On the Mac it needs the
     free Vulkan kit, which turns it into Metal, a clock round each pass, and a way to draw one pass many times. The
     kit can save a capture for Apple's tool by itself (`MVK_CONFIG_AUTO_GPU_CAPTURE_OUTPUT_FILE`), which gives each
     line's cost.
   - *See:* the versions #1647 has timed (before, the unused looks left out, the march held to 110, 55 and 28 steps,
     the fewer reads) come out in the same order and by about the same shares. Then the seconds from a changed line to
     its time, and to a look's picture, 14 to 50 today.
   - *Without Unity:* all of it, on the Mac between its builder's runs. Cost S to M. Tags: frame-bench,
     slower-machines.
2. **The sky ready only for what is in it.** Would leaving the lightning, a low sun's rays and (in the player's own
   view) the reflection's cloud march out of the sky's shaders, while they are not there, make the Mac's sky as much
   faster as leaving out the unused looks did, with no hitch at the first flash?
   - *Build:* keywords beside the looks' own (`SkyLooks.hlsl`), chosen each frame by what the game knows already: the
     sun's height, a bolt's light, which camera draws. Each is drawn once as the game starts. If it pays, the rays
     then go in a small pass of their own, for the sunset's sake.
   - *See:* the ten views the same to the pixel, and the count (the sky bench). Then #1647's table again on the Mac,
     and the longest frame at a storm's first flash.
   - *Without Unity:* the pictures and the count; the time too with experiment 1; the hitch needs the Mac's build.
     Cost S. Tags: slower-machines, cloud-drawing. It adds to the variants #1325 counts.
3. **The clouds in 16-bit numbers.** Would the clouds, worked in 16-bit numbers for all but places and distances, be
   the same sky to the eye and about a third faster on the Mac?
   - *Build:* a copy of the sky's shaders with colours, light, thickness and shares at 16 bits, compiled so that the
     bench's driver truly works them so (Mesa lists it). A number written out must be made 16-bit by hand: Unity reads
     `2.0h` as full width. On the Mac the type is `min16float`; as a second try, the one project setting that makes
     every `half` of ours a real one.
   - *See:* the ten views beside today's, nothing past 2 of 255 and no bands in the dusk; the time on the Mac; for the
     setting, the golden views.
   - *Without Unity:* the picture; the time too with experiment 1; the project setting needs Unity. Cost M. Tags:
     slower-machines, cloud-drawing.
