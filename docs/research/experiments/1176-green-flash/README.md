# #1176: the green flash and the green rim of the setting sun

**The question:** would a green rim on the last of the sinking sun, and a short green flash as it goes, drawn only in
clear dry air, give the island's listed green-flash sight (`Sights.cs`, `greenflash`) something to see? And how long
must it be held to be seen at our pace?

**Verdict: take it, with a 1 s hold.** In clear, dry air the sun's top edge now shows a thin green rim in the last
minutes of the sunset, the last sliver's top turns green, and a small green spot stays on the line for a moment after the
disc is gone. In damp, hazy air none of it shows. It reads as the green flash in a narrow view (a spyglass or a
watcher's zoom, 8 degrees). In a wide view (40 degrees) it is a speck of a few pixels, so it is seen by someone
watching the sunset for it, not by someone who isn't looking, which is how the real one is. Of the three holds, 1 s
lets the spot be seen without staring. 0.5 s is gone in a blink, and 2 s starts to look like a lamp left on. It is
behind `-green-flash` and the default is unchanged.

## What was built

- `unity/Assets/Boat/Scripts/Sky/GreenFlash.cs`: the switch and its numbers. `-green-flash` turns it on.
  `-green-flash-hold <s>` sets how long the spot stays, in seconds of play (1 by default). `-green-flash-bright <share>`
  sets how bright the green is, as a share of the disc's core (0.12 by default).
  - `Clear(here, fog)` is the clear air's share, made from the weather here and never a roll (D2). Dry air counts fully
    up to a humidity of 0.35 and not at all from 0.75. Overcast, mid-level cloud, a rain sheet and stratus each take
    it away, and high cloud takes half. A fog's look takes the rest.
  - `SinkingPerSecond` is how fast the sun sinks where the eye is, in radians a second of play. The hold is that times
    the hold's seconds, so the spot lasts as long in play whatever the latitude or the pace.
  - `Sky.cs` calls `GreenFlash.Set` once a frame, beside the sun's direction.
- `SkyCommon.hlsl`, `GreenFlashed`, called from `Atmosphere()` only while `_GreenFlash.x` is over 0, so with the
  switch off the shader takes the same path as before. It draws on the sinking disc's own shape (`SinkingSun`'s
  squashed circle, its visible edge at 0.9 of `LowSunRadius`):
  - **The rim:** a thin green band on the disc's top edge, about the top third of its circle. It grows as the disc's
    top nears the line, from 5 disc radii over it.
  - **The sliver:** once less than 0.3 of the disc stands over the line, the top of the sliver goes green, down to all
    of it as it goes.
  - **The flash:** after the disc's top has gone under, a small lens of green sits on the line at the sun's bearing,
    0.2 of a disc wide and 0.08 high. It fades out as the sun sinks through the hold's angle.
  - All three are coloured emerald (0.12, 1, 0.32), scaled by `Clear`.

Where the green sits was found in five rounds of pictures:
- Round 1: drawn at the disc core's brightness, the tone curve turned the green white.
- Round 2: at 0.02 to 0.05 of the core it was a dull dark green. 0.12 reads as emerald.
- Round 3: green laid on a flat band at the sliver's height drew a stripe across the disc.
- Round 4: the disc found by comparing colours took in the whole glow, and the green dome was twice the disc's size.
- Round 5: the disc's own circle, as `SinkingSun` draws it, is what is used now.

## What was pictured

The views are `views.txt` beside this file: the setting sun from 2,500 m west of the home island, 2 m up, at 8 and 40
degrees. The clear views use humidity 0.2 and no cloud. The hazy views use humidity 0.85 and high cloud at 0.3.
- Pictures: `node tools/views/views.mjs docs/research/experiments/1176-green-flash/views.txt <folder> --game -green-flash --game -green-flash-hold --game 1`
- Films: the views `gfilm-*` with `film=7`, 7 s of play from 18:05.

A game minute is 0.83 s of play at the 20-minute day.

**The holds** (`holds.jpg`), the narrow view, with the switch off and with a hold of 0.5, 1 and 2 s:

![The last two minutes of the sunset, off and with each hold](holds.jpg)

- From 18:04 the rim shows on the top edge, and by 18:05.4 the sliver's top is green.
- The disc is gone by about 18:06.2.
- The spot is last seen at 18:06.3 with 0.5 s, at 18:06.9 with 1 s, and at 18:08.4 with 2 s: about 0.1, 0.6 and 1.8 s
  of play after the disc goes, its last part faint as it fades.
- Off, the row is today's sunset: with the switch not given `_GreenFlash` is zero and the shader skips the new code.

**Clear against hazy** (`clear-and-hazy.jpg`), the 1 s hold:

![The same moments in clear dry air and in damp haze](clear-and-hazy.jpg)

In haze (humidity 0.85, `Clear` 0) the rim, the green sliver and the spot are absent; the sunset is today's. So the green
flash is also a sign of clear, dry air, as the issue wanted.

**Seen without looking for it** (`wide-1810.jpg`, `wide-18105.jpg`, 40 degrees): the spot is a few pixels on the line
beside the island. Someone watching the sunset sees a green pinpoint where the sun went. Someone sailing does not notice
it. The real flash is the same: it is seen by those who wait for it.

![The flash in a 40 degree view](wide-18105.jpg)

**Films** (7 s of play, cropped round the sun): `film-clear-hold1s.mp4`, `film-clear-hold2s.mp4`,
`film-haze-hold1s.mp4`.
- In the clear film the rim stays on the top edge as the disc sinks, the sliver goes green, and a green pinpoint stays
  for about a second.
- In the hazy film the sun goes down orange.
- For comparison, the video the idea came from ("Green Flash and Belt of Venus", Deep Sky Videos,
  https://youtu.be/LWw8z75AXwU) shows the real one at 0:54 to 1:30 and 5:33 to 6:05. Its "little emerald star" is
  smaller and more broken than ours, but it is the same shape: a green tip at the top of the last sliver, then a dot on
  the line.

## What the real task would be

- Turn `GreenFlash` on by default, with a 1 s hold and a brightness of 0.12. Drop the hold and brightness flags, or keep
  them as tuning flags.
- `Sights.cs`'s green-flash sight then has something to see from a headland facing west.
- Check the horizon set's `low` views and the golden views at sunset. Both are clear only in some weathers, so expect
  MOVED on the sunset views taken in dry air.
- Not done here: the rim's colour is one emerald. Real air gives a thin blue-violet above the green at times, and red
  under the disc. Our `SinkingSun` already reddens the disc's bottom.
- Not measured: the frame's cost. The extra work is a branch on one global and about 30 operations for sky pixels
  within a few degrees of a setting sun, and nothing at all with the switch off.
