# B226. A raft tied up when saved loads tied

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by B215**

## Goal

A raft's mooring line to a dock post is not saved: a raft tied up when saved loads untied, and drifts.

## Done when

- Saved tied at the dock, loaded: still tied, and still there after a minute; the save's version raised.
- The check layers the change touches.
