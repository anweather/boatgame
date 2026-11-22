# B255. A post at the dock's end that brings a raft

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **The user, 2026-11-22**

## Goal

The user: "Instead of having a button for a raft of my own, and the rafts on the pier, change that to a button or
a gong or something at the end of the dock that summons a new raft. If you get on that raft and there's no raft
there, someone can bring another one. So we have a way to make rafts at the dock in the village. Let's take that
system and expand it later: maybe I want to make my three-mast boat once I have unlocked it. Maybe the dock is
bigger because the boat wouldn't really fit there."

## Build

1. At the end of the village dock, a berth and a post with a small gong or bell (kit looks, D18), worked with a
   hand (D7). Struck while the berth is empty, a new raft comes alongside and ties to the berth's post. Struck
   while a raft is there, nothing (the bell sounds flat).
2. A raft untied and sailed off leaves the berth empty; anyone can strike for another. Each raft brought this way
   is its own boat, shared with every player, saved and loaded as rafts are now (B226).
3. This replaces the two rafts moored at the dock (B215) and the Debug page's "raft of your own" (B182, B249).
   If B246's flicker came from those, say so and close it with this.
4. Made to grow: what the berth can bring is a list (the raft now; the ship, B247, when it is had), and a bigger
   berth for a bigger boat later. Only the raft now.

## Done when

- A film: strike the bell, the raft comes and ties up, take it away, strike again, a second comes; a second player
  strikes too.
- Save and load with rafts brought this way, at the berth and away.
- The check layers the change touches; the two-player runs (moored mode replaced).
