# The notes for 0.0.14, line by line (2026-12-24)

Held against what goes out: `stack/1224-next` (425fef304) with `batch/pc-2026-12-24` (6299ca627) on top, with every part of `AllNew.Parts` on. "True" means: in, and on for everybody, by the
code, its tests and `docs/work/in-play-list.md`. **It does not mean seen:** there was no Unity here. A half counts as false. The sentences are those of the notes as they were (425fef304), shortened; the
notes in `next-release.md` are mended by this table.

**The notes: 168 sentences, 140 true, 21 half, 7 false, so 28 mended or taken out. The message: 7 lines, 5 true, 2 false.**

## Seen on the PC, 24 December, in the build that goes out (195c33c6c, 0.0.14)

RTX 4080 SUPER, Ryzen 7 7700X. A friend's computer is slower.

| What | What was seen |
|---|---|
| It starts in ten or fifteen seconds | One can move 9.6 to 14.9 s after the click with the islands' files beside the game; 23 s the first time after the setup |
| The islands' files go out with it | 93 paintings, 4 files of rock; a second start makes none anew |
| The setup, and that it updates itself | 202 MB, installs in some seconds, a link on the desktop and in the Start menu; an update of 0.15 MB found, taken and begun by itself in 21 s; its own uninstaller leaves nothing behind |
| An old save comes along | The forest island's of 0.0.13: thirty seconds dark with *Your island is being made*, then on the beach by the raft; the first day does not wait in it; the old file is kept beside |
| A friend who joins stands beside you | Out of their own game at the second village, by the menu and the code, over the internet: beside the host within half a minute, in one voice channel. Straight from the start of Boat too |
| The first day waits for the raft | Pushed off after half an hour: set out at 13:24, tied up at 17:43 with the sun four degrees high, the squall and the broken mast 83 m off the dock between |
| People in the village, seen from the water | Some eighteen round the fire in the evening, two and a child on the dock by day |
| Nothing private in the files | None in 564 |

## What it is

| Sentence | Where | |
|---|---|---|
| You wake on your back, a crab looking at you, smoke on the horizon | `CayPlan.Wakes`, `CayShore.CrabAt` (`-cay-made`) | true |
| Somebody camped here, and never says so | `CayCamp` | true |
| Build a raft, sail to the smoke, people under it; raise a hand and they tell you something | `HomeVillageAlive`, `VillageTalk` (`-people`, `-talk`) | true |
| Every island beyond has woods, animals and somewhere to land, some a farm with a light | `AshoreTable`: animals only on the ten planted kinds; an ash garden or a salt pan has no woods | half |
| Far to the east a stone arch the evening sun goes down through, and an old song says so | 42 km due east, `-evening-door-rock`, `SongPieces` | true |
| Bring a friend and a voice | `Net/` | true |
| All of it is on by itself | `AllNew.TheNormalGame` | true |

## The island you wake on

| Sentence | Where | |
|---|---|---|
| The wreck lies in the surf, a rag of sail blowing | `CayWreck` | true |
| Terns, crabs, a dead fire, a bed of leaves | `CayTerns`, `CayCamp`; there is one crab | half |
| Look for the knot | `CayCamp` | true |
| Pull the raft up with both hands, she stays | `PulledUp`, `PulledUpTests` | true |
| Left half in the water she floats off and lies again further round | `RaftRound`; but never on this island (`OnTheWakingCay`) | half |
| Go and look for her sail | the same | half |
| The frame shows two gaps the size of a log | `RaftBuilding`: two of six logs are in, four are missing | false |
| The logs lie on the sand where you can see them | `CayPlan.LogsLie` | true |
| The first half hour is fair | `FairStart.Minutes` 30 | true |
| After that the sky is the world's own | the same, over by 45 minutes | true |

## The village

