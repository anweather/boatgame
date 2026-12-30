# The ground of the new cities lies right where people walk (#1794, brief 521)

What the PC saw in the nine cities made land first, each with its picture before and now, its cause and its mend. Every picture is the ashore bench's, not a build's; no Unity was here.

## A square is one floor

![squares](squares.jpg)

**Seen:** in the bone city's market a hump of earth ran up to the main street's flags; in the cliff city's market a triangle of bare earth lay between two paved ways.
**Cause:** the planner sinks every square 10 cm (a flight of steps 38 cm) for a paving to be laid in it, but four cities (bone, cliff, cone, salt) pave their main street alone. So the street stood up over a sunk floor of earth as a bank; and the paving stopped round an open market hall as if it had walls.
**Mend:** a square the main street runs through wears the main street's flags, under an open hall too (`CityFloors.Paved`, `CityBlocks.StopPaving`); any other is not sunk (`SunkSquares`).
**Held by** `CityGroundTests.ASquareIsOneFloor`, all nine: without the mend 4 squares of the cliff city, 12 of the cone, 5 of the bone and 5 of the salt city are not one floor.

## A step is walled, or it is a bank with grass on it

![steps](steps.jpg)

**Seen:** in the chalk city, above Oak Street and by the fields, steps in the ground were bare and grey, some as rows of grey spikes before a wall.
**Cause:** (1) the city's own bank and ditch was heaped at one width whatever the slope, up to 5.9 m of ground too steep for grass; (2) where a tall wall was parted in two, a strip of the old ground stood before the lower wall and a trench lay behind the upper; (3) banks were measured along the grid only, so a slanting one was half as steep again; (4) where a bank had no room and no wall came, nothing held the step.
**Mend:** the bank is laid no steeper than grass keeps (`BankAndDitch.Grassed`); the ground before and behind every wall is put right first (`WallsFaced`); banks are measured crosswise too and run round a wall's end (`FreshBanks`); a last wall holds what is still too steep and 1.35 m high or more (`LastWalls`).
**Held by** `CityGroundTests.AStepIsWalledOrABankOfTurf`, all nine. Bare ground (steeper than 1.45, over the beach, no wall across it), in quarters of a square metre, and its largest patch:

| | chalk | cone | bone | salt | stilt, caps, giant, hulks |
|---|--:|--:|--:|--:|--:|
| before | 1223, 227 | 2785, 219 | 227, 40 | 12, 6 | none is dug |
| now | 178, 8 | 543, 15 | 107, 6 | 12, 6 | none is dug |

The cliff city is left out: its steps are cut in living rock, which is its look, and the PC has its rock.

## A street goes level over its stream

![bridges](bridges.jpg)

**Seen:** in the chalk city the paving bulged in one side street, Tan Street, by the tanners.
**Cause:** the plan carries a street over a stream (`CityStreetKind.Bridge`), but nothing on land ever built the bridge: a paved street lay down into the stream's bed and up again, up to 1.3 m, and one of earth just ended at the water. Six bridges in four cities: two in the chalk, two in the cone, one in the bone and one in the caps city.
**Mend:** slabs of the city's own stone from pier to pier at the way's own height (`StreetBridges`), and the street's flags over them.
**Held by** `CityGroundTests.AStreetGoesLevelOverItsStream` in the five that pave, and a count of the bridges in the other four; without the mend 44 spots of the chalk's two bridges and 31 of the bone's lie in the water.

## A stream runs round the ship's yard

![streams](streams.jpg)

**Seen:** in the cliff city a pool lay beside the slip with one straight upright edge.
**Cause:** the yard is found after the streams have run, and nothing asks for them: the stream ran in under the shed's wall and came out against it. Four cities have it: cliff, chalk, bone and caps.
**Mend:** the yard stays; the stream and its bed bend round it and join themselves again, and the yard's floor is filled as its dry side lies (`StreamRound`).
**Held by** `CityGroundTests.AStreamRunsRoundTheShipYardAndNotUnderIt`, all nine: no stream under the yard, and it reaches the sea unbroken. Before, a sixth of the yard's floor was stream in the bone city, a seventh in the cliff city.

## A living back is not broken rock

![giant](giant.jpg)

**Seen:** a stretch of broken rock crossed the giant's side.
**Cause:** the game breaks the steep ground of every made island into rock (`-broken-cliffs`), and nobody told it that this one is alive.
**Mend:** an island whose city is roped to a living back (`CityPlan.lashed`) asks for no broken cliffs (`CliffsAnswered`); its flank is drawn as the rest of its hide. The small black specks on that slope were loose bits of the same rock and are gone with it; the green crosses are left as asked.
**Held by** `CityGroundTests.OnlyALivingBackIsNeverBrokenRock`, all nine (the cliff city has a sea face of its own instead). Today's giants and those without a city are as they were.

## The five tests that were red on develop

None of them is a new city's.

