# B309. The boat in water and weather merged and proved in Unity

**Size:** M · **Milestone:** M1 · **Needs:** B307 · **The curator, 2026-11-23, on the core builder's report**

## Goal

Six core branches wait, stacked: `task/B274-on-tip`, `task/B284-the-water-damps-the-roll`,
`task/B285-the-keel-makes-lift`, `task/B286-breaking-crests-come-aboard`, `task/B287-a-sea-anchor`,
`task/B288-which-boat-lives-in-which-sea` (top b7240daa). None is compiled in Unity. Every kept line that moved is in
`docs/backlog/pictures/<task>/kept-lines.txt`.

## Build

1. Merge the stack as a batch after B307's answers are built in the core; the scene rebuilt so the raft and canoes get
   their underwater strips.
2. The game's `Sea` reports breaking crests where its foam is, so crests come aboard in play as in the core.
3. The sea anchor in the hand: the cone bent on the anchor's line by the hand that works the stone, drawn, its line taut
   ahead.
4. The raft running with the swell on its quarter measured in Unity against its kept 1.01 m/s (the core now says 1.19):
   Unity's number decides whether the line moves, with the curator.

## Done when

- The batch's regression test; the scripted run's lines, each that moved listed before and after.
- The raft's quarter run in Unity, three takes, beside the kept answer.
- In play: a canoe beam-on in a strong sea takes water where the foam breaks (a film); the ship in a storm on her sea
  anchor lies head to sea (a film), for the user.
- The canoe's roll check at level 2.5 (B202) agrees with play again, or says why not.

## Not in this task

- Green water drawn on deck; where the cone is kept and how it is made.
