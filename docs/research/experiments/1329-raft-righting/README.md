# #1329: where the log raft stops coming back

**The question:** where does the log raft's righting lever vanish, from upright to upside down? Is she as steady
upside down once over? Would the crew's weight on the high side, or a wider raft, keep her from going over?

**Where it stands (2026-12-17): both parts done in the core.** Part 1 is the lever curves. Part 2 is the moment she
goes over in a real storm crossing: #1327's crossing in the core (`core/Experiments/E1327`, mode `1329`). The PC was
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

## The answer to part 2: when she goes over in a storm

`dotnet run -c Release --project core/Experiments/E1327 -- 1329` takes the greatest storm round home (size 0.98, 49
minutes overhead, wind level 5.9 in its heart). It lays the raft adrift and beam-on to the wind, sail furled, every
minute from a minute before the storm arrives to five minutes after it leaves: 51 starts for each crew, in today's sea
and in #1327's aged sea. Each start runs 5 minutes. A raft that goes over within 20 s of being laid has gone over from
the laying, not the sea, so she is laid again 10 s later, up to 4 times. Where all 4 went over at once, the row says
"over" at the moment she was laid with her heel 0 a second before. Those are left out below as the laying's fault.
Every row is in [crossing.md](crossing.md). The weather side is the side the wind comes from (the crew placed 1.05 m
out, on her outer logs).

| crew | over in today's sea (from the sea / at the laying) | past 60 deg | heel, median of the most | aged sea, over (sea / laying) |
|---|---|---|---|---|
| no crew | 0 / 0 of 51 | 5 | 40 deg | 1 / 0 |
| one on her middle | 0 / 2 | 10 | 47 deg | 0 / 1 |
| two on her middle | 0 / 1 | 9 | 43 deg | 0 / 1 |
| two on the weather side | 8 / 0 | 20 | 55 deg | 6 / 0 |
| two on the lee side | 4 / 19 | 35 | 72 deg | 5 / 15 |
| 3 m beam, two on her middle | 1 / 0 | 2 | 32 deg | 0 / 0 |
| 3.5 m beam, two on her middle | 0 / 0 | 0 | 31 deg | 0 / 0 |

**At the moment she goes over** (the 25 times the sea put her over, both seas):

- **Her heel a second before is 40 to 79 degrees in 19 of the 25.** She is already well over, past the 20 to 25
  degrees where her lever is greatest, and one wave takes her past 85, where part 1 says she is lost. She does not
  go from upright to over in one blow.
- **The wave under her is 0.9 to 15 m trough to crest, 4 to 11 m on most.** In 16 of the 25 she is above the sea's
  mean, up to 6.7 m: on or near the crest, where the water's orbit runs fastest toward the lee.
- **The crest is hardly breaking under her: 0 in 21 of the 25, and at most 0.21.** It is the wave's slope and orbit
  that roll her, not a crest breaking aboard. #1327 found the same with no crew: steepness and breaking are not what
  rolls her.
- **The sea is 1 in 10 to 1 in 44, 1 in 15 on the median:** no steeper than the storm's own middle.
- **Four went over a minute before the storm arrived,** on a wave of 0.9 to 1.6 m: two with the crew to leeward, one with
  them to weather, and the 3 m raft (below). With two crew on one edge she lists, and even a small sea puts her over.

**What it says:**

- **Crew sitting to one side is the danger, either side.** Two on her middle: none over from the sea in 51, in either
  sea. Two on her weather edge: 8 (6 in the aged sea). Two on her lee edge: 4 (5) from the sea, and she went over as she
  was laid 19 times in 51 (15 in the aged sea), so she is hardly afloat that way in a storm: their weight adds to every heel the sea gives
  her. Part 1's "on the high side" helps only while it is the high side: weight held on one edge lists her, and the
  sea rolls her both ways.
- **A wider raft is safer, and the 3.5 m one never went past 60 degrees.** With 3 m of beam her median greatest heel is
  32 degrees against 43, and 2 starts past 60 against 9. She went over once, a minute before the storm, from 4 degrees
  a second before on a 1.3 m sea, which looks like a fault of the run. 3.5 m: 0 over, 0 past 60.
- **More crew on her middle hardly changes her,** 40 to 47 degrees median with none, one or two: their weight is near
  her middle and low (0.55 m over her deck).

## What the crew could do with their bodies and hands

With the moves the game already has (move, look, jump, two hands; the things a hand holds), from what the runs show:

1. **Keep to her middle, low.** Two on her middle: never over from the sea. Kneeling adds 0.55 m to the weight's
   height; lying flat on her logs (0.14 m, `ICrew.High`) would lower it further and stiffen her. Lying down is what a
   crew on a real raft does in a storm.
2. **Move to the high side only while she is heeled, and back again.** Part 1: 0.15 m more lever with two on the
   high side. But the sea rolls her both ways in a few seconds, so weight left on one edge does harm (8 and 4 over). A
   crew would have to follow her roll, crossing a 2.5 m raft every half wave, about 4 to 6 s. In the game that is
   walking across her deck, which a player can do, but it is hard. Holding a lashing with one hand keeps them aboard
   while they move.
3. **Don't lie beam-on.** Every run here is the raft left beam-on. Stream the sea anchor from her bow (the hand on the
   anchor's line, `SeaAnchor`; the raft has none today, only the canoe, the longship and the ship), or keep her stern
   to the sea with the steering oar and run before it.
4. **Make her wider.** Lash a second raft or the spare spar alongside as an outrigger (lashing exists, `BoatLashing`):
   3 m of beam cut her big heels about four times, and 3.5 m took them away.
5. **Get her furled and her mast down before the storm's heart.** Not measured here (her sail was furled in every
   run), but #1327's runs and the B508 forced storm show the wind on a set sail adds to the heel.

## What is left

- The same in Unity once the PC is free: the scripted storm (B508, a forced 14 m sea, 1 in 10) is harsher than any
  storm disc gave here.
- A rule for the game, if wanted, is the curator's to decide: crew weight on one edge in a storm is the commonest way
  over, so a player sitting on her edge in a storm is the danger to warn about. The warning a player can learn to read
  is her list.
