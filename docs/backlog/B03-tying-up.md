# B03. Tying up at the dock

**Size:** M · **Milestone:** M1 · **Needs:** nothing

## Goal

You bring the raft to the village's dock, tie it up with your hands, and
it is there when you come back. Untying is as plain.

## Now

- The dock (`Land/Village.cs`, `Dock`): a walk and a head of boards on
  piles, solid; two tall posts at the head's outer corners carry torches.
  `Village.DockHead` is its middle.
- A boat is kept in place only by its anchor (`Boats/Anchor.cs`: a stone on
  a line at the bow, worked by a hand on the post, `Grip.Anchor`).
- Things a hand carries: `Handle.carried` (bucket, horn, spar). A spar let go
  across to a boat alongside lashes the two (`Sailor.PutSpar`, `Boat.Lash`).
- D7: no new button. D9: boats are made of parts joined by hand.

## Build

1. **A mooring rope on every boat** (GLOSSARY: add **mooring rope**
   (painter)): a coil at the bow beside the anchor's post, a carried handle
   (`Grip.Painter`). Its own end is tied to the boat.
2. **Dock posts to tie to** (bollards): the dock's piles that stand above
   the deck. Add two more along the walk's seaward half, standing 0.6 m above the boards, and
   mark each tie-able post with a small component (`Land/Bollard.cs`: its
   place, and which boat's line is on it, if any).
3. **Tying up:** with the mooring rope in hand, looking at a post within a
   reach (the aim ring appears on the post), let go: the line's free end is on
   the post. From then the boat is held as by a short spring: a line of
   fixed length (the distance at the moment of tying, between 1 and 6 m;
   further than 6 m it will not reach, and it stays in the hand). The force
   is the anchor's kind (a spring with damping along the line, at the bow),
   never dragging. A drawn line from bow to post (a `LineRenderer`, as the
   anchor's is).
4. **Untying:** a hand taking the line at the post (the aim ring on the
   post when a line is on it), or the coil's place at the bow, has the
   mooring rope in hand again and the boat free.
5. **Shared:** the host owns which post a boat is tied to (`NetBoat`: one
   more value, the post's index among the village's dock posts, or none);
   any of the crew can tie and untie (an RPC, as the anchor's work goes
   through the crew's hands).
6. **Saved** with the raft (`PauseMenu.Save`: the dock post's index).
7. **The scripted run:** a test scene: at the village (`SkipToVillage`), row to the
   dock head, tie up (by the test hooks: `TestLook` at a post, `TestTake`
   the mooring rope, let go), raise the sail in the wind there, wait 60 s: how far
   the raft is from the post.

## Done when

- The scripted run's new line: tied, the raft stays within its line's length plus
  half a metre of the post for 60 s with the sail up; untied, it leaves.
- Stepping from the tied raft to the dock and back works by walking off the
  edge and taking hold (check by script: aboard, then on the dock's boards
  at their height, then aboard again).
- `tools/net.sh`: the joiner ties the raft and the host's copy is held (a
  small test flag, or by eval in a session started by hand; say which).
- A save with the raft tied loads tied.
- A picture of the raft lying at the dock on its line in
  `docs/backlog/pictures/B03/`.

## Not in this task

- Tying to anything but the dock's posts (a palm, a rock, another boat).
- Fenders, chafe, lines that part in a blow. Two lines (bow and stern).

## Notes

- The wind blows onto the village's shore (Q3): a raft on one line at its
  bow will lie against the dock. That is fine. If it is driven under the
  boards or through a pile, the hull's collider and the dock's are not
  meeting: find out why before adding anything.
