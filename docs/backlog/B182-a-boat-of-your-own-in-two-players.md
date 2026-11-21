# B182. A boat of your own in a two-player game (from the debug panel)

**Size:** S · **Milestone:** M1 · **Needs:** nothing

## Goal

The user, 2026-11-20: "Can we also add separate boats for multiplayer? A debug menu is fine." Today the crew
shares one raft. For playtests (and B145, two players far apart), any player can get a raft of their own
beside them, so two players can sail apart. A debug shortcut, like the skip points, not a way to play yet.

## Build

1. On the debug panel (F2), a row any player can use: "a raft of my own". It lays a built raft, rigged and
   ready, on the sea beside that player (or at the nearest shore's water if they are ashore), and puts them
   aboard. Pressed again, it brings their own raft back to them; it never takes another player's.
2. Every machine sees every raft, each one floated and steered as the shared raft is now (whoever is aboard
   sails it), the same on every machine. Its weight, sail, tying up and washing up as any raft.
3. Kept in a save with its owner; a game with one player is unchanged.

## Done when

- Two players (`build.mjs`, `net.mjs`): each takes a raft of their own, they sail 1 km apart, then come back
  together; both machines' logs agree on both rafts within 1 m (the usual two-player measure).
- Pictures from each player's view, each seeing the other's raft.
- The quick scripted run unchanged (one player), or a moved hash explained.
- The check layers the change touches.

## Not in this task

Building a second raft by hand in the game, or who owns what in play: later, by the story. The one list of
boats (B171) is a separate refactor; if it lands first, use it.
