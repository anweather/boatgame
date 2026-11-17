# A study of the 5e game's cell effects engine, for the boat game

This study looks at how the 5e game (`anweather/5e-compatible-game`) makes
things get wet, catch fire and pass fire on, one small square at a time. It
asks how much of that the boat game could use for wood on a boat getting damp,
wet, catching fire, and fire running along a big boat. Nothing in the 5e repo
was changed, and no code was copied.

- **5e repo as read:** branch `dev` at commit `50cf3653`, 2026-11-16.
- **Boat repo as read:** `CLAUDE.md`, `docs/IDEAS.md`, `docs/GLOSSARY.md`,
  `docs/backlog/tasks.json`, and the opening lines of `NetBoat.cs`,
  `SeaClock.cs`, `Boat.cs`, `Beam.cs` and `Hull.cs` on `u1-sailing-test`.
  Nothing else in the boat code was read.
- **File references** like `World.Sim.cs:566` point into the 5e repo. The core's
  files are in `packages/com.anweather.chemistry-core/Runtime/`, so only the
  file name is given for those. Other paths start at the repo root.
- Each point is marked **Checked** (I read the code or doc at that line) or
  **Inferred** (my reading or my suggestion, not something the code says).

## The words used here

The 5e game has words of its own. Here is what each one means in this study.

- **Cell:** one small square of the world. The 5e game's cell is 1.5 m across
  (the 5 ft square of the 5E rules). Each cell keeps its own state: what it is
  made of, how much water is on it, whether it is burning, and so on.
- **Grid:** the cells laid side by side in rows and columns, like squared paper.
  A cell's **neighbours** are the cells touching it. In the 5e game that means
  the four cells north, east, south and west, not the diagonal ones.
- **Chunk:** a block of 64 × 64 cells. The 5e world is stored and run a chunk at
  a time. A chunk is **active** (it changes each tick) or **inactive** (held
  exactly as it is). Chunks exist so a big world only runs near the players.
- **Tick:** one step of the simulation. The 5e game runs 6 ticks a second. In
  each tick every burning cell gets a chance to light its neighbours, water
  moves a little, timers count down, and so on.
- **State:** what a cell is like right now (dry, damp, burning at level 2 with 30
  ticks of fuel left, and so on).
- **Effect:** something arriving at a cell that may change its state. The 5e game
  calls these **elements**: fire, water, cold, lightning and others.
- **Rules file:** a JSON file that says what each material does. For example,
  "a log wall catches fire with this chance and burns for 140 ticks". Changing
  the file changes the game without changing code.
- **Seed:** one number that the whole world is made from. The same seed always
  gives the same world.
- **Random number generator (RNG):** code that gives a stream of numbers that
  look random. A **seeded** generator always gives the same stream from the same
  starting number, so it can be replayed.
- **Deterministic:** the same start and the same inputs always give exactly the
  same result, bit for bit, on any machine.
- **Lockstep:** a way to play together where every player's machine runs the
  whole simulation itself. Only the inputs are sent over the network, never the
  results. It works only if the simulation is deterministic.
- **Host / peer:** the host is the player whose machine runs the game for the
  group. A peer is any player's copy of the game, the host's included.
- **Command:** an input to the simulation, stamped with the tick it happens on,
  such as "fire arrives at cell (4, 7) on tick 312". In lockstep, every peer
  applies the same commands on the same ticks.
- **Hash (checksum):** a short number worked out from the whole state. Two
  machines compare hashes to find out whether their worlds have drifted apart.
- **Rigidbody:** Unity's physics body. It moves and turns under forces. Each boat
  in the boat game is one.

The boat glossary already uses **weather cell** for a patch of weather tens of
kilometres across (boat `docs/GLOSSARY.md`, "Weather cell"). A boat's small
squares need another word, or a qualified one, added to the glossary before
any of this is built (a question for Andrew, at the end).

## In short

1. The engine is the 5e game's **cell world** in its rules core. It is a flat
   grid of 1.5 m cells fixed to the world. Each cell holds its material, water,
   fire level, fuel and a damp timer. Fire passes to the four neighbours with a
   chance worked out from numbers in a rules file. Nothing in the 5e repo cuts a
   3D model or a prop into cells. A prop (a crate or a barrel) is one whole thing
   that reads the world cell under it.
