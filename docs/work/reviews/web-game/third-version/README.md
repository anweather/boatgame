# The web game's next version, all in one (brief 663)

**Rar and the Smoking Mountain are in one game.** Ask him what smokes out there, point at it, and he steers the raft to it in under four minutes, lands her, and works the bellows while you blow a float of glass. It hangs there in both your colours.
Everybody goes by written rules; no key was used, and the container gets none.
**No person and no real phone has tried it.** Everything below was a program with a phone's picture and touches.

![The first screen; the mountain from the broken raft; Rar at the other end of the mast; Rar told of the mountain; Rar at the oar; the red lamp on the mole; the town at dusk with a second player; ashore in the caps](evening.jpg)

## What was joined

- **651** (people with minds) and **659** (the mountain), 659 at the commit that says READY. The pipeline's version, health and images stay as they were.
- **One list of places:** the mountain is an entry in `minds/places.json`. Rar can wish for it, point at it, go there, speak when it stands before him, and find home again. The people's own rules no longer know the caps by name.
- **At the mountain he takes the bellows** when you take a pipe, so the thing for two works for one player with him.

## The evening, played by hand

From the first screen with nothing skipped: the raft built, the crossing, the squall, rowed ashore, Rar, the mast carried, and out to the mountain with Rar at the oar. Eight faults came to light; all are mended:

| What happened | Since |
|---|---|
| **Rar never really steered.** He sat at the oar, but the wind did it all; towards the caps nobody could tell | 651 |
| **"To the raft" led off the end of the dock into the water** when one had come ashore on the beach | 651 |
| **The raft got no new mast** if one met Rar before a villager had raised a hand, so nobody could sail on | 651 |
| Going to the red lamp beside the raft, one was taken aboard her | 659 |
| Rar offered the question again that he had just answered, and said "Point, and I go" with nothing to point with | 651 and here |
| He said one line twice at sea, and pointed at the caps on the way to the mountain | 651 |
| He walked off the mole on his way to the bellows | here |
| The server's image could not be built: the people's files were not laid beside it | joining |

**Not played by hand:** the walk through the caps, the way home from the mountain, and the evening with a second player. My tool for two phones kept stopping. Scenes with two browsers played those parts instead: they sail to the mountain, land, blow glass together and hang it; they sail to the caps, hang lanterns, and come back.

## The landing for two

**The minds do not make it worse.** Played in turn on the same machine: today's version failed 3 of 6, this one 1 of 6, and it passed both times in the pipeline. Two different things fail:

- **"The friend rows her" (twice, both in today's version).** In the one I looked at, the village had come late and the raft was already in the shallows with both off her, so there was nothing to row. That is the scene's timing.
- **The tap that gets a swimmer out (once in each version).** Cause not found; it may be a real fault.

It is still played, and tried twice as before.

## What was run

| | |
|---|---|
| Tests | walk 144, crossing 45, site, phone and pipeline 52, room and minds 95, crossing over the real room 2: all pass. 206 of the walk's are left out by themselves, as before |
| One of them failed once, then passed twice | "two on one raft over a bad line": the test gave the browser 100 ms to stop its clock, now 500. The game was not at fault |
| Lint | no errors |
| The two images | built, they stand, two players meet |
| The pipeline's ten scenes against them | all yes at the first try |
| The minds' ten scenes, the mountain's four | all yes. One of them (`mountain`) had failed twice: the scene began to talk before Rar's figure stood aboard; it waits now, and passed twice since |
| The caps' four | all yes, before 659's last commits came in |
| The site made in a fresh clone | yes, at the first part's commit |

The minds' own tests were not in the pipeline; they are now. Two scenes are new: `beached` and `mountain` in `try-minds.mjs`. No shader was changed or added here; 659 had all 27 drawn by Direct3D 11. Nothing under `unity/` was touched.

## A phone's numbers

| Two runs each, old and new in turn | today | this version |
|---|---|---|
| Begin, until one can move, 10 Mbit/s | 1.7 and 1.8 s | 1.7 and 1.8 s |
| Begin, 3 Mbit/s | 3.7 and 3.7 s | 3.7 and 3.7 s |
| Join, 3 Mbit/s | 4.3 and 4.3 s | 4.4 and 4.4 s |
| Sent until then | 0.87 MB | 0.88 MB |
| The page's memory: cay, home, caps, mountain | 7, 12, 29 MB | 8, 14, 30, 38 MB |

Draws are the same at the three old places; triangles are up to 5% more at the caps. The slowest twentieth of the script's turns went from 2.2 to 2.6 ms at home. These were measured before 659's last commits.
**Frames on a phone are not measured:** this machine has no graphics card, and `count.mjs` would not run here.

## What is not right, worst first

1. **No person, no real phone, no sound tried.**
2. **The tap that gets a swimmer out** fails now and then (above).
3. **The first screen says that what one types may go to a company.** Without a key nothing does. It stands as 651 has it.
4. **The install that updates itself passes no key on.** That is as asked; but 651's `.env` lines turn minds on only in the install by hand. For the other, `server/live/compose.yaml` needs the same lines.
5. **Rar is in one's own page alone,** and steps back when a friend comes, so two players sail to the mountain without him.
6. **Signs lead straight on:** behind the third hut one can get stuck in a nook, and only the way one came leads out. Older than this work.
7. **While carrying the mast on the first beach** the sign can sit just past the picture's edge. Older too.

## What comes next

1. The user's own evening on a phone: ask Rar about the smoke.
2. The minds' and the mountain's scenes in the pipeline, about three minutes more a run. I left them out so that nothing new could hold up this version.
3. The swimmer's tap.
4. Rar seen by both when a friend is there.
