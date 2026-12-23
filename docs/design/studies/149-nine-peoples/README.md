# The peoples of the nine cities, and home's (#149)

Who a crew meets in each great city: ten wardrobes, seventy-eight outfits, a hundred and twenty people. The bodies, faces and moves are the ones already made
([the people](../149-figures/people/README.md)); what is new is what they wear, what they carry and where each is born. **All of it is proposed for the owner, and nothing here
was compiled or run by Unity.**

## See first

| | |
|---|---|
| **[the-nine-and-home.jpg](the-nine-and-home.jpg)** | Home and the nine side by side at one scale, twelve of each |
| [at-a-glance.jpg](at-a-glance.jpg) | The same as seen from 25, 8 and 3 m on a 1080 screen |
| [dusk/](dusk) | Three of each city close to, by that city's own lamp |
| [in-place/](in-place) | The market of each of the nine with its own people in it, at an hour when `days.md` says it is open |
| [moves.jpg](moves.jpg) | Standing, walking, walking in wind, sitting, kneeling, squatting, climbing, hauling, working, cross-legged |
| [wardrobes.md](wardrobes.md) | Every outfit, with a line on why it is so |

## How each is known

| City | By outline | By colour (the rare one last) |
|---|---|---|
| The white grid | square hats, a rake over the shoulder, boards underfoot | white, blue hems; pink |
| The bone city | a black comb of baleen standing on a hood; ragged kelp capes | bone, brown, black; red-brown |
| The cliff city of the birds | legs bound to the knee, padded coats, a billed cap, a rope across the chest; nobody in a skirt | rock grey, cream; gannet yellow |
| The lashed hulks | hats long at the back, wide short trousers, a hawser, patches | grey, dun, tar; signal red |
| The chalk city | round felt hats, thick shoulder capes, long smocks and aprons | cream, brown, green; flax blue |
| The terraced cone | a hat like the mountain, its plume leaning; short clothes, bare arms, thick soles | black, ash, red; sulphur |
| The giant's back | one scale worn as a hat, shoulders of scale, barefoot, always a rope | weed green, dun, glint; pearl |
| The stilt city | a hat like a canoe turned over, bare shins, capes of leaf | bark red, straw, shell; honey |
| The town in the caps | mushroom hats, wide bell capes, a lamp on a staff | purple, spore, moss; amber |
| Home | straw hats, plain shirts, shorts and wraps, a sash | red, blue, cream, ochre |

The salt city's blue follows its quarter: there blue means sweet water and nothing else, so what is worn blue is worn for water, and nearly everybody has a flask at the belt.

## What was looked up, and what is ours

No people of the real world is meant. Ideas were taken from work and weather, one at a time, and never a whole dress:

