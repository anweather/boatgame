# #1343: the glow on the mast rare and sure

**Verdict: it works, behind `-glow-held` (off by default).** One glow a storm, held while the storm's charge on the
mast lasts. On the ship in a usual storm (a charge of 1 at its heart), 69% of glows end in a strike if the crew does
nothing, and 20% if they furl the struck mast's sail when it shows. The crew has minutes to act: the strike comes 4 to
28 minutes after the glow, 14 on the median. A crew never sees more than three harmless glows in a row, against 9 to 15
today. The cost: strikes are twice as common for an idle crew (2.1 in 3 hours of storms against 1.0 today). They are
about the same for a crew that acts (0.6 against 0.5). Taking sail in now matters, where today it only halved a small
chance.

The aims the issue set: at least 2 in 3 with the crew idle, under 1 in 4 with them acting, strikes a session about as
today or said.

| a storm crossing the ship, charge 1 at its heart | today | held |
|---|---|---|
| glows in 3 hours (3 storms) | 12 | 3 |
| glows that strike, crew idle | 9% | **69%** |
| glows that strike, sail furled from the glow on | 4% | **20%** |
| strikes in 3 hours, idle / acting | 1.02 / 0.52 | 2.07 / 0.61 |
| from the glow to the strike, 10% / median / 90% | 5 / 30 / 85 s | 260 / 850 / 1660 s |
| longest run of harmless glows, median / most | 9 / 12 | 1 / 3 |

By charge (all rows in [numbers.md](numbers.md)):

| charge at the heart | held, idle | held, furled | today, idle | today, furled |
|---|---|---|---|---|
| 0.41 (the raft's mast in a great storm's heart) | 33% | 7% | 4% | 2% |
| 1 (the ship's main mast where a great storm flashes half its most) | 69% | 20% | 9% | 4% |
| 2 (the most) | 91% | 37% | 16% | 8% |

## What changed, behind the switch

- **One sign a storm.** `MastLightning.Sign` holds the glow while the charge is over `GlowFrom`, not only in the lit
  20 s spells of the clock. A glow that ended, struck or harmless, is not followed by another until the charge has
  fallen under `GlowFrom` (the storm has passed). A ship whose tallest mast was struck can glow again on a lower mast,
  which happened in 2 storms of 300 in the test.
- **Its odds.** `ChanceRule.LightningHeld`: lightning's odds a minute times `HeldGlow.Rate` (0.244), so the glow, held
  for most of a storm's crossing, ends in a strike in about 7 storms in 10 at a charge of 1. The rate was found by
  bisection: 0.223 gives 2 in 3, 0.330 gives 4 in 5 (numbers.md).
- **The crew's answer.** Furled, the struck mast keeps `HeldGlow.Furled` (0.2) of the odds, where today it keeps a
  half. With a half, no rate gives both aims: at 2 in 3 idle, a furled crew would still be struck 42% of the time.
- Off, everything is as before: the glow comes and goes by the spells, each its own sign
  (`HeldGlowTests.OffTheGlowComesAndGoesAsItWas`, and `MastLightningTests` pass).

## How it was measured

`dotnet run -c Release --project core/Experiments/E1341 -- 10000 1343` (#1341's program, a second mode). The ship is
in 10,000 three-hour sessions, a storm crossing her for 49 minutes of every hour (the greatest storm round home is
overhead 49 minutes). The charge on her mast rises from nothing at the storm's edge to its heart's and back, by
`MastLightning`'s own falloff from a fifth of the storm's radius. The crew is idle with the sail set, or furls the
struck mast's sail from the glow on. The book's 5 s ticks and 10-minute gap are as built.
`core/Tests.Boats/HeldGlowTests.cs` drives `MastLightning.Step` itself through 300 such storms: one glow a storm,
over 0.6 struck idle, under 0.3 furled.

## What is left

- **D23's "about one chance moment in ten minutes":** today a storm gives a crew a glow every 10 minutes, the book's gap.
  Held, it gives one glow a storm, so the chance moments overall are fewer in a storm.
- **The look:** held, the mast glows steadily through the storm's crossing. Whether it should still flicker, brighten
  toward the strike, or dim when furled is Unity's to draw. The pictures wait for the PC.
- **For the curator:** take it (the switch on by default, the old spells kept only as the glow's flicker), and decide
  whether "acting" should also count the crew coming down from aloft and off the mast's foot (today only the furled
  sail lowers the odds; anyone aloft is thrown down by a strike).

## Re-checked, 2026-12-21

`dotnet run -c Release --project core/Experiments/E1343 -- 10000 docs/research/experiments/1343-rare-sure-glow`, a
program of its own that drives the game's `ChanceBook` and `MastLightning` on today's develop, where `-glow-held` is
merged (off by default). It gives the same numbers as above to the percent ([recheck.md](recheck.md)). Held, 69% of
glows strike at charge 1 with the crew idle and 20% with the sail furled from the glow on. The strike comes 260 /
850 / 1660 s after the glow (10% / median / 90%). The longest harmless run is at most 3. The verdict stands:
**take it**, as merged behind its switch. The pictures:

![The share of glows that strike, as built and held](strike-shares.png)

![From the glow to the strike](glow-to-strike.png)

As built, the strike comes within a minute or two of the glow, if at all. Held, it comes anywhere from a few minutes
to the storm's end, around a quarter of an hour on the median. A crew has time to furl, and taking it in is what
lowers the share. #1342 found that held, a furled crew's strikes also only scorch the mast and never split it.

**For a Unity builder:** the look of a held glow. It lasts the storm's crossing, so decide whether it flickers,
brightens toward the strike, or dims when furled. Then a play: turn `-glow-held` on, and see whether the crew
believes the glow and furls.
