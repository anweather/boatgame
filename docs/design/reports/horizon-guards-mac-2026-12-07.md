# The horizon guards on the Mac against the PC (B384, 2026-12-07)

The question: horizon-black, -flat and -haze fail on Mac builds, and horizon-block sits near its 0.2 limit. Is the Mac
reading something the PC does not?

**Answer: no.** The PC fails the same three guards with the same counts. Its last recorded numbers are in the bodies of
R15 (f4cf6efd) and R22 (2d97c1f1), both on 2026-12-02 with `Host: boat-pc`: black 2, flat 29, haze 5, near 0, block 0.
The failures go back to 0.0.13 (61c848c8 and 547c710c, PC, 2026-11-26): "black 2, flat 21 and haze 3 views fail that the
list does not hold, the raised views at sunset and midnight and the other worlds' ... the curator's to list". Those
views joined the horizon set with F26 (1a85dcb0, 2026-11-22) and the world-size views, and were never put on
`tools/check/guards/horizon-known.txt`. No Mac cause was found, so there is no Mac reading to give.

## The numbers

Each cell is the guard's number (views new, mended or not taken; the limit is 0) and, after the slash, the worst
counted view.

| Guard | PC, R15 / R22 (2026-12-02) | Mac, develop 9270be92 (B378's take) | Mac, B378's branch | Mac, develop b19a7584 (this task) |
|---|---|---|---|---|
| horizon-black | 2 | 2 / alt-500m-0000-away 0.0116 | 2 / 0.0116 | 2 / alt-500m-0000-away 0.0115 |
| horizon-flat | 29 | 30 / alt-60m-0000-away 379 | 31 / alt-60m-0000-away 397 | 30 / alt-60m-0000-sun 343 |
| horizon-haze | 5 | 5 / hz-0000-wind4 1.83 | 5 / hz-0000-wind4 1.50 | 4 / hz-0000-wind4 1.50 |
| horizon-block | 0 | 0 / nearest alt-500m-down30 0.185 | 1 / alt-500m-down30 0.2019 | 0 / nearest alt-500m-down30 0.177 |

The PC's per-view lists are not in git; only its counts are. The Mac's takes are 1280x720, drawn off-screen (T133),
with the Editor shut. Window size and focus do not reach the pictures. This task's take is in
`unity/Builds/B384/before/horizon-set` in the B384 worktree.

## By guard

- **black (2):** alt-250m-0000-away and alt-500m-0000-away. At midnight, looking from 250 and 500 m away from where the
  sun would be, the far sea is darker than a third of the night sea round it. The same 2 fail on the PC.
- **flat (29 to 31):** every raised view with open sea under it. These are alt-250m and alt-500m level and down30,
  alt-500m-down, the 60, 250 and 500 m views at sunset and midnight, the 600 km, 6,371 km and flat worlds' 60 and 500 m
  views, and d0 from the deck at midnight and from 250 m. From height the sea is one smooth field with only the cloud
  shadows on it, and no waves. This is the fault the known list already names for alt-60m-level, over-home-500m and
  d0-alt-500m-level ("the 250 m fault"). The count moves by one or two between takes, through views near 8:
  flat-60m-noon 6.9 to 8.6, flat-60m-sunset 8.3 to 10.3 and alt-60m-sunset-away 8.8 to 15.8. Two known lines,
  alt-60m-down30 and w600-60m-noon, pass on the Mac in all three takes, so the guard counts them as mended. The known
  list itself says w600-60m-noon reads 7.9 to 10.1 depending on which views were taken before it.
- **haze (4 to 5):** hz-0000-wind4 and hz-0530-storm (a white spray streak and the storm's foam leave a gap of 1.5° under
  the line), flat-500m-noon and flat-500m-sunset (1°), and hz-0618-storm on the line at 0.5 to 1.17. The PC has 5.
- **block (0 to 1):** alt-500m-down30 reads 0.177 to 0.2019 against 0.2, take to take. That is noise in a real smooth
  band, not a platform difference. The 0.2215 in the brief is not in any recorded take.

## What would make them hold, on both machines

Nothing here is Mac-only, so a Mac reading would only hide on the Mac what the PC also shows. There are two honest ways,
and both are the curator's or the user's to choose:

1. **List them.** Put the views above on `horizon-known.txt`, one line each saying what its picture shows (the lines
   above). Then the guards turn red again only on a new failure or a mend. The views that swing across a limit between
   takes (flat-60m-noon, flat-60m-sunset, alt-60m-sunset-away, alt-60m-down30, w600-60m-noon, hz-0618-storm, and
   alt-500m-down30 for block) would still flip each take between "new" and "mended". They need a band of their own, or
   to be left off the list.
2. **Mend the sea from height.** The far sea from 60 to 500 m gets wave texture where it is a smooth field today. That
   is a look task of its own, bigger than S, and it would mend most of flat and both black views.
