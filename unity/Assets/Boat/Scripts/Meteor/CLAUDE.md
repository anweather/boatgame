# Meteor: a meteor, a rogue wave, a lightning bolt and an iceberg cast in play (D41, X23, X24, X25)

The module `meteor` (`tools/work/modules.txt`): the Unity side of the strike (`../Strike/`, plain sums, D41). It
uses the strike, the sea, the land and the boats, and nothing uses it: nothing of it runs until the first cast
(`Meteors.Here` makes it then) but the charm shelves (`CharmHands`), the storm's lightning on the mast (`MastLightningInPlay`, B511) and what its parts lay on the sea (`IceCalvings`,
`StormRoguesComing`), and taking the folder out leaves the game as it was but for the sea's extension
point below.

## As a module (R25)

- **Is:** `Boat.Meteor` (R23): the charms cast in play over the strike's sums (`../Strike/`, `Boat.Strike`, a leaf of
  its own so another game can take the sums with the chemistry's piece without the casting). Above the boats (a cast
  holes them), below the network (`NetWorld` sends a cast): nothing in the game names it.
- **Faces:** the sea's added heights (`RingRise` through the sea's extension point) and the shared world's sends.
  **May reference:** `Boat.Materials`, `World`, `Faces`, `Chances`, `Climate`, `LandPlan`, `Save`, `Sky`, `Air`, `Far`, `Sea`, `Ice`, `Look`, `Land`, `Boats`,
  `Patches`, `BoatPlan`, `Strike`; URP's core and the Input System.
- **The ice wall's calving (W05):** `IceCalvings` plays the far view's `IceCalving` plan near the eye: its cracks, trickles, the slab's fall, splash, cloud and ring wave (`../../../../docs/sky-and-light.md`, "Drifting ice and the wall calving"); laid on the sea by `Editor/IceCalvingsPart`; its looks `MeteorLooks.Chips`, `IceBurst`, `Dome` and `IceCloud` (W06: the slab leaning out and breaking into blocks, `IceCalving.PoseOf`; each block's white burst, the dome of churned water, the brash spreading, `IceBrashDrawn.Calved`).
- **A meteor on the ice (W07):** `IceStrikes.Landed` (from `Meteors.Show`, a strike on the sea, on every peer) bites the
  ice wall (`IceBreaks.BitesWall`) or shatters the drifting piece it lands on (`ShattersPiece`), `ICE` log lines; a bite
  plays as a calving in `IceCalvings` (its slab the bite), and fills back in at 40 m a game day
  (`../../../../docs/sky-and-light.md`, "Bites in the wall and the broken ice"). Checks: `node tools/measure/meteor/ice-bite.mjs
  [--film <folder>]`, `node tools/make/net.mjs <folder> 120 local ice`.
- **A great storm's rogue waves (B163, B292):** `StormRoguesComing`, laid on the sea by `Editor/StormRoguesPart`, raises
  the seed's rogues and a freak wave at a crewed boat through `Meteors.StormRogue`, on the keeper or alone
  (`../../../../docs/sea-and-waves.md`, "A great storm's rogue waves").
- **What comes down from a fresh scar (#1661):** `ScarWatch` (plain: what is heard, where each stone is, which block lands; `core/Tests/ScarWatchTests.cs`)
  played by `ScarsInPlay`, made as the game starts only with `-broken-cliffs` or `-evening-door-rock`: `Cliff: crack` 6 s and 1.4 s before a block, pebbles rattling between,
  `Shocked.DownFor` for a player it meets, up to 14 patches or 1.2 L/s for a boat (the host's to say). Drawn by `../Land/Raising/ScarStones`. A gong or
  a bell tells `Faces/ScarHeard.Struck`. `SCAR` lines in the log.
- **On the sea's list of dangers (R46):** a cast iceberg while afloat (`Icebergs`, put again each frame where it drifts,
  `Iceberg.DangerReach` half its length, until `GoneSeconds`) and a charm's rogue wave while it runs (`Meteors`, at its
  focus, `WaveGroup.DangerReach`, until `EndSeconds`) are put on `SeaDangers`, so a hurried passage eases off before
  them (`core/Tests.Player/HurryCastDangersTests`). A storm's rogues are not put: the storm itself stops the hurry.
