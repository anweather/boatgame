# Words that stand out, and an arm's length, in the game (2026-12-23)

The rules are [D50](../../adr/0050-words-belong-to-the-world.md)'s. Built on plain sums, compiled as Unity compiles it, **never seen in Unity**.
Where each part is: `unity/Assets/Boat/Scripts/City/Game/CLAUDE.md`, "Words that stand out and are never hidden".

## Counted (`WalkedUpToTests`, `WordsInAirTests`)

| | Before | After |
|---|---|---|
| Letters with a head or a body before them | 1.1 (caps), 1.7 (stilts) in a hundred | none: laid over the finished picture |
| Of the faces in the picture, covered | 2.6, 1.5 in a hundred | 0.00; at home 0.01 (a tall picture that two faces fill) |
| Letters outside the picture | 3.2, 3.3 in a hundred | none |
| The least capital, of the picture's height | 0.6 in a hundred | 2.6 |
| Letter against what is behind it | not counted | 7 to 1 or more, by the sums alone |
| 1,916 ways of coming up to people: stuck half a second | 11 | 0 |
| ... a face nearer than 75 cm | 1,035 | 210 |
| ... a face nearer than 35 cm | 12 | 0 |
| ... somebody made way into a wall, into another | 0, 0 | 0, 1 |

420 talks and the ways were counted in three places whose ground the tests have: the home village, the town in the caps and the city on stilts.
The words' "before" is of the caps and the stilts only. The near isle, the other cities and a boat's deck were not counted.

## What the builder with Unity must look at

1. **Do the words show at all, the right way up?** `-all-new`, wave at somebody at home. They are drawn by `Sky/OverPicture`, a pass put in from code
   after the post-processing. If nothing shows, see first whether `resources.isActiveTargetBackBuffer` is true there.
2. **The glow:** at noon against sky, sand and a white wall, and at night. It should be soft and only as dark as it must be. Frame time with and without a line.
3. **The letters:** `Assets/Resources/Lettering/`: ten fonts whose `.meta` files were written by hand. Reimport them once and keep what Unity writes.
4. **Two lines at once, a line behind a wall, a line while you look away, words under the picture** (Esc, Settings, the last three rows).
5. **The cloth:** hear a line of the old song on a quay (`-song-in-pieces`), and pay for the ship's fifth piece on the Debug page (`-ship-made`).
6. **An arm's length:** walk and run at people at home (`-village-weather`) and in a kept town (`-town cap-landing`): never stuck, never pushed off a dock.
   With a friend, put your eyes in their head: it should vanish, hat and all, and come back.
7. The page's pictures are what it should look like: branch `feature/words-that-stand-out-page`, this folder's `README.md`.

## What still is wrong

- The people of a kept town are one mesh: they cannot step back or turn their eyes, and their heads are not left out when the eye is in them.
- Nobody comes up to a player to speak in the game yet, so "stands at 1.3 to 1.8 m" has nothing to hold.
- A job held out is on a cloth when somebody says an ask (`TalkKind.Ask`), and nothing in play says one yet: the board has them.
- The wright has no body at the slip; the words come from beside the ship. They are the city's own thanks, not lines written for the moment.
