# X20's report: a fire nobody fights takes the ship in about ten minutes

Built on `task/X20-fire-takes-ten-minutes` from `origin/integrate/core-waiting-2026-11-29`, with .NET alone (no Unity).

## Done when, line by line

- **The table before and after, 24 starts:** `docs/design/studies/fire-X20/README.md` (made by
  `ShipFireTests.TheTableOfTwentyFourStartsAndTheSameInRain`; the before rows are the same test given the base's
  `patches.json`). Before: the middle start had most of her burning at 7.0 min, but every dry start took her in 2.0 to
  4.4 min. After: the middle start 10.8 min (a tenth 4.3, half 9.2), the first 7.1 min, all 24 reach most; damp wood
  1.3 to 1.6 times slower; in rain no start burns half of her.
- **The fought table, one and two with buckets:** the same file. One beats a fire of 32 patches (2 m2) lit at once, two
  of 96 (6 m2). Counted from the first flame, one may start as late as 23 s (the galley), 38 s (a wall), 1.4 min (a
  lantern below), 1.6 min (a torch on deck); two 53 s, 1.1, 1.6 and 2.1 min.
- **Tests holding the bounds, as the storm's do:** `core/Tests.Boats/ShipFireTests.cs` (long, as `ShipInAStormTests`):
  the middle start between 8 and 12 minutes and none before 4; damp wood slower than dry in each of the 12 pairs and
  rain never letting half of her burn; where the start is wood, smoke at least a minute before a square metre burns;
  one beats a fire of 4 patches or more, two a larger one, and two may always start later than one; the raft and the
  canoe never lost in the first minute and saved by one with a bucket from 30 s after the first flame.
  `BoatFireTests.ABurntThroughDeckOpensOntoTheDeckBelowOrHerHoldNeverTheSea` (plain set).
- **The raft and the canoe by the same numbers:** the raft is lost (three quarters of her above the sea caught) in 2.1
  to 3.7 min, a damp raft never catches from a torch; the village canoe in 3.8 to 5.3 min. One with a bucket saves
  either. They do not need numbers of their own: they burn at the ship's pace over a few metres.
- **The check layers:** the change touches near (`BoatFire.cs`, its folder file) and shared (`PatchMaterial.cs`,
  `PatchRules.cs`); their checks (the body and hands guards, the quick scripted run, the golden views) need Unity and
  are the merger's. Nothing in the game calls the patches yet, so none of them should move.
- **`dotnet test core`:** 1,021 of 1,021 pass (19 min 52 s here). Every test of the fire classes with their long ones
  (`Patch*`, `BoatFire*`, `MastLightning*`, `ShipFire*`): 63 of 63 (8 min 40 s). The rest of the long set was not run:
  no other test uses the patches.
- **lint, modules, layers, doc-paths:** `node tools/work/lint.mjs` no errors; `modules.mjs` new: 0; `layers.mjs`
  near and shared; `doc-paths.mjs` and `tool-paths.mjs` every path there.

## The fire's pace, as a player would see it

A dropped torch or a spilt cooking pot smokes first. Flame shows within half a minute or so, and for the first minute
or two it is a patch of burning planks you could cover with a blanket: one sailor with a bucket puts it out. Once a
couple of square metres are alight, one bucket cannot keep up, though two can for a while. Leave it alone and by four
minutes a tenth of the ship is burning, by nine half of her, and at about ten minutes most of her. Damp planks hold out
a few minutes longer. Rain puts out what burns on open deck, but a fire below decks goes on. Lightning or a sail
catches faster: the flash, or the torch held to the cloth, is the warning there.

## How it was done

Only the file's numbers changed (X19's data, `patches.json` with the built-in rows). No rule changed:
- A warm patch keeps its heat four times as long (`coolShift` 5 to 7). Wood gives a quarter of the heat (plank 16 to
  3.6, tarred plank 24 to 10, mast timber 20 to 5.5, canvas 40 to 10, pitch 40 to 10) and burns four times as long
  (plank 30 to 120 s, tarred 45 to 180, mast timber 120 to 480, canvas 8 to 32, pitch 60 to 240). A plank burning
  alone now barely lights its neighbour, but three burning round one light it in about 10 s. So a fire is slow to
  start and fast once it has a front. That gives the minute of smoke and still takes the ship in ten minutes; slowing
  every number evenly cannot do both.
