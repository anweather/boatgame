# Patches: wet, heat and fire on a thing's surface (D38)

## As a module (R25)

- **Is:** `Boat.Patches` (R17), below.
- **Faces:** `PatchShare` (what the network sends of a thing's patches). **May reference:** `Boat.World` (its `.asmdef`, held to `tools/work/modules.txt` by the lint), `Boat.Climate`.
- **Shaders:** none (`PatchCells.compute`, which draws them on the kit, is the land's). **Tests:** `core/Tests.Patches/` (`PatchesTests`, `PatchDeedsTests`, `WaterFireAndFeetTests`, `PatchesSentTests` and `PatchCostTests`: the rules alone); the patches on the real boats, huts and weather in `core/Tests.Integration.Patches/` (T141: `PatchCutTests`, `PatchFireTests`, `PatchPackTests`, `PatchRulesTests`, `PatchWeatherTests`, `HutFireTests`, `VillageKeptTests`, and `PatchPackCostTests`); `PatchCostTests` and `PatchPackCostTests` were the Editor's too until #1548; none in Unity. **Scene part:** none.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs`. The rest of this file is its detail and its gotchas.

The patches' rules, plain C# built in the core (`core/World/World.csproj` takes every file here) and tested there
(`core/Tests.Patches/PatchesTests.cs`). The `patches` module uses only `world`; it knows nothing of boats or huts, and nothing
in the game used it before X15 (X13 to X18 wet, light, draw, harm and share them; X16's harm to a boat is `Boats/BoatFire`; X15's drawing is `Boats/PatchesShown`, below; X18's village is `Land/VillagePatches`: each hut and the dock stepped by its own weather, heated by any lit torch (`Torch.All`) within `TorchReach` of a patch, flames and smoke as the ship's, a hut's roof taken away (`BuildingKit.Unroof`) when half its thatch is burnt and a wall panel drawn charred (the tarred look, laid just outside it) when a third of its patches are; the village fire and the huts' hearths are kept fires outside the patches; X30 shares each building's patches by name as the ship's are shared (`Shared.Send.ThingPatches`, a `HostPatchShare` a building), keeps them in the save, draws the dock's scorch as dark marks of its own on its deck (`VillagePatches.Scorch`, not the kit's patch drawing, which holds the ship alone), puts a roof back that a load finds whole (`BuildingKit.Reroof`), and adds the smokehouse (`Land/SmokehousePlan`), a small hut with the huts' patches). Its tests:
`PatchesTests`, `PatchRulesTests`, `PatchCutTests`, `PatchWeatherTests`, `PatchFireTests`, `PatchPackTests` (and `PatchCostTests`,
`PatchPackCostTests` in `Tests/`, timed).
The study behind it: `docs/design/studies/5e-effects-engine.md`; the user's answers: issue #79 and D38.

## Its face

- **`PatchMaterial`**: a material's numbers in seconds and heat (catch heat, burn time, heat given a second, how long a
  damp patch holds off a flame, how long sun and a fresh wind take to dry it a step). `Plank`, `MastTimber`, `Canvas`,
  `Thatch`, `TarredPlank`, `Wattle`: the built-in rows, which are the file's first numbers.
- **`Patches`**: one thing's patches. Build it with `AddSkin` (a skin a part: columns and rows, a `Place` that says where
  each patch is in the thing's frame or that there is none, `wraps` for a ring) or `AddGrid`, link skins with
  `LinkSkins(a, b, reach)` (every pair of patches closer than `reach`), then `Finish`. Neighbours in a skin are its 8
  round it. A link's weight is set by its slope: heat goes up twice as much, down half (`WeightOf`).
- **`Rules`** and the **dials**: see "Every number is data" below.
- **`Step(drying)`**: one step of `StepSeconds` (0.25 s). `Drying(sun, wind)` is 1 in full sun and a fresh breeze, 0.15
  at night in a calm; 0 while it rains (the caller's).
  It walks only the patches awake (#1674): warm, wet, burning or touched since the last step, in their order, so the sums
  are the same (`core/Tests.Integration.Patches/PatchesAwakeTests.cs`). **Every new way to change a patch ends in `Touch(i)`**,
  or the step and the drawing never see it. `Follow()` gives a `PatchChanges`: `Take` lists the patches whose look changed since
  the last `Take` (the ship's drawing, `FireHarm.Watch`); a drying clock alone is not told. `Breaks` counts changes of broken.
- **What a caller does:** `Light(i)` (a dry patch only), `Heat(i, amount)` (a flame held: a damp patch dries off under
  it, a soaked one only steams), `Wet(i, to)` (raises a step; soaking a burning patch puts it out), `Douse(i)` (water on
  it: soaked and out).
- **What a caller asks:** `WetnessOf`, `HeatOf`, `Smokes` (warmed to half its catch, or burning), `Scorched` (warmed to
  three quarters once: stays), `Burning`, `BurntThrough`, `BurntShare`, `Steams` (soaked and hot), `CouldCatch`,
  `BurningCount`, `CountOf(which, skin)`, `Hash` (every patch's state). The step's cost is the caller's to time (the
  game's `Cost.Of`; `TheStepCostsLittleForTheShipsReckonedTwentyThousandPatches` times it in the core).

## Every number is data (X19)

- **The file:** `unity/Assets/StreamingAssets/patches.json` (`PatchRulesFile.Name`): `"rules"` (every `PatchRule`: the
  step's seconds, heat `up` and `down` against across, `coolShift`, the ragged front's `raggedFrom` and `raggedSteps`,
  `smokesAt`, `scorchedAt`, `steamsAt`, `soakedHolds`, the debug dials `firePace` and `dryPace`, how sun and wind dry, and
  `harmAfter`: the seconds after a patch first smokes before its burning through harms its thing, X16's `BoatFire`)
  and `"materials"` (each by its name, its six numbers). A number the file leaves out is the built-in one; a name it
  does not know is a fault. `PatchRulesTests.TheShippedFileIsTheBuiltInNumbers` holds that the file is
  `PatchRules.Default.ToJson()`: change the file and the built-in rows together, or the kept hash moves.
- **Read again when it changes:** `new PatchRulesFile(path)`, then `Poll()` (about once a second): true when the file's
  time or length moved and it reads to new rules; a file that will not read keeps the last good rules and says why
  (`Fault`). Give each thing's patches the new set: `set.Rules = file.Rules`. It acts from the next step; the past is
  as it was (`AChangedFileChangesTheNextStepAndNotThePast`).
- **`PatchRules`** is immutable: `With(rule, v)`, `With(material)`, `With(materialName, number, v)` give a new set, so
  the debug panel's pace dials are `rules.With(PatchRule.FirePace, v)` and `With(PatchRule.DryPace, v)`. `ToJson` and
  `FromJson` are the text the host sends (X17).
- **Dials** (`PatchDials`: `catches`, how readily it catches, the catch heat divided by it; `spreads`, the heat a
  burning patch gives, times it; `dries`, sun and wind's drying, times it): one on the thing (`set.Dials`) and one on
  each skin (`SetDials(skin, d)`), multiplied together over the file's numbers. `PatchDials.Flammable(2)` is twice as
  ready to catch and to spread. Anything may set them in play (a curse, a tarred hull, a blessing). `DialsRecord()`
  gives them as named numbers (`PaceRecord.Named`: `catches`, `<skin name>/spreads`, a skin's only when not 1) for a
  save and for the host to send, and `UseDials(record)` takes them back.
- **Unity's half (X15 and X17):** read the file from `Application.streamingAssetsPath` at the start, `Poll` it about
  once a second on the host and give every thing's patches the new `Rules`; draw `firePace` and `dryPace` as two dials in
  the debug settings that set `Rules` on the host; send the rules' text and each thing's `DialsRecord` with the patches
  and keep the record in the save.

## Wet from the sea and the rain, dried by sun and wind (X13)

- **`PatchWeather(set)`**, on the host, one a thing: `Step(air)` is one patches step in a `PatchAir`: the rain and the sun from 0 to 1, the wind as the sea's own
  vector in m/s, never a share (#1721). Rain (0 to 1) wets
  the patches open to the sky (`OpenToRain`: no patch of another skin over them, sails aside, or every one over them burnt through or broken: B466; which
  patches cover which is worked out once, and `Reshelter`, at the start of each step and of the fire's rain, looks again only
  at the patches that cover another, 7,931 of the ship's 15,708, and counts what still covers each; a load that makes them
  whole covers again; `HutFireTests.OnceItsThatchIsBurntThroughTheRainPutsOutAndWetsTheWall`,
  `PatchWeatherTests.ADeckBurntThroughNoLongerKeepsTheRainOffTheDeckUnderItAndAWholeOneDoesAgain`), damp
  after `rainDamps` s of full rain and soaked after `rainSoaks` s more; nothing dries while it rains, and after it
  sun and wind dry by `PatchRules.Drying`.
- **The water:** `SoakUnder(waterAt)` soaks every patch under the sea (`waterAt(place)`: the sea's height in the
  thing's frame at that patch) and damps those within `sprayBand` over it: the hull under the waterline and the deck
  where a wave comes over the side; call it each step. `SoakUnderLevel(y)` is the bilge (the lower deck from the
  bottom up). `Crest(at, reach)` is a crest that comes aboard (B286 calls it where it lands), `Bucket(at)` a bucket
  emptied (`bucketReach` round it; X14's bucket on a fire is the same call). Wetting a patch again holds off its
  drying (`Patches.Wet` with its own wetness restarts the drying).
- **Grip underfoot (`PatchGrip`):** `Of(wetness)` is the share of a dry deck's grip (`soakedGrip`, damp halfway; 1 is
  the grip off), `GripUnder(set, feet)` the patch's under the feet, `SlideSpeed`/`Slid` the slide the walking has
  (SailorHands: past the deck's slip, 9 times the excess m/s, at most 3.5). **Unity's half:** SailorHands multiplies
  its `slipAt` by `GripUnder` at the feet (in the hull's frame), and the ship's walk (`ShipWalk`), which never slides
  now, slides by the same sum; the host's `PatchWeather.Step` takes the weather here (rain, sun, wind) and
  soaks through `BoatSoak` (Boats): `SoakUnder` the sea at what it can reach, never inside her hull, and `SoakUnderLevel`
  the bilge's level (B465).

## What starts a fire and what puts it out (X14)

- **`PatchFire(weather)`**, on the host; `Step(air)` in place of the weather's. Starters, each by the
  file's numbers: `HoldFlame(i)` each step a torch or lantern is held to patch `i` (`torchHeat` a second);
  `DropLantern(at)` (`lanternHeat` at once over `lanternReach`, its oil burning `lanternBurns` s at `lanternPool`);
  `Strike(at)` (`strikeHeat` over `strikeReach`: B290 calls it where the bolt lands, the masthead); the cooking fire,
  `LightCookingFire(at)` then `Roll(degrees)` each step (it spills its embers past `spillRoll`, `PutOut` to douse it);
  `SpillPitch(at, alight)` coats the patches round it (`Patches.Pitch`: a pitched patch burns soaked, with the
  `pitch` material's numbers, and takes `pitchDouses` buckets).
- **A bolt down a mast (X24, the lightning charm):** `Bolt(mast, head, toward, downTo)` (through `MastLightning.Hit`):
  each patch on its path, `pathWidth` (3) patches wide on the side toward `toward`, from the head down to `downTo` (the
  main deck), that is `burstsFrom` (1, damp) or wetter and not pitched is **broken** (`Patches.Break`); a dry or pitched
  one takes `pathHeat` (60: it smokes, darkens; pitch catches); a soaked head breaks its top `topBursts` (1 m) all
  round (the masthead blown off); then `Strike(head)`. It returns a `BoltMark` (broken, warmed, of the top, heated,
  soaked). `BoatFireTests`: dry, damp and soaked masts struck.
- **Broken** (`Patches.Break`, `Broken`, `Open`: burnt through or broken): open at once, takes no heat, never burns,
  smokes or glows; harms as a burnt-through patch does with no wait (`BoatFire.Harms`). In the hash (bit 13 of the
  flags), the state (`PatchState.broken`) and the pack (bit 4 of the second byte, so a pack with none broken is as
  before; `PatchPackTests.ABrokenPatchGoesInTheChangesTheWholeSetAndTheSave`).
- **Putting out:** `weather.Bucket(at)`, `weather.Crest(at, reach)`, and rain: a burning patch open to the sky goes
  out after `rainDouses` s of full rain.
- **The signs** before a fire spreads: `SignOf(i)`: smoke, then glow (`Patches.Glows`: warmed to its scorch), then
  flame; steam where water meets heat.
- **Unity's half (X15):** the hand that holds a torch or lantern calls `HoldFlame` on the patch it touches and
  `DropLantern` where it lets one fall; the bailing hand's bucket calls `Bucket` where it is emptied; the hearth is
  lit and put out by a hand and given the boat's roll each step; a pot spilt or thrown calls `SpillPitch`.

## Sent and saved (X17)

- Its files: `PatchPack` (what is sent and saved), over `PatchPackWriter` and `PatchPackReader` (the bytes each way).
- **`PatchState`**: one patch's whole state (heat, wetness, burning, burnt, scorched, pitch, its burning and drying
  clocks): `set.StateOf(i)`, `set.Put(i, s)`, then `set.Settle(steps, seconds)` once (it rebuilds the burning list,
  whose order the sums do not depend on). Put with every patch's state gives the same `Hash`.
- **`PatchPack`**: `Whole(set)` (for one who joins; the save's text is `SaveText`, the whole without rules or dials,
  in base64 with `-` and `_`), `Changes(set, since)` against a `Snapshot` (skin by skin, runs of the patches that
  differ, each number as its change; a run of patches whose drying clocks alone moved, all by the same, is one
  number), each optionally with the rules' numbers that differ from the built-in ones (`RulesText`) and the dials.
  `Take(set, bytes)` puts them in; a pack of another version or for another cut (`CutOf`: the skins' names,
  materials and sizes) is a `FormatException`. `Load(set, text)`: no text is all dry and unburnt (`Clear`); a text
  that will not read clears too and says why.
- **`IPatchShare`** (who works the patches out, and how the others learn; the user: "Host for now, but let's be
  flexible"): `WorksThemOut`, `Due()` each frame (what to send the others, or null), `ForJoiner()`, `Take(message)`.
  **`HostPatchShare(set, host)`** is the one built: the host steps and sends what changed four times a second
  (`SendsASecond`), the rules and dials when they changed; a guest steps nothing and only takes. The whole set (`ForJoiner`)
  goes to every crew member (`Shared.Send.Patches`, `ThingPatches`: `SendTo.NotServer`), so it brings them all up to now
  and what changed since the last send is dropped, not sent after it (B435: a change pack is a difference, and applied on
  top of the whole it already held it counted twice; `PatchPackTests.AWholeSetSentToEveryCrewMemberIsNotFollowedByTheChangesItAlreadyHolds`).
  A load on the host (its set taken whole, `Patches.Settles` moved, or its clock gone back) makes the next `Due()` the
  whole set at once, for every crew member (B464: the clock a load puts back held the sends off until it caught up;
  `PatchPackTests.AfterTheHostLoadsAnOlderSaveTheNextSendBringsTheGuestToIt`).
  Lockstep would be a second `IPatchShare` whose `WorksThemOut` is true on every machine.
- **The numbers** (`PatchPackCostTests.TheBytesAndTimesSentAndSaved`, on the PC): the ship's whole set 22 bytes dry, 5,034 with her decks
  soaked, 2,548 with 518 burning (about 0.5 ms to pack or unpack); a fire grown from 1 to 500 burning in two minutes,
  5.7 kB a second on the whole and 12.5 in its last second; a fire left to the file's numbers, 8.4 kB a second when it
  first has 500 burning and 116 kB at 8,930 burning two minutes in (most of it the heat of warmed patches cooling);
  her soaked decks drying, 224 bytes a second.
- **Unity's half, built for the ship (X17, `Boats/PatchesShown`):** her `HostPatchShare`; the host sends `Due()` to the
  guests (`NetWorld.PatchesRpc`), a guest asks once for the whole set (`PatchesAskRpc`, answered with `ForJoiner()`) and
  a guest's deed (light, wet the deck, douse) goes to the host (`PatchDeedRpc`, `PatchesShown.Deed`); every machine gives
  the ship her patches when she is laid (`OwnRafts.Update`). Two players (Mac, `make/net.mjs <folder> 170 local fire`,
  `Net/Runs/NetFireTest`): a fire the guest lit, the same hash at the same patch step on both 13 of 13 (again after the guest
  dropped its patches and asked 90 s in); 9.3 kB a second sent while 300 to 800 burned, 38.7 kB a second over two
  minutes up to 5,538 burning; the whole set 18.5 kB before the fire and 45.6 kB with 3,959 burning. The save: `PatchThings` (X30, below).
- **Unity's half (as planned):** one `HostPatchShare` a thing with patches; the host calls `PatchFire.Step` and sends `Due()` to
  every guest (reliable and in order), and `ForJoiner()` to one who joins; a guest calls `Take` on what comes and
  never steps; a guest's torch, lantern and bucket go to the host as the hands' other deeds do (when `WorksThemOut`
  is false). The save keeps every thing on `PatchThings` (the ship as `the ship`, each village building as `the village's <name>`), a `SaveGame.PatchesSaved` each from its `Patches.Still()` (its state copied on the frame, packed to text after, on a worker when the game keeps itself; `Menu/PauseMenuSave`), and a load gives each its own by name (`PatchThings.Load`: `UseDials`, then `PatchPack.Load`, then the thing's own redraw); a thing the save has nothing of loads as new (X30; before it nothing wrote them).

## The fire's pace: about ten minutes for the ship (X20)

The user's ruling (2026-11-26): from the first flame a fire nobody fights takes most of the ship in "About ten
minutes", like the storm; two with buckets beat a small one; smoke warns first. `ShipFireTests` (long) holds it over
24 starts (six places, dry and damp wood, a calm and a fresh wind) and the six places in rain: the middle start has
three quarters of her patches above the sea caught at 11.1 min (8 to 12 held), none before 7.6 (4 held); damp wood
1.3 to 1.6 times slower; rain never lets half of her burn; where the start is wood, smoke a minute or more before a
square metre burns. Fought (a bucket every 8 s a sailor): one beats a fire of 2 m2, two of 6 m2; one may start 38 s to
1.6 min after the first flame, two 53 s to 2.1 min. A raft of dry timber (`BoatPatches.Raft`, never in play: a raft's logs are wet, `RaftFire`) is lost in 2 to 4 min and the village canoe in 4 to 5 by
the same numbers. The tables before and after: `docs/design/studies/fire-X20/README.md`.

- **How the numbers do it:** a warm patch keeps its heat four times as long (`coolShift` 7: about 32 s to lose most of
  it), wood gives a quarter of the heat a second (plank 3.6, tarred plank 10, mast timber 5.5, canvas 10, pitch 10) and
  burns four times as long (plank 2 minutes, a mast's timber 8). A plank burning alone barely lights its neighbour
  (half a minute to a minute), three burning round one light it in about 10 s: a fire is slow to start and quick once
  it has a front, which is what gives the minute of smoke and still takes the ship in ten. Damp wood holds a flame off
  for 5 s (plank; 4 tarred, 10 mast timber, 3 canvas). The starters: the galley's spilt embers smoulder (`cookHeat` 55,
  `cookPool` 3 for 90 s: smoke at once, flame in about 40 s); a torch gives 5.5 a second (a plank in about 20 s, a mast
  in about a minute); a lantern's oil lights 0.2 m round it; a strike 0.5 m round the masthead; a patch smokes from a
  quarter of its catch heat (`smokesAt` 0.25).
- **No rule changed:** every bound is met by the file's numbers. The wind does not fan a fire (it only dries damp wood
  faster); that would be a rule (the owner's question in X20's report).
- **The pace dial is steep now:** the fire lives near the heat it needs, so `firePace` 0.5 lets X11's deck go out
  before it is burnt and 1.5 makes the ship's fire several times as quick (`PatchPackTests`' 1,929 patches in two
  minutes); a curse's `Flammable(2)` takes the ship's course in 23 s, not 123.
- `PatchPackCostTests`' bytes and times above were measured on X19's numbers, before X20.

## Seen on the ship (X15, `Boats/PatchesShown`)

- Added to the ship when she is laid (`OwnRafts.LayShip`): her cut (`BoatPatches.Ship`, 15,708 patches in 25 skins)
  stepped on the host or alone each patch step of the game clock by `PatchFire.Step` with the weather here (the sky's
  rain, the sun by the hour and the sky's light, the sea's wind), and soaked to her waterline every 2 s (the sea's
  height at her bow, middle and stern; a sample at every patch cost 7.8 ms a frame). Guests do not step it (X17).
- Drawn by the kit's own material (`../../../../docs/building-kit.md`, "Its own material"): a 3D texture of 55 x 104
  x 116 cells of 25 cm in her frame on the graphics card, each patch owning its cell and the empty cells round it
  (worked out once), and only the cells whose patch changed sent each 0.25 s (`KitPatchCells.Scatter`). Flames at up to
  90 burning patches and smoke or steam at up to 10 smoking or steaming ones every 0.1 s, a point light at the fire's
  middle. The sail reads the same cells through the kit's fragment (`Sail.shader`), its patches reaching 3 cells round them as the cloth billows. A burnt edge is a ragged char line across a cell (the cells blended, a noise at the edge). A patch burnt through is cut away where something drawn lies past it (`PatchesShown.Openings`, the cell's alpha 160): a deck above her lower deck opens onto the deck or room below, and a sail's cloth; elsewhere (her lower deck over the hold, her hull, her walls) it is a dark charred void, as the hold and her hull are not drawn from inside, so a hole never shows the sea or its bed (X20, the glossary's patch); the soaked deck at 0.36 of the dry's colour. Under the game's fire (B, X38) her flames are the baked sheet, a few big masses over her burning decks (`PatchesShown.Masses`) and small tongues down her sides; how they look: `../Land/CLAUDE.md`, "How fire looks".
- The debug page: "Light a fire on the ship's deck", "Wet the ship's deck", "Put the ship's fire out". The bench's
  `ship-fire` view (named only) lights 500 patches across her decks and holds the fire still (`LightAcrossDeck`).
- Costs (Mac, Editor, 500 burning): `PatchesShown.Update` 0.12 ms a frame. In a build at 2560x1440 the ship's view
  went from 39.8 ms a frame to 43.2 (the graphics card 80.0 to 88.0 ms, the main thread 13.2 to 13.1), the slowest
  frame 49.6 to 52.2 ms: the Mac's graphics card binds that view with or without fire; the 16.6 ms bar is the PC's.
- `node tools/measure/boats/ship-patches.mjs <folder> [--only wet,fire,night,sail,buckets,many]`: the deck dry, damp
  and soaked; a deck fire 1, 3 and 10 minutes old at noon and at night; a sail alight; a fire put out a bucket at a
  time, filmed; the costs with 500 burning.

## Things cut into patches (X12)

- **`PatchShapes`** (here): the shapes a skin is cut in, `Flat` (a floor's outline), `Strip`, `Mast` (a ring round a
  mast, one strip for a thin one), `Sail` (square, or narrowing to its head); `SizeOf` a material: 25 cm on wood, 50 cm
  on canvas; `Touch` (0.45 m) the reach that links two parts' skins.
- **`BoatPatches`** (`Scripts/Boats/`): `Raft`, `Dugout`, `VillageCanoe` (sealed, with its float and two booms), `Ship`,
  and `Boat(design, name, material)` for any other: each side of the hull from the keel to the gunwale (the ship's up
  to the castles' tops), the raft's deck of logs or a deck where the design has one, every deck of the ship clear of
  her masts and hatch, her stern room's and cabin's walls, each mast and its sail (the ship's course and topsail on
  each mast, as set). Each patch is at its place in the hull's frame (+z forward, +x to starboard, +y up), with its
  column and row on its part (`SpotOf`).
- **`BuildingPatches`** (`Scripts/Land/`): `Hut(HutPlan.Hut)` (the woven wall round, its doorway open, the thatch from
  the eaves to the peak) and `Dock(walk, length, head, depth)` (the walk and the head; the piles whole). The smokehouse is cut as a hut (X30,
  `VillagePatches`).
- **`ShapeHash`**: a cut's own hash (its skins, places to the millimetre, links); `PatchCutTests` holds that each cut
  twice is the same, and prints each thing's count.

## Rules that hold

- No roll, and no float in the step (the rules and dials are worked into whole numbers once, when one changes): heat, wetness and time are whole numbers summed in index order, so the same start
  gives the same `Hash` on any machine and thread (`TheSameStartGivesOneHashTwiceAndOnAnotherThread` keeps one).
- A patch's catch differs from its neighbours' by up to an eighth, by its column, row and skin alone (the ragged front).
- Fire does not creep down a strip one patch wide (a burning patch's half-weight heat downward stays under its catch);
  on a wider skin it goes down slowly, three burning patches above warming each one below.
