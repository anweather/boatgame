# The rule against components that decide, tried on 2,400 commits (2026-12-23)

`tools/work/rules/deciding.mjs` warns of what a change adds to a component that belongs in a plain rule. Before anybody is held to
it, it was run over the commits that touched `unity/` (`node tools/work/rules/deciding-replay.mjs 400`), merges left out.

| Commits | First writing | As it is now |
|---|---|---|
| the last 400 | 31 refused, 197 lines | 8 refused, 9 lines |
| the 800 before | not tried | 2 refused, 3 lines |
| the 1,200 before those | not tried | 38 refused, 49 lines (the game's first weeks, before the plain core) |

It was tuned on the last 400, then tried on the 800 before, where 8 of its 15 were wrong (flames, straw, smoke, the gloom's shade): tuned
again. The third stretch showed two faults of its own reading, mended; names were added for sound shares, the measures of bodies
and things, and what is written on the glass. So the twenty below are not all unseen, and the next 40 changes are the fair test.

## Twenty read in their code

All 9 lines of the last 400, all 3 of the 800, and every sixth of the 49.

| Commit | Where | What it caught | Judged |
|---|---|---|---|
| dd4c44769 | `Whales` | 20 choices: when a blow is heard, water drips, a net frightens | right |
| 9acad25cb | `Dinosaurs` | how loud one runs, moved toward by itself | right |
| fce2a52a3 | `SailToTheDoor` | `Off`, `Lifts`, `Quiet`: a start for trying things, its veil | wrong |
| a13413588 | `HumsHeard` | how far a hum is heard; since moved to `HumRoom`, plain | right |
| f4847ae88 | `TownSound` | how a town dries after rain | right |
| acc433075 | `CapFolkShown` | when people give way | right |
| 3bfdaf95b | `RobotBodyLife` | how a wet body dries | right |
| 3bfdaf95b | `RobotBodyLife` | at what sun one squints, at what crest one looks | right |
| a7637d83e | `RobotBodyPerson` | angles of a drawn body | wrong |
| f87757b83 | `IceCalvings` | how far off and how proud it is drawn | wrong |
| f87757b83 | `IceCalvings` | 11 choices: when it cracks, falls, rings | right |
| 9b662f164 | `WorldSound` | how far a waterfall is heard | right |
| 7f4a4f3c5 | `CityIndoorsShown` | when a door counts as open, where one pushes it | right |
| 6a7ddbcaf | `SailorHands` | how near a mast or a beam one may stand | right |
| 4c5ae0ece | `Footprints` | a print's length, width and fading | wrong |
| 806180b54 | `WashUp` | when one is lost, and washed up | right |
| 37b097042 | `Sailor` | how fast one runs, swims and jumps | right |
| 23fdcbc05 | `Reef` | where coral grows; since moved to `ReefGrowing`, plain | right |
| b5df2a8c7 | `Birds` | whom a bird chases and flees; since moved to `Flocks`, plain | right |
| f1d38a3bc | `Autopilot` | how fast it trims the sail | right |

Four of twenty wrong, just on the line. (The first of that stretch's sample was a measurer, `CityPassage`, in a folder the rule leaves out
today; the next line, `CityIndoorsShown`, was read for it.) Three that were right had been moved out by hand since: the rule says on the day what we found out later.

**When it should refuse:** after 40 more changes to `unity/`, if at most one in five of its warnings was wrong: read them with the command
above and set `Fails` to true. Until then a warning is an invitation. What it cannot see: a choice made by a method called through
another object, and a rule hidden in a component's own `OnTrigger` or coroutine.
