# #1460: a fog lit from the sun's side

**The question:** would a fog lit by where the sun is (bright and warm toward it, darker away) let a crew tell the
sun's bearing in a fog, and so their heading, where now the fog is one flat grey all round?

**Verdict: needs Unity to tell, and the outside half says it is worth it. Don't build it by the issue's own rule.**

- **The premise holds at the horizon.** Once a fog is half in, its sun side and its far side are the same grey to within
  1%. With the sun low there is nothing to steer by.
- **Looking up, a crew already can.** With the sun 60 degrees up its pale disc shows 64% brighter than the grey round
  it, and 47% of the time a fog lies at home the sun is over 45 degrees. At 30 degrees the disc is 4% brighter, easy to
  miss. At 10 degrees it is gone.
- **The issue's rule does nothing where it is needed.** It scales the glow by the sun's light through the fog
  (`SunThroughFog`), which at the thickest leaves 0.8% between the two sides with the sun at 30 degrees, and nothing at 10.
- **A real fog does glow.** Following light through droplets, a fog as deep over the eye as the game's is 2.5 to 4
  times brighter toward the sun than away. In that glow a player could point to within 16 to 23 degrees of the sun,
  inside the issue's 30, if they notice a 5% difference.
- **It is cheap for us.** The fog's colour on every bearing already comes from one ring of 256 colours, drawn once a
  frame. The change is one factor in that one pass, and no other shader needs touching.

## What was built

`core/Experiments/E1460/`, which only reads the core. Run (about 20 seconds):
`dotnet run -c Release --project core/Experiments/E1460 -- docs/research/experiments/1460-fog-lit-by-the-sun`

- **Today's fog,** summed as `SkyOver.hlsl` mixes the clear sky into the fog's grey, by bearing, with the sun's disc.
- **`FogLightTrial.cs`, a real fog:** a flat layer of droplets that scatter forward (g 0.85) over a dark sea. Light is
  followed back from the eye through every scattering, 80,000 fixed paths a bearing and side. Two depths: 3, which is what the
  game gives the fog over the eye, and 7.5, which is a fog you see 40 m in and 100 m deep.
- **The issue's mixed phase** (forward 0.7, a little back), and the same mix fitted to the real fog.

## What was measured (`numbers.md`)

**Today,** the horizon toward the sun over the horizon away from it, and the sun's disc over the grey round it:

| the fog | horizon, sun 10 up | 30 | 60 | disc, 10 | 30 | 60 |
|---|---|---|---|---|---|---|
| the haze before it | 1.98x | 1.13x | 1.02x | plain to see | plain | plain |
| half in | 1.00x | 1.00x | 1.00x | +135% | plain | plain |
| the thickest | 1.00x | 1.00x | 1.00x | none | +4% | +64% |

**A real fog,** near the horizon. "Pointed within" is how far off the sun a player could point and still be looking at
fog no more than 5% (10%) dimmer than its brightest:

| depth | sun | toward over away | pointed within, 5% | 10% | best fit: g, strength |
|---|---|---|---|---|---|
| 3 (the game's) | 10 | 3.0x | 18 | 26 | 0.20, 1.36 |
| 3 | 30 | 4.0x | 16 | 24 | 0.25, 1.53 |
| 3 | 60 | 2.5x | 23 | 34 | 0.25, 1.79 |
| 7.5 (100 m deep) | 10 | 1.15x | 36 | 57 | 0.15, 0.42 |
| 7.5 | 30 | 1.33x | 32 | 49 | 0.20, 0.42 |
| 7.5 | 60 | 1.29x | 40 | 61 | 0.15, 1.04 |

- **The glow is wide.** Light scattered many times loses its sharp forward beam, so the fit wants g about 0.2 to 0.25,
  not 0.7. With 0.7 the glow is a spot too narrow, and three to eight times further from the real fog at depth 3.
- **A truly thick fog is too even to steer by:** at depth 7.5 the pointing misses the issue's 30 degrees. The game's own
  depth of 3 is the useful one, and it is what the sky already closes over by.

A turn round the raft with the sun 10 degrees up (each view 45 degrees further round, the sun's bearing first):

![sun 10 degrees up](turn-sun-10.png)

`turn-sun-30.png` and `turn-sun-60.png` are the same with a higher sun.

**When it would help:** the sun is under the line for 7% of the fogs' time at home, 0 to 20 degrees up for 18%, 20 to 45
for 28% and over 45 for 47% (54 fogs, seeds 1 to 3). The glow adds a bearing where there is none now for about a
fifth of the time, and a plainer one for another quarter or so.

## What was not done

- No photographs of sea fog were set beside the pictures. The real fog is a calculation, not a picture of one.
- Nobody played it. "Notices 5%" is an assumption about eyes, and the 10% column shows how much hangs on it: with the
  sun at 60 degrees it takes the pointing past 30.
- Today's numbers are for a clear sky over the fog. Under cloud there is no disc and should be no glow.
- The drawn pictures light the near sea by the glow too. In the game, water looked at steeply takes the ring's mean.

## What it would cost, and what a Unity builder must do

S.

1. Behind a switch, off by default: in `CloudPass.shader`'s Line pass, multiply the grey the fog mixes toward by
   `1 + strength * (phase / its mean round the ring - 1)`, with g about 0.25, and the strength about 1.5 at the thickest.
   Only the fog's grey: the storm's murk uses the same colour and must not glow.
2. Tint only the part over the mean by the sun's colour through the air, so the mean stays the grey of today.
3. Fade it out with the cloud over the fog and as the sun goes under the line. Ease it in with the fog's look, so it
   takes over smoothly from the clear sky's own glow in the haze.
4. Check that the bright side doesn't clip: at depth 3 it is up to twice the mean.
5. The turn of eight pictures at 10, 30 and 60 degrees against photographs. Then the issue's play: dropped in a held
   fog with the sun hidden, does a player point within 30 degrees, now and with it?
