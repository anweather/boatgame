# B36. The tiller made plain: the rudder seen

**Size:** S · **Milestone:** M1 · **Needs:** nothing

## Goal

Someone who has never steered a boat sees which way it will turn (the user,
2026-11-16: "is it obvious which way you turn it"). A rudder blade under
the stern turns with the tiller, in plain sight from where the helm kneels.

## Now

- The keys turn the boat the way pressed; the tiller's bar swings the other
  way, as a real one does (`Rudder.angle`, the bar built in
  `Boat.BuildHandles`). Nothing shows the blade.

## Build

1. A rudder blade and its stock at the stern of every boat that has a
   rudder, built where the tiller is (`Boat.BuildHandles`), turning with
   `Rudder.angle` about the stock: the blade swings to the side the boat
   will turn toward, the bar the other way, joined at the stock so the two
   read as one thing. On the raft it is a steering oar's blade over the
   stern log.
2. On a crew member's machine it turns too (the rudder's angle is already
   shared by `NetBoat`).
3. Drawn only: no collider, no new force. The physics' rudder is unchanged.

## Done when

- By script in Play mode, on the raft, the canoe and the longship: with the
  helm hard over each way the blade's trailing edge is on the side the bow
  then turns toward (two numbers a boat: the blade's local angle, and the
  yaw gained over 10 s under way), and the bar on the other.
- From the helm's own eyes at the tiller looking aft and down, the blade is
  in the view (inside the camera's frustum and not hidden by the hull: a
  ray from the eyes to the blade's middle hits nothing first) on all three.
- `tools/net.sh <folder> 30`: the joiner's copy of the blade is at the
  host's angle (the rudder at 35).
- The scripted run's "view in something" stays 0.0% on every line.
- A picture for the user: `docs/backlog/pictures/B36/` (the helm's view,
  hard over each way, on the raft).
- The always-checks of `docs/backlog/README.md`.

## Accepted by the curator (2026-11-16)

The builder marked this blocked on one line: on the longship the helm's eyes
are below the top of its own stern, so no blade there can be seen. That line
asked too much: the longship is not in the played game, and where its helm
sits is the user's question (task B40). Everything else is proved for the
raft and the dugout canoe, so the work is merged and the task is done. The
dugout has a steering oar like the raft's, not a hung blade (its stern hid
one). The scripted run's "view in something" is not 0.0% on every line, with or
without the blade: task B41.

## Not in this task

- Changing which way the keys or the bar go.
- An icon or an arrow on the screen (the aim ring's grab icon is B08's).

## Notes

- Whether it reads to a new player is the user's to judge from the picture
  and in play.
