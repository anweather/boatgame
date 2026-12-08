# The city kinds' catalog (`Boat.CityKinds`, C102)

## As a module (R25)

- **Is:** `Boat.CityKinds`: the catalog of the great cities' kinds (the user, 2026-12-03, "A city kind composes seven
  parts", `docs/work/RULINGS.md`; the study `docs/design/studies/city-kind/README.md`, its round 1). `CityKinds.All` holds
  the nine records (`CityKind`, in `Faces/`), one a city theme, in `CityThemes.All`'s order, and joins each part's id to
  where that part lives today. It is the one place a city's id is written, beside that city's own kit. **Is not:** any
  part's data. Since C111 the game reads it for one join: a city's night as drawn (`CityKinds.NightOf`: its night look
  with its people's day's hours), through the city's faces (`CityFaces.Nights`, filled in `City/Game/CityFacesFilled`).
- **Faces:** none of its own; the record and its words are `Faces/` (`Boat.CityKindFaces`), below every part.
- **May reference:** `Boat.World`, `Boat.CityKindFaces`, `Boat.IslandMaker`, `Boat.Talk`, `Boat.Goals` (its `.asmdef`,
  held to `tools/work/modules.txt`'s `citykind` row by the lint). It stands over the parts it joins; only the city's game side references it (C111, the study's arrows: the game hands kinds on).
- **Shaders, scene part:** none. **Tests:** `Tests/CityKindsTests.cs`, run by the core (`core/Tests.Citykind/`, a row in
  `core/Tests.props`) and by the Editor (`Boat.CityKinds.Tests`): the nine kinds are the nine themes in order, every part's
  id found where the part lives, only the plan and the ground shared (and the one night every city has so far), every
  building of a theme its kit's laid need in the kit's order with every number the plan reads (C104), every kit meeting its
  plan's demands (`EveryKitMeetsItsPlansMustAndNeeds`: its `Must` roles among those its plan lays and in its needs, every
  role the plan lays, an inn and a workshop of its house's size in its needs, a rib wall's kit building its pieces), and the
  plan rules one a shape at 8, 6 and 3 m (C104); `CityPlanTests.EveryRoleItsKitMustHaveIsLaidByItsPlan` (long) holds a laid
  plan to its kit's `Must`.
- **Prove a change:** `dotnet test core/Tests.Citykind`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs`,
  `node tools/check/picked.mjs <base> --run`.

## The record and the joins

| Part | Its id today | Joined by | Where it lives |
|---|---|---|---|
| Plan | the shape's name (`SpineAndRibs`) | `CityKinds.Plan` | `CityLayout`, one method each in `CityLayouts`; its rules (street widths by rank, places, wall, terrace, the roles it lays) its own data by shape, `CityPlanRules.Of(layout)` (C104); its quarter words and open uses still in the city theme, `CityKinds.Theme` |
| Kit | the kit's id (`bone`, `salt`, `cap`, `rookery`) | `CityKinds.Kit` | `KitBuildings.All`; its types are the one list of the city's buildings (C104): the theme's `buildings` are its laid needs, in its order |
| Ground | the theme's terraces and levelling in words: `level`, `terraces-3m`, `as-it-lies`, `uncut`, `afloat` | `CityKinds.GroundOf(theme)` | the plan rules' `terrace`, the theme's `levels`, `uncut`, `afloat` |
| Hinterland | the theme's id | `CityKinds.Hinterland` | `Hinterland.Kinds` |
| People | the day's id (the voice's) | `CityKinds.People` | `CityDays.All` |
| Night | `warm-windows`, the same for all nine until a city's own night (chalk's, its round 15) | `CityKinds.Night` (its `NightLook`), `NightOf` (a `CityNight`: that look with the people's day's hours, `CityDay.lit` and `lightsOut`; C111) | `CityNights` (the looks), `CityWindows`, `CityLamps`, `CitySkyline` (drawn by them) |
| Voice | the voice's id | `CityKinds.Voice` | `CityVoices.All` (written from the compendium's `voice.json`) |

A kind's id is its city theme's (`chalk`, `cone`, `grid`, `bone`, `giant`, `stilt`, `caps`, `cliff`, `hulks`); its name and
home ground are the theme's, and the test holds them so.

## Gotchas

- **A city's id written outside the catalog and that city's own kit fails the lint** (`tools/work/rules/cityids.mjs`):
  compared, switched on, used as a key or as a call's lone argument, or named by a `const string` (and that name then
  checked). 52 at C102 in 18 files; C103 took them out (0) and turned its `Fails` on: each per-city choice is now its
  part's data (the theme's `open` uses, the plan rules' `wellShrine`, `gateYards`, `innFire` (C104), `ownBiome`, `firstWhereFits`,
  `nearestOnGameSeed`, `breaksShips`; the hinterland's `beds` and `settlements`) or the kit's face (`IKit`, below). A
  const whose name ends in `Biome` is a biome's id, not a city's (`WorldSites.GiantBiome`).
- **A kit reached by its type** (C103, the same rule): a type at the top of a kit's own files (`BoneKit`, `BoneWall`,
  `VillagePlan`) or a look in a kit's name (`"bone.kelp"`) named outside the catalog, that kit and the kits' folder
  (`Scripts/IslandMaker/City/`) fails, but as many times as `tools/work/cityids-known.txt` lists a file (115 in 13 at
  C103: the city's fronts, ground, houses, stairs, wall, the hinterland and its four look files), a list that only
  shrinks (`node tools/work/lint.mjs --cityids-known` writes it). The plan's people and the game's doors, rooms, windows
  and people reach the kit only through its face: `KitBuildings.Face(city)` (an `IKit`), `KitBuildings.Own(city, part)`
  (the city's own part, else the placeholder asked for, else nothing; never another kit's: C108, then C109, the user's
  "a missing kit part draws a magenta-and-black checker"), `People` (its own, else `MissingPeople`: magenta figures on
  today's body, the town life as before), `DoorLamp` (its own, else a magenta block of a lamp's size), `Missing(city,
  kind)` (a block of the part's size, `MissingSize`, in `CityLooks.Missing`: the street's stalls, lamp posts, benches and
  bollards, place things; every kit's but bone's well-heads, troughs and inn fire, its `plain` empty, C116; chalk's well-heads its own sarsen well-head, its `streetPieces`, C117; since C139a chalk has a piece of its own for every part Tonos lays, so it draws no checker: `CityKindsTests.EveryPieceTonosLaysIsChalksOwnNoneTheChecker`), `DrawsPlain(kit, kind)`
  (the plain shapes a kit keeps: none by default, bone's `KitCity.PlainKinds`), `DoorStuff`, `PlayThing` (a kit's `villagePlay`, C139a: the piece a country village's green gets where the kit has no play thing by the name asked). A settlement piece marked `sized` is laid to the length its part asks (chalk's flint yard wall along a farmstead's yard). No glow, no rooms and no door's sound still draw nothing (nothing to
  see); `CityKindsTests.AKitsMissingPartIsTheMagentaCheckerNeverAnotherKits`.
- **A yard's offer** is the catalog's join (`CityKinds.Yard`): the plan's `buildsShips` and `breaksShips` choose
  `YardOffers.Builds`, `Mends` or `Breaks`.
- **A new kind** is a line in `CityKinds.All` and the parts it names; the test fails until every id is found.
- **Doc:** the study `docs/design/studies/city-kind/README.md`; `docs/design/MODULES.md`.
