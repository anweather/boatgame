# #1208: a sand spit off the downwind point, a bar between twin lobes

**Verdict: needs Unity to tell, with the outside half for it.** In plan a spit off each made island's downwind
point makes its pale water point downwind: the bearing from an island's middle to the middle of its pale water is
within 30 degrees of downwind on 65% of islands with the spit, against 22% today (33 degrees off on average,
against 84). It fits 137 of 150 small islands, costs about a tenth more to make the heights, keeps every reef gap
open and takes no landing but through a fault of the landing check (below). The bar ties a twin island's lobes
on all 30 twins tried. Whether the pale tongue is seen from the deck at 300 m and 1 km, and reads as "the lee is
there", is the sea's colour over shallow sand: only Unity can show it.

## The question

Issue #1208, after Artifexian's "Coastal Landforms for Fantasy Mapping": would a low tail of sand off a made
island's downwind point (a spit, curved back at its tip, pale shallow water round it), and a sandbar joining two
islands that lie close (a tombolo, awash at its middle), tell a crew which way the weather comes from and where
the shallows are? Today every made island's sand ends at its smooth outline, and the sea floor falls away from it
the same on every side but for its beaches and cliffs.

## What was built

`core/Experiments/E1208/`, its own console program; it reads the core and changes nothing.

- `core/Experiments/E1208/SpitTrial.cs` copies `IslandShape`'s `Height` and `GroundAt` and lays sand on top,
  joined to the island's own ground with a small rounded fillet (0.8 m):
  - **the spit:** the low shore (the ground 8 m in under 2.6 m, beach or low) farthest downwind within 45 degrees
    of downwind, the wind the belt's at the island's place (`WindBelts.Wind`). From there a crest of sand runs
    downwind, 0.2 to 0.8 of the island's radius long, 0.2 to 0.6 m above the water at its root sinking to awash at
    its tip (slowly, then faster), a tenth of the radius wide (5 to 25 m) narrowing to three-fifths, its last
    two-fifths curling back 20 to 60 degrees to the seed's side; round it a shelf falls at 0.06 for 50 m, then
    steeply to the sea floor. Inside a reef it stops at 0.7 of the way to the reef.
  - **the bar:** for a twin island whose two lobes have water between them, a crest from shore to shore along the
    line of the lobes' middles, bowed downwind by 0.15 of the gap, 0.2 to 0.4 m up at its ends and -0.3 to +0.1 m
    at its middle, 6 to 30 m wide, the same shelf round it.
  Every number from `Seeded.Plan` on the island's seed.
- `core/Experiments/E1208/Program.cs` takes, in a seeded order across each of worlds 1 to 5, 30 islands of 300 m
  across or less (islets, small and medium) and 6 twin islands, 150 and 30 in all, no grown land. Run:
  `dotnet run --project core/Experiments/E1208 -c Release -- <folder> 30`. The whole output is
  `docs/research/experiments/1208-spits-and-bars/run.txt`.

## What was measured

**Which islands get a spit:** 137 of 150 (islets 44 of 50, small 47 of 52, medium 44 of 46); 13 have no low
shore within 45 degrees of downwind (cliffs or high ground there). Spits 58 m long on average (10 to 227).

**Does the pale water point downwind?** The bearing from the island's middle to the middle of its water shallower
than 3 m, against downwind, on the 137:

| | off downwind on average | within 30 degrees |
|---|---|---|
| today | 84 degrees | 22% |
| with the spit | 33 degrees | 65% |

The spit adds pale water 28% of the island's own on average (up to 143% on an islet).

**Landings** (`IslandCheck.Landings` on the trial's ground, from past the spit's shelf): 531 before, 558 after;
4 gone, and those 4 islands are left with none. On each of the 4 every one of the 120 rays the check casts was
landable before and 118 or 119 are after: the spit's shallows cut a lone ray, and the check bridges a lone
unlandable ray inside a run of landable ones, so when every unlandable ray stands alone no run begins and it gives
no landing at all. The islands can be landed on all round; the check is at fault (#1207 met the same). The reef's
gap: 40 of 40 still a way in.

**Bars:** all 30 twins tried have water between their lobes and get a bar; its middle at -0.09 m on average, 18 of
the 30 under water at the middle. Landings 149 before, 159 after, none gone, none left without; but the reef's gap
is blocked on 1 of the 4 reefed twins (the bar crosses the way in), which the real task must keep clear.

**Bars between placed islands:** none to lay. No two of the 2,729 islands the five worlds place lie closer than
twice the smaller one's radius: `IslandLayout` keeps 250 m of open water beyond every island's reach. Only twins
can carry a bar.

**Cost** (the heights of a 241 x 241 grid over the same square, the processor's time, the best of two runs of
250 ms or more, on the 137 islands with a spit and the 30 with a bar): 22.8 ms an island today, 25.4 ms with
the spit or bar, 11% more.

## The pictures

North up, the belt wind's way the white arrow in each corner; before on the left, after on the right
(`pictures.txt` names each).

- `docs/research/experiments/1208-spits-and-bars/spits-1.png` and
  `docs/research/experiments/1208-spits-and-bars/spits-2.png`: ten islands from the five worlds. The spit is the
  pale tongue more than the sand: on an islet the sand is a sliver, the shelf round it a patch as big as the
  island's own shallows. Inside a reef (the risen-reef caldera) it stays in the lagoon.
- `docs/research/experiments/1208-spits-and-bars/close.png`: three spits close, about 400 m across each: the root
  off the beach, the crest above water for most of its length, the hook under water at the tip drawn by its pale
  shelf.
- `docs/research/experiments/1208-spits-and-bars/bars.png`: four twins. Where the lobes nearly touch (the first two)
  the bar hardly shows; where they lie apart (the last two) it draws a clear tombolo, awash at the middle, bowed
  downwind.

## How it went

1. A capsule of sand and a shelf at the beach's slope to the sea floor: the shelf was cut off square by the
   capsule's box (the beach's slope runs 500 m to the floor).
