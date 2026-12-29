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
**Mend:** the bank is laid no steeper than grass keeps (`BankAndDitch.Grassed`); the ground before and behind every wall is put right first (`WallsFaced`); banks are measured crosswise too and run round a wall's end (`FreshBanks`); a last wall holds what is still too steep and a metre high (`LastWalls`).
**Held by** `CityGroundTests.AStepIsWalledOrABankOfTurf`, all nine. Bare ground (steeper than 1.45, over the beach, no wall across it), in quarters of a square metre, and its largest patch:

| | chalk | cone | bone | salt | stilt, caps, giant, hulks |
|---|--:|--:|--:|--:|--:|
| before | 1223, 227 | 2785, 219 | 227, 40 | 12, 6 | none is dug |
| now | 149, 8 | 464, 15 | 73, 6 | 12, 6 | none is dug |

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
