# A river to follow (#1756, brief 531)

The Valley Island's river, from a spring under a crag to a mouth behind a sand spit, and the island's other two painted stripes of water made
rivers by the same rules. Behind `-river-to-follow`, off. No Unity was here: every picture is the bench's or the page's, nobody has seen it in
the game, and no frame has been measured.

**Walk it:** the page *A river to follow* (`node tools/river-page/make.mjs` makes it), or the pictures here at full size.

| Picture | What one meets, going up |
|---|---|
| `1-mouth-and-beach.jpg` | the spit the waves have built, driftwood on it, the river running along behind |
| `2-lagoon.jpg` | the slack water behind the spit |
| `3-gap-looking-back.jpg` | the gap in the ridge, looking back to the sea: cut bank left, gravel right |
| `4-lake.jpg` | the lake, reeds at its far side, the crag above |
| `5-bend-with-birches.jpg` | a cut bank under birches, stepping stones ahead |
| `6-gravel-bar.jpg` | the inside of a bend |
| `7-riffle.jpg` | quick water over stones |
| `8-trunk-across.jpg` | a fallen trunk across, the fall in sight |
| `9-fall.jpg` | the fall in its horseshoe of rock, the pool under it |
| `10-steps.jpg` | great stones and steps, climbing |
| `11-spring.jpg` | the end: a blue spring under the crag |
| `12-south-river-fall.jpg` | the south river, laid by the rules from a bare line |

## What is right

- **It is a walk.** 699 m from mouth to spring, 7.7 minutes without a stop (the brief asked for some ten), 26 m of it wading, at most 0.24 m
  deep, nothing steeper than 0.93; no dead end (`RiverToFollowTests`). Ten places on the way, about one at each bend.
- **It has a river's measures.** Twelve pools, 6.8 widths apart, the river 5.7 m wide on average; water never climbs, the banks hold it.
  Half the stones are under 0.65 m in the steps, 0.37 m on the riffles, 0.30 m in the meadow.
- **Bends work:** the outer bank is cut, slumped in places, deep under it; gravel lies inside. A cut bank stands about 2 m and the hill lies
  back above it.
- **Plants by height over the water:** reeds in the slack, sword grass at the edge, birch and ferns above, hawthorn and oak on the dry.
- **The beach is gentler:** 16 m in it has half the height it had.
- **The wait:** 1.1 and 1.8 s more in two runs on this container (the brief allows 2).
- **Off, it costs nothing:** the 60 tests that hold every other island to what it was pass (`RaisedTheSame`, 6 minutes; the 38 long ones were
  not run), and the isle away from the river is as it was.

## The three worst faults

1. **Bare earth is one brown everywhere.** A real cut bank shows layers, roots and a line of stones; these are plain, and by the steps and the
   fall there is too much of it.
2. **The lagoon and the beach are plain.** The sand has no wet edge, no ripples and no tide line, and the lagoon's bed changes from gravel to
   sand along a hard edge.
3. **The fall's rock stands like two walls** beside smooth grass, with a flat side where each wall ends. A real one breaks down into fallen
   blocks and ferns.

Also not right: white water near by is flecks, not bubbles; the spring's blue is strong; the reeds are sword grass and there is no alder or
willow, for the game has neither; the tide does not move the mouth; the mountains and the crag are the bench's far look; on the page, stones
painted on steep banks are drawn long.

## What it changes on the isle

D55 says the valley plays as its file has it. With the switch on it does not, near the river: the valley floor is filled by up to about 9 m
so the river has a slope to run down, the lake stands at 2.7 m, and the walled rock at the valley's head is a crag. That is for the user to
say yes or no to before it is ever on for all.

## The rules, and any other island

`LandPlan/Rivers/RiverRules.cs` takes any line of water and gives back a river: turns, pools and riffles, falls where it is too steep, still
water at its head. The isle's south and east rivers and the cove's brook come from it alone. **The ordinary islands do not use it yet:** each
needs its stream's line handed in and its ground wrapped in `RiverGround`.

## What was looked at and set right, round by round

1. A fill that drowned the valley, streaks across the water, the sea showing through the lagoon.
2. The fall with no rock behind it, a spring in a field, leaves scrambled on the page.
3. Banks that leaked on the south and east rivers; the wait at 2.8 s, brought under 2.
4. 10 m earth walls on the south river; a black far side of the lake; grass on the spit.
5. A sawtooth along the cut banks (every square of the fine ground was split the same way; it now splits along the bank), plain bluffs at the
   gap, white water like cloth.

## What was read

By search, in words: no photograph was looked at, so the pictures are judged against what these say a river looks like.

- Pools five to seven widths apart, step pools one to four, and which bed goes with which slope: Montgomery and Buffington,
  <https://fs.usda.gov/rm/pubs_journals/1995/rmrs_1995_montgomery_d001.pdf>; Buffington and Montgomery,
  <https://www.fs.usda.gov/rm/pubs_other/rmrs_2013_buffington_j001.pdf>; the Forest Service's stream simulation guide, appendix A,
  <https://www.fs.usda.gov/biology/nsaec/fishxing/publications/PDFs/AOP_PDFs/AppendixA.pdf>.
- A mouth turned along the beach behind a spit, with a lagoon: a Canterbury thesis,
  <https://ir.canterbury.ac.nz/server/api/core/bitstreams/23f4631e-3293-4881-9682-dc179600be69/content>, and Coastal Wiki, "Morphology of estuaries".
- Plants in bands by height above the water: Hoag,
  <https://www.riversedgewest.org/sites/default/files/resource-center-documents/Riparian_Planting_Zones_Intermountain_West.pdf>.
- Not found, so made by judgement: how far apart log jams lie, which plants take a gravel bar, where ferns stand.

## Checked

`RiverToFollowTests` (11), with the valley's and the fine ground's (55 in all); `RaisedTheSame` (60); all assemblies and both river shaders
compile as Unity compiles them (`unity-compile.mjs`, D3D11 and Metal); the page's ten programs draw on Windows' Direct3D 11; lint, "no errors".

## Next

1. Open it in Unity: `-river-to-follow`, stand at the mouth, walk to the spring; the frame at the fall, where most stones are. 770,000
   triangles of stones and wood at the finest, only near squares drawn so.
2. The sound of the riffles and the fall; there is none of its own.
3. Layers and roots in the cut banks; the fall's rock broken down at its ends.
4. The first ordinary island with water given a river by the rules.