2. Fire spreading **uses random draws**, from a seeded generator kept in the
   world's state. It is repeatable from the seed, but it is still a roll each
   tick. The same code base also has two ways to decide things with no roll at
   all, and the boat game's "no chance" rule fits those better.
3. In the 5e game every peer runs the cells itself, in lockstep. The boat game's
   host already runs each boat and sends its state. For a boat's few hundred
   cells, the host running them and sending what changed is the simpler fit.
4. The core can't be dropped onto a moving, turning boat as it is. Its grid is
   flat, square, fixed to the world and 1.5 m a cell. A boat needs its own small
   sets of cells in the boat's frame, with links between parts (deck to mast,
   hull to hull). The design and the rule tables port well. The code is best
   rewritten small, following it.

## 1. What it is and where it lives

### More than one thing fits; the cell world is the one

**Checked.** Three things in the 5e repo have something to do with cells and
materials:

| What | Where | Cells of its own? |
|---|---|---|
| **The cell world**: the grid, the rules and the tick | `packages/com.anweather.chemistry-core/Runtime/` (namespace `Chem`) | Yes. This is the engine the cell effects run on |
| **A prop's state**: a crate's or barrel's hit points and burning, as one whole thing | `PropState.cs:1-9`, used by `unity/Assets/Prototype/Scripts/PhysicsProp.cs:4-21` | No. It reads the one world cell under the prop (`PhysicsProp.cs:216`, `PropState.cs:113-130`) |
| **Buildings turned into cells**: a building's walls rasterised (drawn onto the grid) as wall cells | `Buildings.cs:1-8` and `BuildingRaster` at `Buildings.cs:347-361` | It lays its cells into the world grid. The roof is not cells (`unity/Assets/Prototype/Scripts/ValleyChemistry.Roofs.cs:6-16`) |

**Checked.** Nothing cuts a 3D model or a prop into cells. A search of the
repo's code and docs for "voxel" finds only a backlog note about caves
(`docs/backlog-archive.md:118`) and a third-party file. The nearest thing to
"cutting a model into cells" is `BuildingRaster`: it turns a building's plan
into world cells with whole-number maths only. It is flat (a footprint), and it
is in world cells.

The rest of this study is about the cell world, with the prop and the building
brought in where they help.

### The main files

**Checked** (file headers and code as cited):

| File | What it does |
|---|---|
| `Cell.cs:5-181` | What one cell stores (below) |
| `Chunk.cs:12-15` | Chunk size: 64 (`Shift = 6`) |
| `World.cs:25-40` | Makes a world of `w × h` cells from rules and a seed |
| `World.cs:735-745` | The seeded random number generator (mulberry32) |
| `World.Sim.cs` | One tick: fire, water, gas, weather, timers, in a fixed order (`World.Sim.cs:1-6`, `36`) |
| `World.React.cs` | The rule reader: "this element arrives at this cell", then the matching rules run (`World.React.cs:11-38`) |
| `World.Weather.cs:73, 80, 357-369` | Wind direction, rain, rain putting fires out |
| `RuleTables.cs:787-813` | Loads the rules files. Only `materials.json` and `reactions.json` are required; the rest are optional |
| `MaterialGroups.cs:54-57` | How a material's `burn` and `soak` groups become the numbers the code reads |
| `rules/materials.json` | Every material: ground, walls, wood, roofs, oil and so on |
| `rules/reactions.json` | What each element does to a cell, in order |
| `rules/sim.json` | The tick rate and the fire and water numbers |
| `Effects.cs` | `EffectCommand`: how a physics prop asks the cells for something (`Effects.cs:1-8`) |
| `unity/Assets/Prototype/Scripts/ChemGrid.cs` | The Unity side: steps the world within a frame budget and maps world points to cells |

**Checked.** The core has no Unity in it. Its assembly sets
`"noEngineReferences": true` (`Runtime/Chemistry.asmdef:17`). Its only
dependency is Newtonsoft JSON (`packages/com.anweather.chemistry-core/package.json`).

### How the world is cut into cells

**Checked.**

- The world is a flat grid. A cell has whole-number coordinates `(x, y)`, with
  x growing east and y growing south, and "they never move, whatever the view
  does" (`docs/GLOSSARY.md:48-52`).
