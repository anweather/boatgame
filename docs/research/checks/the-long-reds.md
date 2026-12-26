# The night's long tests that failed: which were faults, which were old numbers

The PC's nightly of 26 December 2026 ran the long set on 063af925b, and 36 tests failed. Looked at on develop as it was
that day (e2b195ae3), on Linux, with .NET 8 and no Unity.

- **28 were old numbers or old tables**, and develop had taken the new ones already.
- **8 speak of play. Behind them are three real faults.** Two are mended here; the third (her launch is later) is a
  question of balance and is **left open and red**.
- **Windows and Linux make the same world**, as far as was asked (below).

## The table

| Test | Red on develop | Cause | Fault or number | Done |
|---|---|---|---|---|
| The home island is made the same, 1 to 20 | no | 4f1f1bae9, a tuft of sea grass takes its size from its own company: meant | number | taken before this, 177720d10 |
| Every village's drawn mesh is the one kept, all 7 | no | the test's file had lost its rule that paint is no shape (21ae3d811) in a merge; the shapes had not moved | number | put back before this, a56c3b0e8 |
| The Editor's answers: ahead crossing, fog village, waves 100 | no | da32f41b0, one home island: meant | number | taken before this, 0114e5fb0 |
| Every other town's ladders are climbed, fjord town | **yes** | 6b13f76c9, the houses got their rooms | **fault** | mended: 53 of 53, before 37 |
| From the raft to the last picture, world 5, one and two aboard | **yes, after other tests** | the new home's day is made anew at midnight | **fault** | mended |
| Saved, loaded and joined it is the same voyage | **yes, after other tests** | the same hop; the save itself was right | **fault** | mended |
| Her launch is no later, one and two aboard | **yes, on the sea as it is in play** | eb25388cb, home sends a crew to another shore each time | **fault** | **open** |

"After other tests": each of these passed by itself, on 063af925b too. The first evenings' tests left their sea behind, and
the voyages after them sailed a mixture of two. That moved the landing to another hour, and there the hop showed.

## The three faults

### 16 of the fjord town's 53 ladders could not be climbed

They lead to a sleeping shelf under a cottage's roof, where nobody can stand, so the game left them out: one walked into
a ladder and nothing happened. Now one climbs until the eyes look over the shelf, stays on the rungs, and goes down again.
For that the ladder stands nearer the ridge and no roof beam crosses it. One cannot lie down up there; getting up again
under that roof is not solved.

![before, now, and what one sees at the top](the-long-reds/the-shelf-ladder.jpg)

Drawn on the bench, not seen in Unity. In play it needs `-town-hands`. A town kept on disk needs keeping again.

### Somebody hopped 0.9 m at midnight, on the evening everybody comes ashore

Each day of the new home is worked out by itself. People's walks are bent a little so that nobody goes through anybody.
A walk going on at midnight was bent in the one day and not in the next. Of 18 landing times, 20 seconds apart, two showed
it. Such a walk now stays as it was laid, and the others go round it. All 18 are clean.

### Her launch is later than before, and the test could not see it

By itself the test played a sea without the made islands. On the sea as it is in play:

| Mean hour of her launch | One alone, before | now | A pair, before | now |
|---|---|---|---|---|
| worlds 1 to 5 (the test's) | 11.0 | 11.7 | 9.5 | 9.8 |
| worlds 6 to 15 | 12.1 | 13.8 | 10.0 | 11.5 |
| all fifteen | **11.8** | **13.1** | **9.8** | **10.9** |

The test allows 0.25 h. One alone is later by more than that in 10 of 15 worlds and sooner in 2; a pair in 9 and in 1.
World 13 is worst: 20.5 to 26.9 h for one alone.

Tried and thrown away: paying the way there and back for every job to an empty shore, not only the first. One alone 12.9 h,
a pair 11.2 h: no cure. The rule is meant (more places in the first evenings), so how much later is too late, and what gives
way, is for the user or the curator. It was not tuned here, and the limit was not moved.

## Windows and Linux

Windows' own .NET 8.0.34 was run here under Wine, with Microsoft's maths library in place of Wine's. On both systems:

- the 20 home islands and the 7 villages gave the same numbers, to the last bit;
- the voyage of world 5 with two aboard gave the same log, line for line: on 063af925b, and with these mends on the sea in play.

The Mac had the same home numbers (177720d10). Not asked: the great cities, the near isles, Unity's own maths, and a real
Windows PC. So the nightly's reds did not come from Windows.

## What the quick set should have caught

| Fault | In the quick set now | Seconds |
|---|---|---|
| a shelf's ladder | `ALadderToASleepingShelfIsClimbedUntilOneLooksOntoIt`, every shelf of the town | 1.9 |
| one stays at such a ladder's head | `WhereNobodyCanStandAtItsHeadOneStaysOnItsRungsUntilOneGoesDown` | under 0.1 |
| the hop at midnight | `AWalkOverMidnightIsLeftAsItIsLaidAndTheOtherGoesRoundIt` | under 0.1 |

The landing itself, stepped over midnight, takes 9 s and is long (`MidnightAshoreTests`). `fog village` takes 0.4 s and could
be quick too; it was left, for it says nothing of play. Her launch cannot be asked in two seconds.

All tests that play a voyage now share one sea, the one in play (`SeaInPlay`), and nothing made in one sea is used in
another. A test gives the same answer by itself and after others.

## Found on the way

- The kit bench drew nothing on develop: a merge had left one function twice in its stand-in for Unity's light
  (`tools/kit-bench/include`, `LitInput.hlsl`). Taken out.
- `NineCrewsInTenHaveTheirShipByHourFifteen` asks five worlds. World 13 takes 27 h for one alone.

## What was run after the mends

- Every voyage of the long set, worlds 1 to 5, each crew and pace, saved and joined too: all pass but her launch. In one
  process after the first evenings, world 5's voyages, the save and the launch give the same numbers as by themselves.
- The new home's tests, the villages' kept meshes, every town's hands, the towns walked, the fjord town, the player, the kit
  and the asks: pass. All 68 Unity assemblies compile; the lint has no errors.
- **Not run:** `TheWholeVoyageTests`, which did not finish here in 40 minutes, beside others. It plays the new home, so the nightly should.
