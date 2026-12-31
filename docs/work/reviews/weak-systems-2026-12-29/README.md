# The five weakest modules, made better (#1789, 29 December 2026)

**Since then:** brought under the evening's stack and round 30, with why `EveryWorldStartsTests` never ended and the list for Unity: `under-the-stack.md`.

Land, city, boats, player and the island maker, worst first, each changed in small commits on `chore/1789-weak-systems-made-good`.
**All five are better and all five are still under 5.** What others reach into land is less than half of what it was
(571 to 267), and so is what the cities reach out for (398 to 153). What still holds the scores down is size and how many
modules each one uses, and that needs modules cut apart, which this round did not do.

There is no Unity on this machine: everything compiles as Unity compiles it, and the plain tests pass, but **nobody has yet
seen the changed game**. "What to look at" below is the list for the PC.

## Before and after

`node tools/work/health.mjs`, on `develop` at `341d2ced` and on the branch. Lines are the module's own.

| module | score | lines | uses | others reach in | it reaches out | statics |
|---|---|---|---|---|---|---|
| land | 1.0 (0.9 before the floor of 1) → 1.5 | 33,167 → 33,191 | 21 → 21 | 571 → 267 | 33 → 30 | 82 → 76 |
| city | 2.1 → 2.4 | 64,803 → 64,475 | 29 → 29 | 11 → 11 | 398 → 153 | 87 → 83 |
| boats | 2.9 → 3.7 | 24,341 → 24,362 | 20 → 20 | 83 → 28 | 43 → 34 | 51 → 43 |
| player | 3.3 → 3.8 | 14,898 → 14,907 | 23 → 23 | 47 → 45 | 92 → 58 | 45 → 23 |
| island maker | 4.1 → 4.4 | 185,219 → 185,112 | 12 → 11 | 5 → 5 | 2 → 2 | 58 → 46 |

No other module fell; nine rose by 0.1 to 0.4 (faces 6.1 → 6.5). The whole branch is 315 lines shorter, the game's own C# 494.
Three of the five are a few lines longer, because code moved into them from where it did not belong. Of the statics, 27 fell
only because a switch read once is now `readonly`: right, but the cheapest points here.

## Land

**Wrong:** 571 reaches from outside, most of them for one question: how high is the ground here, and which island is this.
Everybody asked `Islands.Instance`, the component that raises the islands, and so needed all of land.
Four places kept their own copy of "is this island still raised". Three fires (near village, new home, small places) and four
stands of plants were near copies. The cities asked for the player through land's own face.
**Right:** the ground is asked of a small face in the land plan, below everybody; a thing made four times is made once.

**Done:** `LandPlan/GroundHere` (seven questions, worn by `Islands` itself, so no layer between), asked by about 80 files.
`GatheringFire` for the three fires, `StoodPlaces` for the four stands. Thirteen questions about the player moved from land's
face up to `IHere`. The castaway's skips say their common part once.
**Testable now:** whatever asks for the ground, with a made-up ground and no Unity (`GroundHereTests`).

## City

**Wrong:** it uses 29 modules and reached into them 398 times. Four components, 500 lines in all, did the same thing:
put the ship to sea before a place. Two towns each had their own quay start and their own opening veil. Eight classes in the
faces' module each kept one text for the save.
**Right:** a place to sail to is a row in a table; a kept text is one kind of thing.

**Done:** `SeaStarts` (the table, plain) and `SailTo` (the one component), 197 lines; `QuayStart`, `OpeningVeil`; `Faces/KeptText`
in place of six files and halves of two more; the ground and the player asked as everybody asks.
**Testable now:** where each start lies and whether the water is open there (`SeaStartsTests`); what a kept text does when
told, loaded, saved and reset (`KeptTextTests`).

## Boats

**Wrong:** to lay any boat on the sea one asked the crew's own rafts. The ship was looked up in a dozen files, each with its own answer for no ship. A story switch
(`ShipUnlocked`) that nothing ever set still had code behind it. The pause menu knew the raft's fields one by one.
**Right:** a boat lays itself; the crew's ship is asked for once; a raft says what a save keeps of it.

**Done:** `BoatAfloat.LayAt`, `OwnRafts.TheShip` and `ShipAfloat`, `RaftSaved`; the unset switch and its code deleted.
**Testable now:** nothing new. These are still Unity's components, and the rules inside them were already plain.

## Player

**Wrong:** 45 statics: the frame's phases, the blows of the poles, where one may rest in the village. One could not have two
of them, nor a fresh one for a test. It asked the village and the islands for what the plan knows.
**Right:** things with a life are objects.

