# D1. Unity infrastructure comes from the 5e game (2026-11-14)

**Status:** Accepted, amended by D41 (2026-11-29): the cell chemistry core is taken after all, as a read-only piece synced from a tag

- **Decision:** build in Unity 6.3 LTS (URP) and copy, then adapt, the
  infrastructure `anweather/5e-compatible-game` already has working:
  - **Multiplayer:** Netcode for GameObjects 2.x, one player hosting, Unity
    Relay with a join code, signed in anonymously (its `docs/MULTIPLAYER.md`).
    Physics objects are host-authoritative and players own their own bodies
    (its MULTIPLAYER §7). Boats follow that: **the host runs each boat**.
  - **Voice:** Vivox. (The 5e game decided this but has not built it; the
    working one is crew-build's, ported here as `NetVoice`: a plain group
    channel, with Unity's own 3D sound placing each voice at its speaker's
    head, because crew-build found Vivox's positional channel gave no left
    and right.)
  - **As ported (2026-11-15, `unity/Assets/Boat/Scripts/Net`):** its
    `NetSession` (host and join by address or by a Relay join code,
    anonymous sign-in, command-line flags for tests) and its rule that the
    host runs the physics while each player runs their own body. New here,
    because that game has nothing a player stands on that moves: a player's
    place is sent as a place on its boat's deck, not in the world.
  - **Updates:** Velopack (`SelfUpdate.cs`, `UpdateCheck.cs`, `UpdateBuild.cs`,
    the build stamp), the release steps (`docs/RELEASING.md`) and the
    `release` and `ship-update` skills. Alphas on this repo's GitHub
    Releases as pre-releases. As built (T87, D39): Velopack runs in a launcher
    beside the game, not in the Unity game, with channels, a hold and going back.
  - **The sea:** `Ocean.cs`, `Ocean.Tiles.cs`, its shader, `ShoreMap` and
    `WaterCurrents` as the starting point (D3 changes its clock).
  - **Small floating things:** `PhysicsProp`'s buoyancy and drag.
  - **Working habits:** scenes made by builder scripts (never hand-edited
    YAML), the measurer (`tools/probe.sh`, scripted scenarios with pass or fail
    JSON), `.editorconfig`, the glossary and ADRs.
- **Not copied:** the cell chemistry core, its lockstep simulation, the rules
  server and the web sandbox. They are machinery for spells, not boats.
  (Amended by D41: the cell chemistry core is now the game's chemistry rules, taken read only as a piece (its
  lockstep files come with it, used by nothing); the rules server and the sandbox are still not copied.)
- **Copy, don't depend:** the code is copied into this repo and owned here, so
  the two games can change apart.
- **A starting point, not a rule** (2026-11-14): copy a piece only where it's
  good for this game. Where it isn't, use it as a starting point or write our
  own. The sea is the first case: the 5e `Ocean` rolls swell in toward a shore
  along a shore map, and this game needs the open sea, so `SeaWaves` and
  `Sea` are new and only the shader's look was carried over.
- **Why:** it all works and has shipped to friends; rebuilding it would be
  weeks spent on what isn't this game.
- **Reopen if:** both games want the same fix often enough that a shared
  package would save work.
