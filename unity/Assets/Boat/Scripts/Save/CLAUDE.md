# Save: the save as a plain snapshot (B16, B173)

## As a module (R25)

- **Is:** `Boat.Save` (R17): the save as plain values, its stores, the loose things' and the flax's records. Not what is saved from play (the player's `Play/`).
- **Faces:** `ISaveFormat`, `ISaveStore`. **May reference:** `Boat.World` (its `.asmdef`, held to `tools/work/modules.txt` by the lint), `Boat.Chances`, `Boat.Climate`.
- **Shaders:** none. **Tests:** `core/Tests.Save/` (`ChanceTests`, `StartNoticeTests`, `SaveWordsTests`, `SaveFieldsTests`: every field of a save of today's version (`Land/Tests/EverySaveField`, filled by reflection) written and read back by the core, and every field the core writes one Unity's `JsonUtility` writes too, B470; `SaveCompareTests`, B472; `SavesFoundAgainTests`: what a player finds again from an older or odd save; `KeepsItselfTests`, a played hour ended by force at every minute and every half-written file; `KeptSavesTests`; `RunMarkTests`) and `core/Tests.Integration.Save/` (`SaveGameTests`, `OldSavesOnTheGrownHomeTests`); its Unity tests in `Tests/`, its own test assembly `Boat.Save.Tests` (R26): `OldSavesTests`. **Scene part:** none.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs`; never touch the kept saves (`unity/Builds/saves-kept-0304/`) or the player's own. The rest of this file is its detail and its gotchas.

The save is `SaveGame`, plain C# built in the core (`core/World/World.csproj`) and tested there
(`core/Tests.Integration.Save/SaveGameTests.cs`). The menu (`Menu/PauseMenu`) only makes one from the world and
puts the world back from it.

- **`SaveGame`**: what is saved (the fields, in the order they are written), its version
  (`SaveGame.Version`, 56), the raft's building (`SaveGame.Beginning`, which
  `Castaway.Save` makes and `Castaway.Load` takes), the crew's places (`SaveGame.CrewPlace`), each thing's patches (`SaveGame.PatchesSaved`, found by `PatchesOf(thing)`: its name, `state` the patches' text from `PatchPack.SaveText`, and `dials` its `DialsRecord`; 22, X17), the crew's chart (`chart`, `ChartSaved`'s text; 23, H12). `Parse` reads a text: a newer
  version is refused (`Newer`), one that will not read is refused (`WillNotRead`), an older one
  is brought up to today's (missing fields at their defaults; before 7 the loom begins at the
  save's world; before 8 the pace's kinds are read by name from inside `pace`). `TorchesSaved`
  (9) and `MouldsSaved` (10) say whether the loose things hold the torches and the moulds.
  `Write` puts a save whole (to `<name>.tmp`, then in place, the old one kept as `<name>`
  without its extension plus `.bak` if it read). **A save that will not read is set aside, never deleted (B337):**
  `Write` moves it to `save.newer.json` (a newer version's) or `save.unread.json` (spoiled text), the next free
  number after if one is there (`save.newer.2.json`; `AsideOf`), and a backup that will not read is set aside the
  same way before it is written over (`save.newer.bak`). The save holds the game's version that wrote it (`game`,
  version 20, `Application.version`); `Refused` is the line the menu shows at the start when the save will not read
  ("Your save is from Boat 0.0.13, newer than this one (0.0.12). Start Boat again to update and play it. ..."; `WrittenBy`
  reads the version from a newer save). A save that fails says where and what to do (`NotSaved`: the folder for a
  file error, the exception to the log only); `SaveWordsTests`. `SaveGameTests.ASaveThatWillNotReadIsSetAsideNeverDeleted`. **The start's notice (B337):** `StartNotice` is what the menu says at the start: the refusal and,
  under it, the launcher's line (`UpdateLine`, the `-update-line` argument the launcher passes, T87; the launcher's
  project links this same file, so it lives here and not in `tools/update/`); the menu opens at the start only for a
  refusal (or to be pictured, `-notice-picture <file>`), the line alone waits for the menu to be opened. `StartNoticeTests`
  (`core/Tests.Save/`). `PauseMenu.Start` takes it (`StartNotice.Of`). `Read` takes the backup when the save will not
  read (`Broken`), never past a newer one; `Saved` is whether there is one to load.
- **The game keeps itself (#1730, `-keeps-itself`, on in a player's build):** `KeepingTime` says when (every five
  minutes of play at a quiet moment, `QuietMoment`; at the latest after eight; at once, within a minute, after
  `Faces/KeepSoon.Ask`, which whoever pays a job or a piece of the ship, sleeps a night, lands on a new shore or
  turns a chapter calls; never twice in a minute). `KeptSaves` keeps three (`kept.json`, `kept.2.json`, `kept.3.json`)
  beside the player's `save.json`, never over it, and is what the start and Load read: **the newest of all by its
  `when`**, one that will not read passed over (`Broken` said), one from a newer game never read past, and set aside
  before it would be pushed out. `KeptWriting` makes the text and the file on a worker, one at a time. A new field
  of `SaveGame` needs nothing more to be in the kept one; what is gathered must be plain values nobody changes
  after (a thing's patches as `Patches.Still()`, packed to text on the worker).
- **Whether it is saved as it is left:** `WorldToSave`, what `PauseMenu.InPlay` fills: never while the kept game is waited for or loaded,
  nor a friend's world; a first game once it has kept itself. **New game** keeps what was before beside it (`KeptSaves.SetBefore`,
  `before.json` and two more), and Load names it.
- **A save's pace, and a host's,** is taken by `Pace.UseOfAnotherWorld`: the great storm this machine's world is in does not come along.
- **A run's mark (#1730):** `RunMark` (`running.txt`: the process, when it began, its name) is written at the start and
  taken away at the end; one left is a game that stopped by itself: the menu's line, and `Player-prev.log` copied into
  `notes/`. A game started again by the one before, and one still running, are no crash.
- **`CrewToCome`:** the places of the crew a save holds who are not here yet, in every save until each is back.
- What it costs: `KeptCostTests` (`core/Tests.Integration.Save/`): a grown world 256,000 characters long is gathered in about
  1 ms in the core (3.6 while the patches were packed there), its text and file 12 ms more on the worker; the menu's
  Save does all of it, about 20 ms, on the frame. In Unity the log says it (`KEPT gathered in ...`).
- **`ISaveStore`** (the port): texts by name. `FileSaveStore` (a folder; the game's is
  `GameFolder.Path`, `PauseMenu.Store`; a file a virus scanner holds is asked for again, `HeldFile`) and `MemorySaveStore` (tests).
- **A save's `when` never goes back** (`KeptSaves.After`, `PauseMenu.Dated`): it is the clock's, or a second after the newest save there is where the clock was set back.
- **`SaveCompare`** (B472): two saves set side by side field by field, into every list's items, by the fields the
  text is written from; each difference a line with both values (`ownRafts[0].tiedTo: 3 saved, -1 after`), a field
  ignored by its path (indices written `[]`) and a number given a tolerance by its path or its holder's
  (`ownRafts[].at`). For the play run that loads a save and saves again at once (its Unity half waits for a Unity
  builder: B472's report). `SaveCompareTests`.
- **`ISaveFormat`** (the port for the text): `UnitySaveJson` (Unity's `JsonUtility`, set out on
  lines: what the game writes, as every save before) and `SaveJson` (the core's twin: the same
  text from the fields in order, and reading by name). `SaveTests.TheCoresTextIsUnitysText` (with `EverySaveField.Filled()` since B470; the land's
  `Land/Tests/`, it saves the land's things) holds the two to each other, and `TheCoresNumbersReadBackAsUnitys` 40,000 numbers: each the core writes reads back (by `JsonUtility`) within 2 steps of the last bit of what Unity's own text reads back to (the digits themselves are not held: below).
- **`Grisu`** (a double's digits): `JsonUtility` writes numbers by RapidJSON 1.1's Grisu2, not the
  shortest round trip .NET gives ("R"): its last rounding step reads past its table of ten powers of ten,
  so the last digit is often left one or two high (0.3f widened: `0.30000001192092898`, not `...896`; the
  float max: `3.4028234663852887e38`). `Grisu` is that Grisu2. What the read gives at the eleventh place
  (`PastTheTable`, 3,571,379,036) was found from Unity's own text: on 299,348 floats and doubles every
  word from `0xD4D73CDA` to `0xD4E699DF` gave Unity's text and no other did; past the eleventh any 32-bit
  word gives the same digits as none. **That word is not fixed:** it is whatever lies in memory past the table, and it changes from one Editor run to the next. After a restart of the PC (2026-11-20) 342 of 39,907 numbers were written otherwise by Unity than by the core (14 beyond the last digit), and Unity's own text read back to a different double for 143 of them (at most 2 steps of the last bit): JsonUtility itself does not keep a double whole. The Editor's Mono `"R"` does not always read back to the same double:
  pass a number's bits, not its text, when comparing.
- **The chart's own section (H10, H12, version 23):** `SaveGame.chart` holds the crew's chart as one text written by
  `ChartSaved` (`../Chart/ChartSaved.cs`) with its own `ChartSaved.Version` (3; a track a boat since #1665), parsed and brought up there; an older
  save's field is empty, which `ChartSaved.Parse` reads as `Empty`, a new chart (`ChartKept` says whether the save
  held one). `SaveGameTests.TheCrewsChartIsAFieldOfTheSaveAndAnOlderSavesIsANewChart`. The menu saves it from
  `CrewChart.SaveText` and loads it by `CrewChart.Load` (H11).
- **The home shape it was made on (C160, version 25):** `homeGrown`, whether the home island was the grown one
  (true in every save made now); an older save's is false, the smaller island (`HomeShapeKept` says whether the save noted it).
  `Lifted(onto)` moves every place the save holds of a body in the world (not the places on a boat's own deck: a mate
  or a loose thing aboard, `LooseSaved.Aboard`) through `onto` and counts those moved; a loose thing moved is marked
  moved, so it is dropped, not held still. The menu hands it `HomeLift.Onto` (`../LandPlan/HomeLift.cs`) when the save
  was made on the other shape (`../Play/CLAUDE.md`, version 25). `OldSavesOnTheGrownHomeTests` (`core/Tests.Integration.Save/`).
- **A save from before the forest island moved (0.0.13 and before, version 23 and under):** the forest island stood 25 degrees
  off the dock and stands at 160 now, in another shape. `OldWorld` (`../LandPlan/OldWorld.cs`) carries over what the save has there,
  `Person` for people and things, `Afloat` for boats (`Lifted(onto, afloat)`), before `HomeLift`; whoever stood on an island that is gone
  comes to by the dock. The first save written over an older version's keeps that one as `save.from-<its game>.json` (`KeptFrom`),
  never written over. `OldRaftTests` (`core/Tests.Integration.Save/`) on a save 0.0.13's own code wrote.
- **The ice the players broke (W07, version 26):** `ice`, the ice's `IceBreaks` text (its own version, 1): the
  meteors' bites out of the ice wall and the drifting ice they shattered; an older save's is empty, none (`IceKept`).
- **The freak waves met (B292, version 27):** `freakWaves`, each boat's name and the world's time it last met one (`FreakWaves.Met`), so a reload brings no second one inside the hour; an older save loads with none.
- **The ship's hatch battened (B417, version 28):** `shipBattened`, whether her hatch's tarred cover is on; laid again with her, quietly (no knock, no word); an older save loads with it open.
- **The ship's reef hole (B431, version 29):** `shipHoled`, the litres a second her struck hull lets in (her bilge's `holed` less a fire's share, `burnt`, which her burnt patches give again as they are loaded); put back after her water is poured in again, so a load is no free repair; an older save loads her whole.
- **The village canoe kept whole (B433, version 30):** `canoeTiedTo` (by `OwnRafts.PostNumber`), `canoeTieLength`,
  `canoeWater`, `canoeAnchorOut`, `canoeAnchorStone` (lifted with the home's ground) and `canoeAnchorOnBed`, put back by
  `PauseMenu.LoadBoats` after she is laid (`CanoeKeptWhole`); an older save has her untied, dry and with no anchor out.
  `SaveGameTests.TheCanoesLineAnchorAndWaterAreKeptAndAnOlderSaveHasHerUntiedDryAndWithNoAnchorOut`;
  `node tools/measure/land/landing.mjs canoe-tied` ties her at the dock, saves and loads in a fresh game.
- **The bites that came to nothing (#1341, version 31):** `chance.bitesHarmless`, the fishing line's count since the last
  bite that took, which the bite's bag (`-chance-bag`, off) raises its odds by; shared with the crew in the chance
  message; an older save's is 0. `ChanceBagTests.TheBitesCountTravelsToTheCrewAndComesBackFromASave`.
- **The chafed sheets (B512, version 32):** `chafedLines`, a `ChafeSaved` (here) for each
  worn sheet: the boat's name, the mast, its wear (1 frayed), whether it has parted and its knots (`ChafeKept`); an older
  save's are all whole. `SaveGameTests.TheChafedSheetsAreKeptAndAnOlderSavesAreAllWhole`.
- **The freak wave seen coming (B490, version 33):** `chance.waiting.settles`, when a moment settles at a time of its
  own (the freak wave's crest, in its last 15 s), and `freakWaves[].stormed`, a boat's time in a great storm since her
  last; an older save's settle by their kind and count from none. `FreakWaveTests.AReloadBringsNoSecondOneInsideTheHour`.
- **The ice aboard (W24, version 34):** `iceAboard`, an `IceSaved` for each bay of a boat with ice, straw, sawdust or a cover in it, by her
  name, and `iceTaken`, the drifting pieces blocks were cut from (`IceTakenSaved`); an older save has none (`IceAboardKept`). The menu does not
  fill them yet. `SaveGameTests.TheIceAboardIsKeptAndAnOlderSaveHasNone`.
- **The crew's wall (`-our-shelf`, version 54):** `wall`, `ShelfBook.Saved` (since when something hangs there, what was asked), and in each loose thing's own line `takenUp`, where, when and by whom it was first held; a thing the great storm laid down or home's people keep is `Stood` with slot -8 or -9 (`WallRests.Lies`, `Saved`); both left out of the text while empty.
- **The dam's lake (version 56):** `dam`, `DamKept.Text`: its level, the gate, the stream's flood and the old barge, by `Shared.Dam`; left out of the text while the lake lies as found.
- **The hour's moves (version 55):** `hoursHad`, `HoursHad.Text`: when the hour was last moved and from what, so that the sea after a load remembers what it did; left out of the text while empty.
- **The wings of the city above the clouds (version 46):** `wings`, `WingKeeping.Saved` through `Wing/WingHeld`; empty while both hang on their rack. A wing carried or in the air is saved on the rack and whoever flew it where they leapt.
- **The things between two players (version 48, `-between-two`):** `between`, `BetweenTwo.Saved` through `KeptText.Between`; empty while each is where it began. What is in a hand or in the air falls where it was as the save opens; a beacon lit and a mast in its crutches stay so.
- **The shores told of (version 44):** `shores`, `KnownShores.Text` (`-somebody-knows`: what was told, what lies half way, what was met). An older save has none.
- **The castle town's drawbridges (version 49):** `bridges`, `CastleBridges.Text` through `Shared.Bridges` (`Faces/Shared.cs`); empty while all lie down and none was drawn up within a day.
- **Two kinds of version 46:** on 24 December 2026 one line's 46 kept a wet parcel (`LooseSaved.wet`), the other's the first day still waiting (`firstDayWaits`). 47 keeps both; either 46 is read, what it lacks a dry parcel or a day that does not wait (`TwoKindsOf46Tests`).
- **The asks, the coins and what is earned (#1560, version 38):** `asks`, `AsksSaved`'s text with a version of its own (4: the ship's pieces paid for, `yard.paidAt`, beside the rest), through `Faces/KeptText` as the spoken lines go; a game without `-trade` hands it on untouched; an older save's is empty, a new start. With it `LooseSaved.gotAt`, when a thing was got, by which a fish spoils.
- **The crew's ship's story (#1655, version 36):** `shipStory`, `ShipStory.Text` (her name, keepsakes and last night), written
  whether or not she is laid; an older save's is a new ship. `ShipStory` reads its own text, so a new field there needs no new version here.
- **What the crew has and has paid for (#1560, #1655, version 38):** `asks`, `AsksSaved`'s text with a version of its own (the board, the coins, what is earned of the raft, the
  yard's `paidAt`), through `Faces/KeptText` as the spoken lines go; with neither `-trade` nor `-ship-made` it is handed on untouched. With it `LooseSaved.gotAt`, when a thing
  was got, by which a fish spoils.
- **The hands learnt (version 37):** `handsLearnt`, `HandsLearnt.Bits` (1 the left, 2 the right); `HandsKnown` gives an older save both once a third log is laid, and none before.
- **The freak wave coming (#1582, version 35):** `freakWaves[].sign`, the sign a boat's waiting wave was foretold by (without
  it the book settled the moment "Passed" at the first step after a load), and `rogues`, the rogue waves running in the
  water (`Meteors.Running`'s text, as a friend who joins hears it; through `FreakWaves.Running` and `RaiseAgain`, since
  the menu may not name the meteors); an older save's are none, its waiting wave passes. `FreakWaveSavedTests`.
- **The village's people carried (`-everybody-aboard`, version 42):** `carried`, `PeopleCarried.Text`, through `Faces/KeptText`; empty without the switch, and then
  no line of it, as the song's.
- **The new home (`-new-home`, version 41):** `newHome`, `RisingDeeds.Text` (who came ashore when, the timber brought), through `Faces/NewHomeKept`; left out while empty, as the song is.
- **The old song (`-song-in-pieces`, version 40):** `song`, `SongStory.Text`, through `Faces/KeptText.Song`. Empty without the switch, and then no line of
  the save's text at all (`SaveGame.WithNoSong`), so a crew with none of it has the save it had before.
- **The pegs in the rafts' rails (no version of its own):** `railPegs`, `RailPegPlan.Text`, a line a boat; no line at all while no peg is set. A save written without `-find-the-way` forgets them.
- **What was brought to the three far towns (no version of its own):** `farTowns`, `CityBookText`, through `Faces/KeptText.FarTowns`; no line at all while nothing was.
- **What the great storm left of home (`-storm-over-home`, no version of its own):** `ruin`, `HomeVillageRuin.Text`, through `Faces/RuinKept`; no line at all
  while no storm has come (`SaveGame.WithNoRuin`).
- **What the villagers have said (#1567, version 39):** `spoken`, the text of the village's `SpokenBook` (its own version, 1; `../Talk/`): which lines
  were said and when, on how many days each person was talked to, what the crew has done as they know it. Written and read through
  `Faces/KeptText.Words`, since the menu may not name the talk; an older save's is empty (`SpokenKept`). `OwnWordsTests.TheBookIsKeptByTheSaveAsText`.
- `LooseSaved` (`Save/LooseSaved.cs`) and `FlaxPull` (`Save/FlaxPull.cs`) are in the core too.
- **An assembly of its own, `Boat.Save` (R17):** on `Boat.World` only. `LooseSaved`, `FlaxPull` (from `Land/`) and
  `OldSaves` (from `Play/`) moved in. `FlaxPull` carries no Netcode marker: the network keeps its list as
  `ForceNetworkSerializeByMemcpy<FlaxPull>` (`Net/NetWorld.cs`), the same bytes on the wire.

A new field: add it to `SaveGame` (or its parts) at the end, raise `Version`, bring older saves
up in `Upgraded`, add the version to `SaveGameTests.OldSave` and `Expected`, and a line to
`../Play/CLAUDE.md`'s list of versions.

Checks: `dotnet test core --filter SaveGameTests` (each version from 1 to today's loads to the same
snapshot as the old code loaded it; the memory and file stores; the file written byte for byte
as the old menu wrote it); in the Editor `SaveTests` and the tools in `../Play/CLAUDE.md`.
