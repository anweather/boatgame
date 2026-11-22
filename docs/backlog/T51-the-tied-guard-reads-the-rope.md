# T51. The tied guard checks the rope's reach, not one moment

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the PC's guard runs**

## Goal

The tied guard reads where the raft is at one moment against 1.5 m, but the raft swings on its 3 m rope: runs gave
0.96 to 1.89 m, failing at random.

## Build

1. Pass when the raft stays within its rope's reach of its post for the whole check, and is still tied.

## Done when

- Ten runs in a row passing; a raft cut loose on purpose failing it.
