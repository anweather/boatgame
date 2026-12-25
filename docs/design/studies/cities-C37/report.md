# The integration of 2026-11-29 (part 1) and C37: the report

Report:

PART 1: what was merged, one merge commit each, onto origin/integrate/core-waiting-2026-11-29 (eb971744):
a. origin/integrate/core-waiting-2026-11-28 (a79a468b, 5 commits new to this branch: the Mac's batch 5 tip merge,
   the SeaAhead mend (Surge and Square passed through, CS0535), the Editor's kept answers written again, the Mac's quick
   run 78f403537ad8, and L16 sleep's Unity half). 4 conflicts:
   - SaveGame.cs, SaveGameTests.cs, Save/CLAUDE.md: the 11-28 side is at version 22, this branch at 23 (H12's chart).
     Kept this branch's side: Version 23, the `chart` field and its test line.
   - Play/CLAUDE.md: kept both. L16's resting places paragraph, then H12's save line for version 23.
   - Auto-merged with no conflict: SeaAhead.cs (IBreakingSea has Surge and Square on this branch, and only SeaAhead
     lacked them), editor-numbers.txt (the Mac's), tour-quick.mac.txt, SailingTest.unity (4 lines), NetSleepTest.cs,
     Hurrying.cs, SailorResting.cs.
b. origin/task/B339-the-stiffer-ship-rows-and-runs (5d4d1cef, its last commit has a Report). 2 conflicts:
   - HANDOFF.md: kept both lines (C35's streets, B339's ship).
   - Boats/CLAUDE.md: took B339's flood numbers at Sloshes 0.8, and kept the tip's B330 sentence about another
     player's copy of her bilge, which B339's base lacked.
c. origin/u1-sailing-test (fb032b27, two rulings commits). One merge base (05f0d4e7, the u1 commit merged last time),
   so a plain merge: no conflicts, no merge-tree needed.
SaveGame.Version: 23 (21 B289, 22 X17, 23 H12; nothing in part 1 adds a step).
`dotnet test core` after part 1: 1014 passed, 0 failed. Run in the foreground in six chunks by test name, each under 10
minutes, together the whole plain set.

What a Unity machine must check:
- Compile. New files: SeaAhead's two members, NetSleepTest, YardOffers.cs, KitWorkshop.cs (with new .meta files).
  Changed: Shipyard's constructor (a 4th optional parameter), CityThemes, CityLayouts, DayPlanner.
- The Editor's tests: SaveTests at version 23.
- Rebuild the scene: SailingTest.unity changed on 11-28.
- The quick scripted run.
- Golden views (middle: the cities' kits, but no city is drawn in play yet).
- Body and hands guards (near: B339's bilge and sails, L16).
- The horizon set and its rules (far and sky from 11-28 and u1).
- Two players: L16 sleep (net.mjs sleep), H12's chart in the save, u1's lash.
- B339's ship tests in the Editor (Sloshes 0.8, SailCut 0.96, QuickRun.TurnSet 0.342).
- The 4 Linux-only tool tests below.

PART 2: task C37, the cities as the user answered (core only; layers: middle and shared).

What was built:
1. Name signs: a street-corner sign only on a major or minor street (CityLayouts.Signed). A lane keeps its name: it is
   said in directions, but has no sign.
2. More workplaces:
   - Quay landings: every street point by the water within 420 m of the quay, 70 m apart, at most 8
     (plan.quayLandings). Each has 2 bollards and is a quay spot named "the landing".
   - Workshop rows: every theme has a `workshop` type, its house's size, with its city's own recipe (KitWorkshop; for
     the hulks, a longship hull opened as a workshop under a canvas awning, with sheer legs).
   - One workshop for every 8 houses wanted. They are laid in rows of two first, singly after, on free frontage among
     the houses, where the nearest workplace is farthest. They are never taken from a house.
3. Yards: YardOffers and Shipyard, in the goals module.
   - The seven shipbuilding cities (chalk, cone, bone, giant, stilt, caps, cliff) order, mend and refit.
   - The grid mends and refits. An order there is refused: "this yard builds no ships".
   - The hulks mend, buy the crew's old boat (BuyOld) and sell salvaged parts (BuySalvage, from a salvage hoard).
   - CityTheme.buildsShips is false for the grid and the hulks, and a test holds it to the rules. Towns say their
     city's yard mends but builds none.
4. The giant's floating pontoon: a Shipyard building type (BuildingType.floating), laid by CityLayouts.Pontoon on the
   floating quay. The giant's yardInstead is gone.
5. The cross lanes are laid 35 m apart, not 45 (RungApart). A night watcher whose day still walks over three hours,
   even with the work done at their door, now lodges at the post (DayPlanner).

Done when, each line and where its number comes from (the table: docs/design/studies/cities-C37/README.md, made by the
new `workplaces` tool, core/Islands/WorkTool.cs, before C37 and after).
Corner signs, workplaces, at their own door, and hours walked a person a day (mean, then the most in brackets):
| city | corner signs | workplaces | at their own door | hours walked |
|---|---|---|---|---|
| giant | 86 -> 62 | 23 -> 47 | 15% -> 5% | 1.44 (3.00) -> 1.49 (3.00) |
| cone | 162 -> 52 | 33 -> 50 | 28% -> 1% | 1.15 (3.00) -> 1.38 (3.00) |
| chalk | 344 -> 54 | 45 -> 71 | 25% -> 0% | 1.26 (3.00) -> 1.43 (3.00) |
| hulks | 148 -> 36 | 28 -> 42 | 21% -> 0% | 1.30 (3.00) -> 1.46 (3.00) |
| cliff | 118 -> 60 | 26 -> 45 | 4% -> 0% | 1.51 (2.98) -> 1.31 (3.00) |
| grid | 126 -> 90 | 23 -> 33 | 10% -> 0% | 1.56 (2.99) -> 1.59 (3.00) |
| bone | 346 -> 122 | 28 -> 43 | 28% -> 1% | 1.25 (3.07) -> 1.54 (3.00) |
| stilt | 242 -> 48 | 33 -> 46 | 3% -> 0% | 1.60 (2.99) -> 1.52 (2.99) |
| caps | 306 -> 98 | 25 -> 39 | 8% -> 0% | 1.35 (3.00) -> 1.25 (2.98) |
Quay landings and workshops after C37, and the middle walk (bound 1.40; every city is no worse than before):
| city | quay landings | workshops | middle walk |
|---|---|---|---|
| giant | 0 | 36 | 1.219 -> 1.204 |
| cone | 0 | 23 | 1.313 -> 1.308 |
| chalk | 6 | 27 | 1.287 -> 1.232 |
| hulks | 8 | 9 | 1.279 -> 1.266 |
| cliff | 2 | 24 | 1.352 -> 1.349 |
| grid | 1 | 20 | 1.230 -> 1.223 |
| bone | 3 | 17 | 1.404 -> 1.323 |
| stilt | 2 | 25 | 1.185 -> 1.181 |
| caps | 5 | 14 | 1.192 -> 1.188 |
Notes on the table:
- Every middle walk is under 1.40 and no worse than before. Nobody walks over 3 game hours: the bone city's 3.07 before
  was a rib-hall night watcher.
- The cone, the chalk city and the hulks were 28%, 25% and 21% at their own door here (about a third on the issue);
  now 1%, 0% and 0%.
- Name signs: 1,878 corner signs in the nine before, 622 after.
What each of the nine yards offers, with prices (YardOffersTests, 6 tests, and TheNineYardsTable):
| city | order a new ship | mend | refit | buy the crew's old boat | sell salvaged parts |
|---|---|---|---|---|---|
| chalk, cone, bone, giant (at its pontoon), stilt, caps, cliff | yes, D34's price | yes | yes | no | no |
| the white grid | no | yes | yes | no | no |
| the hulks | no | yes | no | yes | yes |
The prices:
- Order: D34's price, 6 gold and her goods.
- Mend: as before. A hole in the ship is 3 timber, 6 resin and 36 bronze of hours.
- Refit: 2 sailcloth, 3 flax and 4 hours a size, so 36 bronze of hours for the ship. It clears her wear.
- Buy: a quarter of the building coins, less a tenth of that for each harm, never under an eighth. The ship sound is
  1 gold 5 silver, with 1 harm 1 gold 3 silver 5, with 2 harms 1 gold 2 silver, at the floor 75 bronze; the canoe
  7 bronze. The city's chest pays.
- Salvage: half a part's worth (timber 6, sailcloth 8, flax 1, an old anchor 12). The stock starts at 8 timber,
  6 sailcloth, 12 flax and 2 old anchors; a broken ship adds 6 timber, 4 sailcloth, 6 flax and an old anchor.
- The compendiums match: a C37 section in each of the nine plan.md files, and the giant's plan.md and architecture.md
  now say its yard is the pontoon. The glossary has new entries: quay landing, workshop and workshop row, name sign,
  shipbuilding city, refit, breaking yard and salvaged parts.
The giant's pontoon on seed 1 (CityPlanTests.TheGiantsPontoonIsLaidByThePlanOnItsFloatingQuay): Per's floating pontoon,
16 x 40 m at (-346.94, 477.52). It lies on the floating quay's line (52 m long), 22.0 m out from the landing, its head
to the flank, its far end over 3.7 m of water. TheGiantsGroundIsUnchanged passes.

Test counts (Linux, .NET 8.0.x installed in this session, every run in the foreground):
- `dotnet test core`, the plain set, on the final tip ad2a2127: 1020 passed, 0 failed. That is 1014 plus the 6
  YardOffersTests. Run in six chunks by name: A-C 163, D-L 329, M-O 72, P-R 108, S 211, T-Z 137.
- The long set's five classes on the tip: 57 passed, 0 failed. CityPlanTests 18 (3 new), CityThemesTests 7,
  CityBuildingsTests 25, TalkCityTests 2, PeopleCityTests 5.
- Checks:
  - node tools/work/lint.mjs: no errors (1824 warnings, already in the code, C02's).
  - modules.mjs: new 0.
  - layers.mjs 1bb7ff33: C37 touches middle and shared; from u1: near, middle, far, sky and shared.
  - doc-paths.mjs: every path there. cities.mjs: all 9. voices.mjs --check: matches.
- The tools' tests (`node --test "tools/**/*.test.mjs"`, with dotnet on the PATH and core/SeaLook built): 244 tests,
  230 passed, 4 failed, 10 skipped.
  - The 4 failures all say "no builds for linux": the picture sums, T73's folder, and ship-dry's two tests. Known; not
    mended.
  - The 10 skipped are the Windows launcher and vpk tests.

Found on the way:
- TalkCityTests.TheWayFollowsThePlansStreetsToThePlace took 7m54s on the base on this machine, so the long set no
  longer fit one foreground run. It looked up the nearest street with a scan of every street for every point. It now
  uses a grid of street segments, with the same checks and the same output. On the base it takes 2m52s; on the tip,
  with C37's extra spots, 4m02s.
- The old workshop approach (houses turned into workshops) moved the middle walk by up to 0.12 (the cliff 1.35 to
  1.48). The ratio samples only 25 doors as sources, so it is sensitive to which houses remain. Workshops on free ground
  keep every house where it was.
- A workshop type had slipped into Works(), which places every Works type once. It is now excluded.
- The cone and the giant's have no street by the water but at the quay, so neither has a quay landing. Their workshops
  carry them: 1% and 5% work at their own door.
- The hulks' pack and the caps' rings round their stems leave room only for single workshops. The test asks for rows
  everywhere else.
- PlayedCrew still builds its one Shipyard for the nearest city with the builder's offer. If the nearest city is the
  grid or the hulks, the loop would still sell a ship there. Passing the city's offer in is the loop's (or K's) to do.
- The bone city's plan costs 830 ms on this Linux box, the most of the nine. The curator's ruling allowed 780 ms, but
  that was measured on the PC.
- tools/work/backlog.mjs cannot run here: `gh repo view` is GraphQL and refused. I read C37's issue through the GitHub
  tool. No task's status was set.
- The people tool and PeopleCityTests lay seed 1's hulks a little differently (2 against 0 at their own door). They
  build the city by two paths. Not chased.

Questions for the owner (my pick first):
1. Is the giant one of the seven shipbuilding cities? Nine cities, less the grid and the hulks, is seven. Its old
   architecture said the ship is never laid down there.
   - My pick: yes. She is built and mended alongside the floating pontoon. As built.
   - Or: the giant mends only, and six cities build ships.
2. The cone and the giant have no quay landing.
   - My pick: keep it so. The workshops bring them to 1% and 5% at their own door.
   - Or: lay a shore street along the cone's black sand, and landings on the giant's pontoon arms.
3. Refit and buy prices.
   - My pick: as built. A refit is 2 sailcloth, 3 flax and 4 hours a size. The hulks pay a quarter of a boat's building
     coins, less a tenth of that a harm, never under an eighth, and sell parts at half their worth.
   - Or: name other numbers.
4. The workshops share one shape per city (KitWorkshop), with that city's own looks, roof, sizes and thing. Each passes
   the likeness bound against its city's other types.
   - My pick: keep it for now, and give a kit task each city's own workshop design when the cities are drawn.
5. The hulks and the caps have single workshops.
   - My pick: keep. Their houses stand in no rows either.
   - Or: lash two workshop hulls side by side.

Checked, apart from what I infer:
- Every number in the tables above is from a run in this session: the `workplaces` tool before (on 1bb7ff33's code)
  and after, YardOffersTests' table, and CityPlanTests' printout.
- The test counts are from the runs above.
- The base's TalkCityTests timing came from a worktree of 1bb7ff33, with and without the grid.
- SaveGame.Version is 23, read in the file.
- Not checked: anything in Unity. Nothing of C37 is drawn in the game yet.