- **Shaders:** `Shaders/IceSpray.shader` (W06: the calving's spray and powder, dense lit puffs; `IceCalvings.spray`, set by its part, so a build keeps it). **Tests:** none in Unity (#1548: `CharmShelfPlaceTests` moved to the core); its core
  tests in `core/Tests/`, run by the chemistry project (below, "Checks"). **Scene parts:** `Editor/IceCalvingsPart` (W05), `Editor/StormRoguesPart` (B163); `Editor/MeteorDev.cs`
  (a development menu item) compiles into `Boat.Parts` by its `.asmref`.
- **Prove a change:** `node tools/work/lint.mjs`, `node tools/make/compile.mjs`, `node tools/check/picked.mjs --run`,
  `node tools/measure/meteor/meteor.mjs`, `node tools/measure/meteor/charm.mjs` for the hands, and two players (`make/net.mjs <folder> 150 local meteor`) for a send.

## What is where

- **Plain C#, built and tested in the core** (`core/World/World.csproj`, `core/Tests/MeteorPlayTests.cs` in
  `core/Tests.Chemistry`):
  - `MeteorSpell`: the meteor's own numbers (`StrikeSpell`) read from `spells.json` and `sim.json` without the
    piece, whose assemblies this module does not name (the project has them since I25); a test holds them to
    the piece's reading.
  - `MeteorFall`: the rock seen falling (D24), 260 m up and 70 m beyond the point, away from the caster, straight
    onto it in the spell's fall (11 ticks, 1.83 s).
  - `MeteorAim`: where the look meets the sea's surface or nearer ground (D7: what a hand holds and the look decide,
    no new button).
  - `RingRise`: a `WaveGroup` (a strike's ring, or a rogue wave's) as water added to the sea on the world's clock
    (tick = world seconds x 6): its height, its water's motion (up as it rises, along the crests' way with a crest),
    its steepness, and the numbers the sea's shader draws it by (a rogue's sector too).
  - `MeteorPlay`: casts held until their landing tick, then resolved (`MeteorStrike.Resolve`) against what lies
    there then; a boat's harm goes to an `IStrikePatches`: first the patches it tore, then the heat (below).
  - `StrikePatches` (`core/Tests.Boats/MeteorHolesTests.cs` in `core/Tests.Boats`, on the ship's real patches): the keeper's
    sink, `Patches.Break` for each torn patch and `Patches.Heat` for each heated one on the boat's own set
    (`MeteorTargets.PatchesOf`); a boat with none only counts it (`StrikeTally`). `PatchedBoat`: a boat with patches
    as the strike sees her (`IStruckBoat`).
- **Unity, thin:** `Meteors` (the one MonoBehaviour: casts, the rocks, the landings, the blow on a hull's
  rigidbody, `METEOR` log lines), `RoguesInPlay` (the rogue waves and their crests aboard, `ROGUE` log lines), `MeteorGround` (the sea and the ground under a look or a ring), `MeteorTargets` (`IStrikeTargets` over `Every<Boat>` and `Islands`: the ship as her `PatchesShown` patches, any other boat as a 0.5 m grid of points), `RingInSea`
  (a wave group as an `ISeaHeightSource`, taken down in the shallows: under `shallowShare` of its length, to nothing at
  the shore, so it never stands on land), `MeteorLooks` (the rock, the splash column, the steam, the burst, with the
  village's flame and smoke shaders), `SpellCharm` (every charm in a hand, X28: held, gathered, cast, dropped, thrown), `CharmAim` (where it would strike and its ring), `CharmIcon`, `CharmGlow` (a gather seen),
  `CharmShelf` and `CharmHands` (below), `Editor/MeteorDev` (the
  dev cast below).
- **Plain C# too:** `CharmCasting` (X28), the gather's stages, the tap and the throw, the hand's icon
  (`core/Tests/CharmCastingTests.cs`); `CharmShelfPlan`, the charm shelf's kinds, size, slots, places and how long a charm let go lasts
  (`core/Tests/CharmShelfTests.cs`, in `core/Tests.Chemistry` with the module's other plain code); where the shelves
  stand against the real ship and home island: `core/Tests/CharmShelfPlaceTests.cs` (in the Editor until #1548).
- **Plain C# out of the MonoBehaviours (R47; `core/Tests/MeteorInPlayTests.cs`, in `core/Tests.Chemistry`):** the
  MonoBehaviour keeps only its Unity work and calls these. `IcebergFacets` (an iceberg's facets and hulls as points, its
  levels by distance; from `IcebergShape`, which makes the meshes and paints), `IcebergFloat` (where a berg rides and tilts,
  its spur piece, piece middles, growlers and its pieces parting as it sinks; from `IcebergBody`), `IcebergsPlan` (the berg's
  codes and times, the wind rounded for its legs, a boat's ends, a strike's closing speed and bounce, the strike's line and
  the deck watched for a sudden stop; from `Icebergs`), `CalvingSlab` and `CalvingShown` (a calving's near list with the
  bites, its slab's span, drop and front; `CalvingBlockFaces`, each block's facets; from `IceCalvings`, which keeps the pieces, sounds and looks),
  `MeteorRules` (the rules read and warmed, one cast of each kind played through out of sight so that the first in play compiles nothing, `PlayedOnce`, #1796, a running rogue's line, the landings due;
  from `Meteors`), `CharmHeld` (a charm's name, colour, aim ring, rest, the charm looked at, the rumble, the icon's disc and
  the glow's sizes; from `SpellCharm`, `CharmHands`, `CharmGlow` and `MeteorLooks`), `StormsInPlay` (the rogues' watch,
  reach and way, the boats' drift, the bolt's knock at the mast, the flash, the mast's glow and the gunwale's points; from
  `StormRoguesComing`, `Lightnings`, `MastLightningInPlay` and `Meteors`), `IceStruck` (a meteor on the ice, bitten or
  shattered, counted; from `IceStrikes`, which logs and shows it). Their tests make `core/Tests.Chemistry` compile the ice
  and what it stands on.
- **The sea's extension point** (in `../Sea/`, the sea's own): `SeaHeightSources`, a list of `ISeaHeightSource`
  whose height and flow `SeaSampler` adds to every sample (so every hull floats on a ring), and whose rings
  `SeaHeightSources.Draw` hands the sea's shader (`Scripts/Sea/Shaders/SeaRingWaves.hlsl`, at most 4 at once, no cost with
  none). Anything else that adds water for a while (a wake that moves boats, a landslide's wave) can use it.

## Casting: the meteor charm

A meteor is cast from the **meteor charm** (`SpellCharm` with the kind "meteor", the user, 2026-11-29: "A held meteor charm"), a small
glowing orange stone, the one new thing a hand holds for it (D7: what a hand holds decides what it does, no new
button). The boat's loose things have no use beyond carrying and letting go, so the charm keeps its own hold, in
this folder, the way the dock's bell is struck: look and close a hand.

- **Getting one:** off a **charm shelf** (below): look at its charm within arm's reach and close a free hand. The hand
  gets its own copy (`SpellCharm.InHand`); the shelf keeps its own. Each player takes hers on her own copy of the
  game, so two players can each hold a meteor charm. A charm has no collider and no body, so it moves nothing in the
  world's physics, and it is never saved.
- **Holding it (X28, `../../../../docs/charms.md`):** it stays in that hand's palm with the button let go (`ILandCrew.Palm`,
  from the body's own hand bones, `RobotBody.PalmAt`), so it moves with the hand, until it is dropped or thrown; the
  hand's icon (`CharmIcon`, `CharmCasting.Icon`: the charm's symbol) shows low on that hand's side. Its own
  hand's button, once let up after the take: a tap (`CharmCasting.TapSeconds`, 0.25 s) drops it under the hand on a
  deck or the ground, where looking at it and closing a free hand takes it again (no copy made); left there it fades
  after `CharmShelfPlan.LaidLasts` (2 minutes); over the water it sinks and is gone. Held longer and let go it is
  thrown along the look (`CharmCasting.ThrowVelocity`, 4 to 14 m/s over a second's more hold), stepped under gravity
  each frame and lying or sinking where it comes down. Either way the shelf has another. A handle or loose thing that
  hand takes, a jolt or a knock-down (`Shocked.HandsOpen`) drops it too.
- **Using it:** holding it, the place where the look meets the sea or the ground (boats and sails looked through)
  shows as an orange ring the burst's size, where it will land (past 120 m, where it falls short). **Close the
  other, empty hand** to start the **gather** (X28, `CharmGlow`: over `CharmCasting.GatherSeconds`, 1.2 s, in that casting hand a halo
  and a light of the charm's colour grow, a swell at the start and a chime at half and at full, the pad rumbling at
  each stage (`CharmHands.Rumble`), the ring widening, beating once full); **let it go once full** to cast it there,
  before that to cancel it; one at a time, the next once the last has landed and half a second more.
- **Its look:** the village's flame shader tinted orange (`MeteorLooks.CharmMaterial`), the rock's too.
- For development, **Boat > Dev > Cast a Meteor Where the Eyes Look** in Play mode, or `Meteors.Here.Cast(from,
  aim)` / `CastAtLook(Camera.main)` from a tool, still cast without the charm; neither is in a build.

## The rogue wave (X23, `docs/design/spells/rogue-wave.md`)

- **The sums** (`../Strike/`, plain, tested in `core/Tests/RogueWaveTests.cs`): `RogueWave.Of(cast, rules)` is a
  `WaveGroup.Rogue`: the meteor's ring made general, a sector 20 degrees either side of the line from the caster
  through the focus (tapered over its last 5), narrowing to a waist `waistWidth` (163 m) across at the focus, its
  crests straight across the waist and bent round its ends beyond it (X23's wide wall: 9 m high over about 120 m;
  `focusRadius` is only how near the focus its height stops growing), rising over
  `riseSeconds` `startRadius` (174 m) beyond the focus, running in at the group speed (4.4 m/s for its 50 m length), its crests in
  step at the focus 39.4 s after the cast (9.0 m from trough to crest), each a wall (X23's steeper wall: it falls to the
  trough ahead over `frontShare` of its length, 5 m, and rises over the rest; its crests bend round the focus within
  `bendRadius`, so the face stays a wall there; the shader draws the same profile from `_SeaRingMore.w` and the bend
  from `_SeaRingCrests.w`), out past it toward the caster, fading from the
  focus on. The numbers are `strikes.json`'s `rogue` block. Its golden is `RogueWaveTests.RogueGolden`; the meteor's
  ring golden is unchanged.
- **In the sea:** a `RingInSea` like the meteor's ring; heights add where they meet. A source says how steep it stands
  (`SteepnessAt`) and what it breaks over (`BreaksOver`, the rogue's 0.4; a meteor's ring none alone):
  `SeaHeightSources.BreakingAt` sums the steepness and breaks past it, and `Sea.BreakingAt`/`BreakingMany` (and
  `SeaAhead`) add it to the sea's own breaking crests, with a gale's inflow, reach and surge or the rogue's own break on a deck (`DeckBreak`, the rules' `deckInflow`,
  `deckReach`, `deckSurge`), the heavier, while a rogue is about, and its crests' way and speed (`Breakers`, B286, `Bilge.Broke`). The shader (`SeaRingWaves.hlsl`) draws its sector and a
  line of white along its crests, white water where it breaks, and the shallows' cut by the depth it draws over.
- **The patches (D38):** on the keeper, every half second, where the breaking crest stands at the ship's gunwale
  (seven stations a side at her deck) it comes aboard: `PatchWeather.Crest` soaks her patches round it, which puts
  out what burns there (`RoguesInPlay.CrestAboard`, `ROGUE crest aboard` lines). On every peer the break there throws
  spray up at the gunwale where it breaks hardest (`MeteorLooks.Splash`, the rules' `deckSpray` by how hard; `Sprays`). Green water on her deck soaks it as the sea
  does (`PatchesShown`'s `SoakUnder`). Only the ship has patches.
- **A resting boat's guard** (`BoatAfloat.SeaRisesAtMost`) leaves the sources' rise out of the jump it judges.
- **Casting:** the wave charm (below), or `Meteors.Here.CastWave(from, aim)`. A focus on land raises nothing
  (`RoguesInPlay.AllowedAt`, each peer alike).
- **Checks:** `dotnet test core/Tests.Chemistry --filter RogueWaveTests`; `node tools/measure/meteor/rogue.mjs [--film
  <folder>]` (the ship beam-on and the raft riding it against its height, her heel and the water in her, the crest
  aboard putting out a fire, a meteor dropped into a rogue's path, the wave charm cast; films from the ship's deck,
  the raft's and above); `node tools/make/net.mjs <folder> 90 local rogue` (`Net/Runs/NetRogueTest`: the joiner casts a
  rogue, the host drops a meteor into it, both copies log the same heights).

## The lightning (X24, `docs/design/spells/lightning.md`)

- **The sums** (`../Strike/LightningStrike.cs`, plain, `core/Tests/LightningStrikeTests.cs` in `core/Tests.Chemistry`):
  `Aim` (reach 200 m), `StrikeTick` (the cast's tick plus `gatherTicks`, 18: 3 s), `Resolve` against `TallThing`s (the
  tallest 2 m or more over the sea within 30 m of the aim, ties to the centimetre to the nearer, then the lower kind,
  id and part; else the ground over land, else the water), `InWater` (knocked down within 7.5 m, jolted to 25 m),
  `ThrowsDown`, `SideFlash`, `ThunderSeconds`. `LightningBolt.Code` is what it struck as one number (the kind and the
  mast). Numbers: `strikes.json`'s `lightning` block.
- **Unity:** `Lightnings` (the one MonoBehaviour, made at the first cast: the gathering, the strike, the harm, the white
  flash; `LIGHTNING` log lines) and `LightningTargets` (every boat's whole masts at their heads, every sailor standing
  out of the water at the top of the head, each with its height over the sea there now). The bolt itself is the sky's
  (`../Sky/`'s `Lightning.Call`: its path from the cloud, three strokes, the flash, thunder at 343 m/s). The cloud, the glow
  (St Elmo's fire, or a blue shimmer on the water) and the splinters are `MeteorLooks`'.
- **What it does:** on the water, each peer's own player in it (swimming or hanging on) is knocked down within 7.5 m
  (limp 30 s, `Land/Shocked`; no boat within 60 m: washes up at once, `WashUp.Lose`) or jolted to 25 m (both hands open
  for `joltSeconds`, what they held let go); on a mast its sail splits (`Sail.SplitMast`), on the keeper the bolt runs
  down the ship's patches (`MastLightning.Hit`, `PatchFire.Bolt`: dry burns at the head, wet bursts, a soaked head blown
  off), and a sailor aloft over 2 m or within 1 m of its foot is knocked down; a player struck standing is knocked
  down. On land the cells wait, as the meteor's do. A bolt another player cast knocks, jolts or washes up no player while
  the host keeps players from hurting players (B492, the user, 2026-12-16: `PlayerHarm.Hurts`, the cast sending its
  caster's id in the `Charm` message's boat field); a player's own bolt still reaches them, and the masts, the patches
  and the sea are struck whatever the setting. The meteor harms boats only, never a body, so it has nothing to ask.
- **Casting:** the lightning charm (below), or `Lightnings.Here.Cast(from, aim)`.
- **The storm's lightning on the mast (B511, D23):** `MastLightningInPlay` (laid after the scene loads, as `CharmHands`):
  once a second each boat afloat's flash near her (`WeatherCells.Now` within `GatherWithin`, `MastLightning.FlashNear`);
  on the keeper the crewed boats' masts stepped on `ChancesInPlay`'s book (`MastLightnings.Step`, the core's), a strike
  sent to `Lightnings.StormStrike`, shown and sent as a cast bolt's mast strike with the tick `FromTheStorm` (nobody's
  bolt: it spares no player); on every peer, while a lightning moment waits, St Elmo's fire (`MeteorLooks.Glow`) and the
  hum (`MeteorLooks.HumOn`) on the glowing boat's tallest whole masthead, brighter with the sign. `LIGHTNING glow on`,
  `glow gone`, `from the storm down` lines. Core: `MastLightningsTests`, `ChanceMomentsInPlayTests`. The glow is found by
  the boat's name on each peer: two machines must name a boat alike.
- **Checks:** `dotnet test core/Tests.Chemistry --filter LightningStrikeTests`; `dotnet test core/Tests.Boats --filter
  Struck` (the masts); `node tools/measure/meteor/lightning.mjs [--film <folder>]` (the ship's main mast struck dry and
  soaked, a swimmer 5, 15 and 30 m from a bolt on the water, a bolt aimed 20 m off the raft finding her mast, the charm
  off the home shelf); `node tools/make/net.mjs <folder> 120 local lightning` (`Net/Runs/NetLightningTest`: on the ship the
  joiner's bolt takes her main mast, the host's her soaked fore mast, the joiner's the water; both copies log the same
  bolts and patches).

## The iceberg (X25, `docs/design/spells/iceberg.md`)

- **The sums** (`Iceberg.cs`, plain, in this module since it takes its shape from `Seeded`, which the strike module may
  not use; `core/Tests/IcebergTests.cs` in `core/Tests.Chemistry`): `Iceberg.Of(cast, rules, tps)`: where it rises (the
  aim, up to `reach` 150 m), its long way, its 5 to 7 lumps (`BergLump`: place, half length and width, top, keel,
  which of the 3 pieces) and its spur's side, all from `Seeded.Berg` on the aim to the metre (so the outline a caster
  sees is the berg that rises); `Outline`, `Covers`, `ClearOfAll`, `OnLand` (refused within `clearOf` 15 m of a boat or
  swimmer, or on land); its drift (`Blow` a leg of wind from a tick, to the millimetre a second; `At(tick, depth)`:
  steps of `DriftStepTicks` (10 s), each at `driftShare` of the last leg's wind, to the millimetre; aground for good where
  its middle or waterline has less water than its keel; a leg heard late redoes the steps after it); its life
  (`RiseShare`, `Cracking`, `Calved`, `SinkShare`, `Gone`, `CalveAt` for the fourth at once); `BrokenPatches` (a strike's
  leak over one broken patch's, rounded, none under half); `ThrowsDown`. Numbers: `strikes.json`'s `iceberg` block.
- **Unity:** `IcebergStrikes` (a boat striking a berg), `IcebergDeck` (the player thrown down by it) and `Icebergs` (the one MonoBehaviour: casts, the refusal, the keeper's check and wind legs, the rise's glow,
  groan, splashes and ring, the cracking and calving rings, the strike's harm and the thrown check; `ICEBERG` log
  lines), `IcebergBody` (one berg: its pieces, levels, colliders on a kinematic body moved each physics step, heave
  and tilt from nine sea heights, the calving's parting and sinking, the growlers), `IcebergShape` (the meshes: whole
  within 300 m, plain to 600 m, a box a lump past that; the convex hulls; the ice's three paints, the cracks darkening
  from `cracksFrom`).
- **Striking it** (on the keeper, `Icebergs.Struck` from the body's collision): the closing speed along the contact's
  normal, `Bilge.HoledBy` of it, laid on the ship's hull patches nearest the contact as broken ones (X24's state, which
  `BoatFire` turns into the leak); a boat with no patches counts it with a fight's holes (`Bilge.Fought`, capped). The
  ice's physics material bounces at `bounce` 0.3. Each peer's own player standing on a deck that loses `throwsDownOver`
  (2 m/s) of its speed within half a second near a berg is thrown down for 4 s (`Shocked.Knock`).
- **Casting:** the iceberg charm (a white stone; its outline the berg's waterline, grey and refused near a boat, a
  swimmer or land), or `Icebergs.Here.Cast(from, aim)`. Playing together: the caster sends `Charm(Iceberg, ...,
  CastSent)`, the keeper checks and sends it `Risen` or `Refused`, then a `Leg` a minute (the wind in `from`, the berg's
  cast tick in the boat id). Not saved. One who joins later is sent every berg afloat with the ice wall's breaks
  (`NetWorld.IceAskRpc`; `Icebergs.Afloat` / `TakeAfloat`, each berg's `Iceberg.Afloat` text: its cast, its calving tick
  and every leg blown so far), and raises those it lacks where the host has them (B451).
- **Checks:** `dotnet test core/Tests.Chemistry --filter IcebergTests`; `node tools/measure/meteor/iceberg.mjs [--film
  <folder>]` (the rise, its size against the ship's, its levels and drift, the ship onto its spur at 3 and 8 knots, the
  charm, the calving); `node tools/make/net.mjs <folder> 150 local iceberg` (`Net/Runs/NetIcebergTest`); `... 150 local iceberglate` (the host
  casts alone, the joiner comes 40 s later and must hold the same berg in the same place).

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
  sea line), no textures. All four pegs hold a charm now (`CharmHands.Gives`; X23 the wave's:
  `SpellCharm` with the kind "wave", a blue stone, its ring the rogue's focus; X24 the lightning's, "lightning", a pale
  yellow stone, its ring the striking distance; X25 the iceberg's, "iceberg", a white stone, its ring the berg's waterline). A kind
  with no copy would get nothing (a `CHARM ... coming` log line).
- **Taking:** `CharmHands` (one a session, run before the charms each frame) finds the shelf slot or lying charm
  nearest the look within arm's reach plus 0.6 m and 12 degrees, and gives a free hand that closes a copy, or the
  lying charm. A hand takes one thing a close: while a shelf or a lying charm is looked at, the other hand's close
  takes, it does not cast. `CHARM` log lines.
- **Adding a charm:** making a peg give a charm is
  its look in `CharmHands.Stone`, its copy in `CharmHands.Copy` (a MonoBehaviour that is an `ICharm`, made in a hand,
  as `SpellCharm.InHand(hand, kind)`) and its name in `CharmHands.Gives`. A fifth kind is a name in `CharmShelfPlan.Kinds` and
  its marks in `CharmShelfPlan.Symbol` too (the board's pegs are spaced by the count; `CharmShelfTests` hold that they
  fit, and `CharmShelfPlaceTests` that the board still fits the cabin).
- **Playing together (X28):** the other players' held charms are not drawn on your copy (a charm is each copy's own),
  but a gather is: its start, its cast or its cancel go to every peer as `Shared.Send.Charm(kind, hand, aim, 0,
  Meteors.GatherBegun / GatherCast / GatherCancelled, who)`, and each other peer shows the glow at that player's hand
  (`CharmHands.HeardGather`, `CharmGlow.Seen`, kept beside her eyes as she turns; `CHARM ... gather ... seen here`
  lines).

## Holes where it lands (X26; the user, 2026-12-01: "Yes, holes where it lands")

- **Where the burst stands:** on the deck where it lands (`IStruckBoat.DeckAt`: the highest floor patch open to the
  sky within 0.35 m, her main deck amidships), else on the sea or the ground (`IStrikeTargets.SurfaceAt`). It is a
  sphere round that middle, `BurstRadius` (6.75 m) wide: distances are in three dimensions, so her sails and tops
  overhead and her hold below are as far as they are.
- **The heat:** each patch in the burst open to the sky (`Sheltered`: under another skin, `PatchWeather.OpenToRain`)
  takes `MiddleHeat` (600) down to `edgeShare` (0.15) of it at the edge, given at once in the patches' units; the
  patch rules decide the rest (a dry plank catches over 100, so nearly the whole burst's dry deck catches; a soaked
  one never does).
- **The tearing** (`strikes.json` `tear`): on the boat it lands on, each patch within `tear.radius` (1.5 m) times its
  material's share (`tear.materials`: plank 1, tarred plank 0.8; a material not named, a mast's timber or a sail,
  never) of the burst's middle breaks (X24's broken state). Mid-deck that is about 114 planks of her deck and none of
  her hull; 0.4 m inside her rail her side too (about 52 hull patches, the lowest 1.2 m over her waterline), which
  leak (B373) only while a crest or her heel puts them under. B375's look draws them torn.
- **Playing together:** the keeper alone tears and heats; the patches' changes go to every peer as theirs do (X17).

## What waits

- **The cells:** a strike on land shows its burst and logs its `CellsCast`; the piece is in the project and the
  valley isle's cells in play (I25, I26), so what is left is that the host hands it to the core's `Cast(new CastCommand(...))` at its tick, and
  `MeteorTargets.GroundAt` answers with the isle's own cell.
- **Other boats' patches:** only the ship has them (`PatchesShown`); the raft and the canoes take the blow, and their
  heat and tearing are counted (`StrikeTally`).

## Playing together (D19)

A cast of any charm goes to every peer through one message, `Shared.Send.Charm(kind, from, aim, tick, landedOn,
boat)` (`CharmKind`, X23; it replaced `Meteor(...)`). A lightning bolt's (X24) is sent as the meteor's: every peer gathers
from the cast, the keeper resolves it at its strike tick and sends what it struck (`LightningBolt.Code`, the struck
boat's or player's id, the struck point as its `from`). A rogue wave's is sent once and resolved by nobody: every peer
raises the same wave from it. A meteor's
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

- `node tools/make/net.mjs <folder> 150 local meteor` (`Net/Runs/NetMeteorTest`, after `node tools/make/build.mjs`): the
  joiner casts into the sea, the host onto the raft; then both stand at the home shelf, each takes a meteor charm
  and casts it into the sea; then both board the ship, the joiner casts onto her deck amidships and the host near her
  port rail; both copies must log the same six strikes and ring heights, each a charm taken and cast, and the same
  patches (hash, burning, broken every 40th patch step) with some broken (each copy's pictures in its `-net-film`
  folder: the other player seen while holding a charm, the cast).
- `dotnet test core/Tests.Chemistry --filter MeteorPlayTests` (with the strike's own `MeteorStrikeTests`);
  `dotnet test core/Tests.Boats --filter MeteorHolesTests` (the ship torn mid-deck and near the rail, the goldens
  of the torn set and the patches' hash).
- The frame rate of each cast (B378): `node tools/measure/bench.mjs 1920 1080 <out.csv> -bench-views
  fair-sea,cast-meteor` (`cast-wave`, `cast-bolt`, `cast-berg`) on a build with no Editor open (the PC's, T151: every cast's whole frame 3.6 to 4.6 ms at p95, docs/design/reports/charm-casts-pc-2026-12-07.md) (`../../../../../tools/CLAUDE.md`
  "Frame rate"). Since B385 its `.casts.txt` also says the cast's own main-thread time on its worst frame (the cast's
  call and its frame's rest, or the most the cast's own parts, `BenchCast.Own`, took in one frame after it) and the
  first aim's frame; the bar is 4 ms (the user, 2026-12-06). What keeps a cast under it (B385): the meteors' rules are
  read and parsed on a worker when the game starts, the plain sums run once there too (`Meteors.ReadAhead`); the
  lightning's hum is made on a worker when its charm comes into a hand (`Lightnings.Ready`, as the iceberg's groan);
  an iceberg is made a piece a frame after its cast (`IcebergBody.MakeNext`: the cast's frame makes only its body,
  its pieces' meshes and hulls and its growlers follow, while it is still under the sea; `MakeAll` for a measure that
  reads it at once), its glow and groan come with its first piece and its rising splashes the frame after the rise;
  a meteor's splashes and steam are drawn the frame after it lands (`Meteors.Looks`; its blows and ring that tick),
  and its targets gathered only when a flight lands, the boats near it (`MeteorTargets.Near`); a ring skips a hull's samples its crests cannot reach this moment (`WaveGroup.Misses`, the hull's
  box against the ring's band, `SeaHeightSources.AddTo`; `RogueWaveTests.AGroupMissesAHullOnlyWhereItAddsNothingThere`).
- **Cast by the hands aboard (T153):** `node tools/measure/meteor/cast-aboard.mjs <folder> [--boats raft,ship] [--kinds
  ...]` starts the build afresh for each boat and charm (`-aboard -cast-aboard <boat> <kind> <out.csv>`,
  `Measure/CastAboard`): the player on the raft or the ship laid at her pier, a charm put in the right hand, looked at
  the sea 60 m off, gathered by the left and let go once full, twice; every frame's time with the frame's phases, our
  dearest costs, the collections and the bytes made, from the take to 3 s after each cast. What it found
  (`docs/design/reports/charm-casts-aboard-2026-12-07.md`): a meteor landing within about 90 m of the ship took 85 ms
  in one frame making her patches' view for the strike (`MeteorTargets.Of`: `BoatPatches.RoleOf`'s culture-aware
  string tests over her 15,708 patches; ordinal since T153, 3 ms); and a held charm's aim (`CharmAim.Aim`,
  `MeteorAim.Point`'s 0.5 m steps of the sea's height) costs 3 to 7 ms a frame looking 60 m off and about 19 ms when
  the look meets no sea within 400 m (at or over the horizon, as a rocking deck lifts it). Since B387 the aim asks the
  sea's height a batch of steps at once on the worker threads (`MeteorAim.SeaAlong`, `MeteorGround.SeaAlong`: 64 steps, then
  128, 256, the rest, sampled 64 at a time by `Sea.SampleMany`), one at a time only for its last centimetres, and the
  ring's 48 heights in one batch (`MeteorGround.YsAt`). Since B388 the thunder's rumble and crack are made on a worker
  when the sky starts and when a lightning charm is taken (`Sounds.Ready`, `ThunderSound.RumbleSamples`), and the hand's
  icon is worked out on a worker at the start (`CharmIcon.Ahead`) and put in its texture at the take.
