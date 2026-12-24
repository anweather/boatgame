# Coins one can see, and a job from somebody's hand (#1563, #1567, `-trade`, `-talk`)

Behind `-trade`; the jobs from hands need `-talk` as well. Nobody has played it: no Unity was here. The code's guides are
`unity/Assets/Boat/Scripts/Asks/CLAUDE.md` and `Asks/Drawn/CLAUDE.md`. The pictures: `pictures/`, from `views.json`, by
`BENCH_PEOPLE=unity/Assets/Boat/People/Whole node tools/kit-bench/scenes.mjs docs/design/studies/1563-coins-and-a-hand/views.json <folder>`.

## How it goes in the hand

| To | Do this |
|---|---|
| see what you have | look down at the purse on your right hip, close an empty hand on it and keep it closed: it lies open in your palm |
| put it away | let go |
| put it in a chest | with the purse open, come near: the lid lifts. Look in and let go: all of it goes in |
| take from a chest | close an empty hand on the lid, then on the coins: a gold's worth, or all there is |
| give it to a friend | hold the purse open before them. They close an empty hand on your palm: a gold's worth, or all there is |
| pay at a stall | with the purse open, look at a price and let go: the thing lies beside the mat |
| give to a villager | with the purse open, look at them from within two metres and let go: a gold's worth, and they thank you |
| take a job | raise a hand to somebody. If they lack something they say what, and hold out its token: close the other hand on it, or walk off |
| do it | let the thing go before them, or on the small mat by their door |
| be paid | they hold the coins out: close a hand on them. If they were not there, raise a hand to them later |

Two or three people ask each day, fifteen of the village's grown people in turn, each for one of two things in their own words, and each pays with a line of
their own. Never a thing the board asks for that day. One of the day's jobs can always be done on the island. A torch pays 4, a coconut 3, a fish or flax 8, resin 12.

## Rounds on the bench

1. Nine bronze in one stack could not be counted; the purse was lost at two metres; a friend's palm was seen edge-on.
2. Coins in rows of five, side by side. The purse half as big again. The palm leans to whoever reads it: to your own eyes when you look down, to your friend's when
   you look at them.
3. The rows sank into the thumb's root: lifted. The token was upside down for the one it is held out to: turned.

Nine bronze can now be counted by day, by moonlight and by lamplight at 960x540. From two metres one sees that there are coins, and which metals; to count them, come a step nearer.

## For the builder with Unity, in this order

Start line: `-aboard -home-village-made -people -talk -raft-made -near-isle -trade`

1. `node tools/make/compile.mjs`, then a build. No scene part, no shader and no material changed.
2. The Debug page, "Fifty bronze from the village's chest". Look down: is the purse on your hip, clear of your arm? It was set on a standing body with the arm at its
   side; the game's own stance differs (`PurseThings.OwnAtHip`). Then sit, crouch and run.
3. Hold a hand on it. Does the hand reach the hip, does the palm come up flat with the coins on it and not through it, for both hands (`OpenPalm`, `OverPalm`)?
4. Under the shelter behind the fire: the chest. Lid, pour, take. In the ship's stern room, to port: the strongbox, in both of her dressings, under way.
5. Raise a hand to people until one asks. Can the token be taken with the other hand while they hold it? On a keyboard and on a pad.
6. Let the thing go before them; then another on the mat by the door. The pay, the line, the purse fuller.
7. Two players: a palm held out and closed on; both looking into one chest; a third joining late. Every `TRADE` line says the same coins in all, but for once when the near isle's stall first stands.
8. Listen: a run with 5 and with 300 coins, one coin, five, a pour, both lids.
9. The cost line `HandsAndPurses.LateUpdate`, with a friend beside you and a purse open among people.

## Left out, or not right

- Crouched on sand, looking at your hip and closing a hand still digs if the look misses the purse. Stand up.
- A villager does not put a hand out for a gift; they only thank you.
- A gift goes a hundred at a time, as every handful does. There is no way to give one coin.
- The ship cannot be lost in play yet, so the strongbox is never lost with her. The rule and its test are there.
- What nobody comes to earn stays in the villagers' purses, so home's own chest has a little less for the board.
- Only home's people ask. The near isle's and the cities' do not talk yet.
