# B119. A dial for the swell

**Size:** S · **Milestone:** M1 · **Needs:** H02

## Goal

The user, 2026-11-18, of the steeper swell (H02: a roll of 3 to 5 degrees abeam): "Yes, that works. Make
sure there's a dial here. We should be able to turn it off if we don't like it later."

## Build

1. A swell strength setting with the weather's other settings (`PaceSettings`, saved by name in
   `pace.json`, set in the tools as the others are): 1 is today's swell, 0 is none (the old fixed swell
   gone too, the sea as the wind makes it), between scales its height; its length kept. A pace file
   without it reads 1.

## Done when

- Core tests: at 1 the swell exactly as now (the scripted run's hash unchanged); at 0 no swell; at 0.5
  half the height.
- The check layers the change touches; the setting named in `unity/docs/sea-and-waves.md`.
