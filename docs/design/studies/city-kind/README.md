# A city made of parts: plan, kit, ground, hinterland, people, night, voice

Read from `origin/integrate/core-waiting-2026-11-29`, 2026-12-03. "City kind" below is the glossary's **city theme**
(`CityThemes.cs`). The proposal keeps that word for the whole recipe of a city.

## 1. Where each part lives today

| Part | Where it lives | Set per city, or bone only? |
|---|---|---|
| Plan shape (spine, terraces, grid...) | `CityLayout` (one of nine values), one method each in `CityLayouts.cs` (2,800 lines) | Per city, but chosen by a switch over the nine shapes. It is code, not data |
| Street widths 8 / 6 / 3 | `CityLayouts.MajorHalf 4, MinorHalf 3, LaneHalf 1.5` | **The same for every city** (constants) |
| Where main roads meet | `CityPlaces` (market, square, well, gate yard) | General, except two bone-only checks: `Hallow` (a well becomes a shrine) and `GateYards` (`if theme != bone return`) |
| Wall | `WallStyle` data, `CityWall` general | Only `CityWalls.Bone` is filled in. `CityFronts` lays `BoneWall` pieces only when the city is `"bone"` |
| Buildings, sizes, floors | **Two lists, matched by name:** the theme's `buildings` (role, zone, size, floors) and each `<Name>Kit.cs` `KitCity.types` (frontage, depth, recipe) | Per city for all nine. House forms (`HouseForms.Bone`) and four blueprints: bone only |
| Street furniture | `KitCity.furniture` per city. It is placed by `CityFurniture.PieceOf` and `Guided` | **Bone only:** a `"bone"` switch, and `Guided` stops for any other city |
| Indoor furniture | `BoneFurniture` (1,138 lines), `BoneRooms.Furnish`, `CityIndoors`' fixed list | **Bone only** |
| Ground, terraces, stairs | `theme.terrace` step (bone 3 m, cone 4.5 m), `Earthwork`, `CityStreetLevel` | Per city and general |
| Street surface | `CityGround` looks switch, `BoneCobbles` | **Bone only** |
| Open plots and play | `CityOpen.uses` (other cities fall back to bone's uses), `BonePlay` | Bone only, in effect |
| Hinterland land uses | `Hinterland.Kinds` (shares per city) | Per city, as data |
| Hinterland settlements | `BoneVillage`, `BoneHamlet`, `BoneFarmstead`. `CityVillages/Hamlets/Farmsteads.Lays` checks the id | **Bone only** |
| Jobs, trades, homes | The goals module's `Job` shares. Trades are in `voice.json`'s `days` block. `Townsfolk` is general | Per city, as data |
| The day (wake, work, market, dusk, night watch) | `Talk/CityDays.cs` | Per city, as data. The day planner can't run a work day that crosses midnight |
| Clothes and skin | `CityPeople.Materials` hard-codes `bone.kelp` and `bone.vertebra` | **Bone only.** Clothes aren't in any city's guide |
| Lit windows and lamps | `CityWindows` (dusk 17.6, bed 21 to 23.6, one warm orange), `CityLamps` | **The same for every city.** The glow parts are bone's (`BoneKit.SidesLit`, `SidesLow`) |
| Name and voice | `voice.json` turned into `CityVoices.cs` by a tool; names from `CityNames`; `theme.name`, `quarterWords` | Per city, as data. **This is the model to follow** |

**Bone-only code to generalise:** `BoneKit` (2,453 lines), `BoneFurniture`, `BoneRooms`, `BoneDoors`, `BoneWall`,
`BonePlay`, `BoneVillage`, `BoneHamlet`, `BoneFarmstead`, `BoneCobbles`, `HouseForms.Bone`, `CityWalls.Bone`. The
city's id is also tested by name in about 15 places: `CityFronts`, `CityFurniture`, `CityGround`, `CityIndoors`,
`CityIndoorsShown`, `CityWindowsShown`, `CityPeople`, `CityPlaces`, `CityOpen`, `Hinterland`, and the three hinterland
layers. The plan and every kit share one assembly, `Boat.IslandMaker`. The people (`Boat.Talk`) are already apart:
they read only a `TalkTown`.

No crystal or quartz city exists. Gypsum crystals are a material of the white grid (salt). The geode ground goes to
the cone. The crystal city below is a made-up tenth city, used to test the design (question 1).

## 2. The proposal: a city kind is one short record that names its parts

```
CityKind "bone"    = plan: spine-and-ribs, kit: bone,    ground: levelled-3m,  hinterland: bone,    people: bone,    night: bone,    voice: bone
CityKind "crystal" = plan: terraces,       kit: crystal, ground: stepped-2m,   hinterland: crystal, people: crystal, night: crystal, voice: crystal
```

The record names its parts and holds only who and where (id, name in words, home ground, the ground it fits). Each
part is a module with its own data, keyed by the part's id. **The plan and the ground can be shared** (the crystal
city reuses the cone's terraces). The kit, the people, the night and the voice belong to one city each.

| Module | What it owns | What it offers others (its face) | Its data |
|---|---|---|---|
| **Plan** | the shape, street widths, how roads meet, places and their uses, zoning, the wall's line, open plots | gives `CityPlan`: plots by building name and role, places by use, streets by rank, wall slots by role (gate, tower, turret, pier) | `PlanRules` per shape: widths, place uses, wall yes or no, zoning |
| **Kit** | building recipes, furniture (street and indoor), wall pieces, surfaces, materials, heights | `IKit`: `Needs` (below), `Make(type, variant)`, `Piece(kind)`, `WallPiece(role, width)`, `Surface(rank)`, `Furnish(room, household)` | one folder per city: `BoneKit`, `CrystalKit` |
| **Ground** | terraces, stairs, levelling, harbour, "nothing cut" | runs on the plan's result and gives levels and stair lines | `GroundRules`: step height, stair rule, whether it floats or is left uncut |
| **Hinterland** | land-use shares; village, hamlet and farmstead layouts | gives uses per cell and settlement slots; asks the kit for pieces by role (hut, farmstead, boat) | `Hinterland.Kinds` (exists) |
| **People** | jobs and trades, the day hour by hour (also nocturnal), clothes, crowds | reads a `TalkTown` and gives a `CityFigure` with job, clothing look and pose | `CityDay` (exists), `Dress` (new: looks by job and standing) |
| **Night** | when windows and lamps light, their colour, what glows | reads the people's wake and sleep hours and the kit's glow parts | `NightLook`: colour, lit-from source (lamps, or the walls themselves) |
| **Voice** | words, murmur, place names | `CityVoice` (exists) | `voice.json` (exists) |

**The plan doesn't know which kit it gets, but it takes the kit's needs.** The kit publishes plain numbers and no
meshes:

```
KitNeeds { types: [ {name, role, zone, frontage, depth, floors, water, smoky, noisy, fits(plot)} ],
           must: [Great, Shipyard?, Sacred, Market], wallPieces: {gateWidth(road), towerWide, stretch} }
```

The plan lays plots to those sizes and zones. It checks that every role in `must` was laid (the rib hall as Great,
the slip as Shipyard). It never names "rib hall". Its rules also make demands back: a walled plan needs wall pieces
from the kit, and a terraced plan needs a house that backs onto a terrace face. A core test checks that every kind's
kit meets its plan's demands. **This ends the two building lists.** The theme's `buildings` comes from `kit.Needs`,
so sizes can't drift apart.

**People read places and buildings, not meshes.** `TalkTowns` already turns the plan into spots: market, quay, great
building, inn, shops by sign, works. A day's `where` names a use (`great`, `inn`) or a building's name. The crowd
stands figures at doors and places. Only the scene turns a figure's clothing look (`crystal.felt`) and its carried
thing into materials, through `KitDrawn.Material`, as it does today.

### Two cities as data (only the numbers that differ)

| | The bone city (today's numbers) | The crystal city (proposed, made up) |
|---|---|---|
| Plan | spine and ribs; streets 8 / 6 / 3; shrine-from-well and gate yards on; walled | terraces round a geode crater; streets 6 / 4 / 2 (cut rock); places at the stair landings; no wall, the crater rim is the wall |
| Kit | rib house (4 forms), kelp hut, rib hall (Great), bone slip, try-works; furniture of bone, baleen, kelp | quartz-block house cut into the face (2 floors), shard hut, Great: the singing geode; no slip (buys boats); lamps are crystals |
| Ground | level 3 m terraces toward the hills | 2 m steps, one stair straight up the fall line, rooms cut into the rock |
| Hinterland | gardens, kelp, wrack, bone hills; fishing hamlets with dugouts | crystal workings, mushroom gardens in caves; miners' camps |
| People | whalers, try-boilers, rib-setters; wake 8, work 9 to 6, half sit up in the rib hall; kelp-brown clothes | miners, cutters, light-tenders; **nocturnal**: wake 17, work 19 to 03, market at midnight, asleep 08 to 16; grey felt with mirror-dust veils |
| Night | warm oil light through baleen ends | cold blue-white; the walls glow, few lamps; dark by day, shutters shut |
| Voice | slow, quiet, careful | hushed, counted in facets |

## 3. Which way the arrows point

```
Boat.World
   ^
Boat.CityKindFaces   (new, small: BuildingRole, CityZone, KitNeeds, PlaceUse, IKit, PlanRules, GroundRules, NightLook)
   ^            ^                      ^
Boat.IslandMaker (plan, ground,    Boat.Kit (recipe parts:       Boat.Talk (people, days, dress)
 hinterland: no kit named)          KitRecipe, KitSolid, KitMesh)  -> World, Goals only, unchanged
                                      ^
                                   Boat.CityKits (BoneKit, CrystalKit...: one folder a city)
   ^                 ^                ^                 ^
Boat.CityKinds (the catalog: the records that join parts by id; the only place a city's id is written)
   ^
Boat.CityLook / CityScene (ask the IKit face) -> Boat.City (the game: fills faces, hands kinds to the island maker)
```

Rules for the lint: the plan never references a kit, and a kit never references the plan. The people never reference
a kit or the island maker. A city's id as a string literal (`"bone"`) is allowed only in its kit folder and in the
catalog. The id checks today go on the known list, and that list only shrinks. The island maker is handed the list of
kinds, as the scene is handed its parts (move 3 in `MODULES.md`). It doesn't look them up itself.

## 4. How to get there: six rounds

1. **The record, with nothing changed.** Add `CityKind` records that point at today's theme, `KitCity`, `CityDay`,
   hinterland shares and voice by id. Add a core test: each id is found everywhere, and the kit's types match the
   theme's buildings in name and size. *Proof:* `city 13 bone` prints the same plan, and the scripted run's hash is
   the same.
2. **The kit face.** Put `IKit` over the bone kit (`BoneKit`, `BoneFurniture`, `BoneWall`, `BoneCobbles`, `BonePlay`,
   `BoneDoors`, `BoneRooms`). Swap the ~15 `"bone"` checks for kit calls, and add the id-literal lint rule.
   *Proof:* the same plan, the bone city's pictures and golden views the same.
3. **Plan rules as data.** Widths, place uses (shrine, gate yard), the wall by roles, open uses and quarter words leave
   the constants. The theme's building list comes from `kit.Needs`. *Proof:* the bone plan is the same to the byte,
   and chalk's sample plan once by the tool (its long tests are off by ruling).
4. **Hinterland settlements general.** The village, hamlet and farmstead layouts ask the kit for pieces by role.
   *Proof:* Mawas's hinterland and its pictures are the same.
   *Done* (C110, chalk study's round 3): roles by `SettlementRole`; chalk's settlements laid, its missing roles magenta.
5. **People and night.** Clothes as data, read by `CityPeople`. Window and lamp hours come from the city's own day,
   not constants. Light colour comes from the night data. The day planner learns work that crosses midnight.
   *Proof:* bone unchanged (its numbers copied into its data), and a nocturnal test town in `PeopleTests`.
   *Done* (C111, chalk study's round 4): clothes are the kit's data (`KitPeople.clothes`, a look and a shade each; bone's kelp
   at 1 and 0.7), a city without its own the checker; the window and lamp hours are the people's day's (`CityDay.lit`,
   `lightsOut`) and the colours the night's data (`NightLook`, `CityNights`), joined by the catalog (`CityKinds.NightOf`) and
   handed to the scene through `CityFaces.Nights`; the day planner paints spans across midnight.
6. **Prove it with a second city.** Chalk is next by the user's ruling, or the crystal city. Add it with only its
   record, its kit folder and its data. *Proof:* no file outside them changes but the catalog line.

**Risks.** (a) The bone plan must stay identical to the byte: seeded salts depend on order, so each round compares
`city 13 bone` output. (b) `BoneKit`'s house forms are tangled with `HouseForms.Bone` and `KitBlueprints`, so round
2 is the biggest. Cut it in two if it runs long. (c) The other eight kits aren't tested by ruling (T122), so they
can rot behind the new face. Round 1's matching test runs on all nine and is quick. (d) A nocturnal city touches
assumptions in many places: inn hours, shop hours, the crowd's shown hours, asks, lamps. That's why it has its own
round. (e) The guide and the code are two copies. Each round changes the city's guide in the same commit, as the
compendium's rule says.

## 5. Questions for the user

1. **Is the crystal city a tenth city (on the geode ground), or did you mean one of the nine?** The white grid has
   gypsum crystals, and the cone has glass. *Recommended:* a tenth, later. Use it only to test this design. Build chalk
   next, as you ruled.
2. **Where does a city's data live?** *Recommended:* one short record per city in the catalog, with each part's
   numbers in its own module as plain C# tested without Unity. The other choice is one `kind.json` per city folder,
   turned into each module's code by a tool as `voice.json` is. That gives one file you read, but adds another tool.
3. **May cities share a plan or a ground?** For example, the crystal city on the cone's terraces. *Recommended:* yes
   for plan and ground. No for kit, people, night and voice, so each city still feels like its own.
4. **When should this happen against chalk?** *Recommended:* rounds 1 to 3 before chalk's buildings start, so chalk
   is built as the second city through the new faces and becomes round 6's proof.
5. **How nocturnal can a city be?** *Recommended:* a whole city awake at night (market at midnight, streets lit, shut
   by day), not just a night watch. It costs round 5's changes to windows, lamps, inns and the crowd.
