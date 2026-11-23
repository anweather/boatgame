# T58. The horizon's rules have no holes

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **Found by the review of the first audit batch** (`docs/studies/audit-2026-11-22/review-batch1.md`)

## Goal

The four horizon rules (T54) pass pictures that are plainly wrong: a sea black from the line to 3 degrees under it,
a black wave painted on the sunset picture, a sea with no texture, a 1.2 degree grey band, a 0.9 degree gap of sky
under the line, a 3 pixel halo round a near thing, and the pale blank blocks that stand on the horizon in the tip's
own `near-figure-noon-3` picture with and without the figure. They are the measure the far field's rebuild is judged
by, so they must fail on each of these.

## Now

The review ran each hole on copies in `C:\Users\Andrew\Audit\2026-11-22\work\review1\` (`holes.py`, the tampered
pictures `A.png` to `S1.png`) against the kept take `C:\Users\Andrew\Development\boatgame\unity\Builds\horizon\takeC1`.
The lines: `tools/guards/horizon_rules.py:55` (the dark limit follows the band's own median, so a band more than
half black passes), `:71` (a pixel under 24 is never flat; flat means no change row to row, so any smooth gradient
passes), `:114` (the haze gap has no bound and no sign by day); `tools/guards/horizon-rules.mjs:22` (day is sun over
0.05, so 26 of 86 views are night and night has only "the sea at most 40 brighter than the sky"); `:86` (it judges
whatever pictures are listed, however few). No Editor or build is needed: the work is on kept pictures.

## Build

1. **Never black**, by day, dusk and dawn: dark against the haze above the line alone (the spec's sum), with the
   low-sun case handled by the haze's own brightness on that bearing, not by the sea's median. At night: no patch
   darker than the night sea round it by a set share.
2. **Never untextured**: a patch of sea with no variation in any direction over a set size fails, black or not, and a
   smooth gradient with no texture fails.
3. **The sea meets the haze**: two-sided and signed by day (a band under the line darker or paler than both the haze
   above and the sea below fails, at 1 degree and wider); at dusk, dawn and night the same sums with their own
   limits, and the sea not brighter than the sky above it but by a limit set from what a correct picture can read
   (name the number and where it comes from).
4. **The same with a near thing**: the worst, not the 99th percentile; from the outline itself outward (a halo fails);
   a whole-picture change fails; never black, never untextured and meets the haze are judged on near-thing views too,
   with the thing masked.
5. **Blank blocks standing on the horizon** (the tip's `near-figure-noon-3-without`) fail a rule by name.
6. A run that took fewer pictures than its views file lists fails, naming the missing ones; a view the game marked
   "NOT all made" fails.
7. The picture sums get tool tests: each tampered picture above, kept small in `tools/guards/fixtures/`, fails its
   rule; the 74 clean deck-height pictures' numbers pass.
8. A kept table of which views fail today (`tools/guards/horizon-known.txt`): the guard is red only for a view that
   fails and is not in it, or one in it that now passes (so it is taken out). The curator's commit moves it.

## Done when

- Each of the review's tampered pictures (`A.png` to `S1.png`) and its own list of holes: the table of which rule
  fails each, none passing.
- The kept take's 86 views against the new rules: the table, with every view that newly fails looked at and its
  picture's fault named in the log (a rule that fails a clean picture is wrong).
- `node --test "tools/**/*.test.mjs"` with the new tests.
- A take with five pictures deleted fails, naming them.

## Not in this task

- Any change to the game. The under-sea views (T60).
