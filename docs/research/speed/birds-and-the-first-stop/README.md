# The birds' stop, and the one after every start (brief 710)

**No Unity was here: nobody has seen this, and no picture was timed.** The numbers marked PC are the fifth build's, from `../the-first-three-minutes/pc-before.md` on `measure/first-minutes`. The others are the game's own code under .NET on a cloud machine with four cores; the game's own runtime is several times slower, so read them against each other.

## In short

1. **The birds' stop every two seconds is gone at its cause.** 26 ms of one picture at the river's mouth and 13 in the castle town (PC) were the same islands' birds made anew every two seconds. Now nothing is made twice, and the asking is done beside the picture. A look standing still took 5 to 14 ms here and takes 0.1.
2. **A second beat lay under it:** the castle town's 370 animals took their step in the picture four times a second, 7 ms each time (PC). They take it on the worker that draws them.
3. **The start waited 9 to 10 s (PC) for the sky's first look, before the first picture.** The likely cause is found and taken away. How much sooner one starts, only the PC can say.
4. **The stop of 4 s: about 1 s of it was the birds' first look, and that is out of the picture now.** The rest is not explained. The log now names what is in it.
5. **The 4 GB more at the river's mouth are not the island.** I can name under half a gigabyte of it. The likeliest rest is heap set aside for what is thrown away; the log now says so or not.

## 1. The birds

A frigatebird robs other birds, and each colony of them looks for its victims further off than the player's own look reaches. The game forgets birds more than 15 km from the player. So each look forgot the robbers' islands and then searched their ground for roosts again.

| Look, standing still, ms here | Before | Now, all of it | In the picture |
|---|---|---|---|
| Home | 11 | 0.1 | the storm asked 14 times |
| The river's mouth | 5 to 14 | 0.1 | 12 times |
| Another sea, eight islands | 10 to 21 | 0.1 | 12 times |

- Those are without the made islands. With them the mouth was 1.4 to 7.9 and is 0.05; home was 0.2 already.
- What a robber looked at is kept until the next look, and it asks only as far as it can fly.
- The very first look, up to 1 s on the PC, is beside the picture too. The birds come a few pictures later than they did.
- **The birds do the same:** at four places in two worlds, at five hours, in calm and in storm, each robs whom it robbed before.
- `BirdsLookTests` counts: none made in ten looks on one spot, nor at 60 places on a long way with days of 20, 48 and 120 minutes. Without the keeping it fails on the longest day.

This is the commit **READY birds**. It stands alone and can go into the sixth build.

## 2. What else works by a beat

I went through some 170 places in the code that do a thing every so often, and all of the PC's stops. After the second minute, with nobody walking, only two cost more than 3 ms again and again: the birds, and the castle's animals.

| Every | What | In the picture |
|---|---|---|
| 2 s | birds | was 26 and 13 ms (PC), now a few storms asked |
| 1/4 s | the castle town's animals, `BeastsDrawn.Ask` | was 7 ms (PC), now two lists copied |
| 1 to 2 s | fish, reef, whales, the sea's coming storms | already on workers |
| 1/2 to 5 s | the sky, sounds, boats, lamps, what lies about | none seen over 3 ms again and again |

- The herd stands exactly where it stood; a test holds it over 200 steps.
- `Sea.StormsAhead` (4 to 47 ms, PC) is no beat: it comes at uneven moments, nearly all in the loading minutes. I do not know its cause.
- **All these beats fall in the same picture,** for the clock gives everybody the same whole seconds. At home the slowest picture in a hundred is 1 to 5 ms over the middle one (PC), so there is little to win. I left it: a scripted run counts on it.

## 3. The stop after every start

**Before the first picture.** The PC's log gave `Sky.Cells` 9,178 to 10,206 ms inside a picture of 4.1 s. That cannot be: the first line counted everything since the program began. So those seconds lie before it, while the scene wakes.