| Sentence | Where | |
|---|---|---|
| Twenty-four people live there | `HomeCast`, `HomePeopleTests` | true |
| Work by day, home at dusk, the fire in the evening | `HomeVillageAlive` | true |
| They step aside for you | `-people-make-way`, turned on by `-village-weather` | true |
| Raise an empty hand to somebody a few steps away | `VillageTalk`, within 5 m; the notes never said which button (the middle one) | half |
| They hum, and the words are written beside them | `TalkHum`, `WordsShown` | true |
| Not the same thing twice in an evening | `SpokenBook` | true |
| They know the weather | `VillageSky` | true |
| In a shower things come in and everybody goes under a roof; fog lamps; the gong, doors barred | `VillageRain`: one child never goes in | half |
| By the way up from the dock hangs a board with jobs | `VillageTrade` | true |
| Take a slip, bring it, lay it on the mat, coins in the dish | `TradeInPlay`, `CrewAsks` | true |
| The stall sells a sail, later a rack and a shelter | `HomeStall`, `HomeStallTests` | true |
| Now and then an ordinary storm comes over home | `StormsAtHome`, `StormsAtHomeTests` | true |
| High cloud and swell, the gong, a seat in the sail house | `HomeStormFolk.SailHouse` | true |
| No house falls; what lay low may be gone or further along | `StormTakes` | true |
| Once, much later, a great one comes | only when the old song is followed (`RuinBegins`) | half |
| It is not like the others | `HomeStormInPlay` | true |
| When everybody sits, time passes | `-sit-together` | true |
| It stops when something needs you | `Hurry.Why` | true |
| The first evening they sing one line, and nobody knows the next | `VillageSings`, `SongPiecesTests` | true |
| Five far cities each keep a line | `SongPieces` (two of them the same one) | true |
| Home is many times bigger, a ridge, broken cliffs | `GrownHome`, `-broken-cliffs` | true |
| You can walk into every home, the ground is worn | `-home-village-made`, `-trodden-ground` | true |
| A cloud sits on the peak | `ForestCap` | true |
| The path, the breadfruit at the first bend, the flat stone, the way down to the stream | `HomeWalk`, `HomeWalkTests` | true |

## Your boats

| Sentence | Where | |
|---|---|---|
| The raft begins bare and becomes a home | `RaftEarned` | true |
| What is dry on a raft burns | `RaftFire`, `RaftFireTests` | true |
| The logs do not | the same | true |
| There is a jar by the bow | `BoatHandlesLaid.Bailer` | true |
| The big ship is built where you can watch | `SlipInPlay` | true |
| You pay a piece at a time and she grows until she goes down | in a session only the host can pay (`Shared.Keeper`), and she waits for a raised hand | half |
| She is a home: goose, cabin, galley, stern lanterns | `ShipMade` | true |
| The whole village can sail in her, and call to you along the deck | they come only after the great storm; the call is a friend's voice (`-deck-voice`), not theirs | false |
| The crow's nest sees a reef long before the wheel | #1711 | true |
| Call down; S and the oars back her | `Handle.Use`, `WheelOrders` | true |

## Beyond home

| Sentence | Where | |
|---|---|---|
| Islands of all sizes, a few vast | D63 | true |
| Each has its own woods, plants, footpaths; farms and villages on some | as above: not all have woods | half |
| Children run down, somebody tells you one true thing | `HomesAlive`, `HomesTalk` | true |
| Seven kilometres to the north-north-west is a second village | 7,400 m at 335 degrees, `NearIslePlaceTests` | true |
| Twelve people live there | `NearCast`, `NearVillageTests` | true |
| Keep the wooden fish under the wooden tern | `NearIsleFinds`, `NearVillageMade` | true |
| Strange islands: ash, mushrooms, whales | `Biomes` | true |
| Animals ashore: goats, crabs, bats, fireflies | `AshoreTable` | true |
| Walk at them and they run; creep and they may not | `AshoreLife` | true |
| Your chart shows where you are only in sight of known land | `ChartCrew`, `NoArrowAtSeaTests`; the raft has no chart, it lies in the village and by the ship's wheel | half |
| Out of sight there is no arrow | the same | true |
| See known land again and the way is drawn in | the same | true |
| People tell you of shores, and point | `Tales`, `ShowsTheWay` | true |
| Something lies half way more often than not | `HalfWay`: six things, each met once, and only on ways of 4 km and more | half |
| Some footpaths end at a seat | `ViewTrails` | true |
| It shows you something the shore does not | `TrailsInWorld` | true |
| On a pine island a day's sail away, a gorge | 24.5 km, over two hours by raft; a day is 20 minutes | half |
| Cliffs are old, dark and grown over | #1661 | true |
| Pale and bare, stones still come down; a crack first | #1661, some six seconds | true |
| Half way across something large may come up | `Whales/` | true |
| There are things people only tell of | `-legends`, `-dinosaurs` | true |
| A shadow too wide for any bird | `RocPassing` | true |
| Tracks that glow | `UnicornIsland` | true |
| One island where the ground shakes | `Dinosaurs` | true |
| Bring a torch | `PackHunt` | true |
| Each great city has its own lights | `CityNights.Own` | true |
| The Evening Door: arch, waterfall, a bay for a village | `-evening-door-rock`, `-new-home` | true |

