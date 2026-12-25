# #1459: a sea fog with a top

**The question:** would a sea fog with a top (thick on the water, gone about 100 m up) let a crew who climb the mast
or a hill see out over it, where now the fog is as thick at any height?

**Verdict: don't, at 100 m. A top at about 12 to 20 m does what the question wants, and that needs Unity to tell.**

- **At 100 m a crew has nothing to climb.** The home island's hill is 21 to 28 m high and the ship's crow's nest 15 m.
  From both you would still lose a shape at 40 m, as today. Only 5% of the made islands stand over 100 m, and from a
  random point at sea the nearest is 22 km off: two and a half hours' rowing in a fog that lasts 3 to 10 minutes.
- **The raft gains nothing from any top.** She has no mast to climb, and from her deck the picture is the same to the
  pixel, whatever the top.
- **At 12 m the climb is real.** The home hill (a walk of about 2 minutes), the ship's crow's nest and 80% of the
  islands come out into a clear sky, with other islands standing out of the white. At 20 m the home hill and 56% of the
  islands do, but not the crow's nest.

Whether to have it is also a choice about play. With a 12 m top, a ship's crew can always look out over a fog and a
raft's crew never can.

## What was built

`core/Experiments/E1459/`, which only reads the core. Run (about a minute):
`dotnet run -c Release --project core/Experiments/E1459 -- docs/research/experiments/1459-fog-with-a-top`

- **`FogTopTrial.cs`:** the fog is as thick as today's up to two thirds of its top, then falls smoothly to nothing at
  the top. How much fog lies along a line comes from a closed form of the two heights, optionally cut to the bank's
  round edge on the water. A shape is then lost by the game's own rule over that length. Against 20,000 steps along
  1,000 lines the closed form is at most 0.31% off.
- **`Views.cs`:** plain drawn views at a fog's thickest (40 m seen), with the real plans of the home and forest islands,
  seed 1. They are not the game's shaders.
- The home island has no 80 m or 150 m to stand on, so those two views stand on the forest island (157 m high, 6 km
  off).

## What was measured (`numbers.md`)

**The issue's own measure**, the share of a 60 degree view that is the fog's flat grey. The first number is the whole
frame, the second only the part above level:

| fog's top | raft's deck, 1.8 m | home hill, 23 m | forest island, 80 m | forest island, 150 m |
|---|---|---|---|---|
| none (today) | 54%, 100% | 67%, 100% | 82%, 94% | 92%, 100% |
| 100 m | 54%, 100% | 67%, 100% | 41%, 11% | 41%, 0% |
| 30 m | 54%, 100% | 27%, 20% | 29%, 0% | 41%, 0% |
| 20 m | 54%, 100% | 13%, 0% | 25%, 0% | 38%, 0% |
| 12 m | 54%, 100% | 12%, 0% | 15%, 0% | 23%, 0% |

![today against a top at 100 m](sheet-heights.png)

**How far off a shape is lost**, the eye and the shape at the same height:

| fog's top | raft's deck | ship's wheel, 6.7 m | crow's nest, 14.9 m | home hill, 23 m | 80 m up |
|---|---|---|---|---|---|
| none, or 60 m and up | 40 m | 40 m | 40 m | 40 m | 40 m today, 62 m under a 100 m top, clear under 60 m |
| 30 m | 40 m | 40 m | 40 m | 51 m | clear |
| 20 m | 40 m | 40 m | 46 m | clear | clear |
| 12 m | 40 m | 40 m | clear | clear | clear |

![tops of 100, 20 and 12 m](sheet-shallow.png)

**Which islands stand over it** (1,639 islands, seeds 1 to 3):

| fog's top | islands over it | other islands seen from one, median | the nearest from a random point at sea |
|---|---|---|---|
| 100 m | 5% | 3 | 22.0 km |
| 60 m | 13% | 6 | 12.6 km |
| 30 m | 34% | 16 | 8.1 km |
| 20 m | 56% | 33 | 6.8 km |
| 12 m | 80% | 47 | 6.1 km |

**The bank's edge.** Even from 150 m up, the clear sea beyond a bank 3.6 km to its edge is a line only about 5 pixels
tall on a 1440 line screen. It shows at all only if the shaders know where the bank ends. With the fog's thickness
taken at the camera, as now, the white runs to the horizon and there is no edge to point to.

## What was not done

- No photographs of fog seen from above were set beside the pictures.
- Nobody played it, so "can a player point to the edge and to a far island" is not answered.
- The fog's white top is drawn in the fog's own grey. Real fog in sun is brighter from above.
- "In sight" counts islands within 20 km over the world's curve, with no haze and no minimum size, so the counts of 33
  and 47 are upper bounds.

## What it would cost, and what a Unity builder must do

M, as the issue says. The sum itself is cheap: one closed form in place of one multiplication. The work is in the
reach of the change:

1. Behind a switch, off by default: the fog's top as a weather setting (try 12, 15 and 20 m), and the fog's part of
   `Air.hlsl`'s `AirSeen` taken by the two heights. Only the fog's part: rain and dark keep no top.
2. About 18 shaders ask by distance alone and need the shape's height as well: the falls, land and cliffs under water,
   spray, birds, fish, smoke, flames, footprints, city windows, far lights, far rain and others. One missed would stand out as a
   patch of grey over the fog.
3. The sky's closing over and the sun's dimming (`SkyFog`) taken by how much fog is above the eye.
4. The grey wall's height brought down to the top. Today it is 80 m, and 200 m when seen from 3 km.
5. The bank's edge handed to the shaders. Without it, the view from above has no way out to find.
6. Pictures from the raft's deck, the ship's wheel and crow's nest, and the home hill, and the play the issue asks
   for. Then ask the user whether a ship should always be able to look out over a fog.
