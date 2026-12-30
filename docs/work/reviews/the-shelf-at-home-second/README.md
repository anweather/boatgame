# The shelf at home, second round: what the storm does to the crew's wall

Brief 608, 30 December 2026, branch `feature/the-shelf-at-home-second`, on `feature/the-shelf-at-home`. **No Unity was here and nobody has played it.** It compiles as Unity compiles it, its rules are tested without the game, and the pictures are the kit bench's.

**In short.** The great storm takes the wall down. What hung on it lies in the wreck, down the wind and along the sea's line; one thing hangs on a broken limb, and the hat lies some 58 metres off. Nothing is lost.
Home's people fetch two or three out of the wreck, keep them on a mat, bring them to the camp, and hang them up again on a new wall. Nobody says a list. All of it is behind `-our-shelf`, off.

| The day before | The morning after |
|---|---|
| ![](1-the-day-before.jpg) | ![](3-the-morning-after.jpg) |
| **The camp** | **The new home** |
| ![](7-the-camp.jpg) | ![](8-the-new-home.jpg) |

## The storm and the move

| | What one sees | How |
|---|---|---|
| **It breaks** | One post leaning, one snapped, a board still fast at one end, the roof carried off in one piece | At the wind's second push, with the village's other open things |
| **The things** | What is heavy lies in the wreck. Light things lie 10 to 35 m down the wind, wood there or along the sea's highest line. One, a string first of all, hangs at two metres on a limb that broke from the flame tree. The hat is always the farthest | Tried with twelve things in worlds 1, 2 and 5: all on land, none in a house or in another thing |
| **The people** | From about half past seven somebody gets up from their work, bends down in the wreck, and lays the thing on a mat by the fire. Two or three in all, by the world. Never the hat | The rest is the crew's to find and carry |
| **The camp** | The same mat, with the same things, before the camp's fire | It is there once the village's own goods are stacked. If the crew was away, home's people have still brought theirs |
| **The new home** | A wall by the way from the landing, built in four steps, whole 1.8 days after the landing when the crew brings timber. By the next morning's work three people hang up what was brought, one after another. From about the fifth day people stop there as before | Worked out from the clock and what the crew did, so a friend who joins late has the same |

**Saves and a friend's game:** each thing keeps its own place in the save, also while somebody carries it. No new save version was needed.

![The string on the limb](4-on-the-limb.jpg)
![The hat, far off](5-the-hat-far-off.jpg)
![The mat by the fire of the broken village](6-the-mat-by-the-fire.jpg)

## The hand, the ground, the light

- **The hand** goes to the peg or the board in 0.9 seconds, takes hold, lifts, and at the end carries the thing back and lets go. The body leans as far as the arm is short; a child hops for the hat.
- **Two at the wall:** each has a thing in the hand. If there is only one, the other stands with hands on the hips and looks at it.
- **The ground** before it is green after a day and bare after twenty, and the grass goes with it. It is made again once a day, not every frame.
- **The place:** in worlds 1 to 12 it stands 14 to 24 m from the fire, near the middle of the way; worlds 2 and 10 were at 9 m and are now at 14 and 19. The sun is on its boards for 15 to 31 of 100 parts of the day. A roof lets in little more: the noon sun here stands almost overhead.

![A hand takes a stone from the board](2-a-hand-takes-it.jpg)
![After one day, and after twenty](10-one-day-and-twenty.jpg)

## Things from far shores

What a hand can pick up there **and carry home**. A town's own small goods stay in the town, and what the great cities give the ship hangs on the ship, so neither counts. *A stone* is the first round's, where the island has a landing of its own.

| Place | Had already | Now, by its landing |
|---|---|---|
| Castle town | nothing | **a horse's shoe**, worn on one side |
| Castle island | nothing | **the round end of a roof tile**, three leaves on it |
| The ice (its islands) | nothing that lasts | **a tusk** |
| Chalk city | a stone | **a flint with a hole** |
| Terraced cone | a stone | **a drop of black glass** |
| Bone city | a stone | **a great tooth** with a ship scratched in it |
| Cliff city of the birds | a stone | **a long white feather** |
| City of lashed hulks | a stone | **a ship's block**, its wheel still in it |
| City in the cave | the lidded lamp, the cake of salt, for what one brings | |
| Town on the peak | the blue kite, for what one brings | |
| White grid, giant's back, stilt city, town in the caps | a stone | *nothing of their own yet* |
| City under the sea | nothing | *nothing yet* |

Eight was the most. Each has its own question by the fire and its own wrong answer the evening after: *"Whose foot does that fit?"*, then *"It is a ring for the ear. They must have ears like doors."*

![The eight](9-from-far-shores.jpg)

## Whoever came along (`-somebody-comes`)

**Ready here, but not joined.** That switch is on its own branch, and the brief allows no merge. The rule is made and tested: whoever of home comes back brings one thing from that shore and hangs it up themselves, and the crew is never asked about it.
When the branches meet, one line in `PassengerInPlay` is needed where somebody of home is home again: `ShelfKept.Now.cameHome?.Invoke(PassengersKept.IndexOf(who), told.goalAt)`. For the net-mender it is the near isle's place instead of `goalAt`. The near village's child is not covered.

## Right, not right, next

- **Right:** new tests for the storm, the mat, the new wall, the hand, the eight things and whoever comes back. With them pass the tests of the land, the save, two hands on a thing, people's bodies, the city catalog, the village's animals and nights, its talk, the great storm and the new home. The lint has no errors; all 87 assemblies compile as Unity would.
- **Not right, worst first:**
  1. **Never seen in Unity,** nor by two machines. The joining of storm, camp and new home in play is compiled and read, not run; only its rules are tested.
  2. **While the village is at sea** the mat and its things still lie by the old fire. They are at the camp only once the goods are stacked there.
  3. The things are in their places from the second the wall breaks. Whoever stands by sees them gone, not flying.
  4. `-somebody-comes` is not joined (above).
  5. In the first days at the new home hardly anybody stops at the wall: they are building.
  6. A child reaches the hat only on days it stands near its peg, about one in three.
  7. The flint's hole reads poorly, and the roof in the wreck still looks a little like planks.
  8. Whether the thing of a castle or a city lies in a good spot by its water is a rule (dry, low, near the landing), looked at on no such island.
  9. Finding the wall's place takes one to six seconds in the test, on a low worker, once a world.
- **A test that fails, and did before:** the long voyage of a crew alone in world 2 (`TheWholeVoyageTests`): *"Rar is 0.7 m from where they stood as the crossing takes them"*. It fails word for word the same on the first round's branch. Worlds 3 and 4 of that test were not run.
- **Also mended:** the kit bench kept a scene without regard to its `BENCH_` settings, so two pictures from one eye could be the same one.
- **No page:** the brief asks for none.
- **Next:** the PC plays it (the round is in `docs/work/in-play-list.md`); then the one line for `-somebody-comes`; then the four cities and the city under the sea that have nothing of their own.

To see it again: `our-shelf where 1 12`, `our-shelf day <world> <day>`, `our-shelf new <days>` (`core/Experiments/OurShelf`); pictures with `BENCH_WALL` (`tools/kit-bench/README.md`).
