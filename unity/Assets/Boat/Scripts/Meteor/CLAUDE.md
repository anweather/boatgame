# Meteor: a meteor cast in play (D41)

The module `meteor` (`tools/work/modules.txt`): the Unity side of the strike (`../Strike/`, plain sums, D41). It
uses the strike, the sea, the land and the boats, and nothing uses it: nothing of it runs until the first cast
(`Meteors.Here` makes it then) but the charm shelves (`CharmHands`), and taking the folder out leaves the game as it was but for the sea's extension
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
  village's flame and smoke shaders), `MeteorCharm`, `CharmShelf` and `CharmHands` (below), `Editor/MeteorDev` (the
  dev cast below).
- **Plain C# too:** `CharmShelfPlan`, the charm shelf's kinds, size, slots, places and how long a charm let go lasts
  (`core/Tests/CharmShelfTests.cs`, in `core/Tests.Chemistry` with the module's other plain code); where the shelves
  stand against the real ship and home island: `Editor/Tests/CharmShelfPlaceTests.cs` (Unity only).
- **The sea's extension point** (in `../Sea/`, the sea's own): `SeaHeightSources`, a list of `ISeaHeightSource`
  whose height and flow `SeaSampler` adds to every sample (so every hull floats on a ring), and whose rings
  `SeaHeightSources.Draw` hands the sea's shader (`Shaders/SeaRingWaves.hlsl`, at most 4 at once, no cost with
  none). Anything else that adds water for a while (a wake that moves boats, a landslide's wave) can use it.

## Casting: the meteor charm

A meteor is cast from the **meteor charm** (`MeteorCharm`, the user, 2026-11-29: "A held meteor charm"), a small
glowing orange stone, the one new thing a hand holds for it (D7: what a hand holds decides what it does, no new
button). The boat's loose things have no use beyond carrying and letting go, so the charm keeps its own hold, in
this folder, the way the dock's bell is struck: look and close a hand.

- **Getting one:** off a **charm shelf** (below): look at its charm within arm's reach and close a free hand. The hand
  gets its own copy (`MeteorCharm.InHand`); the shelf keeps its own. Each player takes hers on her own copy of the
  game, so two players can each hold a meteor charm. A charm has no collider and no body, so it moves nothing in the
  world's physics, and it is never saved.
- **Holding it:** it stays in that hand while the hand is held. Opening the hand lays it under the hand on a deck
  or the ground, where looking at it and closing a free hand takes it again (no copy made); left there it fades after
  `CharmShelfPlan.LaidLasts` (2 minutes). Let go over the water it sinks and is gone. Either way the shelf has
  another. A handle or loose thing looked at wins the hand, as a handle wins over a bundle.
- **Using it:** holding it, the place where the look meets the sea or the ground (boats and sails looked through)
  shows as an orange ring the burst's size, where it will land (past 120 m, where it falls short). **Close the
  other, empty hand** to cast it there; one at a time, the next once the last has landed and half a second more.
- **Its look:** the village's flame shader tinted orange (`MeteorLooks.CharmMaterial`), the rock's too.
- For development, **Boat > Dev > Cast a Meteor Where the Eyes Look** in Play mode, or `Meteors.Here.Cast(from,
  aim)` / `CastAtLook(Camera.main)` from a tool, still cast without the charm; neither is in a build.

## The charm shelf (X22)

The user, 2026-11-30: "Let's just create a charm shelf. You pull something off it and you get a copy of the charm.
That way two people could meteor. Or drop it and it doesn't matter if it gets lost. Just go get another one. Or if we
add more spells via charms." Where: "Home. Then boat. Raft doesn't get one. It goes in the cabin in the boat."

- **Two shelves, laid at runtime** by `CharmHands` (`RuntimeInitializeOnLoadMethod`, no scene or builder change): one
  at home, a step landward of the village's dock's foot on the side away from the new mast (`CharmShelfPlan.Home`,
  its front to the dock's path, its feet on the ground), once the village is built; and one in the ship's cabin
  (`OwnRafts.ship`), against the cabin's fore wall past the beds, its front aft (`CharmShelfPlan.Cabin`), a child of
  the ship so it rides her and is not drawn while she is stowed. None on the raft or the canoe. The home one has a
  box collider; the cabin's has none (nothing new for her body's physics).
- **A board with pegs** (the user, 2026-11-30: "a board with pegs ... a symbol above it showing the spell"): three
  planks on two legs, a peg for each charm kind (`CharmShelfPlan.Kinds`: the meteor, the big wave, the lightning strike,
  the iceberg), and above each peg its **symbol** in plain painted shapes that read from a few metres
  (`CharmShelfPlan.Symbol`: a fireball with its tail; a curling wave with foam; a zigzag bolt; a white peak over a
  sea line), no textures. Only the meteor's peg holds a charm now (`CharmHands.Gives`); the other three stand ready,
  empty, and a hand closed on one gets nothing (a `CHARM ... coming` log line), until their spells are tasks of
  their own.
- **Taking:** `CharmHands` (one a session, run before the charms each frame) finds the shelf slot or lying charm
  nearest the look within arm's reach plus 0.6 m and 12 degrees, and gives a free hand that closes a copy, or the
  lying charm. A hand takes one thing a close: while a shelf or a lying charm is looked at, the other hand's close
  takes, it does not cast. `CHARM` log lines.
- **Adding a charm:** the wave, lightning and iceberg already have their pegs and symbols; making one give a charm is
  its look in `CharmHands.Stone`, its copy in `CharmHands.Copy` (a MonoBehaviour that is an `ICharm`, made in a hand,
  as `MeteorCharm.InHand`) and its name in `CharmHands.Gives`. A fifth kind is a name in `CharmShelfPlan.Kinds` and
  its marks in `CharmShelfPlan.Symbol` too (the board's pegs are spaced by the count; `CharmShelfTests` hold that they
  fit, and `CharmShelfPlaceTests` that the board still fits the cabin).
- **What waits:** the other players' held charms are not drawn on your copy (a charm is each copy's own; only its
  cast is shared).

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

- `node tools/make/net.mjs <folder> 80 local meteor` (`Net/NetMeteorTest`, after `node tools/make/build.mjs`): the
  joiner casts into the sea, the host onto the raft; then both stand at the home shelf, each takes a meteor charm
  and casts it into the sea; both copies must log the same four strikes and ring heights, and each a charm taken
  and cast (each copy's pictures in its `-net-film` folder: the other player seen while holding a charm, the cast).
- `dotnet test core/Tests.Chemistry --filter MeteorPlayTests` (with the strike's own `MeteorStrikeTests`).
- `node tools/measure/meteor/meteor.mjs [--pictures <folder>]`: in Play mode on a flat sea, a cast onto the raft (the
  blow drives her down, a smaller ring, her heat kept), one into the sea ahead of her (the rock in the sky, a splash,
  the ring reaching her when `RingWave.ArrivesAt` says and her rise matching its height, about 2 cm apart), one from
  the eyes (the dev cast) and one onto the home island (the burst, no ring); then the shelves: both laid, a charm
  taken off the home shelf, aimed and cast by the other hand (once while one falls), a second copy into the other
  hand without a cast, both laid on the ground, one picked up again, one let go over the sea (sinks, gone), the
  shelf handing out another, and the wave's peg giving nothing; pictures of each.
