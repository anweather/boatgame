# B02. Two players build the raft together

**Size:** M · **Milestone:** M1 · **Needs:** nothing

## Goal

Know that two players can carry parts to the frame at the same time, each
seeing what the other carries, and that the raft is made for both. Fix what
the test finds.

## Now

- Each loose part is its own body (`Land/Castaway.cs`: `Part`, `items`);
  the host keeps them (`Keeper`), and shares each one's place and state
  through `Net/NetWorld.cs` (`partPlace`, `partTurn`; state 0 lying, 1 laid,
  2 and up held by that client).
- A crew member takes a part with `TakeRpc`, lets it go with `DropRpc` or
  `LayRpc`. A held part is drawn by every machine in front of its holder
  (`Castaway.Carry`, from `NetSailor.Eyes` and `LookYaw`).
- **None of this has run between two machines.** `tools/net.sh <folder> 70
  local warp` starts two wrecked copies and jumps past the building.
- Test hooks that exist: `Sailor.TestLook(func)`, `TestClose(bool)`,
  `Strand(place, yaw)`; `Castaway.PartPlace(i)`, `PartCount`, `LogsPlaced`,
  `Done`, `Site`, `Camp`.

## Build

1. **A test mode `build`** for `tools/net.sh` (fourth argument, beside
   `pull` and `warp`), with flags `-net-test-build` on both copies
   (`Net/NetSession.cs`, where `-net-test-warp` is handled):
   - Both begin wrecked (no `-aboard`).
   - When the joiner has joined: **the joiner** walks by script to part 0,
     takes it, is stood at the frame and lets go (laid). **The host**, at the
     same time, takes part 1, drops it at the camp (not at the frame), takes
     it again and lays it. Then the host lays the rest with `Castaway.Lay`.
   - Each copy logs lines beginning `NET BUILD` at each step with what it
     sees: every part's state and place, `LogsPlaced`, `Done`.
2. **`tools/net.sh` prints**, for this mode: whether both copies agreed on
   every part's state at each step; how far apart the two had the same
   lying part (it should be under 0.3 m once it has stopped); whether the
   part the other player carried was within 1.5 m of that player on the
   watcher's machine while it was held; that both ended with `Done` and the
   raft afloat in the same place.
3. **Fix what it finds.** Likely places: a client's part snapping back for a
   moment after it is taken (`ShowPart`'s 1.5 s grace), two players taking
   the same part in the same moment (the host's `TakeBy` should refuse the
   second, and the loser's hand should come away empty), a part let go by a
   client falling from where the host thought it was.
4. **The carrier's arms:** a crew mate carrying a part should hold it
   (`NetSailor.Carrying` is already shared; `RobotBody.Pose` takes hand
   places). Put both hands under the part, as the owner's own body does
   (`Sailor`'s `Grip` for `Carrying`).

## Done when

- `tools/net.sh <folder> 90 local build` prints agreement at every step,
  both players, `Done` on both, and no exception in either log.
- The same with `online` in place of `local`.
- A deliberate race (both told to take part 2 in the same frame) ends with
  exactly one holder on both machines.
- `tools/net.sh <folder> 30` and `... 70 local warp` still pass.

## Not in this task

- Saving in the middle of a session (B16).
- Any change to how parts are carried when alone.

## Notes

- A gamepad left plugged in moves the scripted player: use `TestLook`, which
  zeroes other input.
- The film option (`-net-film <folder>`) writes a few small frames from each
  copy: one frame of the host watching the joiner carry a log is worth
  keeping in `docs/backlog/pictures/B02/`.