- `node tools/measure/boats/hull-holes.mjs <folder> --only meteor`: the ship struck mid-deck and near her rail in
  Play mode, what each broke, charred and lit, her leak and her bilge 25 s on, stills from her deck, alongside at 5 m
  and at 30 m, and a contact sheet.
- `node tools/measure/meteor/meteor.mjs [--pictures <folder>] [--pair <folder>] [--size WxH] [--hour <h>]`: in Play
  mode on a flat sea, a cast onto the raft (the blow drives her down, a smaller ring, her heat counted), one into the
  sea ahead of her (the rock in the sky, a splash, the ring reaching her when `WaveGroup.ArrivesAt` says and her rise
  matching its height, 3 to 8 cm apart (root mean square) as she rises and sinks a little past it, every frame
  recorded from before it lands), one from the eyes (the dev cast, where the eyes' line meets the sea) and one onto the
  home island (the burst, no ring); then the shelves: both laid, a charm taken off the home shelf, aimed and cast by the
  other hand, opened and closed again a few frames later while the rock falls (no second cast), landing on the aim
  ring's middle, a second copy into the other hand without a cast, both laid on the ground, one picked up again, one
  let go over the sea (sinks, gone), the shelf handing out another, and the iceberg's peg giving its charm; pictures of
  each, and `--pair` the aim ring and the landing from the player's eyes (X27). X27 found its three failures in the demo
  film (T145) were its own timing, not the game's: a slow picture between the cast and the second close let the rest
  pass (a second close then casts again, as it should), and its raft samples, one a round trip, missed the ring.
