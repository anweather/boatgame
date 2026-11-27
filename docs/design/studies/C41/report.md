# C41's report: no street of a city is washed by the sea

**Done: no great city's street, market or door lies where a wave reaches, on four seeds of each of the nine
themes.** The sea's reach on every studied shore is 1.20 m (no tide in the game; the surf's highest run-up), the line
kept clear 1.50 m (the reach and 0.3 m), which is the quay's own height. Before, 107 to 1,788 m of each city's streets
lay under the reach; after, 0 on all 32 cities on land (the hulks float and have none). Every low stretch was raised,
none moved, so the streets, plots and walks are the plans' own.

## Each "Done when"

- **The table of the nine:** `docs/design/studies/C41/README.md` ("The nine", and all 36 below it). Under the reach
  before / after, metres made quay, embankment or boardwalk, moved: giant (Per, seed 1) 296 / 0, boardwalk 490, moved
  0; cone (Niras, 1) 569 / 0, quay 6, embankment 497; chalk (Rik, 1) 190 / 0, quay 10, embankment 208; hulks (Magoth,
  1) afloat; cliff (Fan, 1) 1,420 / 0, quay 17, embankment 2,000; grid (Nineduk, 9) 605 / 0, embankment 876; bone
  (Mawas, 13) 1,788 / 0, quay 26, embankment 2,062; stilt (Kes, 5) 386 / 0, boardwalk 680; caps (Vidukin, 4) 107 / 0,
  quay 13, embankment 144. Metres moved: 0 everywhere.
- **C35's, C36's and C37's tests pass:** `CityPlanTests`, `CityBuildingsTests` and `CityThemesTests`, 51 of 51 (long
  settings), on the final code. No kept number moved: the streets, plots, names, walks and workplaces are unchanged;
  only doors' floors (`CityPlot.floor`) rose, 3 to 103 a city, to the line or over the ground heaped against them.
- **The bone city's picture before and after, the changed streets marked:** `docs/design/studies/C41/bone-seed13-before.png`
  (under the line red) and `bone-seed13-after.png` (embankment green, quay cyan, sea edge white, moorings yellow); the
  other eight cities' pairs beside them.
- **A test that fails on a street under the sea's reach, on four seeds a city:** `CityShoreTests` (long, 36 cities):
  `NoStreetMarketOrDoorLiesUnderTheSeasReach`; `TheCheckFindsTheStreetsUnderTheReachOnAPlanLeftUnraised` proves it
  bites (Mawas unraised: 1,788 m under the reach, Pel Street's 48 m among them, as the Mac saw in play; the giant of
  seed 1: 296 m).
- **The check layers:** the core's plain run, 1,033 of 1,033; the picked set on the final code, plain 183 of 183 and
  long 44 of 45 (below); `CityShoreTests` 5 of 5; the lint, no errors; the test map holds; the compendium's check holds;
  the tools' tests 247 pass, 4 fail, 16 skipped, the same 4 failing on the branch I started from (no game build on Linux).

## What was built

`CityShore` (the reach, the line, the check, the raising), `Embankment` and `Banks` (the fills, in
`IslandShape.banks` over a 16 m grid, applied after the rivers and before the ways; their tops and banks read as road),
`CityEdge` and `CityPlan.waterfront` (each raised stretch: quay, embankment or boardwalk, its line and heights, its sea
edge and moorings), the market raised the same way, doors at the line or over. `CityLayouts.Lay` raises at its end and
takes a former laying's fills off first (laying twice gives the same ground). Tool: `shore` in core/Islands.

## What the Unity half (Scripts/City/) must read differently, unchanged here

1. Pave on the ground as now, but nothing need be left out: the island's ground carries the embankments; `DryAbove`
   0.6 m becomes the plan's line as a check (`wet` 0).
2. A `Boardwalk` stretch (the giant's back, the stilt city) has no raised ground: draw a deck at its `heights` on posts,
   with a collider, and the giant's market from the `market deck` area's `top`.
3. A `Quay` stretch's `edge` wants a wall (its face is too steep for the ground's grid) and bollards at its `moorings`.
4. Buildings (C39) stand at `CityPlot.floor`, now raised for some: a step or plinth.
5. The fills' banks reach up to about 5 m past a street: `CityBare` marks only 1.5 m beside it.
6. The scene's "1.1 km left out" should read 0.

## Found on the way

- Every studied shore takes the full 1.2 m: none lies inside a reef away from its channel.
- `IslandCheck.Landings` finds no landing on an island landable all round but for one bearing (it bridges a one-ray gap
  and never finds a run's start). The white grid of seed 9 met it; not changed (it would re-roll islands in every
  world); the fills' made ground reads as road instead, and the landing holds.
- A river's bed was carved after the earthworks and cut through a fill: the embankments now come after the rivers, so a
  street crosses a stream on its fill. A bridge would be better.
- Pel Street lay on the beach because it is the island's own main street from the landing, cut over ground down to
  0.2 m; the city's own streets are laid where their middle is 0.4 m up, their edges lower.
- The fills cost each height: over a city's box, Mawas 63 ms with its 65 embankments against 50 without (a first, unindexed
  try cost 78 against 43).
- `MadeIslandsBackgroundTests.AnOutlineAtOnceThenTheMadeIsland` fails on this machine with or without the change (about
  240 ms against its 100 ms bound): the machine's speed.

## Questions for the owner (my pick first)

1. **The giant's back and the stilt city: boardwalks on posts, or move the streets inland?** Pick boardwalks: nothing is
   cut into or heaped on the giant, the stilt city's mud stays open to the tide, and the streets stay joined.
2. **Should a shore's facing shelter it** (the surf's lee share, 0.35, would bring a lee shore's reach to 0.56 m and raise
   far less)? Pick no: the swell can come from any side in a storm.
3. **The quay's height (1.5 m) equals the line at full exposure**, leaving no freeboard over a storm's run-up and margin.
   Pick keep: the ruling says the quay's height, and the margin is already in the line.

## What I ran

On this Linux machine with .NET 8 (no Unity): `dotnet test core` (1,033 pass); the cities' classes with long settings
(51 pass); `CityShoreTests` (5 pass); `picked.mjs --run` and `--run --long` against the starting branch (183 and 44 of 45);
`MadeIslandsBackgroundTests.AnOutlineAtOnceThenTheMadeIsland` twice on each branch; `node --test "tools/**/*.test.mjs"` on
each branch; `node tools/work/lint.mjs`; `picked.mjs --check`; `cities.mjs`; `shore all --before`, `shore all`,
`shore ... --again`. The rest (how play draws it) is inferred, not seen.
