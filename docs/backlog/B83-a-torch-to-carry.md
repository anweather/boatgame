# B83. A torch to carry

**Size:** M · **Milestone:** M1

## Goal

The user, 2026-11-17, after the first playtest: "Maybe add the ability to take a torch by the village that you can grab and carry when it's dark out, so if you want to explore an island or take a torch on a raft, you can do that. If the torch goes in the water it goes out, obviously; or if it starts raining, the torch starts to go out, smaller, and then goes out."

## Build

1. Torches by the village (the two at the dock's end, and a rack of spare ones by the fire) can be taken in a hand like any loose thing, and set down or stood in the sand. A lit torch lights the ground and water round it at night, and its flame moves with the wind.
2. A torch goes out at once in water (dropped, or carried under). In rain its flame shrinks with the rain's strength and goes out after a while in steady rain (a setting); out of the rain a smouldering one does not come back by itself. Held to a fire (the village's, or another lit torch), it lights again.
3. Shared between players; kept in a save. Nothing random (D2). No words on screen; the aim ring and grab icon as for other things.

## Done when

- By script: taking a lit torch, carrying it aboard the raft, the light round it at night (a number); dropped in water, out within a second; in steady rain, its flame shrinking and out within the set time; relit at the village fire.
- Two players: the joiner sees the torch carried, lit and out; a save keeps a torch's place and whether it burns.
- Pictures at night for the user (`docs/backlog/pictures/B83/`); the check layers the change touches.
