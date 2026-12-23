# #1271: the roost going up as one flock

**Verdict: take it, but make the flock in the plan, not in the bodies.** A roost that goes up as one flock reads at once,
where today's cloud is birds flying every way. Two ways give that look:

- **Each bird steering by its nearest seven** (the issue's way). It works, but a player who comes near a few seconds after
  another sees the flock 32 m from where the other sees it (100 m at the worst) and flying another way.
- **One lap for the whole roost, in the plan.** Aligned as well or better, it costs nothing, two players see the same
  flock (0.7 m apart on average), and it keeps out of the hill. This one is in the game behind `-alarm-flock`, off by default.

The Mac's films are still to come: whether white birds a few pixels wide read from a deck is the game's light to tell.

## The question

When the hawk stoops, the roost's birds go up in alarm: the sign that a hawk is there. Today each bird circles on a ring
of its own, half one way and half the other. Would each bird matching its seven nearest, as starlings do
(`docs/research/videos/notes/life-2026-12-16-cavagna-seventh-starling.md`), read as a real flock: together through the
attack, a turn running across it from the birds the hawk comes at?

Two limits: under 0.1 ms a frame for 60 birds in the core's timing, and the same for two players or safe not to be.

## What was built

`core/Experiments/E1271/`, a console program outside Unity: the game's own plan (`Colony`) for a real roost, and bodies
that fly after it, copied from `Birds.Fly` with the hawk's chase and its catch.

    dotnet run -c Release --project core/Experiments/E1271 -- <folder> [cost|facts|table|play|players|ground|filming|pictures|film]

The roost is on seed 1's high island 5.9 km west of home: 54 terns and one hawk, asked for as 40 birds and as 60, all at
home when the hawk comes, 16 stoops each. The ways flown:

- **today:** a ring a bird;
- **one way round:** the same rings, all turned the same way (the cheapest try);
- **nearest seven** (`FlockTrial.cs`), in four rounds:
  1. the issue's three terms: keep apart from the nearest seven, match their heading and speed, a weak pull to the bird's
     own point on its ring;
  2. pulled to the roost instead of its own ring;
  3. held to the flock's own middle too, and frightened only within 25 m of the hawk (40 m today);
  4. leaving away from the coming hawk, and flying nearly level;
- **one lap** (the game's `AlarmFlock`): the whole roost lifts as it sat, goes off sideways on the side away from the
  hawk, round one circle of 24 m over the island's seaward side and back, each bird keeping its place among the others.
  They leave together, and the turn starts with the birds on the hawk's side. The bodies fly as today.

## What was measured

40 birds. **Aligned** is 1 when all fly one way. **Alone** is birds more than 15 m from any other (mean, worst).

| way | aligned: rising | at the top | settling | alone | groups | size at the top | in the ground | a turn crosses it at | catches in 16 stoops |
|---|---|---|---|---|---|---|---|---|---|
| today | 0.55 | **0.18** | 0.19 | 1.8, 7 | 3.9 | 65 x 24 m | 1.0 | none shared | 6 |
| one way round | 0.55 | 0.17 | 0.20 | 2.1, 7 | 4.1 | 65 x 25 m | 0.9 | none shared | 2 |
| seven, round 1 | 0.69 | 0.71 | 0.75 | 1.5, 7 | 3.7 | 75 x 24 m | 2.7 | none shared | 3 |
| seven, round 2 | 0.77 | 0.90 | 0.85 | 0.1, 1 | 1.4 | 52 x 24 m | 2.1 | none shared | 0 |
| seven, round 3 | 0.79 | 0.87 | 0.88 | 0.0, 1 | 1.1 | 24 x 26 m | 2.2 | none shared | 1 |
| seven, round 4 | 0.80 | **0.95** | 0.95 | 0, 0 | 1.0 | 23 x 8 m | 1.0 | 25 m/s | 1 |
| **one lap** | **1.00** | **0.98** | 0.98 | 0, 0 | 1.0 | 34 x 9 m | 0 | 38 m/s | 2 |

- **60 birds:** today 0.15 at the top, the seven 0.89 (a turn crosses at 17 m/s), the lap 0.98 (38 m/s). On the lap 4 to
  8 of the 60 are within a wingspan of another (today up to 4): their spots on the roost are that close.
- **A turn** is measured by each bird's own delay behind the flock's heading, as real flocks were: starlings pass a turn
  at 20 to 40 m/s (Attanasi and others, 2014, https://pmc.ncbi.nlm.nih.gov/articles/PMC4173114).
- **In play** (the day running, the 47 stoops in 20 days that find 10 birds or more), many are still flying home, strung out
  over 200 m. Of the birds within 100 m of the roost, aligned at the top: today 0.31, the seven 0.94, the lap 0.89.

**Two players.** One alarm flown on two machines, the second one's birds coming near 3 s into the stoop:

| way | the same bird, mean (worst) | the flock's middle | its heading | uneven frames alone |
|---|---|---|---|---|
| today | 1.4 m (4.4) | 0.6 m | 11 degrees | 0.1 m |
| nearest seven | **32 m (100)** | 31 m | 52 degrees | 1.0 m |
| one lap | 0.7 m (4.2) | 0.5 m | 1 degree | 0.1 m |

Today's birds: where each should be comes from the seed and the clock, so it is the same on every machine. The bodies are
each machine's own, and safe not to be the same: only the drawing and the debug readout read them.

**Cost** of a frame of 60 birds up (ms of the process's own time on the Mac, .NET 8, the best of six runs, the machine busy with
other work, its load 8 to 27; every way timed in turn in each run):

| | the plan | the steering | whole |
|---|---|---|---|
| today | 0.003 | 0.002 (5 of its colony each) | **0.005** |
| each bird against every other (before B489) | 0.003 | 0.007 | 0.010 |
| nearest seven, found by a grid | 0.003 | 0.018 (0.020 without the grid) | **0.020** to 0.025 |
| one lap | 0.003 | 0.002 | **0.004** to 0.005 |

All are under 0.1 ms here. Unity's birds cost far more than the core's (B489's bench: 0.20 ms for at most the forest
island's 150), so there the seven could well pass the limit. That is an estimate, not a measurement.

**The ground**, at the 53 hunted roosts near home in seeds 1 to 12: today's rings put a bird's place under the ground at 41
of them (37 m at the worst), the lap at none.

### Pictures

`alarm-film.mp4`: 21 s, today, the nearest seven and the one lap side by side, from above, from the side and as from a deck
240 m off. Each arrow's colour is the way that bird flies; the hawk is red; the hill is the island's own.

From above, 3.5 s to 15 s into the stoop:

![from above: today every colour at once, the nearest seven and the one lap one colour each](from-above.png)

From the side, and as from a deck (the birds at their real size on a 1080-line screen; drawn here, not the game's light):

![from the side and from a deck](from-the-side-and-a-deck.png)

`numbers.txt` has everything the program said.

## What it shows

- **Today's cloud has no flock in it.** A bird's heading has nothing to do with its seven nearest's (0.01), and up to 7 of
  40 are alone.
- **Turning all the rings one way makes a wheel, not a flock:** each bird agrees with its neighbours (0.81), but the cloud
  is as wide and goes nowhere.
- **The issue's three terms are not enough.** With the pull to its own ring point the flock tears in four, since half the
  points go each way. It takes round 3's hold to the flock's middle to stay one.
- **The nearest seven do one thing the lap does not:** they answer the hawk itself. Its fright near them turns 55% of the
  birds, 17% of those never in its reach, so the turn is passed on. On the lap the hawk's own fright turns 4%: the
  flock goes where the seed says, whatever the hawk does.
- **The lap has the cries with it.** `Sound/WorldSound` asks the plan where a bird is, so a flock made in the bodies would
  leave its cries over the roost.
- **It is smaller to see than today's cloud:** 34 m wide against 65 m, and about five times as dense.

## #1261, the birds' cost

Nothing for this grid to mend. The fault it names, each bird checking every other, was already gone: since c1da31098 (B489,
2026-12-20) a bird keeps apart from at most five of its colony. A grid costs more than those five checks. And it could not
be done to the bit: keeping apart from the nearest instead of the five would change every bird's flight.

## In the game

`-alarm-flock`, off by default (`unity/Assets/Boat/Scripts/Life/AlarmFlock.cs`, plain C#, asked by `Colony`; `Birds` is not
touched).

- Off, each bird is where it was: 6.5 million places asked of develop's `Colony` and of this one, 108,895 of them in alarm, not one
  bit different.
- Tests: `core/Tests.Life/AlarmFlockTests.cs` (10).
- **Films:** `tools/views/near/e1271-alarm-flock-views.txt`, four eyes (a deck at 260 m, the same narrowed, a deck at 700 m,
  the beach), its two commands at its top. The hawk stoops there each time the clock is a whole number of 82.5442 s; the
  views hold the clock 3 s before the 30th, at 17.2 h, when 35 of the 54 terns go up. The program's `filming` part reads that very
  file and checks that each picture holds the birds and the hawk.

## What is not known

- Not compiled in Unity, timed there or seen in a build. The motion was judged from the frames and the numbers.
- On the lap a bird keeps its place in the flock all the way. If the films show that as stiff, stirring the places is the
  next try.

## The real task

1. The Mac films it, off and on, and the user judges.
2. If yes: the switch goes on by default and its tidy-up (#1550) takes out the rings and their coin, and re-takes the sums
   `ColonySharedSumsTests` keeps.

Two things found on the way matter more to the sign than the flock does:

- **On the grown home island the hawk never reaches its roost.** It circles a 306 m summit, so its stoop starts 546 m off; its
  plan crosses that in 4.5 s (207 m/s) and its body, at 36 m/s, gets no nearer than about 300 m. The terns go up for a hawk
  that isn't there.
- **Most stoops find an empty roost.** On the home island 5.3 stoops a day, 1.3 with any bird to frighten (9 of them, in the
  middle case); on the island used here 5.6 and 2.6 (27). None before about 13:00, when all are out fishing.