- Damp wood holds a flame off for less time (`dampHolds`: plank 15 to 5, tarred 10 to 4, mast timber 30 to 10, canvas
  5 to 3). Otherwise every damp start was over twice as slow, and the middle start fell past 12 minutes.
- The starters: the galley's embers smoulder (`cookHeat` 150 to 55, `cookPool` 30 to 3, `cookBurns` 30 to 90,
  `cookReach` 0.5 to 0.4). A torch gives 20 to 5.5 a second. A lantern's oil covers 0.3 to 0.2 m, a strike 1 to 0.5 m.
  A patch smokes from a quarter of its catch heat, not a half (`smokesAt`).
- Thatch and the woven wall are as they were (X18's), and the hut's test still passes.

## Found on the way

- **The wind does not fan a fire.** It only dries damp wood faster, so the calm and fresh-wind rows are the same on dry
  wood. Making it fan one would be a rule change, not a number.
- **The fire pace dial is steep now:** the fire lives just above the heat it needs. At `firePace` 0.5, X11's test deck
  goes out before it has all burnt; at 1.5, with a 1.25 dial, `PatchPackTests`' ship has 1,929 patches caught in two
  minutes; `Flammable(2)` takes her course in 23 s, not 113. The debug dial should be used in small steps.
- **The old tests' numbers moved and were set again:** the kept hash (now 46fcb4cc2e4bf3d1); the ship's course at 113 s
  and her lower deck at 269 (were 29 and 72); X11's deck burnt by 281 s (61); "damp is slow" now 1.25 times a dry
  deck's quarter (was 1.5, since damp holds off for 5 s now); a torch on damp plank at least half its hold later than
  dry (was 10 s); the galley's spilt embers smoke at once and flame at 42 s (they flamed at once);
  `AGuestAndOneWhoJoins...` holds its torch 30 s and throws its bucket at 90 s (at 40 s a bucket now puts the small
  fire out, which was the test's own fire); the raft's mast test runs 25 minutes (its foot burns 8).
- **`MastLightningTests` caught a fault in my first try:** a strike's reach of 0.25 m from the masthead's middle reached
  no patch (the mast's ring is 0.33 m out). It is 0.5 m now.
- **X16's long tables (`BoatFireTests`) and `PatchPackCostTests`' bytes a second** were measured on the old numbers.
  The tests pass, but the numbers in `Boats/CLAUDE.md` and `Patches/CLAUDE.md` for them are stale until they are run
  again. The Patches file says so.
- **What play has for a bucket:** nothing from the sea yet. The bilge bucket's dip is 1.3 s (`Bilge.scoopPeriod`); the
  8 s round trip is X14's and X16's assumption, kept.
- **The fire tests are slow on a small machine:** `TheCookingFireLeftBurning...` takes about 5 min here (its six seas
  rolling the ship, not the fire), and the whole plain set took 20 min on four cores.

## Questions for the owner (my pick first)

1. **Should a fresh wind fan a fire?** My pick: yes, downwind, as a later task (a rule: heat given times about 1.3
   downwind in a fresh wind). It would make the windy rows faster and the minute of smoke shorter, so the numbers would
   be set again.
2. **A sail and a lightning strike give less than a minute of smoke** (14 to 20 s for a sail, 32 to 60 s for lightning).
   My pick: keep it. A sail flares, and there the warning is the torch held to it, or the storm's glow and the flash.
   The other choice is to slow canvas, but a sail that smoulders for a minute would look wrong.
3. **"Most" is three quarters of her patches above the sea.** My pick: keep it. Two thirds would bring every time in by
   about a minute.
4. **A small boat lost in 2 to 5 minutes with nobody at her:** keep the same numbers (my pick), or slow the raft's logs?

## Checked, apart from what is inferred

Checked by running: every number in the tables above (`ShipFireTests`; the before rows on the base's file); the
bounds' tests; the deck hole's test for every seventh floor patch of the ship (something under each, the hold's bottom
under the lower deck, a 0.3 m thing drops through a dozen burnt patches and a 1.5 m one does not); `dotnet test core`;
the fire classes' long set; lint, modules, layers, doc and tool paths.
Inferred, not seen: how the pace looks in play (no Unity here); that the Unity checks of the near and shared layers
are unmoved (nothing in the game calls the patches yet); the 8 s bucket round trip; the Unity half of the deck hole
(written in `Boats/CLAUDE.md`, not built).
