# Loose things, flax, the loom and the woven sail

Code in `Assets/Boat/Scripts/Land/`. Glossary: loose thing, flax, flax rack,
loom, woven sail.

## Loose things (B09)

`LooseThings` (on the Castaway object, ticked by `Castaway.Update`) keeps
every `Loose`:

- the raft's logs and mast while it is built: ids 0 to 4, both hands
  (`Castaway.LayPart`, `AtFrame`; `Castaway.PartPlace` and the rest read them);
- bundles of flax: ids from 100, one a hand (`Sailor.Laden`, `Down`,
  `Closed`). A handle looked at more squarely than a bundle wins the hand.

A thing is one of:

- free (the host's physics, `Flotsam`);
- used (laid);
- held (by a client, in a hand or both);
- aboard a boat (a child of it, its collider off, weighed where it lies:
  `Boat.Cargo`, 8 kg a bundle; a free bundle that lands on a deck goes aboard
  too);
- hung on the rack (a slot).

Let go: on the rack if looked at within reach, else on the deck looked at or
under the hand, else it falls from where the look goes (at most `TossedTo`,
1.2 m).

Shared as `NetWorld`'s `LooseShared` list and the pulls list (RPCs `TakeRpc`,
`DropRpc`, `LayRpc`, `PutAboardRpc`, `HangRpc`, `PullRpc`). Saved (version 6:
`Save.loose`, `Save.pulls`; held things as lying where they are).

## Flax (`Flax`)

- Stands from each high island's seed but the home island's (`Flax.Stands`:
  at most 12, 14 m apart, 0.8 to 4 m up and 6 to 45 m behind the shore).
  `Islands` raises them as `FlaxStand`s with the ground.
- Four bundles a stand; each pull grows back after a day of the pace
  (`Flax.Pulls`, `Left`).
- The first island it grows on: `Flax.FirstIsland` (seed 1: the high island
  5.9 km west); the water off its handiest stand: `Flax.Landing`.
- `-no-flax` hides the stands.
- The rack (`FlaxRack`): built by `Village` by the dock's foot, 24 slots on
  two bars.
- The skip point F11 (`SkipToFlax`, debug panel "flax F11"): aboard the raft
  in that water, `FlaxStandAt` the stand.

## The loom and the woven sail (B10)

- `Loom` (made by `Village` under the shelter, no colliders) weaves the flax
  hung on the rack, one bundle an hour of the world's clock
  (`Loom.SecondsABundle`, `HoursABundle`: 50 s at a day of 20 minutes).
- By arithmetic from the clock on the host's machine (`Loom.Step`, `WovenBy`,
  `Progress`): the moment it began (`Since`) and the bundles in the cloth
  (`Woven`). Idle hours with an empty rack do not count. A bundle leaves the
  rack, the highest slot first, when it is woven. `LOOM` lines in the log.
- The cloth on the frame shows `ClothShare`; a small fire beside the shelter
  smokes while the rack has flax.
- Twelve (`BundlesASail`) make a woven sail: a rolled sail
  (`LooseKind.WovenSail`, 15 kg, one hand; the raft's own rolled is `OldSail`,
  10 kg) lying still on the dock's head until taken.
- Carried aboard and let go looking at a mast's foot within reach (the aim ring
  there; `LooseThings.Fit`, `Fits`, `FitWithin`), it is fitted:
  `Boat.Fit(SailCloth)` (`Boat.Cloth`, `ClothArea`). The woven sail is
  `WovenSailShare`, half again: 18 m2 on the raft, as tall and wider, the yard
  longer; the rig is rebuilt (`BuildRig`); the mast's strength stays its own
  sail's. The sail it had is left rolled on the deck. `SAIL` lines in the log.
- Shared (`NetWorld`: `loomSince`, `loomWoven`, `FitRpc`; `NetBoat`: the
  cloth), saved (version 7: `raftCloth`, `loomSince`, `loomWoven`, a rolled
  sail's `moved`; an older save's rack begins weaving when loaded).

## Checks

- `node tools/flax.mjs [--times 2] [--sail 200] [--verbose]` (Play mode, the
  whole game twice as fast): pulls seven bundles by hand and lays them on the
  deck, skips to the open sea and sails 200 m (each where it was?), lets one go
  over the side (floats, falls astern?), skips to the village, hangs six on the
  rack, saves, takes three off and loads (six on the rack?).
- `node tools/net.mjs <folder> 90 local flax` (`NetFlaxTest`): the joiner pulls
  a bundle and lays it on the deck; the host sees it there.
- `node tools/loom.mjs [--pictures <folder>]` (Play mode, twice as fast):
  twelve hung and the clock moved on six and twelve hours at the village and
  4 km off, the sail carried from the dock and fitted by hand, the old one put
  back, a save between the steps.
- `node tools/net.mjs <folder> 100 local sail` (`NetSailTest`): the host hangs
  twelve, moves the clock on twelve hours and puts the sail aboard; the joiner
  fits it.
- `node tools/polar.mjs Raft --woven`: the raft's boat speed table under the
  woven sail.
- The scripted run's `16` lines: the open sea before the wind held by hand,
  under each sail in turn (the whole run only).
