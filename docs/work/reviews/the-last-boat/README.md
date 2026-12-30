# The last boat, a second evening for two

**There is a second round: [the-last-boat-second](../the-last-boat-second/README.md).** What it says of the night that waited, of palms and of the stick is no longer so.

Brief 576, 30 December 2026, branch `feature/the-last-boat`, on `feature/first-evening-for-two` (0baa9b79). Behind `-last-boat`, off. **It compiles as Unity would, but no Unity was here and no two people have played it:**
what follows is from scripted crews, tests, a page and pictures from the kit bench.

**In short.** On an evening at home after the first, a small light swings in the dark beyond the reef and somebody calls. It is old Neth in his canoe, and he cannot find the gap. His wife Zer walks down and hangs one lamp on a stake by the water.
One lamp tells him where home is, not where the gap is. A second, behind it and higher, makes a line: when the two stand one over the other for him he comes straight in along it, calling nearer each time.
**Try the rule: [play.html](play.html)**, one file, opens in any browser.

![One lamp: he holds his light up and waits. The gap is to the left of him](1-the-lost-light.jpg)

## The rule

No chance, no new button, nothing new to carry, no word needed.

| He has | He does | Seen and heard from the beach |
|---|---|---|
| no lamp | drifts to and fro | the light wanders and dips; long, rising calls |
| one, or two of which none stands behind and above | stays | the light goes up for 4 s, sinks for 3; two notes, asking |
| two, not yet in line | paddles sideways till they are | it swings less and less; one short note |
| the line | comes along it, for as long as it stands | high and still; three quick notes, an even paddle |
| the line, and it breaks before him | stops 9 m off, waves, backs out | waved fast; two hard notes, falling |
| that same line again, or one too far to the side | will not take it | shaken slowly beside the gap, on the side where the line goes wrong |
| the gap behind him | needs no lamp any more | comes in |

- **Nothing is lost if nobody comes.** At daybreak he sees the gap and comes in. Then he may be late again two evenings on; once lamps have brought him in, never again. He is all one gets, and what he says at the fire the evening after.
- **Which lamps count:** a torch, a lidded lamp or the camp's lamp, standing or carried, and Zer's. The village's own hanging lamps and its fire do not.

![The line, from behind the second lamp: hers and his stand over it, and the reef's white water ends beside them](2-the-line.jpg)

## How a crew finds it, with no word on the screen

1. **A call and a light** out at sea, once somebody is near the shore or the fire for three seconds, in the dry, from 19:36.
2. **Zer comes down,** hangs her lamp on the stake and stands with a hand to her ear, looking along the good line.
3. **She shows what a second lamp does.** Now and then she takes her lantern up the slope behind the first, a little to one side. While she stands there his light steadies; when she comes down it starts asking again. She is old, and cannot stay up there.
4. With `-leading-marks` the old white stone and red-topped pole stand on that very line: her lamp hangs beside the stone, and a crew's lamp fits on the pole's hook.

- **Two:** one stands behind the second lamp or in the shallows and says left or right, the other carries it. **Alone:** stand it, go down, look, go back.
- **A friend who comes late** and **a save** have the same boat in the same place: about 100 letters are told when something changes and every three seconds, and saved (version 52). Midnight changes nothing.
- **Why Neth:** Zer's own pages say she is afraid of "the canoe that is not there when she has counted".

![Coming in](3-coming-in.jpg)

## Played by scripted crews

`first-hour <world> boat`, worlds 1 to 3. How long somebody wonders is my guess; people will be slower.

| Crew | Minutes | What happens |
|---|---|---|
| Two | 2.7 to 6.1 | the second lamp stands wrong at first by up to 12 m |
| Two clumsy ones | 6.7 to 7.1 | wrong by more, and they fetch the lamp away while he is coming |
| One wanders off | 2.7 to 4.0 | the other goes on alone |
| One comes a minute and a half late | 2.5 to 4.9 | |
| One alone | 2.7 to 3.7 | |
| One who only waves a lamp by the water | till daybreak | he comes in by himself |
| Nobody does anything | till daybreak | the same |

In twenty worlds two bring him in in 19, in 2.5 to 8.6 minutes, and one alone in 2.4 to 6.8. **World 17 has no good way in, so there he is never late.**

## The night now waits

From 23:48 to 4:24, when the village sleeps and only the stars tell the hour, the sky goes at a third of its pace while a crew is at the hens or the boat: eased over 15 s, at most 6 minutes a night. It ends when nobody has moved for 45 s, so lying
down till morning works as before. The host's sky carries it, as it carries the first day's wait, so both players have the same clock. The clumsy pair, slowed down, under the game's own sun (`first-hour <world> slow`):

| Times as slow | Hens by hand, world 1 | with the wait | The boat, world 3 | with the wait |
|---|---|---|---|---|
| 1 | 3 | 3 | 7.1 min | 7.1 |
| 2 | 3 | 3 | not before daybreak | 8.8 |
| 3 | 2 | **3** | not before daybreak | **10.2** |
| 4 | 2 | **3** | not before daybreak | **12.0** |

## What is right, what is not, what comes next

- **Right:** 25 new tests in the core and 5 for the page, which runs on the game's own C#; the hens', the village's, the animals', the save's and the world starts' tests pass; the lint has no errors; all 87 assemblies compile. No shader was touched. One test fails that failed before me: `tools/walk-code/pages.test.mjs`, for the challenges page asks for a type (`AllFifteen`) this branch does not have.
- **Not right, worst first:**
  1. **Seen in Unity by nobody.** Above all: whether his light can be read from the beach at 100 to 170 m, and whether the white water shows the gap on a night with no moon. If it does not, a crew has only Zer's back to go by.
  2. **Palms do not hide a lamp from him,** only the ground and houses do. He may see one that a player would say is hidden.
  3. **When only a friend is at home and the host is far off,** nothing begins, as with the hens.
  4. When the night has waited, the sun's hour is up to about 7 hours behind from then on. The weather's plans follow the sun, so the next days' weather is not what it would have been. I did not see it jump, nor could I look.
  5. He digs with a stick, for there is no paddling move yet. His canoe is not solid, and is gone two days later.
  6. In the pictures the reef's white water is the bench's own stand-in; on the page everything but the rule and the shore is.
- **Next:** the PC plays it once with `-last-boat -people -talk`, two players, on the second evening (`docs/work/in-play-list.md` has the row), then with `-leading-marks`. Then two friends, told nothing. A paddling move would serve every canoe.
