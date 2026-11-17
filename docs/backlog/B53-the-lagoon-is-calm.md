# B53. The lagoon is calm

**Size:** M · **Milestone:** M1 · **Needs:** B06 (surf that is real waves)

## Goal

A reef round a lagoon breaks the open sea's waves: inside it the water is
flat or nearly so, which is why a village sits behind one and why a crew
runs for a gap in a storm. Today (B06's log) the breaking waves are held
down behind a reef, but the open sea's own waves run on inside the lagoon
as high as outside, and the raft at the dock rocks as it would at sea.

## Now

- The sea is one function (`SeaWaves`, D3, D12): a wave set whose heights
  follow the wind. Surf (B06) adds what each place's depth and its way to
  the shore do to it; the islands' worker threads already work out, for
  each point in the water, how long a wave takes to the shore, how shallow
  it gets on the way in from the open sea, and which way the shore lies.
- The drawn surface and the floated-on one must stay the same function
  (`tools/surf.mjs`, B06: 1 cm at worst).

## Build

1. Behind a reef that is above or near the surface, the open sea's waves
   are cut down by how much reef they cross on the way in: in the home
   island's lagoon, to about a fifth of their height outside (a setting).
   Through a gap the waves come in more, fanning and fading inside it.
2. The wind still makes its own small chop on the lagoon, by the wind's
   speed and the fetch across the lagoon; the small waves (`SmallWaves`)
   are unchanged.
3. The same function for the graphics card and the boats, on the shared
   clock; nothing random (D2).
4. An atoll's lagoon and a cay's shallow flat are calmed the same way;
   an islet, which has no reef, is not.

## Done when

- `tools/surf.mjs` (or the new check): at a 1 m and a 3 m sea outside, the
  significant height at five points across the home lagoon, at the dock,
  in the gap and 200 m outside the reef (a table). In the lagoon away from
  the gap: under a quarter of outside. At the dock: under a quarter. In
  the gap: between a quarter and the full height.
- The drawn and the sampled surfaces still agree to 1 cm at worst at the
  twenty surf points and at the five lagoon points.
- A raft tied at the dock in a 3 m sea outside: its greatest tilt and heave
  over 10 minutes before and after (numbers), smaller after.
- Pictures for the user in `docs/backlog/pictures/B53/`: the lagoon from
  the dock and from the reef, at a 3 m sea, before and after.
- The first trip's lines in the scripted run, said line by line; the
  always-checks; frame rate (the curator's 7% rule); lint clean.

## Not in this task

- Currents through the gap, the tide over the reef.
- Whether the first trip should cross the reef (B54, the user's question).