- A cell is 1.5 m across. That number lives only in the Unity view
  (`ChemGrid.cs:19-20`, `cellSize = 1.5f`). The core counts in cells.
- Height is not a third dimension of cells. Each cell has a `Height` in steps of
  0.5 m raised or dug (`Cell.cs:91-95`). There is one cell per `(x, y)`, never
  one on top of another.
- Cells are stored in 64 × 64 chunks (`docs/GLOSSARY.md:54-57`). Fire, water
  and gas stop at an inactive chunk as if at a wall
  (`docs/GLOSSARY.md:91-97`).
- To find the cell under something, the view divides its world position by the
  cell size and rounds (`ChemGrid.cs:781-785`). There is no rotation and no
  moving frame.

### What a cell stores

**Checked** (`Cell.cs`). Fields most cells use are kept on the cell itself.
Rarer ones go in a side record made the first time one is set, so a cell of bare
ground takes 64 bytes rather than 128 (`Cell.cs:5-10`, `13-23`).

| Field | Meaning | Line |
|---|---|---|
| `T` | The material id (`"logwall"`, `"timber"`, `"grass"`) | `Cell.cs:32-41` |
| `Water` | Units of water on it, 0 to 32 | `Cell.cs:42-43` |
| `Frozen` | The water is ice | `Cell.cs:59-60` |
| `Cover` | What lies on it: oil, ash, snow | `Cell.cs:61-66` |
| `Fire` | Fire level, 0 to 3 | `Cell.cs:67-68` |
| `Fuel` | Ticks of burning left | `Cell.cs:69-74` |
| `DampUntil` | The tick until which it counts as damp; 0 is dry | `Cell.cs:106-114` |
| `Gas`, `GasAmt` | Steam, smoke or fog over it | `Cell.cs:75-84` |
| `Heat` | Ticks hot metal stays hot | `Cell.cs:124-129` |
| `Height`, `Life`, `Rust`, `Charge` and a few more | Raised ground, growing things, rust, lightning | `Cell.cs:85-153` |

The chunk keeps one more per-cell number for fire, `FireGeneration`: how many
cells this fire has travelled. It is used to make fire die away over distance
(`Chunk.cs:55`, `World.Sim.cs:626-628`).

So, for wood, the states the boat game asks about map like this
(**Inferred** from the fields above):

| Boat wording | In the 5e cell |
|---|---|
| dry | `DampUntil` passed and no rain |
| damp | `DampUntil` still ahead, or rain falling |
| wet | `Water > 0` on the cell (standing water) |
| burning | `Fire` 1 to 3, with `Fuel` counting down |
| burnt | `T` changed to what it burns to (`rubble`, `pit`, `stump`) |

There is **one** damp state (a timer), not a sliding scale of wetness. Wood
holds no moisture amount of its own.

### The wood materials

**Checked** (`rules/materials.json`):

| Material | Catch chance | Fuel (ticks) | Damp makes it | Burns to | Line |
|---|---|---|---|---|---|
| Wooden bridge `wood` | 0.25 | 18 | (no soak group) | pit | 18 |
| Log wall `logwall` | 0.15 | 140 | (no soak group) | rubble | 19 |
| Thatch roof `thatch` | 0.6, heat 2.5 | 18 | catch × 0.5 | rubble | 39 |
| Shingle roof `shingle` | 0.15 | 120 | (no soak group) | rubble | 40 |
| Timber `timber` (crates and barrels) | 0.15 | 140 | catch × 0.5 | (nothing) | 52 |

## 2. How effects start, spread and end

### What runs each tick

