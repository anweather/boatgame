# B114. Islands bend the swell: a lee behind, crossing seas beside

**Size:** M · **Milestone:** M1 · **Needs:** H02

## Goal

The user, 2026-11-18: keep the waves realistic. Real swell is raised by distant storms and steady winds over
long open water; the long waves outrun the short and travel thousands of kilometres, smooth and regular.
Islands bend it, and Pacific navigators read that to sense land beyond sight (the Marshall Islands' stick
charts). Ours today: one swell from one quarter (H02, `SeaWaves.FarSwell`). This: near an island the swell wraps round it, so a crew can feel land before they see it (D16).

## Build

1. Downswell of an island, a lee where the swell is much lower, reaching a few kilometres; to either side
   the swell bent round the island crossing the open swell, a lumpy crossing pattern; the effect fading
   with distance (by island size), in the sums the core builds (the plan in plain C#, the drawing in Unity).
2. The raft feels it (its motion changes as it enters the lee or the crossing seas) and the sea shows it.

## Done when

- A core table: the swell's height and the crossing's strength on lines out from the home island in four
  ways, to 8 km; pictures from the raft in the lee, in the crossing seas, and in the open.
- Frame rate on the sea and island views (the 7% rule); the check layers the change touches.