2. The shelf at 0.06 for 50 m, then steep: no box, but the spit read as a straight plank and crossed a reef.
3. The crest above water for longer so the curl shows in the sand, wider at the tip, stopped inside a reef,
   joined to the island with a fillet: what is shown.
4. A flared root (twice as wide where it leaves the island) to soften the corner: it made a blob with creases in
   its shelf, and was taken out.

## What Unity must tell

The plan says the tongue points downwind and costs little; it cannot say whether a crew sees it. The sea's colour
over sand 0.5 to 3 m down, from a deck at 300 m and 1 km, at noon and at a low sun, on two islands with spits and
one twin with its bar: is the pale tongue seen, and does it say which side is the lee? If it does, the real task
is: behind a recipe flag in `IslandShape`, the spit and the bar as here (the bar only on twins, kept clear of the
reef's gap), and `IslandCheck.Landings` fixed so a ring landable but for lone rays is one landing. The spit's
shallows are a grounding danger with its own warning sign, the pale water, as the rules ask.

## The game half

Built on 2026-12-22 behind the switch `-sand-spits` (off by default), with made islands (`-made-islands`).

**The files:**
- `unity/Assets/Boat/Scripts/IslandMaker/SandSpits.cs`: the spit and the bar as the trial had them, every number from
  the island's seed.
- `unity/Assets/Boat/Scripts/IslandMaker/IslandTrials.cs`: which islands are asked. Once a world's islands are placed
  and its cities chosen, each island of 300 m or less, and each twin island, that is not a city's gets the steady belt
  wind at its place written in its recipe. An island is fitted as it was first, so it is the same island on or off.
- `IslandShape.Natural` lays the sand over the island's own ground, `BeachAt` calls it beach. The belt wind reaches the
  island maker through `WindOverLand.Steady`, filled by `PlanFacesFilled`. It is the wind of the world's seed at the
  default pace, so every machine in a crew makes the same sand.
- The island cache needs no tag of its own: its key is made of every number of the recipe, the sand's wind now among
  them.
- `core/Tests.Islandmaker/SandSpitsTests.cs` and `core/Tests.Islandmaker/IslandTrialsTests.cs`.

**The landing check's fault is mended already.** The trial met a ring of shore landable but for lone rays that gave no
landing at all. `IslandCheck.Landings` on develop now gives that ring one landing (B486), so nothing in the check was
touched and nothing more is needed of it. The sand is still left off an island where it would take away any landing, or
shut a reef's gap, or fail the checks: with the check as it is now that was 13 landings on 13 of 1,940 islands of
seeds 1 to 4.

**Numbers**, 12 islands from each of seeds 1 to 20, 240 in all:
- 197 have a spit and all 24 twins have a bar; 38 are left as they were (most have no low shore downwind).
- Landings 1,002 before and 1,064 after, none gone. All 57 reef gaps that were a way in still are.
- The middle of the pale water is 33 degrees off downwind on average, 88 before, and within 30 degrees on 55% of the
  islands with a spit, 15% before.
- 40 of the 240 settled whole, those with no sand left out: every one passes its checks, no way is lost to it or over
  its grade.
- Off, the ground of every island of seeds 1 to 20 but the grown city islands (10,575 of them, sampled on 25 x 25
  points: height, shore, beach, cliff, reef, kind of ground) is develop's to the bit. A test holds seed 1's.
- **Time:** reading an island's ground costs about 5% more. Fitting and settling an island takes about 22% longer (828 ms
  to 1,013 ms in the tests' slow build): nearly all of it is making and checking the island a second time, once without
  the sand and once with, which a kept feature could do in one.

**How to see it:** `tools/views/far/e1208-sand-spits-views.txt`, eight views of three islands of seed 1, its two
commands at its top. `e1208-downs-wheel300m` should show it best: a 214 m spit where the water was 8 m deep.
`e1208-downs-deck1km` asks the harder question.

**Owed before the switch may go on by default:** the user's word on the pictures; the island made and checked once and
not twice; the spit's shallows judged as a grounding danger. `tools/work/prototypes.txt` names the experiments' own task
(#1101) for it as a stand-in, since no tidy-up issue is filed yet.

**Verdict: pending the Mac's pictures.**
