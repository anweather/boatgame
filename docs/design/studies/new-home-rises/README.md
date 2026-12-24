# The new home rises inside the Evening Door (#1631)

In the game behind `-new-home` (with `-evening-door-rock`; `-all-new` turns both on). Off, nothing of it is made. Every picture here is the
kit bench's: the game's own things, people, places and rules, but a painted ground and a plain sky, never the running game.

**What came after:** [the new home goes on living](../new-home-lives/README.md).

**See first:** [the film, forty days in forty seconds](forty-days.mp4), then the evening of day 14.

| | |
|---|---|
| ![](day-0-night.jpg) | ![](day-3-noon.jpg) |
| The first night: twenty-four asleep under five sails | Day 3, noon: the third home's posts |
| ![](day-14-dusk.jpg) | ![](day-40-dusk.jpg) |
| Day 14, dusk: one fire, and the sun in the arch they came in by | Day 40, dusk: down at the water |
| ![](from-the-ship.jpg) | ![](rafters.jpg) |
| From the ship as she comes in, just past the arch | Day 2: up on the thatch, the rest below |

## The forty days, as somebody would tell them who stayed

The first night there was a fire, and there were our sails over spars, and we lay down in a row like fish. Somebody had set the loom up, with
nothing to weave. The next day nobody built. We ate, and looked at the place.

Then the old ones' hut, because they said they did not mind waiting. Stones first, white ones. Then posts, each with a stick to hold it until the ring
was on. Three went up with cord in their teeth and sat there all morning. The straw went on from the top down. Two of the logs came off the ship and
the heap by the camp went down as the roof went up. When the door was hung they went in, and we took down one sail.

After that it was one home, and the next. The boatwrights have a plank of hers over their door. Somebody left a shell on the old ones' step. On the
fifth evening the fire moved up between the homes, or we did. On the seventh day the last two had a roof, and it is the best of them, and they know it.

Now the children have their stones to hop on, and the taro has taken. In the evening the sun goes down inside the stone we came in by. We go to the
water and look, and then we go to the fire and sing the end of it. Only the end. We know the rest.

## The counts

| Day | Things that stand | Triangles, all drawn whole | All drawn plain | Solid boxes | Lamps |
|---|---|---|---|---|---|
| 0, evening | 19 | 16,425 | 6,500 | 23 | 0 |
| 3 | 36 | 181,958 | 32,897 | 107 | 3 |
| 7 | 42 | 462,532 | 65,893 | 184 | 12 |
| 14 and 40 | 42 | 482,288 | 68,203 | 196 | 14 |

Past 55 m from the eye a thing is drawn plain, in one draw. One home is made again when it gains a stick (72 steps a home), on a worker: 14 ms here.
Everyone has a roof on day 6.8 with timber brought and day 12.7 without. The frame's cost in the game is not measured.

## What moved with them

Moves, behind the switch: the people; the fire; the smoke, over the camp and then the village; where a crew washes up when no shore is near; a mark on
the chart when somebody of the crew has stood there; the loom, the hopping stones and the shell as things that stand.
**Only drawn:** the board, the stall and the chest stand at the new home, but no ask is given or paid there and nothing is bought: those still
answer at the old dock.
**Left:** the storm forecast for home, seats and beds one can use, the charm shelf, the canoe yard's work, and the three the list asks the user about
(the home waters' calm, the home lane, a dock). The village's paid works are kept in the deeds and rise in the plan's sums, but are not drawn.

## What still looks wrong beside the browser's bay

- The camp lies on grass at 3.8 m, not in the sand: its ring needs 19 m of level ground, and the beach has none over the tide. The grass under it is
  worn from the first evening.
- Nobody speaks there yet, and their homes' lamps are the kit's, not lit one after another as in the browser.
- From the arch the homes are small behind the ship; only the smoke and the fire say somebody lives there.
- The thatch is one straw yellow on every home; the browser's has aged.
- After day 8 only the people, the light and the canoe shed's yard tell one day from the next.

## Proved, and not

- **Proved** (`NewHomeRisesTests`, 11): nothing laid wrong and every floor over the drawn ground; nothing grows where something will stand; a home goes up in
  order, its timber down to nothing, its thatch from the ridge, its door last; the same things from the same deeds, also read back half built; a week
  away finds a week's work; only what changed is made again; every door open and every way free; 24 asleep under the sails; three on the rafters; one
  fire in the evening; nobody jumps or goes through a wall. The save's text. All of Unity's code compiles (`unity-compile.mjs`).
- **Not run:** the game itself. No frame, no sound, no shadow, no second player and no save has been seen in Unity.
- **Not joined:** who brings the people ashore. The chapter that carries them calls `NewHomeKept.Land(second, households)`; until then it is the Debug page
  or `-new-home-day 14`.
- **Needs no scene laid and no new material:** it borrows the home village's fire, smoke and people's files from the scene as it is.
