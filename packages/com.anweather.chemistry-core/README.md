# The spell chemistry core: a piece taken from the 5e game (D41)

The game's chemistry rules: what fire, water, heat and the rest do to the ground, one tick at a time, the same on
every machine. It is the 5e game's (`anweather/5e-compatible-game`) chemistry core, taken whole and **read only**. It
uses no game code. `../../docs/design/adr/0041-the-spell-chemistry-is-a-piece-taken-from-the-5e-game.md` says why.

## What is here, and where it comes from

- `package.json`, `Runtime/*.cs` (the `Chemistry` assembly: the world of cells, the rules, the chance port, lockstep)
  and `Runtime/Land/` (`Chem.Land`: maps, chunks, the land's generators), with their `.meta` files, exactly as the 5e
  game has them at the tag in `Vendored~/vendored.json` (`chem-core-0.1.0`, 8094f6e5), each file's hash beside it. Not
  taken: the 5e game's modes (`Runtime/Play`, `Golf`, `Dragon`) and its `CLAUDE.md`.
- `Vendored~/rules/`: the 5e game's six rule files the game takes (materials, reactions, sim, elements, spells, groups) at that tag, as they are. Unity does not read a folder ending in `~`.
- This README is the game's own; nothing else here is.
- **The game's rules** are `../../unity/Assets/StreamingAssets/Chemistry/`: those six files with only the game's own
  added (below). Spells and their groups come for the meteor (the user, 2026-11-29: "I want meteors"); nothing casts
  them yet.

## How to sync, and the read-only rule

`node tools/make/chemistry.mjs sync <the 5e clone> <tag>` takes the tag's files, writes their hashes, and makes the
game's rules again from the tag's with the game's own kept. `node tools/make/chemistry.mjs check` (the lint runs it)
fails on any file here the sync did not write, and on rules that are not the tag's with only the game's own. A fix to
the core goes to the 5e game, is tagged there, and comes back by a sync.

## Built and tested without Unity

`core/ChemLand/ChemLand.csproj` and `core/Chemistry/Chemistry.csproj` build the two assemblies from these files with
Newtonsoft.Json alone; `core/Tests.Chemistry` runs `core/Tests/ChemistryTests.cs` on the game's rules
(`dotnet test core/Tests.Chemistry`, 8 tests in about 7 s): the rules load and pass the core's own check; every
chance site is counted, and five minutes of a meadow fire leave the dice' stream untouched; 96 m of meadow (64 by 64
cells) lit at its middle gives the same hash twice and on another thread (kept at tick 600); a meteor cast on the
meadow lights a fire that spreads past its burst, the same hash twice (kept at tick 600); each patch material's
numbers come through the conversion below; one burning cell lights the next in six patches' time, and a front crosses
a strip of each kind at the patches' metres a second (within 15%; the cells' ragged eighth makes them 5 to 7% faster);
the boat's plank burns slower than the land's raw wood.

The Unity project does not take the piece yet. Taking it is a line in `unity/Packages/manifest.json`,
`"com.anweather.chemistry-core": "file:../../packages/com.anweather.chemistry-core"` (it needs Newtonsoft 3.2.2, which
the project already resolves). The two asmdefs name `Prototype.Analyzers`, the 5e game's own analyzers, which this game
does not have: Unity drops a missing reference without a word (as the 5e game's Punchy bridge found), and the 5e
game's plan is to drop it there.

## The game's own, beside the 5e rules

- **`sim.json`:** `"chance": { "adapter": "counted", "sites": {} }`, every site counted (D2, D23); `defense.kinds`
  empty (the 5e defense field is not the game's, and its raiders are entities not taken). Nothing else: the weather's
  meteors keep their spell.
- **`materials.json`:** the patches' materials (D38, `patches.json`) as material kinds of their own, after the 5e
  game's rows:

  | Patch material | Kind | catch | fuel (ticks) | heat | dampens | One burning neighbour lights it | Front, cm a second |
  |---|---|---|---|---|---|---|---|
  | plank | `plank` (seasoned) | 0.00833 | 1720 | 0.36 | 0.15 | 166.7 s | 0.90 |
  | mast timber | `mast-timber` | 0.00595 | 3796 | 0.55 | 0.28 | 152.7 s | 0.98 |
  | canvas | `canvas` | 0.0167 | 372 | 1 | 0.38 | 30 s | 5.0 |
  | thatch | `hut-thatch` | 0.0208 | 114 | 6 | 0.9 | 4 s | 37.5 |
  | tarred plank | `tarred-plank` | 0.0111 | 1350 | 1 | 0.35 | 45 s | 3.3 |
  | woven wall | `wattle` | 0.0139 | 192 | 3 | 0.8 | 12 s | 12.5 |
  | (the 5e game's raw land wood) | `wood` | 0.25 | 18 | 1 | none | 2 s | 75 |

  **The units: speed is kept, not time** (the user, 2026-11-29). A fire crosses ground at the same metres a second as
  it crosses a deck. A cell is 1.5 m and a patch 25 cm, so a cell is six patches across, and a cell takes six times a
  patch's time to light its neighbour: six times the patch's catch heat over the heat it is given. The core steps six
  ticks a second. `heat` is what a burning cell gives, in tens of the patches' heat a second (canvas's 10 is the
  core's 1, as grass's is). `catch` is set so that one burning neighbour, lit at the core's level 2, lights the cell in
  that time: 5 over 6 times the catch heat. `fuel` is the patch's burn seconds times 6, and as long again as the front
  takes to cross the cell: a cell burns from the moment its near edge catches until its far edge is burnt out, so it
  is still alight when its neighbour catches (plank: 720 ticks of burning and 1,000 of crossing). `dampens` is the
  share a damp cell's catch is cut by, so a damp one takes the patch's damp hold longer, a patch at a time. Measured:
  `ABurningCellLightsTheNextInSixPatchesTime` and `AFireCrossesTheGroundAtThePatchesMetresASecond`. Not carried: the
  patches' drying times (the core's damp lasts `water.dampTicks` for every kind) and their cooling. The 5e game's own
  kinds keep their own numbers.

  **Land and boat by kind:** the 5e game's `wood` (a bridge's raw planks) catches thirty times as readily, gives three
  times the heat and burns out in 3 s, its front 75 cm a second; the boat's seasoned `plank` takes 166 s to light its
  neighbour cell, under a centimetre a second. Lit at its middle, 96 m of plank has only the lit cell alight after
  100 s; of raw wood, all of it is burnt.

