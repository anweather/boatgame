# A cliff with relief: the core's function and how it reads (C171, its core half)

**Taken out of the code** (#1045, 2026-12-23): nothing ever used `CliffRelief`; the game's cliffs with relief are the
broken cliffs (#1660). `CliffRelief`, its tests and its tool are in git's history before that date; the study stays as
the record of how the picture was read.

The user gave two pictures on 2026-12-10 "for inspiration ... on cliff and shadows". They are on the PC, not in the
repository (`unity/Builds/pictures/inspiration/cliff-pair.jpg`). This study is the core half of C171: one plain
function, `CliffRelief` (`unity/Assets/Boat/Scripts/IslandMaker/CliffRelief.cs`, how to use it in
`unity/docs/islands-and-land.md`, "A cliff's relief"), drawn by a small renderer in the core. Nothing in the game
calls it yet: no number, fingerprint or plan moves.

## The user's picture, as read (no copy of it here)

The curator's reading of the left of the pair, the one the task aims at:

- **Relief, not paint.** A few deep upright clefts are cut into the face. They are dark because they are in shade,
  and the ledges between are lit. The top edge is broken.
- **Three sizes that agree.** The headland's form is big. Below it, level beds a metre or two thick run the length of
  the face, crossed by upright joints, so the rock breaks into blocks. Below that is the stone's grain.
- **Its foot and its top.** Fallen blocks lie in the water. A darker band marks the water's mark. Trees stand back from
  the lip, with scrub at the edge.
- The right of the pair has many even upright streaks. It is finer, but it turns to corduroy. The task wants the
  left's large forms with the right's beds.

The left column of every sheet is a plain drawing of that reading, not the photograph: flat buff rock, level bed
lines, a lighter ledge on every fourth bed, four dark clefts, a stepped top with scrub at the lip, blocks at the foot
and a dark band at the water.

## What the function gives

`new CliffRelief(rock, seed, length, height)`; `Depth(along, up)` is metres into the face (positive) or out of it.

| Size | What | Numbers |
|---|---|---|
| The form | the headland's swell, and a **panel** between each two clefts set in or out as one | 1 m over 90 m; panels up to 0.7 m and leaning |
| Beds and blocks | **bedded**: level beds 1 to 2 m thick, soft ones set back 0.7 to 1.3 m, a few hard ones out as **ledges** up to 1.2 m; joints in runs of 2 to 4 beds, 2.5 to 5.5 m apart, a third of them open; a block in 30 fallen out. **granite**: sheets 3 to 6 m thick curving across the face, the lower lip of each standing out, cross joints 4 to 8 m apart, a fifth of them open. **basalt**: columns 0.8 to 1.4 m wide in flows 8 to 14 m thick, set in and out in groups of about 7 m, a set-back **flow top** under each flow | |
| Clefts | 28 to 75 m apart, 4 to 10 m wide (basalt 3 to 7), cut 2.8 to 3.8 m back, on a joint, two in five from part way up | deeper than any ledge stands out (tested) |
| The grain | level laminae in sediment, a coarse crystal in granite, a fine one in basalt | 5 cm at most |
| The top | whole beds gone in runs of tens of metres, a block in five chipped one bed more, notched over every cleft; granite's rounded | |
| The foot | 2 to 5 blocks under every cleft and one about every 20 m between, each the size of the block it came from (capped at 6 m), farther out the higher it fell | |
| The ends | the relief fades over 12 m to the height map's face; never more than 0.5 m off it in the last 1.5 m | tested |

All of it stays within 5 m in and 2.5 m out. On a 400 m face of seed 7 the tests print: 7 or 8 clefts 2.8 to 3.6 m deep;
ledges out 1.16 m (bedded), 1.03 m (granite), 0.58 m (basalt); 40 to 48 fallen blocks. The tests are
`core/Tests.Islandmaker/CliffReliefTests.cs`: the same seed gives the same face bit for bit; the beds are level and
unbroken; every cleft is deeper than a ledge stands out; the three sizes nest; no step where the face meets the height
map; the top is broken and deepest over the clefts; the fallen blocks are sized from the face's joints.

## The pictures

`dotnet run --project core/Islands -c Release -- cliff-relief <folder> 1` (about 7 minutes on 4 cores; PNGs, kept
here as JPEGs). Each sheet shows one rock: a sea cliff 1 km long and 40 m high, seen square-on from a boat's eye 3 m up,
60 degrees across. Its columns are the reading, then 50 m, 200 m and 800 m off, aimed at the cleft nearest the middle.
Its rows:

1. Noon (sun 55 degrees up, raking from the left), drawn as the game would: the sun's shadows only at 50 m, where the
   game draws them, and past that only the face's own shading (its normal and how open it is to the sky).
2. Noon with the sun's shade read from the function itself, in eight steps toward the sun (marked with a yellow dot),
   at every distance. This is what C171's step 3 promises: a painted face that carries the cleft's shade.
3. and 4. The same in a low sun (9 degrees up, from the left).

- `bedded.jpg`: level-bedded sediment.
- `granite.jpg`: granite's sheet joints.
- `basalt.jpg`: basalt's columns.
- `relief.jpg`: the depth of 200 m of each face (dark is in, pale is out; the red line is where the section below it is
  cut, 22 m up), with the sky above its broken top.

## What reads, and what still reads as paint or a wall

Looked at honestly:

- **At 50 m it is relief.** The bedded face is the best of the three. It has level beds with lit ledge tops and shaded
  partings, blocks between joints, a cleft whose shaded wall faces the sun's other side, and blocks in the water at its
  foot. In a low sun its shade from the function (row 4) is close to the true shadows (row 3). Granite reads as curved
  slabs. Basalt reads as columns in two flows.
- **At 200 m the clefts are thin.** A 6 m cleft on a 40 m cliff seen 60 degrees across from 200 m is about 12 pixels
  of 480. It reads as a pale edge and a dark line, not the reading's broad dark slot. The reading's framing, a face
  filling the picture, is a boat about 70 m off, or a narrower lens. Without the sun's shadows (rows 1 and 3) a cleft's
  back wall faces the boat and is lit like the face, so the cleft hardly darkens. The function's own shade (rows 2 and
  4) helps clearly in the low sun and little at noon. The darkness the reading has must come from the paint: an
  openness (how much sky a place sees) read from the function, darker than any normal gives, and the sun's shade.
- **At 800 m it is a band** a few pixels high. It is the far shape's colour and the panels' faint stripes, nothing
  more. That is right for a far level (D53), and the far shape need not change.
- **It still reads as a wall in places.** The study's face is a vertical plane 40 m high everywhere. In the game the
  height map gives the face its lean and its height changes along it, and this picture has neither. Its top is broken
  only by a few metres, so from 200 m the lip looks nearly level and the panels between clefts look like even blocks
  of masonry. The bedded face's beds are too even in tone and spacing, and its open joints line up like brick courses.
  Granite's cross joints still make a grid at 50 m. Basalt's columns turn to the corduroy the user warned of from
  200 m, and its fallen column pieces are too small to see.
- **What is not in it at all:** colour. No water streaks, stains, lichen, wet foot or scrub and trees at the lip; the
  water's mark is only a darker tone. These are the paint's (step 3) and the foot and lip's (step 4) in Unity. The
  fallen blocks are plain boxes.

What would help, before or with the Unity half:

- clefts fewer and wider where the face is seen from a boat, or tied to the face's size;
- a top that drops by tens of metres in places, not a few;
- beds of uneven tone with a soft band now and then, and joints that do not line up;
- an openness term the paint reads, so a cleft is dark at 200 m in any sun.

## What the Unity half must still do (C171's Build steps 2 to 5)

2. **The cliff skin.** Where the plan says cliff, a mesh of its own at a finer step than the ground's, pushed along the
   face's normal by `Depth`, its top at `Top`, joined to the ground at its ends with no gap (the function is 0 there).
   Where a foot or hull would meet it differently from the height map by more than 0.5 m, the solid ground must follow
   the skin (a collider of the skin, or the height map lowered there), measured, not looked at. A face's frame (where
   `along` starts, which way is up and out) must come from the plan's cliff line. Nothing here says how to find it.
3. **The paint from the same function.** A painted crack must lie in a cut cleft. The paint carries the cleft's shade
   and the ledge's lit top for the distance past the skin and the sun's shadows: the openness and an eight-step march
   to the sun, as row 2 and row 4 here. Its colour is the streaks, stains and the water's mark, from `BlockAt` and
   `bedBottoms` so the colour bands follow the beds.
4. **The foot and the lip.** The `fallen` blocks as rocks in the water at their sizes. The water's mark as a band. Scrub
   at the lip and trees set back from `Top`.
5. **Distance levels.** The skin near, the shading alone past it, the far shape unchanged; triangles and draws counted
   near, mid and far; the bench within its lines. Then the Done-when pictures on the coastal and fjord test grounds and
   a game island's sea cliff, beside the user's picture, and the user's look.
