# The lull before the rogue (#1521)

**The question:** if the sea's own long waves go low for the half-minute before a great storm's rogue peaks (the sea
robbed by the wave that is gathering), do the crew get a second sign besides the wall itself?

## What was built

Behind `-rogue-lull` (off: the sea as before, to the bit).

- `unity/Assets/Boat/Scripts/Sea/RogueLull.cs` (core): the lull, a pure function of the rogue's focus, way, rise
  distance, length and peak time, in + - * / and sqrt only. Over 40 to 28 s before the peak it comes on, full from 28 s
  to the peak, and goes over the 20 s after. It covers 1.5 lengths either side of the rogue's path (from where it rises
  to a length past its focus) and fades out by 3 lengths. It touches only waves within 45% of the rogue's length, down to
  0.5 of their height. `RogueLulls` keeps the lulls raised here, at most two drawn at once.
- `Meteor/Meteors.cs`: each great storm's rogue (and freak wave) raised adds its lull when the switch is on.
- `Sea/SeaWaves.cs`: each wave's share at a place (`Share`, `Shares`) is multiplied by the lull's share for its length,
  so the boats float on the lulled sea (Sample, SampleMany and the jobs' Pack all go through it).
- `Sea/Sea.cs`: steps the lulls on `GameClock.World` and hands them to the shader (`_SeaLull`, `_SeaLullCount`).
- `Sea/Shaders/SeaWaves.hlsl` (`SeaLull`), used in `SeaDisplace`, `SeaLongSlope`, `Sea.shader`'s `SwellSteep`, and
  `SeaFoam.compute`'s `FoldOf`: the whitecaps' breaking reads the same bands, so it drops with the lull (one line).
- Not done: the sea's sound (the issue's M half). The CPU's breaking water that comes aboard (`Breakers`) still reads
  the unlulled waves.

## What was measured (core tests, `core/Tests.Sea/RogueLullTests.cs`, 6 tests)

A great storm's sea (wind strength 5.5, Hs 10.2 m). Its rogue is 164 m long, rises 574 m upwind and peaks at the focus
72 s after it rises. The sea's height at the focus, root mean square:

| window                         | off    | on     |
|--------------------------------|--------|--------|
| 70 to 41 s before the peak     | 2.20 m | 2.20 m |
| 28 to 1 s before the peak      | 3.05 m | 1.70 m (0.56) |
| 21 to 25 s after               | 3.41 m | 3.41 m |

Second by second at the focus, the crests before the wall come down from about 3.3 to 4.3 m to 1.9 to 2.4 m (13 s
before the peak: 4.31 m off, 2.37 m on), then the wall stands 9.2 m. The full table is printed by
`AtTheFocusTheSeaGoesLowAndThenTheWallComes`. The tests also prove that the lull is there before the peak and gone 20 s
after, that it is local to the path, that it touches only the waves near the rogue's length, that off the sea is the
same to the bit (Sample, SampleMany, Share), and that the same rogue gives the same lull every time.

## How to see it

Films, a minute each, the rogue peaking 50 s in: `tools/views/near/e1521-rogue-lull-views.txt` (from the raft's deck
upwind and down the wind, and from 20 m over the sea). The frames at 10, 25, 38 and 50 s in are 40, 25, 12 and 0 s
before the peak. Stills would not show it: a view's still is taken in the frame the rogue is raised, before the sea
steps its lull.

    node tools/views/views.mjs tools/views/near/e1521-rogue-lull-views.txt <folder>/off
    node tools/views/views.mjs tools/views/near/e1521-rogue-lull-views.txt <folder>/on --game -rogue-lull

What to look for: is the lull plain to someone who isn't told? Does the raft's motion ease? Does it look like the
storm ending (it must not)?

**Verdict: pending the sheet.**
