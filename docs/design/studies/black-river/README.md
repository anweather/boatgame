# The black river: into the mountain on one's own raft (brief 333)

The other way in to the city in the cave, not on foot but on the raft: from a cove where the sea runs in under the rock and does not come out, to the lake with the town over it.
Drawn on a page of its own (branch `pages/black-river`); nothing of it is in the game. How the sea and rivers go into rock, with sources: [how-rivers-go-under.md](how-rivers-go-under.md).

![](pictures/16-behind-the-pillar.jpg)

Film: [the whole way](the-whole-way.mp4), small, four times as fast as it is, without sound.

## The score

Minutes are of somebody who knows the way and never stops (9 min 27 s from the cove to the town's quay, `BlackRiverTests`). Nobody has gone down it for the first time: how long that takes is not measured.

| Min | Where | What it does |
|---|---|---|
| 0 | [the cove](pictures/01-the-cove.jpg); foam and driftwood drift in; [the mast comes down](pictures/03-the-mast-comes-down.jpg), or the roof takes it | a game, then a doubt; 22 m before the hole one still poles away, 2 m before it no more |
| 1 | the throat, [the day behind](pictures/04-the-day-behind.jpg), a bend, no day | the first fright |
| 1.5 | [the black glass](pictures/05-the-black-glass.jpg), 60 by 30 m, hardly a current | rest |
| 2.2 | [the low roof](pictures/07-under-the-low-roof.jpg), half a metre over the water: one lies down and presses the raft free with one's hands | tight |
| 2.7 | the bay with [a wreck](pictures/08-the-wreck.jpg), built as ours is | rest, with a thorn in it |
| 3.1 | [the fork](pictures/09-the-fork.jpg): the louder, higher arm is wrong; a black beach between the two | the choice |
| 3.9 | the quiet arm | listening |
| 4.6 | [the race](pictures/12-the-race.jpg), 2.6 m down in 65 m, with the pole; its last wave puts out a lamp that hangs low | the worst minute |
| 5.1 | [the dark](pictures/13-the-dark.jpg); only the ember; then [the hall of rain](pictures/14-the-hall-of-rain.jpg), whose roof the lamp does not find | the deepest place |
| 6 | the last water, [a glow](pictures/15-the-last-water.jpg) | slow |
| 7 | past the pillar: [the town](pictures/17-the-town.jpg), all at once | |

**The wrong arm.** One hears the fall 105 s before one is there (by the current alone). Foam runs to it, a rope somebody strung crosses it at hand height with pieces of a raft in it, and by that rope one hauls oneself back.
Whoever goes over comes up in [the pool below](pictures/18-the-pool-under-the-fall.jpg) with half a raft, finds torches, and walks: up to the still pool of the way on foot (brief 314) and by its passages to the ledge, some 6 minutes.
Whoever touches nothing at all ends there too, unhurt.

**Not on rails:** four landings with a horn of rock to tie to; one can pole back, land, take the wrong arm and come back from it.

## Hands

No new button. Press on a thing and the hand takes it; hold, and it does what it is for.

| Held | Does |
|---|---|
| the pole | pushes off the bottom (down to 3 m) or away from the wall one looks at; strongest |
| the paddle | anywhere, weaker |
| nothing | presses the roof up and the raft down, pushes off a wall, hauls on the strung rope, takes the mast down (two hands five seconds, two friends half that) |
| the lamp | light where one holds it; held high through the last wave it stays lit, so two friends keep their light and one alone does not |
| the lamp, at the ember pot | is lit again |
| the rope | goes round a horn of rock |

Two on one raft: whoever has been on the river longest works her for both, the other's hands count too. Tried by a script with two windows and the stand-in room, by no two people.

## Where it is

- **The rules** (plain C#, `unity/Assets/Boat/Scripts/LandPlan/Hollow/`): `BlackRiver` (the way, its landings, dangers and signs; laid into `HollowWayIn`'s rock, in the same metres), `RiverRun` (the current: the arm's water over its room there), `RiverRaft`, `RiverCrew` (the hands), `RiverPilot` (somebody who knows the way, for tests and films).
- **Tests:** `core/Tests.Landplan/BlackRiverTests`, 13; `HollowWayInTests` hold as before.
- **The page:** `node tools/black-river-page/make.mjs` (3 min), `town.mjs` (the town from `pages/hollow`, made coarse), `look.mjs pictures|films`, `page.test.mjs`; `--publish "<what changed>"` puts it on `pages/black-river`. The water is the gorge's own shader, handed a lamp and a mirror for sun and sky; the raft is the crossing's.
- **What it costs:** 27 MB, up to about 0.7 million triangles a frame in the tunnels. On the user's PC it opened in 2.8 s and ran at 8 ms a frame (the curator, 24 December, the version before this); no phone tried. It lowers its own size when a frame takes over 26 ms.

## Rounds

[Five, one after the stranger, one after the curator's note, one after the curator rode it](rounds/).

| Round | What was wrong, most of it mended in the next |
|---|---|
| 1 | sky through the walls ahead, water glowing green, a flat plane over the cliff, blotches like camouflage, foam like roads |
| 2 | a black slab over the cove, wires of foam, arms like posts, cracks where fine rock meets coarse; the town stands |
| 3 | wires still, the wreck a heap of specks, a lamp that burns its own hand white |
| 4 | cracks in the rock like worms, foam that drew itself out longer by the minute |
| 5 | the paddle hand in the middle of the view, the torches under the fall lay under water |
| 6 | hands without fingers, a rope that reassures; stone pale and smooth near the lamp |
| 7 (ridden by the curator) | two minutes and a half to the mouth for whoever only looks, the raft along the wall in the first bend, the last pipe lit by nobody's lamp, the town all one cream |

Mended after the curator's notes: the way in's own stone (brief 332's `stone.js`), a lamp that swings with the raft, gulls over the cove that never sit, the newest town with black between its lamps; whoever only stands and looks is at the mouth after 37 s
and comes round the first bend without touching rock.

**A stranger** (an agent shown 14 stills in order, told nothing): would go on everywhere but in the dark, "not until I have light"; most afraid under the low roof; would remember that, the ember, and "the lit town after all that dark".
At the fork it took the wrong arm: "bigger, straight ahead, headroom". A still has no sound, and the sound is that arm's sign.
The strung rope reassured it, where it should warn: pieces of a raft hang in it since. Called false: hands without fingers, the raft's break like cut paper, one brown throughout. The first two are mended; it has not looked again.

## Weak still

- **Nobody has heard it.** The sounds are sums made in the page (`heard.js`). The dark by ear (brief 320) is not in it, and the fall's roar is the river's most important sign.
- The stone has brief 332's patterns, not its rock: its beds as ledges in the shape itself, its worn holds and its mud are not in here.
- The dark block with a lamp on it, at the right of the lake, is the hollow's own: the rock of its fall, with the smithy on top. From here nobody can tell.
- Foam still lies in patches along the stream more than it turns in the eddies behind stones.
- Rock is drawn out along the narrow tunnels, columns are too even, the town's hung houses stand in copied rows from far.
- Two hands that work look stiff. On a phone one thumb goes and a held finger works both hands; tried on no phone.

## For the user to decide

1. The river falls four metres, and the hall's lake lies at the sea's height. *My answer: a tide. The sea stands four metres over the lake at high water, and the river runs only then; at low water the cove is still. Else the lake lies under the sea and the water gate needs a lock.*
2. The mast is lost to whoever leaves it up. Is it lost for good? *Mine: yes, the town has spars to trade.*
3. Over the fall the raft is lost. *Mine: right, and the town gives work for logs; but a ship's crew should be warned at the cove by the wreck's twin.*
4. Does the lamp go out for everybody? *Mine: as it is, only if nobody holds it high.*
