# Clouds beside a high sun (brief 430)

Within some twenty degrees of a high sun every cloud was one plain white. Now a thick cloud there has a grey heart, a bright rim and scraps that glow.
**Not solved: the outline is still sharp**, and strangers still call it cut out (below).

Pictures by the sky bench, 1600x900, 24 frames, before and after: `beside-1.jpg` (11, 13 and 15 o'clock, scraps), `beside-2.jpg` (behind a great heap,
half out, just gone in, a grey day), `far.jpg` (four that must not move). The bench draws no mast, no sea and no bloom; nothing here was seen in Unity.

## Why it was white

Light before the tone curve, where 1 is white, read from the clouds' own pass at 13:45 (sun 60 degrees up), six seeds, the middle value of the dots:

| From the sun | Heart before | Heart after | Rim before | Rim after | Scrap's edge before | after |
|---|---|---|---|---|---|---|
| 2 | 2.65 | 0.48 | 7.16 | 1.92 | 8.30 | 2.56 |
| 5 | 2.43 | 0.44 | 7.36 | 2.04 | 7.60 | 2.74 |
| 10 | 1.99 | 0.43 | 6.14 | 2.09 | 6.47 | 2.86 |
| 20 | 1.22 | 0.57 | 3.23 | 2.34 | 3.26 | 3.08 |
| 31 | 0.75 | 0.75 | 1.72 | 1.72 | 1.84 | 1.84 |
| 40 | 0.59 | 0.59 | 1.08 | 1.08 | 1.15 | 1.15 |

A heart hides over 98 % of the sky with a depth over 5 toward the sun; a rim hides 35 to 90 %; a scrap's edge 8 to 35 %.

- **The phase takes the shape away.** It is 8.7 at 2 degrees, 6.5 at 10, 3.5 at 20, 1.2 at 40, and it multiplied all the sunlight in a cloud, the thick of it too.
- **The light's sums** give a thick heart a floor of scattered light, 0.75 x exp(-0.22 x 4) = 0.31. Times 8.7 that is 2.7: the heart's 2.65.
- **The silver rim** (`_CloudRim`, `Silver`) is 0 at a high sun and does nothing here.
- **The tone curve** is not at fault: it has no shape left to show. On the screen a heart was 255 of 255 and is 184 at 2 degrees, 176 at 5 and 10.

Of the thick cloud's dots, plain white (250 and over): within 10 degrees 100 % before, 4 % after; 10 to 20 degrees 98 % and 11 %; 20 to 30 degrees 49 % and 28 %.

## What was changed

`Sky/Shaders/HighSun.hlsl`, used by the clouds' march and the peak's cloud:

1. A thick heart's phase is held at what it is at 30 degrees (`HighSunHeld`), and dims from there toward the sun (`HighSunLit`).
2. The forward peak is laid on after the march, by the depth the eye looked through: depth x exp(-depth) (`HighSunThrough`). The march toward the sun misses thin cloud (it reads
   0.0 to 0.6 at a rim), so the eye's own depth is what counts.
3. The sky's glare lies over thin cloud (`HighSunGlare`).

**Cost,** a dot of the screen: the trace 7759 sums before, 7766 after (0.1 %), 92.30 and 92.32 texture reads; the haze's ring 4.74 and 4.77; the rest the same.

## What did not move

Away from the sun at noon, a low sun (18:00), above the clouds at noon, and at night: 0 of 1,440,000 dots moved, in each of the four.
In the light itself: from 34 degrees on nothing at all; past 32 at most 0.0000002; **between 30 and 32 up to 0.008**, for the half-size picture is joined from its neighbours.
A sun between 21 and 37 degrees up takes the change in bit by bit; under 21 there is none.

## Unity's older compiler

d3dcompiler_47 (from Microsoft's .NET desktop package) under Wine, model 4_0, flags 0x9000, a 255 MB stack:

| Pass | Form | Answer |
|---|---|---|
| Trace | SKY_ALL, with lightning and without | compiles, 173 and 172 s (four at a time; before this work 140) |
| Line | SKY_ALL, with lightning and without | compiles, 147 s each |
| Trace | SKY_MIXED | compiles, 290 s |
| Line | SKY_MIXED | **not asked of the last text**; refused (X8000) both before this work and in an earlier text of it; a Windows build leaves that form out |
| Trace, Line | no looks | compile |
| The skybox | SKY_ALL with the clouds' pass (four forms) | compile |
| The peak's cloud | all five forms | compile |

**The trap:** the glare added as a colour inside the march was refused with X8000. As one number worked out before the march it is taken. So `4ceb79e4c` alone does not build for Windows;
`d8d3afab3` does. `unity-compile --shaders Sky/` (the newer compiler, D3D11 and Metal): all compile.

## Beside life

Atmospheric Optics says the same of the cause: a cumulus against the sun is dark because it is thick and scatters light many times, and its edge is bright because light is scattered
there once or a few times, mostly forward (<https://atoptics.co.uk/fz697.htm>, read as a search's summary).

**No photograph was measured,** so the numbers asked for beside photographs are missing. Wikimedia Commons' search was asked three times and gave only errors; its robots file closes that address, which was read
only afterwards, and it was not asked again. Looked for: a cumulus over a high sun with a free licence, to measure the heart, the rim and the sky beside it.

By the brief's own words, at 13 o'clock: the heart is 170 of 255, the rim 255, the sky just beside it 136. **So the heart is grey, but still lighter than the sky beside it, not darker:** our sky so near the sun
is a dull blue. Making the heart darker drew a round dark disc in a wide cloud, so it was not done; a brighter sky round the sun would be the way.

## Strangers

Three, told only that these are views from a sailing game; two saw the new pictures, one the old. All said a fair day near midday with a high sun, old and new alike.

- **New, 13 o'clock:** "torn paper cut-out", "hard blown-out white edges, flat grey smears inside".
- **New, just gone in:** "crisp, cut-out edge", grey patches "like bruises", though "more believable" than the great heap.
- **New, a great heap:** "a round grey blob in the middle".
- **Old, 13 o'clock:** "blown out to flat white", "torn paper", the worst of that pair. **Old, a great heap:** the sun "glowing through it reads well".

So the plain white is gone, and the hard outline is not. They also named things that are not this work's: pinkish haze patches with a curved edge, a knobbly far bank, speckled small puffs.

## Left open

- **The outline.** It goes from sky to white within some 6 dots of 1600: the cloud's thickness itself climbs that fast. It wants a softer edge in the heaps' density near the sun, not in the light.
- **The great heap's middle** is still a soft round grey, a matter of taste for the user's eye: `HeartLeast` and `NearWhole` in `HighSun.hlsl`.
- **Rays out of a gap** were not made: the rays' pass runs for a low sun only, and running it at noon would cost every noon.
