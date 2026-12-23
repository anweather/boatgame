# #1533: a forked bolt

**The question:** would a bolt that forks (one bright main channel jagged at two scales, with three to six dimmer side
branches that stop in the air, as every photograph of a strike shows) read as real lightning from the deck, where now
a bolt is one smooth line of 18 points wandering sideways?

**Verdict, round 2: it reads as a fork from the deck; kept behind `-bolt-forked`.**

- The branches are now 0.6 to 0.9 of the main channel's brightness (were 0.33 to 0.5) and 25 to 50% of the bolt's height long (were 16 to 34%).
- At 1 km two or three branches read at a glance, as in a photograph. At 3 km the fork is plain. At 8 km one branch shows clearly under the cloud.
- `sheet-round2.jpg` shows today's bolt, round 1 and round 2 side by side; `close-1km-round2.jpg` is the 1 km strike at full size.

Round 1, kept for the record:

**Verdict: the main channel reads better; the branches are too short and faint to read as a fork except close.** The
sheet is `sheet.jpg` (today's bolt on the left, `-bolt-forked` on the right; Mac, 2026-12-22). `close-1km.jpg` is the
1 km strike at full size.

- **The main channel:** jagged at two scales, it looks more like the photographs than today's one smooth zigzag. That
  holds at 1, 3 and 8 km.
- **The branches:**
  - At 1 km two show as thin, dim lines off the upper half. They are visible when you look for them, and not at a
    glance.
  - At 3 km one or two are a few pixels long.
  - At 8 km one short stub shows under the cloud.
  - In the photographs, the branches of a near strike are nearly as bright as the main channel, and as long as a third
    of it.
  - To read as forked, they would want to be brighter (0.6 to 0.9 of the main channel, against 0.33 to 0.5 now), wider
    at their root, and at least one of them longer (to half the bolt's height).
- **Dusk and night look alike for the 1 and 3 km strikes:** the held flash (`bolt=`) lights the rain and the clouds
  white, so these views don't show the bolt against a dark night sky. In play a strike lasts a fraction of a second, so
  a film (`film-weather.mjs`) would judge that better than a held flash.
- **The 8 km strike** was first set to the west, behind the forest island, where neither take shows it. It was moved to
  200 degrees, clear of land.
- **With the switch off**, the bolt is today's (the left column). Today's wandering line is now worked out in
  `BoltShape.Wandered`, in the core, with the same sums in the same order. That move keeps the sky's share of the core
  from falling.

## What was built

It is behind `-bolt-forked`, off by default. Off, the bolt is drawn by the same code and the same numbers as before.

- `unity/Assets/Boat/Scripts/Sky/BoltShape.cs`, plain C# in the core (`core/World/World.csproj`). From a strike's
  seed numbers (`Seeded`, as `Lightning` takes them, so every machine draws the same bolt) and its head and foot,
  `BoltShape.Make` fills arrays the caller owns, with nothing made each frame:
  - **The main channel**, 40 points from head to foot. It bends in six long legs (each knot up to 8% of the bolt's
    height aside, `Bend`) and kinks short at every point (up to 1.8%, `Kink`). Head and foot stay where they were.
  - **Three to six side branches**, 10 points each. Each leaves the main channel in its upper two thirds (between
    6% and 62% of the way down), heads down and aside, and stops in the air well above the sea. A branch reaches 25%
    to 50% of the bolt's height, less the lower it starts (`ShorterLower`). It is 0.6 to 0.9 as bright as the
    main channel (`DimmestBranch`, `BrightestBranch`; round 1 had 16 to 34% and a third to a half).
- `Lightning.cs`: with the switch on, the storm's strike and a lightning charm's called bolt are both drawn this way.
  The main channel goes into the existing bolt line, and the branches into six more lines made beside it the same way,
  with the same material. A branch's width and light are its brightness times the main channel's, and it narrows and
  dims toward its tip. The three strokes and their flicker are as before. The main channel flickers in each stroke;
  the branches only in the first, as in the high-speed films (`firstStroke`). A held flash (`flash=`, `bolt=`) keeps
  the branches lit.
- `Bolt.shader` is unchanged.
- Tests: `unity/Assets/Boat/Scripts/Sky/Tests/BoltShapeTests.cs` (`dotnet test core/Tests.Sky`). The same seed gives
  the same bolt. The main channel runs from head to foot and is jagged. There are 3 to 6 branches, and every count
  turns up. Branches start in the upper two thirds and end above the foot. Each is dimmer than the main channel.
  Branches lower down are shorter on the whole.

## How to see it

The views are in `tools/views/sky/e1533-forked-bolt-views.txt`: a strike held on the sea 1, 3 and 8 km off to the
west of a boat 300 m off the dock, under a great storm, at dusk and at night. The switch is read from the game's
command line, so take them with the build, once without and once with it:

    node tools/views/views.mjs tools/views/sky/e1533-forked-bolt-views.txt <before folder>
    node tools/views/views.mjs tools/views/sky/e1533-forked-bolt-views.txt <after folder> --game -bolt-forked
    node tools/views/views.mjs sheet <after folder> <out.jpg> "#1533 forked bolt"

Put them beside two or three real photographs of a strike over the sea. Can a viewer who isn't told which is which
pick ours out at once, before and after?
