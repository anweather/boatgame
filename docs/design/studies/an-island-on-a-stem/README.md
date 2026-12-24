# An island on a stem: a wood in the air, sailed in under, climbed inside

Brief 420, 2026-12-24. "The Hat" of [the eight islands one knows](../islands-one-knows/README.md), taken on: a kind of the island maker's own, made from a seed.
Behind `-stem-isles`, **off. Nothing here has been seen in Unity.** The shape, the rock, the way up and the tests are the game's own C#; the pictures are the sea bench's, with the game's own sky, sea, falls and birds. In them the trees, ferns, raft and people are stand-ins.

![By day, at evening and in rain, from 8 km to the hole in the land](sheet.jpg)

## What a crew does there

1. Sails in under the land, out of the rain, with a ceiling 60 to 100 m overhead on which the sea throws its light: turquoise by day, gold at evening while the wood above is dark. In rain a curtain falls from the whole brim and it is dry within; for an hour after, the brim drips and five falls run that are dry in dry weather.
2. Finds a dark crack in the stem, wide enough for a raft with its mast up, beside a bar of shingle.
3. Climbs a ledge that winds four or five times round a shaft, water falling beside it, a round of daylight above. Half a turn up, the crack is a window on the sea.
4. Comes out in a hollow in a wood, with no sea in sight.
5. A hundred metres on, a hole goes through the land. One lies at its edge and looks straight down on one's own raft.

## How a builder with Unity raises it

| To | Start the game with |
|---|---|
| have them in the sea | `-stem-isles` (two a world, 32 to 78 km from home; without it nothing is read or made) |
| begin under the brim | `-stem-isles -stem-start -new-game`; or the Debug page's row "Sail under an island on a stem" |

**Look at first, in this order**
1. Under the brim: does the sea run on under the land, and does the raft float there? The ground the sea asks is the sea's bed (`StemIsle.Land`); the land above is rock.
2. The ledge in the shaft: does one stand on it all the way? It is a mesh collider, streamed by nearness.
3. The wood: does it stand on the rock? It is planted on a second ground (`PlantedIsland.over`), each tree then set on the rock (`StemCliffs.Seated`).
4. The light on the ceiling (`SeaThrown.hlsl`, only in the variant `_ROCK_STEM`), and what it costs.
5. Rain (the Debug page's weather): do the drops stop at the brim (`LandOverhead`, asked by `SprayFlecks.Rain` only while such an island is up)? Do the falls and the drip follow (`BrimWet`)?

**What can go wrong:** the far shape giving way to the near one; whatever asks the *ground* and not the rock how high the land is (animals, footprints, the map); a crew where only one has the switch.

## A page to sail in and climb it

`node tools/stem-page/make.mjs` makes it in half a minute into `tools/stem-page/out/` (16 MB); it stands made on `pages/island-on-a-stem`. No Unity and no build: the game's own pieces of rock, falls and birds, and the game's own `StemIsle` in the browser's language for whatever a raft or a body bumps into. The light, sea and sky are the page's own.
It opens on the raft, a squall behind one and ten minutes to sunset. In under the brim the rain stops; a few breaths later the sun comes under the cloud and the ceiling lights up. Then the crack, the shaft, the wood, the hole in its floor with one's own raft below. It is drawn after the first 2.5 MB; the rest comes while one sails.
W A S D sails and walks, E steps off and on, space jumps, shift hurries; two thumbs and two buttons on a phone. Only with `#debug` behind the address: the places, the hour and the rain. `node tools/stem-page/story.mjs <folder>` pictures the opening in six steps.

Tried by its own keys (`node --test tools/stem-page/body.test.mjs`): 46 s from under the brim into the shaft, 187 s on foot to the hole, nowhere stuck. All nine shaders are taken by Windows' own compiler (Direct3D 11, `tools/walk-page/windows.mjs` of `feature/walk-page-third`). At most 1.4 million triangles on a computer and 0.6 on a phone; **how fast that runs on a real one is not known**, it was only drawn with no graphics card. It draws itself coarser when a frame is slow.

## The kind

**Four kinds, by the seed:** one stem, a bridge on two, a crag on top, a table that leans.

| | From seed to seed |
|---|---|
| Land across | some 500 to 1,100 m |
| Ceiling | 62 to 108 m, tilted by 3 to 20 in a hundred |
| Highest | 120 to 340 m |
| Stem at the water | 100 to 170 m across |

By the seed also: where the stem stands under the land (never in its middle), the bay where part of the brim fell and the blocks that lie below it, a second pillar that nearly joins, an upper cliff in the wood, where three falls leave the brim, how far out the hole is.
The rock lies in beds of 11 m with thinner ones in them, the same on every seed, so that a thicker cliff has more beds and not thicker ones. The ceiling is broken in slabs. The tide has eaten a notch round the stem.

![Four seeds, one of each kind, from about a kilometre](seeds.jpg)

## Proved

- **The way up**, seeds 1, 7, 12, 420 and 90210, by the walker the other islands are proved with (`WalkerReach.Steps`): 445 to 620 m on foot, 128 to 202 m up, from the shingle to the hole, dry-footed, no drop, room for a body all the way (`StemWayTests`).
- A raft with its mast goes into the crack; from the hole's edge the raft is in sight; no tree stands in the air, in the shaft or over the hole; a free place in worlds 1 to 4 (`StemIsleTests`).
- It is dry under the brim, wet outside, wet in the hole, and a wind blows the rain in a little way. After a shower of the weather's own (found in the world's own days) the brim drips ever less and is dry after an hour.
- All 68 assemblies and the three shaders compile as Unity would.