- Hats felted from a shelf fungus are [really made](https://en.wikipedia.org/wiki/Amadou); the mushroom shape is ours.
- Cliff fowlers of St Kilda [climbed barefoot or in socks, roped at the waist](https://ukclimbing.com/articles/page.php?id=9511); the bound legs, the bill and the down coat are ours.
- Early [sou'westers](https://en.wikipedia.org/wiki/Sou%27wester) were tarred sailcloth, longer behind to keep the neck dry.
- Brine [cracks the feet and salt glares](https://www.aljazeera.com/gallery/2026/5/13/indias-salt-workers-endure-brutal-heat-in-gujarats-remote-desert); the boards and the square hats are ours. No source was found for boards.
- No source was looked up for the baleen comb, the scale hat, the canoe hat or the plume: they are ours. Kept off on purpose: fur-edged parkas, cone-shaped straw hats, wound turbans, corded head cloths, feathered war dress.

**Worth a look by somebody it might touch:** the bone city's comb (it can read as a feather crest from far off) and the cone's black cap with a red band.

## Where it is

| What | Where |
|---|---|
| the wardrobes, in plain data | [`wardrobes.json`](../149-figures/people/making/wardrobes.json): colours, outfits, and who the twelve are |
| hats, capes, shingles, quilts, wraps, coils, loads | `making/outfit.py`, over the makers in `wear.py` |
| poses and what the hands hold | `making/stance.py` |
| who is born | `making/folk_of.py`, by `born(lat, mixture)`; latitude is one less the ground's warmth, and a harbour has its strangers |
| the pictures | `making/nine.py`, `making/dusk.py`; in place, `making/cast.py` and the two patches here |
| the far figures for the game | `unity/Assets/Boat/People/Cities/`: 78 shapes, `people.txt`, `bodies.txt`, written by `making/city_game.py` |
| the test | `core/Tests.People/CityPeoplesTests.cs` |

| | North (lat) | Mixture | | North (lat) | Mixture |
|---|---:|---:|---|---:|---:|
| White grid | .20 | .5 | Cone | .40 | .4 |
| Bone city | .60 | .35 | Giant's back | .50 | .8 |
| Birds | .35 | .2 | Stilts | .10 | .35 |
| Hulks | .25 | 1 | Caps | .45 | .3 |
| Chalk city | .36 | .5 | Home | .45 | .85 |

## How it moves

- **Skirts, smocks and aprons** have a `Seated` shape, found by laying them on the body in six sitting and kneeling poses and pushing them clear of the legs, wider where trousers are worn under. Long capes fold
  behind the seat. In the pictures looked at close to (about twenty people, up to ten poses each) no knee
  comes through; bare shin shows under a lifted hem. That is by eye: the sum in `nine.py moves` counts skin beside the knee and cannot tell a shin under the hem from a knee through it. **Not every one of the 78 was looked at in every pose.**
- **Wind:** skirts, capes and the plume have a `Blown` shape, back from the wearer's front; 0 is still, 1 a strong wind. It is in the near figures only.
- **Doors:** the widest hat is 0.56 m and the narrowest door in the made quarters 0.85 m. The made doors are 1.86 to 2.2 m high. Most hats clear them. Not the fire-keepers' plume (2.25 m against 2.12) nor the tallest
  water jar and bale (2.05 and 2.01 m): they must stoop, or the load come down first. A pole, rake or plank over the shoulder must be lowered too.

## What it costs, counted

| | Near, whole | Middle and far, baked | The crowd before |
|---|---:|---:|---:|
| triangles, one person | 6,600 in the middle, 8,100 at most | 1,500 to 2,200 | about 6,800 and 1,800 |
| points, split at every plane | 15,700 in the middle, 18,900 at most | 4,190 in the middle, 5,350 at most | 12,000 (a guess then), and 4,060 to 5,140 |

**A town of 150** by `CrowdCost`, the same way as before (3 whole, 78 baked, 69 plain):

| City | Builds | Draws | For shadows | Points | Triangles | Bones baked |
|---|---:|---:|---:|---:|---:|---:|
| White grid | 8 | 53 | 11 | 391,613 | 156,694 | 11.6 MB |
| Bone city | 8 | 53 | 11 | 397,709 | 152,315 | 11.6 MB |
| Birds | 7 | 52 | 9 | 418,404 | 166,765 | 10.1 MB |
| Hulks | 8 | 53 | 11 | 405,188 | 162,181 | 11.6 MB |
| Chalk city | 8 | 53 | 11 | 391,299 | 153,834 | 11.6 MB |
| Cone | 8 | 53 | 11 | 429,402 | 173,266 | 11.6 MB |
| Giant's back | 8 | 53 | 11 | 394,317 | 160,674 | 11.6 MB |
| Stilts | 8 | 53 | 11 | 396,975 | 163,402 | 11.6 MB |
| Caps | 8 | 53 | 11 | 399,981 | 159,428 | 11.6 MB |
| Home | 7 | 52 | 9 | 402,299 | 165,205 | 10.1 MB |
| *The first crowd, sixteen builds* | 16 | 61 | 19 | 368,834 | 156,404 | 23 MB |

Fewer builds than the sixteen of the first crowd, so about half the memory. Outfits are shared; skin, hair, face, height and cloth are each person's own. No frame rate was measured: there is no graphics card here.

## What a builder with Unity does next

1. **Import.** `People/Cities` holds plain files with `.meta` files written by hand. Nothing in the scene names them yet.
2. **Make the near figures.** They are not in the repository (about 23 MB). `python3 making/city_game.py near <folder> <cities>`, after the first steps of `making/`; decide where they are kept.
3. **Hand a town its own.** `VillagePeople` takes one `people.txt`, `bodies.txt` and folder of shapes: let it take a city's rows (kind `city`, name `salt 1 weigher`) and builds in place of the sixteen. `TownAlive.Of` needs no change.
   For 150 people from twelve rows, `PersonKin.Another` makes each their own person; `ChildOf` gives children their parents.
4. **Hands:** what is held (the rake, the lamp, the paddle) is in the pictures only. Each wants a shape in `PersonThings` and an act that holds it.
5. **Wind:** drive `Blown` from the wind where they stand, by how far they face it.
6. **Look at the hats in the game's own light at noon.** Faces under the broad ones are dark in the pictures.

## What is weak

- **The hulks** are the hardest to tell from 25 m: grey and dun at a distance could be anybody.
- **What hangs at the belt** goes into the ground when its wearer sits cross-legged.
- **A cape is not cloth:** with both arms up, sleeves come through it.
- **The quilted coat** looks like a stack of rings from close to.
- **Bibs and yokes** are painted on the shirt's own planes, so their edges are jagged.
- **The far figure** loses belt things and patches, and a skirt can show a speck of trouser in a long stride.
- **In place,** twelve people fill a whole market, so the same faces come round again; and a few touch a post or each other (the dyer, two canoe hats).

## Making it again

```
cd docs/design/studies/149-figures/people/making
python3 ../../second/making/fetch.py
for c in home salt bone rookery hulks chalk cone giant stilt cap; do python3 nine.py rank $c; done
python3 nine.py sheet the-nine-and-home.jpg
python3 nine.py glance at-a-glance.jpg
python3 nine.py moves salt:0,2,6
python3 dusk.py salt 18 1440
python3 city_game.py far salt; python3 city_game.py rows
```

The pictures in place were drawn on two throwaway checkouts, not merged here: eight on `stack/1223-places-all` (117b77a9, which had no bone city yet; it has since) with `bench.patch`, the bone city on `feature/quarter-bone-b` (2369eb55) with
`bench-bone.patch`. Write the people with `python3 cast.py <folder> <city>`, set `BENCH_CAST=<folder>`, put each city's part of [`views.json`](views.json) in a file of its own, and run `tools/kit-bench/scenes.mjs` on it (for the bone city `BENCH_MORE` is its `more`).
