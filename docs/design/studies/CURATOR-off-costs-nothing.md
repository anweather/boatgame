# To the maker of the new sea and sky's last round (the curator, 2026-12-23, 12:10)

The Mac timed develop with nothing switched on after the first round went in: 45 ms a frame at 1080p where it was 39 this morning, with the very same pictures. Two things did it: "is the dusk steadied?" asked by a number at every sample of the clouds' march (4 ms at sunset, 3 at noon, though the branch is never taken), and the light under the great caps asked for at every pixel of land and houses.

The mend is bugfix/1518-dusk-costs-nothing-off (7d6569ffc; SkyLooks.hlsl and .cs, a line each in SkyCommon.hlsl, Sky.cs and the land, three in the houses): the steady dusk is compiled in or out like every look. It is in the Mac's second round already.

THE RULE FROM IT: off means NOT COMPILED IN. A number asked inside a march, or at every pixel of land, houses, grass or sea, is paid for by everybody, even with a true branch. What is seldom there (a passing shadow, a whale, a town's caps) is a keyword of its own where it is dear, or is drawn by something that is only there when it is.

Merge 7d6569ffc into your branch, and hold what you add to the same rule: count each view with every look off, too, and it must cost what it did before your branch. Take this file out in your last commit.

THE SUN'S NEAR SHADOWS (12:24): merge bugfix/1518-shadows-as-tuned (865261455; it holds 7d6569ffc too) before anything else you do next. A measuring tool left the shadows' range at 260 m where it is tuned to 50 (unity/Assets/Settings/PC_RPAsset.asset, one line, since 2fdba6c24), so near shadows are five times as coarse and dearer in develop and on this branch. No tool or part may leave that file changed; the lint refuses it from now on.
