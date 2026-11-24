# B290. Lightning on the mast: St Elmo's fire crawls up the mastheads first, and a strike can split a mast (D23)

**Size:** M · **Milestone:** M4 · **Needs:** B289 · **From the design session, the user's answers of 2026-11-23**

## Goal

A chance moment on the boat (D23). In a storm cell with lightning (B108), the tallest mast near it can be struck.
The sign is St Elmo's fire: a blue glow crawling up the mastheads and a hum in the rigging, brighter the likelier.
A strike splits the mast and brings its sail down, and throws down anyone aloft; never sinks the boat.

## Build

1. Odds: about 1 in 6 a minute of glow for the tallest mast, more the higher and the nearer the cell's heart.
2. The glow and hum while it waits (at least 5 s), the strike's flash and crack at the mast when it lands.
3. A split mast: its sail can't be set until mended at the village; a sailor aloft is knocked down (B296).

## Done when

- In a great storm with sails set the glow comes and goes; the strike's rate over many runs near 1 in 6 a minute of glow.
- No strike without glow first; none outside a storm cell with lightning.
- A struck mast's sail down; the boat still sails on the others.
- `dotnet test core`; a clip of the glow and a strike.

## Not in this task

- Fire spreading on deck.

## The user (2026-11-24)

"Taking sail in lowers the odds": while the glow shows, a mast with its sail taken in is struck less often than one with it set, by one parameter; say the odds set and furled.
