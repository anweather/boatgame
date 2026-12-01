# The lightning (X24, #863)

The user, 2026-11-30: "you could cause a lightning strike, it gets the water and it kind of dissipates through the
water, or you could hit the mast of a boat and it starts a fire on the boat on the mast, which causes the wood to
explode or something interesting there."

Most of it is built already for the storm's own lightning (B290, `MastLightning`; X14's `PatchFire.Strike`; the sky's
`Lightning` and `Bolt.shader`; thunder from numbers). The charm aims a bolt where a storm deals one, adds the water's
reach, and gives "the wood explodes" a rule: **dry wood burns, wet wood bursts.**

## What the player sees and feels

- **The cast:** hold the lightning charm and look; a pale yellow ring 60 m across shows the **striking distance**
  round the aim (up to 200 m off: the reach). Close the other hand.
- **The gathering, 3 s:** a small black cloud boils up over the aim, the light under it dims, the air hums, and the
  thing the bolt will take glows: St Elmo's fire on a masthead (B290's glow), a blue shimmer on the water if nothing
  stands there.
- **Where it lands:** the tallest thing standing 2 m or more over the sea within 30 m of the aim (a masthead, the
  top of a berg, a sailor standing alone on a canoe), the nearest to the aim if two stand as tall; else the water at
  the aim. A bolt aimed beside the ship takes her main mast's truck, 21 m up. Fixed by the geometry, never a roll.
