# When the ground holds

2027-01-02, `bugfix/ground-holds-in-time` from the eighth play build's commit, on the user's PC. Near rock was drawn and let one fall through until the whole
fallen-stone pass had ended. The mend is the Mac's (145b1500e): each block of rock is made solid at once as it stood before that pass, nearest first, and changed for its
own piece when that has come.

The ninth play build has it: `unity/Builds/play-full-speed-9`, of commit 848f39741.

## What is not right

- **In the ninth build itself** the first ledge of the plank walk drops 3.6 m under a player about 20 s after the island has come. It is mended on this branch, after the build
  (below); the read me says to wait half a minute on the landing.
- While a block waits for somebody who stands on it, its whole 64 m are drawn and solid in the 2 m form, coarser than what lies round it. It was not looked at in pictures.
- The cone city's six places were not asked with the islands tool, which ran out of the 8 GB it was given; in the game's runs they moved by 0.03 m at most.
- The fallen-stone pass still ends as late as before: 97 s in the cone city, 133 s in the cliff city (107 s in the run before the mend). It no longer matters to the feet, but the
  rock's look still changes then.
- Nobody has played the ninth yet.
- The cliff city, the cone city, the dam and the plank walk were not measured for frames; nor was the great fall, nor the raft in the evening.
- The plants still cost up to 1.3 ms in the views on the Valley Island.

## After: the same places with the mend

Every place held at the first asking, 8 to 17 s after the island stood near, cold. None fell through later, when the blocks were changed. The two cities were asked again on
the ninth build itself: all 20 places at once.

| place | before | with the mend |
|---|---|---|
| the cliff city, world 1: 12 open hilltops, the cave, the street | 113 to 125 s | at once, all 14 |
| the cone city, world 4: 4 on rock, 2 on streets | 88 to 104 s | at once, all 6 |
| the dam: 7 places | 39 to 44 s | at once, all 7 |
| the plank walk: 7 places | 21 to 25 s | at once, all 7 |

Swimming at the foot of the cone city's pit, started 10 s after the city stood: in the eighth build a swimmer went 16 m into the hill, to (254, -514), and was shut in there
when the rock turned solid. With the mend three swims from three sides were each stopped at the rock's face, at (256, -529), (263, -527) and (270, -524).

The finished rock against itself, made with and without what is solid first (`island-sums first`): home 533 blocks, the cliff city 596 and the cone city 616,
all the same to the bit. What is solid first is made within 0.4 to 1 s, 5 to 8 MB.

The game's own memory at most, MB, in the same runs: cone city 9534 (before 9172 and 9518), cliff city 9064 (9193), dam 5844 (6134), plank walk 6308 (6677).

## The ledge that dropped, and how it waits

The early rock is not wrong there, and nothing is cut out or falls: a block is made solid at 2 m fineness first, and round a player the 1 m rock takes its place afterwards. On the
steep lip over the landing the two lie 3.6 m apart. It was always so; only now does one stand there in time to feel it. On the headland the tests share, 183 of 1469 tops
would move somebody by more than 0.6 m.

So a block stays as it is, drawn and solid, while its finer form would move whoever stands on it by more than half a metre (`CliffFeet.Moves`, `CliffStream.Waits`), and changes when
they have walked on. In the game, on a test build after the ninth: a body stood on the first ledge for 47 s at 34.26 m, walked aside, and found it at 30.67 when it came back; on
the last ledge 45 s at 34.86, then 34.24.

How far each change would move somebody at the measured places (`island-sums swaps <island> <x,y,z;...>`): a block's own piece in place of what was solid first, 0.01 m at most; the
finest rock in place of that:

| | over 0.6 m | the others, at most |
|---|---|---|
| the plank walk, 7 places | the first ledge 3.64 m, the last 0.63 m: both wait now | 0.25 m |
| the dam, 7 places | none | 0.29 m |
| the cliff city, 14 places | none | 0.00 m |
| the cone city, 6 places (in the game) | none | 0.03 m |

## Before: the eighth build

Seconds after the island stood near till a player set down half a metre over a place stands on it and goes on standing. The kept islands empty unless said, full screen,
one run each but for the cone city.

