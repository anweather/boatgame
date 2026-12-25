# A sand bank that stripes the water, and spires standing in the sea (#1760)

The page is on `pages/bank-and-spires`: 1 to 7 the views (raft, ship, 40 m up, 250 m up, the spires' feet, the arch, 1.5 km off), T light, H tide, E steps off onto sand and back, W A S D sails, walks or flies. Made by `core/Experiments/E1760`; drawn on a software renderer, not in Unity. Nothing in the game changed. Pictures 1 to 7 are the views at noon and high water, 8 high beside low water, 9 a low sun beside an overcast sky, 10 the two ways to build a spire (the first round), 11 the worn spires in a low sun and under an overcast sky. 5, 6 and 7 stand beside the first round's, `-before`; the spires in 9 are the first round's.

**The stripes are the bed's.** The water has one set of sums, the game's own (`ShallowSeen`, `SeaBlue.hlsl`), and no colour of its own by place: 1 to 3 m of sand is mint, to 8 m turquoise, a channel blue, past the edge deep blue. Dark bands are seagrass in the troughs and coral heads. Ridges wander, split and join. Two things are the page's own: the sand's colour, a warm white, and the small waves, foam and light on the bed.

| The bank, seed 1 | |
|---|---|
| Size | 3.4 km2, some 2.8 by 1.5 km |
| Depth at middle water | under 1 m 5%, 1 to 3 m 32%, 3 to 8 m 58%, deeper 5%; bars dry at low water (tide 0.5 m up and down), none at high |
| A raft (draws 0.09 m, 0.3 m kept under it) gets to | 96% of it at low water, all at high |
| The ship (draws 2.2 m, the same) gets to | 59% at low, 83% at high; the great channel takes it right through, its middle 7 m deep or more at low water; so by test on seeds 1 to 3, 4.7 m or more |
| The bed's height map | 1025 x 1025, every 4 m: 2.1 MB; with grass and coral every 2 m, 8.4 MB more; 5 s to make on four cores |

| The spires | |
|---|---|
| Eleven, 15 to 81 m | 360,000 triangles near, 73,000 past 130 m, 32,000 past 520 m (first round 396,000, 78,000, 34,000); 13.6 MB of corners for all three (15.7) |
| Time to make | the whole page's data about a minute against 26 s: a spire is asked more sums at each place, and searched for stone that hangs |
| In a view at their feet | 276,000 with the fallen stones, 58,000 more for shadows, 118,000 of scrub (first round 299,000, 61,000, 150,000); drawn twice, once for the water to look through |
| Time | about 0.1 to 0.4 s of a 2 s frame here; nearly all the rest is water and bed. No graphics card has timed it |

**The second round: worn, not laid like bricks.** A spire is one mass now, no longer a pile of blocks (`Spire.cs`): a leaning pillar of six to eight tall faces, grooves run down it, edges dulled. The breaks are laid in it. One set of beds goes through the whole field (`Strata.cs`), tilted 8.5 degrees one way, half a metre to 16 m thick, showing here and fading there. A few great slabs have fallen from each spire, with small breakage at their edges (`Fall.cs`); only the fresh ones are crisp. The foot is cut back deeper and smooth, black, with weed to the high water line. Stone that would hang by a thin neck is taken off, and a test holds it: no piece over 2 m3 by less than 0.4 m.

**First round: broken cliff rock won over the one good rock** (picture 10): stacked, the good rock reads as a heap of great blocks and cannot make the arch; broken, a spire has level beds, ledges, fallen blocks and an undercut foot. The good rocks lie as the fallen stones.

**Beside what is known of the real places** (from knowledge, no photograph was opened): Exuma's banks have the same sinuous white bars, dark grass between and blue tidal channels; ours is more even in the width of its ridges. Lan Ha's and Raja Ampat's pillars are rounder, greener and more fluted; ours are still barer, but fluted and rounded since the second round.

**To know when judging**

- From a raft's deck the stripes are faint: at 2 m over the water one sees near mint, then sky. They show from about 40 m up. As a warning the raft's crew reads near water; a ship's crew would need the masthead.
- Shallows are vivid, more cyan than mint past 1.5 m. That is the game's own sum (its added glow over pale sand); I left it alone.
- At noon the spires' shaded sides are dark, and reflections have hard edges. The moss and foot rules of #1759 are not on the spires: by the salt there is no moss.
- The game has no tide; high and low water are the page's.
- One sails through a spire's overhang, not through its foot. Forms change without a fade.

Again: `e1760 tell <folder>`, then `make.mjs`, `see.mjs --time`, `windows.mjs` (each file's first line says how).
