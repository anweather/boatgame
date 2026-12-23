# #1461: wisps of fog drifting past

**The question:** would thicker and thinner wisps of fog drifting past at the wind's speed let a crew feel the boat
move and read the wind's way in a fog, where now a fog is an even grey that stands still round the boat?

**Verdict: don't, as asked.** It fails the issue's own test twice.

- **The wisps would not show in the grey.** The issue takes only the fog's thickness up and down. But thicker grey in
  front of grey is the same grey: the change is 0.0% from level to 15 degrees up, and 0.4% high overhead. It shows only
  on the near sea, by hiding it a little more or less.
- **They can't say whether the boat is moving.** Wisps go past at the wind less the boat's own way. So a raft running
  at 0.9 m/s before a 1.9 m/s wind sees just what a raft lying still in a 1.0 m/s wind sees. Worse, the wisps overtake
  her from astern, which looks like going backwards.
- **What they can show is the wind over the deck.** If the wisps also carry a shade of their own and are about 10 m
  across, not 20 to 60, they do read in the drawn frames. Lying still, their way is the wind's way. Under sail it is
  off by 14 to 40 degrees, except on a run.

That smaller thing (a way to read the wind in a fog, not a way to feel the boat move) could be an idea of its own. It
costs 12 or more noise lookups for every pixel in a fog, so it should wait behind #1460, which gives a crew a heading for
almost nothing.

## What was built

`core/Experiments/E1461/`, which only reads the core. Run (a little over a minute):
`dotnet run -c Release --project core/Experiments/E1461 -- docs/research/experiments/1461-wisps-drifting-past`

- **`WispsTrial.cs`:** a repeating noise fixed in the world and carried by the wind. It takes the fog's thickness up and
  down by at most a third with its average kept, and can shade the fog with it. Each view ray is summed through it in
  steps to where a shape is lost, by the game's own rule.
- **The wind and the boats:** the core's own wind in the fogs that come off the home dock. The raft and the ship are
  sailed by the core in the median of it. The raft's other courses use her fresh-wind ratios (#1143's table).
- **An eye that watches the wisps:** the one steady drift that best fits how the brightness changes between two
  moments, to check that the drift can be read off the picture at all.

## What was measured (`numbers.md`)

**What one view of the grey shows** (the spread in brightness inside a screen's view, 2 to 30 degrees up):

| patches | thickness alone, as asked | 12% shade | 25% shade | 40% shade |
|---|---|---|---|---|
| 40 m | 0.0% | 2.6% | 5.5% | 8.8% |
| 20 m | 0.0% | 2.6% | 5.4% | 8.6% |
| 10 m | 0.0% | 2.2% | 4.5% | 7.2% |

The 40 m patches score as high as the 10 m ones, but the pictures say otherwise. Where you see only 40 m, a 40 m patch is a
slow change of grey across the whole view, and only the small ones look like something drifting by:

![frames 3 seconds apart](sheet-wisps.png)

**What goes past each boat** in the fogs' median wind, 1.9 m/s:

| boat | her speed | wisps go past at | off the true wind's way |
|---|---|---|---|
| either boat lying still | 0 | 1.9 m/s | 0 degrees |
| raft running before it | 0.9 m/s | 1.0 m/s, from astern | 0 |
| raft across it | 0.9 m/s | 2.1 m/s | 25 |
| raft at 60 degrees to it | 0.6 m/s | 2.3 m/s | 14 |
| raft rowed straight into it | 2.5 m/s | 4.3 m/s | 0 |
| ship running before it | 1.2 m/s | 0.7 m/s, from astern | 0 |
| ship across it | 1.6 m/s | 2.5 m/s | 40 |

- The drift is quick enough to see (2 to 12 degrees a second, 20 m off), and with a shade it reads off the frames to within a degree.
- **For 20% of the fogs' time the wind is dead** (under 0.3 m/s). A boat lying still then sees nothing move, as today.
- What tells a crew she is moving is what stays put, and that is the water. The sea within 40 m is already drawn in a
  fog.

**Steps a ray needs** (25% shade): 6 steps are within 0.7% of the true sum for 40 m patches. The 10 m patches, the ones
that read, are still 2.8% off at 12 steps, which is visible banding, and 7.9% off at 8.

## What was not done

- No films: the frames are stills 3 seconds apart, drawn by the experiment and not by the game's shaders.
- Nobody played it, and no frame time was measured. Both need Unity.
- The wisps' shade is made up (an even share of brightness), not worked out from light in the fog.

## What it would cost, and what a Unity builder would do

Nothing to do for the question as asked.

If the curator wants the wind readable in a fog, it is M: about 10 m wisps with a 25 to 40% shade, behind a switch, with
#1460 done first. A builder would try a few soft drifting cards round the camera before marching a noise in every
shader. Then two films, lying still and running before a light wind, a play in which the player says which way the wind
blows, and the frame time in the fog.
