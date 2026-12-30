# The five red tests of the tools (brief 549)

**The missing number of the swimmer is not a fault of the game.** Nobody vanishes: C# fills in what a caller leaves out. The page's own
hand-written swimmer left out two new things, and got no number.

## What was red, why, and what mends it

| Red | Its cause | Mended |
|---|---|---|
| No number in four swimming tests | `SwimDown` was given two more things to be told, each with a default. The turner did not carry a C# default over, so a page that gave six of eight got `undefined`, and a sum of it is no number. It showed as soon as the rules were written again. | Every function a page may call by hand has its C# defaults. All pages' rules are written again. |
| The code turner, and the kite's weather | One cause. The merge `dbc5cdb3c` kept the other turner and the kite's tests, so what `61dcb82f5` and `8b602c7ba` had taught it was gone. | Brought back into today's turner: tables by the game's own keys, work shared among threads, the kinds of weather found by their type, the weather's own chance numbers. The kite's 30 moments are .NET's to the bit. Three more files run in the browser: `Calm`, `Fog`, `TomorrowsKite`. |
| 22 shaders not handed out | They were never handed out; the test is younger than they are. | All are, and the browser compiles them, also in the form they have under water. **This found a real break:** the sea's surface from below and the line across the eye did not compile at all. Mended. |
| The clouds' cuts | The page's cut leaned on a march in two halves. The game took that out on 24 December, since Unity's compiler gave up on it. | The tool now cuts the game's march as it stands, for the page alone. The light and the maps are written again, with one map more. A browser now compiles every one of the clouds' shaders in the test: the first try passed the old tests and would not have opened. |
| A sixth, now and then: why a tool fell is not said | A guard read a tool's two outputs from two pipes, which have no order between them on a busy machine. | Both go into one file. |

No test was loosened. The game's own files (`unity/`, `core/`) are not touched.

## Looked at

- [From below: the game's march drawn straight, left, and the page, right](from-below-march-and-page.jpg): a whole, a broken and a stormy sky. The same clouds in the same places.
- [The storm on the page](storm-on-the-page.jpg), the same tower as the sky bench draws.
- Windows' own compiler, under Wine: all 56 programs draw, the 36 written by hand (some in a form for phones too) and the clouds' 20. The clouds' numbers were handed over loose for that, since the check binds no block of them.

## What is not right

- **The clouds may open slowly on Windows.** The storm from below took 56 s to compile and the broken sky 22 to 24, with four at once on this machine; on 24 December the whole was about 16 s on the user's PC. The painted sky stays until then. Not timed on a real PC.
- **One test is red on develop that a PC without the shader compiler skips:** "a shower's rim thins out against the sky" (`tools/sky-bench/no-scissor.test.mjs`): the rim is 4.8 dots wide, and should be over 5.7. Nothing it reads is changed here. Not looked into.
- **The sky bench draws a broken sky from below wrongly in one of its two ways** ([straight, left; by the cloud pass, right](bench-two-ways-from-below.jpg)): stripes and spots, only with the new looks. It is not the graphics driver (two tried) nor old files. Whether the game's own cloud pass does it too I cannot see here: a look at a half-clouded sky in the game tells.
- The page's clouds at sunset are lighter in places than the bench's, from above. The bench's straight way draws nothing under the horizon, so I have no third picture to judge by.

## The tests, once each

- **The tools:** 1,609 run, 1,318 green, 290 skipped with the reason (nearly all want a made page or a build), one red: the shower's rim above. `flight.test.mjs` is not among them.
- **The core:** 50 of its 52 projects with tests are green. The two largest do not fit this machine's memory beside each other, and were stopped by it:
  - `Tests.Islandmaker`: 2,011 green, and one was running when it was stopped. I had no time to run it again (43 minutes).
  - `Tests.Integration.Islands`: alone it still asks for more than 12 GB in one process. In eight parts, a few classes each, the first seven are green (1,321 tests, 2 skipped); the eighth, 14 of its 112 classes, had not ended when the time was up. None is red.
- `node tools/work/lint.mjs`: no errors.

Over a minute, and what they guard:

- `sky-bench/flight.test.mjs`: **name it.** Its first line says two minutes; here, with no graphics card, it had not ended after 29, and I stopped it. **It is the one test not run to its end.** It flies some hundred frames at 2560 x 1440 and guards that no dot of the clouds burns or is no number. It runs only where the shader compiler is.
- "no kind of high cloud is ruled in lines", 4.4 minutes: guards a look that is off for everybody. It could wait for the nightly.
- "every file on the list runs in the browser", 3 to 7 minutes: guards much, keep. The kite's weather (1.5 to 3), "the page works the same ground as the game" (2 to 3) and "a thousand steps" (1) too.

## Other work that merges lost

I went through the 1,220 merges since 19 December for files where one side's lines are nowhere today, and followed the likeliest by hand. **Nothing more was lost unsaid**, but for the turner above.
Four looked lost and are not, each merge says why:

- the yard's half-way price and the song's Debug button (`557ac14c9`): the story's trade ship and its own button stand in their place;
- the lace left out of the shallows (`9fae46e38`): the sea has another way of leaving it out;
- the clouds' march in two halves (`fba7276ea`): Unity's compiler gave up on it.

One is left waiting, and said so: the ashore bench's counts of the village by night, `--turn` and `--fire-shade` (`da2b2848a`, left out by `320520035` "for the next one"). `docs/research/village-night-cost/` still tells one to use them.
The search is by lines and names: a loss that left the same words standing would not show.

## Next

1. Look at a half-clouded sky in the game, for the stripes.
2. Decide about the shower's rim: the sky or the test.
3. Time the page's clouds on the PC.
4. `dotnet test core/Tests.Islandmaker` and `core/Tests.Integration.Islands` once on a machine with more memory; nothing they read is changed here.
