# Every ember glows, and no room works out its light at the start

Brief 647, 31 December 2026, branch `feature/embers-and-rooms`, on `bugfix/third-build-last`. **No Unity was here: nobody has seen any of it in the game.** It is tested as rules, compiled as Unity compiles, and pictured by the kit bench with the game's own shader.

**In short.** The coals of every fire the kit draws give light of their own, for no draw more. Home's eight rooms are read from the disk after the first start, and the new ship's inside comes with the game.

## 1. The embers

![Five fires, before and now: the ship's stove, the shipyard's hearth at dusk, a baker's stove and oven, a stilt house's hearth, the hearth on the giant](pictures/five-fires-before-now.jpg)

(Left before, right now. Only the shipyard is at dusk; the four rooms are by night. The stove's coals are white on the left because the bench hangs a lamp right in front of them; that is the bench's, not what the game showed.)

- **How:** a coal's colour carries a mark that the kit's shader reads, so it glows inside whatever larger shape it is drawn into, near and far. No new draw, no new form of the shader.
- **Dull red to orange, with ash in it, and it breathes.** By day it is a quarter fainter. Beside its old self at noon it is a little paler, for the old paint was very bright in the sun: ![At noon](pictures/by-day-before-now.jpg)
- **Dying down where the game knows the fire:**
  - the home village's hearths, by the hour: they fall through the morning to a third, and are nearly out where the storm put them out;
  - the great cities' and towns' rooms, as their own fires burn (banked, by day, in the evening);
  - a village's supper fire, down to its last glow and in the rain;
  - the fire at the new home, as it is being lit.
  - **Not known, so always in full glow:** the ship's stove and galley, the shipyard, the small islands' homes, fires in streets and works.
- **Some coals were painted in the red of a board,** so they would have stayed dark: the giant's hearths and half of those in the town under the caps. They are coals now.
- **A test refuses a painted ember** (`EmbersGlowTests`): a coal in a board's red, or a new way of drawing by looks that leaves the mark out.

### Every one of them

| Where | Fires |
|---|---|
| The ship | the cabin's stove, the galley's fire, a pan of coals |
| The shipyard | the kettle's hearth, the steam box's, the fire on the older slip |
| The home village | the homes' hearths as they were before the village was made anew, the gathering fire under its lid in the rain (near village too), a fire being lit |
| Cottages with things in them | the raised hearth |
| Under the caps | stove, great stove, ember pot, baker's oven, smoking rack, the boat slip's stove, the dye works |
| Chalk | the hearths and fires in rooms |
| Fjord | the hearth in a house, the hearth house |
| The giant | every hearth, small and big |
| The hulks | galley stove, ember tray, cook stall, fire basket in the street |
| Bone | flames in homes, the landing's try pots, hanging lamps, the censer |
| The rookery | the evening fire, the hearth in a room |
| Salt | oven, boiling house, glass works (two) |
| Stilts | every hearth |

File and line: `git grep -n "CityLooks.Ember"`. The small islands' homes use these same pieces.

## 2. The rooms' light

![Two rooms by noon, before and now: a home, and the new ship's lower deck](pictures/two-rooms-before-now.jpg)

(Left as it looks until the light is there, right with it. A home by day hardly differs; the ship does.)

Measured with .NET on four cores, by `core/Experiments/E0647`; Unity's own runtime is slower, how much is not known:

| | Places | At every start, before | Now |
|---|---|---|---|
| Home's rooms (5 round huts, 3 long houses) | 8 | 1.6 s, 5.4 s of one core's work | the same once for each world, then read |
| The ship's inside, new | 1 | 5.4 s, 21 s of work | read, 0.02 s |
| The ship's inside, once a city has given her something | 1 | 6 s, 23 s of work | the same once for each gift, then 0.3 s for her shape, and read |

All nine read from the disk take 0.08 s.

- **Home's rooms differ in every world,** for size and door follow the hill. They are kept on the disk, 2 to 4 KB each. A moved wall or a new build of the game lays its own.
- **The new ship is the same in every game,** so her light is shipped. Move a wall or a window of hers and `ShipMadeDarkTests` is red until it is laid anew (10 s; the test says how).
- **The build grows by 33 KB.** In memory it is the same box as before.

## Right, not right, next

- **Right:** whole and green: `Tests.Kit`, `Tests.Dark`, `Tests.Land`, `Tests.Light`, `Tests.Ship`, `Tests.Editor`. Of `Tests.Boats` I ran the made ship and the slip (39), of `Tests.Islandmaker` the rooms and things whose coals changed (some 90), all green. No other project was run. All 88 assemblies compile, and the kit's shader by the newer compiler. The lint has no errors.
- **Not right, worst first:**
  1. Nothing was seen in Unity. How bright the coals are was set on the bench alone: `KitEmberBright` and `KitEmberHot` in `KitEmbers.hlsl`.
  2. The older compiler refuses one form of the kit's shader, with every kind of picture switched on at once (too many samplers). It refuses the same form without this change, and no material was found that asks for it.
  3. The first start in a new world still works out home's rooms, and so does each new gift to the ship; until it is done they look as on the left.
  4. The coals have no halo and light nothing round them; the fire's own light does that, as before.
  5. In the town pictured as one sheet by the bench (not used in the game) coals are still painted.
- **Next, for the PC:** the ship's stove and a city's hearth by night and at noon; the log of a second start, with no core busy on rooms; the hold in the first seconds of a new game.
- **Next, to build:** the cave behind the falls works out its light each time its island is raised (1.2 s); the same file would do.
