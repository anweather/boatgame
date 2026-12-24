# What home's beach and the fair sea cost a weak card (#1647, brief 371)

Counted without a card, at 966f9eaad and after this branch. Triangles: `ashorelaid.dll where 1 --at beach-walk,beach-down,sunset [-all-new]`. Sums and texture reads a dot, each branch counted only where it is truly taken: `--count` of `tools/ashore-bench` and `tools/sea-bench`.
The milliseconds before are the Mac's (M2 Pro, 1920x1080). **Those after are reckoned, not timed:** the Mac has to say.

## The five places

| ms a frame | 0.0.13 | everything new, before | reckoned now | what is left over 0.0.13 |
|---|---|---|---|---|
| beach down | 21.3 | 39.3 | about 27 | about 6 |
| beach walk | 42.0 | 42.7 | about 36 | none |
| fair sea | 41.0 | 47.4 | about 45 | about 4 |
| sunset | 53.6 | 51.8 | about 50 | none |
| dusk | 54.2 | 51.9 | about 50 | none |

Reckoned by the Mac's own pair, everything new against nothing new looking down (11.3 ms for about 5,700 sums a dot over the whole picture): 0.002 ms a sum. That lays the whole difference on the shaders, so it is the most these mends can give. Dusk was not counted; its line is the sunset's gain.

## Which part takes them, worst first

| part of the game | where | cost | how sure |
|---|---|---|---|
| `beach`: the sand | looking down, the whole picture | 4,795 of 8,580 sums a dot, 9 to 10 of the 11.3 ms | counted; sure |
| `sea-blue`, `foam-torn`, `sea-glow` | the sea, 40% of the picture at the fair sea | 2,209 sums a dot more than the old sea, about 2 ms | counted; the ms fairly sure |
| `beach`: the shallows and the wash's lace | the sea near a shore | 2,500 sums a dot for the lace alone, 2 ms looking down | counted; fairly sure |
| `home-village-made` | the beach | 343 thousand triangles handed over looking down though none is in view, and 150 thousand into the sun's shadow squares; the palms' shade is 44 thousand fewer | counted; the Mac measured nothing for the houses, so under 1 ms |

