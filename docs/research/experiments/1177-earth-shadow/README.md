# #1177: the eastern sky at dusk, the Earth's shadow and the pink band

**The question:** does our sky show the Earth's shadow rising opposite the sunset (a darker grey-blue band on the
horizon) with the pink Belt of Venus above it, as photographs do? Or do the unshadowed multiple scattering, the view's
brightening at dusk (`adapt`) and the sky table wash it out?

**Verdict: don't change the sky. It already shows both.** From the sun 1 degree down to about 4 degrees down:
- A grey-violet band lies on the eastern horizon, about a fifth darker than the sky over it and with almost no pink in it.
- Over the band is the pink belt.
- The band rises as the sun sinks, and by 6 degrees down it has filled the eastern sky with the night.
- The sky table and the march (`-sky-march`) agree within 1 of 255 everywhere in the column, so the table does not
  wash it out.

Two things are a little off against photographs, both small. Neither is worth a change on its own:
- The band rises about twice as fast as the real one once the sun is 3 degrees down.
- It is mauve rather than blue-grey.

What the issue found missing is a view that looks away from the sunset. One eastern dusk view in the sky's views would
keep a later change from losing the band.

## What was built

Nothing in the game. The views in `views.txt` (beside this file) look east, away from the setting sun, from 2,500 m off
the home island over open sea, 2 m up. The views are 60 degrees across, pitched 12 degrees up, in fair dry air
(humidity 0.3, no cloud).
- Sun heights: +1, 0, -1, -2, -3, -4 and -6 degrees. The hours were picked for that, and the heights were read back from
  each picture's record.
- One more view looks west at -2 degrees for the sunset itself.
- Taken twice on develop's build (537b9b5c9 and after): with the sky table (the default), and with `-sky-march`.

`column.py` measures a column up from the horizon at the picture's left (6 to 20 per cent across, clear of the island,
the moon and the clouds). It takes the median colour at each degree from 0 to 20: its brightness (luma) and its pink
(red less blue).
- Run it as `python column.py <take folder> <view>`.

## What was pictured

![The eastern sky from the sun 1 degree up to 6 down, and the west at 2 down](east-at-dusk.jpg)

![Brightness and pink up the eastern sky at each sun height](column.png)

The band's top is where the pink jumps, and the band is darker than the sky over it:

| sun | band (0 to top) | band's top | band: luma, pink (r-b) | over it, 2 degrees higher: luma, pink |
|---|---|---|---|---|
| +1 | none: orange-pink to the line | - | - | 157 to 185, pink 144 to 127 |
| 0 | none: orange-pink to the line | - | - | 140 to 170, pink 118 to 148 |
| -1 | thin, at the line | about 1 degree | 114, 16 | 146, 118 |
| -2 | grey-violet | about 2.5 degrees | 120 to 122, 17 to 26 | 146 to 156, 91 to 107 |
| -3 | grey-violet, blue-ish | about 5 degrees | 127 to 132, 2 to 19 | 144 to 152, 49 to 55 |
| -4 | grey-violet, blue-ish (b-r +11 to +14) | about 9 degrees | 110 to 121, -14 to 10 | pink weak, 28 to 35 at 10 to 12 degrees |
| -6 | gone: the night, stars out | - | 33 to 43 | - |

Table and march: at -2, -3 and -4 degrees every row of the column is the same within 1 of 255.

**Against photographs** (Deep Sky Videos at Paranal, https://youtu.be/LWw8z75AXwU, 6:19 to 6:40, and the common
photographs of the Earth's shadow over a sea horizon):
- **There, as in life:** a darker band opposite the sun that rises from the line after sunset, pink over it, the pink
  fading as the band climbs, and both gone into the night by the end of civil twilight.
- **Rises faster:** the real band's top is about the sun's depth below the horizon in the first degrees. Ours is that
  at -1 and -2 degrees, but nearly twice it at -3 and -4 (5 and 9 degrees).
- **Colour:** the real band is blue-grey. Ours is mauve-grey and only turns blue-ish from 3 degrees down.
- **At sunset:** the eastern horizon is orange-pink right down to the line at the sun 0 and +1 degree. In photographs
  the pink belt is already standing just above the line, a little paler below it. This is close enough.
- **Seen by the way:** at the sun 6 degrees down our eastern sky is already night, with the Milky Way and many stars.
  In life only the brightest stars show then. That is the dusk's darkening, not the band, and is a question for the
  night sky's own brightness, not this one.

## If it were taken further

Nothing to build for the band. The one useful change is a picture check: add `east-18207` (the sun 3 degrees down,
looking east) to the sky's dusk views, so a change to the air, the table or `adapt` that loses the band is seen.
Shadowing the multiple scattering (Hillaire's way) would make the band darker and bluer. With the band already there, it
is a tuning to try only if the user wants it stronger.
