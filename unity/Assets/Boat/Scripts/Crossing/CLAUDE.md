# A crossing: somebody always knows a shore, and something lies half way (`-somebody-knows`, off; on with `-all-new`)

## As a module (R25)

- **Is:** `Boat.Crossing`: what a crew meets on the way to a shore somebody told it of. Not the words (`../Talk/`), not the rules
  (`../Goals/`: `ShoreSigns`, `HalfWay`, `KnownShores`), not the whales (`../Life/Whales/`).
- **Faces:** it fills `KnownHere` (the talk's), `ViewSeats`, `KeptText.Shores`, `Shared.ShoresTold` and `ShoreDone` (the world's). Named by none.
  **May reference:** its `.asmdef`, held to `tools/work/modules.txt` by the lint.
- **Shaders:** `Shaders/ShoreSign.shader`, `SeaRock.shader`, `SeaRockFoam.shader`, `SeaGull.shader`, `RockLight.hlsl` (the clouds' shade on rock and foam, by the sea's own sums: change with `Sea.shader`'s `cloud` and `Weather`). **Tests:** `core/Tests.Crossing/`; the rules' in `core/Tests.Goals/` (`HalfWayTests`,
  `KnownShoresTests`), the words' in `core/Tests.Islandmaker/` (`TalesTests`, `TalkRoundTests`), the arm's in `HomesAliveTests`. **Scene part:**
  `Editor/CrossingPart.cs`, an object that holds the signs' shader: the scene must be laid again once.
- **Prove a change:** `dotnet test core/Tests.Crossing`, the lint, `node tools/check/unity-compile.mjs --shaders ShoreSign`, and the pictures:
  `node tools/sea-bench/crossing.mjs docs/design/studies/half-way/views.json <folder>`.

## How it goes

1. **`KnownIsles`** (plain, made once on a low worker): every island of the world with its kind, its signs, whether the stormy seas hold it, and,
   asked one at a time, whether anybody lives there. Only with the made islands (`-made-islands`).
2. **`SomebodyKnows`**, on the machine that keeps the world: when anybody of the crew is within 700 m of a shore, that shore gets the nearest one
   the chart does not say was landed on (`KnownIsles.Next`), and half way there lies one of six things (`Way`). It stays the same until that shore
   has been landed on. The book (`KnownShores`) is one short text: sent whole when it changes and every 10 s, and saved (`SaveGame.shores`).
3. **Who tells:** home's people and the two by the fire (`../City/Game/VillageTalk`, `TalkRound.ByTheFire`), the homes of the ordinary islands
   (`HomesPeople`), the near isle (`NearPeople`), a great city's people (`CityTells`, words only). Where nobody lives, the log at the view
   (`SeatsAtViews`, with `-island-plants`) faces that shore.
4. **The signs** (`ShoreSignsShown`, `ShoreSignCards`): drawn over the seven nearest shores that give one now, by the world's clock alone. A sign nobody
   can see (a smell) has no row in `ShoreSigns` and is never promised. A shore's cloud is the sky's own (`LandCloud`), never cards: it is promised only over an
   island that has one (`ShoreSigns.Seen`). A new sign: a row there, a look here, a picture.
5. **The six** (`HalfWayShown`, `HalfWayShapes`, `SealsAt`, `SeaBirds`): seals, a mast, a cask, a canoe, gulls; the sixth, a whale, is
   the whales' own and only with `-whales` (on with `-all-new`). The cask gives a length of cloth (`LooseKind.Cloth`), a third of a sail. What a hand does goes to the keeper (`SomebodyKnows.Hand`, `ShoreDeed`).

6. **The first signs of the three far cities** (`-hear-of-the-cities`, off; `docs/design/studies/how-one-hears-of-the-cities/`): `HeardPlaced` works them out once on a low worker by the rule (`../Goals/CitiesHeard`,
   `FarPlaces`), `HeardShown` lays them (`HeardShapes`: the fish and the net by home's dock, the marks and what is in use half way, the ribs on the reef; `HeardStar`: the low star, by the shore signs' shader).
   Once the ship floats: the star with its path on still water (`HeardStar.Path`), and on the way from the last shore the crew lay at, one thing that goes to the city by itself (`HeardBetween`, `BetweenShapes`, `GoesByItself`): a kite, a raft
   with its lamp warm, a line of fish; near the mountain a second kite down on the water. The mark is a seat before a stone with a hole, on the shore that looks to the city (`HeardPlaced.Shore`). A hand takes nothing from them yet.
   Nothing is sent or saved: it is a sum of the seed and the clock. No city stands at those places yet; who raises one hands its place to `CitiesHeard.Of` and the signs follow. The words: `../Talk/CityHeardWords`.
   Tests: `HeardPlacedTests` here, `CitiesHeardTests` (Goals), `CityHeardWordsTests` (Islandmaker). The log: `HEARD ...`.

7. **What stands on the way** (`-sea-on-the-way`, off; `docs/work/reviews/sea-on-the-way/`): the rule is `../Goals/SeaOnTheWay` (which ways, how close, the five orders), `SeaLaid` lays a world by it, `SeaLaidNear` hands over what is near from a
   worker, `LaidLook` says how it is drawn, `HalfWayShownOnTheWay` draws it beside the six. A thing on the way is a `ThingMet` with its number in `laid`, never in the book: nothing is sent or saved. Its stone is on the sea's list
   (`SeaDangers.Kind.Rock`), so a hurry stops before it as before land. Never ask `WhaleRoads.Nearest` of a whole world: each place takes seconds the first time (`SeaLaid.Stands` asks of what is near).
   **The rocks** (`Rocks/`; `docs/research/looks/rocks-at-sea/`): `SeaRockOf` says which stands at a place (its form, its sea's stone, its name), `SeaRockForms` the thirteen outlines as flat-sided stones, `SeaStones` the one stone of a sea,
   `SeaRockBody` breaks them in beds and joints for the cliffs' `RockSkin`, `SeaRockMade` makes three finenesses, `SeaRockFoot` the map of the foot, `SeaRockFoam` the white water's sheet, `SeaRockDrawn` draws them (`Resources/Sea rock.mat`, `Sea rock foam.mat`).
   The sheet's corners are carried by `SeaDisplace`, so it lies on the drawn sea: `_RockLies` is measured from the sea's own object, not the scene. A thinner neck than twice `shape.core` breaks through: `NoneLosesItsHeadToABrokenNeck` holds it.
   The arch is one mass with an `ArchHollow` cut through it, smooth near the hollow; every form's top metre or so belongs to one bed (`SeaRockBody`, `LidDeep`), or thin slabs lie on it like lids. Close by the stone has the cliffs' own middle size (`RockMiddle.hlsl`).
   **The foot** (`docs/research/looks/rocks-at-sea/third/`): every form but the shelf and the seals' rock widens toward the water (`SeaRockShape.flare`), as much as it lacks to be as wide there as the rock over it (`SeaRockForms.Lacking`), then the notch;
   blocks that fell lie in the water (`Mason.Fall`, `fallen`). `TheSeaCutsANotchAndNotAStem` and `NoBoardFloatsBesideTheFoot` hold it. The surf is the sea's own froth (`FoamFroth.hlsl`), strong by where the swell stands at each corner (`wash`: crest and back) and the side it strikes (`strikes`), nought in a near calm (`Force`);
   spray bursts on cards round the stone (`SeaRockFoam.Bursts`), which face the eye and have no size while none is thrown. What a dot costs: `crossing.mjs <views> <folder> --count` (needs `spirv-dis` on the PATH).
   **The shelf's sign** (`_RockTide.w`, form `Shelf` alone): the swell heaps up over it and breaks, the water beside it is pale, nine gulls stand on it (`SeaBirds.Standing`) and go up as a boat comes. The sheet has three finenesses (`SeaRockFoam.Sheets`) and sums only waves its corners can carry
   (`Carried` in the shader); count them with `sea-on-the-way white <world>`.
   **The gulls** of rocks and masts are `GullShape` by `Resources/Sea gull.mat` (instancing kept in the file), when the switch is on; else the plain ones of `BirdShape`.
   Seals, masts and boats wear the rocks' shader (`SeaThings`), for the sky's light along their edge. **The fisher** (`FisherAtNight` the rule, `FisherDrawn` in the game, `../Boats/Seated/` the body): one of the game's people, out from dusk to dawn, turns to a crew within 70 m, answers a raised hand
   or a voice (`Shared.SeaLion.loud`, the one place a voice's loudness is handed on). Their file `Resources/Sea fisher.bytes` is made again after a change to `Assets/Boat/People`: `sea-on-the-way fisher <the repository>`. A tall rock's name is said with the way (`KnownHere.Board.Passes`).
   Pictures: `tools/sea-bench/crossing.mjs`, `laid: "sea:x:z:turn:form:stone:seed"`, `sealsea:`, `mastsea:`, `fisher:...:seed:seconds since hailed`; the rounds' lists: `views.mjs` in `docs/research/looks/rocks-at-sea/second/` and `third/`. Tests: `SeaRocksTests`.
   Tests: `SeaOnTheWayTests`; the count of every passage: `core/Experiments/SeaOnTheWay`.

8. **Two shores and their questions** (`-three-hours`, off; `docs/work/reviews/three-hours/`): `ShoresHeard` (plain) works out who is told of next, on a worker, and writes it into the book; the second shore is kept under `KnownShores.OtherOf(home)`, a question under its shore's number
   (`KnownShores.Asked`, only then is the text version 2). The words are `KnownHere.Two`'s, said by `../Talk/TalkRound` and `../Talk/HomeAgain`; what is given back is drawn by `../City/Game/NearKeptShown`. Tests: `ShoresHeardTests`, `TalkRoundTests`, `NearKeptTests`; the walk: `core/Experiments/ThreeHours`.

9. **What one could point at** (`-somebody-comes`, off): `SightsFromTheRaft`, handed to `../Talk/SeaSight` by `SomebodyKnows`: the first stone of what is laid, what lies half way, islands, trade ships, the two villages' shores. Whoever sails along points only at these.

## Finding the way (`Way/`, #129, briefs 535 and 536)

What of it is in play, behind `-find-the-way`: the peg in the rail and the shell on its cord (`../Boats/CLAUDE.md`), the streams' signs (`../Sea/CLAUDE.md`), the green under a cloud and the taller swell (`../Sky/CLAUDE.md`). This folder is the page's and the trial's:


- `WayPassage` is one passage from home to a low island 8 to 12 km off, `PassageSigns` what sea and sky say at a place and a moment of it (and
  what home says of itself), `WayTools` the sun board, `WayRaft` the raft whose bow wanders and the friend who holds it. Plain C#.
- Seen and played: `node tools/way-page/make.mjs`, then `tools/way-page/out/finding-the-way.html`. Tried by scripted sailors:
  `dotnet run -c Release --project core/Experiments/FindingTheWay`; in the game's own worlds, air and birds: `core/Experiments/WayInTheGame -- passages` (some five minutes). Why each number is what it is: `docs/research/finding-the-way/README.md`.
- Tests: `core/Tests.Crossing/FindingTheWayTests.cs`.

## Gotchas

- Both players must start with the same switches, `-whales` too: the keeper's chooses.
- Everything is in the world's metres in the book and in the scene's on the screen (`World.InScene`, `World.Near`).
- The wreck has no bank under it: the sea's bed there is as deep as anywhere, and past the hull there is only blue.
- A canoe in tow does not slow its boat: it follows on a line each machine works out for itself.
- The Debug page: "Sail to what lies half way: ..." puts the raft 600 m short of the next thing not met yet; the row is there once a shore has been told (home tells one as a crew comes near).
