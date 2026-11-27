# T112: a city kind's shape pictured from the core, with no Unity

`dotnet run --project core/Islands -c Release -- kind <city> "<type>" [--furniture] [--variants a,b,c,d] [--afar 100] <folder>`
(`core/Islands/KindPicture.cs`, drawn by `core/Islands/KitRaster.cs`; how to use it: `.claude/skills/city-kind/SKILL.md`,
"Shape first, from the core"). Each sheet: top, the four variations kit.mjs lays (seed 1 + n, variation n) from the
street, from a corner and from 100 m (a 1080-row screen's 60 degrees, each pixel drawn 2 x 2); below, each close. The red
post is 1.8 m.

## The seconds each took (cloud container, .NET 8, Release, built once before)

| Sheet | The tool's own count | Wall clock, `dotnet run --no-build` |
|---|---|---|
| `bone-rib-house.png` | 1.08 s | 1.6 s |
| `bone-kelp-hut.png` | 0.91 s | 1.4 s |

The build of `core/Islands` the first time is about 10 s more.

## The sheets

- `bone-rib-house.png` (and `-street`, `-corner`, `-afar`, `-1` to `-4`), facts `bone-rib-house.md` / `.json`
- `bone-kelp-hut.png` and the rest, facts `bone-kelp-hut.md` / `.json`
- `spread/bone-rib-house.png`: the rib house with `--variants 0,12,28,40` (low or tall, door left, middle or right, with
  or without its back room), to show what the recipe can vary that the four kit.mjs lays do not.

## The facts

### bone-rib-house

| # | Seed | Variation | Plot (m) | Built w x d, high (m) | Door: middle x, z; wide x high (m) | Triangles (reckoned, inside) | Shape |
|---|---|---|---|---|---|---|---|
| 1 | 1 | 0: low, door left, plain, roof age 0 | 5 x 9 | 4.4 x 6.8, 3.28 | 1.55, 0.3; 0.9 x 1.9 | 612 (964, 0) | `0884aa08` |
| 2 | 2 | 1: low, door left, plain, roof age 1 | 5 x 9 | 4.4 x 6.8, 3.28 | 1.55, 0.3; 0.9 x 1.9 | 612 (964, 0) | `0884aa08` |
| 3 | 3 | 2: low, door left, plain, roof age 2 | 5 x 9 | 4.4 x 6.8, 3.28 | 1.55, 0.3; 0.9 x 1.9 | 612 (964, 0) | `0884aa08` |
| 4 | 4 | 3: low, door left, plain, roof age 3 | 5 x 9 | 4.4 x 6.8, 3.28 | 1.55, 0.3; 0.9 x 1.9 | 612 (964, 0) | `0884aa08` |

Parts (solids) by look:

| Look | Colour | #1 | #2 | #3 | #4 |
|---|---|---|---|---|---|
| bone.baleen | #23211e | 3 (22) | 3 (22) | 3 (22) | 3 (22) |
| bone.kelp | #5b5128 | 1 (8) | 1 (8) | 1 (8) | 1 (8) |
| bone.rib | #d6d1bc | 2 (16) | 2 (16) | 2 (16) | 2 (16) |
| bone.vertebra | #ccc6b2 | 4 (4) | 4 (4) | 4 (4) | 4 (4) |
| kit.opening | #161414 | 1 (1) | 1 (1) | 1 (1) | 1 (1) |

All 4 are one shape.

### bone-kelp-hut

| # | Seed | Variation | Plot (m) | Built w x d, high (m) | Door: middle x, z; wide x high (m) | Triangles (reckoned, inside) | Shape |
|---|---|---|---|---|---|---|---|
| 1 | 1 | 0: low, door left, plain, roof age 0 | 4 x 6 | 3.23 x 5.25, 2.7 | 2, 0.3; 0.9 x 1.6 | 530 (530, 0) | `5d1fbd63` |
| 2 | 2 | 1: low, door left, plain, roof age 1 | 4 x 6 | 3.24 x 5.22, 2.7 | 2, 0.3; 0.9 x 1.6 | 530 (530, 0) | `54675b86` |
| 3 | 3 | 2: low, door left, plain, roof age 2 | 4 x 6 | 3.23 x 5.22, 2.7 | 2, 0.3; 0.9 x 1.6 | 530 (530, 0) | `4f6e3471` |
| 4 | 4 | 3: low, door left, plain, roof age 3 | 4 x 6 | 3.22 x 5.25, 2.7 | 2, 0.3; 0.9 x 1.6 | 530 (530, 0) | `a93f7e00` |

Parts (solids) by look:

| Look | Colour | #1 | #2 | #3 | #4 |
|---|---|---|---|---|---|
| bone.kelp | #5b5128 | 2 (2) | 2 (2) | 2 (2) | 2 (2) |
| bone.rib | #d6d1bc | 8 (22) | 8 (22) | 8 (22) | 8 (22) |
| bone.vertebra | #ccc6b2 | 3 (12) | 3 (12) | 3 (12) | 3 (12) |

4 shapes of 4.

### spread/bone-rib-house

| # | Seed | Variation | Plot (m) | Built w x d, high (m) | Door: middle x, z; wide x high (m) | Triangles (reckoned, inside) | Shape |
|---|---|---|---|---|---|---|---|
| 1 | 1 | 0: low, door left, plain, roof age 0 | 5 x 9 | 4.4 x 6.8, 3.28 | 1.55, 0.3; 0.9 x 1.9 | 612 (964, 0) | `0884aa08` |
| 2 | 2 | 12: low, door middle, with its lean-to, roof age 0 | 5 x 9 | 4.4 x 6.8, 3.28 | 2.5, 0.3; 0.9 x 1.9 | 612 (964, 0) | `84ce6b07` |
| 3 | 3 | 28: tall, door left, with its lean-to, roof age 0 | 5 x 9 | 4.4 x 8.4, 3.88 | 1.55, 0.3; 0.9 x 1.9 | 732 (1228, 0) | `5bffdedc` |
| 4 | 4 | 40: tall, door right, plain, roof age 0 | 5 x 9 | 4.4 x 8.4, 3.88 | 3.45, 0.3; 0.9 x 1.9 | 732 (1228, 0) | `89e7f485` |

Parts (solids) by look:

| Look | Colour | #1 | #2 | #3 | #4 |
|---|---|---|---|---|---|
| bone.baleen | #23211e | 3 (22) | 3 (22) | 3 (22) | 3 (22) |
| bone.kelp | #5b5128 | 1 (8) | 1 (8) | 1 (8) | 1 (8) |
| bone.rib | #d6d1bc | 2 (16) | 2 (16) | 3 (24) | 3 (24) |
| bone.vertebra | #ccc6b2 | 4 (4) | 4 (4) | 6 (6) | 6 (6) |
| kit.opening | #161414 | 1 (1) | 1 (1) | 1 (1) | 1 (1) |

4 shapes of 4.

## Against the guide (`docs/design/cities/bone/architecture.md`, its kit table)

| Kind | Guide | Facts (variation 1) |
|---|---|---|
| rib house | 4.4 x 6.8, 3.3 m high; two or three rib arches on vertebra feet, kelp to the ground, baleen ends, sometimes a back room under two low ribs | 4.4 x 6.8, 3.28; 2 arches (3 when tall, 4.4 x 8.4, 3.88); kelp to the ground; baleen ends; **the back room never shows** (below) |
| kelp hut | 3.2 x 5.2, 2.7 m high; six short ribs leaning together on a ring of vertebrae, kelp heaped to a point, a low porch of two little rib arches under a kelp mat | 3.22 to 3.24 x 5.22 to 5.25, 2.7; the cone, six ribs, the vertebra ring, the porch's two arches and mat |

## What the pictures show, honestly

A person can judge the shape from them: the rib house's barrel of kelp to the ground with its white arches, gable end
to the street, two arches against three; the kelp hut's cone at the back of its plot and its porch reaching to the
street; their size against the post; and how a row of them reads from 100 m (a row of low dark humps with white ribs; the
huts' points and porch arches). What they do not show well: the door. The baleen ends are near black (#23211e, the
guide's colour) and the opening is black, so a door's place reads only from the facts, not the picture. No shadows are
cast, so a part's height over the ground is read from the outlines and the post. Textures and the game's light are not
drawn (not in this task).

## Found on the way

- **The four variations kit.mjs lays are one shape for the bone city's rib house**, and for eight other common types
  (`KindPictureTests` prints them: chalk lean-to cottage, cone terrace house, cone fern hut, salt courtyard house, salt
  pan-worker's row house, bone rib house, cap root hut, rookery gallery house, rookery nest-ledge hut). kit.mjs lays
  variation indices 0 to 3, which differ only in the roof's age (the index's last digit); these recipes do not read the
  age. The kelp hut's four differ only in its vertebra ring (from the seed), by 3 cm.
- **The rib house's back room never appears** on its own 5 x 9 plot: the recipe adds it only where `depth - 0.3 - d > 2.5`
  and its d is 6.8 (8.4 tall), so 1.9 m is left at most (`spread`: variations 12 and 28 are "with its lean-to" and draw
  none).
- A variation's words come from `KitVariant`, not the recipe: the kelp hut's four say "door left" but its door is in the
  middle (the recipe reads only `tall`).
- The triangles as drawn (`KitMesh`) and as reckoned (`KitRecipe.NearTriangles`) differ for the rib house: 612 against
  964 (the kelp roof reckoned at the kit's thatch cost, drawn as its plain shape: `KitMesh`'s own rule).
