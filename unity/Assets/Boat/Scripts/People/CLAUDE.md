# The people: what makes a body alive (#149)

Code in `Assets/Boat/Scripts/People/`, plain C#; its files in `Assets/Boat/People/`: sixteen models (`.fbx`, `.png`), `Moves/*.bytes`,
`bodies.txt`, `people.txt`, `parts.txt`, `Crowd/*.bytes` and `Whole/*.bytes` (the same bodies as plain numbers, far and near, by `crowd_shapes.py`). All are written by `docs/design/studies/149-figures/people/making/` (`unity.py`, `ingame.py`), never by
hand. `Cities/` holds the nine cities' peoples and home's the same way (far shapes, `people.txt`, `bodies.txt`; `city_game.py`), packed for the great cities (`Resources/CityFolk`, below): `docs/design/studies/149-nine-peoples/README.md`. How to bring it up in Unity, step by step: `docs/design/studies/149-figures/people/in-the-game.md`.

## As a module (R25)

- **Is:** `Boat.People`: sums only. `PersonMouth` (a mouth from how loud a voice is; `VoiceEar`, `MurmurVoice`), `PersonLife` (breath, sway, blinks,
  eyes and head), `PersonFace` (the parts of a moment made one face) and `PersonFeelings` (looks eased), `PersonMove` and `MovePlayer` (the 68
  moves, read and mixed), `PersonPose` (the 53 bones, the two-bone reach), `PersonLaying` (all of it over the game's own pose), `BodySays` (what
  a body says by itself: the table, and what gives way to what), `PeopleRows` and `PeoplePicked` (people from numbers, and who gets whom); `PersonKin` (a child from both parents); the
  villages alive, below. Not
  the body in Unity: that is `../Play/RobotBodyPerson.cs` and `RobotBodyLife.cs`. Not the kneeling: `../Play/LowGrip.cs`.
- **A module of its own** and not the player's because villagers and hired hands will use it too, and they are not the player's.
- **Faces:** none; what it needs comes in as arguments. **May reference:** `Boat.World` (for `Seeded`), `Boat.Faces`, `Boat.Frame`.
- **Shaders:** none here: a near person is drawn by the game's own lit shader, the crowd by `../City/Game/Shaders/CrowdPerson.shader`. **Tests:** `core/Tests.People/`, held to the Python's numbers in
  `core/Tests.People/python/` (`making/ingame.py held-moves held-life held-actor held-reach` writes them again). No Unity tests.
