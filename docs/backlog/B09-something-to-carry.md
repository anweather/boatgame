# B09. Something to find and carry home

**Size:** M · **Milestone:** M2 · **Needs:** nothing. (Q4 answered by the user, 2026-11-15: "flax first to make boat faster is a good plan".)

## Goal

There is a reason to make a second crossing: something grows on another
island that the village has none of, a hand can pick it, a raft can carry
it, and it is still there when you get home.

## Now

- Loose things a hand takes, carries and drops exist for the raft's parts
  only (`Land/Castaway.cs`: `Part`, `Loose`, `Carry`, `TakeBy`, `DropAt`;
  shared by `NetWorld.partPlace`; they float: `Land/Flotsam.cs`). It is
  written for exactly five parts of two kinds.
- Things that grow from the seed: palms (`Islands.Make`), the reef
  (`Life/Reef.cs`).
- Islands: the wreck island, the home island (the village), and from the
  seed a high island 5.9 km west, an atoll 6.9 km east, cays further off.
- The village has a clearing, huts, a dock. No store.

## Build

1. **Loose things made general.** Take the part-handling out of `Castaway`
   into `Land/Loose.cs` (a component on each thing: its kind, its state, who
   holds it) and `Land/LooseThings.cs` (the keeper: finds the one looked at,
   takes, carries, drops, shares over the network as `NetWorld` does now, for
   any number). `Castaway` uses it for the raft's parts and keeps only what
   is its own (the frame, laying, the count). The raft's building must work
   exactly as before: B02's test and the tour's first lines are the proof.
2. **Flax** (GLOSSARY): stands of it on the **high island to the west** and
   on every high island but the home one, in the damp ground behind the
   beaches, from the island's seed (as palms are placed: `Islands.Make`). A
   stand is a clump of tall leaves; a hand closed on it pulls a **bundle**
   (a loose thing, kind flax) and the stand is shorter for it. A stand gives
   four bundles and grows back by the world's clock (a day each).
3. **Carrying:** a bundle in each hand (one-handed, unlike a log: the
   keeper's "held by" is per hand); dropped on a deck it stays on the deck
   (a child of the boat, in the boat's frame, as a carried handle is put
   down: `Handle.Rest`), and rides with it. Twelve bundles is a raft's load:
   each is 8 kg at its place (B27's crew weight does the same for people; if
   B27 is not in, add the mass plainly).
4. **A place for it at the village:** a rack by the dock's foot (a frame of
   poles). A bundle let go at the rack hangs on it. The rack shows how many
   it holds (up to 24) by the bundles on it. Nothing happens to them here
   (that is B10).
5. **Saved** (`PauseMenu.Save`): every loose thing's kind, place, and what
   it rides on; each stand's bundles left.
6. **A jump for testing:** `Castaway.SkipTo...` gets a fifth: at the west
   island's beach by a stand of flax, aboard the raft (F11, a debug-panel
   button "flax").

## Done when

- The raft's building is unchanged: the tour's lines 1 and 2, B02's test if
  it exists, the parts test of the handoff by script.
- By script: at the flax, pull six bundles, put them on the raft, sail 200
  m: all six are on the deck, in the same places in the boat's frame; drop
  one over the side: it floats and is left behind.
- Carried to the village's rack (jump there with the load: the bundles go
  with the raft), six bundles hang on it and are still there after a save
  and a load.
- Two copies: the joiner pulls a bundle and lays it on the deck; the host
  sees it there.
- Flax stands are in the same places on every run (D2) and none grows on
  the wreck island or the home island.
- The frame rate over a flax stand is within 5% of the same view without.

## Not in this task

- What the village does with it (B10). Any other thing to gather.
- A hold, a basket, lashing cargo down, cargo lost overboard in a blow
  (it should slide as a player does: a later task).

## Notes

- 5.9 km at the raft's speed is over an hour and a half each way. The
  crossing's length is Q1 and B22; until then use the jump.