## The sea and the sky

| Sentence | Where | |
|---|---|---|
| Clouds: gold in a low sun, a sea of them under you from a high place, fog | no hill one can stand on was found to stand over them | half |
| The day before bad weather, fine combed cloud | `-cirrus-combed` | true |
| One steady light before the stars | `EveningStar` | true |
| A few brilliant ones, fainter the longer you look; some show the way | they come as the night deepens, not by looking | half |
| The sun takes more than a minute to set | from 7.5 degrees up it takes 78 s (`SlowSun`: a third of 0.3 degrees a second); the old sun 26 | true |
| The sea is a truer blue, torn foam, a glow at night | `-sea-blue`, `-foam-torn`, `-sea-glow` | true |
| Turquoise, nets of light, footprints | `-beach` | true |
| Under the water it is clear | `-under-clear` | true |
| Behind a high island the wind dies | `WindShadowTests` | true |
| You see it on the water first | `-wind-shadow` | true |

## What your hands can do

| Sentence | Where | |
|---|---|---|
| A board of four charms by the foot of the dock | `CharmShelfPlan` | true |
| One in one hand, close the other, aim, let go | `CharmHands` | true |
| Every boat has a fishing line at the stern | `TrailedLines` | true |
| Sometimes there is a fish on it | `FishingLine` | true |
| A spare oar and a boat hook fend off | `PolesHeld`; both lie on the dock | true |
| Knocked down, and a friend can pull you up | `HelpUp` | true |
| Friends cannot hurt each other unless the host turns that on | `HostRules.PlayersHurtPlayers` | true |
| Fire spreads now, to huts and to boats | `VillagePatches`, `FireAcross` | true |
| Rain and buckets put it out | the same | true |
| Lie down on a bed | `Sailor.InBed` | true |
| When everybody does, the night goes by quickly | `PassingTime` | true |

## Out at sea

| Sentence | Where | |
|---|---|---|
| Oars always make way, boats sail faster | B354, B362 | true |
| Storms are discs with an edge, steered round, and a front warns | W30, #1612, #1518 | true |
| Whirlpools roar before they pull | `Whirlpools` | true |
| The masthead glows before lightning | `MastLightningInPlay` | true |
| The forest island has cliffs and a waterfall, south-south-east of the dock | `ForestBearing` 160 | true |
| North-west a valley island with grass fires, far north a wall of ice | `ValleyBearing` 315, `Ice/` | true |

## Together, saves and the menu

| Sentence | Where | |
|---|---|---|
| Many fixes for playing together | the log | true |
| The game keeps itself every few minutes | `KeepingTime`, five to eight, `KeptSavesTests` | true |
| It goes on from the newest save, and saves when you leave | `KeptSaves` | true |
| Load and New game are in the menu | `PauseMenu` | true |
| To see the new beginning, choose it | the same | true |
| An old save comes along | `OldRaftTests` | true |
| Saved on the forest island: all of it moved along | `OldWorld` | true |
| The old save is kept beside the new one | `Save/CLAUDE.md` | true |
| Installed with its own setup, the game updates itself | `tools/update/Launcher` | true |

## Known

