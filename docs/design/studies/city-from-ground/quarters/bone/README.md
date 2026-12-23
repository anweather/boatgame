# The bone city's landing quarter

One quarter of the bone city made right on one ground, before any whole city: what a sailor meets first. 45 buildings on a
hand-shaped bay, drawn by the game's own plain code and pictured with no Unity (`tools/kit-bench/README.md`, its `scene`).
The six kinds of building against the guide, line by line: `kinds.md`. The plan from above: `plan.png`.

**Look first at** `from-the-sea-low-sun.jpg` and `inside-the-old-one-noon.jpg`.

## Coming in and walking up

From a boat 300 m out: one great white ribcage alone on the skyline, its backbone bristling, a bone skull's snout beside it,
and a line of ribs climbing the hill under it to a low brown town of humps. A black chimney stands at the west end. You land on
a quay of whole vertebrae, and a whale's jaw stands over the foot of the street with the rib hall framed in it. The street
bends, a loft hides the hall, the market opens. A lane too narrow for two carts goes in under a kelp roof, dark, and comes out
at the listeners' well with the hall over you. Then up inside the Old One, a whale still lying in the hill: his vertebrae are
the steps, his ribs the roof; half way the kelp closes over you again; at the top his skull looks out over the bay. One more
flight, and the hall's mouth.

## The ground

`Grounds/BoneLandingGround.cs`, 460 m square, no seed; north is the sea. White beach and flat working shore at 2 m, a bank, the
market's bench at 8 m, a slope, the brow at 26 m, the skull behind it at 31 m. A backbone of ground from the brow to the landing
carries the spine and the Old One. A cleft west of it parts the works' side from the houses. The west runs low to the tail; the
east meets the sea in bone cliffs. Streets and level places are graded into it, so no street lies across a slope.

## The five

- **Paths, each plain by its width and what lines it:** Kevak Spine (5.4 m, paved in bone, 1 in 12) from the quay to the market;
  the well lane, the Old One's stair and the brow stair on to the hall; Hata Road (4 m, 1 in 8), the way round for what is too
  heavy for a stair; Salok strand (4.4 m, trodden sand) to the works; Newa lane (2.1 m) through the poor's huts back to the
  well; Pos lane (3.2 m) through the houses down to the drying beach; Comb lane (1.7 m), the narrowest; the Fish steps, the
  garden path, the brow walk and the drying beach's path. All loop: none ends at nothing.
- **Edges:** the quay's face; the cleft between the works' side and the houses; the walls of vertebrae that hold the yards and
  gardens; the brow and its rail.
- **Quarters:** the landing (the inn, the quay-keeper); Salok works (vaults of bone, pots and smoke, boats, ribs in stacks);
  Newa (round huts, worn grey, nets and cooking rings); the market; the ribs (humped houses gable to narrow lanes, lines strung
  between them); the brow (the rich: oiled ribs, red-brown rye, space between them).
- **Nodes:** the landing, the market, the listeners' well, the look-out, the hall's yard.
- **Landmarks:** the rib hall, seen from the boat and the landing and lost and found again three times on the walk; the jaw gate; the
  Old One and his skull; the try-works' chimney.

The rulings it keeps: the spine along the backbone, the rib hall on the brow above the bay, works and poor to the west.

## Rounds

1. **First pictures.** The hall lay side-on to the sea and read as a row of columns; the houses stood about on a lawn; the kelp
   read as slates; the worn bones lost their shape.
2. **Turned and filled.** The hall turned so its mouth faces the bay; yards, fences, yard walls and planted beds behind the
   houses, trodden earth about them; the kelp in narrower, longer, ragged strips. Found: a house hid the hall from the landing.
3. **Narrower and fuller.** Comb lane's houses drawn in to it and lines strung across; gardens stepped up the slope below the
   brow; stalls, cooking rings. The tests then found a house in a street, two houses in each other, beds undercut by yards,
   doors that met their own kelp, and that the hall was never once out of sight.
4. **Hidden and shown.** Two stretches of the way up roofed in kelp and a taller loft at the street's bend; every door made to
   open; the empty side of the spine made a drying ground.
5. **Inside, and out over it.** The hall's floor raked and matted; the Old One's cut vertebra given its canal; a rib that
   stood in the view from the brow taken away; nets that read as mud made again.
6. **Low sun.** A hole over each hut's porch closed; the jaw gate raised so the hall stands clear under its lamps. The whole set
   taken again at noon and in a low sun.

## What is weak

- **The kelp still reads as strips of board near to**, more than as weed. It wants a painting of its own, or the thatch's blades.
- **The slope between Newa and the houses, and the hill above the look-out, are bare.** Right for a hill of bones, but the town's
  west half looks thin from above.
- **Most houses hold no one:** the rooms are empty; nobody walks here; the smoke is not drawn.
- **The market** is all arches; from its middle the shops hide behind them.
- **Everything stands still** and the bench's ground, water and sky are stand-ins: judge shapes, never the ground.
- **Cost:** about 1.5 million triangles whole and 0.55 million plain (the test prints each kind), against D53's 150,000: it
  needs its distance levels. The yards' walls alone are 0.3 million whole.

## For the user to decide

What the guide says, and what this quarter does instead:

1. **Main streets 12 m wide, lanes 4 m.** Here 5.4 m and 1.7 to 3.2 m. Recommended: narrower everywhere; the houses are 3.5 m high.
2. **Ribs meet at the ridge.** Here they cross and stand half a metre or more proud. It is the city's outline. Recommended: yes.
3. **The rib hall is one even row 17 m high.** Here it swells and falls as a whale's ribcage does, 9.6 to 17.2 m.
4. **The Old One** is new: a whale left lying in the hill, the way up through him. Recommended: the city's one wonder, once only.
5. **The way up runs under kelp in two places**, so the hall can be lost and found.
6. **The try-works' chimney is 9.4 m** (the guide: 5.5), so it reads from the sea. The jaw gate is 8 m (5.6).
7. **Whale boats** of bought plank with a bone stem: the guide says the city has no small boat of its own.
8. **The loft stands 5.2 to 6.1 m** (the guide: 4.5 to 5.4).

## What a builder with Unity does next

1. Compile (`node tools/make/compile.mjs build`); nothing here has been compiled by Unity.
2. `node tools/measure/city/ground.mjs <folder> --biome bone-landing` at noon and golden hour, beside these pictures.
3. Look first at the street's bone paving (here one colour a face), the palette's rye and lichen, the kelp's paint.
4. Walk the way up: the stairs are drums over a graded slope and have no colliders of their own.
5. Give it distance levels, then smoke at the try-works, the inn and the huts, then furniture and people.