**Checked.** `World.Step()` runs one whole tick (`World.Sim.cs:25-30`). A tick
can also be cut into slices over several frames with `StepSome`, and the result
is the same however it is sliced (`World.Sim.cs:32-36`, `52-69`). The order is
fixed: burn, water check, springs, water flow, gas, the rest (weather, raiders
and so on), timers, then the dragon (`World.Sim.cs:36`, `106-176`). Cells are
visited in world row order, never in storage order, so every machine visits them
in the same order (`packages/com.anweather.chemistry-core/CLAUDE.md`, "Deterministic
everywhere").

In Unity, the view steps the world on its own clock at 6 ticks a second. It
spends at most 6 ms a frame on ticks and carries on with a tick the next frame
if it runs out (`ChemGrid.cs:682-691`, `698-734`).

### How an effect starts

**Checked.** Everything that changes a cell goes through one door,
`World.Apply(x, y, element, power, dir, direct)` (`World.React.cs:15-38`). It
looks up the rules for that element in `reactions.json` and runs them top to
bottom until one says stop. For fire on a cell (`rules/reactions.json:3-12`):

1. fog over it is burnt off;
2. mud puts the fire out;
3. oil or grease on it catches;
4. ice melts;
5. **water on it boils into steam, and the cell does not catch** (line 10);
6. a flammable material catches at level 2 (line 11);
7. otherwise it just gets hot.

Water arriving at a burning cell puts it out and makes steam
(`rules/reactions.json:33`).

Fire reaches a cell from:

- a spell;
- lightning;
- a burning cell next door;
- a prop. A burning crate sends `EffectKind.Burn` to the cell under it, and one
  that burns away leaves embers (`Effects.cs:11-29`, `63-75`,
  `World.Entities.cs:57-65`).

A rule may carry a `chance`, which is rolled last (`World.React.cs:218-224`).

### How fire spreads

**Checked** (`World.Sim.cs:544-665`). At the start of a tick the engine lists
the cells already burning (`World.Sim.cs:550-559`). A cell lit during the tick
first burns on the next one. For each burning cell (`World.Sim.cs:566-585`):

1. If water stands on it (and what burns is not oil on the water), the fire
   goes out and makes steam.
2. If it is raining, a roll may drop the fire a level (`World.Weather.cs:357-366`).
3. One roll for smoke.
4. **Spread:** for each of the four neighbours that isn't already burning and is
   in an active chunk, one roll against the spread chance. On success, fire is
   applied to that neighbour through the rules, as above
   (`World.Sim.cs:624-640`).
5. Fuel goes down by one. At zero the cell burns out (`World.Sim.cs:588-618`):
   it becomes its "burns to" material and may leave ash.

The spread chance to one neighbour is (`World.Sim.cs:642-652`):

```
chance = (spreadChance × catch × dryness × fire/3 × heat + downwind × catch × dryness) × rainDamp × fade
```

- `spreadChance` is 0.5 and `downwind` is 0.35 (`rules/sim.json:3`).
- `catch` is the neighbour's catch chance.
- `dryness` is 1, or `1 − dampens` when the neighbour is damp or it is raining
  (`World.Sim.cs:659-665`).
- `fire` is the burning cell's level.
- `heat` is the burning material's heat, 1 unless set (`RuleTables.cs:25`).
- `rainDamp` is `1 − 0.6 × wetness/100` (`World.Weather.cs:369`, `rules/sim.json:37`).
- `fade` makes fire weaker the further it has run, when a map turns that on
  (`World.Sim.cs:626-628`).
- The downwind part counts only toward the wind's direction, which is one of four
  (`World.Weather.cs:73`).

A neighbour that can't burn still has a small chance (0.04) of "heating", and
water next door has a chance to boil (`World.Sim.cs:648-651`).

**Inferred** (the numbers above worked through for a log wall):

- A log wall burning at level 2 lights a log wall next door with chance
  0.5 × 0.15 × 2/3 = 0.05 a tick. That is about a one-in-four chance each second,
  per neighbour.
- It burns for 140 ticks, about 23 seconds.
- Downwind the chance roughly doubles (+0.35 × 0.15 = +0.0525).
- The fire never grows past the level it was lit at. Spread fire is always
  level 2.

### How wet and damp work

**Checked** (`World.Sim.cs:240-300`, `416-480`).

- Every 8th tick (`soakPass`, `rules/sim.json:4`) each cell gets a soak pass.
- Thin water (2 units or less, with no deep water beside it) soaks into
  materials that have a soak rate, a unit at a time. Each unit soaked marks the
  cell damp for 600 ticks, about 100 seconds (`World.Sim.cs:449-468`,
  `rules/sim.json:4`).
- Mud dries back to dirt once it is no longer damp (`World.Sim.cs:474-480`).
- Being damp lowers the chance of catching and cuts the fuel, so a damp cell
  burns for a shorter time (`World.React.cs:267-279`, `DampFuel`).

**Checked, and it matters for the boat.** Timber, the log wall and the wooden
bridge have no soak rate. `SoakEvery` defaults to 0 (`RuleTables.cs:951`), and
`SoakIn` gives up when it is 0 (`World.Sim.cs:458-459`). So in the 5e game:

- water standing on wood keeps it from catching;
- wood only counts as damp while it rains.

Wood never soaks water up, and it never stays damp after the rain stops. The
boat game wants wood that gets damp from spray and dries out slowly, so that
part is new work, not a port.

### How a prop burns, as one whole thing

**Checked** (`PropState.cs`). A prop has no cells. Once a tick it looks at the
world cell under it (`PhysicsProp.cs:273-284`):

- **Catching uses no random numbers.** A prop of a flammable material catches
  once it has stood in fire for `1 / catch` ticks in a row, counted from the
  tick it first stood in it (`PropState.cs:36-45`). Timber (catch 0.15) catches
  after 7 ticks, a little over a second.
- It then burns for its material's fuel and loses hit points evenly over that
  time (`PropState.cs:28-34`, `113-130`).
- Water under it puts it out (`PropState.cs:141-145`).
- It hands fire back to the cell under it through `EffectCommand`
  (`PhysicsProp.cs:286-293`).

**Inferred.** This is the closest thing in the 5e game to "a boat part that can
catch fire". It has no "fire runs along it" inside one prop.

### What it costs

**Checked:** the numbers the repo has.

| Measured | Number | Where |
|---|---|---|
| One cell's memory | 64 bytes bare, 128 with its side record | `Cell.cs:7-9` |
| One active chunk (4096 cells), per tick | 0.02 ms on dry land, 0.2 ms over the lake, 0.3 to 0.4 ms over the sea | `docs/WORLD_STREAMING.md:195-199` |
| 3 × 3 chunks; 5 × 5 chunks; the whole valley (81 chunks) | 0.65 ms; 1.7 ms; 14.7 ms a tick | `docs/WORLD_STREAMING.md:197-199` |
| Stepping the world during the "wildfire" test (5 Fire Bolts with fire tuned to spread fast), M2 Pro | 2.03 ms mean, 15.7 ms worst, a frame (meadow with no fire: 1.74 / 15.1) | `docs/perf/2026-10-31-mac.md:69`, `145` |
| Drawing a wall of fire (426 burning cells, close up) | GPU 81 ms with the fire, 24 ms without. Most of it is lit smoke; the flames themselves cost at most 4 ms | `docs/perf/2026-10-31-mac-issues.md:142-148` |

**Checked:** there is no benchmark of fire alone on a small grid, and none of
the cost of a single burning cell.

**Inferred.**

- A longship of about 20 m × 4 m cut into 0.5 m cells is around 320 deck cells.
  That is under a tenth of one 5e chunk, and a whole 5e chunk of dry land costs
  0.02 ms a tick. The cells' tick will be cheap.
- What costs is drawing fire and smoke. The 5e numbers say smoke under fire
  lights is the expensive part.

## 3. What ties it to the 5e game, and what comes apart

### What ties it

**Checked.**

- **Spells.** A lot of the core is spell code: `World.Spells.cs`,
  `rules/spells.json`, `SpellRadial.cs`, `Combos.cs`, `World.Golf.cs`,
  `World.Dragon.cs`, the defense field's raiders (`World.Raiders.cs`). Fire
  spreading itself does not need spells. But `Apply` calls into raiders on every
  cell it touches (`World.React.cs:36-37`), and burning out a wall tells the
  building code (`World.Sim.cs:616`, `World.Shatter.cs:85`).
- **One big class.** `World` is one class split over about 50 files
  (`World.*.cs`). The fire code sits beside weather, the dragon, golf and saves
  in the same object, sharing one random number stream and one tick counter.
- **The 5E rules (SRD 5.2.1).** The 1.5 m cell is the 5 ft square
  (`docs/GLOSSARY.md:41-46`). Hit points, statuses and damage dice come from the
  5E rules (`rules/entities.json`, `rules/sim.json:7`). The material and fire
  numbers are the game's own, not from the SRD.
- **Rules tooling.** Rules are checked on load (`Rules.Check*.cs`), can be
  changed live by mods (`ModPatch`, `Rules.Mods.cs`), and are changed through a
  rules MCP server (`docs/adr/0013-*`). That is a lot of machinery the boat game
  doesn't need.
- **Networking.** The core holds the 5e game's lockstep session
  (`LockstepSession.cs:1-15`, `docs/adr/0019-*`). The cells are never sent; the
  inputs are sent in tick batches (`TickBatch.cs:1-9`). Hashes are compared
  every few ticks, and a new player joins from a snapshot.
- **Assets.** Flames are drawn with the Particle Pack's flipbooks, an Asset
  Store pack (`unity/Assets/Prototype/Scripts/FlameBank.cs:6-16`). Asset Store
  packs are kept out of git in the 5e repo (`CLAUDE.md`, "Generated output stays
  out of git").

### What comes apart

**Checked.**

- The rules loader needs only `materials.json` and `reactions.json`
  (`RuleTables.cs:789-790`). Spells and the rest are optional (`800-813`).
- Small worlds work: tests make worlds as small as 14 × 8 cells
  (`unity/Assets/Prototype/Chemistry/Tests/ChemistryTests.cs:1695`).
- `PropState.cs` is 149 lines, stands alone, and uses no randomness.

**Inferred.**

- **What is worth taking is the design and the tables, not the files.** The
  parts the boat game needs are about 150 lines spread through `World.Sim.cs`
  and `World.React.cs`: burn, burn out, spread, dryness, ignite, soak, dry out,
  and the rule reader. Taking them out of `World` would mean cutting them off
  raiders, buildings, weather, the log and chunks.
- The boat repo's `CLAUDE.md` says: "copy what's good for this game, rework or
  replace what isn't, and don't add a dependency on that repo". So depending on
  the core package is ruled out. Copying all of it would bring in about 45,000
  lines of mostly spell and world-building code.

## 4. Fit with the boat game's fixed rules

### Nothing random in play

**Checked.** The 5e engine rolls dice inside a tick. One shared seeded generator
(mulberry32, `World.cs:59-60`, `735-745`) is drawn:

- for every spread to every neighbour (`World.Sim.cs:634`);
- for smoke (`World.Sim.cs:581`);
- for rain putting a fire out (`World.Weather.cs:361`);
- for any rule with a `chance` (`World.React.cs:223`).

Its state is part of the world, saved and hashed, so a run is fully repeatable
from the seed and the same inputs. The 5e game tests this with fixed hashes of
the cells, its "goldens" (`packages/com.anweather.chemistry-core/CLAUDE.md`).

**Inferred: repeatable, but it is still chance.** The boat game's no-chance rule (D2) says "no
dice, no random rolls" and "every danger has a warning sign the player can learn to
read". A seeded roll each tick for each neighbour is repeatable, but a player
can't read it. The same fire on the same boat would spread differently if
anything else drew a number first, because every system shares one stream.

**Checked: the 5e repo already has two roll-free ways.**

- **Exposure counting** (`PropState.cs:36-45`). A thing catches after it has
  stood in fire for `1 / catch` ticks. Nothing is drawn, and a more flammable
  thing catches sooner.
- **A fixed turn from the cell's place** (`World.Sim.cs:462`). Soaking happens
  on the tick where `(tick/8 + x·7 + y·13) mod turns` is 0. Cells take turns in
  a pattern fixed by where they are, so a puddle shrinks from all over without a
  roll.

**Inferred: suggestion.** Give each boat cell a **heat** count instead of
rolls:

- each tick, a burning neighbour adds heat by its fire level times the
  material's catch;
- damp takes heat away, or slows how fast it builds;
- the cell lights when heat passes a set amount.

Fire then always runs the same way along the same boat in the same weather, at a
speed the player can learn: dry pine goes fast, a pitch-sealed damp plank goes
slowly. A small fixed spread per cell from its place (the `x·7 + y·13` idea)
keeps the fire front ragged without chance. This also drops the 5e game's
floating-point chances (`double`), which its own docs name as a risk between Mac
and PC (`docs/MULTIPLAYER.md:164`).

### Two players must see the same thing

**Checked: how the 5e game does it.** Every peer runs the cells.

- Only inputs travel: casts and `EffectCommand`s stamped by the host into tick
  batches (`docs/MULTIPLAYER.md:33-35`, `TickBatch.cs:1-9`).
- Physics props are run by the host only. The rest of the props' state goes over
  as burning, levitating and hit points (`docs/MULTIPLAYER.md:353-365`). What
  the host's physics does to cells becomes a command that every peer applies on
  the same tick (`Effects.cs:1-8`).
- Physics never decides shared state directly (`docs/adr/0004-*.md:5-13`).
- A Mac hosting and a PC joining ran 5 minutes with no drift, but with no casts,
  so fire spreading online across the two kinds of machine was not part of that
  test (`docs/STATE.md:8`).

**Checked: how the boat game shares a boat today.** The host runs each boat's
physics. The other machines get its position and a few values (sail, rudder,
oars, water in it) as network variables (`NetBoat.cs`, header and fields, in the
boat repo). The sea is computed on every machine from a shared clock in seconds
(`SeaClock.cs`).

**Inferred: the fit.**

- What wets a boat's cells comes from the host's physics: waves over the side,
  spray, the hull's triangles going under water (`Hull.cs` works out which are
  under every physics step), and the bilge water. Rain and lightning could come
  from the seeded weather.
- In lockstep, the host would have to turn every wetting into a command for
  every peer, as the 5e game does for props. That is the 5e pattern, and it
  works, but it needs a tick-stamped command channel the boat game doesn't have.
- **Simpler: the host runs the boat's cells and sends what changed.** A few
  hundred cells, each fitting in a byte or two, changing a few times a second,
  is a small message. A player joining gets the whole set once. That matches how
  `NetBoat` already works.
- Repeatability still matters for saves, for the scripted run and for tests, and that
  comes from the no-roll rules above, not from lockstep.

### Boats built from parts, each a rigidbody on a moving sea

**Checked.**

- The 5e grid is fixed to the world (`docs/GLOSSARY.md:48-52`), flat, and has
  one cell per spot (`Cell.cs:91-95`).
- Neighbours are always the four grid neighbours, found by chunk position
  (`Chunk.cs:178`, `World.Sim.cs:630-633`).
- Mapping a point to a cell has no rotation (`ChemGrid.cs:781-785`).
- Nothing in the 5e repo puts cells on a moving body. A crate moves, but it has
  no cells.

**Inferred: what a boat needs instead.**

- **Cells in the boat's own frame.** Each part keeps its cells in its local
  coordinates. A world point is turned into the part's frame (Unity's
  `InverseTransformPoint`) before it is mapped to a cell. The cells then ride the
  rigidbody however it pitches and rolls, and the physics never needs to know.
