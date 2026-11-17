# The start: wrecked, the starting wind, the gust, washing up

Code in `Assets/Boat/Scripts/Land/` (`Castaway`, `WashUp`) and `Sky`. The
decision: D16, `docs/adr/0016-the-game-begins-wrecked-and-finding-the-way-is-learned-in-steps.md`.
Glossary: the start, starting island, starting wind, first trip's gust, new
mast, skip point, wash up, lost.

## How a game begins (`Castaway`, D16)

- Wrecked on the starting island (`IslandPlan.Wreck`), with logs and a mast
  on the beach to carry to the shallows and lay into a raft. The raft itself
  waits there hidden until needed (`Boat.Stow`) until it is built. The logs
  and the mast are loose things (`flax-and-the-loom.md`).
- **A played build begins this way. Play mode in the Editor and every tool
  begin aboard the raft off the village** (a build too, with `-aboard`;
  `tools/net.mjs` passes it).
- To try the beginning in the Editor: in Play mode,
  `unity command eval "Castaway.Instance.Begin(); return 1;"`.

## The skip points

F6, F7, F8, F9 (or `SkipToRaft`, `SkipToVillage`, `SkipToStorm`,
`SkipToSea`): the raft built, the village, a storm at sea (a forced storm sky
and a hurricane's sea by hand, 4 km from land), and the open sea in the
weather as it is. F11 is the flax (`flax-and-the-loom.md`). The skip points
skip the gust (`SkipTheGust`: the mast whole, the spare back) and leave no
starting wind.

## The starting wind (B35)

- Blows from the moment you are wrecked, 1.6 straight for the village's dock
  (`IslandPlan.BreezeStrength`, the starting island's `villageWay`), whatever
  the weather, until you have landed.
- Landed (B39): the raft tied to a dock post, or one of the crew on the home
  island's ground or the dock (`Castaway.Landed`; `BREEZE let go ... : <how>`
  in the log).
- `Castaway.BreezeUntil`, `Blow()`, the host's. In `Sky`:
  `Sky.breezeToward`, `breezeStrength`, `breezeUntil`, `Breeze()`, for the
  wind now and the wind the sea remembers, giving way over `Sky.BreezeFades`
  (90 s). `BREEZE` lines in the log, a minute apart while it blows and at 0 to
  100 s after it is let go.
- Shared by `NetWorld`, saved as `Saved.breeze`; none after a skip point.

## The first trip's gust (B39)

- The first time the raft comes within `Castaway.GustAt` (120 m) of the dock's
  head with the starting wind blowing, the warning sign comes for
  `Sky.GustWarns` (8 s): a dark ruffled band coming down the wind from astern
  (`Sea.shader`'s `Squall`, from `_SeaSquall`, set by `Sky.Gust`), the wind's
  sound rising and the mast creaking (`SeaSound`'s creak, which also creaks at
  a mast strained past 55%).
- Then the starting wind at `Castaway.GustStrength` (5) for `Sky.GustHolds`
  (4 s), breaking a mast with its sail up through the mast's own load; then the
  starting wind at half (`GustLeaves`).
- The sea's memory does not take the gust in (`Sky.Breeze(..., felt: false)`).
- `Castaway.GustSparesLowered` (on; `-gust-spares-lowered 0` turns it off):
  off, the gust breaks the mast even with the sail down.
- The raft starts with no spare spar (`Boat.Spare`, `HasSpare`). The
  village's new mast (`Land/VillageMast`, by the dock's landward end, no
  physics body until it is let go somewhere) is carried and let go looking at
  the broken mast's step.
- `GUST` and `MAST` lines in the log.
- Shared (`NetWorld`: the gust's moment and place, the new mast; `NetBoat`:
  the spare), saved (version 5: the mast broken, the spare, the gust, the new
  mast).

### The first landing, checked

- The scripted run's first crossing is the first trip: it sails at the dock,
  the gust breaks the mast at about 103 m, it rows the rest (to within 10 m of
  the dock's head), then `9 tied up at the village after the first trip` (the
  mooring rope on a post: the starting wind let go then) and
  `14 the new mast from the village` (fetched from the dock by script,
  stepped, sailed). `TOUR_ARGS="-tour-lower-sail 3"` lowers the sail 3 s into
  the warning sign.
- `node tools/landing.mjs save [--from 150]` (Play mode): a save between the
  mast breaking and landing, then the open sea's skip point, then the save
  loaded: whether the mast is broken, the gust due again, the starting wind
  blowing (the save folder is put back after).
- `node tools/landing.mjs sign <folder> [--from 135] [--every 1]`: pictures of
  the sign from the raft, looking astern.
- `node tools/net.mjs <folder> 120 local gust`: two players; the mast breaks
  on both, the joiner fetches and steps the new mast.
- `node tools/net.mjs <folder> 170 local breeze`: both begin wrecked, make the
  raft with both aboard and then lay it off the dock's head, and print how far
  apart the two have the wind while the starting wind blows and after it is
  let go (each report line has the wind and the starting wind).

## Washing up (B11)

`WashUp` (on the Castaway object) watches this machine's player:

- Lost: swimming, not hanging on, with no boat within `WashUp.BoatWithin`
  (60 m) and no ground under `ShallowDepth` (1.5 m) of water within
  `ShallowWithin` (150 m, by the plans, `ShallowsNear`, looked at once a
  second) for `LostAfter` (90 s).
- From `SignFrom` (45 s) the view darkens at its edges and the strokes slow
  (`Sailor.Weary`, to half speed).
- Then the screen goes dark over 2 s as the player goes under
  (`Sailor.Sinking`, so a crew mate sees them go down), and they come to on
  the nearest point of any island's beach (`WashUp.Shores`: 360 bearings an
  island, the first ground a metre above the sea, found on a worker thread
  while the screen darkens; the next nearest if the place is inside
  something), facing inland, the screen lightening over 2 s.
- The hour moves on 3 (`Sky.ShiftHour`) only on the host's machine (alone, or
  the host) and only when no other player is aboard a boat; a joiner washing up
  never moves it.
- Nothing new is shared or saved: a player's place already is. The boat is
  left where it was. What a player holds is not let go (a bundle of flax comes
  ashore with them).
- `WASHUP` lines in the log.

Checks:

- `node tools/washup.mjs` (Play mode, the whole game 8 times as fast): a
  swimmer 20 m from the raft for five minutes, one hanging on, one in the
  village's shallows and one in its lagoon (none lost), and one 300 m off
  (lost at 90 s, and where it came to).
- `node tools/net.mjs <folder> 140 local washup`: the joiner 900 m off the
  raft; prints its place going from the sea to the beach on both machines and
  the host's hour.
- The scripted run's `15 washed up`.
