# The fourth play build, read once more where its pieces meet

Brief 633, 31 December 2026, branch `bugfix/fourth-build-read`, on `stack/play-full-speed-4`. **No Unity was here: all of this is read, tested and counted, nothing was seen.**

**In short.** Every merge of the day was read for what git could not join by itself. The code of the pieces met well; what was missed is nearly always the same thing: **a list that a newer piece had to be on, and was not.** Nine faults are mended, each a commit of its own with a test that fails without it. None needs the network's or the save's number raised. The kept rock on the disk is made anew once, as the build does anyway.

## Mended

| | What a player would have met | Where the pieces met | Now |
|---|---|---|---|
| 1 | The weaver is out at sea with the crew, and at home moves things on the crew's wall all the same: on 5 of 12 days | the wall (608), somebody who comes along (599) | whoever is away touches nothing and is sent for nothing |
| 2 | Joining a friend by the button, every island is made anew, minutes of it, each time, though the disk has them | islands kept on the disk, start words | join code, start hour, who hosts and the order of the words no longer count: only what changes the land does |
| 3 | On a first visit the clefts in far cliffs stand open, and fill with fallen stone as one comes near; after the next start they are filled from afar. 94 of 303 pieces of one island | no place that holds (601), rock kept on the disk | filled from the first look |
| 4 | The host leaves after a night that waited for the late boat, and the friend's sun jumps, by up to 5.3 hours | the late boat, the host gone | the sun stays where it stood |
| 5 | A friend joins, and their own late boat comes with them into the other's world; who was along, the wall and the wings of their own save wait to be read there as well | late boat, passengers, wall, wings; the list of what a friend's world drops | all four are on the list |
| 6 | Grass goes on standing under the new wall until one has walked six metres | the grass's map (605), the wall (608) | the map is laid again at once |
| 7 | Nothing yet: with a third who comes along, the raft remembered days for two. The third would have stopped the raft's rule | somebody comes along, second round | room for each |
| 8 | Nothing in the game. **On the PC a check that picks the great cities' tests, or those of the places that hold a player, beside another stopped with an error before any test ran** | two new test projects, the solution's list | both are in it, and a test says when one is missing |
| 9 | Nothing in the game: the kept prints of 39 islands were red, and nobody could tell what had moved | the great cities' ground (606), the list of fields added since | the field is on the list, and all 39 are green with their old numbers: the merge moved nothing of these islands |

## The switches that were never on together

Of the switches the nine start files use, 25 pairs were never on together in any one branch before this build:

- **`-last-boat`** with city clothes, clouds at once, no stripes, our shelf, sea on the way, somebody comes, three hours, torn falls, woods at dusk. The pair with sea on the way is in no start file.
- **`-torn-falls`** with clouds at once, first evening, our shelf, sea on the way, somebody comes, three hours, woods at dusk.
- **`-our-shelf`** with city clothes, clouds at once, no stripes, somebody comes, woods at dusk.
- **`-somebody-comes`** with city clothes, clouds at once, no stripes, woods at dusk.

**What was asked of them:** the test of everything together, with the words of these nine files; worlds 1 to 24 laid out, each new thing at home against each other (wall, leading marks, coal, beacon, mast, hoop, hens' pole, late boat's lamp, whoever asks to come along); and days 1 to 4 of world 1 walked by everybody, fair and with a shower.
**Right:** nothing stands in another thing. The wall is 6.7 m or more from all of them. Wall, errands and late boat together make nobody jump who did not before. No form of a shader that is needed is left out of the build by the new words. The torn falls, the clouds and the clothes share no state with what they are new beside.

## Two players, and a save

**Right:** every new field of the save is written and read; the network's numbers and the length of the wall's text hold; raft, bell, city doors, eggs, dog and wall go one way for both. After mends 4 and 5 the host may leave and a friend may come without either's world leaking into the other's.
**Not tried:** two machines.

## Doubtful, not mended

