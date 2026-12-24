# Storms far off are clouds, not cut-outs (#1518, brief 269)

All pictures are the sky bench's: no sea is drawn, and nothing here has been seen in Unity.

![Before beside after](before-after.jpg)
![More of after: noon, a hill, sunset behind one, dusk, night, lightning](after-more.jpg)
![The approach, 60 to 14 km](approach.jpg)

**The way chosen.** One solid shape walked to its skin in at most 7 bare and 9 noisy strides, drawn in the clouds' own pass. Mending the flat drawing could not give folds that hide and
shade one another, which is what made it a sticker. The other two were not tried: the march's step out there is a third of a tower, and a picture taken every few seconds needs a
target, a camera and a moment when it changes. In the skybox the new shape cost three to four times the old; in the clouds' pass (a sixteenth of the pixels a frame, kept) it is cheaper.

**Costs** (1920x1080, lavapipe, so only against each other; the storm's share is a small difference of noisy numbers):

| A frame | Before | After |
|---|---|---|
| one great storm adds | about 30 ms | about 10 ms |
| three add | about 130 ms | about 20 ms |
| no storm: the clouds' pass | 146 to 151 ms | 147 ms |
| the player's skybox, every look, cycles by Mesa's compiler for AMD | 18542 | 11669 |
| the clouds' trace, the same | 115811 | 123059 |

The trace's cycles are the whole code's, most of it stepped over with no storm. Its registers stay at 256.

**Strangers** (three fresh agents, not people, told nothing): "a single towering thunderhead", "a tall, billowing storm tower at sunset", "a big anvil-topped storm cloud at sunset, far off".
Against it: twice "a nuclear mushroom cloud" (the sunset with a bank across the stem; the cap was then thickened and joined to the tower, and the last stranger said it of the dusk), "a smoke
or ash plume" of the small one at sunset, feet that "dissolve" or "float", and the lightning "the worst", for a near cloud that cannot be seen by night bites a piece out of it.

**Not right yet:** the small storm's foot at sunset goes a murky green grey; the feet may be too faint; three storms before the sun let its disc through their rain; from 20 to 17 km the marched
storm's crisper heads can be seen growing inside the soft shape, over kilometres and with no jump.