- The sky's first look asks where the calm lane from home ends, at the nearest city. For that the whole world was laid out, and the islands of the cities that are planned land first were made: 713 ms here. The cities' places alone take 0.2 ms and are the same in twelve worlds.
- The rest is begun as early as before, on a worker. **If something else asks for it at once, the wait only moves there.**
- That the 713 ms here are the 9 to 10 s there is likely, not shown.

**The picture of 4 s itself** (PC): 1.3 s before our own code, 2.1 to 2.4 s in it, 0.5 s drawing. In ours: the birds up to 1.0 s, now gone from it; the crew's chart 0.35 to 0.45, which waits for the same layout of the world. About a second is ours and unnamed. The 1.3 s and the drawing are Unity's: the scene, first pictures, shaders.

**The stops of 0.6 to 1.3 s where a start goes to sea:** not mended. Most of them is not under any name of ours. `SeaSound.Update`, 1.2 s once at the river's mouth, is not the ground's height, which takes 0.1 ms.

**So that the next run says it:** the frame watch tells apart what was spent before the first picture (`FRAME BEFORE THE FIRST`), and a stop of 300 ms or more names up to 24 of its parts where it named 4.

## 4. Memory

| | River's mouth | Great fall |
|---|---|---|
| The program, PC | 9.7 GB | 5.5 GB |
| Its island kept, here | 172 MB | 161 MB |
| Thrown away while it is made | 1,431 MB | 677 MB |
| The valley's fire and water | 68 MB | none |
| Meshes of ground, rocks and paths | 107 MB, twice while readable | not weighed |
| The card, PC | 3.0 GB | 3.0 GB |

- So it is neither the island nor the card.
- **Likeliest:** the game's collector takes 1 ms a picture and never gives memory back. While workers throw away faster than it sweeps, the heap grows and stays. On 16 December 702 MB were set aside at home for 125 in use.
- **Not shown.** It could also be the driver, or Unity's own.
- Each `MINUTE` line now ends the guessing: C# in use, C# set aside, Unity, the whole program.

## For the PC

1. The same command as before, `first-minutes.mjs`, at the river's mouth and in the castle town. Look for `Birds.Look` and `BeastsDrawn.Ask`: neither should be in a stop after the second minute.
2. `FRAME BEFORE THE FIRST` in the log: is `Sky.Cells` small now, and has something else grown by as much? And when does the first picture come? It was 18 to 23 s.
3. The first `FRAME SLOW` line, with its 24 names.
4. The `MINUTE` lines at the mouth: if the C# set aside is 3 GB or more, once more with `-gc-slice 3`.

## Proved

- **Passed, whole but for the long tests:** the birds, fish and whales (197), the castle's people (11), the sky (832), the islands' plan (1,122), the islands raised, the crossing (367), goals, faces, the starts (21), everything together (28). The sound, the far view, what an island holds and the voyage passed with the birds' commit and were not run again after the sky's.
- **The island maker's** 29 test classes that name what was changed (283 tests). **Its whole project was not run to its end:** it takes over 25 minutes here.
- **Two sets of long tests fail, and fail the same on the branch this one came from:**
  - `RaisedTheSameTests`, home and the great cities: the kept prints are old. I ran worlds 1 and 12 on both branches, and both give the same new numbers to the last digit. **Somebody should look at why they moved, and keep them anew.**
  - `HomePlantedTests.OnOtherSeedsToo`, five worlds: only when run among others. Alone it passes on both. Four tests of plants and reefs on the kept ground did the same here among others; alone they pass on both.
- All 88 assemblies compile as Unity does it. The lint has no errors. No shader was touched.

## What is not right

1. Never run in Unity.
2. The 4 s stop is explained by half, the stops at sea hardly, the memory not at all for certain.
3. The town's people in the second minute (`VillagePeople.Update`) were not touched.

## What comes next

1. **Three pieces are worked out at every start though they are always the same, and nearly all else waits for them:** the first cities' islands (0.7 to 0.8 s here), the valley's island read and dressed (0.5), home's plan (0.46). On the PC each is likely some seconds, beside each other. They could be kept on the disk as other things are. If the PC's log shows the wait has only moved, this is where to go on.
