# #1327: does the raft go over on a young storm's steep sea, and would a sea that lengthens as it ages help?

**Dropped (2026-12-22): the code is not in the game.** It stays on the branch `chore/E1327-storm-sea-age`, pushed: `SeaAges.cs` behind `-sea-ages` with its tests. The files named below are that branch's.


**The question:** a storm disc crossing a place: is its sea steepest at its young edge, does the steep sea roll the
raft, and would a storm sea whose main waves lengthen as the sea ages (tall and steep at the edge, longer and easier in
its heart) leave her riding out the heart and in danger only at the edge, which a crew can see coming?

**Verdict: drop the aging sea; the steepness is not what rolls her.** In a real storm disc crossing, today's sea is
only a little steeper at the storm's young edge than in its heart (1 in 12 against 1 in 15), and at the edge it is
still small (5 to 9 m trough to crest), so the raft rides it with ease. Adrift beam-on with nobody aboard she never
went over in today's storm sea (37 rafts laid two minutes apart through the greatest storm, 22 through a middling
one). With the aging sea switched on the heart's waves grow to 190 m long and 1 in 21 against 148 m and 1 in 15, and
the crests past a breaking slope fall from 0.65% to 0.15% of the sea, but she went over once in it, in the heart,
never at the edge. The danger does not move to the edge; the longer waves of the aged sea are no
kinder to her. What rolls her, when anything does, is one wave in the storm's heart catching her already heeled
about 45 degrees and throwing her past 90 within a second, not the sea's steepness as a whole. The scripted run's forced storm (14 m trough to crest, 1 in 10,
B508) is a harsher sea than any real storm disc gave here (at most 9 to 14 m in the heart, 1 in 15 on the average).
#1329's part 2 (`../1329-raft-righting/README.md`) takes the crew aboard and the moment she goes over.

## What was built

- `unity/Assets/Boat/Scripts/Sea/SeaAges.cs`, behind `-sea-ages` (a row in `World/CommandLine.cs`'s table), off by
  default and every path today's to the bit (`core/Tests.Sea/SeaAgesTests.cs`, which also holds a held wind growing
  its main waves past half as long again at the same height, and a rising wind leaving them young).
  - In `SeaWaves.Remembered` each past moment of the sea's memory gets an age: how long the wind before it had been
    within half a level of its own, over the memory's span (`SeaWaves.Lags`, 520 s).
  - The wind sea's peak length goes from today's (`SeaLength`, by the wind alone) at age 0 to a grown sea's at age 1:
    its height one fortieth of its length (`GrownSteepness`), at most 300 m (`GrownMost`, the bank's longest waves).
    The height is unchanged.
- `core/Experiments/E1327`: the storms round home (`find`), then for the greatest and a middling storm that lie
  longest over a place 25 to 50 km out between the first and third world days, the place's wind and sea as the core's
  crossing reads them (`CrossingSea`: the wind felt there and the sea its last minutes' wind raised), every 15 s from
  15 minutes before the storm to 15 after:
  - the sea's height trough to crest, length and steepness along the wind over three 600 m lines through the place
    (as the B508 SEA lines);
  - the share of those lines steeper than 0.45, a crest at 1 in 7 ("breaking"), and the share where the surface folds
    (`Breakers`, the foam's measure, "folding");
  - and the log raft adrift beam-on to the wind, nobody aboard, laid every 2 minutes for 5 minutes each (`CoreBoat` on
    the crossing's sea, the breaking crests at the wind's strength): her greatest heel, and whether and when she goes
    over (past 90 degrees), the wave under her then and her heel a second before. One that goes over within 20 s of
    being laid (laid onto a wave's face, a fault of the laying, not the sea) is laid again 10 s later; one was.
  - `picture` draws the sea at the place from above, 600 m square, today's beside the aged, 3 and 25 minutes into the
    greatest storm (`young-and-grown.png`).

`dotnet run -c Release --project core/Experiments/E1327 -- 1327` (about 17 minutes on 4 threads; no Unity).

## The answer

The storm discs are sharp-edged: the wind goes from level 0.7 to 5.9 within a minute of the edge arriving, and the sea
takes about 5 minutes to build to the cap (`SeaWaves.MostGrown`, 10 m significant height) as the short waves come
first and the long ones after.

| greatest storm (size 0.98, 49 min overhead) | young edge, 1 to 5 min in | heart, 8 to 33 min in |
|---|---|---|
| trough to crest along 600 m, today / aged | 8.6 / 8.3 m | 9.8 / 9.8 m |
| main waves' length, today / aged | 106 / 119 m | 148 / 193 m |
| steepness, today / aged | 1 in 12 / 1 in 14 | 1 in 15 / 1 in 21 |
| past a breaking slope, today / aged | 0.2 / 0.1% | 0.65 / 0.15% |
| folding (the foam), today / aged | 4.6 / 4.7% | 4.8 / 4.7% |
| the raft gone over, today / aged | 0 / 0 of 3 | 0 / 1 of 13 |

The middling storm (size 0.72, 21 min overhead) is the same shape smaller: 4 to 6 m, 1 in 13 at the edge and 1 in 15
to 20 within it, and no raft went over in either sea. Before the storm and after it, under level 2 or less, both seas
are 2 to 4 m and 1 in 30 or flatter.

- **Steepest at the young edge: only just.** Today's sea is 1 in 10 to 14 in the first minutes, 1 in 13 to 16 through
  the heart: our wind sea's length is set by the wind alone, and the long bands' memory lags the height by only a few
  minutes, so the young sea and the grown one differ little.
- **The aged sea is longer and breaks less, not lower.** Its main waves grow past 200 m within 10 minutes in the
  heart and its slope passes 1 in 7 a quarter as often; but the surface folds (the foam's measure, and what pours
  aboard) about as much, since the short waves riding on the long ones still fold, and trough to crest stays the same.
- **She goes over in the heart, not at the edge.** The once in the aged sea, 2.4 minutes after she was laid 21 minutes
  into the storm, she was heeled 42 degrees and thrown past 90 within a second by a wave 4.8 m trough to crest, 1.1 m
  above the mean, with no breaking crest under her. Three rafts in each sea passed 60 degrees and came back. Past about
  85 degrees she is lost and upside down she is as steady as upright (#1329 part 1), so one such throw is the end.
- **The scripted run's forced storm is harsher than a real disc.** B508 measured 14 m trough to crest and 1 in 10 in
  the forced storm, held at its strongest from the first second; the real discs gave 9 to 10 m and 1 in 15 at the
  same wind. A raft that goes over in the scripted run's storm leg says more about that held sea than about the storms
  a crew meets.

One capsize in 37 against none is too few to call the aged sea worse (#1329 part 2 lays them every minute with crews
aboard), but it is enough to say the aged sea does not make the heart safe, and moves no danger to the edge.

## If a change is wanted

Not this one. The young sea is not the danger; the danger is the big single waves of the storm's heart, and a crew can
already see the storm coming and choose not to be in its heart beam-on. If the scripted run's storm leg should show
the storms a crew meets, its forced storm could be a disc crossing in place of a held storm, and its sea would be
about a third lower.

Numbers: `numbers.md`. Picture: `young-and-grown.png` (above today, below aged; 3 minutes into the greatest storm on
top, 25 below; light and dark the slope along the wind, white where the surface folds).