**Cost** (seed 420): the rock at 2 m is some 0.7 million triangles, 10 MB; at 4 m 0.15 million; from far off 12,000. The great island of spires has 1.0 million near by. Seconds a frame are not measured.

## What three strangers said, second round

AI readers, not people, and not those of the first round; ten pictures.

| | |
|---|---|
| First word | mushroom or animal (8 km), anvil (1 km), overhang or roof (at the landing) |
| How high? | **100, 90 and 90 m. It is 217.** Hardly more than before |
| The rain | all three knew it: a curtain, dry within; all three would be on the stony beach under the roof |
| The shaft and the hole | all three: one shaft, from below and from above, and the crack leads in. (They are two holes, a stone's throw apart) |
| What stays with them | the glowing ceiling (two), the raft down the hole (one) |

**Called wrong by all three:** the falls by day are "smoke", then "a ladder of feathers"; the fall in the shaft is "a cable" (three veils since, not shown to anybody again); the leaves round the hole are loose triangles and its ground "giraffe skin"; the rain's threads are too straight; the gold at the landing has hard edges; trees read as bushes.

## What three strangers said, first round

AI readers, not people, told nothing, shown the eight day pictures.

| | |
|---|---|
| First word, from 8 km | mushroom, all three |
| From 1 km | anvil, all three |
| Under it | roof; ceiling; overhang about to drop |
| Did somebody build it? | no, all three; the second pillar and the crack made them wonder |
| How high? | **80, 80 and 90 m. It is 221** |
| Would they go? | yes, all three: the shingle, then the crack. Afraid of the roof, then of swell in the shaft |
| The shaft and the hole | known as such by all three; one saw that the ledge may be a way up |

**What the first three called wrong**, all alike: the fall in the shaft is a solid pole (thinned since, not shown to anybody again); the falls look like feathers and end before the sea; the beach is asphalt; ferns at the hole are flat triangles; the crack is a pasted wedge; vines hang as loose dashes; dark square chips and white specks on the ceiling (the specks are the birds, true to size).

## Beside real places

Figures from general knowledge, not looked up today. No picture that is not ours is in the repository.

- **The Rock Islands of Palau** stand on a notch the tide has eaten, a few metres deep. Ours is that, carried much further than rock could: no real roof of this breadth would stand. It is a wonder and not a piece of geology.
- **Sea cliffs in level beds** show each bed's own colour the whole way round. Ours do so only faintly yet.
- **High falls in a trade wind** seldom arrive as water: they end as drift. Ours do that; by day they still show their strips.

## What is weak

- Its size is not felt: everybody halves it and more. Trees 8 to 15 m high read as bushes, and only the raft tells.
- The rain that stops is made and tested, and never seen in play. Under the brim the patter on one's hat stops; a sound of its own for the curtain all round is **not made**.
- No swallows' nests, shells or weed one can point to; the band at the water's line is colour only. Roots and ferns at the brim are the bench's, not the game's.
- The layers' own paint (`look/1660-every-cliff-in-flows`) is not merged here: that branch and this one changed the same dozen rock files. The rock wears the peak's paint in colours of its own.
- The wind does not yet keep the game's trees low on the brim (in the pictures it does): that is brief 428's rule, to be taken when it is ready.
- The fallen trunk and the roots at the hole's edge are the bench's, not the game's.

## Made again

`node tools/peak-bench/stem.mjs <folder> [--only 1.day,spot] [--seed 420] [--part 0/3] [--size 1600x900]`; numbers: `cloud-peak.dll stem-numbers <seed>`, outlines `stem-outline <file> <seed> <turned>`.
