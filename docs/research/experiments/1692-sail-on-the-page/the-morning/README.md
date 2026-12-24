# The first ten minutes, played in a browser (#1692, brief 238)

Rowing, the sail and the squall's signs were changed after this: `../second-morning/README.md`.

**The question.** Can the game's beginning be played by anybody with a link, and does somebody who is told nothing understand it?

**The answer.** Yes, and mostly. It runs from the link, from lying under the palm to a hand raised on the dock, in seven to nine minutes. Told nothing,
the last stranger at a computer played it to its end without help. Everybody guessed "mend the raft, go to the smoke" within the first minute. The last one on a phone mended her, sailed and landed, and was then held in
the rowing seat by a fault of mine, mended since but not tried again by a stranger. **What is not understood is the squall:** of the four who lost the mast nobody saw
the dark water come. The agents hear nothing, so the creak was lost on them; a person may do better.

![Waking, the first log, the gap, the mast's place, the raft whole, the dark water behind, the mast down, the oars, the hand on the dock](the-morning.jpg)

## What one lives through

| Minute | |
|---|---|
| 0 | On one's back under the palm at seven in the morning. The first step gets one up, facing the raft and the smoke |
| ½ to 1½ | A log on the weed line, another further off: a mouse button held (on a phone one touch) and it is in one's arms, across the picture's foot. The gap shows a pale log; a plus where it would go in. Let go, and it is lashed |
| 1½ to 2½ | The mast with her cloth, by the wreck. Before the logs it finds no place and floats beside her. After them its pale shape stands on her; let go, and she rises with her sail |
| 2½ | Aboard, the steering oar and the sheet; the signs show how far over each is. It is about ten o'clock |
| to 7 | Sailing for the smoke, the sun going over |
| 7 to 8 | 120 m from the dock the water goes dark behind and the mast creaks; eight seconds later the squall takes the mast. Whoever holds nothing is in the sea |
| 8 to 9 | The oars, shown at the picture's edge. She touches sand or dock and one stands up |
| 9 | Low sun. Somebody on the dock raises an open hand and holds it until one is raised back. "It takes everybody's first mast." |

## Where the strangers stood still

Eight agents, one at a time, told only "you have woken up"; time stood still while they thought, so a person has it harder there, and easier
with real hands. Two saw it as the game is now (`#was`), the rest with the mends as they came. Times are of play, not of thought.

| | Both logs in | Mast stands | Got to | Lost most on |
|---|---|---|---|---|
| **1** computer, as the game is | 1:57 | 2:21 | ashore, 8:54 | no mark for the oars after the mast: nearly 2 minutes |
| **2** phone, as the game is | 1:57 | never | the water beside her | could not see the log in their hands; did not see the second gap; let go a step too far off |
| **3** computer, mended once | 2:19 | 2:22 | at sea, gave up by count | a click for a hold; a whole oar on the sand that no hand can take |
| **4** phone, mended once | never | never | the water | holding, turning and walking with two thumbs; the last gap taken for the mast's place |
| **5** phone, mended twice | 1:28 | never | the water | my own mistake: the mast's ghost looked like a mast, so they tried to board |
| **6** phone, mended thrice | 4:15 | 4:33 | the village's sand, 8:50 | the hatched gap taken for a net; could not get up from the oars |
| **7** computer, as it is now | 0:57 | 1:53 | the end: dock 6:08, hand raised back 7:11 | took the flagpole for the mast; about 4 tries to let go of the oars |
| **8** phone, as it is now but for the last two mends | 1:06 | 1:52 | the village's sand, about 7:30 | 38 s aboard before the steering oar: its sign did nothing when pressed; could not get up from the oars |

The watcher's own count (over 20 s without a step or anything new) found little: strangers do not stand still, they try wrong things. Read the
times between two firsts instead.

## What was mended, and what each mend cost to find

- **The mouse with one button down** (first-ten-minutes.md's first proposal) works for the picture, but one still clicked. It has an arrow and a bar under it now.
- **On a phone nobody can hold a log, turn and walk with two thumbs.** One touch takes it, it stays, a touch on the lit place puts it in. This leaves the game's rule that a hand is held; on the computer it is held.
- **The thing carried is seen**, at the picture's foot, not under one's chin.
- **What is missing is drawn where it goes**, pale. Rows of rings said "something", never what. It took three tries: solid (taken for the mast), hatched (taken for a net), a pale shape.
- **A log goes in from two steps farther,** the mast from as far.
- **A small ring from 14 m** on what can be taken: everybody tried the chest, the planks and the coil first.
- **The oar on the beach is a broken one now,** half in the sand: the first four strangers lost 5 to 10 tries each on it.
- **The steering oar's sign has its middle and where it lies;** the oars are pointed to when the mast is gone; one stands up when she touches; the fallen sail gathers.
- **The steering oar's sign can be pressed** from anywhere aboard. It was drawn like a button, and worked only for whoever stood by the oar. Found by stranger 8, tried by hand since.
- **One stands up wherever she lands at the village.** Before, only within 80 m of the dock: strangers 6 and 8 sat fast on the sand, the second of them 86 m off. Tried by hand since, 94 m off.
- **The hand on the dock** (second proposal) and **the line about the squall** (third): one stranger got that far. They took the hand for a high five, raised theirs at the second
  try, and said the line made the broken mast "funny instead of my failure". The third proposal does its work; the second is seen but once.

## What is the game's own code, and what is the page's

| The game's, asked by both | The page's own |
|---|---|
| `RaftBuilding`: which log goes where, the mast last (cut from `Castaway`) | the fall of a dropped log (Unity's physics in the game) |
| `PartInHands`: what a hand finds, how it is carried (cut from `LooseThings`) | the signs, ghosts and sounds as drawn; the light by the hour, from the walk's own three |
| `CastawayPlaces.Lays`: from where it goes in | one touch instead of a hold on a phone |
| `StartingWind`, `WeatherHereNow.SquallOf`, `BoatStep`'s strain: when it comes, the dark band, the mast | the last word: a mast that still stands 3 s in goes too |
| `Oars`, `SailorSums` (thrown into the sea) | the fallen cloth gathered |
| `HandFirst`: who raises a hand, and until when | the line said, the strip at `#watched` |

**In the game now, off until asked:** `-hand-shown` (the mouse in the ring, carried where one sees it, from farther, what is missing stays marked),
`-hand-first` (the hand; needs `-talk` and `-people`), `-helm-shown` (how far over the oar is; the oars pointed to). All three are in `-all-new`.
One more line in the village about a lost sail. Compiled as Unity would; **not seen in Unity**. Not in the game yet: the pale shapes, the small ring from afar,
the gathered cloth, standing up when she touches.

## Found on the way, for the game

- **One crossing in nine keeps its mast** with the sail up (8 of 75, by heading and sheet, on the page's half-as-frequent steps). The glossary says it breaks if the sail is up. Worth a look in `QuickRun`.
- The page begins with four logs laid, as the brief says; the game with two (`Castaway.AtStart`), so there one fetches four.
- **Nobody sees the squall coming.** It comes from behind, and one looks ahead at the smoke. Something of it should be ahead or on the raft: the sail, the light, the birds. The game has the same squall.
- **The sail hides the smoke** for much of the crossing: both last strangers named it, one as the thing they would change. The same raft is in the game.
- The chest is still a promise that is not kept: open it, or shut it for good.

## Numbers

Until one can move: 2.5 to 3.6 s over 10 Mbit/s, against 3.2 to 3.3 s for the page online. The raft's sums 3.3 ms a frame slowed four times (3.4 before).
Drawn for a phone: at most 99,000 triangles and 63 draws on the way in, 80,000 on the beach. The squall's dark water is a second shader, made when she leaves the beach and used only while it blows.
All drawn in software: how fast a phone's chip is, is not known.

## To put it online

It was not published. The page online (`pages/walk`, 9617f7b39) has the towns' paint now, made from `feature/walk-page-painted`, which this branch does not hold:
**laid as it is, this branch would take the paint away.** So merge that branch with this one first. One conflict, in `tools/walk-page/Maker/Maker.csproj`: take the painted branch's lines, they hold both.
Then `git fetch origin pages/walk:refs/remotes/origin/pages/walk` and `node tools/walk-sail/make.mjs`. Tried in a copy that was not pushed: the crossing's tests pass, the
painted village, the squall and the oars run together without an error, and against the page online there are

- **7 new:** `beachseen.js`, `begins.js`, `begins.json`, `day.js`, `morning.js`, `ring.js`, `watched.js`
- **10 changed:** `crew.js`, `main.js`, `page.css`, `raft.js`, `raft.json`, `sails.js`, `voyage.js`, `water.js`, `worker.js`, `the-cay/0.json`

Nothing goes away.

## What a person should be watched at first

1. **A phone, upright, a person who sails no games.** `#the-cay,watched`. Do they touch the log, and do they know that they carry it?
2. **The last 120 m.** Do they look back at the dark water, or is the mast simply gone? None of four strangers saw it; one blamed a reef.
3. **The dock.** Do they raise a hand back without being told, and does it feel like being greeted?
4. **Two friends.** Each has their own beach; whoever is first aboard sails, and the other steps on. Two browsers driven by a script did the first half: the second joined the raft, and the mast broke for both. Nobody has played it so.