- **Prove a change:** `dotnet test core/Tests.People`, `node tools/work/lint.mjs`; to see it, `making/beside.py` (a film, the Python's and
  this side by side) and `making/on_the_game.py` (the game's own poses).
- **Gotchas:** everything is in Unity's axes (left is -x, ahead is +z); the Python's are not (`spot` and `turn` in `ingame.py`). A bone's turn is
  from the arms-out stance the model is imported in, never from another pose. Ways to look are in radians, x to the person's own left.

## What a move may have

`PersonMove.Owns` says which of six groups it is a move of (hips, legs, trunk, head, each arm). `PersonLaying` then takes away what is not its to
have: an arm whose hand holds something; the hips and legs of a body that walks, sits, kneels or swims. There the back and head bend by as much
as the move bends them from standing at ease.

## The villages alive

How it lives, what it costs, and what a builder with Unity does next: `docs/design/studies/149-villages-alive/README.md`.

- **What somebody does** is an **act** (`PersonActs`, a row each: how they sit or stand, what each hand is at, what it holds), laid on a body by
  `PersonActing` (acts that move the same bones the same way are baked once), its fingers closed by `PersonHands`, its things from `PersonThings`. A new act is a row; look at it with `making/acts_shown.py`.
- **Who does which, when:** `VillageLife`, from each one's stays and walks. Six-second **beats** shared by a place; a matching gives no two the same act;
  one of a **circle** speaks and the others look at them. A town with no posts of its own goes by `TownAlive`. `LiveBody` adds the face, the eyes and the greeting.
- **`VillageLife` keeps what it worked out** (a beat's matching, who sits, a person's acts) and lends its lists: read what `At` gives before asking again, and make nothing new in it, for it is asked for every person every frame (`NobodyDoesAnotherThingTests`: a day's acts to a fingerprint).
- **What is drawn:** `CrowdCost` says whole, baked or plain by distance; `PersonWhole` (one mesh with the hat, one without, one without the head), `CrowdMesh` (one a build), `CrowdBake`
  (each act's bones as numbers a shader reads) and `CrowdDrawn` (a row a person). The numbers are held by `CrowdBakeTests` and `HomeVillageAliveTests`.
- **Gotcha:** seat height is the floor's, not the bone's; an idle arm on a low seat goes through it unless the act `KeepsLow`.

- **On a rolling deck** (#1631): a `LiveNow` with `tipped` set stands by that turn and not by its `turn` alone, and `bends` is its back's lean (near bodies only).
  `mood` and `feels` lay a feeling over the act's own look (near bodies only), `wet` draws them in dark clothes where the drawer has a wet row (`VillagePeople.GetsWet`).
  An act's `stride`, `stoops` and `leans` are its gait: whoever walks it divides the metres by `stride` too, or the feet slide.
  The crossing's acts are rows of their own (`ActsAboard`, hands `HandsAboard`), in `PersonActs.Of` but not in `All`.
  So are those of somebody in a canoe (`PaddlingHands`): `PaddleStroke` has the stroke as plain sums, which the hands, the paddle, the boat's answer and the dip's sound all read; `PaddlingTests`.
## The great cities' own people (`-city-clothes`, #562)

- `CityWardrobe` reads one city's file; `CityActs.kits` is a row an outfit (its trades, what it carries, stands with and works at); `CityFolk` says where each is, turned to whom, and which of four figures by distance; `../City/Scene/CityFolkDrawn.cs` draws them with the crowd's shader.
- **After a change to an act's move, a figure or `Cities/`**, pack again: `dotnet core/PeoplePosed/bin/Release/net8.0/peopleposed.dll city-kept <near shapes> <cities>` (near shapes: `making/city_game.py near`). A new thing in a hand is a case in `ThingsInTown`, at most `Most` triangles from 13 m on.
- See it: `making/city_sheet.py`, and the ashore bench's `--city lived --clothes`. Held by `CityClothesTests`.
- **Gotcha:** a build whose load is part of its head (`Build.loaded`) shows it only in a `TownHold.Head` act.

## People alive, everywhere they are dressed (`-city-clothes`, #566)

- **Who is drawn where:** great cities by `../City/Scene/CityPeople.cs`; every town kept in a file, the city in the cave, the one over the clouds, the caps' town, the yard round the ship on her slip and the ship's own hands by
  `../City/Scene/TownDressed.cs` (one a city, each part says every frame who stands there; `TownDress` says which wardrobe a place wears and what a pose is as an act; `../City/Game/OthersDressed.cs` the yard and the ship). A new place with people: a row in `TownDress.wears`.
- **A wardrobe** is `making/wardrobes.json`, `Cities/<city>-*.bytes`, a row in `Cities/stuffs.txt` (its cloaks' cloth, what it rakes and digs in) and `Resources/CityFolk/<city>.bytes`: `city_game.py far <city>`, `rows`, `near <folder> <city>`, then `peopleposed city-kept <folder> <city>`.
- **Faces:** the nearest six carry three shapes a point (`FolkFace.Shapes`), read only by the look `Crowd person talking` (`CROWD_FACE`, a material kept as a file).
- **Work:** `WorkStands` puts what a tool comes down on before whoever is at work, in their own measure; somebody at work keeps one act and one place. No room before them (`FolkAsked.cramped`): another act. In a kept town nothing is put, the town has its own things.
- **Weather:** `FolkWeather` says who has a cloak on and whose hood is up; the cloak is a mesh of its own (`core/PeoplePosed/PersonCloak`), made on the card at the first drop. The day's rain sends the idle home and hurries who walks (`Talk/CityCrowd`, by `TalkTowns.SkyOf`).
- **No two alike:** `FolkCut.Handed` hands out outfits from where everybody stands through the day; a cut is an outfit with or without its hat.
- **Villages and castle:** `LighterFolk` (one file, `peopleposed less`) gives each a figure of 430 triangles past 13 m, one of 44 past 45 m, and says how far their soles sink; `VillageCrowd` draws them. Pack again after a change to `Crowd/` or `CastleFolk/Far`.
- **Held by** `PeopleAliveTests`, `CityClothesTests`, `TownDressTests` (`core/Tests.Islandmaker`). **Seen by** `making/city_sheet.py` (`<city>:today,now,work,rain,wind,less`, `<town>:today,now`) and the ashore bench's `--city lived --clothes [--city-rains]`.
- **Gotcha:** a new test file is not run until it has a row in `core/Tests.props`.

## People in the rain (#578, `-city-clothes`)

- **A cloak is cloth:** `CloakLaid` lets it fall over a body at an act, `CloakBake` keeps every fold of every act as numbers a shader reads (`CROWD_CLOAK`, a material kept as a file), an outfit at a time on a worker at the first drop; the wind moves the hem in the shader. What of the body lies under it is found at packing (`core/PeoplePosed/CloakUnder`).
- **Rows:** the acts of rain are `ActsInRain`, their hands `HandsInRain`. Whoever has a cape of their own puts no cloak over it: the last column of `Cities/stuffs.txt` (pack again after a change).
- **Who goes where:** `../City/Look/RainCover` finds what is dry from the shapes the city is drawn from, `../Talk/UnderCover` sends people there and back over the day without the day knowing; whoever sits with no roof near gets up. `RainSpell` says when it began and ended.
- **A stall is covered:** `../City/Look/StallTops` reads the goods' tops and lays a sheet, `../City/Faces/StallCloth` throws it on and takes it off by the clock, `../City/Scene/StallClothsDrawn` draws it, for stalls somebody keeps as the rain begins.
- **Fewer triangles near:** `core/PeoplePosed/PersonSeen` leaves out faces nobody can see, `PersonLess.Near` thins the rest and never the eyes and brows (`CityPacking.NearMost`, `MiddleMost`).
- **The villages' own people:** `../IslandMaker/City/Grounds/OrdinaryDay` (dawn, noon, supper; one line in `PlaceList`: `Peopled()`), standing where `StandingRoom` says. Counted and looked at with `village-folk <key>`, `village-folk eyes <key>` of `core/Islands`.
- **Seen by** `BENCH_SHOWER=<seconds since the first drop>` (`BENCH_SHOWER_ENDS`) of the ashore bench, `BENCH_CLOTHES=1` of the kit bench, `making/city_sheet.py`'s `act=<name>=<wind>=<build>`. **Held by** `PeopleInRainTests`, `UnderCoverTests`, `StallClothTests`, `OrdinaryDayTests`.

## The villages' supper and their rain (#595, `-city-clothes`)

- **Who, where, when:** `OrdinaryDay` (`../IslandMaker/City/Grounds/`) seats a ring round a fire, a household round a cloth or, where `Peopled(longTable: true)`, a long table (`Supper`), and says when each comes from their door and goes in (`TownVisit`); `RainRuns` says where each runs in the rain, over any floor (`IUnderfoot`: `StandingRoom` for a village's plan, `TownWalkedKept.Underfoot` for any kept town), by `FootWays`.
- **All of it is in the town's file** (`TownFolkKept`, `TownKept.Format` 3, the cave's 4): the game never asks a place's `wears` or `lives`, which work the plan out (the tundra: 43 s). After a change to any of it run `town-keep` for that town again.
- **At a moment:** `../City/Scene/TownMoment` (where, which way, how far on), `SupperFire` (how high it burns, smokes, hisses), `ActsAtSupper.Now` (what the hands do). All from the clock and the rain's beginning, nothing remembered: test them so.
- **When the rain began** is `RainBegan`'s to say (from the weather itself, the same for everybody), kept a town at a time by `RainWatch`; the great cities go by it too. Never by when one saw it.
- **Company:** in the great cities `UnderCoverTogether`; somebody within `Beside`.
- **Drawn by** `../City/Game/SuppersInWorld` (things, light, flames, the crew's bowl: `BowlGiven`). A people's bread and dish: a row in `Resources/CityFolk/suppers.txt`.
- **No two alike:** a look's dyes come from its city's own cloth (`CityWardrobe.Dyes`), and `FolkCut` picks the one least like the neighbours'.
- **Seen by** the kit bench with `BENCH_CLOTHES=1`, `BENCH_SHOWER=<seconds>`, `BENCH_SHOWER_ENDS=<seconds>`, `--flames soft,3`; `village-folk <key>` counts, `village-folk supper <key>` says where to stand. **Held by** `TownMomentTests`, `OrdinaryDayTests`, `UnderCoverTests`, `RainAfterTheFirstDayTests`.

## Everybody in one mesh (#607)

- **`CrowdTogether`** holds a crowd's one mesh: a **slot** is one figure's corners, taken by whoever wears it this frame; `CrowdRow` is a person's seven numbers for the shader (`_CrowdRows`); a **set** (`CrowdSet`) is a draw. `CrowdSight` says who is in the picture and which shadow squares a shade falls in; `Parted` groups the shades (`DrawWorth`: how many triangles a draw is worth).
- **`HeldTogether`** does the same for things: held, worked at, a supper's, a bowl. Anything else a town lays by its people goes through `TownDressed.Lies`.
- **Who decides what is drawn:** `CityFolkLaid` (cities and kept towns), `VillageCrowdLaid` (home, the castle, aboard). `../City/Scene/CrowdTogetherDrawn` and `HeldTogetherDrawn` only hand over.
- **Gotcha:** never give the crowd's shader a form for many at once: a build leaves it out where no kept look asks. A new word of it needs a material kept as a file in `Resources`, and a line in `CrowdTogetherTests`.
- **After a change to `CrowdPerson.hlsl`:** the same in `core/PeoplePosed/CrowdRead.cs`, then `tools/people-draws/shader.mjs`. **Count:** `islands people-draws`. **Held by** `CrowdTogetherTests`.

## Making way

Behind `-people-make-way`; the study, its film and what a builder does next: `docs/design/studies/149-make-way/README.md`.

- **`PeopleMakeWay`** is given everybody's place by the clock (`IWayPeople`, `LiveWay` for a `VillageLife`), the players and a frame's time; `Of(i)`
  says where person i is drawn (`WayAside`). A person's own time runs `behind` the clock when they waited, so the walk, its feet and its turns
  are the clock's at that second; what they stepped aside is a plain offset. With nobody within 8 m it is exactly the clock's.
- **Order of a frame:** `Ask` (who is near), `Placed`, `Neighbours`, then each in turn `Notices` (seen, met, a sign), `Goes` (which side, wait, call),
  `Chosen` (a few ways tried when the wished one runs into something), `Held` (never nearer, never into a wall), `Shown`.
- **`WaySigns.All`** is the table of signs: a new one is a row, and a case in `WayBody.Lay` if the body does it.
- **`WayGround`** of the caps and the stilts is a file (`Assets/Resources/Ways/`, made by `make-way grounds` of `core/Islands`: make it again when the
  town changes); the home village's is made at the start on a worker (`City/Game/TownWayGround`).
- **Prove a change:** `dotnet test core/Tests.People` (`PeopleMakeWayTests`, `WayBodyTests`), `MakeWayWalksTests` in `core/Tests.Integration.Islands` (500 walks, 30 s);
  `make-way walks 100 caps` lists what went wrong and when, `make-way one caps <seed> <person>` follows one person through it.
- **Gotcha:** the clock itself walks some people through each other and through a few things; near a player they part, farther off they do not,
  but in a village with `-village-weather`: there `NoneThrough.Settle` parts them in the day itself (a bend, a wait, a step aside and back, a seat come to once it is left, 0.5 m between any two), all but a child in a lap.
  Where the ground is too narrow for that it gives up under half a metre (`Left`, `left`), but where two would touch (`Touches`) it tries again with one of them well sooner or later.
- **Gotcha:** sliding along a wall can turn a step back toward the player it was held off: `OffThePlayers` has the last word on a step, after `Held`.

## Across machines

Nothing is sent. Every pick (a blink, a wait, a mouth shape) comes from the person's own seed, and what `BodySays` is told each machine sees for
itself. A new row in its table must be something every machine knows; if only one does, that one has to send it.