**Done:** `FramePhases` and the poles' counters are instances; `RestingPlacesKept` is plain; sound asks the sea's face for the
swimmer, not the player's class.
**Testable now:** when the village's places to rest are worked out again and when kept (`RestingPlacesKeptTests`).

## Island maker

**Wrong:** it used the wing (a flying thing) for one file of shapes, so 17 test projects compiled the wing for nothing. A made village was handed in
by three near copies. One switch and six statics held six roofs.
**Right:** it makes islands and knows of nobody who flies over them.

**Done:** `WingMade` moved to the cities' game side, where the wing is drawn; `HandedIn` for the three; the roofs one list.
**Testable now:** the island maker, the land plan and the sky without the wing.
Its 185,000 lines are most of what is left in its score; they are plans and recipes, not wiring, and I left them.

## Proved

- Every project of plain tests, on the branch. What fails, fails on untouched `develop` too:
  `NoGroundDrawnOverTheSeaOnTheBoneCitysIslandLooksLikeTheSea` (every day) and the long `EveryOtherPlaceIsReadAgainTheSame...("cap-landing")`,
  whose kept file is over its limit by the same 63,630,675 bytes on both.
- The long tests that name something changed: the whole voyage played (`TheWholeVoyageTests`), the plants on home, the storms, the played crews, the towns read
  again. All pass but the one above. **Not finished:** the long
  `EveryWorldStartsTests`, stopped twice with no answer (after 40 minutes, and 30 of its worlds after 28). The everyday tests of the starts pass.
- `Tests.Integration.Islands` does not fit in 16 GB at once, so it ran in six parts. Two things to know when doing so: with the long tests in the same
  process as the rest, ten of `GrownDressingTests` and `HomePlantedTests` fail, on `develop` the same ten, and pass alone (something static is left behind by
  another test); and `InPlayTheWorkerGivesAnIslandItsOwnShape...` waits 30 seconds and fails on a busy machine, alone it takes 4.
- The tools' tests: the same five fail as on `develop`, see below.
- `unity-compile.mjs`: all 79 assemblies (the Editor, a Windows and a Mac player). `lint.mjs`: no errors. No shader was touched.
- A second reader, a program with none of my context, compared old code with new, every merged copy line by line. It found
  three measuring tools (`bell`, `save-again`, `landing`) still calling the old way to lay a boat, which no compiler sees, and one place where a
  sailor already gone could be asked for. Both are mended. It found nothing a player would notice in ordinary play.
- `develop` moved by two merges while I worked (#1825, and the tools' red tests); the branch merges into it with no conflict. The two together are not tested.

## Not quite as before

Only with start switches or the Debug page:

- With more than one far place switched on, all the "Sail to" rows go while one is under way (before, only its own).
- With two start flags given together only the first runs (before, both ran and pulled at the ship).
- The stem start's log line names the ship. No tool reads it.

## What to look at on the PC

1. The evening fire in the near village, at the new home and on an island with a few homes: flames, light, smoke, and out at the right hour.
2. Plants near and far on home, on a made island and in the forest: none missing, none jumping as one walks.
3. Save aboard the raft, start again, load: raft, village, song, asks and rests as they were.
4. One start each: `-door-start`, `-spire-start`, `-stem-start`, `-pool-start`.
5. The bench: no work was added to a frame, but that is read from the code, not measured.

## Found and left alone

- `Village.seed` stays 1 in a world of another seed, and the own rafts and the arrival of the storm ask the home plan with it. Perhaps a real fault in other worlds.
- `BeachFire` is read by nothing in play.
- The tools' tests: five fail on `develop` as they do here (`kite`, `turner`, `clouds`, `shaders`, `under`): the pages were not made again after the rules changed.

## For the curator to nod at

- `tools/work/modules.txt`: the island maker may no longer use `wing`.
- `tools/work/bases.txt`: the faces' limit is 1,660 lines, from 1,750, and one row for `KeptText` where six stood.
- I did not write new kept scores (`health.mjs --write`): that belongs to the merge.

## What comes next, by what it would bring

1. **Loose things as a module of their own.** 76 of the 267 reaches left into land are for them, and 2,235 lines are theirs. A face over them now would
   only rename the reach, since `Loose` itself is land's.
2. **The castaway's start and the village** the same way (39 and 40 reaches). With the first this takes land's reaches under 120.
3. **The city's four assemblies each a row in the map.** They are apart already (look, faces, scene, game); the map calls them one, so the score cannot see the walls.
4. **`ship` is one file with some nineteen exceptions in the map.** It belongs in boats.
