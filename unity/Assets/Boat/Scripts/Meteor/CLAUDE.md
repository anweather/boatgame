# Meteor: a meteor cast in play (D41)

The module `meteor` (`tools/work/modules.txt`): the Unity side of the strike (`../Strike/`, plain sums, D41). It
uses the strike, the sea, the land and the boats, and nothing uses it: nothing of it runs until the first cast
(`Meteors.Here` makes it then), and taking the folder out leaves the game as it was but for the sea's extension
point below.

## What is where

- **Plain C#, built and tested in the core** (`core/World/World.csproj`, `core/Tests/MeteorPlayTests.cs` in
  `core/Tests.Chemistry`):
  - `MeteorSpell`: the meteor's own numbers (`StrikeSpell`) read from `spells.json` and `sim.json` without the
    piece, which is not in the Unity project yet (its manifest line waits on the city merge); a test holds them to
    the piece's reading.
  - `MeteorFall`: the rock seen falling (D24), 260 m up and 70 m beyond the point, away from the caster, straight
    onto it in the spell's fall (11 ticks, 1.83 s).
  - `MeteorAim`: where the look meets the sea's surface or nearer ground (D7: what a hand holds and the look decide,
    no new button).
  - `RingRise`: a strike's `RingWave` as water added to the sea on the world's clock (tick = world seconds x 6):
    its height, its water's motion (up as it rises, out with a crest), and the numbers the sea's shader draws it by.
  - `MeteorPlay`: casts held until their landing tick, then resolved (`MeteorStrike.Resolve`) against what lies
    there then; a boat's heat goes to an `IStrikeHeat`, `NoPatchesYet` until D38's patches.
- **Unity, thin:** `Meteors` (the one MonoBehaviour: casts, the rocks, the landings, the blow on a hull's
  rigidbody, `METEOR` log lines), `MeteorTargets` (`IStrikeTargets` over `Every<Boat>` and `Islands`), `RingInSea`
  (a ring as an `ISeaHeightSource`), `MeteorLooks` (the rock, the splash column, the steam, the burst, with the
  village's flame and smoke shaders), `Editor/MeteorDev` (the dev cast below).
- **The sea's extension point** (in `../Sea/`, the sea's own): `SeaHeightSources`, a list of `ISeaHeightSource`
  whose height and flow `SeaSampler` adds to every sample (so every hull floats on a ring), and whose rings
  `SeaHeightSources.Draw` hands the sea's shader (`Shaders/SeaRingWaves.hlsl`, at most 4 at once, no cost with
  none). Anything else that adds water for a while (a wake that moves boats, a landslide's wave) can use it.

## Casting

No hand can hold a meteor yet: the game has no held thing with a use beyond carrying and letting go (`LooseKind`
has no spell, and D7 forbids a button for it). Until a spell is a thing a hand holds, a cast is for development
only: **Boat > Dev > Cast a Meteor Where the Eyes Look** in Play mode, or `Meteors.Here.CastAtLook(Camera.main)` /
`Meteors.Here.Cast(from, aim)` from a tool. Neither is in a build or on a player's button.

## What waits

- **The patches (D38):** `NoPatchesYet` keeps the heat each boat's points take. With the patches, each
  `PatchHeat` becomes `Patches.Heat(i, amount)` on that boat, and `MeteorTargets.StruckBoat` gives her real
  patches (their places and whether a point is on her) in place of a 0.5 m grid over her length and beam.
- **The cells:** a strike on land shows its burst and logs its `CellsCast`; with the piece in the project and the
  valley isle's cells in play, the host hands it to the core's `Cast(new CastCommand(...))` at its tick, and
  `MeteorTargets.GroundAt` answers with the isle's own cell.
- **Playing together (D19):** alone only. In a session the wave master of the domain where it lands (the keeper
  today, `Shared.Keeper`) should resolve it at its landing tick and send the strike (its `MeteorCast`, what it
  landed on and the boat's id, `ISharedBoat.Id`); every peer then makes the same `RingWave` from those numbers (its
  heights are whole-number sums, the same on every machine) and draws the rock from the cast. That needs a send on
  `ISharedWorld` and an RPC in `NetWorld`, both shared files, left for their own task; a crew member's cast logs
  that it was played alone.

## Checks

- `dotnet test core/Tests.Chemistry --filter MeteorPlayTests` (with the strike's own `MeteorStrikeTests`).
- `node tools/measure/meteor/meteor.mjs [--pictures <folder>]`: in Play mode on a flat sea, a cast onto the raft
  (the blow drives her down, a smaller ring, her heat kept), one into the sea ahead of her (the rock in the sky,
  a splash, the ring reaching her when `RingWave.ArrivesAt` says and her rise matching its height, about 2 cm
  apart), one from the eyes (the dev cast) and one onto the home island (the burst, no ring); pictures of each.
