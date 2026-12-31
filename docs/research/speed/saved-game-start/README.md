# A saved game goes straight to where one was (brief 661)

Whoever goes on from a save is put where they were as soon as the ground there is solid. Before, the game made the small island a new game wakes on, waited until everything round it stood, home too, up to 60 seconds, and only then loaded.

**No Unity was here and nobody has seen this in the game.** The order of the start is plain C# with tests; that Unity follows it is read from the code and compiled, not tried.

## What the player waits for

Seconds until what one waits for is made, at a second start, by the game's own code under .NET on four cores. Two runs each; they differ by 0.2 at most. Unity's own part, raising it and making it solid, comes on top in both columns, and in the old one for every island round the wake-up island.

| Saved | Before | Now |
|---|---|---|
| at sea | 5.1 | **0.2** |
| on the island one wakes on | 5.0 | **0.8** |
| in the near village | 6.4 | **2.1** |
| on the forest island | 10.7 | **7.2** |
| in home's village | 5.2 | **4.9** |

- **At home little is won by this:** home is what one waited for before, and is what one waits for now.
- "At sea, before" is the time until home was made, for that was waited for wherever one was.
- A great city was not timed. Its wait is the city itself; what falls away is the wait for home before it.

## 1. The new order

1. Before the scene is there, the save is read and tells where one was (`WhereOneWas`): on the ship, on an own or a friend's raft, on the raft, in the canoe, or on foot. In the order the load itself uses.
2. The islands are raised round **that** place. The wake-up island is made ahead only where one was on it, home only within 3.2 km.
3. One is let in when the ground there is solid (`OpensAtTheSave`). Where people live its houses are waited for too, 20 s at most. At sea, over 6 m of water, nothing is waited for.
4. Two seconds more at most for the sight, and up to five for its shaders, as at a new start. The rest comes while one plays.
5. The load itself is the same as before, step by step.

**A boat left on a shore that is not there yet** is held still until it is; it would have sunk into the sand. Things on the ground did that already.

| Saved | Test |
|---|---|
| at sea, ashore, village, house, ship, great city, friend's boat, canoe | `core/Tests.Save/WhereOneWasTests.cs` |
| when one is let in, and that nobody is held for good | `core/Tests.Land/OpensAtTheSaveTests.cs` |
| four places on world 1's own islands, at sea, at home's dock: only the one island is waited for | `core/Tests.Integration.Starts/OpenedWhereOneWasTests.cs` |

In these tests a house and a village differ from open ground only by their houses being waited for; no test builds a house or a city.

## 2. Old saves

- The save is only read. A test asks all 55 versions and finds each unchanged.
- **The old way is taken, and the log says why** (`SAVE not opened where one was, ...`), for: versions 1 to 23 (the islands have moved since), a save of another world than 1, one with no place or a place that is no number, and one that will not read.
- Also as before: a new game, a start aboard, in a town, or straight to a friend.

## 3. Joining a friend with other switches

It stays a second start of the game. Why:

1. 109 switches are compared, for each changes the world, its people or what things do.
2. Most are read once, when their part is first touched, in some 86 places; afterwards nothing asks again.
3. The islands and the village are begun with them before the scene is there, so before one can have joined.
4. What was made with the wrong ones would have to be thrown away in every part, and one part forgotten means two players in two worlds with nothing to tell them.
5. The few that can change in play (the made islands, the weather's pace) are already taken from the host.

What could still be saved there: the second start makes the wake-up island though one goes to the friend. Not touched.

## 4. What stands on the screen

- Dark, with a word from the scene's first frame until one stands there: the city's name in a great city, *Your island is being made* ashore, *The islands are being made.* aboard. The thin line at the foot stays, and so does the honest line after two minutes. No new button.
- Before the scene, Unity's own splash is as it was.

## 5. From the files

| Row | Work | Read | On the disk | |
|---|---|---|---|---|
| an island's leaves | 0.9 to 3.3 s for each of ten kinds | 0.03 s | 0.9 to 1.3 MB each | **kept** |
| the loops of sound | 1.6 s, of it 1.2 a mountain of birds | 0.01 s | 1.3 MB | **that one kept**; the other eight are 0.4 s together |
| the ship's shapes | 0.3 s | | | not kept |
| the air's tables | 0.3 s | | | not kept |

The ship's 1.0 s in 655's table was mostly .NET compiling the code the first time; the third time it is 0.3.

`tools/make/island-files.mjs` puts what a start has kept into the build: the birds come along if they were asked for in that start, the leaves only of islands it came near. All ten kinds would be 10.4 MB.

## For the PC

1. Close the game. Copy the player's save folder (`save.json`, `kept*.json`) somewhere, once for each place you try.
2. Build the commit before this work, `536438397`, and this branch.
3. `node tools/measure/play/two-starts.mjs <old build> <new build> --from-save <the copied folder>`. Ten minutes, nobody at the keyboard. The row that counts is **one is put where one was**.
4. By hand, from a save on the beach at home: is the ground under you, is the raft where it was, not sunk and not in the air?
5. At sea under sail: do you stand on the deck from the first moment, does the boat ride the waves?
6. In a house of the near village: do you stand inside, on the floor?
7. In a great city: does its name stay until you see it?
8. On another island with the raft left on home's beach: sail home, is it still there?
9. Is the screen ever dark with no word for more than two seconds?
10. Log lines: `SAVE opens where one was`, `START at the save`, `SAVE one is where one was`. Send the log if any is missing.

## Right, not right, next

**Right:** all of `Tests.Save` (104), `Tests.Land` (373), `Tests.Sound` (365), `Tests.World` (123), `Tests.Integration.Save` (56), `Tests.Menu` (26), `Tests.Leaves` (23), and `Tests.Integration.Starts` (20, run whole before the last tidying; the ten on this start again after it). All 88 assemblies compile as Unity would; the lint has no errors. No shader was touched.

**Red in the tools' tests, and just as red on `stack/play-full-speed-5` without this work:** *every page's project compiles* (`tools/sea-bench/Inputs`, `tools/kit-bench/Meshes/ShipScene.cs`) and *every bench has a door* (`great-fall-page`).

**Not run:** the tests marked long, and the projects not named here.

**Not right, worst first**

1. Nothing ran in Unity. Likeliest to go wrong: the moment between the dark and the deck, and the boats held for their shore.
2. The first commit of this branch, `1091226b7`, breaks the build of `Tests.Menu`; the next one mends it. Do not take the first alone.
3. An island other than home and the wake-up one is begun when the scene is there, not before it: what stands on it is handed in by many parts in no fixed order, and begun too early it might lack its houses.
4. Home's village is still built as the scene begins, even with a save far away; the load puts things into it.
5. A boat whose place the save does not hold (neither raft, canoe nor ship) opens where the player stood.

**Next**

1. The forest island takes 7 s at a second start too.
2. Home itself, as 655 said.
3. Joining straight at a start: no wake-up island.

## Measured with

A small program made from `tools/click-to-beach/Program.cs`, not kept: it fills the disk once, then in a process of its own for each row makes the wake-up island, home and the saved one (before), or the saved one alone (now). The leaves and the birds: `dotnet run --project tools/click-to-beach -c Release -- <folder> 1 only "leaves painted|mountain of birds"`, twice.
