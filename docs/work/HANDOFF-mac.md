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

**Where it stands (25 December, 06:20), on the kept build of 49c87a8f6. What holds it: the night view's haze waits for the curator's word** (below), and a last kept build. The slow start is mended and merged (perf/evening-start-and-surf: one
can move 12 s after the click and not 22.7; 10.3 on 7987f1124), not yet in a kept build. The surf at full size, 64 ms and not 54, is having its hour (perf/evening-surf).

- **Green:** every plain test (three mended: ways through walls, the kept islands of seeds 1 to 20 for the tufts' new sizes), 57 Editor classes, body and hands, places, foam, rain, viewsea, two players with hands (the second run; the
  first of a new build stalls), the coconut. The build takes 28 minutes and not 55: 1927 forms asked for.
- **Golden views:** the same 15 moved as in the afternoon, judged yes by the curator; not taken anew yet.
- **Horizon, three views red.** under-10m flat, 909: as it always was; the afternoon's run had only its block rule mended, and the line for flat went from the known list with it. under-3m block, 0.47: no block to be seen even with
  the contrast stretched, the same water as develop's to within a shade. The first two are on the known list by the curator's word. hz-2000-storm haze, 5.64: not the
  moon but the rain by night (d3377c28a, meant): 3.49 with it taken back. The black box under the storm darkened the sea's mirror too. Away from the storm the night sea is 6 to 7 over its sky with or without it: a task of its own.
- **The scripted run** passes; its number moved (ea95bebed826 to 0407e9b5a144) by 18e042a6a, meant: the wash's sheet falls 0.25 m a metre toward the sea and not 4 (Surf.cs, SheetFalls); with 4 put back the old number comes again.
- **Clouds high and fast: yes, the Mac shows them broken** (nothing new on, 360 m/s): toward the sun at 2500 m flat white slabs with straight edges, clouds in square blocks and dark boxes; at 300 and 1200 m away from the sun, none.
- **Not run on the Mac:** the lamp page's test (no playwright here).
- **Milliseconds, everything new, 2560x1440, two thirds | whole:** storm near 36.9 | 59.0, aboard 23.0 | 37.2, fair sea 27.1 | 43.3, deck 20.3 | 31.2, sunset 33.6 | 51.2, island 35.5 | 59.7, looking down 31.9 | 57.1, wreck's beach
  39.4 | 65.0, village by night 20.5 | 31.5, dock by night 31.9 | 51.5, surf 36.8 | 64.5, forest 33.7 | 57.1.

**After it, in this order (the curator, 25 December):** the PC's join of bugfix/broken-clouds, bugfix/the-village-by-night and bugfix/hole-in-a-small-island, when it is named; then stack/after-the-evening with look/plants-from-afar on it.

## Open, and not begun

- **The dock, the deck and the village by night: timed again, no change** (quiet, four starts each): with CloudTrace by the newer compiler 8, 20 and 14 in the hundred slower, a storm near 18 quicker; the two
  other jobs make no difference, so no split of the three helps (`unity/docs/shader-compilers.md`). Not tried: CloudTrace in both forms, the game taking the newer one when a storm is near.
- **The clouds that do not wait: closed** (24 December, by the newer compiler): fair sea 10, storm near 7 and sunset 6 in the hundred quicker, a storm seen whole 7 to 13 slower; `docs/research/sky-cost/clouds-that-do-not-wait.md`.
- **Fewer forms of each shader: done** (perf/fewer-shader-forms, merged into the evening's round): 3254 forms asked for became 2192 on develop, before the round's own cuts; `unity/docs/shader-compilers.md`.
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