- **A grid of cells per part:** the deck, each side of the hull, the mast as a
  strip, perhaps the sail. Each one is small.
- **Links between the grids:** the mast's foot touches the deck cells round it, a
  plank's end touches the next plank, a lashing beam joins two hulls. So a boat
  is a graph of cells, not one square grid. Neighbours come from a list made
  when the boat is built, not from grid position.
- **When parts change, the links change.** A mast breaking or a beam snapping
  removes links. Lashing two boats into a catamaran adds them.
- **Cell size.** 1.5 m is far too coarse: a dugout is narrower than one cell.
  Somewhere around 0.25 to 0.5 m seems right. The 5e numbers are per cell per
  tick, so smaller cells make fire cross metres more slowly unless the numbers
  are retuned.
- **Upward.** The 5e grid has no "up". Fire climbing a mast faster than it
  creeps along a deck would be a new rule: a bonus for links that go up.
- **The sea itself.** The 5e water model (units of water flowing between cells
  by height) is for ponds and rivers, not open sea. The boat's sea is a wave
  function and should stay one. At most, burning oil floating on water
  (`World.Sim.cs:391-414`) is a later idea for the sea, and coarse.

## 5. What a port would take

### Copy as is (the ideas and the numbers, rewritten in the boat's style)

**Inferred**, each pointing at what was checked.