**It is not leaves.** Looking down, the ground covers the whole picture once; no leaf and no blade of grass is in it. Walking, all plants together shade an eighth of a picture; the made village up to three quarters, of which one eighth is seen (its walls behind one another, as handed over in no order; a card that sorts by tile, as Apple's, pays less).
Of the renderer's own passes over the whole screen (clouds, tone curve, storm grade, soft shade), read in the code and not timed, only the cloud sea's hangs on a look.

Against 0.0.13 there is more, the same with nothing new on: the ground's sums (2,854 then, 3,785 before this branch), four shadow squares of 4096 for two of 2048, and four samples a pixel on a card that is not weak.

## What was mended

| sums a dot (texture reads) | before | now | 0.0.13 |
|---|---|---|---|
| the ground looking down, everything new | 8,580 | **3,327** | 2,854 |
| the ground looking down, nothing new | 3,785 | **1,573** | |
| the ground walking, everything new | 8,621 | **3,481** | 2,808 |
| the fair sea | 6,742 (57) | **4,552 (35)** | not counted; today's old look was 4,533 (50) |
| the sea at sunset | 7,114 (63) | **4,869 (41)** | |
| the shallows, looking down | 9,939 (89) | **7,434 (68)** | |

1. The ground asks first what lies at a place and works out only that. Every dot of sand had worked out turf, path, rock, reef and the old sand's ridges, then thrown them away.
2. The sand works out a stick, a shell, a crab's hole or a wave's line only where one lies.
3. The sea no longer works out the older foam to multiply it by nothing (22 texture reads), nor far gusts near by, a moon's path by day, a wash in the open.
4. The wash's lace looks only at the holes that can reach a dot.

**The pictures.** Ground: no dot more than 1 of 255 off, the look on and off, dry sand and true wet sand (`--beach home`, crouched and walking). Sea: the same to the bit at the fair sea, sunset, midnight and in a gale; ten dots off looking down. In a wake, from 60 m up and in the old foam the lace differs a little:
this software driver reads a texture softer when it is given its slopes, and the old shader written so differs alike (0.131 levels for 0.146). A card should draw both alike; nobody has looked on one yet.

## What a weak machine gets by itself

- **First start:** middle detail for everybody. An Apple card, one without its own memory or with under 5,600 MB counts as weak (`CloudsChoice`): light clouds, one sample a pixel with the edge filter, the whole size.
- **After the first minute**, each 15 s on end over 22 ms of the card's time takes the picture to 85, 75, then 67 in the hundred of each side (`PictureStepped`): 72, 56 and 45 in the hundred of the dots. So at 27 ms (looking down) it still goes to 85, at 45 (fair sea) to 67.
- **It never goes to low detail by itself.** That leaves on a weak card the soft shade in corners (3.8 ms on the beach by the Mac) and the first drawing of depth it needs (2.6), four shadow squares for two, and grass past 16 m.

**A simple rule that would close what is left:** a card the game counts as weak draws the shade as low detail does. By the Mac's numbers 6 ms on the beach, which would bring looking down to about 21 and the fair sea to about 41, both level with 0.0.13; and it is a milder change than a picture at 67.
In code, `ShadeByDetail.Apply(drawnBy, Settings.Detail <= 0 || PictureNow.filter)` in `SettingsApplied.Apply`, and the same call where `PictureWatched` changes the rung. In the menu, beside the detail: "lighter shade, for this graphics card". **Not done here:** it changes what one sees (no soft dark in corners), so it is the user's to choose.

## The ground looking down, the round after (brief 403)

The Mac at 2560x1440, the whole picture, looking straight down: 66.9 ms, and 31.3 in 0.0.13. Counted again with the wet map laid (`tools/sea-bench`, `--beach home --count-ground`), which the counts above are without:

| the ground, sums a dot (texture reads) | before | now |
|---|---|---|
| looking down on dry sand | 4,156 (45.0) | **3,428 (41.3)** |
| walking by the wash | 4,217 (42.3) | **3,825 (40.7)** |
| `beach-down` itself, a dot of the screen | 4,669 (40.1) | **3,839 (38.1)** |
| the water over it, a dot of the screen at 1920x1080 | 3,805 (38.1) | **3,554 (37.6)** |
| the wash close by, a dot of water (`--beach coral`) | 6,307 (66.5) | **5,682 (65.2)** |

**`beach-down` looks at the sea.** The bench's eye stands at the village's water line and looks out: `--beach village --along -24.3 --inland -47.1 --up 3.5 --face 159 --pitch -45` is its very picture. More than half of it is shallows, whose every dot is paid twice, the bed by the ground's shader and the water over it. The counts of the round before were of sand alone.

1. **The wet sand's ragged edge only where sand is wet.** `WetSand.compute` lays beside its square a coarse one, a dot for each 1.2 m, that says whether any sand within a dot of it was wet in the longest it can take to dry (101 s). A dot of sand reads it once; only near wet sand does it work out the six noises and the smoothed map. The bed under the water asks for none of it: the beach's look draws it drenched whatever the map says. And a bed with some reef in it no longer works out the older sand and throws it away. The same picture to the bit in all three views.
2. **No clouds where no sky is.** With every corner of the picture under the sea's line the clouds' trace and their resolve, each half the screen's side, are not drawn; and the sea of cloud's pass over the whole screen, whose every dot was thrown away by an eye under the clouds, is added only over their base, so every picture from the ground is rid of it. Little is saved looking down: 73 sums and 3.3 texture reads a dot of the screen (counted by the sky bench, `--sums`), and one whole-screen pass that shades nothing.
3. **The village behind the eye.** Each of its merged meshes is left out while none of its 12 m squares is in the picture: looking down 343 thousand triangles fewer in the picture and as many in the drawing of depth before it.
4. **The sun's farthest ring of shadow.** While every look ends on the ground within 22 m (`PictureEnds`, by the hills' heights) the fourth of the four squares, 25 to 50 m off, is not drawn (`ShadeRings`). Looking down with one's back to the sea 405 of 796 thousand triangles into the sun's squares are gone; looking down at the water nothing is, for the sea's floor drops away past where one can say.
5. **The water and its bed work out less that comes to nothing.** The wash's lace is asked for over all the shallows and is nothing where hardly any foam lies: it stops as soon as that is known. The foam's fine net is read only where some foam is, the wash's fringe only where the water is thinner than a hand, the bed's rough ground, sea grass and coral heads only where they can be.

Of what is left at `beach-down`, 7,400 sums a dot of the screen: the lace that does show some 430, the sun's soft shadow (16 looks, for the bed and again for the water) 1,180, the sun's nets on the bed 210. The rest is spread thin over some thirty small things. The old game's own count for this view is not known.

## Under the forest (`forest-under`)

60.3 ms and 40.0 in 0.0.13. Counted at the bench's own eye (`ashorelaid.dll forest-trees 1 "-3.1:206.9:1.65>28.06:168.4:-17.8"`, `bench.mjs draw 1 forest ... --count land|tree`). Its three dearest:

| | before | now |
|---|---|---|
| the trees into the sun's four squares of shadow, thousand triangles | 1,544 | **275** |
| the trees into the picture, and as many again into the drawing of depth before it | 1,137 twice | **775 twice** |
| the ground and the trees' own dots, sums a dot | 2,291 and 506 | as before |

Every tree within 80 m went whole into all four of the squares, and every tree within 120 m into the picture though it stood behind the eye. Now what throws the shade is handed over apart (`ShadeSquares`, 24 m squares of each kind, each with a box of its own), so a square of shadow gets only the trees that reach it: 126 small draws in place of at most 28 large ones. No dot is changed by it, and none was drawn: no Unity was here.

## Left

- The drawing of depth before the picture, for the soft shade in corners, hands over every tree a second time: 775 thousand triangles under the forest. It goes if that shade goes.
- The picture is copied whole before the water is drawn (`_CameraOpaqueTexture`) in every frame, also where no water is in it.
