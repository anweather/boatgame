# The first evening, for two: the hens are not on their pole

Brief 568, 30 December 2026, branch `feature/first-evening-for-two`, on `feature/the-first-hour` (a056c064). Behind `-first-evening`, off. **It compiles as Unity would, but no Unity was here and no two people have
played it:** what follows is from scripted crews, tests and pictures from the kit bench.

**In short.** Once it is dark at home and a crew is about, the boatwrights' hen pole creaks, slips at one end, and three hens fly squawking into the night. A hen sees nothing in the dark but a lamp: in its light she stands
and stares, **but only while it is held still.** So one of you must not move, and the other goes round behind her and picks her up. In the arms she is quiet, until the lamp comes close. That is all of it, and each of the two
has the half the other lacks. Two other ideas and why this one: [ideas.md](ideas.md).

![The pole has slipped (behind the chopping block) and the three are off](1-the-pole-slips.jpg)

## How a crew finds it, with no word on the screen

1. **They hear it:** a creak, a knock, three squawks, from anywhere within 45 m of the pole. It waits until a crew is that near for two seconds, after seven in the evening, in the dry.
2. **They see it:** three hens run past; the pole hangs down at one end; Loth or Sukir walks over, ties it up and stands there looking out into the dark, a hand to the ear.
3. **The first hen shows how it goes.** She runs into the light of the village's fire and stands there staring into it, while people sit round it. Walk at her from the front and she is off; come from behind and you have her. No lamp is needed for that one.
4. **The other two cluck** in the dark every three seconds, 18 to 34 m from the pole.

![The first stands in the fire's light and stares into it](2-she-stares-at-the-fire.jpg)

## The rule

No chance, no new button, no word, nothing new to carry.

| She | when |
|---|---|
| stands and stares into the light | a torch, a lidded lamp, the camp's lamp within 6.5 m, or the fire within 7 |
| goes | the light still moves after 1.6 s; somebody is before her within 1.9 m; somebody runs within 6 m; in the dark, anybody within 3.2 m (2.5 if they creep) |
| gets less far | each time: 6.5 m the first time, 2.4 at the least |
| minds, flaps, and is out of the arms after 2.2 s | a lamp within 1.8 m of whoever has her |
| goes up onto her place | let go of within 2.6 m of the pole |

- **Why two:** a hen wants empty hands (the game's own rule), so whoever holds the lamp cannot take her, and whoever takes her has no light.
- **Alone, smaller:** stand the lamp on the ground and walk round it. Two are enough; the third comes home by herself.
- **Never needed:** at daybreak all walk home. A crew that brought none has it again another evening; one that brought any never again. Lying down till morning works as before.
- **A friend** sees the same hens: the host decides and tells about 240 letters when something changes and every three seconds, so one who comes late has them too. **A save** keeps them (version 51). Midnight changes nothing.

![One holds the lamp still, the other is behind her](3-one-holds-the-lamp.jpg)

## Played by scripted crews

`first-hour <world> hens`; the test runs worlds 1 to 3. How long somebody wonders, laughs and looks on is my guess, and the scripts hear at once where a hen is: **people will be slower, I think two to three times.**

| Crew | Minutes | By hand | Frights | What happens |
|---|---|---|---|---|
| Two who learn at the first fright | 1.8 to 2.1 | 3 | 1 | |
| Two clumsy ones | 2.1 to 2.7 | 3 | 3 to 6 | the lamp too close, one hen out of the arms again |
| One wanders off to the dock | 1.9 to 2.3 | 3 | 1 | the lamp stays behind, the other goes on alone |
| One comes a minute late | 2.5 to 3.9 | 3 | 2 to 9 | |
| One alone | 1.9 to 2.0 | 2 | 1 | the third walks home |
| Nobody does anything | till daybreak | 0 | 0 or 1 | all three walk home |
| One who only runs after them in the dark | all night | 0 or 1 | about 300 | it does not work, and looks it |

## Minutes 12 to 22 of the hour now

Walked with `-first-hour`'s mends, without and with the hens ([world 1](minutes/world-1.txt), [2](minutes/world-2.txt), [3](minutes/world-3.txt)).

| | New moments, 12 to 22 | Longest quiet | Hens took | Off over the water |
|---|---|---|---|---|
| World 1, two | 12, now **21** | 3.6, 3.6 | 2.3 min | 15.5, now 17.8 |
| World 1, alone | 12, **23** | 3.6, 2.7 | 1.3 | 18.3, 19.6 |
| World 2, two | 12, **20** | 3.4, 3.3 | 3.0 | 14.7, 17.6 |
| World 2, alone | 10, **20** | 3.3, 2.8 | 2.1 | 17.1, 19.2 |
| World 3, two | 12, **23** | 3.9, 3.8 | 2.0 | 16.2, 18.2 |
| World 3, alone | 9, **20** | 4.5, 4.2 | 2.0, till daybreak | 19.5, 21.1 |

What they hold now, two in world 1: 11.4 the pole goes, while they gather coconuts; 12.9 the first coins, then off with a lamp; 13 to 15 the hens; 15.6 they lie down; 16.2 morning; 17.8 the sea. Before: coins at 12.9, asleep at 13.1.
**The longest quiet is hardly shorter,** for it is on the water, after 18. The evening costs one to three minutes, so the other village comes one to three minutes later.

## What is right, what is not, what comes next

- **Right:** 16 new tests; the village's animals', the save's and the world starts' pass; the lint has no errors; all 87 assemblies compile. Off, no animal is anywhere else (a test holds it). A pole was found in each of worlds 1 to 16.
- **Not right, worst first:**
  1. **Seen in Unity by nobody.** Whether the light on the grass ends about where she begins to stare, and whether 6.5 m feels fair, only play can say. In the third picture she is lit rather weakly.
  2. **The night may be too short.** From the pole to daybreak are about 6½ minutes. A lone player in world 3 was busy until 3 in the morning and brought one before it was light. People two or three times slower than the scripts just fit. If they do not, the evening should wait for them.
  3. **It gives nothing** but hens on a pole. A person might say something, or an egg lie on the raft in the morning; I left both out rather than guess.
  4. **When only a friend is at home and the host is far off,** nothing begins, for the host's machine does not raise the village.
  5. A light goes through a house; the village's own hanging lamps are none to the hens; its people do not frighten them.
  6. A friend's hen jumps into the arms one message late.
- **Pictures** are by the kit bench and not the ashore bench as asked: only that one has the village's people, animals and lamps. The lamp in the hand is a ball of light, the player a stand-in. It learnt `--beasts hens:<file>` and `lamp:x:up:z` for this.
- **Next:** the PC plays it once with `-first-evening -first-hour -first-lamp`, two players (`docs/work/in-play-list.md` has the row). Then two friends, told nothing. Then *the last boat*, the second idea, for the evening after.
