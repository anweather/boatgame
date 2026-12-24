# What gave the towns away (#1709)

Ten towns, three pictures each from where a player stands: the quay as one lands, the liveliest street, somebody's room. An agent told nothing said what each thing looked like;
what most towns shared was mended at its root; three times. **Look first at** `chalk.jpg`, `cliffs.jpg`, `ships.jpg`, `cone.jpg`: before on the left, after on the right.
`by-the-hour.jpg` is four of them in the morning, at noon and in the evening, before over after. No Unity was here: all pictures are the kit bench's, the quays and streets as laid light for play.

## The eight that came up most, and their roots

| | What strangers called it | Why | The mend |
|---|---|---|---|
| 1 | wood: plastic, clay, crayons | A look without a painting of its own is one flat colour. Chalk, salt, bone and the cone had none painted at all | Every plain look says what stuff it is, and is laid with that stuff's grain (`KitGrain`, `GrainPaint`), after thinning, so for no triangle, in the colour it had |
| 2 | stone, plaster, salt, floors: paper, vinyl, card | the same | the same: rough stone, lava, chalk, salt, plaster, and flint in its mortar |
| 3 | thatch and turf: folded card, cheese | the same | the same: straw down the slope, turf in tufts |
| 4 | bone: marshmallow | the same | the same: pores, stains, splits |
| 5 | cloth, hide, rugs, bushes, glass: card, plastic | the same | the same: a weave, creases, leaves over leaves, light gathered low in the glass |
| 6 | flames: ice-cream cones, paper | one colour from foot to tip | white at the root, red at the tip. Where a hearth's flames are the bench's own stand-ins they are as they were |
| 7 | striped planks and slabs, camouflage | each piece another flat tint | the grain gives each piece its own tones, so the tint is no longer all one sees |
| 8 | black boxes in and under houses | the dark behind a window was sized by its light, up to 11 m wide, and stood out through the walls | it stays inside the room. In the chalk town whole houses had been black |

Of one town only: the cliffs' far rock lost its beds when a crowded view drew it in (it keeps them), its white and brown squares ended in lines (they drift into each other), its rug was
stone tiles; the stilts' white discs on their posts were rat guards of shell (now leaf); the chalk town's thatch had square patches.

## Left, worst first

1. ~~The fjord town's houses are empty inside.~~ They are lived in now: `fjord-rooms/` (the room in `fjord.jpg` is the one before).
2. **The fjord's cliffs** and the giant's near hill are big flat facets.
3. **Lamps indoors burn the ceiling white** (bone worst, ships' stalls at night). By the bench's own sum of lamp light: look in Unity first.
4. Things whose *shape* is wrong: the bone town's wall of eggs, stiff flags, awnings and nets, origami birds, the salt heap and the stepped blue dome, table ropes like sticks, the ships' bed, the caps' floating stairs and pill embers.
5. Roads and open ground are a blur, people are dolls, water swirls like marbled paper: the bench's stand-ins, not judged here.

## Taking them again

`node tools/kit-bench/scenes.mjs docs/design/studies/what-gives-it-away/towns/streets.json <folder> --thin --fine 1`, and `rooms.json` without `--thin`. Tests: `KitGrainTests`.

## Cost

Triangles as before in nine towns (within half a percent at every level near a player). The chalk town has 31% more near to, for its houses are drawn where black boxes hid them; its worst
sight in the places measured is 83,000 of 150,000 allowed. Drawn from one sheet a town asks for fewer draws (302 to 101, 264 to 110, 183 to 65). **A kept town (`-town`) asks for more:** each grained look
is a draw of its own there, so only the three widest looks of a cell get it, near draws all over town 123 to 279 (salt), 65 to 194 (bone), 210 to 273 (stilts). Drawing a kept town from its
sheet would take them away. More corners in memory: 1% to 11%. Not measured on a card.
