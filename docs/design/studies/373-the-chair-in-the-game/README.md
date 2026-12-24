# The chair stands in the game (brief 373)

The chair in the Light (`../350-the-chair/`, its page `pages/the-chair`) in the game itself, behind **`-the-chair`** beside `-hollow`, both off. **Nobody has seen it in Unity.** Its code compiles as Unity
would (`tools/check/unity-compile.mjs`), its rules are played whole in plain C#, and the pictures are drawn by the game's own shaders on the dark bench, from those same rules.

## For the builder with Unity: one command

Build (`node tools/make/compile.mjs build`, `node tools/make/build.mjs`), then

```sh
node tools/make/hollow.mjs chair <folder> --again     # keeps the city again (7 minutes: two sledges stood in the chair's way), copies the build; double-click "Carry the chair.cmd"
node tools/make/net.mjs <folder> 200 --game -hollow --game -the-chair --game -people --game -talk --game -start-hour --game 10.95 --game -day-minutes --game 96     # two on one machine
```

One begins on the quay, some forty seconds before the hall's noon. Debug menu: "The chair: to the old one by the quay", "The chair: a minute before the Light". Lines beginning `CHAIR` in the log say what each hand did.

**What to do:** close an empty hand on the old one; when they stand, close it on the chair and keep it closed; walk; open it where the Light will fall. Again when the Light has gone on. At the wall they do not sit.

| Look at | It should | If not |
|---|---|---|
| your own hands on the chair's sides, then a friend's | hold the seat's two sides, thumbs up, elbows bent | `ChairPlaced.Grip` |
| the hand on your sleeve, from your own eyes | lie on it, not in it; your own arm hangs | `ChairBody.Sleeve` |
| the face as the Light comes, from a metre | go up, the lids shut in a third of a second, the palms open | `ChairBody.Basks`, `Lay` |
| getting up and sitting down | feet stay, no snap at either end | `ChairBody.Between` |
| the crowd before a carried chair | part and close behind it; nobody walks through you | `ChairCrowd.Parted`, `keeps` |
| the first frame they are all drawn | no hitch over 16 ms (`CrowdBake` and the shapes are made on a worker) | `ChairInPlay.Raise` |
| the last seat: close a hand on the chair | you sit as on any bench of a town, the hall before you | `ChairInPlay.Seats` |
| the end: the beam grows small, goes up the stone and is gone | one soft patch, no jump; lamps up afterwards | `ChairHour.Hole` |
| the sun's shadow in the hall | falls with the hall's own sun, and is right again outdoors | `DarkPlacesShown.Beam` turns the sun while the eye is in the hall |
| a friend joining with the chair in your hands | see it in your hands within half a second | `ChairInPlay.Tell` |
| both hands on it, the old one seated, two players over a real network | set off together and not rock; pull apart, and it is set down | `ChairKeeping.Both` |
| the cost, `ChairInPlay.Update` | not measured. Some 40 people in 8 draws and their shadows, three near bodies | |

## What the game had, and what was missing

| | Serves as it is | Was missing | Size |
|---|---|---|---|
| the rule | `HollowChair`, `ChairForTwo` | who is who among several, letting go, going away, the next day | `ChairKeeping`, 307 lines, `ChairNeighbour`, 154 |
| a thing in both hands | the hand's closing, the grips of the body, own and a friend's (`LooseThings.HandOn`) | they knew loose things only | `CarriedElse`, 37 lines, and 5 lines in the sailor |
| a person who takes one's arm | near bodies and acts (`LiveBody`, `VillagerShown`) | reaching for a place in the world, a face up to the sun, near figures of the hollow's people | `ChairBody`, 219 lines; three figures made by the study's own tool |
| a crowd that steps aside | the village's crowd as it is drawn (`VillageCrowd`) | the hollow's noon crowd is one lump that cannot move: left out while the chair is on | `ChairCrowd`, 237 lines |
| the day's light | the beam, the laid light | forty minutes are half a minute of a game day; the beam's narrowing | `ChairHour`, 49 lines, no new shader form |
| the last seat | a town's seats (`TownWalk.Rests`) | the stone, the chair, the line | `ChairShapes`, 150 lines |
| a second computer | the shared world's way of asking and telling | two messages: a hand, and the whole as a line of numbers, some 250 letters, twice a second | 12 lines |
| what is said | words in the air, the hollow's voice | nothing | |

## How it is kept right

The host decides. Each machine steps the same rules between two tellings, so what is in one's own hands does not lag. `core/Tests.Landplan/ChairPlayedTests` plays two machines a tenth of a second apart over the hall's own ground:
one carries it to the end; two share it, one the arm and one the chair; two lift it with the old one in it, also when the friend starts late; two pull apart; one lets go in the middle, or over the lake; somebody else takes the chair; the friend goes
away with it in their hands; a friend comes half way; nobody comes. **After every one the old one sits at the quay in the dark the next day.** For that the town got a neighbour: when it is over and nobody of the crew has them, somebody of the first street comes, gives an arm and brings chair and old one home.
`ChairCrowdTests` and `ChairFolkTests` hold the crowd and the bones (nothing of the old one moves faster than 6 m/s from frame to frame), `HollowCityTests` that the way is free on what a body meets in the game.

## The moments, beside the page's

| The page | The game's shaders |
|---|---|
| ![](../350-the-chair/1-the-quay.jpg) | ![](1-the-quay.jpg) |
| ![](../350-the-chair/2-the-hand.jpg) | ![](2-the-hand.jpg) |
| ![](../350-the-chair/3-the-way.jpg) | ![](3-the-way.jpg) |
| ![](../350-the-chair/4-the-face.jpg) | ![](4-the-face.jpg) |
| ![](../350-the-chair/5-gone.jpg) | ![](5-gone.jpg) |
| ![](../350-the-chair/6-two.jpg) | ![](6-two.jpg) |
| ![](../350-the-chair/7-the-last-seat.jpg) | ![](7-the-last-seat.jpg) |
| ![](../350-the-chair/8-from-the-seat.jpg) | ![](8-from-the-seat.jpg) |
| ![](../350-the-chair/9-up-the-wall.jpg) | ![](9-up-the-wall.jpg) |

Close by: ![](a-the-hands.jpg) ![](b-the-arm.jpg)

`node tools/dark-bench/hollow.mjs hollow.town out/ --views tools/dark-bench/chair-views.json --size 1600x900` draws them again (a minute). The players' bodies there are the hollow's own people as stand-ins; the game's are the players'.

**Won:** real shadows and stone, a face with lids and wrinkles. **Lost:** the sheet four people hold up, the sledges that move with the Light (they stand still now, two of them moved aside), the crowd's old ones on chairs of their own; about a day's work.

## What differs from the page

- **The hand stays closed** while the chair is carried, as with everything else in the game; the page's click took and set down.
- **The Light's end is a small round patch**, not a tall band. The band needs a word of its own in the rock's and the kit's shaders, half as many forms again of those that know the dark; the round one needs none.
- **The eye closes a little** near the Light, or the floor burns white.
- **Nothing is saved:** a game loaded in the middle of it finds the old one at the quay.

## Weak still

- The skirt is stiff over the knees, the straps of the back-chair they no longer wear are left, a collar can hide a part of the way.
- The old one walks straight at what is before them: round a post on the quay they may go through it.
- No sound but the chair's knock. The hall does not fall still yet.

**For the user:** the hall's noon drawn out to seven minutes is question 1 in `docs/design/cities/hollow/open-questions.md`; it is built as proposed there, behind the switch.
