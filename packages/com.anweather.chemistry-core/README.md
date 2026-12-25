# The spell chemistry core: a piece taken from the 5e game (D41)

The game's chemistry rules: what fire, water, heat and the rest do to the ground, one tick at a time, the same on
every machine. It is the 5e game's (`anweather/5e-compatible-game`) chemistry core, taken whole and **read only**. It
uses no game code. `../../docs/design/adr/0041-the-spell-chemistry-is-a-piece-taken-from-the-5e-game.md` says why.

## What is here, and where it comes from

- `package.json`, `Runtime/*.cs` (the `Chemistry` assembly: the world of cells, the rules, the chance port, lockstep)
  and `Runtime/Land/` (`Chem.Land`: maps, chunks, the land's generators), with their `.meta` files, exactly as the 5e
  game has them at the tag in `Vendored~/vendored.json` (`chem-core-0.1.1`, e6b869eb), each file's hash beside it. Not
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
(`dotnet test core/Tests.Chemistry`, 22 tests in about 8 s, the meteor's strike past the cells among them, below): the rules load and pass the core's own check; every
chance site is counted, and five minutes of a meadow fire leave the dice' stream untouched; 96 m of meadow (64 by 64
cells) lit at its middle gives the same hash twice and on another thread (kept at tick 600); a meteor cast on the
meadow lights a fire that spreads past its burst, the same hash twice (kept at tick 600); each patch material's
numbers come through the conversion below; one burning cell lights the next in six patches' time, and a front crosses
a strip of each kind at the patches' metres a second (within 15%; the cells' ragged eighth makes them 5 to 7% faster);
the boat's plank burns slower than the land's raw wood.

The Unity project takes the piece (I25): `unity/Packages/manifest.json` names it,
`"com.anweather.chemistry-core": "file:../../packages/com.anweather.chemistry-core"`, on Newtonsoft 3.2.2, which the
project already resolves. Its two assemblies, `Chem.Land` and `Chemistry` (which references `Chem.Land`), compile with
the game and go into a player build; since 0.1.1 they name no analyzers. In `tools/work/modules.txt` they are the
chemistry module's rows, and no game assembly references them yet: the first to is the live chemistry over the valley
isle's cells (I26), by a row that lets it.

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

