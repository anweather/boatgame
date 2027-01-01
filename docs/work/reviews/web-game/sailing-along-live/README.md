# Sailing along, joined onto the web game as it goes live (brief 721)

**Six fit on one raft, and each of the four who neither steer nor hold the sail now has a place and a thing to do there.** The one menu, the long jokes and the mends for slow phones are all still in it.
No person, no real phone and no real mind has tried it: it was played by hidden browsers.

![Six phones on one raft. Above, under sail: the oar, the sail, and four at the bow and by the mast. Below, the mast gone: two row](six-phones.jpg)

## What is not right, worst first

1. **GitHub's own run is not tried.** On two cores here its steps add up to some 31 minutes: 6 to make the site, 8 for the tests, 17 for the scenes. On GitHub's slower cores it will be more; slowed as below the scenes alone took 33 to 39 minutes. So 50 should do, but I have not seen it.
2. **For the two who stand by the mast the thing to do is thin:** "show what you see" points at whatever is in the middle of their picture. They get it when both seats at the bow are taken. Whether that is enough on a calm sea, only people can say.
3. **Somebody tall may stand close before whoever steers or rows**, and cover much of an upright phone. No button lies on a face, but the view is narrow.
4. **A page that needs over nine seconds to reach the server** says "Couldn't reach your world" and asks for one more touch. The live version does the same; I met it once, with six pages loading on two slowed cores, and left it.
5. The new words ("show what you see", and "Two people are already rowing. You can row when one of them stops.") were shown to nobody.
6. What 706 and 717 name as not right, and is not above, still is: the reefs are the web game's own, "look!" does not say whether to go there or keep away, and the scenes outside the pipeline still wait for fixed times.

## 1. Where the two met

| | How it is now |
|---|---|
| **Places** | Two seats at the bow and four places by the mast, so that there is always one free. Whoever comes aboard goes to the bow, or to the mast if the bow is taken. Two who sit down in one place at the same moment part again, and only one of them moves |
| **Something to do** | At the bow: look ahead, show the others a reef or a gust, go to the mast or take the sail if nobody has it. By the mast: the same, and "show what you see" when there is nowhere else to go |
| **Rowing** | 714 let one row, 706 two. Now two may, and the third reads why not and is not offered the oars |
| **The first squall** | Whoever has a place holds on. 714's list had four of six thrown into the water |
| **Who did it** | "Ann took the sail down" names the one who did. With more than two aboard it could have named anybody |
| **What a person may say** | `Short` and `Long` in `minds/deeds.js` stay the only limits; 706's list of foul words and the words one brings along go through the same gate |
| **The words** | all in the menu's own file. Where it said "show your friend" it says "show the others" |

## 2. 717's table, line by line

I looked for each line that 717 and 715 had added to the page. All are there as they were, or joined with 706's change to the same line. One rule is replaced: "one rows" became "two row".

| 717's mend | Here |
|---|---|
| A quick tap counts on a page that stood still | kept. 706's resting finger, which points, would have spoilt it: a page that stood still took a quick tap for a resting one. It goes by the finger's own time now |
| Walking by a tap arrives | kept, on every such walk |
| Stepping on, one is on the friend's raft | kept |
| The raft waits for a friend who is silent | kept |
| The rope stays in the hand | kept |
| No place aboard: at the rope behind her | kept, and the oars are let go first |
| The last to come has the last turn | kept |
| No error when one leaves a place early | kept |

These are read in the code; the scenes ask the tap, the walk, the rope and the last place too.

## 3. Found and mended

- **A rower who rested did not count as rowing**, so a third could sit down on them.
- **Two rowers were no faster than one** when the page that sails the raft was neither of theirs.
- **Signs could lie over a face** with six aboard. They go above it now, or below.
- **"Go back for them" had you stand up again after 0.7 seconds** if the beach was near and no thumb was on the oars yet. The live version does this too. Now there are six seconds more.

## 4. What was run

| | |
|---|---|
| Tests | the walk 204, the crossing 119, the site, the phone and the pipeline 107, the room and the people 190, the crossing over the real room 2: all pass. 153 of the walk's and one of the room's are left out on this machine, as before |
| Lint | no errors |
| **The scenes, slowed as in 717** | three rounds in a row, 78 of 78 at the first try, 33 to 39 minutes each. Three rounds before them were not clean, see below |
| At full speed on two cores | all 26 at the first try, 17 minutes |
| **A world from the live version** (0f5caf8e7) | found again at the same spot, a world of one's own and the shared one |
| **A page of it left open while the server changes** | finds the new server by itself, stands where it stood, and sees a friend with the new page |
| No key, server's name or address | looked for in all that changed: none |

**The pipeline has 26 scenes now**, eight more than before. From 706: `tied`, `evening`, `asleep`, `calls`, `waits`, `along`, `oars`. New: `things`, the six phones of the picture, which measures that nobody stands in another and no button lies on a face or on another button. They wait for what they ask. The workflow's limit is 50 minutes now, before 40.

What was wrong in the first rounds was the scene each time:

| | |
|---|---|
| `tied` | said no to a raft that was tied, but lay further off than the scene allowed. It allows as far as her line is long |
| `oars` | measured for so long that the raft was at the shore before it asked |
| `back` | passed, but once tapped the wrong sign and waited six minutes, and did not say so. It looks to the mast first and asks whether the sail is up. This came after two of the three clean rounds, so I ran it alone three more times slowed and once at full speed: all yes, each at the first try |
| `things` | let phones load two at a time, and one met the nine seconds above. They come one by one |

The images were built here with the server's packages already in their base, since a container cannot reach the net from this machine. The Dockerfiles are unchanged. After the images only scenes, words about them and the workflow's limit changed.

## What comes next

1. Your yes, then this goes onto `release/web-game`, and GitHub plays it.
2. An evening with five or six people: is there enough to do by the mast?