| Sentence | Where | |
|---|---|---|
| Starting takes a minute or more | #1708: on the Mac 12 s, 39 the very first time; the PC says "as fast as the old one" | false |
| The picture is dark, a thin line grows, leave it | `IslandsBeingMade` | true |
| A squall short of the village can break the mast | `Castaway.GustAt` 120 m | true |
| It is meant to: hold on, lower the sail, or row | the same | true |
| There is a new mast at the village | `VillageMast` | true |
| The second village does not answer a raised hand | `NearPeople.Tells`: one of them tells you of a shore, once unasked and again to a raised hand. No other talk (#1724) | half |
| The big ship from the Debug page | `PauseMenuDebug` | true |
| An old save opens in the new islands; you wake by the dock | `OldWorld` | true |
| A friend's hands can stop a little short | nothing found that says so today | half |
| In a crowded place at night the picture may slow | #1647 | true |
| A raft roped to the ship can come loose after a load | mended, 89a73dbd4 (#1574) | false |
| The setting sun is sometimes drawn twice | mended, 8a75f5f22 | false |
| A machine that struggles makes the picture lighter; the menu can say no | `PictureRungs`, `PictureWatched` | true |
| On a Mac or a weaker card the clouds are simpler | `CloudsChoice`; this version is for Windows alone | half |
| High detail draws them in full | the same | true |

## Getting it, the beginning, together

| Sentence | Where | |
|---|---|---|
| Windows, 64-bit | `WindowsBuild` | true |
| `Boat-stable-Setup.exe` installs it, Start menu, up to date | it does, but **it does not lie on the page the zip lies on**: `release.mjs` puts it on `anweather/boat-releases` | half |
| Or the zip; that copy does not update itself | `release.mjs` zips the build before the launcher | true |
| "Windows protected your PC": More info, Run anyway | nothing is signed | true |
| It opens on the whole screen, Alt+Enter | `ProjectSettings` | true |
| No words on the screen but a ring | what people say is written beside them | half |
| Esc opens the menu, Keys lists every key | not F6 to F9 | half |
| WASD, Shift, Space, C, the mouse | `MenuWords.Keys` | true |
| The mouse buttons are your hands | the same | true |
| The frame lies in the shallows | `CayPlan` | true |
| Four more logs, a mast with its sail | `RaftBuilding`, `CayPlan.LogsLie` | true |
| One at a time, the logs first, then the mast | `RaftBuilding.Takes`, `RaftBuildingTests` | true |
| Take hold of the raft to climb aboard | `HelmWords` | true |
| Rope W, tiller A/D, the rowing place, the post at the bow W and S | `Handle.Use` | true |
| Tip far enough and you slide off | `Play/CLAUDE.md` | true |
| Hold on | the same | true |
| Smoke by day, fire by night | `ForestBeacon`, the village's fire | true |
| The village has a dock | `IslandPlan.DockHead` | true |
| F6, F7, F8, F9 | `Castaway.Update` | true |
| In a session they are the host's | `Castaway` | true |
| Space at the boat's edge, a dive | `OwnDive` | true |
| A breath lasts half a minute | `BodyNumbers.breathLasts` 30 | true |
| Hang on to a boat's side, both hands and W | `OwnHang` | true |
| Someone aboard pulls you up | `Play/CLAUDE.md` | true |
| Host online gives a code | the button says **Host** (`PauseMenuTogether`) | false |
| A friend types it and presses Join | **Join with a code** first, then the code | half |
| Both need this version, both are told | `NetSession` | true |
| Windows may ask about the network | Windows' own | true |
| The save is the host's | `MenuWords.HostSaves` | true |
| If it stops, host again and each finds their place | `PauseMenuLoad` | true |
| Voices carry as far as a voice does, online only | `Net/CLAUDE.md` | true |
| M mutes you | `MenuWords.Keys` | true |
| The horn carries further | `HornFar` 260 m | true |
| F10 | `PlaytestNote` | true |
| In that folder | `GameFolder`, anweather, Boat | true |
| Send us that folder | | true |
| If Boat stops by itself, the menu says so | `RunMark` | true |
| Everything is a first pass | | true |
| The first crossing takes about six minutes; F7 skips it | 3 min 20 s in `sailing.mjs trip`, 3 min 26 s in Unity, both from under sail | false |

## The message

| Line | Where | |
|---|---|---|
| The first since November, on that page | 0.0.13 is of 27 November | true |
| Download `Boat-stable-Setup.exe` from the bottom of that page | that page (`anweather/boatgame`) gets the zip alone; the setup goes to `anweather/boat-releases` | false |
| "Windows protected your PC" | nothing is signed | true |
| Start it from the Start menu, it updates itself, delete the old folder | `Program.cs`; saves do not lie in the game's folder | true |
| Your saved game comes along, New game begins again | `OldRaftTests`; New game asks to be pressed twice | true |
| Everything new is on | `AllNew` | true |
| Esc, Play together, Host online | the button says **Host** | false |