- **The material table idea:** one JSON row per material, with a `burn` group
  (`catch`, `fuel`, `heat`, `leaves`) and a `soak` group (`dampens`, rates), as
  in `rules/materials.json` and `MaterialGroups.cs:54-57`. Pine, oak, pitch-sealed
  plank, rope, flax sail and wet cloth become rows.
- **The ordered reaction list:** for each thing that arrives (fire, water), rules
  are tried in order until one stops, so "water on it beats catching"
  (`rules/reactions.json:3-12`, `World.React.cs:24-35`). A boat needs a handful,
  not a hundred.
- **The burn life:** catch at a level, count fuel down, burn out into a "burns
  to" state that the physics reads (charred, holed) (`World.Sim.cs:566-618`).
- **Exposure catching** from `PropState.cs:36-45`.
- **Damp cuts fuel and catch** (`World.React.cs:267-279`, `World.Sim.cs:659-665`).
- **Live cells only:** only cells that are changing do work, and a part with
  nothing live is skipped (`World.Sim.cs:229-269`, "live"; `docs/GLOSSARY.md`
  "Live cell / settled chunk").
- **Drawing:** one texel per cell in a small texture the part's shader reads,
  sent to the GPU only where it changed (`CellFxTexture.cs:6-15`). Flames as
  instanced quads placed from the cell alone, so a relit cell looks the same
  (`FlameBank.cs:6-16`). Keep the smoke cheap (see the cost table).

