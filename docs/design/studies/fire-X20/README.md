# A fire nobody fights takes the ship in about ten minutes (X20)

The user, 2026-11-26: from the first flame, a fire nobody fights takes most of the ship in "About ten minutes", like
the storm; two with buckets can beat a small one; smoke warns first. Found by the Mac drawing the patches (X15): 26
lit patches became about 2,070 burning in one minute, and a bucket soaks about 12.

Made by `core/Tests.Boats/ShipFireTests.cs` (long): the ship's 15,708 patches, 13,118 above a calm sea (those under it are
soaked); nobody fighting; a torch burns 60 s where it lies or is held; sun 0.5 (none in rain), a fresh wind 9 m/s;
**most** is three quarters of her patches above the sea caught (burning or burnt through). The 24 starts are six places
(the galley's cooking fire spilt on the lower deck by a roll past 25 degrees, a torch dropped on the main deck, a
lantern dropped in the hold, a torch held to the foot of the stern room's wall, lightning at the main masthead, a torch
to the foot of the main course), each on dry and on damp wood, in a calm and a fresh wind; the six places again in
rain falling from the start. The before rows are the same test given the old file (`patches.json` at the branch's base).

## Before (the numbers as X19 shipped them)

The middle start: most at **7.0 min**, but only because half the starts are damp: every dry start had most of her in
**2.0 to 4.4 min**, then a gap of five minutes to the first damp one. A square metre burnt 0 to 22 s after the first
smoke on dry wood.

| the start | first smoke | first flame | a square metre burning | smoke ahead of it | a tenth caught | half | most | caught at the end |
|---|---|---|---|---|---|---|---|---|
| the galley fire spilt, dry wood, a calm | 0 s | 0 s | 3 s | 3 s | 44 s | 1.4 min | 2.0 min | 9866 by 2.0 min |
| the galley fire spilt, dry wood, a fresh wind | 0 s | 0 s | 3 s | 3 s | 44 s | 1.4 min | 2.0 min | 9866 by 2.0 min |
| the galley fire spilt, damp wood, a calm | 0 s | 15 s | 33 s | 33 s | 5.0 min | 9.6 min | 12.0 min | 9854 by 12.0 min |
| the galley fire spilt, damp wood, a fresh wind | 0 s | 15 s | 33 s | 32 s | 4.6 min | 8.5 min | 10.1 min | 9879 by 10.1 min |
| a torch dropped on deck, dry wood, a calm | 3 s | 7 s | 22 s | 19 s | 1.1 min | 1.8 min | 2.3 min | 9843 by 2.3 min |
| a torch dropped on deck, dry wood, a fresh wind | 3 s | 7 s | 22 s | 19 s | 1.1 min | 1.8 min | 2.3 min | 9843 by 2.3 min |
| a torch dropped on deck, damp wood, a calm | 3 s | 21 s | 1.4 min | 1.3 min | 6.0 min | 9.7 min | 11.6 min | 9842 by 11.6 min |
| a torch dropped on deck, damp wood, a fresh wind | 3 s | 21 s | 1.3 min | 1.3 min | 5.5 min | 8.4 min | 9.6 min | 9860 by 9.6 min |
| a lantern dropped in the hold, dry wood, a calm | 0 s | 0 s | 7 s | 6 s | 44 s | 1.5 min | 2.1 min | 9896 by 2.1 min |
| a lantern dropped in the hold, dry wood, a fresh wind | 0 s | 0 s | 7 s | 6 s | 44 s | 1.5 min | 2.1 min | 9896 by 2.1 min |
| a lantern dropped in the hold, damp wood, a calm | 0 s | 15 s | 1.1 min | 1.1 min | 5.1 min | 9.4 min | 12.6 min | 9843 by 12.6 min |
| a lantern dropped in the hold, damp wood, a fresh wind | 0 s | 15 s | 1.0 min | 1.0 min | 4.7 min | 8.3 min | 10.5 min | 9880 by 10.5 min |
| a torch to the stern room's wall, dry wood, a calm | 3 s | 9 s | 18 s | 15 s | 52 s | 2.0 min | 2.6 min | 9905 by 2.6 min |
| a torch to the stern room's wall, dry wood, a fresh wind | 3 s | 9 s | 18 s | 15 s | 52 s | 2.0 min | 2.6 min | 9905 by 2.6 min |
| a torch to the stern room's wall, damp wood, a calm | 3 s | 24 s | 1.1 min | 1.0 min | 4.7 min | 10.7 min | 13.8 min | 9858 by 13.8 min |
| a torch to the stern room's wall, damp wood, a fresh wind | 3 s | 24 s | 1.1 min | 1.0 min | 4.4 min | 9.1 min | 11.3 min | 9936 by 11.3 min |
| lightning at the masthead, dry wood, a calm | 0 s | 0 s | 0 s | 0 s | 1.6 min | 4.2 min | 4.4 min | 9911 by 4.4 min |
| lightning at the masthead, dry wood, a fresh wind | 0 s | 0 s | 0 s | 0 s | 1.6 min | 4.2 min | 4.4 min | 9911 by 4.4 min |
| lightning at the masthead, damp wood, a calm | 0 s | never | never | never | never | never | never | 0 by 30.0 min |
| lightning at the masthead, damp wood, a fresh wind | 0 s | never | never | never | never | never | never | 0 by 30.0 min |
| a torch to a sail, dry wood, a calm | 2 s | 4 s | 5 s | 3 s | 22 s | 2.7 min | 2.9 min | 9911 by 2.9 min |
| a torch to a sail, dry wood, a fresh wind | 2 s | 4 s | 5 s | 3 s | 22 s | 2.7 min | 2.9 min | 9911 by 2.9 min |
| a torch to a sail, damp wood, a calm | 2 s | 8 s | 15 s | 13 s | 3.2 min | 14.5 min | 15.6 min | 9841 by 15.6 min |
| a torch to a sail, damp wood, a fresh wind | 2 s | 8 s | 14 s | 13 s | 2.9 min | 11.5 min | 12.2 min | 9899 by 12.2 min |

In rain:

| the start | first smoke | first flame | a square metre burning | smoke ahead of it | a tenth caught | half | most | caught at the end |
|---|---|---|---|---|---|---|---|---|
| the galley fire spilt, dry wood, rain | 0 s | 0 s | 3 s | 3 s | 45 s | never | never | 5656 by 5.5 min |
| a torch dropped on deck, dry wood, rain | 3 s | 7 s | 29 s | 26 s | 1.4 min | never | never | 5503 by 5.4 min |
| a lantern dropped in the hold, dry wood, rain | 0 s | 0 s | 7 s | 6 s | 48 s | never | never | 5503 by 5.0 min |
| a torch to the stern room's wall, dry wood, rain | 3 s | 9 s | 18 s | 15 s | 1.1 min | never | never | 5503 by 6.0 min |
| lightning at the masthead, dry wood, rain | 0 s | 0 s | 0 s | 0 s | 7.0 min | never | never | 5052 by 11.8 min |
| a torch to a sail, dry wood, rain | 2 s | 4 s | 5 s | 3 s | 2.0 min | never | never | 5052 by 7.5 min |

## After (X20's numbers)

The middle start: a tenth at 4.3 min, half at 9.2, most at **10.8 min**; the first most at **7.1 min**; most in 24 of
24. Damp wood takes 1.3 to 1.6 times as long; rain puts out what burns under the open sky, and the fire below decks
stops at about a third of her. Where the start is wood (the galley, a torch on deck, a lantern below, a wall) smoke is
seen **60 to 114 s** before a square metre burns; lightning (32 to 60 s, after the storm's own glow and the flash) and a
sail (14 to 20 s) are quicker. A fresh wind changes only how fast damp wood dries: the wind does not fan a fire.

| the start | first smoke | first flame | a square metre burning | smoke ahead of it | a tenth caught | half | most | caught at the end |
|---|---|---|---|---|---|---|---|---|
| the galley fire spilt, dry wood, a calm | 0 s | 42 s | 1.1 min | 1.1 min | 3.8 min | 5.9 min | 7.1 min | 9849 by 7.1 min |
| the galley fire spilt, dry wood, a fresh wind | 0 s | 42 s | 1.1 min | 1.1 min | 3.8 min | 5.9 min | 7.1 min | 9849 by 7.1 min |
| the galley fire spilt, damp wood, a calm | 0 s | 47 s | 1.4 min | 1.4 min | 5.7 min | 9.1 min | 11.3 min | 9857 by 11.3 min |
| the galley fire spilt, damp wood, a fresh wind | 0 s | 47 s | 1.4 min | 1.4 min | 5.4 min | 8.5 min | 10.2 min | 9847 by 10.2 min |
| a torch dropped on deck, dry wood, a calm | 5 s | 22 s | 1.6 min | 1.5 min | 4.1 min | 6.8 min | 7.8 min | 9850 by 7.8 min |
| a torch dropped on deck, dry wood, a fresh wind | 5 s | 22 s | 1.6 min | 1.5 min | 4.1 min | 6.8 min | 7.8 min | 9850 by 7.8 min |
| a torch dropped on deck, damp wood, a calm | 5 s | 26 s | 1.9 min | 1.9 min | 6.2 min | 10.1 min | 11.5 min | 9841 by 11.5 min |
| a torch dropped on deck, damp wood, a fresh wind | 5 s | 26 s | 1.9 min | 1.9 min | 6.0 min | 9.4 min | 10.4 min | 9843 by 10.4 min |
| a lantern dropped in the hold, dry wood, a calm | 0 s | 0 s | 1.3 min | 1.3 min | 3.6 min | 6.0 min | 7.9 min | 9874 by 7.9 min |
| a lantern dropped in the hold, dry wood, a fresh wind | 0 s | 0 s | 1.3 min | 1.3 min | 3.6 min | 6.0 min | 7.9 min | 9874 by 7.9 min |
| a lantern dropped in the hold, damp wood, a calm | 0 s | 5 s | 1.6 min | 1.6 min | 5.5 min | 9.3 min | 12.3 min | 9863 by 12.3 min |
| a lantern dropped in the hold, damp wood, a fresh wind | 0 s | 5 s | 1.6 min | 1.6 min | 5.3 min | 8.6 min | 11.2 min | 9883 by 11.2 min |
| a torch to the stern room's wall, dry wood, a calm | 5 s | 28 s | 1.1 min | 1.0 min | 3.1 min | 6.1 min | 8.0 min | 9847 by 8.0 min |
| a torch to the stern room's wall, dry wood, a fresh wind | 5 s | 28 s | 1.1 min | 1.0 min | 3.1 min | 6.1 min | 8.0 min | 9847 by 8.0 min |
| a torch to the stern room's wall, damp wood, a calm | 5 s | 32 s | 1.5 min | 1.4 min | 4.8 min | 10.1 min | 12.8 min | 9851 by 12.8 min |
| a torch to the stern room's wall, damp wood, a fresh wind | 5 s | 32 s | 1.4 min | 1.4 min | 4.6 min | 9.2 min | 11.6 min | 9843 by 11.6 min |
| lightning at the masthead, dry wood, a calm | 0 s | 0 s | 32 s | 32 s | 6.3 min | 15.5 min | 16.6 min | 9848 by 16.6 min |
| lightning at the masthead, dry wood, a fresh wind | 0 s | 0 s | 32 s | 32 s | 6.3 min | 15.5 min | 16.6 min | 9848 by 16.6 min |
| lightning at the masthead, damp wood, a calm | 0 s | 10 s | 1.0 min | 1.0 min | 9.0 min | 20.9 min | 22.1 min | 9880 by 22.1 min |
| lightning at the masthead, damp wood, a fresh wind | 0 s | 10 s | 1.0 min | 60 s | 8.8 min | 19.1 min | 20.2 min | 9899 by 20.2 min |
| a torch to a sail, dry wood, a calm | 3 s | 12 s | 16 s | 14 s | 1.2 min | 9.5 min | 10.5 min | 9844 by 10.5 min |
| a torch to a sail, dry wood, a fresh wind | 3 s | 12 s | 16 s | 14 s | 1.2 min | 9.5 min | 10.5 min | 9844 by 10.5 min |
| a torch to a sail, damp wood, a calm | 3 s | 15 s | 23 s | 20 s | 2.5 min | 14.0 min | 15.3 min | 9899 by 15.3 min |
| a torch to a sail, damp wood, a fresh wind | 3 s | 15 s | 22 s | 20 s | 2.3 min | 12.5 min | 13.5 min | 9857 by 13.5 min |

In rain:

| the start | first smoke | first flame | a square metre burning | smoke ahead of it | a tenth caught | half | most | caught at the end |
|---|---|---|---|---|---|---|---|---|
| the galley fire spilt, dry wood, rain | 0 s | 42 s | 1.1 min | 1.1 min | 4.6 min | never | never | 4388 by 18.5 min |
| a torch dropped on deck, dry wood, rain | 5 s | 22 s | never | never | never | never | never | 0 by 1.0 min |
| a lantern dropped in the hold, dry wood, rain | 0 s | 0 s | 1.3 min | 1.3 min | 4.7 min | never | never | 4411 by 18.4 min |
| a torch to the stern room's wall, dry wood, rain | 5 s | 28 s | 1.1 min | 1.0 min | 4.8 min | never | never | 4411 by 19.6 min |
| lightning at the masthead, dry wood, rain | 0 s | 0 s | never | never | never | never | never | 0 by 10 s |
| a torch to a sail, dry wood, rain | 3 s | 12 s | 16 s | 14 s | never | never | never | 136 by 8.6 min |

## Fought: one and two with buckets from the sea

Assumed, as X14's and X16's tables do (play has no bucket from the sea yet): a bucket every 8 s a sailor (lowered over
the side on its line, hauled 2.3 m, carried and thrown), soaking 0.5 m round where it lands (`bucketReach`, about 12
deck patches), thrown where it soaks the most burning patches; the first a round trip after the fight begins. Lost when
a tenth of her has caught. Dry wood, a calm.

| crew | the fire lit at once on the main deck | put out or lost | after | buckets | patches caught |
|---|---|---|---|---|---|
| 1 | 1 patches (0.06 m2) | put out | 8 s | 1 | 0 |
| 1 | 2 patches (0.13 m2) | put out | 8 s | 1 | 0 |
| 1 | 4 patches (0.25 m2) | put out | 8 s | 1 | 0 |
| 1 | 8 patches (0.5 m2) | put out | 8 s | 1 | 0 |
| 1 | 12 patches (0.75 m2) | put out | 8 s | 1 | 0 |
| 1 | 16 patches (1 m2) | put out | 16 s | 2 | 0 |
| 1 | 24 patches (1.5 m2) | put out | 56 s | 7 | 0 |
| 1 | 32 patches (2 m2) | put out | 1.1 min | 8 | 0 |
| 1 | 48 patches (3 m2) | lost | 3.3 min | 24 | 1321 |
| 1 | 64 patches (4 m2) | lost | 2.5 min | 18 | 1364 |
| 1 | 96 patches (6 m2) | lost | 2.1 min | 15 | 1359 |
| 1 | 128 patches (8 m2) | lost | 1.5 min | 11 | 1323 |
| 1 | 192 patches (12 m2) | lost | 1.1 min | 8 | 1329 |
| 1 | 256 patches (16 m2) | lost | 57 s | 7 | 1319 |
| 2 | 1 patches (0.06 m2) | put out | 4 s | 1 | 0 |
| 2 | 2 patches (0.13 m2) | put out | 4 s | 1 | 0 |
| 2 | 4 patches (0.25 m2) | put out | 4 s | 1 | 0 |
| 2 | 8 patches (0.5 m2) | put out | 4 s | 1 | 0 |
| 2 | 12 patches (0.75 m2) | put out | 4 s | 1 | 0 |
| 2 | 16 patches (1 m2) | put out | 8 s | 2 | 0 |
| 2 | 24 patches (1.5 m2) | put out | 16 s | 4 | 0 |
| 2 | 32 patches (2 m2) | put out | 20 s | 5 | 0 |
| 2 | 48 patches (3 m2) | put out | 32 s | 8 | 0 |
| 2 | 64 patches (4 m2) | put out | 44 s | 11 | 0 |
| 2 | 96 patches (6 m2) | put out | 1.7 min | 25 | 0 |
| 2 | 128 patches (8 m2) | lost | 1.8 min | 26 | 1349 |
| 2 | 192 patches (12 m2) | lost | 1.4 min | 20 | 1321 |
| 2 | 256 patches (16 m2) | lost | 1.1 min | 16 | 1328 |

How late they may start, counted from the first flame:

| crew | the start | the first flame | the fight begins after it | put out or lost | at | buckets | patches caught |
|---|---|---|---|---|---|---|---|
| 1 | the galley fire spilt | 42 s | 8 s | put out | 1.5 min | 2 | 0 |
| 1 | the galley fire spilt | 42 s | 23 s | put out | 2.1 min | 8 | 0 |
| 1 | the galley fire spilt | 42 s | 38 s | lost | 4.7 min | 25 | 1382 |
| 2 | the galley fire spilt | 42 s | 8 s | put out | 1.5 min | 1 | 0 |
| 2 | the galley fire spilt | 42 s | 23 s | put out | 1.5 min | 4 | 0 |
| 2 | the galley fire spilt | 42 s | 38 s | put out | 1.9 min | 8 | 0 |
| 2 | the galley fire spilt | 42 s | 53 s | put out | 2.4 min | 13 | 0 |
| 2 | the galley fire spilt | 42 s | 1.1 min | put out | 3.5 min | 25 | 2 |
| 2 | the galley fire spilt | 42 s | 1.4 min | lost | 4.3 min | 33 | 1327 |
| 1 | a torch dropped on deck | 22 s | 8 s | put out | 37 s | 1 | 0 |
| 1 | a torch dropped on deck | 22 s | 23 s | put out | 52 s | 1 | 0 |
| 1 | a torch dropped on deck | 22 s | 38 s | put out | 1.1 min | 1 | 0 |
| 1 | a torch dropped on deck | 22 s | 53 s | put out | 1.4 min | 1 | 0 |
| 1 | a torch dropped on deck | 22 s | 1.1 min | put out | 2.0 min | 4 | 0 |
| 1 | a torch dropped on deck | 22 s | 1.4 min | put out | 2.7 min | 7 | 0 |
| 1 | a torch dropped on deck | 22 s | 1.6 min | put out | 3.7 min | 13 | 2 |
| 1 | a torch dropped on deck | 22 s | 1.9 min | lost | 4.4 min | 16 | 1340 |
| 2 | a torch dropped on deck | 22 s | 8 s | put out | 33 s | 1 | 0 |
| 2 | a torch dropped on deck | 22 s | 23 s | put out | 48 s | 1 | 0 |
| 2 | a torch dropped on deck | 22 s | 38 s | put out | 1.1 min | 1 | 0 |
| 2 | a torch dropped on deck | 22 s | 53 s | put out | 1.3 min | 1 | 0 |
| 2 | a torch dropped on deck | 22 s | 1.1 min | put out | 1.6 min | 2 | 0 |
| 2 | a torch dropped on deck | 22 s | 1.4 min | put out | 2.1 min | 5 | 0 |
| 2 | a torch dropped on deck | 22 s | 1.6 min | put out | 2.6 min | 9 | 0 |
| 2 | a torch dropped on deck | 22 s | 1.9 min | put out | 3.2 min | 14 | 1 |
| 2 | a torch dropped on deck | 22 s | 2.1 min | put out | 4.2 min | 26 | 10 |
| 2 | a torch dropped on deck | 22 s | 2.4 min | lost | 4.9 min | 32 | 1319 |
| 1 | a lantern dropped in the hold | 0 s | 8 s | put out | 20 s | 1 | 0 |
| 1 | a lantern dropped in the hold | 0 s | 23 s | put out | 31 s | 1 | 0 |
| 1 | a lantern dropped in the hold | 0 s | 38 s | put out | 46 s | 1 | 0 |
| 1 | a lantern dropped in the hold | 0 s | 53 s | put out | 1.0 min | 1 | 0 |
| 1 | a lantern dropped in the hold | 0 s | 1.1 min | put out | 1.7 min | 4 | 0 |
| 1 | a lantern dropped in the hold | 0 s | 1.4 min | put out | 2.3 min | 7 | 0 |
| 1 | a lantern dropped in the hold | 0 s | 1.6 min | lost | 4.2 min | 19 | 1331 |
| 2 | a lantern dropped in the hold | 0 s | 8 s | put out | 20 s | 1 | 0 |
| 2 | a lantern dropped in the hold | 0 s | 23 s | put out | 27 s | 1 | 0 |
| 2 | a lantern dropped in the hold | 0 s | 38 s | put out | 42 s | 1 | 0 |
| 2 | a lantern dropped in the hold | 0 s | 53 s | put out | 57 s | 1 | 0 |
| 2 | a lantern dropped in the hold | 0 s | 1.1 min | put out | 1.2 min | 1 | 0 |
| 2 | a lantern dropped in the hold | 0 s | 1.4 min | put out | 1.7 min | 4 | 0 |
| 2 | a lantern dropped in the hold | 0 s | 1.6 min | put out | 2.3 min | 10 | 0 |
| 2 | a lantern dropped in the hold | 0 s | 1.9 min | lost | 5.0 min | 46 | 1338 |
| 1 | a torch to the stern room's wall | 28 s | 8 s | put out | 43 s | 1 | 0 |
| 1 | a torch to the stern room's wall | 28 s | 23 s | put out | 58 s | 1 | 0 |
| 1 | a torch to the stern room's wall | 28 s | 38 s | put out | 1.8 min | 5 | 0 |
| 1 | a torch to the stern room's wall | 28 s | 53 s | lost | 4.0 min | 19 | 1332 |
| 2 | a torch to the stern room's wall | 28 s | 8 s | put out | 39 s | 1 | 0 |
| 2 | a torch to the stern room's wall | 28 s | 23 s | put out | 54 s | 1 | 0 |
| 2 | a torch to the stern room's wall | 28 s | 38 s | put out | 1.4 min | 4 | 0 |
| 2 | a torch to the stern room's wall | 28 s | 53 s | put out | 2.2 min | 13 | 0 |
| 2 | a torch to the stern room's wall | 28 s | 1.1 min | lost | 4.1 min | 37 | 1323 |

**The largest fire beaten:** one with a bucket, 32 patches (2 m2) lit at once; two, 96 (6 m2). **The latest start that
wins**, after the first flame: the galley 23 s (one) and 1.1 min (two); a torch on deck 1.6 and 2.1 min; a lantern in
the hold 1.4 and 1.6 min; the stern room's wall 38 and 53 s (fire climbs a wall twice as fast).

## The raft and the village canoe, by the same numbers

the raft, nobody fighting, 30 minutes at most; 295 of her patches above the sea; a torch burns 60 s where it lies or is held; sun 0.5 (none in rain), a fresh wind 9 m/s; most is 75 %

| the start | first smoke | first flame | a square metre burning | smoke ahead of it | a tenth caught | half | most | caught at the end |
|---|---|---|---|---|---|---|---|---|
| a torch dropped on deck, dry wood, a calm | 7 s | 57 s | 2.0 min | 1.9 min | 2.2 min | 2.9 min | 3.1 min | 226 by 3.1 min |
| a torch dropped on deck, dry wood, a fresh wind | 7 s | 57 s | 2.0 min | 1.9 min | 2.2 min | 2.9 min | 3.1 min | 226 by 3.1 min |
| a torch dropped on deck, damp wood, a calm | 7 s | never | never | never | never | never | never | 0 by 30.0 min |
| a torch dropped on deck, damp wood, a fresh wind | 7 s | never | never | never | never | never | never | 0 by 30.0 min |
| a lantern dropped amidships, dry wood, a calm | 0 s | 1 s | 1.0 min | 1.0 min | 1.3 min | 1.9 min | 2.1 min | 226 by 2.1 min |
| a lantern dropped amidships, dry wood, a fresh wind | 0 s | 1 s | 1.0 min | 1.0 min | 1.3 min | 1.9 min | 2.1 min | 226 by 2.1 min |
| a lantern dropped amidships, damp wood, a calm | 0 s | 11 s | 1.7 min | 1.7 min | 2.1 min | 3.5 min | 3.7 min | 226 by 3.7 min |
| a lantern dropped amidships, damp wood, a fresh wind | 0 s | 11 s | 1.7 min | 1.7 min | 2.1 min | 3.4 min | 3.6 min | 223 by 3.6 min |

the raft, nobody fighting, 8 starts: the middle start a tenth 2.1 min, half 3.1 min, most 3.3 min; the first most at 2.1 min; most in 6 of 8


the raft, a lantern dropped amidships, dry, a calm, one with a bucket from 30 s after the first flame: put out at 39 s, 1 buckets, 0 of 295 caught


the village canoe, nobody fighting, 30 minutes at most; 166 of her patches above the sea; a torch burns 60 s where it lies or is held; sun 0.5 (none in rain), a fresh wind 9 m/s; most is 75 %

| the start | first smoke | first flame | a square metre burning | smoke ahead of it | a tenth caught | half | most | caught at the end |
|---|---|---|---|---|---|---|---|---|
| a torch dropped on deck, dry wood, a calm | 4 s | 16 s | 53 s | 50 s | 54 s | 1.4 min | 4.0 min | 127 by 4.0 min |
| a torch dropped on deck, dry wood, a fresh wind | 4 s | 16 s | 53 s | 50 s | 54 s | 1.4 min | 4.0 min | 127 by 4.0 min |
| a torch dropped on deck, damp wood, a calm | 4 s | 20 s | 1.3 min | 1.3 min | 1.3 min | 2.3 min | 5.3 min | 126 by 5.3 min |
| a torch dropped on deck, damp wood, a fresh wind | 4 s | 20 s | 1.3 min | 1.2 min | 1.3 min | 2.2 min | 5.2 min | 126 by 5.2 min |
| a lantern dropped amidships, dry wood, a calm | 0 s | 0 s | 38 s | 37 s | 38 s | 1.2 min | 3.8 min | 126 by 3.8 min |
| a lantern dropped amidships, dry wood, a fresh wind | 0 s | 0 s | 38 s | 37 s | 38 s | 1.2 min | 3.8 min | 126 by 3.8 min |
| a lantern dropped amidships, damp wood, a calm | 0 s | 4 s | 1.1 min | 1.1 min | 1.1 min | 2.0 min | 5.1 min | 126 by 5.1 min |
| a lantern dropped amidships, damp wood, a fresh wind | 0 s | 4 s | 1.1 min | 1.0 min | 1.1 min | 2.0 min | 5.0 min | 126 by 5.0 min |

the village canoe, nobody fighting, 8 starts: the middle start a tenth 59 s, half 1.7 min, most 4.5 min; the first most at 3.8 min; most in 8 of 8


the village canoe, a lantern dropped amidships, dry, a calm, one with a bucket from 30 s after the first flame: put out at 1.3 min, 6 buckets, 0 of 166 caught


The raft (295 patches above the sea, logs of mast timber) is lost in 2.1 to 3.7 min, a damp raft never catches from a
torch; the canoe (166) in 3.8 to 5.3 min. They burn at the ship's pace over a few metres, and one with a bucket from
30 s after the first flame saves either.
