# Meteor: a meteor cast in play (D41)

The module `meteor` (`tools/work/modules.txt`): the Unity side of the strike (`../Strike/`, plain sums, D41). It
uses the strike, the sea, the land and the boats, and nothing uses it: nothing of it runs until the first cast
(`Meteors.Here` makes it then) but the charm laid at the start, and taking the folder out leaves the game as it was but for the sea's extension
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
  village's flame and smoke shaders), `MeteorCharm` (below), `Editor/MeteorDev` (the dev cast below).
- **The sea's extension point** (in `../Sea/`, the sea's own): `SeaHeightSources`, a list of `ISeaHeightSource`
  whose height and flow `SeaSampler` adds to every sample (so every hull floats on a ring), and whose rings
  `SeaHeightSources.Draw` hands the sea's shader (`Shaders/SeaRingWaves.hlsl`, at most 4 at once, no cost with
  none). Anything else that adds water for a while (a wake that moves boats, a landslide's wave) can use it.

## Casting: the meteor charm

A meteor is cast from the **meteor charm** (`MeteorCharm`, the user, 2026-11-29: "A held meteor charm"), a small
glowing orange stone, the one new thing a hand holds for it (D7: what a hand holds decides what it does, no new
button). The boat's loose things have no use beyond carrying and letting go, so the charm keeps its own hold, in
this folder, the way the dock's bell is struck: look and close a hand.

- **Getting one:** every session lays one at the start (`RuntimeInitializeOnLoadMethod`, once the player has
  stood a second): on the deck she starts on, a step from her and as far as it can be from the deck's handles (in
  the Editor and with `-aboard`, the raft), or on the ground before her (a build's start on the wreck beach). It is
  not saved, has no collider and no body, so it moves nothing in the world's physics.
- **Taking it:** look at it within arm's reach (12 degrees) and close a hand; it stays in that hand while the hand
  is held. Opening the hand lays it under the hand on a deck or the ground; over the water it goes back where it
  was. A handle or loose thing looked at wins the hand, as a handle wins over a bundle.
- **Using it:** holding it, the place where the look meets the sea or the ground (boats and sails looked through)
  shows as an orange ring the burst's size, where it will land (past 120 m, where it falls short). **Close the
  other, empty hand** to cast it there; one at a time, the next once the last has landed and half a second more.
- **Its look:** the village's flame shader tinted orange (`MeteorLooks.CharmMaterial`), the rock's too.
- For development, **Boat > Dev > Cast a Meteor Where the Eyes Look** in Play mode, or `Meteors.Here.Cast(from,
  aim)` / `CastAtLook(Camera.main)` from a tool, still cast without the charm; neither is in a build.

## What waits

- **The patches (D38):** `NoPatchesYet` keeps the heat each boat's points take. With the patches, each
  `PatchHeat` becomes `Patches.Heat(i, amount)` on that boat, and `MeteorTargets.StruckBoat` gives her real
  patches (their places and whether a point is on her) in place of a 0.5 m grid over her length and beam.
- **The cells:** a strike on land shows its burst and logs its `CellsCast`; with the piece in the project and the
  valley isle's cells in play, the host hands it to the core's `Cast(new CastCommand(...))` at its tick, and
  `MeteorTargets.GroundAt` answers with the isle's own cell.
- **The patches** and **the cells** above are all that waits.

## Playing together (D19)

A cast goes to every peer through the network's port, `Shared.Send.Meteor(from, aim, tick, landedOn, boat)`
(`ISharedWorld`; `NetWorld` forwards a crew member's to the host, which sends it to everyone), with `landedOn`
`Meteors.CastSent` (-1): every peer draws its fall. The keeper (the host, the wave master of the domain today)
alone resolves it at its landing tick, shows it, and sends it again with what it landed on (`StrikeOn`) and the
struck boat's network id (`ISharedBoat.Id`); every other peer rebuilds the same strike from that
(`MeteorPlay.Rebuilt`, against `HeardTargets`), whose ring wave, splash and steam are whole-number sums of the
landing point and tick, so they are the same to the micrometre (`MeteorPlayTests`). The blow and the heat are the
keeper's, who runs the boats; the others see the boat move as the network moves it. Alone, `Alone.Meteor` sends
nothing and the cast is played here. With several wave masters (B228), the master of the domain where it lands
should resolve it; today that is the host.

## Checks

- `node tools/make/net.mjs <folder> 60 local meteor` (`Net/NetMeteorTest`, after `node tools/make/build.mjs`): the
  joiner casts into the sea, the host onto the raft; both copies must log the same two strikes and ring heights.
- `dotnet test core/Tests.Chemistry --filter MeteorPlayTests` (with the strike's own `MeteorStrikeTests`).
- `node tools/measure/meteor/meteor.mjs [--pictures <folder>]`: in Play mode on a flat sea, the charm laid on the
  raft, taken, aimed, cast by the other hand (once while one falls) and laid again; a cast onto the raft
  (the blow drives her down, a smaller ring, her heat kept), one into the sea ahead of her (the rock in the sky,
  a splash, the ring reaching her when `RingWave.ArrivesAt` says and her rise matching its height, about 2 cm
  apart), one from the eyes (the dev cast) and one onto the home island (the burst, no ring); pictures of each.
