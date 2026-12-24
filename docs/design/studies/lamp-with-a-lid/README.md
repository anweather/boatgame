# A lamp with a lid (brief 331)

Two boats at night, a kilometre apart, and a lamp in each with a lid on it: lifted and dropped, it is a word. Behind `-a-lamp-with-a-lid`, off, and not on `-all-new`'s list.
Try it with a friend: the page on the branch `pages/lamp` (`tools/lamp-page/`). **No running game has shown it yet:** it compiles as Unity compiles it, its rules are tested, and nobody has held it in Unity.

| | |
|---|---|
| ![the lamp open](pictures/out.jpg) open: one's own light, few stars | ![shut](pictures/shut.jpg) shut: the stars, and their lamp a kilometre off, the bright point on the horizon |
| ![the hand on the lid](pictures/hand.jpg) the other hand on the lid | ![at 60 m](pictures/near.jpg) theirs at 60 m |

## How it is used

- One hand holds it, up in front. The other, empty and closed on nothing else, goes on the lid. No new button.
- **Looking out,** the lid is turned over for as long as the hand is closed: a flash from a shut lamp, a gap in an open one. **Looking at the lamp,** it stays as it is put.
- Let go of at a mast it hangs there, 1.75 m up; on a deck or on the ground it stands. It burns on by itself.
- Rain does not reach the flame. Water puts it out; the village's fire, a burning torch or another open lamp lights it again.
- **Where from:** two stand on the low piles at home's dock head, open at night, shut by day, and are taken as the torches are. That is the first evening ashore at home.

## How far

By the game's own air (`Air.Seen`), a flame of 2 candles behind its horn, and what an eye on watch needs in the dark (0.2 millionths of a lux, the seamen's figure). Both numbers of the lamp and the eye are mine, not the game's.

| The night | Seen to | with a full moon | with one's own lamp open |
|---|---|---|---|
| clear and dry | 3,080 m | 1,800 m | 1,560 m |
| clear and damp | 2,920 m | 1,740 m | 1,520 m |
| under dark cloud | 1,030 m | 850 m | 800 m |
| in rain | 950 m | 790 m | 750 m |
| a storm | 780 m | 660 m | 630 m |
| fog one sees 300 m in | 320 m | 290 m | 280 m |

By day it is gone at 45 m.

**The world's curve is not what ends it, the seas are.** From raft to raft at 2 km the line between eye and flame runs 1.46 m over the still sea at its lowest; at 3 km 1.17 m. Seas higher than that hide it between them, and it comes and goes.
Hung on the mast it gains 0.3 m at either distance. From a mast it is therefore seen no farther on a calm night, only more steadily in a swell.

**A point or nothing:** 1.6 to 2.8 pixels at a picture 1,080 high, whatever the distance past 25 m; at its limit it is there at 0.7 of its brightness, then not at all.

## True to a tenth of a second

Each turn of the lid is sent with the moment it was made, and shown a quarter of a second after that moment. A message that comes later moves what follows with it and never shortens a wink.

- In the core, over a wire that holds each message up by 40 to 220 ms: out by 19 ms at most, at 60 pictures a second.
- Between two pages, with a tenth of the states lost and each up to 100 ms late: out by 12 ms at most.
- Not measured: two games over the net.

**What it costs to send:** 8 bytes a turn, and the network's own wrapping, only while a lid moves: under 100 bytes a second at four turns a second, by reckoning and not measured. The host's list of things is told of the lid once, two seconds after it comes to rest. The page sends some 200 bytes fifteen times a second, its raft's place included.

## Two who could only wink

Two agents, told nothing but the aim, each on a page of its own, joined only by what the pages send. They saw the winks as times in words, not by eye. **They met under the two hills after 12 steps, 5 minutes 11 seconds of night,** 20 m apart ([round-1.txt](round-1.txt)).

| Sign | What it came to mean | How |
|---|---|---|
| two short | I am here | both sent it first, neither having seen the other's |
| two long | the two hills | one meant it by the count; the other had just proposed the rock with one long, dropped it and sent the two back |
| the same again | yes, still | sent at every stop |
| the lamp left open while rowing | watch where I go | the bearing crept toward the hills, and that is what convinced |
| open, and still | I am there, come to me | never agreed on, only understood |

- **What nearly went wrong:** two proposals crossed. One gave way; had both, they would have swapped signs. "The hills" did not say which side, and each waited on its own.
- **What they missed:** a way to point, a way to tell whether a far light is coming nearer, and a "yes" that is not the same word again.
- **Its weakness:** one round, by two of the same model, and a place that has two of something. A sea with nothing to count is the harder trial.

## People

- **At home** somebody hangs one by the house nearest the dock: lit once it is dark while any of the crew is more than 250 m away, and for a minute after the last is in (`LampForTheLate`).
- **In the near village** somebody by the landing answers three short winks with three, whether of light or of dark. Anything else gets nothing (`WinkAnswer`). Nobody says so.
- **One sentence from an old one**, for the curator to put in or leave: *"We had a lamp each, with lids. What we said with them is nobody's business."* It is in the game (the curator, 2026-12-24): Isako of the near village says it, once, of an evening, only with the switch on.

## Shut

The stars and the reef come back, as they do away from a fire (the lamp takes the last of the three torches' places in `FireLights`). An open one is seen by animals 1.6 times as far off at night, so with it shut one comes nearer. Nothing in the game hunts by light yet, so hiding is only from friends.

## For the builder with Unity, in this order

1. Take one off the dock's pile (`-a-lamp-with-a-lid`), at night. Does it sit in the hand, does the lid clear the holding hand, does the free hand reach the lid's handle? `LidLamps.Carried` is a guess from the page.
2. Close the empty hand looking out, then looking down at the lamp. It must not raise a greeting, take a line, or fight with a grip on the boat.
3. The point at 100 m, 1 km and 2.5 km, on a dark sea: `LidLampsFar` uses the cities' far lights' shader with sizes it was not made for (`BrightPoint`). It must not grow, and the hills must hide it.
4. Two players at 1 km: three winks, filmed on both machines. There is no `make/net.mjs` mode for it.
5. The two lamps of the people: each hangs 0.42 m under a lamp the house already has, which may be in the air. A real window is wanted.
6. Hung on the raft's mast; then a save and a load, and the lid as it was.

A lamp in a save loaded without the switch is there and burns, but its lid does not move.

## For the user

1. May one wink a lamp that hangs on the mast? *Mine: yes, later; today one takes it down first.*
2. Are two on the dock right, or should somebody give them? *Mine: they stand there; a gift would explain them.*
3. Should the shade throw its light one way, so that one can point? *Mine: no. Not being able to is what made the two find their signs.*

## Proved, and not

- All 68 assemblies compile as Unity compiles them; no shader was touched. The lamp's 16 tests, those of the things it touches (saves, switches, the animals, the hands' places) and the page's own pass; the lint ends "no errors". The whole core was not run.
- `tools/crossing/crossing.test.mjs` fails over ten files that no longer run in the browser (`Boats/PegPlan`, `Sound/HumRoom` and eight more). None is the lamp's, and the same ten fail on `stack/1224-next` without it.
- Brief 325's branch (`feature/nights-one-can-play`) was not pushed when this was made, so the raft's own lamp there and this one do not know of each other.
