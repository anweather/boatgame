# Living things: birds, fish and the reef

Code in `Assets/Boat/Scripts/Life/`, shapes in `Scripts/Look/`. The decision:
D14, `docs/design/adr/0014-life-does-what-it-needs.md`. What each thing does comes
from its needs and is fixed by the seed, the hour and the clock.

## Birds

- `BirdKind`: a kind's numbers (tern, booby, frigatebird).
- `Colony`: where a bird of an island's colony should be and what it is doing,
  pure arithmetic (`Colony.At`).
- `Birds`: bodies for the birds near the view: flocking, dives, the
  frigatebird's chase; drawn many at a time (`Bird.shader`, each with its own
  wing beat). `BirdShape` (`Look/`): a bird as a few faces.
- **The day's round fits a day of any length (B51):**
  - no flight out or home longer than `Colony.FlightHours` (2.5 hours of the
    day), so in a short day the fishing lies nearer (`Colony.Furthest`, `Far`:
    1.1 km for a tern at a day of 20 minutes, never nearer than 320 m past the
    island's edge);
  - the fishing and the nest counted in hours (`BirdKind.fishHours`,
    `nestHours`);
  - with the day running, each bird flies out once after its own hour of
    leaving, keeps its round, and flies home once from wherever its round has
    it (`StreamHours`); with the hour held (`Colony.hourStandsStill`) the
    streams go to and fro;
  - the fishing grounds glide from one day's place to the next, and a
    frigatebird robs the nearest colony whose fishing is in its reach.
- Their cries: `../Sound/CLAUDE.md`.

Check:
`unity command script eval --result-only -- --code 'return BirdTests.Report();'`
prints, at days of 20 and 48 minutes, each kind's share away at 7:00, noon and
17:00 and home at 18:30, and the largest step any bird's place takes.

## Fish

The same way: `Shoal` (which schools and packs there are and where each one's
middle is, pure arithmetic, with `FishKind`) and `Fish` (bodies near the view:
schooling, bolting from hunters and swimmers; `Fish.shader`, `Look/FishShape`).

**Which schools are near is found on a worker (B71):** every 2 s `Fish` asks `Shoal.Near` (the island plans' depths
round each island, 4.5 to 8 ms on the PC, which came every 2 s in every bench view and with the sky's probe made
the village's frames 18 to 20 ms) on a worker thread into a second list, and takes it up the frame it is done; under
the scripted clock it asks in the frame, as before. The reef does the same since T94: its look each second for the
islands near the view (`IslandPlan.Near`) is made on a worker and taken up when done (`Reef.looking`); under the
scripted clock in the frame.

## The reef

`Reef`: what grows on the sea bed round an island: coral on rocks, sea fans,
sea grass and weed from the island's seed, a patch of bed at a time, each
thing stood on the bed as drawn (`Look/ReefShape`, `Reef.shader`, swaying);
and the rock roofs of the tunnels under the reef (`IslandPlan.Tunnels`).

**A patch's work is spread (T90):** each patch first measures where a tunnel's roof would be (`Reef.RoofHeights`,
two of the island's heights at each point of a 0.7 m grid, about 15 ms on the PC) on a worker thread, then grows its
rows, as many a frame as fit `FrameWork` (each row `RowWork` and the points it adds: a row with nothing in it about
0.15 ms on the PC, and 0.17 ms more a thousand points), then makes its mesh (`ReefShape.Building`) a step a frame: its points, colours and sway;
its triangles; its normals; its bounds. Before, the roof's grid was measured in the frame the patch began, for every
patch of an island with tunnels, so aboard off the village about 26 frames a minute took 18 to 22 ms. Under the
scripted clock (`GameClock.Scripted`) a patch is made as before (`RowsAFrame`, 6 rows a frame, the roof's grid and the
mesh in one frame each), so a scripted run's lines are the same.

## Other shapes from numbers (`Look/`)

- `PalmShape`: a palm grown from numbers; `PalmPlan` (core, B92) its numbers: the lean, where the crown
  stands, the trunk's darker foot, the fronds' darker undersides, and the island's palm shade map; `FrondPlan`
  (core, B143) its fronds: midrib and leaflets, length, droop, age and tears, and the fronds' paint.
- `Paint`: textures painted from numbers (planks, grain, bark, sail cloth);
  the builder saves them to `Textures/`.