| place | rock holds after | streets and landing | the log: "looked over again ... after it stood" |
|---|---|---|---|
| the cliff city, world 1 (start 11) | 113 to 125 s, at 10 of 12 open hilltops and in the cave by the quay | at once | 107 s |
| the cone city, world 4 | 99 to 104 s; a second run 88 to 91 s | at once | 98 s; 85 s |
| the same, a second start with its islands kept | 88 to 91 s | at once | 85 s |
| the dam (start 13) | 39 to 44 s, on the path up, at the lookout and on the shore | the beach at once | 36 s |
| the plank walk (start 12) | 21 to 25 s, its meadow too | at once | 19 s |

A second start is no quicker: only home's near rock is kept whole.

The floors are those the feet settle on here. Three of the six told from the Mac's build differ: the two streets lie 0.5 m lower, and `rockE` lies 3.5 m higher.

"At once" means at the first asking, 8 to 17 s after the island stood.

## What it costs: frames, stops and memory at 3840x2160

The ninth build against the eighth, pictures a second minute by minute from the start (home on the raft, the castle town and the valley from their own start files):

| place | the eighth | the ninth |
|---|---|---|
| home | 100, 97, 115 | 104, 117, 116 |
| the castle town | 115, 127, 136, 142 | 113, 129, 136, 142 |
| the Valley Island | 107, 115, 130, 128 | 113, 120, 130, 128 |

Two runs each. Short stops over 33 ms in the first minute: home 15, then 1 (the eighth 2); castle town 46, then 39 (37); valley 31, then 21 (37). The first run of any new
build has more of them. The longest in the castle town 732 and 762 ms (648), in the valley 710 and 655 ms (4083). The second runs' first minutes ran
at 116, 122 and 118 pictures a second.

C# memory in use after the second minute, MB: home 1758 (the eighth 1456), castle town 2337 (2480), valley 2041 (1723); set aside at most 2633 (2323), 2740 (3285), 3137 (4236).
On the card at most 3.5 GB in all three, as before.

## The plants' milliseconds

The big islands' plants cost the processor 0.87 ms a picture at home, 0.60 in the castle town and 1.01 in the valley on average, and 7 ms in the view from the raft back at
home's woods. A tally of what was done in each picture told why: a boat's speed widens the view a little (`AboardSums.Widened`), a little differently in every picture, and
the line where a plant goes from near to far is worked out from the view's width. So every list of every kind was made anew and sent to the card in nearly every picture under way.

Mended, with as many plants as before:

- The line stays until it is two in the hundred off (`TreeLevels.LineKeeps`); the change itself is spread over 22 in the hundred, so it is not seen. This is nearly all of it.
- Squares just beside the picture are drawn too, so a raft that rocks does not change the lists in every picture (`SquaresTaken`).
- A block whose squares have room before their next line is left alone; only squares that are fading are stepped. What the hills hide is answered on the worker.

| | the eighth | the ninth |
|---|---|---|
| home, all views | 0.87 ms | 0.31 ms |
| home, the first view back at the woods | 7.2 ms, 67 pictures a second | 0.56 ms, 98 pictures a second |
| the castle town | 0.60 ms (one view 6.2) | 0.31 ms (no view over 0.84) |
| the Valley Island | 1.01 ms | 0.86 ms |

On the Valley Island one stands among the plants on foot, where the width never changed; a third of what is left there is asking which squares are in the picture.

## Tests

- `Tests.Integration.Islands`, plain: 2136 of 2137 in 30 min; red is the known `PlacedSplitIsPlacedOnOneThread(False)` (#1832).
- Long, those that name this branch's or the eighth build's changes: Integration.Islands 29 of 29, Islandmaker 2 of 2, Landplan 171 with 19 skipped, Integration.Holds 20 of 22. The two reds there
  are volcanoes, 2/537591670 and 3/536150048. The write-up of #728 (`docs/work/reviews/rocks-by-threads/` on its own branch) has both failing without
  that work too, the first with the same number as here (17 in the hundred of the ledge seen), and mends the first.
- Plain: Landplan 1246 with 5 skipped, Look 268, Land 395, all passed.
- Lint: six errors, none in a file of this branch (five files that no longer run in the browser, and names in `PictureHeld.cs` and `RobotBody.cs`).
