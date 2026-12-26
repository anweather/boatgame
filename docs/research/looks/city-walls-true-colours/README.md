# The great cities' walls in their true colours (480)

**Every wall and roof of the great cities is now drawn in the colour the material library gives its substance; no draw, no corner and no shader is added.
The far houses are painted again to match. No swatch or recipe needed bringing back.** Seen on the kit bench only; the code compiles as Unity compiles it.
**No build has been seen or timed.**

Look first at `walls.jpg` (each wall over its swatch), then `tonos.jpg`: its plain houses' roofs were at a quarter of their light and now match the thatch
beside them. `mawas.jpg`, `giant-and-stilt.jpg`; `all-cities-noon.jpg`, `-dusk`, `-night`: three streets of all nine.

## What was wrong

These walls say nowhere where they lie on their paint's picture, so the picture's first dot stood for all of it: mats, sails and cloth 55 % of their light, fresh
boards 36 %, worn 54 %, tarred wood 3 %, thatch and rope 91 %. **Worse, and not known before:** the plain houses' thatch roofs (most houses of every city but Mawas)
stood at 24 %, for their colour was never evened over the picture.

## The mend, and what each way costs (Mawas, 5.9 million corners near)

| | memory | at the card |
|---|---|---|
| the walls carry places | 47 MB for all of them, 5 MB for only the looks with a picture | the picture read at every dot, as now |
| the shader takes the mean | none | a test or one more form of the shader |
| **no picture, the look's own colour (taken)** | none | a white dot in the picture's place; same draws, same shader |

The first would also give the walls a grain; that is a new look, not this mend.

## The cities, by eye

- **Mawas** hardly changes: its kelp gains a tenth, its baleen stays near black as its guide says.
- **Tonos:** gold thatch on all roofs, "a gold band" as its guide says. At noon the sunlit side is pale gold, the palest thing here; it is the swatch the approved quarter's thatch has.
- **The giant's back:** roofs were dark green; now the pale grey-green its guide asks for. **The cone** stays near black.
- **The stilt, salt, cap and cliff cities and the hulks** as laid here: brown roofs where they were almost black.
- Dusk and night: nothing glares; roofs can be told from walls.

## The far houses

Colour off the near house, mean of the four sides, at the line (`levels.mjs`); outlines unchanged:

| | before, 150 m | now | before, 600 m | now | now, had they not been painted again |
|---|---|---|---|---|---|
| Mawas's rib house, kelp hut, bone carver | 9.1 % | **8.3 %** | 10.0 % | **9.0 %** | 14.4 and 14.7 % |
| A street of twenty in Mawas | 7.9 % | **7.6 %** | 5.1 % | **5.2 %** | 15.5 and 15.1 % |
| Tonos's inn, workshop, fishmonger, windmill | 4.2 % | **2.8 %** | 5.8 % | **4.2 %** | 19.1 and 20.0 % |

So the change shows no more than it did; single sides of the bone carver and the rib house are still a third off, as before.
`far-street-life-size.png`, `far-tonos-twice.png`: whole, before, now. `KitFirstDots.cs` and its test are gone.

## The villages

The home village's houses near and far, a view of it, and one of the coast's village come out of the bench's mesh maker the same to the bit (70 files); the code they are drawn by is not touched.
The other villages were not compared one by one.

## Found on the way, not changed

- **A city off its home ground, and the salt, cap, cliff and hulk cities, get a stand-in brown roof and cream wall:** `CityHouses.ColourOf` looks for a look under the city's own id, and
  those kits go by another name (`grid` and `salt`, `caps` and `cap`, `cliff` and `rookery`); the hulks' roof is named by a kit look, which it does not look for.
- Tarred wood's true swatch is a red-brown; the hulks' guide says black. No city wall pictured here wears it.
- The flames of a town opened with `-town` are drawn the same old way (cloth's first dot, 55 %), and the made ship goes through the same call; neither was looked at.

## What the bench does not show

The ground is plain colours, with no people, stalls or trees. The hulks' streets are seen from the sea bed's height, not from their decks.

## What was proved

`Tests.Kit` whole (210), the city's, kit's and far houses' classes of `Tests.Islandmaker` (48), the lint, Unity's compilers. One tools' test fails, the same one on the branch this
was cut from (which game a tool's build is). The rest of the core set was not run.
