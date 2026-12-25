# The Mac's lane: where it stands (24 December 2026, 15:50; "What waits" written anew by the PC's builder that night)

Written at the end of a long day for a session that begins fresh. Read this, then `docs/work/how-we-work.md` for how a round is gated.

## What is through

- **`develop` is 24a59c3b5** (15:03) and this page above it. In it: the friends' version as 0.0.14 was built (release/0.0.14 at 7f0f54186), every check of its gate green or judged by
  the curator; the sky and its three jobs by Unity's newer compiler for good; `tools/make/quick-shaders.mjs` for builds one only tries (`unity/docs/shader-compilers.md`).
- The release itself is the user's button. Nothing on the Mac holds it.
- Times on this Mac, 2560x1440, everything new, real 0.0.13 at full size | now at two thirds | now at full size: storm near 40.0 | 37.7 | 61.4, aboard 41.7 | 25.1 | 42.7, fair sea 45.5 | 33.1 |
  55.4, deck 34.5 | 24.1 | 39.2, sunset 58.8 | 38.5 | 62.4, island 55.6 | 31.7 | 54.9, looking down 31.3 | 30.3 | 54.4, wreck's beach 47.6 | 38.0 | 61.2, village by night 35.7 | 21.2 | 32.7, dock by
  night 45.5 | 32.2 | 60.1, surf 50.0 | 32.2 | 54.1, forest 40.0 | 32.2 | 52.2.

## What waits: the evening's round, now `batch/evening-2026-12-25` (its last commit begins with READY)

It is `batch/mac-2026-12-24-evening` (969ca40c6: stack/1224-evening with stack/1224-after in it, the scene laid by the builder, six mends of red tests) with develop and `look/1660-every-cliff-in-flows`
merged on the PC in the night to the 25th: every high island's cliffs in six kinds of rock, the higher Evening Door, `rock.bin` baked from the joined code. What the PC proved without Unity is in that commit's message.

**What is seen for the first time in Unity on this branch:** the cliffs in layers (no Unity, no card has drawn them), the geode, the high Door; and the milky sea before a fresh fall of chalk, which doubles
the sea's forms (40 to 80 fragment forms, `node tools/measure/shader-forms.mjs Sea --words`), so the build waits longer for the older compiler.

**Still to be judged:** 15 of 24 golden views moved, by the thin high cloud torn into streaks and a moon in the night (`docs/research/looks/the-evening/`); the cliffs may move more. Two views of the
horizon are over their limits on the Mac and not on the known list, which waits for the curator's word: hz-2000-storm black, under-3m block.

**In this order:**

1. The scene laid by the builder (`make/compile.mjs build`): the merge changed nothing in it by hand.
2. The kept build, and `node tools/make/island-files.mjs` after it: the files kept of the islands before the cliffs are of another code.
3. On that build: the frame rates (cliffs near and far, the Door, the sea by a chalk scar), two players with hands and with the coconut, a friend's first start and the next, the scripted run.
4. The Editor's tests, the guards; then the golden pictures judged and taken again; then `develop`.

## Open, and not begun

- **The dock by night (48 to 60 ms), the deck and the village by night are slower at full size** since the sky's jobs go by the newer compiler; at two thirds they are not. The machine was not
  quite quiet when it was measured. Time it again first; if it holds, try CloudTrace alone by the newer compiler, the two others by the older.
- **The clouds that do not wait** (look/1647-clouds-that-do-not-wait, 1a44a3ede; taken in and out again, fba7276ea): the older compiler gave up on them, the newer one may not. The commit before
  fba7276ea with `quick-shaders.mjs on` is one build of ten minutes that holds both ways (`-clouds-together 0` is the old march): fair sea, sunset, storm near.
- **Fewer forms of each shader:** a build holds fog of none and of two kinds, and the game uses one (only the city's test ground has the other): up to a third of the forms, and of the waiting.
- **A first draw stands still:** both games stood 4 seconds when home came near for the first time on a new build (#1326). The evening's `unity/docs/first-met.md` is about this: see whether it cures it.
- **A test the curator wants:** the sea asked at five places on a steep beach, together and one by one, and how many centimetres they may be apart (8d45e8603 moved the scripted run by it).
- **Rare, seen by a helper, on nobody's list:** in the home village as the island's own plan has it, one way in 579 ends with the child Kemu 4 cm from a wall when a player backs into Kas.

## Traps this day taught

- A shader the older compiler refuses with X8000 is not mended by looking for its line: four people cured one pass and broke the next for an hour. Ask the newer one.
- A counter of sums does not tell a card's time: the storm at three quarters of its sums took as long as before.
- `git checkout` in a second folder makes every file newer than the build copied into it, and the scripted run then wants to build: write `.tour-built` anew (`buildSource` of `tools/lib/tour.mjs`).
- The first run of a new build has stops of its own (first draws). Judge two players on the second.
- `pkill -f` with a word of your own waiting script in it ends the script. Kill by number.
- An Editor opened after a change to many shaders answers after three minutes, not one.
- The scripted run's number moved with an unexpected change, and the likely cause was the wrong one: take the suspect out alone and run again (eight minutes with a quick build) before saying it.
