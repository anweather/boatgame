# D41. The spell chemistry's rules are the game's, taken from the 5e game as a read-only piece, every chance counted (2026-11-29)

**Status:** Accepted (the user, 2026-11-29, `docs/work/RULINGS.md`: "the chemistry rules a piece of their own with no
boat-game code, proved without Unity", and "one set of chemistry rules": the spell chemistry's rules become the game's,
today's patches its first ingredients, "Maybe boat wood burns slower than wood in the land"). Amends D1. As built: the
piece, its rules and their tests in the core (task branch `task/X21-the-chemistry-rules-a-piece`); nothing in play yet.

- **Decision:** the 5e game's chemistry core becomes the game's chemistry rules, taken whole, never rewritten here.
  - **A piece, read only.** `packages/com.anweather.chemistry-core` holds the 5e core at a tag (`chem-core-0.1.0`,
    8094f6e5): its `package.json`, the `Chemistry` assembly (`Runtime/*.cs`) and `Chem.Land` (`Runtime/Land/`), with
    their `.meta` files; not its game modes (`Play`, `Golf`, `Dragon`). It uses no game code and the game's code is not
    in it. `tools/make/chemistry.mjs sync <the 5e clone> <tag>` takes a tag; the lint fails any change to the piece
    that no sync made (`tools/make/chemistry.mjs check`). A fix goes to the 5e game first and comes back with the next
    tag. This amends D1, which kept the core out; D1's "copy, don't depend" still holds: the copy is ours, built with
    nothing from the 5e repository.
  - **Where it lives:** outside `unity/`, so the Unity project takes it only when its line is added to
    `unity/Packages/manifest.json` (a local package by its path in this repository, the step after the city's merge),
    and the core builds and tests it now (`core/ChemLand`, `core/Chemistry`, `core/Tests.Chemistry`; the module
    `chemistry` in `tools/work/modules.txt`, which uses nothing).
  - **One set of rules.** The rules are the 5e game's six files (`materials.json`, `reactions.json`, `sim.json`,
    `elements.json`, `spells.json`, `groups.json`) in `unity/Assets/StreamingAssets/Chemistry`, with only the game's own
    added, which the sync keeps and the check holds: every chance counted; no raiders (the user, 2026-11-29: skip them;
    their entities are not taken); and material kinds of the game's own, after the 5e ones. A difference between two things that burn is two kinds, never
    a second system: the boat's seasoned plank is its own kind beside the 5e game's raw land wood.
  - **The patches' materials are the first kinds,** as data only: plank, mast timber, canvas, hut thatch, tarred plank
    and woven wall (`plank`, `mast-timber`, `canvas`, `hut-thatch`, `tarred-plank`, `wattle`), their numbers converted
    from `patches.json` (the piece's README gives the units). **A fire keeps its speed, not its time** (the user,
    2026-11-29): it crosses ground at the metres a second it crosses a deck, so a 1.5 m cell takes six times a 25 cm
    patch's time to light its neighbour, and burns as long again as its front takes to cross it. **Two thatches:** the
    5e game's `thatch` (Thatch roof, a flare of 3 s) and the boat game's `hut-thatch` (Hut thatch, packed, 15 s) are
    two named kinds (the user, 2026-11-29). The patches (D38) are not wired to the cells: how the two meet is asked
    separately.
  - **Meteors** (the user, 2026-11-29: "I want meteors. I also want to be able to cast a meteor into the ocean. And
    from a boat. And onto a boat from the land or from another boat."). The meteor spell and its rules are taken, and a
    meteor on the cells burns as any fire does, counted. **The strike past the cells** (the user chose "Boat core, no
    Unity" to start) is the game's module `strike` (`unity/Assets/Boat/Scripts/Strike/`, using no other module), plain
    sums proved in the core (`MeteorStrikeTests`): a cast's aim is a point in the world, the rock falls onto it the
    spell's fall after the cast (11 ticks), an aim past the reach falls short at the reach, and what lies there at the
    landing tick (asked of the host) decides: a boat that holds the point (the caster's own if she sailed under it),
    with a smaller ring into the sea from her, half a sea hit's height (the user,
    2026-11-29: "Smaller ring too"), else the cells (handed to the core's own cast, unchanged) or the sea (a splash, steam and a **ring wave** one 12 m
    wave long, its ring at the deep-water group speed, 2.16 m/s). Every boat inside the burst takes its heat on each
    patch it covers, the spell's power as the core's heat for 20 s at the patches' 10 to the core's 1 (600 at the
    middle, 90 at the edge), and a blow. Its numbers are the game's own `strikes.json` beside the six rule files. The
    ring is whole-number sums of the strike and the files, so every peer that is sent the strike has the same ring; the
    strike itself is resolved by the wave master of the domain where it lands (D19), because which boat it hits is
    that master's. Not built: the Unity side (the wave bank taking the ring, the patches the heat, the hand that aims
    it); the piece's README lists it. The user (2026-11-29) kept the burst's heat, the blow and the ring as built and
    made the reach 120 m. **Holes where it lands** (X26; the user, 2026-12-01, asked "Should a meteor on a ship tear holes
    in her?": "Yes, holes where it lands"): on the boat it lands on, the patches within `strikes.json`'s `tear.radius`
    (1.5 m) of the burst's middle on her deck, times their material's share (plank 1, tarred plank 0.8, any other
    none), break: her deck where it lands, her side where the burst reaches over the rail; the burst is a sphere round
    that middle and heats only the patches open to the sky, so the wood round the hole chars or catches by the patch
    rules. The keeper tears and heats; the patches' changes go to every peer as theirs do. **The plan:** the reach and the burst's heat move onto the meteor spell in the 5e game's rules
    at a later chemistry-core tag; the sea's and the boats' numbers stay in the game's `strikes.json`.
- **No hidden rolls (D2, D23).** `sim.json`'s `chance` is `counted` for every site: a chance adds up, place by place,
  until it happens, so the same start gives the same fire every time, on every machine and thread. The dice' stream is
  never drawn (its state is unchanged after five minutes of a meadow fire). What still is not a count: a roll gives the
  dice' average (attack, damage: nothing in these rules uses them), and a choice between places is dealt round by the
  world's seed (react-ticks, react-pick, gas-pick, scatter, strike-lands, hold-spawn; in a fire only gas-pick, the
  cell a smoke drifts into). These seed-dealt picks are allowed under D2 (the user, 2026-11-29): fixed by the seed and
  only hidden; none is a chance moment.
- **No new buttons (D7).** Nothing here adds an input. When spells come, what a hand holds casts them.
- **Why:** the user wants one set of rules, so that a spell's fire and a torch's behave alike, and wants parts that
  other games can take; the 5e core is built, tested and deterministic, and rewriting it here (as D38 rewrote it small
  for patches) would fork it.
- **Reopen if:** the game needs a change the 5e game will not take (then a kind or a rule of the game's own, or the
  piece forks); the counted fire plays too even or too slow (the counts' numbers first); or a dealt choice is felt as
  luck.
