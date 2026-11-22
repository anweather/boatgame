# B232. The boats, the wreck and the carried things take the kit's materials

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **The user's audit, 2026-11-21**

## Goal

The user: "audit all the objects we have. What isn't using our component library?" D18 says every built thing
takes the building kit's looks, but the boats and what they and the wreck lend out still use their own materials,
made beside the kit in SailingTestBuilder: **Wood**, **Dark wood**, **Bark**, **Sail cloth**, **Sail**,
**Planking**. Two of them are copies of kit looks (Bark against the kit's Log "Village bark"; Sail cloth against
"Kit cloth"), and through `Castaway.bark/cloth/wood` they reach the village too.

## Build

1. The raft's logs and lashings, the canoe's hull and outrigger float, the motor canoe, the rig's spars and lines,
   and the sail's cloth take their looks from the kit (a log, sealed or fresh wood, coir rope, cloth); the sail keeps
   its own shader (it is a sail) but its colour and weave from the kit's cloth.
2. The wreck's parts (`Castaway`: its logs, mast, planks, the rag) and what it lends (`Castaway.bark/cloth/wood`
   used by the village's mast, the torches and the loom) take the kit's.
3. The carried things (`LooseThings`: timber logs, the mould's tub, resin, the flax bundles where they are made,
   rolled sails) take the kit's.
4. The duplicate materials removed from the builder; tools/kit.mjs checks every boat and loose thing too.

## Done when

- tools/kit.mjs: nothing built or carried outside the kit (the effects, the ground, plants, rocks, the sea, the sky
  and the players' bodies are not structures and are listed as left out on purpose).
- Pictures of the raft, the canoe and the wreck, before and after, looking as now or better.
- The check layers the change touches; frame rate within 7%.
