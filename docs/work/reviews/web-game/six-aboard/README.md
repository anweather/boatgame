# Six on one raft (brief 714)

**Six people can get on one raft in the web game, and the seventh reads "The raft is full: it carries six."** Seven unseen browsers played it. No person and no real phone has tried it. The main game stays at four.

![Six on deck, seen by whoever steers](from-the-oar-wide.jpg)

![Six on deck, seen from another raft](from-a-second-raft-wide.jpg)

## What is not right, worst first

1. **The one-menu version (713) is not in it.** It was not READY when I ended. The two change the same lines in six files, so joining them needs a hand and a new run of the scenes.
2. **On a calm sail four of the six have little to do.** See the list below.
3. **Rar counts as one of the six.** With him aboard, five people fit. If the raft is full he does not come along.
4. **A page that stands still for some four seconds loses its place**, as before. Somebody else may then get on. When the page is heard again there are seven for about three seconds, then the last to come is in the water. I saw such a stall once here, while this machine was busy.
5. **The first squall throws everybody into the water who has no hand on oar or rope.** With six that can be four swimmers and not two. Each can climb out or be pulled out, but I have not played that with six.
6. **From the bow the crew stands close**, and on an upright phone one sees two or three of them at once.
7. A page from before this version still thinks four. For the minutes in which old and new pages play together, the old one may refuse to get on earlier.

## What you asked for

| | |
|---|---|
| **1. Six, not seven** | It was as you thought: the game counted only the others, so a fifth got on while it said four. There is one number now, everybody aboard with oneself, and every way aboard asks it: stepping on, the touch, climbing out, being pulled out, joining at sea, coming back |
| **Two at once for the last place** | One gets it, the same on all seven screens; played three times in each run. The other is put back ashore, or in the water if they came from there, and is told |
| **Coming back to a full raft** | One is on land where one last stood, and is told there was no room. Before, it said the friends were out of reach |
| **2. Room for six** | Whoever comes aboard gets a free place, first those that leave the steerer's view open. Whoever stands still makes room, also for the oar. One can squeeze past anybody, even someone who does not move |
| **Rough water** | In almost twice the usual wind and swell the deck's edge stays out of the water with six as with four |
| **3. Something to do** | No new job, see below |
| **4. Sailing, frames, bytes** | below |
| **5. Tests** | below |

![The seventh](the-seventh.jpg)

## What each of six can do today

| Who | What |
|---|---|
| 1 | the oar |
| 2 | the rope of the sail |
| 3 | at the mast: takes the sail down before a squall and up again, a few moments a trip |
| 3 to 6 | point and call; pull in what drifts by, throw it and catch it; pull out whoever fell in |

So in calm weather four of six stand idle but for pointing, and for what drifts by now and then. Leaning out as weight is no job: with everybody on one side she tips by 4 to 6 degrees and goes no faster.

**The best idea, not built:** when the sail is down, two row, one on each side, and she goes faster when both pull together. It uses the touch there is. It is not cheap: today only one person's strokes are counted, and there is one place to row from. (Two could sit in that place at once; now the second reads "The oars are taken.")

## In numbers

| | with four | with six |
|---|---|---|
| Speed in the usual wind | 3.5 m/s | 3.3 m/s |
| Speed in almost twice the wind | 6.3 m/s | 6.3 m/s |
| Deck above the sea | 31 cm | 29 cm |
| The page's own work a frame, on the phone's setting | 4.9 ms | 5.3 ms |
| The same, this machine slowed four times | 20 ms | 22 ms |
| From the server to each of 16 players, that many of them on one raft | 19.7 KB/s | 21.4 KB/s |

What a real phone's graphics chip needs for two more people is not measured. This machine draws in software.

## What was run

| | |
|---|---|
| Tests | the walk 204, the crossing 74, the site, the phone and the pipeline 87, the room and the people 179, the crossing over the real room 2: all pass. 153 of the walk's and one of the room's are left out on this machine |
| **One hang** | in the last run the room's night test stood still for eight minutes, and I ended it. Before and after it passed, each time within 20 seconds. I changed nothing on the server. I thought of midnight, set the clock to just before it four times, and it passed. **Cause not found** |
| Scenes against the real images | all 17 yes, each at the first try. In the run before, two failed. `sea` still asked for the old four. In my own scene the swimmer was beside the wrong raft. Both scenes are put right. After the good run only tests, words and pictures changed |
| Lint | no errors |
| The live version's mended checks (c69451888) | merged |
| Not run | the workflow on GitHub, `try-older`, and the older scenes outside the pipeline. No shader was touched, nor anything under `unity/` |

`tools/web-game/site/try-six.mjs` is the new scene, the seventeenth of the pipeline; `six-seen.mjs` took these pictures; the rule is `tools/walk-sail/Rules/Places.cs` with `places.test.mjs`.

## More pictures

| From the oar | From the bow | From another raft |
|---|---|---|
| ![](from-the-oar-phone.jpg) | ![](from-the-bow-phone.jpg) | ![](from-a-second-raft-phone.jpg) |

![From the bow](from-the-bow-wide.jpg)

## What comes next

1. Join it with the one menu (713), then play all scenes once more.
2. An evening with five or six real people, some on phones: is it too crowded, and who gets bored?
3. If they do get bored: two at the oars.