| Where | What a player would see | Why it was left |
|---|---|---|
| `PassengersInPlay`, after the host has gone | somebody who comes along says a line they have said before | the host does not tell what was said; it needs a new line in the network's text |
| The late boat's thing handed over, after a load | anybody hangs it on the wall, not whoever brought it | who brought it is not in the save |
| `OwnRafts.LeftAlone` | the bell fetches a raft with somebody aboard who came along, though the words say it leaves such a raft alone | it asks for the crew only. Perhaps better so: else a raft with the weaver on it could never be fetched |
| Joining a friend | for up to 3 seconds one's own passenger is still seen | mended by itself, short |
| Home after a shower, 15.45 to 15.49 h | Vikir moves 4.5 m in one step; Pogok and Kemu 2 m | was there before this build |
| Start files 5, 6, 7 and 9, and 1 against 2, 3 and 4 | the first start of each is slow: each makes its own rock on the disk | their words do change what is made or may; a longer list of words that do not is a risk without a run |
| World 17 | no leading marks and no late boat | no place for them there; the game goes on without |
| 14 places in the castle town's cliffs, a pit at home at (71, 132), gravel behind the Valley Island's falls, a grey patch of mist there | as the build's own read me says | known, not looked at again |

## For whoever puts the build together (613)

- **All of `bugfix/fourth-build-read` can be merged as it is.** `unity-compile` builds all 88 assemblies.
- **Point 8 of the build's "What is not right" is wrong.** `-storm-over-home` is on in all nine files: a built game has all of D66's parts on. What the storm does to the wall can be met; the storm only comes when the story or the debug page brings it.
- The kept number of the rock in `StartsQuicklyTests` is another, for mend 3. With the clefts not filled the old number comes back to the bit.
- `-last-boat` with `-sea-on-the-way` is in no start file: sea on the way is in file 8 alone.

## Proved

- **Everything together,** with all nine mends: 27 of 27 green. Of its new tests, each fails without its mend.
- **58 more test projects whole:** 7,572 tests green, 2 leave themselves out. They were built between the first mends, not after the last; the classes each mend touches were run again with it.
- **The great cities' tests,** which no run of the solution had held: 353 of 353 green. The places that hold a player: 16 of 16.
- **The land:** 960 green, 5 leave themselves out.
- **The island maker and the islands: not whole.** 2,229 of 2,844 and about 1,710 of 2,110 ran, all green, the 53 of the first evenings among them; then the time was up.
- **The kept prints:** home in 20 worlds and 19 near isles, on this branch. The 20 cities were the same to the bit here as on the cities' own branch; with the mend all 20 are green there, and the one asked again here is too.
- **Code files crossing to the browser:** green when run alone. Beside the other tests it had been stopped for lack of memory.
- `unity-compile`: all 88 assemblies. `lint`: no errors.

## Not done

- 615 tests of the island maker and 397 of the islands, and the longest ones: the hills of every worn island in worlds 2 and up (world 1 is green, in 21 minutes), and the tests marked long. **Let the PC run them before a release.**
- The tools' own tests after the first 195.
- No shader was changed, so none was built.
- Not looked at: what Unity itself does with any of it.

## Ten places where the PC should look first

Each as start file, place, right, wrong. The first three are the joins no test here can see.

1. **File 1, home's village by day, turning slowly.** Right: grass up to the paths, bare on them, under the wall and on gravel. Wrong: grass standing through the wall's floor, or a line where the grass's map ends.
2. **File 1, 21 h, the fire, then the moon.** Right: each throws its own shade. Wrong: the fire's shade gone or turned: fire and moon share new shadow layers.
3. **File 4, the river's falls from 5 m.** Right: water in lumps and drops before rock. Wrong: pink, or a sheet and lumps both at once. Upright gravel behind it is known.
4. **File 2, the castle town's cliffs from 100 m on a first start, then nearer, then after a second start.** Right: the same clefts filled each time. Wrong: a cleft that closes as one comes near (mend 3).
5. **File 1, two PCs: the friend joins by the button, twice.** Right: the second time the islands stand in seconds. Wrong: "making the islands" from the start again (mend 2).
6. **File 9, two PCs, the first evenings: the host leaves after the late boat has come.** Right: the sun stays. Wrong: it jumps (mend 4). Look also whether the friend still has a late boat of their own world (mend 5).
7. **File 1, take the weaver along, and leave a friend at home by the wall.** Right: nobody touches the wall for the weaver. Wrong: a thing moves by itself (mend 1).
8. **File 1, ring the bell while the weaver alone sits on the raft out at sea.** See which seems right to you: the raft comes with the weaver on it.
9. **File 1, the wall in a great storm brought by the debug page.** Right: its things lie in the wreck and down the wind. Wrong: things in the air, or on the wall and in the wreck both.
10. **File 5, 6 or 7, a road down to the water in a great city, with people on it.** Right: roads meet at one height, people take the stairs. Wrong: somebody walking over the edge between two levels.

Before all of them: **`node tools/check/picked.mjs` on this branch starts at all** (mend 8).