### Rework

- **The grid becomes a cell graph** per boat, in the boat's frame, with links
  between parts (section 4).
- **Rolls become heat counts** (section 4).
- **Wetness:** wood needs to take water up from spray and bilge and dry out
  slowly. That is a moisture count per cell, not the 5e game's single damp
  timer, which only applies while it rains to wood.
- **Ticks from the shared clock:** a fixed tick rate counted on the host from the
  boat game's clock, not Unity frame time.
- **Sharing:** the host runs the cells and sends what changed, through `NetBoat`
  or a sibling, plus the whole set on join.

### Leave behind

Spells, elements other than fire and water, chunks and streaming, the dragon,
raiders, golf, the Hold, buildings, mods and their checks, the rules MCP, the
lockstep session, the 5E hit points and dice, the cell water flow, the Particle
Pack.

### In what order

**Inferred.**

1. **Decide the words and the states.** What a boat's small square is called,
   and how many wetness steps there are and what each does. Then a glossary entry
   and an ADR, per the boat repo's rules. A paper test of fire on a raft deck
   might answer "is it fun to fight" first (boat `CLAUDE.md`, prototypes).
2. **A plain C# cell model with no Unity in it:** cells, the neighbour list, the
   material table, one tick of wetting, drying, heating, burning and burning out.
   Tests with a fixed hash of the cells after N ticks, so a change in behaviour
   shows up.
