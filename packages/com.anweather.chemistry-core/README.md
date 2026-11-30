# The spell chemistry core: a piece taken from the 5e game (D41)

The game's chemistry rules: what fire, water, heat and the rest do to the ground, one tick at a time, the same on
every machine. It is the 5e game's (`anweather/5e-compatible-game`) chemistry core, taken whole and **read only**. It
uses no game code. `../../docs/design/adr/0041-the-spell-chemistry-is-a-piece-taken-from-the-5e-game.md` says why.

## What is here, and where it comes from

- `package.json`, `Runtime/*.cs` (the `Chemistry` assembly: the world of cells, the rules, the chance port, lockstep)
  and `Runtime/Land/` (`Chem.Land`: maps, chunks, the land's generators), with their `.meta` files, exactly as the 5e
  game has them at the tag in `Vendored~/vendored.json` (`chem-core-0.1.0`, 8094f6e5), each file's hash beside it. Not
  taken: the 5e game's modes (`Runtime/Play`, `Golf`, `Dragon`) and its `CLAUDE.md`.
- `Vendored~/rules/`: the 5e game's four rule files at that tag, as they are. Unity does not read a folder ending in `~`.
- This README is the game's own; nothing else here is.
- **The game's rules** are `../../unity/Assets/StreamingAssets/Chemistry/`: those four files with only the game's own
  added (below).

## How to sync, and the read-only rule

`node tools/make/chemistry.mjs sync <the 5e clone> <tag>` takes the tag's files, writes their hashes, and makes the
game's rules again from the tag's with the game's own kept. `node tools/make/chemistry.mjs check` (the lint runs it)
fails on any file here the sync did not write, and on rules that are not the tag's with only the game's own. A fix to
the core goes to the 5e game, is tagged there, and comes back by a sync.

## Built and tested without Unity

`core/ChemLand/ChemLand.csproj` and `core/Chemistry/Chemistry.csproj` build the two assemblies from these files with
Newtonsoft.Json alone; `core/Tests.Chemistry` runs `core/Tests/ChemistryTests.cs` on the game's rules
(`dotnet test core/Tests.Chemistry`, about 3 s of tests): the rules load and pass the core's own check; every chance
site is counted, and five minutes of a meadow fire leave the dice' stream untouched; 96 m of meadow (64 by 64 cells)
lit at its middle gives the same hash twice and on another thread (kept at tick 600); each patch material's numbers
come through the conversion below, and one burning cell lights the next in the patches' time; the boat's plank burns
slower than the land's raw wood.

The Unity project does not take the piece yet. Taking it is a line in `unity/Packages/manifest.json`,
`"com.anweather.chemistry-core": "file:../../packages/com.anweather.chemistry-core"` (it needs Newtonsoft 3.2.2, which
the project already resolves). The two asmdefs name `Prototype.Analyzers`, the 5e game's own analyzers, which this game
does not have: Unity drops a missing reference without a word (as the 5e game's Punchy bridge found), and the 5e
game's plan is to drop it there.

## The game's own, beside the 5e rules

- **`sim.json`:** `"chance": { "adapter": "counted", "sites": {} }`, every site counted (D2, D23); `defense.kinds`
  empty (the 5e defense field is not the game's, and its raiders are entities the four files do not hold); no
  `spell` for meteors (spells are not taken yet). Nothing else.
- **`materials.json`:** the patches' materials (D38, `patches.json`) as material kinds of their own, after the 5e
  game's rows:

  | Patch material | Kind | catch | fuel (ticks) | heat | dampens | One burning neighbour lights it |
  |---|---|---|---|---|---|---|
  | plank | `plank` (seasoned) | 0.05 | 720 | 0.36 | 0.15 | 27.8 s |
  | mast timber | `mast-timber` | 0.036 | 2880 | 0.55 | 0.28 | 25.5 s |
  | canvas | `canvas` | 0.1 | 192 | 1 | 0.38 | 5 s |
  | thatch | `hut-thatch` | 0.125 | 90 | 6 | 0.9 | 0.7 s |
  | tarred plank | `tarred-plank` | 0.067 | 1080 | 1 | 0.35 | 7.5 s |
  | woven wall | `wattle` | 0.083 | 120 | 3 | 0.8 | 2 s |
  | (the 5e game's raw land wood) | `wood` | 0.25 | 18 | 1 | none | 2 s |

  **The units.** The core steps six ticks a second. `fuel` is the patch's burn seconds times 6. `heat` is what a
  burning cell gives, in tens of the patches' heat a second (canvas's 10 is the core's 1, as grass's is). `catch` is
  the patch's catch heat taken so that one burning neighbour, lit at the core's level 2, lights it in the patch's
  catch heat over the heat it is given (5 over the catch heat), before the core's up to an eighth of raggedness:
  `ABurningCellLightsTheNextInThePatchesTime` measures it. `dampens` is the share a damp cell's catch is cut by, so a
  damp one takes the patch's damp hold longer to light. Not carried: the patches' drying times (the core's damp lasts
  `water.dampTicks` for every kind) and their cooling.

  **Land and boat by kind:** the 5e game's `wood` (a bridge's raw planks) catches five times as readily, gives three
  times the heat and burns out in 3 s; the boat's seasoned `plank` takes 27 s to light from its neighbour and burns
  two minutes. Lit at its middle, 96 m of plank has 45 cells alight after 100 s; of raw wood, all of it is burnt.

- **The thatch.** The 5e game's `thatch` (a thatch roof, catch 0.6, 3 s) stays; the hut's thatch is `hut-thatch`, 15 s
  as the patches have it. Whether they should be one kind is the user's.

## The chance sites, counted

With `counted` for every site nothing draws from the dice' stream (`RngState` is the seed after a long fire). How
each site is answered:

- **Added up place by place until it happens** (no draw): fire-spread, fire-smoke, cover-spread, raider-catch,
  react-chance, gas-shed, gas-decay, gas-drift, storm, meteors, rain-fill, rain-dry, freeze, snow-cover, snow-bank,
  fog-patch, melt, rain-douse.
- **The dice' average** (no draw): attack, damage. Nothing in these rules rolls them (no raiders, no strikes).
- **Dealt round by the world's seed** (a sequence for each site, the same every time, but not a count one can read):
  react-ticks, react-pick, gas-pick, scatter, strike-lands, hold-spawn. A fire deals only gas-pick, the cell its smoke
  drifts into (2,492 deals in five minutes of a meadow fire); hold-spawn belongs to the 5e modes, not taken.

## Not in it yet

- **Spells' inputs:** no spells, entities or items files; when they come, a spell is cast by what a hand holds (D7).
- **The valley island:** the 5e valley as an island, made through the island maker (a PC round, after these rules).
- **Meeting the patches** (asked separately). What would be asked:
  1. Do the patches stay on things and the cells on the ground, linked where they touch (a hut on the ground, a
     beached boat), or do cells go onto things too?
  2. The beat they trade on: the core's 6 ticks a second against the patches' 4 steps, so every 0.5 s (3 ticks, 2
     steps)?
  3. Fire across the seam: a burning cell heats the patches over it by its heat, and a burning patch adds to the count
     of the cell under it?
  4. Water across it: a cell's standing water or damp wets the patches on it; a bucket on the ground is water on the
     cells; the sky's rain falls on both.
  5. One table: does `patches.json` read its materials' numbers from these rows, or do both keep theirs, pinned
     equal by a test on each side?
  6. The scale: a cell is 1.5 m and a patch 25 cm, and these kinds keep the patches' neighbour-to-neighbour time, so a
     front of cells runs six times the metres a second of a front of patches. Keep the time, or keep the speed?
  7. What the core lacks that the patches have: drying by kind, cooling, "soaked never catches", the signs of smoke
     and scorch before a flame. Asked of the 5e game, or done on the game's side of the seam?
  8. One thatch or two (above).
