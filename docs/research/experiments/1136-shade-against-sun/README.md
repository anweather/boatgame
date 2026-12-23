# #1136: is the light in shade right against the sun through the day?

**The question:** how much brighter is a surface in the sun than the same surface in shade, and what colour is the
shade, from morning to dusk, against a real sky's numbers?

**Verdict: no, it is not right; take the fix, behind a switch, its amount chosen by eye in Unity.** The shade is far
too bright beside the sun, and by the same amount all day, not only toward dusk as the issue guessed:

| sun up | hour | ground in the sun over ground in shade: ours | measured skies | our own air, nothing brightened |
|---|---|---|---|---|
| 75° | 12:00 | **2.8** (2.1 with fair weather's clouds) | none measured so high | 16.9 |
| 57° | 14:00 | **2.6** (2.1) | 7.4 to 12.8 | 14.8 |
| 29° | 16:00 | **1.9** (1.6) | 5.9 to 6.2 | 8.9 |
| 14° | 17:00 | **1.4** (1.4) | 2.4 to 8.6 | 4.9 |
| 7° | 17:30 | **1.2** (1.2) | 1.0 to 2.4 | 2.7 |
| 2° | 17:50 | **1.0** (1.0) | 1.0 to 2.4 | 1.4 |

Published clear-sky figures (the issue's 4 to 8 at a high sun) say the same. Beside the sun, our shade is about **9 times** what
the same air gives by its own sums, 8.9 to 9.6 from a 75° sun to a 7° one. It is two numbers multiplied:

- **4.5: the sky's gain.** The sky is drawn at `exposure` 14 so that it looks bright; for the sky and the sun to be in
  step it would be pi. This is a choice about how the sky looks, and shouldn't be touched for the shade's sake.
- **3.1 to 3.7: `SkyAmbient.Kept`.** C149 stopped counting the bright haze under the horizon as light, then scaled
  the rest back up so a room was no darker. That puts the whole of the haze's light back.
- The rest (the deepened sky, #1519, and the air held under white) takes it down again, to 0.56 to 0.65.

`adapt`, the issue's suspect, is 1.00 at every hour from 6:30 to 17:30. It is 1.34 with the sun 2° up, and only grows
large (7.6) once the sun is down, when there is no sunlight to compare with. The sun's strength does take it too
(`Sky.Feel`), once, where the shade takes it twice; that costs a third at 17:50 and nothing before.

![grey balls: ours, ours with Kept gone, the same air's own sums, the nearest measured sky](balls.png)

## The shade's colour

The shaded face of a card is bluer than its sunlit face in ours as in a real sky, but by less: blue over red is 1.4 to
1.9 times the sunlit face's in ours, 2.0 to 3.7 in the measured skies with the sun 18° to 53° up, 3.0 to 4.0 in our own
air from noon to 17:00.
The direction is right and C149's blue shade holds; the ball's underside is grey-green because the haze still lights it.

## The change to try

Take `Kept` out (its number becomes 1), or part of the way. It changes nothing of the sky's own picture. Ground / upright card / ball, sunlit over shaded:

| sun up | today | `Kept` halved (its square root) | `Kept` gone | measured ground |
|---|---|---|---|---|
| 75° | 2.8 / 1.7 / 1.9 | 4.1 / 2.1 / 2.6 | **6.5 / 2.7 / 3.7** | none |
| 57° | 2.6 / 2.3 / 1.9 | 3.8 / 3.0 / 2.5 | **5.9 / 4.3 / 3.5** | 7.4 to 12.8 |
| 29° | 1.9 / 2.7 / 1.8 | 2.6 / 3.8 / 2.3 | **3.9 / 5.7 / 3.3** | 5.9 to 6.2 |
| 14° | 1.4 / 2.5 / 1.7 | 1.8 / 3.5 / 2.1 | **2.5 / 5.3 / 3.0** | 2.4 to 8.6 |
| 7° | 1.2 / 2.2 / 1.5 | 1.4 / 3.1 / 1.9 | **1.7 / 4.7 / 2.7** | 1.0 to 2.4 |

With it gone the ground is within the measured skies' range up to 14°, and still a little under it higher up. So the
fix is one number, and there is no curve over the day to tune.

**What it costs the picture.** No frame time. But the shade gets darker, and so does everything a little, because the
sky's light also falls on sunlit ground. A mid-grey ground (0.3) on the screen, of 255:

| | sun / shade today | halved | gone |
|---|---|---|---|
| 12:00 | 178 / 111 | 165 / 85 | 157 / 65 |
| 16:00 | 141 / 105 | 125 / 79 | 114 / 59 |
| 17:30 | 94 / 87 | 73 / 63 | 58 / 44 |

With `Kept` gone, 17:30 is dark all over. "Halved" is likely the better first look, or the sun raised a little as the
shade falls. That is a matter for the eye.

## What was built

`core/Experiments/E1136/`; nothing in the game changed.

- `cubes.mjs` draws, with the sky bench, the six faces the game's reflection probe sees from the home dock (seed 1,
  2400 s), by the probe's own path (the skybox marching its clouds), before the tone curve. Looks: the game's fair
  weather, the same with no cloud, with no sun disc, and with the sky not deepened.
- `Light.cs` turns them into light as the game does: `SkyAmbient.compute`'s projection, `Below`, `Kept`, and the sun as
  `Sky.cs` sets it. The other two lights are the core's `Atmosphere` summed straight, and 14 measured clear skies
  (Poly Haven, CC0, their suns not clipped; fetched, not kept here). Under the horizon all three get the same: 0.15
  of the sky just over it.
- `Program.cs` reads a level ground, an upright card and a grey ball; `numbers.txt` has every number. A sky of 1 all
  round comes out as 1.000 by both sums.

```sh
node core/Experiments/E1136/cubes.mjs hdris <hdris>          # the measured skies, 15 MB
node core/Experiments/E1136/cubes.mjs <cubes>                # about 2 minutes on 4 cores; tools/sky-bench/README.md for the setup
node core/Experiments/E1136/cubes.mjs <cubes> 8,12,16,17.5 flat
dotnet run -c Release --project core/Experiments/E1136 -- <cubes> <hdris> <out>
```

## How far to trust it

- The ground's number is the firm one. The card's and the ball's shaded sides also take light thrown up off real
  ground, which none of the three counts, so the real skies' card and ball ratios (10 to 24, mostly) are higher than
  anyone would photograph.
- The measured skies scatter (haze, height, how well the sun was caught), one at 18° far above the rest. All seven
  with the sun 29° or more up are at 4.4 or more, where ours is 1.9 to 2.8.
- It is the bench's sky, not a running game's. The game clamps the haze under the horizon at 1 a channel, which the
  bench doesn't (1.16 in red at 17:30, 1.05 in green at 16:00, under 1 at noon), so `Kept` in play may be a little
  lower late in the day.
- Taking the sun's disc out of the probe changes the ground's ratio by 5% at most, so the sun is not being counted twice in
  any way that matters.

## What a builder with Unity must still do

1. Put a switch on `SkyAmbient.Kept` (say `-shade-kept <0 to 1>`, the power it is raised to: 1 today, 0.5 halved, 0 gone).
2. Check the finding first: a grey ball and a level grey card on the home dock at 12:00 and 16:00, read before the
   tone curve. Today's sun over shade should come out near 2 to 3 at noon and 1.6 to 1.9 at 16:00.
3. Picture C149's wall pair, a village street, a forest floor, a hut's inside and the deck under sail at 8:00, 12:00,
   16:00 and 17:30, with 1, 0.5 and 0. A room is lit by the same number, and C149 kept it so rooms got no darker: if
   rooms go too dark, lift them by the indoor light, not the whole world's shade.
4. Look at the sea, the grass, the smoke and the spray, which read the same light with their own factors on top
   (1.1 to 2.3): they darken as well and may need theirs raised. Night (18:15 on) moves by less, `Kept` being 1.4 there.
5. The user chooses the amount from the sheet. Then the golden views are taken again.
