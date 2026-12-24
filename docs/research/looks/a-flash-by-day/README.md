# A flash within a storm by daylight (brief 377)

All pictures are the sky bench's, at a flash's brightest moment; nothing here has been seen in Unity.

![Noon, 17:36, 18:18, 22:00, and 25 km off at noon](before-after.jpg)

**Was it so in the game too?** Yes, milder than on the clouds' page. By day a flash near the storm's edge burnt a white bar along the cloud's base and washed the whole dark body pale; the page whitens the whole tower.

**Why.** The sun and the sky are drawn by how wide the eye is open (`Sky.Adapt`: 1 at noon, 1.03 at 17:36, 8 from soon after sunset). The flash was not: it was as bright at noon as at midnight.
Now it is (`FlashSeen`): whole when the eye is widest, an eighth at noon. So by day a faint lighter patch, at 18:18 and by night as it was, by the same numbers, and no step between. It is one number set once a frame; the clouds, the rain
under them, the far storm and the far flash on the water all take it from there. The far storm's shader squares the flash's colour, so it takes the share out once (`_FlashColor.a`).

**Left as they were:** the light a near strike throws on the sea and the boat (`_SeaFlash`, `_SeaFlashAt`, the lamp) and the bolt itself: those are not the glow within a cloud. By the same reckoning they are too bright by day; not drawn, not judged.

**The clouds' page is not mended here.** From under the clouds it draws the flash by a sum of its own (`flash` in `tools/walk-page/page/cloudlayer.js`, given by `flashed` in `clouds.js`), and those files are on `look/stand-over-a-storm`, not on this branch.
There `flashed` should multiply its colour by `FlashSeen.Share` of the hour's eye, `_Adapt / 8`; `heartsOf` and the view from above take the same colour. When that branch meets this one, its lightning from above (`_FlashHearts` times `_FlashColor`) is dimmed by day in the game by this rule: look at it once by day.

**Drawn by** `sky-bench draw --hour <h> --yaw 135 --pitch 14 --month 0.5 --weather storm=14@135:0.8 --set _FlashColor=<1.584,1.804,2.2 times the share>,<share> --set _FlashPlace=8587,2100,-7760,0`.

**Proved:** every one of the sky's 638 tests but the long ones, `FlashSeenTests` among them; `unity-compile` with the clouds' shader; lint. It merges with `stack/1224-after` as of 08ad361cd with no clash.