| Test | Whose fault | Now |
|---|---|---|
| `NoGroundDrawnOverTheSea...` (bone) | **the ground's:** the foot of a bank is painted as beach down to 3 m under the sea, and this one went steeply to 3.2 m, so its slope over the water looked like sea bed | mended: a steep bank that rises from the sea beside its foot is beach to 4 m (`MadeGround.RisesBeside`). The look of a few dozen shore points changes in 17 of today's 20 kept cities, and nothing else in them (in the city of world 5, compared number by number, only looks differ); their prints are taken again |
| `TheRowStandsUnderAWall...(90210)` | **the ground's:** the row was put by the height of a pool's rim, and nobody asked for the wall behind it | mended: it stands only where a wall of 1.3 m is behind it (`PoolDrip`) |
| `FewStreetsSeeNoLandmark...` (cliff, world 1) | today's planner's: 45 of 252 looks along the streets see no landmark (18 in 100, 15 allowed); its houses and landmarks stand so | left red: no ground hides it that may be moved, and today's planner gets no more mending (#1794) |
| `TonosMarketTerraces...` | today's planner's: 78 in 100 of the terrace's lanes have a house beside them, 80 asked; one gap of 29 m in Wovak Lane | left red, for the same reason |
| `EveryOtherPlaceIsReadAgain...("cap-landing")` | no ground's: the file is 63.6 MB, 60 allowed, and 62 of it are the houses' own shapes; it was 41.7 when the limit was new | left red: the houses lose detail or the limit goes up, which is the curator's to say |

## What it costs

Every triangle of the city and its ground, whole (the bench's count at one eye; the towns with it):

| | chalk | cone | cliff | bone | salt | caps, giant, stilt |
|---|--:|--:|--:|--:|--:|--:|
| more than before | 0.3 % | 0.98 % | 0.1 % | 0.3 % | 0.5 % | 0 |

The cone city is at the edge of the 1 per cent allowed: 395 more pieces of wall, and its squares' flags. The ships' city was not weighed; nothing in it changed.

## Not right yet

- Small bare spots are left, a quarter to four square metres each: the most by wall ends and in the cone city (278 of them).
- In 197 places of the chalk city and 112 of the cone's a wall still has a hollow behind its head, where a second wall or a house stands too near to fill it.
- The cone's High Stair and Stair and the cliff's Turns still have a rise of 0.4 to 0.7 m in their paving within two metres, by the squares they come into; none was reported by a player.
- The streams are painted on the ground's 4 m grid, so a bend has corners; that is the ground's drawing, not the stream's.
- Three of the five red tests stay red (above).
- No Unity was here: nothing was built, walked or timed in the game. To look at first: the feet on the bridges and in the paved markets, and the wait while a city is laid.

No street, house, square, quay or slip moved: the plans of all nine cities are the same to the last bit as on develop, but for things that stand in the streets (a bench, a rake, a rail) in the chalk, cone and cliff cities.

## Mended after it was seen in the game (30 December)

What the built game showed on the Mac, beside the build before. Each is held by a test that fails without its mend.

| Seen | Cause | Mend | Held by |
|---|---|---|---|
| Bright green crosses down the giant's side (#1821) | moss for banks of earth, drawn as flat green lumps because the giant's kind has no leaf pictures; the broken rock had covered most of it | the flank holds the back's scales and hair (`PlantBanks`), on every giant island | `PlantBanksTests` |
| Sand-coloured teeth along its waterline | sand drawn far up every steep triangle that begins under the sea | it ends at the beach's height (`IslandShape.SandOnBare`) | `LashedCityTests` |
| Brown flags and red slabs through each other in the cone's two stepped markets | both floors were laid | a square that climbs in broad steps has its slabs alone (`SquareFlights.Floors`) | `ASquareIsOneFloor` |
| Brick walls up the headland over the cone's market, and by the chalk's yard | the last walls stood wherever a bank had moved a steep hill | within 3 m of a street, a house or a square, no farther (`LastWalls`) | `AStepIsWalledOrABankOfTurf` |
| Bare slabs at the bridges' ends, sand on Hall Street's paving | the slabs lay at the plan's height, the flags at their own | the slabs follow the flags, and the flags stay over the ground (`StreetBridges`, `PavedStreets`) | `AStreetGoesLevelOverItsStream`, `ABridgeMeetsTheGroundAsItIsDrawn` |
| A kerb of 0.3 m at both ends of Forge Road's bridge, and feet 0.3 m deep in its seams | the road is drawn lower than the plan; the solids had gaps | a slab leans down to the road; the solids meet | `ABridgeMeetsTheGroundAsItIsDrawn` |
| The caps' bridge dipped into its stream | a city that cuts nothing has a way that follows the ground | the slabs go straight from bank to bank | `AStreetGoesLevelOverItsStream` |
| Paving heaped up to 0.4 m at the rim of a square beside a drop | room was left for ground that is not there | a square's floor is flat where no ground rises over it | `ASquareIsOneFloor` |

With fewer last walls the cone city has 581 bare spots of 593 allowed (543 before), the chalk city 174.

Looked at and left: the cliff city's terraces are bare rock in sharp upright folds, the ground's one-metre grid seen from the side; it is so in the build before as well. The salt city's ground is right.
