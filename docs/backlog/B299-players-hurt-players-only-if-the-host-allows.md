# B299. Players can hurt players only when the host turns it on (off by default) (D24)

**Size:** S · **Milestone:** M4 · **Needs:** B294 · **From the design session, the user's answers of 2026-11-23**

## Goal

The user (2026-11-23): players hurting other players is off unless the host turns it on. Off, a swing or a ram
that meets a player's body pushes it but never harms or knocks down; on, it acts as on anyone.

## Build

1. A host setting, off by default, shared to every machine with the rest of the host's settings.
2. Off: harm to a player from a player's hand, weapon or boat is none; pushes still act.
3. On: as on anyone (B294, B295, B296).

## Done when

- Off: a player's strike on another player knocks nobody down; on: it does.
- The setting the same on every machine; a joiner gets it.
- The two-player test the change touches.

## Not in this task

- Teams or flags.