- **Two more grasses** (I33): `dry-grass` (catch 0.5, alight 7 ticks) and `lush-grass` (catch 0.22, alight 10, a damp
  spell cuts it 0.6) beside the 5e game's `grass` (0.35, 8), for the valley isle's grass dry or lush by place
  (`unity/Assets/Boat/Scripts/ValleyChem/CLAUDE.md`), so its fire runs ragged, not square.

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
- **Meteors past the cells: the strike is built, in the core; the Unity side is not** (the user, 2026-11-29: "I want
  meteors. I also want to be able to cast a meteor into the ocean. And from a boat. And onto a boat from the land or
  from another boat."; into the sea: "Splash, steam and a wave"). A meteor on the cells works (the weather's, or a
  cast: `AMeteorOnTheMeadowLightsAFireThatSpreadsTheSameTwice`). Past them, the game's module `strike`
  (`unity/Assets/Boat/Scripts/Strike/`, plain C# using no other module and no Chem type; the core builds it with
  `core/World`, `core/Tests/MeteorStrikeTests.cs` proves it in `core/Tests.Chemistry`) resolves a cast as plain data:
  - **The cast** (`MeteorCast`): the caster's point, an aim point fixed in the world, the tick, the charge. The rock
    falls from the sky onto the aim the spell's fall after the cast (`meteors.fallTicks` in `sim.json`, 11 ticks,
    1.83 s), so the deck's motion does not carry it: a moving deck only changes where the boats are when it lands. An
    aim past the reach (`strikes.json`, 120 m; the user, 2026-11-29: a longer reach, 120 m for 60) **falls short**, at the reach along the line to it.
  - **What lies there** (`IStrikeTargets`, the host's, faked in the tests): asked at the landing point and tick, a
    boat that holds the point (`IStruckBoat.Holds`) first, the caster's own included, so a caster who sails under
    their own aim is hit; else the ground, `StrikeGround.Cells(x, y)` or `StrikeGround.Sea` (the host decides; the
    isle's looks would answer for the valley isle). A boat is a minimal face: her id, whether a point is on her, and
    each patch's place in the world at a tick (not D38's code).
  - **What it does** (`MeteorStrike.Resolve`):

    | Case | Lands on | What it gives |
    |---|---|---|
    | Into the ocean (from the land or a boat) | the sea | a `Splash` (the burst's 6.75 m, 8 m high, 2.5 s), a `SteamPuff` (81 cells of the core's steam at level 2, for 20 s) and a `RingWave` |
    | From a boat | wherever the aim lies at the landing tick | as for that target; the caster's own boat if she is under it |
    | Onto a boat, from the land | that boat's patches | the burst's heat on each patch it covers, a `Blow`, and a smaller `RingWave` from where she was struck, `wave.boatShare` (0.5) of a sea hit's height (the user, 2026-11-29: "Smaller ring too") |
    | Onto a boat, from another boat | that boat's patches | as from the land |
    | On the cells | the chemistry cells | `CellsCast`: the spell, the cell, dir 0, the charge and the landing tick, for the core's own `Cast(new CastCommand(...))`, unchanged (the same hash as the core's cast at that tick) |

    In every case each boat with patches inside the burst takes its heat and a blow, so a near miss in the sea still
    scorches a boat's near end.
  - **The burst on the patches:** a circle as wide as the core's 9 by 9 cell square, (radius + charge - 1 + 0.5) cells
    of 1.5 m (6.75 m). A patch d metres from its middle takes `power x charge x 10 x heatSeconds x (1 - (1 - edgeShare)
    d / R)` of the patches' heat at once (a `Heat(i, amount)` each): the spell's power held as the core's heat for 20 s,
    the patches taking the core's heat 1 as 10 of theirs a second (the materials' conversion above). The meteor's power
    3 gives 600 at the middle (more than any patch material's catch heat, mast timber's 140 the most) and 90 at the
    edge (edgeShare 0.15: canvas, thatch, woven wall and tarred plank catch there, a plank only smokes). The **blow** is
    an impulse at the covered patch nearest the middle: push 4 x charge x 500 N s, falling to a quarter at the edge,
    straight down at the middle and outward at the edge (2,000 N s at the middle, about 5 m/s to a 400 kg raft).
  - **The ring wave** (`RingWave`): one wave of 12 m, by deep-water physics for its length: its crests at the phase
    speed sqrt(g L / 2 pi) = 4.33 m/s (a period of 2.77 s), the ring itself, where the water rises, at the group
    speed, half that, 2.16 m/s (0.36 m a tick). It is 1.5 wave lengths wide (18 m, 8.3 s to go by a boat), starts at
    the burst's edge 1.2 m high, falls as one over the square root of how far it has gone and fades by e every 40 s,
    and is over when its crest would be under 2 cm (95 s, 221 m out). Highest crest: 0.96 m at 10 m, 0.61 at 20, 0.32
    at 40, 0.21 at 60, 0.10 at 100. `HeightAt(x, z, tick)` is whole-number sums (millimetres, micrometres, turns and
    shares in 2^30ths; only its start is worked in double, by + - * / and sqrt, which every machine rounds alike), so a
    cast gives the same heights to the micrometre on every machine and thread (a kept hash, `RingGolden`).
  - **The same on every peer (D19):** the ring, the splash and the steam are pure sums of the resolved strike (its
    landing point and tick, the charge) and the rules' files, with no clock, no seed and no draw: every peer that has
    the strike has them to the micrometre. Which target it hit depends on where the boats are at the landing tick, so
    the strike is resolved once, by the wave master of the domain where it lands (the host for the patches, D38), and
    the strike (where, when, on what) is what is sent; each peer then adds the same ring to its own sea. Two masters'
    boats differ a little before they meet (D19's drift); the ring does not.
  - **No draw:** nothing in the strike rolls, and a strike on the cells handed to the core leaves the dice' stream
    untouched (`RngState` the seed, 600 ticks on).
  - **The numbers are data:** `unity/Assets/StreamingAssets/Chemistry/strikes.json`, the game's own file beside the
    six (`StrikeRules`: every number required, a name it does not know or a number out of its range is a fault). The
    meteor's radius, power, push and fall are the spell's (`spells.json`, `sim.json`), given to the strike by the host
    as a `StrikeSpell`. **The plan** (the user, 2026-11-29): the reach and the burst's heat move onto the meteor spell
    in the 5e game's rules at a later chemistry-core tag, and the strike then reads them from the spell; the sea's and
    the boats' numbers (splash, steam, ring wave, the boat's ring share, the blow, the cells' metres and the patches'
    heat unit) stay in `strikes.json`. Until that tag they are here; the piece is not changed. The user kept the
    burst's heat (600 at the middle, 90 at the edge), the blow (2,000 N s at the middle) and the ring wave as built
    (2026-11-29).
  - **What the Unity side must still do:** the wave bank takes the ring (`SeaWaves.Sample` and the shader add each live
    ring's `HeightAt` and its water's motion; the bank's waves are plane waves, so a ring is a few uniforms of its own,
    dropped at `EndTick`, not a bank wave), and the boats float on it; the patches take the heat (`Patches.Heat(i,
    amount)` for each `PatchHeat`, in D38's units) and the hull takes the `Blow` at its point; the splash and steam are
    drawn (`Wake.Splash` for the rings and foam, a steam puff); the cells take the `CellsCast` at its tick; a hand
    holding the spell aims it (D7: no new button), the aim a point in the world where the look meets the sea or the
    ground; the strike is sent to every peer (above); and harm by sight (D24): the rock falling for its 1.83 s is the
    sign, seen before it lands.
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
  7. A meteor's target outside the cells: built as data in the core (above, the strike); what waits is the Unity side,
     the wave bank taking the ring and the patches taking the heat and the blow, aimed by what a hand holds.
