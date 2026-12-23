# The people: G and D together (issue #149)

The user chose "Combination between G and D" on 2026-12-22, from [eight figures](../second/all-eight.jpg): the sturdy sailor and
the faceted one. These are the sturdy sailor's people cut from flat planes, like the game's rocks and huts.

**Look first at [the crowd](crowd.jpg), then [every face](crowd-faces.jpg).** The first family of ten came before them; the user asked
for more variety of people, from the far north to the far south. How that is done is under [The crowd](#the-crowd) below. The rest of this page is
the first ten, whose style, bodies and making are unchanged. The hat (a shorter brim, tipped back) and the seated shorts have changed since their sheets and models were made.

| Sheet | What it shows |
|---|---|
| [family.jpg](family.jpg) | All ten beside a 1.8 m rule, and from behind |
| [faces.jpg](faces.jpg) | Each face at rest and smiling |
| [strengths.jpg](strengths.jpg) | The same man and woman a third, a half and two thirds of the way from G to D |
| [poses.jpg](poses.jpg) | Oar, rope, log, lying, waving, a coconut; the grips, an elbow and a knee close to |
| [crew-mate.jpg](crew-mate.jpg) | 4, 15 and 40 m away on a raft, at noon and in low sun |
| [beside-the-hut.jpg](beside-the-hut.jpg) | The pair beside the game's own hut and rocks |
| [eight-numbers.jpg](eight-numbers.jpg) | What each face number does, and ten strangers made from numbers alone |
| [near-and-far.jpg](near-and-far.jpg) | The near figure and the far one |

**They move now:** [`alive/`](alive/README.md) has the films, fourteen looks, a mouth that follows a voice, eyes that look at things, and sixty-eight moves. The looks sheet below, and what this page says of
strain, blinking and a smile only, are from before that.

## The crowd

| Sheet | What it shows |
|---|---|
| [crowd.jpg](crowd.jpg) | All thirty at one scale, far north at the left, far south at the right, in the clothes of home |
| [crowd-where-they-live.jpg](crowd-where-they-live.jpg) | The same line, dressed for where they live |
| [crowd-faces.jpg](crowd-faces.jpg) | Every face at rest |
| [households.jpg](households.jpg) | Three households, and how the children take after both parents |
| [home-village.jpg](home-village.jpg) | The home village's 24, from a seed |
| [looks.jpg](looks.jpg) | Rest, smile, laugh, eyes shut, worry, surprise and strain on four faces |
| [on-the-raft.jpg](on-the-raft.jpg) | Five of them at noon, in a low sun and beside the hut |
| [places.jpg](places.jpg) | Five places, from one that leans one way to a great port |

Twelve women and twelve men, five of them old, and six children. Skin: ten fair, ten in the middle, ten dark.

### The numbers that hold it

Beside the eight face numbers there were (jaw, length, full, nose, nostrils, bridge, brow, lips):

- **Eight more for the face**, from -1 to 1: `root` (how high the nose starts between the eyes), `tip`, `cheek` (cheekbones), `set` (eyes close or apart), `open`, `tilt`, `fold`
  (the fold of the lid), `ears`.
- **Three shares, `base`**, that add up to 1: how much of each of MakeHuman's three head shapes is in the person. It is a starting shape only; the sixteen numbers do the rest.
- **Skin: two.** `tone` from 1 (very pale) to 10 (very dark), ten steps after the Monk Skin Tone scale, a little warmer than its swatches so they stand in sunlight; `warm` from cool to warm.
- **Eyes: one colour of seven. Hair: `curl`** from 0 (straight) to 4 (coiled), one colour of fourteen, one way of nineteen, one of six beards or none.
- **The body: four**, beside height, muscle and fat: `shoulders`, `chest`, `waist`, `hips`. The women's shirts now sit closer, so the builds show.
- **Marks, if any:** freckles, a tan line, a scar, lines of weather.

All are in [`making/crowd.py`](making/crowd.py), a person a line.

### Kin

`child_of` takes each number from between the parents', at a different point for each number and each child, and adds a little of its own. Hair and eyes lean to the darker parent's. Two parents
from two far places give children between them, and brothers and sisters differ. A grandparent is drawn first and the parent is moved half way towards them.

### A place, by one setting

`born(lat, mixture, ...)` draws a person from two facts of the place: how far north it lies (1 at the ice wall, 0 at the sand coast) and **`mixture`, from 0 to 1**. The people of twelve
stretches of coast are held as numbers. Low mixture draws mostly from the coasts at that latitude; high mixture reaches over the whole world and gives more people of mixed family.
Even at 0 about one in eight comes from anywhere, so no place is all alike. The home village is 0.85, a great port 1, a far village about 0.05.

`village(seed)` gives the home village's 24 by the households and ages in `HomeVillageData` (11 grown, 5 old, 8 children). It is seed 30, chosen from sixty for an even spread; another seed is another village.

### Clothes by climate

In the same cut and colours, with the sash and the crew's colour on all. **North:** a wool jersey, long trousers or a long wrap, boots, a knitted cap or a hood, a sheepskin where it is coldest.
**South:** a long loose robe, a cloth tied over the head and neck, sandals. **Between:** the clothes of home, with longer sleeves to the north. `abroad` in `crowd.py` picks them by latitude alone.

### The counts

Over all thirty in both sets of clothes and the 24 of the village: near 7,470 triangles at most, far 1,971 at most, dressed and with a hat. A person who would go over gets fewer locks of hair (`MOST` in `making/wear.py`).

### The models

Six of the thirty are in `models/`, each 1.4 to 1.9 MB: [`ice-cutter-in-own-clothes`](models/ice-cutter-in-own-clothes.glb), [`sled-maker`](models/sled-maker.glb), [`boatwright`](models/boatwright.glb),
[`healer`](models/healer.glb), [`grower-in-own-clothes`](models/grower-in-own-clothes.glb), [`child-3`](models/child-3.glb). They have what the ten have, and also: the eight new face numbers; the looks `Blink`, `Worry`, `Surprise`,
`Effort` and `Laugh` beside `Smile`; and `Seated` on the shorts, which lays the cloth on the thigh. `python3 making/models.py "<trade>"` writes any other, and `"<trade> in own clothes"` dresses them for where they live.
Age, build, base shape, skin and hair are not shapes in the file: they are set when a person is made.

### What is weak in the crowd

- **Long hair** (the boatwright, the herder, the sailmaker, the grower's locs) hangs in slabs beside the face, and locs do not yet read as locs from the front.
- **Straining** still looks a little like a grin, and an old face can show a dark speck at the lip in a full laugh.
- **The head cloth and robe together** are the clothes closest to a real people's. They are dyed plain colours, with no cord or ring, for that reason. It is worth a look by someone who wears such clothes.
- **Fair skin in full noon sun** is close to white in Blender's light; the game's own light will need a look.
- **A face under the hat at noon** can now be read, but it is still in shade; the game's own light must lift the shadow side the rest of the way.
- Nothing was tried in Unity.

## How far to go: half way

All three keep G's person (the build, hands, beard and braid). What changes is the cut: how many triangles, and how far
neighbouring ones may differ and still be drawn as one flat plane.

| | A third | **Half** | Two thirds |
|---|---|---|---|
| Triangles dressed, man (woman) | 12,047 (11,477) | **7,494 (7,326)** | 5,641 (5,618) |
| One plane holds faces within about | 7 degrees | **14 degrees** | 19 degrees |

- **A third** still looks like a smooth figure with a rough surface, and the man is over the 12,000 limit.
- **Two thirds** is closest to the rocks, but the mouth and eye corners start to go, and it is the first to lose an old face.
- **Half** is plainly cut, and the cheekbones, brow, nose and smile all still read. It costs well under the limit.

## The family

| | Height | Near | Far | File |
|---|---|---|---|---|
| Sailor, a man | 1.76 m | 7,494 | 1,956 | [`man.glb`](models/man.glb), 1.5 MB |
| Sailor, a woman | 1.65 m | 7,326 | 1,650 | [`woman.glb`](models/woman.glb), 1.4 MB |
| Fisher, a tall thin man | 1.86 m | 6,914 | 1,727 | [`fisher.glb`](models/fisher.glb), 1.3 MB |
| Cook, a stout man | 1.67 m | 5,577 | 1,668 | [`cook.glb`](models/cook.glb), 1.1 MB |
| Weaver, a tall slim woman | 1.76 m | 6,848 | 1,573 | [`weaver.glb`](models/weaver.glb), 1.4 MB |
| Grower, a short round woman | 1.56 m | 6,192 | 1,632 | [`grower.glb`](models/grower.glb), 1.2 MB |
| Old man | 1.68 m | 6,988 | 1,807 | [`old-man.glb`](models/old-man.glb), 1.5 MB |
| Old woman | 1.53 m | 6,696 | 1,537 | [`old-woman.glb`](models/old-woman.glb), 1.4 MB |
| Boy | 1.24 m | 6,849 | 1,708 | [`boy.glb`](models/boy.glb), 1.3 MB |
| Girl | 1.34 m | 6,833 | 1,748 | [`girl.glb`](models/girl.glb), 1.3 MB |

All ten are one body: the same points, the same triangles and the same 53 bones, moved. Clothes and poses made for one fit all
of them. Hair and beards are separate pieces, fitted to each head.

### The few numbers that make a person

- **The face, eight numbers from -1 to 1:** jaw, length, full (thin to round), nose, nostrils, bridge (dipped to hooked), brow, lips.
- **The body:** man or woman, age (-1 a child, 0 young, 1 old), height, muscle, fat.
- **The surface:** skin colour, hair colour, one of ten ways of hair, one of four beards or none, lines (0 to 2).

They are in `P` in [`making/folk.py`](making/folk.py). `stranger` in `making/pictures.py` draws them from a seed: that made the
ten strangers in [eight-numbers.jpg](eight-numbers.jpg). In each model file the eight face numbers are also blend shapes, so the
game can change a face without Blender. They step **from** that person's own face, so 0 is the person as pictured.
Age, build and height are not in the files as shapes, because they move the bones too: for those, start from the nearest of the ten.

## The counts

- **Near: 5,600 to 7,500 triangles** dressed, with hat, against the 12,000 allowed. The sailor's 7,494 are: skin 4,132, hair 1,538, beard 678,
  shirt 400, hat 210, shorts 170, sash 168, eyes 144, brows, teeth and lines 54.
- **Far: 1,500 to 2,000 triangles**, the whole figure as one mesh, its points a part of the near one's. It keeps the hat, the beard, the
  braid, the sash and the crew's colour. At 40 m a person is about 40 points high on a 1080 screen.
- Cloth is one sheet drawn on both sides. The count does not double it.

## The model files

`models/`, one `.glb` a person, 1.1 to 1.5 MB. Each holds:

- **The skeleton**, 53 bones under Unity's own Humanoid names (`Hips`, `LeftUpperArm`, `RightIndexProximal`), standing in a T-pose. Three bones a finger
  and thumb. At most four bones move a point.
- **`Body`**, with a `Smile` shape and the eight face numbers. **`Hair`**, with `UnderHat`, which tucks it under the hat, and the numbers.
- **`Shirt`, `Shorts` or `Wrap`, `Sash`, `Hat`, `Braid`**: pieces that can be left off. The skin deep under the clothes is left out, so a bare chest
  needs the skin put back (`covered` in `making/wear.py`).
- **`Far`**, the far figure.
- **Four materials.** `Dye` is everything in the crew's colour: change that one colour and the person changes crew. The rest is coloured on
  its points, with no pictures.

Checked by reading each back into Blender (`making/check.py`): the counts, bones, shapes and weights. **Nothing was tried in Unity.**

### The licence of the base

The body is shaped on MakeHuman's, by the files of its MPFB add-on. [Its licence page](https://static.makehumancommunity.org/about/license.html):
"All core assets are shared under Creative Commons, CC0. The effective consequence of this is that you are free to do as you see fit with the asset or
derivates of the assets. You do not need to pay anything, include any copyright notices nor give attribution." The add-on's code is GPL; it
was not run and does not ship. Hair, eyes, brows, teeth, lines and hats are our own shapes.

## What is weak

- **The face under a hat at noon is dark**, as on all eight before. The hat should come off, or tip back, for a talk.
- **The shorts stand open like a tube** when sitting. There is no cloth movement; the wrap stretches between the knees.
- **Hair is rigid.** The long hair and the braid do not swing, and can go into a shoulder when the head turns far.
- **The women's builds are close to each other** under loose shirts. Faces, hair and height tell them apart more than shape does.
- **The hands are most of the skin's cost.** They could be cut for villagers who hold nothing.
- **A smile only.** No blink, no shut eyes for sleep, no pain or fear yet. The base has the shapes for them.
- **The strong wrist bend on an oar** is the pose's, worked out by sums here. The game's own reach will differ.
- The raft, sea, light and sand in the pictures are Blender's. The hut and rocks are the game's shapes in plain paint, not its shader.

## What a builder with Unity does next

**[in-the-game.md](in-the-game.md) is the list to follow now.** The one below is from before any of it was made for the game.

**Steps 1 to 6 are done for the two sailors** behind `-people`: [in play](../in-play/README.md). They were made again with the newer looks
(`python3 -c "from models import write; write('man', 'out/man.glb')"`), then readied by `python3 unity.py <folder> man woman`: colours on a small
picture beside each model, so no shader of our own is needed, and the pieces joined. That takes the place of `fbx.py`.

1. **Bring a person in.** Unity does not read `.glb` by itself and the project has no package for it. `python3 fbx.py man` writes an `.fbx`
   to `making/out/fbx/`, with the same bones and shapes. Import it as Humanoid. Import its normals, do not work them out: the flat planes are in them.
2. **Give it a material that shows the colours on the points**, and draws `Dye` and `Cloth` on both sides. Put `Dye` where `RobotBody.Dye` colours the belt and bands today.
3. **Put it in the robot's place** in `RobotKit` and `RobotBody`. The three motions are Humanoid ones, so they should carry over. Leave out `RobotBody.Dress`.
4. **Measure again** what was measured on the robot: the hat, the belt seen looking down, eye height, hips when crouched, seated and lying.
   `looking-down.mjs`, `hands.mjs` and `rest.mjs` in `tools/measure/play/` check these.
5. **Close the fingers** on what is held. `Pose.hold` in `making/pose.py` is the sum: each joint turns until it touches the bar or ball.
6. **Swap to `Far`** at a distance to be found in play; 30 m is a guess. Then see what 41 villagers cost.
7. If faces are varied in the game, check that the player setting that clamps blend shapes is off, since the numbers go below 0.

## Making them again

The crowd's sheets: `making/crowd.sh`, after the first line below. Python 3.13, `pip install bpy pillow` (made with bpy 5.3.1):

```
python3 ../second/making/fetch.py
making/all.sh
python3 making/models.py man woman fisher weaver cook grower "old man" "old woman" boy girl
python3 making/check.py
python3 making/sheets.py
```

`carve.py` finds the points: it folds away the point whose loss shows least on a man, a smiling man, an old woman, a boy and a stout man
at once, so one set of points serves every age. `planes.py` joins triangles into flat planes. `head.py` is hair and faces, `wear.py` clothes, `pose.py` and `acts.py` the poses.

`beside` also wants the hut's shape in `making/out/hut`, from the kit bench on `develop`: build `tools/kit-bench/Meshes`, then
`dotnet kitmeshes.dll <folder> village:coastal-village house house 13 4 -`. `rocks.json` holds three rocks made by the game's `IslandRocks`.