3. **Cut a boat into cells** from its boat stats and parts (`BoatDesign`, `Hull`,
   the mast and beams), one grid per part, with links. Test that a raft and a
   longship cut the same way every time.
4. **Feed it on the host:** hull triangles under water and bilge water wet cells,
   rain from the weather, and fire from whatever starts fires on a boat.
5. **Show it:** the cell texture on each part's material, then flames and steam.
   Check it on a big boat at sea, in a build, not only in the Editor.
6. **Share it:** the host sends what changed; a player joining gets the whole set.
7. **Give it back to the physics:** a burnt-through plank leaks, a burnt mast or
   beam fails, a burnt sail stops pulling. All of it should be readable first
   (smoke, charring, creaking).

### Questions only Andrew can answer

1. **Does a seeded roll count as chance under the no-chance rule (D2)?** Or must fire spread be
   readable, with heat counts and no rolls? This study suggests no rolls.
2. **What is a boat's square called?** "Cell" collides with the boat glossary's
   "weather cell".
3. **How many wetness states,** and what does each do: catch, smoke, weight, rot,
   leaks, grip underfoot?
4. **What starts fires with no spells?** A lantern, the cooking fire, lightning
   (the boat game has `Lightning.cs`), a signal fire, a spilt pitch pot? And what
   puts them out: a bucket (one of the hands' jobs), a wave over the side, rain?
5. **Which parts get cells:** deck and hull only, or the mast, the sail and the
   ropes as well? How small is a cell?
6. **What does burning do to the boat's physics:** a hole and a leak, a mast
   breaking, a sail gone? Or is it only for show at first?
7. **Host-runs-and-sends, or lockstep like the 5e game?** This study suggests
   the host runs and sends, to match how boats are already shared.
8. **Should the village use it too** (the village fire, the smokehouse), or only
   boats?