- **Two thatches, by name** (the user, 2026-11-29: two kinds). `thatch` is the 5e game's **Thatch roof**: loose and
  dry, it flares (catch 0.6, alight 3 s, heat 2.5), a roof meant to go up at a spark. `hut-thatch` is the boat game's
  **Hut thatch (packed, slower than a thatch roof)**: the village hut's packed thatch of `patches.json` (15 s alight,
  4 s to light its neighbour cell, heat 6). A rule that wants either names it; neither stands for the other.

## The chance sites, counted

With `counted` for every site nothing draws from the dice' stream (`RngState` is the seed after a long fire). How
each site is answered:

- **Added up place by place until it happens** (no draw): fire-spread, fire-smoke, cover-spread, raider-catch,
  react-chance, gas-shed, gas-decay, gas-drift, storm, meteors, rain-fill, rain-dry, freeze, snow-cover, snow-bank,
  fog-patch, melt, rain-douse.
- **The dice' average** (no draw): attack, damage. Nothing in these rules rolls them (no raiders, no strikes).
- **Dealt round by the world's seed** (a sequence for each site, the same every time; allowed under D2 as fixed by
  the seed and only hidden, the user, 2026-11-29):
  react-ticks, react-pick, gas-pick, scatter, strike-lands, hold-spawn. A fire deals only gas-pick, the cell its smoke
  drifts into (2,492 deals in five minutes of a meadow fire); hold-spawn belongs to the 5e modes, not taken.

## Not in it yet

- **Spells' inputs:** the spells are in the rules, but nothing casts one; when it comes, a spell is cast by what a hand
  holds (D7).
- **Meteors past the cells** (the user, 2026-11-29: "I want meteors. I also want to be able to cast a meteor into the
  ocean. And from a boat. And onto a boat from the land or from another boat."). A meteor on the cells works now (the
  weather's, or a cast: `AMeteorOnTheMeadowLightsAFireThatSpreadsTheSameTwice`). Each of the four cases is a
  requirement on how the cells meet the sea and the patches:

  | Case | A target outside the cells | What it does there | Its heat on a boat's patches | Cast from a moving deck |
  |---|---|---|---|---|
  | Into the ocean | the sea, which is not the cells' (the boats' waves and surf) | a splash, steam where it lands and a ring wave through the sea that rocks and can swamp boats near it (the user, 2026-11-29: "Splash, steam and a wave"); the wave needs the sea's wave bank to take a push at a point | none, unless a boat is within its burst | if cast from a boat, as below |
  | From a boat | wherever it is aimed: cells, the sea or a boat | as for that target | the caster's own boat if it falls short | the hand that holds the spell aims from the deck as it moves (D7: no new button); the aim fixed in the world, not the deck |
  | Onto a boat, from the land | a boat's patches | its burst on the patches it covers | the burst's heat put on each patch it covers (`Heat` or `Light`), its push on the boat as a blow | from the ground: the core's own cast |
  | Onto a boat, from another boat | a boat's patches | as from the land | as from the land | as from a boat |

  All four need the cells to meet the sea and the patches (below), and the host to run both.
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
  6. What the core lacks that the patches have: drying by kind, cooling, "soaked never catches", the signs of smoke
     and scorch before a flame. Asked of the 5e game, or done on the game's side of the seam?
  7. A meteor's target outside the cells (above): the sea and a boat's patches.