- **The strike:** a bolt of three strokes in 0.2 s (`Bolt.shader`), a flash that lights everything within 2 km
  (`Lightning`'s flash). **Thunder** comes at the speed of sound: 0.3 s after at 100 m, 0.9 s at 300 m, 2.9 s at a
  kilometre (the glossary's three seconds a kilometre); within 2.5 km it is the crack, beyond the rumble.
- **On the water,** the charge spreads through it: anyone in the water within **7.5 m** (swimming, wading, hanging
  off a hull) is knocked down (B296: limp, hands useless until a crewmate helps them or they rest; alone, they wash
  up); within **25 m** they are jolted: the view flashes white, a sting, and both hands open (what they held falls).
  Fish within 7.5 m float up stunned. Steam hisses off the spot. A boat afloat in the disc is not hurt: wood does not
  carry it; a hand trailing in the water does.
- **On a mast,** the bolt splits it as the storm's does (`Sail.SplitMast`: its sail stops pulling until mended at the
  village), throws down anyone on it more than 2 m over the deck, and knocks down anyone within 1 m of its foot (the
  side flash). Then the wood decides:
  - **Dry:** the head catches. `strikeHeat` (400, patches.json) over 0.5 m round the truck, where mast timber catches
    at 140: flame at once, burning 8 minutes a patch, spreading up twice as fast as down. The yard and its sail
    (canvas, catching at 50, its skin linked to the mast's) catch within half a minute: the sail burns away.
  - **Damp** (spray, a shower an hour ago): it smokes for 10 s (mast timber's `dampHolds`) and bursts along the
    bolt's path (below), then the head catches as dry.
  - **Soaked** (in rain, after a crest): **it bursts.** The water in the wood flashes to steam: the top metre of the
    mast blows apart in a spray of splinters and steam, the truck, pennant and the yard's top falling to the deck
    (a sailor under them within 1 m is knocked down), and a stripe of split wood runs down the mast to the deck. No
    flame: soaked wood never catches (D38), it bursts instead.
- **Putting a mast fire out:** a crest or the rain puts out what it reaches (X14), which is the deck and the mast's
  foot, not its head. So: let the halyard go and the burning yard and sail come down to the deck, where buckets
  reach; the head is fought from the crow's nest with a bucket hauled up, or left to burn slowly down while the crew
  sails on the other masts. Reaching a mast's head at 21 m is the crew's problem the fire makes.

## Its warning sign (D24, D23)

The 3 s gathering: the black cloud over the spot, the hum, and the glow on exactly the thing that will be struck, so
anyone on that mast or in that water has three seconds to climb down or swim off, and the crew can see which mast it
will be. A player who knows the rule (tallest within 30 m) reads the target from the cloud.

## The sea

- **Height sum and shader:** none: a bolt adds no wave worth floating on (its slap is under the meteor's 2 cm end).
  Its steam is the meteor's `SteamPuff` (smaller), its splash `Wake.Splash` (a ring and foam, looks only).
- **The water's reach** is new and plain: a disc of 7.5 m (knock down) and 25 m (jolt) round where the bolt meets the
  water, at the strike's tick, against every body in the water. 7.5 m is the chemistry core's own reach on the cells
  (`conductLimit` 80 cells of 1.5 m: 180 m2, a disc of 7.5 m).
- **Net (D19):** which mast, swimmer or water it takes depends on where the boats are at its tick, so it is resolved
  once by the keeper (the wave master where it lands, the host today), as the meteor is, and sent with what it struck.

## The patches (D38)

- **Heat** (exists): `PatchFire.Strike(at)`, `strikeHeat` 400 over `strikeReach` 0.5 m at the struck head
  (`MastLightning.Head`).
- **Burst** (new): the bolt's **path** is a column of the mast's skin three patches wide, on the side toward the aim,
  from the head to the deck. Each patch on it that is damp or soaked is **broken** (the new state shared with the
  iceberg, `README.md`): open, splintered, steaming. Soaked, the top 4 rows all round break too, and a row broken all
  round fails the mast as a row burnt through does (X16: `MastDown`), which is the masthead blown off. A dry patch on
  the path is only warmed (`pathHeat`, 60: it smokes, darkens, and catches only at the head).
- **Breaking** in D38's terms is that broken state: it harms as burnt-through does (a hull patch below the sea leaks,
  a deck patch opens to the deck below, a mast's row all round fails it), but with no smoke first; the 3 s gathering is
  its warning. A bolt never breaks a hull patch: it leaves her over her wet side into the sea.
- **Pitch and oil:** a pitched patch or spilt lantern oil on the path catches at once (the 5e rule `lightning-oil`).

## The chemistry

- **Rows that exist** (the 5e rules, `reactions.json`): `lightning-conduct` (open water and metal carry it, a flood of
  up to `conductLimit` 80 cells, no draw), `lightning-oil` (oil and grease catch), `lightning-flammable` (wood and grass
  smoulder, `ignite 1`, counted), `lightning-fuse` (sand becomes glass), `lightning-ice` (ice insulates, and
  `shatter`s: an iceberg struck cracks, `iceberg.md`), `lightning-cloud` (a rain cloud becomes a storm). The spell
  `shocking-grasp` (storm group, element lightning) is the only lightning spell, a cantrip.
- **New, asked of the 5e game for a later tag (D41):** a `call-lightning` spell (the SRD's Call Lightning, level 3,
  storm group, element lightning, a point). Until it comes, a bolt on the valley isle's cells is handed to the core as
  `shocking-grasp` held to full, so the cells' rows above do the rest.
- **New, the game's own:** a `lightning` block in `strikes.json` (`reach` 200, `gatherTicks` 18, `strikingDistance`
  30, `standsOver` 2, `knockDown` 7.5, `jolt` 25, `throwsDownOver` 2, `sideFlash` 1); in `patches.json`, `pathHeat`
  60, `pathWidth` 3, `burstsFrom` "damp", `topBursts` 1 (m). Counted throughout; no draw.

## Net

As the meteor: `Shared.Send.Charm(Lightning, from, aim, tick, landedOn, boat)`. Every peer draws the gathering from
the cast; the keeper resolves the target at the strike's tick (`landedOn`: a boat's mast and which, a body in the
water, the water, the cells; `boat`: her network id) and sends it again; every peer draws the same bolt, flash and
thunder. The patches' heat and breaks are the host's and go out as their changes (X17); the knock-downs are the
keeper's, sent as B296's are.

## Cost on the Mac, and its stand-ins (D53)

Nearly nothing standing: the gathering cloud (a few cards), the bolt (`Bolt.shader`, as the storm's), one patch step's
breaks, a distance test against the bodies in the water once. The flash lights the scene for 0.2 s as a storm's does
(already in the frame budget). **No stand-in:** a bolt is seen from the sky's own lightning at any distance; its harm
is all within 30 m.

## What's new to build

1. **The target rule and the water's reach** in plain C# beside the strike (`LightningStrike.Resolve`): the tallest
   within 30 m, else the water; the 7.5 m and 25 m discs. *Done when:* tests for a bolt beside the ship (her truck),
   beside a canoe with a sailor standing (the sailor), on open water with swimmers at 5, 15 and 30 m.
2. **The broken patch** (`Patches`: a state, its pack in X17's changes and the save, drawn split and splintered) and
   the burst path. *Done when:* `BoatFireTests` beside X16's: a dry mast struck burns at the head, a damp one smokes 10 s
   then bursts and burns, a soaked one bursts with no flame and loses its top.
3. **The lightning charm** on X22's pegboard (a bolt's symbol, the striking-distance ring), the gathering, the bolt,
   thunder's delay. *Done when:* films of a strike on open water near a swimmer and on the ship's mast, dry and soaked:
   `unity/Builds/pictures/X24/`, with how far it reached through the water and what the mast's fire did.
4. **Two players** (`make/net.mjs ... lightning`): *Done when* both see the same bolt, the same mast, the same fire.

## Questions for the user

1. **"The wood explodes":** dry wood catches fire at the head, wet wood bursts (splinters and steam, the masthead
   blown off, no flame)? *Recommended: yes,* so the weather decides fire or burst, and both are readable.
2. **How far through the water:** knocked down within 7.5 m (the chemistry core's own reach on the cells), jolted
   (hands open) to 25 m? *Recommended: yes;* wider makes a cast at a swimmer too sure.
3. **Where it lands:** on the tallest thing within 30 m of the aim, which glows for 3 s first, or exactly where you
   aim? *Recommended: the tallest within 30 m,* as real lightning does; it is what makes "hit the mast" happen, and
   the glow shows it.

## Decided (the user, 2026-11-30)

1. **"The wood explodes":** yes. On a mast, dry wood catches fire at the head; wet wood bursts: the top metre blown
   off, splinters and steam, no flame (soaked); damp wood bursts along the bolt's path and its head catches once the
   heat has driven the damp off (about 10 s, mast timber's `dampHolds`).
2. **How far through the water:** swimmers within 7.5 m are knocked down; out to 25 m they are jolted and their hands
   open (what they held falls).
3. **Where it lands:** on the tallest thing within 30 m of the aim, which glows for 3 s first; otherwise the water.
4. **Other crews:** all charms can hurt any crew, even with D24's player-harm switch off (`README.md`). So the
   lightning has **no** 30 m keep-away from other crews and no grey ring near them.

## As built (X24)

- **The sums** (`Scripts/Strike/LightningStrike.cs`, `core/Tests/LightningStrikeTests.cs`): `Aim` (the reach, 200 m),
  `Resolve` (the tallest thing 2 m or more over the sea within 30 m, ties to the centimetre going to the nearer, then
  the lower kind, id and part; else the ground over land, else the water at the aim), `InWater` (7.5 m and 25 m),
  `ThrowsDown`, `SideFlash`, `ThunderSeconds`. The knock-down's 7.5 m is held to the chemistry core's own conduct flood
  (`conductLimit` 80 cells of 1.5 m: 7.57 m). Numbers: `strikes.json`'s `lightning` block, with `joltSeconds` (1.5 s,
  how long a jolt holds the hands open) added.
- **The broken patch** (`Patches.Break`, `Broken`, `Open`): it takes no heat and never burns, is in the hash, the
  changes sent (X17) and the save (`PatchPack`: a bit in the byte the drying clock and pitch ride in, so a pack with
  none broken is as before), and harms at once (`BoatFire.Harms`); `PatchesShown` draws it as a charred split and cuts
  away a mast's row broken all round. **The burst path** (`PatchFire.Bolt`, through `MastLightning.Hit`): three patches
  wide on the side toward the aim, from the head down to the main deck (not the mast below it); `patches.json`'s
  `pathHeat` 60, `pathWidth` 3, `burstsFrom` 1 (damp), `topBursts` 1 m. `BoatFireTests`: dry, the head burns at once
  (16 patches), the path only warmed; damp, 252 patches burst on the path, the head held smoking and catching at 10 s;
  soaked, the path and the top metre all round burst (272), the mast down and its sail split a step later, no flame.
- **In play** (`Scripts/Meteor/Lightnings.cs`, `LightningTargets.cs`): the charm's pale yellow ring is the striking
  distance (30 m round the aim); the gathering is a black cloud of a few dozen cards 110 m over the aim with a hum, and
  St Elmo's fire (or a blue shimmer on the water) on what it would take now; the bolt is the sky's own
  (`Lightning.Call`: three strokes, its flash, its thunder at 343 m/s). On a mast its sail splits, the keeper runs the
  bolt down the ship's patches (only the ship has patches), and a sailor aloft over 2 m or within 1 m of the foot is
  knocked down. A sailor knocked down (`Shocked` on the sailor, gating the frame's intent as B296's `KnockedDown`
  does) lies limp for 30 s; in the water with no boat within 60 m they wash up at once. A jolt opens both hands for
  1.5 s, and the view flashes white.
- **Playing together:** one `Shared.Send.Charm(Lightning, ...)` for the cast (every peer gathers) and one from the
  keeper with what it struck (`LightningBolt.Code`: what and which mast; `boat`: her network id or the player's), the
  struck point as its `from`. Each peer judges its own player against that point.
- **Not built yet:** fish stunned; the yard, truck and pennant falling to the deck (the patches burst and the mast fails,
  but the drawn yard stays); the lying pose while knocked down (the sailor is held still, not laid down); a crewmate's
  hand helping one up (they come to after 30 s); a sting sound; a pitched or oiled patch is warmed and catches, but no
  test holds it.

