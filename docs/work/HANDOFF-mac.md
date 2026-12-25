# The Mac's lane: where it stands (24 December 2026, 15:50)

Written at the end of a long day for a session that begins fresh. Read this, then `docs/work/how-we-work.md` for how a round is gated.

## What is through

- **`develop` is 24a59c3b5** (15:03) and this page above it. In it: the friends' version as 0.0.14 was built (release/0.0.14 at 7f0f54186), every check of its gate green or judged by
  the curator; the sky and its three jobs by Unity's newer compiler for good; `tools/make/quick-shaders.mjs` for builds one only tries (`unity/docs/shader-compilers.md`).
- The release itself is the user's button. Nothing on the Mac holds it.
- Times on this Mac, 2560x1440, everything new, real 0.0.13 at full size | now at two thirds | now at full size: storm near 40.0 | 37.7 | 61.4, aboard 41.7 | 25.1 | 42.7, fair sea 45.5 | 33.1 |
  55.4, deck 34.5 | 24.1 | 39.2, sunset 58.8 | 38.5 | 62.4, island 55.6 | 31.7 | 54.9, looking down 31.3 | 30.3 | 54.4, wreck's beach 47.6 | 38.0 | 61.2, village by night 35.7 | 21.2 | 32.7, dock by
  night 45.5 | 32.2 | 60.1, surf 50.0 | 32.2 | 54.1, forest 40.0 | 32.2 | 52.2.

## What waits: the evening's round, `batch/mac-2026-12-24-evening` (969ca40c6)

It is stack/1224-evening 1b491c98d (with stack/1224-after in it) on 24a59c3b5, the scene laid by the builder (d01eac5f8), and six mends of red tests above that.

**Green:** all 68 assemblies; the Editor's 57 classes; body 0 m, hands 0.062 of 0.080; twelve places without a crash or an exception; foam, rain, viewsea; every plain project but two.
**Not green:**

1. **15 of 24 golden views moved**, by two things that look meant (the thin high cloud torn into streaks, a moon in the night). Not approved. The curator or the user
   looks first: [the evening's pictures](https://github.com/anweather/boatgame/tree/batch/evening-2026-12-25/docs/research/looks/the-evening) on its branch. The tool says "off the rails" only because more than half moved at once.
2. **The horizon:** hz-2000-storm (black) and under-3m (block) are over their limits; under-10m is mended and can leave the list. The list is the curator's.
3. **Two plain tests**, each with a patch and a choice in the same folder: the Evening Door's hanging shelf, and Ramuth 6 cm outside a roof in the rain.
4. **Seven of the tools' tests:** a doc path in CURATOR-take.md and one in unity/docs/islands-and-land.md; three tool paths that are gone (cloudlayer.js, the licences' made-with.json,
   the sailing page's out folder); lamp-page has no door in tools/see.mjs; the walk page's copy of the broken rock's shader is old (hlsl.mjs of the walk page, on that branch); experiment
   #1731's tag blown-sand is not in the ontology; `crossing/still.test.mjs`, whose dotnet publish failed on the busy machine: run it again alone; and the winks' test wants playwright, which this Mac has not.

**Not run yet:** islandmaker and the islands' project whole after the six mends; two players with hands and with the coconut; a friend's first start and the next; the frame rates, with nothing new on
among them; the scripted run; and all of it that asks for the clock wants the build as it is kept: the ground, the sea and the houses changed, so the older compiler needs some 45 minutes for it.
`core/Tests` prints no result line, and that is right: it holds no test any more.

**In this order next time:** the two looks judged; the choices of point 3; point 4; then the kept build, and on it what is not run yet; then golden pictures taken again, the push.

## Open, and not begun

- **The dock by night (48 to 60 ms), the deck and the village by night are slower at full size** since the sky's jobs go by the newer compiler; at two thirds they are not. The machine was not
  quite quiet when it was measured. Time it again first; if it holds, try CloudTrace alone by the newer compiler, the two others by the older.
- **The clouds that do not wait** (look/1647-clouds-that-do-not-wait, 1a44a3ede; taken in and out again, fba7276ea): the older compiler gave up on them, the newer one may not. The commit before
  fba7276ea with `quick-shaders.mjs on` is one build of ten minutes that holds both ways (`-clouds-together 0` is the old march): fair sea, sunset, storm near.
- **Fewer forms of each shader:** a build holds fog of none and of two kinds, and the game uses one (only the city's test ground has the other): up to a third of the forms, and of the waiting.
- **A first draw stands still:** both games stood 4 seconds when home came near for the first time on a new build (#1326). The evening's [first-met.md](https://github.com/anweather/boatgame/tree/batch/evening-2026-12-25/unity/docs/first-met.md) is about this: see whether it cures it.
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
