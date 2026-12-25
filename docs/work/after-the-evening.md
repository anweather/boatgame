# After the evening: seven finished pieces joined (`stack/after-the-evening`, 25 December 2026)

Cut from the evening's branch at 859458f57. Nothing here was seen in Unity.

## What is in

| | what one sees | on? |
|---|---|---|
| `bugfix/far-from-the-middle` | no rows of light dots on far rock at a low sun; foam as fine 120 km out as at home | always |
| `look/1745-true-to-size` | birds and trees no larger than life, trees on a rim low and bent by the wind, a closed roof of leaves on the forest islands; home keeps its wood, 32 trees at its cape's edge lean | off: `-true-size` |
| `feature/after-the-rain` | thin falls, brown streams and a stain in the bay after a storm on a high island | off: `-after-the-rain` |
| `look/clouds-by-a-high-sun` | grey hearts and bright rims in clouds beside a high sun | always |
| `feature/fire-in-a-pot` | the crew may carry the village's fire over the sea | off: `-fire-in-a-pot`, with `-everybody-aboard -new-home` |
| `chore/the-pcs-quick-run` | the kept number of the PC's scripted run | - |
| `feature/a-paper-table` | the paper game "A new home" on a table in the browser | tools and docs |

**On without a switch, and easily missed:** home's waterfall is as full as the last four minutes of weather make it, so two friends see the same fall (it came with after-the-rain);
a reef gatherer in the near village says that a tree on a cape leans away from the wind (it came with true-to-size).

## What was left out, and what was mended

- **`look/1745-true-to-size` was taken as the sum of its own eleven commits**, not merged. **Nothing of its own had to stay out for the cities' branch:** the only lines beside it that the cities have and this branch has not are two switches of the picture bench, `--dark` and `--opens`, which are theirs and not the piece's. It touches no cliff shader.
- **Trees shortened twice.** The evening keeps the Evening Door's crest trees small by height, the piece by the wind. Joined, both did, and with `-true-size` a tree at 400 m was a flat dark plate. The choice taken: with the switch on the wind's rule stands in place of the height's; without it nothing changes.
- **The forest's shade:** the evening draws it in small squares, the piece has more kinds of tree (closed crowns, dead trunks). Each square now knows them.
- **The stain before a stream's mouth** asked its patterns with a place in the world, which breaks from 40 km out, as the first piece found. It asks from a corner near by now.
- **Crowns without a trunk on the crest at 400 m:** the pictures' stand-in, not the game. The second piece mended half of it (`--as-game`), the rest is mended here: [`docs/research/looks/after-the-evening/`](../research/looks/after-the-evening/README.md).
- **For the curator to choose:** with `-true-size` the Door's own white birds (`CliffBirds`, the evening's) still grow with distance, from 420 m on and up to three times. Every other bird is true to size. Left as it was judged.
- **`rock.bin`** is untouched, and no piece changes what is baked.
- **The PC's kept number** is the release's. No piece here means to change how a boat moves with its switch off, and the raft's own tests are green; but the evening's pieces came after that release, so the PC takes the number anew.

## Checked

- **Every one of the core's 41 test projects ran, the plain set.** None is red but by the lines below. The islands' two large projects ran in parts: as one process each asks for more than this machine's 16 GB. **2 of the great cities' walks (`TownsWalkedTests`: the towns in the caps and on the cone among them) were still running when the time was up**; the other eight are green.
- **With the switches off nothing has moved:** the kept prints of home, the near isle and the great cities come out number for number (`RaisedTheSameTests`: 18 of the 20 cities, home and the near isle of world 1). They were red for a while here, only because a tree got new, empty fields; the test now leaves empty ones out, as it did for another.
- Of the slow set, only what names the changed files: the wind-kept trees, home as grown, the Door's place, the islands' seeds, the near isle, the birds, the scripted run in the core. All green. `NoStoneInTheAirTests` was stopped after 35 green cases; the rest of the slow set was not run.
- All 68 assemblies compile as Unity would, for the Editor, Windows and the Mac.
- **Windows' older compiler** takes every form of Broken Cliff, Cliff Rock, Run Off, the foam, the peak's cloud and the sky's table; the clouds' trace and line and the sky with all looks, with lightning and without; the sea in four forms (as played, with the stain, by night with a lamp, from high up with chalk), not in all of them; and the plain form of the nine that only read a changed include.
- The lint ends "no errors".

**Red, and red before on the evening's branch just so:**

| test | why |
|---|---|
| `EveryOtherTownsLaddersAreClimbedItsLeavesOpenAndItsThingsAreReached("fjord-town")` (long) | 13 ladders in its cottages: no floor at the head, or something in the way |
| `EveryOtherPlaceIsReadAgainTheSameAndCanBeWalkedFromItsQuay`, the farmsteads, hamlets, villages of the islands and the near village (long, 36) | the place asked for is not on the list, so there is nothing to make; 26 of them were run on the evening's branch, all red |
| nine of the tools' tests (`golden.test.mjs`, `island-files.test.mjs`) | "no builds for linux": they want a PC or a Mac |

