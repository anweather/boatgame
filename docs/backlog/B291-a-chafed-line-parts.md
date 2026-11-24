# B291. A chafed line can part: a hard-loaded line frays where it rubs, then may snap and the sail flogs (D23)

**Size:** S · **Milestone:** M4 · **Needs:** B289 · **From the design session, the user's answers of 2026-11-23**

## Goal

A chance moment on the boat (D23). A sheet or halyard loaded hard for long frays where it rubs: strands
show, then one springs loose. Frayed and still loaded, it may part: the sail flogs until a hand catches the line
and knots it.

## Build

1. A line's chafe grows with its load over time; past a mark it shows frayed (the sign).
2. Frayed and loaded over half its strength: about 1 in 4 a minute that it parts.
3. Parted: the sail luffs and flogs; a hand on both ends knots it (shorter); a new line at the village.

## Done when

- A line never parts unfrayed; a frayed line eased never parts.
- The parting rate over many runs near 1 in 4 a minute of hard load once frayed.
- Knotted, the sail sets again.
- `dotnet test core`; a picture of a frayed line.

## Not in this task

- Wear on anything but lines.

## The user (2026-11-24)

A worn line is a danger "from a fresh breeze up", not only in a gale: a line's strength is set so a frayed line hauled hard in a fresh breeze (about 9 m/s) is loaded hard, and a sound line never parts. The numbers before beside after.
