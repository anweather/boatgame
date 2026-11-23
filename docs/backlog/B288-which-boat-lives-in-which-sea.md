# B288. Which boat lives in which sea: one table of every boat in every sea, held by a test (the user's order: last)

**Size:** S · **Milestone:** M1 · **Needs:** B287 · **From the design session, the user's answers of 2026-11-23**

## Goal

The boats' promise to the player: the canoe is for fair weather, the ship lives through a storm handled well and
dies in one handled badly. One table, every boat (raft, canoe, ship) in every sea (fresh, strong, gale, great
storm), beam-on and head to sea, sails down, bailing, ports shut, the sea anchor out where it has one. A change to
the water that moves a cell shows at once. Study: `docs/studies/boat-in-water-and-weather.md`, 5.

## Build

1. In the core, with `QuickRun`: the design session's `Weather` scenario (`research_notes/sea-core/Sea.Runner/
   Scenarios.cs`) for each boat and sea, three minutes each: lived, filled or capsized, and when; largest roll;
   water aboard.
2. The table written to `docs/backlog/pictures/B288/` and into the study.
3. A test holding each cell.

## Done when

- The table, every cell measured.
- The raft never fills; the canoe is lost beam-on in a strong sea; the ship lives a great storm head to sea with the sea anchor out and sails down.
- A test that fails when any cell changes.
- `dotnet test core` within its time.

## Not in this task

- Sailing under canvas in a storm (B277's).
