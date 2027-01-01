# The cliffs' edges are worn too (brief 711)

**No Unity was here.** Every picture is the game's own shaders on the ashore bench. Nobody has seen this in the game, and no graphics card has timed it.

## In short

1. **The cliff city's rock is clearly better.** Its loose stones and blocks are round and chipped, in the light and in the outline. Blind readers chose it 6 times of 6.
2. **The wild cliffs change little.** Their edges are soft in the light within 34 m, but **their outline is still not cut**. I had it cut, and readers named slits, torn strips and lit lines, so I took that back.
3. **The spike at a loose rock's peak is mostly gone.** In one of the two views a small point is left.
4. **Working out the loose rocks' edges takes about half the time:** some 240 ms at home where it was 460 on the same machine.
5. **Near a cliff a dot costs 2 to 6% more sums.** The triangles are the same.

**Look first at** `2-before-and-now.jpg`, `3-wild-cliffs-two-to-twelve-metres.jpg`, `6-what-is-still-wrong.jpg`.

## What was asked

| | asked | now |
|---|---|---|
| 1 | the edges of the broken cliffs (656) and the cliff city (681), by light | yes, on the finest skin: within 34 m |
| 1 | by outline against the sky, within 40 m | **only stones that stand alone**, within 34 m. Not the cliff itself |
| 2 | the spike, and the slits of sky between two blocks | the spike mostly; the slit at the front block in `5-no-spike-at-the-peak.jpg` is still there |
| 3 | the making time under a half | about a half, and it varies from run to run (208 to 263 ms, before 448 to 464) |
| 4 | beside photographs, 2 to 60 m, noon and low sun | 2 to 25 m drawn. **60 m was not drawn:** nothing of this is in the picture past 34 m |
| 4 | every new look beats today's | **no:** it wins or is level in 11 views of 12, and loses in one |
| 4 | the sums a dot, before and now | below |

## How it works

- The cliff's small triangles do not follow its edges. So each triangle is told the planes of up to four faces beyond the sharp edges near it, and how wide each edge may wear (`CliffEdges`, `CliffEdgesAgreed`, `CliffPlane`).
- **A stone that stands alone**, closed all round, is cut as 697 cuts a loose rock: the look is followed in to the worn stone, and where it passes out again nothing is drawn.
- **The cliff's own skin** is only lit as if its edges were round. It has inner corners and open sides, and a cut there looks into the rock.
- It has two words of its own in the cliffs' shader. Farther skins, other rock and low detail keep the plain form, with none of this compiled in.
- **The peak:** where one face was worn less than the next, the drawn corner now goes in as deep as the deepest. What one stands on does not move.

## What the readers said

Three fresh AI readers a round, told nothing, sides mixed. They are not people. I changed the rock after each round.

| Round | What was shown | New chosen |
|---|---|---|
| 1 | outlines cut everywhere | 12 of 30; cliff city 8 of 9, **wild cliffs 4 of 21** |
| 2 | only lone stones cut, the skin still followed in | 17 of 30; cliff city 6 of 6 |
| 3 | the skin in light alone, and two pairs of the loose rock's peak | **17 for the new, 4 for the old, 15 saw no difference** |

In round 3 three of the four votes for the old went to one granite view, for a bluish patch. I made it fainter afterwards, and **no reader has seen that last version**.

## What it costs

| | before | now |
|---|---|---|
| Sums a dot of rock, 18 views where the same rock is counted | 7,336 to 12,016 | 1.7% to 5.7% more |
| Triangles | | the same |
| A corner of the finest skin on the card | 20 bytes | 52 |
| Ten chunks of finest skin round a wall | 190 to 349 KB | 506 to 937 KB |
| Working out a chunk's edges, on a worker | 0 | 4 to 7 ms, beside 13 to 21 ms for the chunk |
| A near corner of a loose rock | 80 bytes in 697 | 64 |
| Forms of the cliffs' shader in a play build | 120 | 184 with 692's heaps in |

- Six more views were counted, but there the farther skin is in the picture too, so before and now do not count the same rock. They are left out.
- One set (dolerite) gave no number for "now"; I did not find out why.
- **Not counted:** the depth pass, which has the cut in it, and what a card loses because this shader may leave a dot out.

## What is not right, worst first

1. **The wild cliffs' outline is as sharp as before**, and so are their shards and spikes. Those are in the shape itself.
2. **Small frayed bits at the corners of lone stones**, seen within some 7 m. Every round named them.
3. A faint bluish patch on one granite wall.
4. The shadow, and what feet and hands meet, are the uncut stone's.
5. Whether anything swims as one walks past was not looked at this time.

## Proved, and not

- Passed on the last code: `CliffEdgesTests`, `RockEdgesTests`, `CliffPieceTests`, `RockMassesTests` (102 together), broken cliffs raised on islands 22, the worn gorge and rock corners 13, draws 4, home's near rock kept 1.
- Also passed on it: the shader's forms 30, the loose rocks' other tests 37, the land's 22. Lint: no errors.
- All 88 assemblies and both shaders compile, for Windows and the Mac. **The older compiler Unity uses was not asked.**
- 712's "READY join" is in. Its heaps were off in every picture, so the heaps with worn edges have not been seen together.
- **My own "READY join" had a fault:** one test file (`RockCornerTests`) did not compile. The seventh build had already mended it, and its version is here.

## What comes next

1. The PC: a frame before the cliff city's foot, with and without, the depth pass most of all.
2. The cliffs' shards: take them out as the skin is made. Only then can the outline be cut.
3. The frayed corners: drawing the peaks in, as the loose rock now has it, was too sharp when I tried it on everything; on small stones alone it may do.
4. The new forms need to be in the PC's and the Mac's recordings.

## The photographs

The three of 697, cut from its sheet, from the US National Park Service and credited there.

## To draw it again

    node tools/ashore-bench/bench.mjs draw 1 538771536 <folder> --city lived --land-first --city-rock --plants --underfoot --cliffs --layers --no-columns --size 1920x1080 --hour 11 --laid <kept> --eyes "232:436:1.7>226:432:1,240:440:2>225:424:2"
    BENCH_PLAIN_EDGES=1 node tools/ashore-bench/bench.mjs draw ...     (the same without the wear)
    dotnet tools/ashore-bench/build/laid/ashorelaid.dll rewear <kept>  (the cliffs' edges anew on a kept island, in seconds)
    EYES=3,6,12 dotnet run -c Release --project core/Experiments/E711  (eyes before an island's sharp edges; without EYES what the edges cost; `loose` for home's loose rocks)
