# #1329: where the log raft stops coming back

**The question:** where does the log raft's righting lever vanish, from upright to upside down? Is she as steady
upside down once over? Would the crew's weight on the high side, or a wider raft, keep her from going over?

**Where it stands (2026-12-17): the lever curves are in, the storm's moment is not.** Part 1 (the curves) runs in the
core and is done. Part 2 (at the moment she goes over in a storm crossing, the crest's height and how hard it breaks,
her heel a second before, the crew's place) needs #1327's storm crossing in the core, which is not built. The PC was
lent, so neither came from Unity.

## The answer to part 1

`core/Tests.Boats/RaftRightingTests.cs` holds her in still water at each heel, 0 to 180 degrees in 5 degree steps, at
the height where the water carries her and her crew. It reads the water's turning push (`HullWater.TorqueByKind[0]`)
about their joined weight's middle and divides it by that weight: her lever, in metres (`dotnet test core/Tests.Boats
--filter RaftRightingTests`, the curves in its output).

| | greatest lever | at | vanishes at | at 170 degrees (minus: goes on over) |
|---|---|---|---|---|
| no crew (820 kg) | 0.76 m | 25 deg | 90 deg | -0.66 m |
| one kneeling on her middle | 0.72 m | 20 deg | 86 deg | -0.65 m |
| two kneeling on her middle | 0.69 m | 20 deg | 82 deg | -0.63 m |
| two on the high side | 0.84 m | 20 deg | 83 deg | -0.79 m |
| 3 m beam, two on her middle (1025 kg) | 0.93 m | 20 deg | 85 deg | -0.87 m |
| 3.5 m beam, two on her middle (1196 kg) | 1.12 m | 20 deg | 86 deg | -1.07 m |

- **She is very stiff up to 20 degrees, and lost past about 85.** Her lever is greatest at 20 to 25 degrees and
  vanishes at 82 to 90 degrees whatever her beam or crew: a flat box only 0.4 m deep has no reserve past standing on
  her edge.
- **Upside down she is as steady as upright.** The curve past 90 degrees is the mirror of the one before it: once
  over she stays over, as the issue guessed of a box with its weight at half its depth.
- **The crew on the high side helps a little:** 0.15 m more lever, the greatest from 0.69 to 0.84 m. But it does not
  move the angle where she is lost.
- **A wider raft makes her stiffer, but she is lost at the same angle.** 3 m of beam gives 35% more lever, 3.5 m 63%,
  yet the lever still vanishes at about 85 degrees.

So nothing about her beam or crew changes the angle past which she is lost: a crest that throws her past about 85
degrees puts her over. A wider raft or the crew's weight only raises how hard a crest must hit to get her there.
Whether the scripted storm's crests do that is part 2's question, and #1327's (the storm sea's steepness). The B508
report has the storm sea: 14 m trough to crest, 133 m long, 1.8% of the surface breaking, the same before and after W30.

## What is left

- Part 2: at the moment she goes over in a storm crossing, the crest and its breaking at her weather edge, her heel a
  second before and the crew's place; again at 3 and 3.5 m of beam and with the crew to weather. This needs #1327's
  crossing in the core, or the Editor's scripted run.
- If a change is wanted: no beam keeps a box upright past 85 degrees. A raft that comes back from further over needs
  her weight low against buoyancy high (a deeper, narrower log bundle with a load on top would not do it), or her
  crew must keep her from being caught beam-on: run before a storm.
