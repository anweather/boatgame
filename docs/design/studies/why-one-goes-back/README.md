# Why one goes back to the three cities

Brief 417, 24 December 2026. **You carry something there, it stays, and next time you see it from the sea.**
**But the story itself never brings a crew to the mountain twice** (section 5): whoever goes back does it because they want to. Each city lacks one thing the others or home have. There is no list and no button:
a place stands empty, and one lays the thing down.

**Not seen in Unity yet.** The rules are tested, every line compiles as Unity compiles it, and the pictures are drawn by the game's own shaders and shapes on the picture benches. The wind, the hands
and the lost strongbox (sections 2 to 4) came with the curator's second round, and nobody has seen them move.

## 1. Six things a player's hands do

| | |
|---|---|
| ![Two fish at the empty hooks](1-two-fish.jpg) **1. Two fish.** Where the basket comes up on the mountain hang eight empty hooks. One fish in each hand is enough. | ![The blue kite over home's dock](2-tomorrows-wind.jpg) **2. Tomorrow's wind.** The kite they give for it. Lay the reel on your own dock: it flies in the wind that will blow there tomorrow. |
| ![A log at the cave city's quay](3-one-log.jpg) **3. One log.** No tree grows in the cave. Two carry it in from the raft. They get a lamp with a lid. | ![A coconut over an empty box](4-a-nut.jpg) **4. One nut.** A box of earth beside a lamp. A coconut from home sprouts after two days. |
| ![A lamp under a glass in the bell](5-one-flame.jpg) **5. One flame.** Carried down burning in the bell and set on a shell in the round of water. They put a glass over it and take it. | ![A hand on the bell's rim](6-a-hand-on-the-rim.jpg) **6. A hand on the rim.** After that, a flat hand on the rim is a question. A small lamp swims off towards a wreck. |

## 2. What stands there from then on

| | |
|---|---|
| ![The blue cloth from the air](7-the-cloth-from-the-air.jpg) Salt sets the mountain's blue. *Blue is for what you want back:* they hang it for the crew. Here in a fresh wind. | ![The bench on the Lip](8-the-bench-on-the-lip.jpg) One trunk, a bench on the Lip, a place for each of the crew; behind it the fire of the fishes' oil. |
| ![Palms in the cave city](9-two-months-later.jpg) The nut two months later. It grows while nobody is there. | ![The glass at the wall](10-from-then-on.jpg) The flame at the wall under the sea, the one warm light that does not swim. |

| City | Wants | Enough | What stands there | Seen from | They give |
|---|---|---|---|---|---|
| **Above the clouds** | fresh fish | 2 | fish on the hooks, eaten one in a day and a half; a fire of their oil on the Lip that burns on | **15 km** on a clear night | **the blue kite** |
| | salt, from the 2nd visit | 1 | a blue cloth, 15 m long, down from the Lip | about 2 km by day | |
| | a log, from the 4th | 1 | the bench | | |
| **In the cave** | logs | 1 | 1: a lamp on a post at the water gate. 2 to 5: a landing stage, seven planks a log. 6: a boat | **4.3 km** at night | **a lamp with a lid** |
| | a coconut, from the 2nd | 1 | a palm: knee high in a week, over your head in two months | | **a cake of salt**, for the mountain |
| | flax | never asked | blue flowers in a week | | |
| | cloth, from the 4th | 1 | one red cloth over the market | | |
| **Under the sea** | a burning lamp or torch | 1 | the flame under its glass | **2.5 km** at night, from over the bank | **what the sea has taken** |

- **The blue cloth moves.** With no air it hangs in folds; a wind leans it out and runs waves down it; one that blows at the rock presses it to the struts. Every day with a gale (17 m/s and more) while a crew is up there tears its hem, three times at most.
- **The fish last hung** swings on its hook for two seconds and its tail flips once.
- **They feed each other.** The cave's lamp is a flame for the sea; its salt goes up the mountain. Nobody says so.
- **Nothing useful is refused.** A log on the mountain is taken on the first visit too; only its empty place is shown later.
- **What is spoilt lies there:** fish older than an hour and a half of play, a lamp that went out in the water, wet salt.

### Seen from the sea, by night

Left a clear night, right a damp one; no moon, an eye 1.7 m over the water. The light is drawn as bright as the game reckons it. **The mountain, the hill and the bell's float are not in these pictures**, only their light.

| | |
|---|---|
| ![The oil fire from 12 km](11-the-oil-fire-from-the-sea.jpg) **The oil fire** from 12 km: seen to 15.2 km clear, 13.4 damp. | ![The gate's lamp from 2 km](12-the-gate-lamp-from-the-sea.jpg) **The lamp at the water gate** from 2 km: seen to 4.3 km clear, 4.1 damp. |
| ![The flame under the sea from 1.5 km](13-the-flame-from-the-sea.jpg) **The flame under the sea** from 1.5 km: seen to 2.6 km. | |

The first two are drawn in a strong wind (a two-metre sea), the flame in a fresh one: from a strong wind up the game shows no flame.
**The oil fire is easily taken for a star**: it is orange and a little larger, and the mountain under it will be black. **The flame lay too low:** as a point at the water's own level the crests would hide it from every raft. Now it stands as high as the seas it lights, and shows.

**The first lamp at the gate could not be seen from the sea at all.** In the cave's rock as this stack has it, the cove is shut on every side: from the open sea it shows from 0 degrees of 360, and no post in it helps.
Under the hill of `feature/a-mountain-with-a-cave` the same post shows over 51 degrees. A post at the shore's outer foot shows over **153** (bearings 69 to 219), and home's side, 180, is among them.
So the lamp moves there **when the hill comes in**: whoever merges that branch makes `HollowStand.UnderAHill` true. Until then it burns in the cove, for whoever is inside. The degrees were reckoned at 1 and 4 km, eyes 1.7 and 4.5 m up.

## 3. What each gift is for

- **The kite** asks the game's weather for the same place a day later; there is no chance in it. Under way on a raft it is wrong two times in three (its own study), at home always right.
  It hangs beside its reel when tomorrow is calm.
- **The lamp** is the one from *a lamp with a lid*: two boats talk by night.
- **The hand on the rim:** your own sunk ship first, else the nearest wreck within 30 km, one at a time until you have been there. A lamp stands over it at night, seen from 2.5 km. No mark on the chart.
- **Your own strongbox** hangs in the bell after a whole day, by morning, every coin in it.
  **Until now nothing in the game ever sank one.** Now, with the city under the sea switched on, a ship that has been full of water for twenty seconds on end loses hers, once, until she is bailed out. It lies where she lay, and comes back the second morning at the latest, if they know the crew. Without that switch nothing is lost, as before.

## 4. What a player sees of the ask

An empty hook, an empty dish, a box of bare earth, a shell on the water. Each city shows **one** on the first visit; the second from the second visit on; the third from the fourth.

**The first time, nobody says a word.** Come within 7 m of the place with the right thing in your hand, and whoever stands nearest turns to you and opens **both** hands. They stay open while you carry it there, and close when you lay it down or go.
At the towns' edges people still hold out one hand, as brief 415 has it. Under the sea nobody speaks; there it is a body in the pictures only.

Lay the thing within reach of its place and let go: half a second later it is theirs, with a knock. Two and a half seconds after that the gift lies beside it.

### The second and the fifth visit

Whoever stands nearest speaks when you come within 4.5 m: two lines a visit at most, 22 seconds apart, each once in a world. What they say is so, by the crew's own book: nothing is drawn by chance, and nothing is said that did not happen.

| Visit | On the mountain | In the cave | Under the sea |
|---|---|---|---|
| 1 | two open hands. After the fish: *Let her stand by your own door. Look up, sleep, look again.* | two open hands | two open hands |
| 2 | *You again. That knot was slack last time. Show me. It holds.* *We burn what was in your fish. Did it show, from the floor?* | *I heard you on the quay. The left foot is heavier.* *It has a leaf. The little ones whisper to it, so it's shy.* | two small lamps swim round the bell |
| 2, if nothing was laid down | *Eight hooks. I dust them. Breathe first.* | *That table was a ship, and it's all the ship we have. Sit. It's only soup.* | |
| 3 | *And the blue one? Early, isn't she. She can't help it.* | *One can sit under it now. So that's what they're for.* | three |
| 5 | *You didn't wait for a hand this time. Both feet. I saw.* | *Five knots on my cord for you. Sit, that chair's been yours since the third.* | five, and never more |
| you held the rope, or carried the old one | *You held her, the lot of you. She tells it shorter than it was.* | *You carried him out into the Light. He says you walk like a boat.* | |
| twenty days away | *That was a grey hour and a half. I'd begun to ask the cap.* | *We counted the lamps every night, and yours was always the one missing.* | |

All 25 lines are drafts, in `Goals/CityVisits`. A friend who is there alone is spoken to as well.

## 5. What it does to a whole voyage

The program that plays the story, a pair at an ordinary pace, worlds 1 to 4, sixteen voyages, nothing at fault.

| Mean of four worlds | Ends at | Nights | Sails of 20 minutes and more with nothing new | Their minutes |
|---|---|---|---|---|
| without the three cities | 24.9 h | 223 | 19 | 482 |
| each seen once, on its way | 26.0 | 211 | 15 | 387 |
| **with what this brief adds**, whenever a way passes one | **27.6** | 201 | 12 | **286** |
| the same, and setting out from home for the cave and the mountain again | 28.2 | 211 | 13 | 323 |

| World | without | once | with | on purpose |
|---|---|---|---|---|
| 1 | 24.6 h, 517 min | 25.1, 401 | 27.7, 355 | 28.8, 429 |
| 2 | 24.9, 515 | 26.8, 445 | 28.2, 252 | 28.2, 262 |
| 3 | 23.8, 546 | 24.1, 445 | 25.2, 305 | 25.2, 305 (no time left to set out) |
| 4 | 26.2, 348 | 27.8, 258 | 29.2, 232 | 30.6, 297 |

- **It costs an hour and a half and takes away a hundred dull minutes.** Most of that is the sea's doing: the crew takes all three loads of timber for the new home from the people under the sea instead of one.
- **How often one comes, in these voyages:** the mountain once, twice only on purpose. The cave twice, on the raft's ways (once in world 1). Under the sea three times.
- **So nobody hears a fifth visit's line before the story ends,** and nobody is asked for the log or the red cloth. They are for a crew that plays on.
- **Setting out on purpose** costs 0.6 of an hour more and brings some dull minutes back: the way there is a way one has sailed. What pulls a crew up again is the salt, and it only gets it on a second visit to the cave.
- One voyage a row, so half an hour more or less says little. What a deed takes in seconds is guessed. **No hour is counted for the kite or the lamp**, for nobody has measured one.

## 6. What is missing, plainly

- **Both hands need somebody there.** Only people who stand upright within 8.5 m of the place can open them; if all of them walk or carry just then, nobody does.
- **The kite under a roof** goes through it.
- **The cloth goes through the struts** when a gale presses it there: it bends, it does not wrap. It throws a shadow, but nothing can touch it.
- **Gales are counted only while a crew is at the mountain,** so a cloth nobody visits stays whole.
- **A wreck to be shown:** there are three kinds in the game today: your own ship, the raft's wreck on the small island, and the mast that lies half way on one crossing (`-somebody-knows`). After those the hand gets no answer.
- **How dear it is** is reckoned, not measured: 144 to 5,000 triangles a thing, laid anew only when something changes, but for the cloth: 558 corners a frame within 500 m, four times a second beyond. The kite and the cloth ask the weather every two seconds on a worker.

## 7. For the builder with Unity

One city a game, by its own switch: `-city-above-the-clouds`, `-city-in-the-cave`, `-city-under-the-sea` ([walk the three cities](../../../work/walk-the-three-cities.md)). Nothing else turns this on, and without them it costs nothing. The pause menu's Debug page then has *At my feet: Fish, SaltCake, Coconut, Timber, LidLamp, BlueKite*.

1. **On the mountain,** two fish at the hooks west of the lift's head. They must hang, and a reel must lie by the frame. Take it: does the kite stand over your hand and not in your face?
2. **At home,** lay the reel on the dock. Come back the next day at the same hour: the dock's pennant must point where the kite did.
3. **In the cave,** a log on the gate's quay at (98, -74) in the cave's own metres. Does the lamp that comes for it open and shut?
4. **Under the sea,** light a lamp at the village's fire, ride down with it. **It must still burn at the bottom.** Set it down in the middle of the bell. Then lay a flat hand on the wooden rim for a second.
5. **Leave and come back** (or let half a day pass away from there): somebody within 4.5 m must say a line.
6. **With a fish in your hand,** walk to the hooks from 10 m off: somebody must open both hands and say nothing. Stand on the Lip in a wind: does the cloth run, and is it lit on both sides?
7. **A second player** must see all of it, and all of it must be there after a save and a load.

Most likely wrong: a thing let go in the bell falls through the round of water before it is counted (`BroughtInPlay.Lying`, `stand.Moves`); the kit's looks are too bright under water (`BroughtShown`); the reel lies in the ground (`BroughtPlaces.GivesAt`).

## 8. For you to decide

The curator read these on 24 December and said yes to the whole. What stands here is what is built; 4 and 5 are not, for they change the story.

1. **Is two fish too cheap for tomorrow's wind?** *No: carrying two fresh fish up a mountain in an hour and a half is the price. The kite's own study had it given for two sheets saved from the wind; both can stand.*
2. **May the oil fire burn for ever after two fish?** *Yes: it is how one finds the place again.*
3. **Is red right for the cave?** *They lack colour and say so. It is the only red thing over the market.*
4. **Should the story itself send a crew up the mountain a second time?** *Yes, once: let the singer who comes home last ask to see it. Else the blue cloth is seen by few.*
5. **Should the third thing each city lacks be asked for on the third visit and not the fourth?** *Yes, if the story sends them; no crew comes four times in 28 hours.*
6. **Should the mountain's blue cloth be the crew's own sail colour instead?** *No: blue is their word for "come back".*

## Where it is

Rules `Goals/CityWants`, `CityBook`, `CityMarks`, `BroughtRound`, `SeaTook`, `Sky/KiteFlown`; places and shapes `Asks/BroughtPlaces`, `BroughtThings`; in play `City/Game/FarTowns/`. The pictures: `views.json` (kit bench), `hollow-views.json` (dark bench),
`night.txt` (sea bench),
`deep-flame.txt` and `deep-rim.txt` (deep bench, `BENCH_BROUGHT=<file>`). The voyages: `three-cities play <world> none|way|back|purpose`, some eight minutes each.

**For the curator:** `Sky/TomorrowsKite.cs` ran in the browser on its own branch and does not here: that branch taught its own turner, `develop` another, and the two were never joined. It is on `tools/crossing/cannot.txt` with that reason.
The curator's five points of 24 December are in sections 2 to 4: the lamp at the gate and two more from the sea, the cloth, the fish and the nut, both hands and no word, the strongbox.
The lint still shows the stack's own errors; of them only the count of changeable statics grew here (`world` by four, for the save and the network).
