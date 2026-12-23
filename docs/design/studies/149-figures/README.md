# Three figures for the people of the game (issue #149)

The user chose on 2026-12-22: a free ready-made person with a face and real hands, dressed as an islander in the
player's own colour, with villagers of every age from the same one. Here are three to pick from. Start with
[the three side by side](side-by-side.jpg), then each one's own sheet.

| | Sheet | In a line |
|---|---|---|
| **A** | [Blender Studio stylised](a-blender-studio.jpg) | A cartoon look: big head, big eyes, big hands. **The one we would pick** |
| **B** | [MakeHuman](b-makehuman.jpg) | A lifelike look, and the only one with true child and old shapes |
| **C** | [DaemonBase](c-daemonbase.jpg) | A cut-stone look with very few triangles; stern faces, and a doubt over where it came from |

All three wear the same clothes, made for these pictures: bare feet, a straw hat with a band in the crew colour, a
sash, and either a shirt in the crew colour over short trousers (the man) or a wrapped cloth in the crew colour under a
plain shirt (the woman). The two crew colours are the first two in `KitPalette`. The oar is as thick as the raft's
(`RaftParts.OarThick`, 5.5 cm).

## What to look at

1. **The faces.** Which one would you like to see across the raft for an hour? A's eyes read from the furthest off.
2. **The hands on the oar.** All three close round it. A's are the largest and clearest, C's fingers are thin.
3. **The old man and the child.** B's are its own ages, with an old face. A's and C's are the grown man or woman
   reshaped by us (a bigger head and shorter limbs for a child; thinner limbs, a stoop and grey hair for the old), so
   their old people have young faces.
4. **The colour.** Do you want it on the shirt or on the wrapped cloth? Either works on any of the three.

Not to judge: the hair, brows, eyes' colour and clothes are ours and quick, and can change on any of them. The skin
tones are ours too. The pictures come from Blender, not from the game, so the game's light and sea are not in them.

## The pick: A

It is the nearest to the game's simplified palms, huts and rocks, its hands are the easiest to read on an oar or a
rope, and man and woman share one layout of points, so clothes fitted to one move to the other. Its licence is
the plainest. What it lacks is a skeleton and an old face, and both are work a builder can do once.

Pick B instead if true ages matter more than the look: it is the least work to get into Unity.

## The facts

| | A. Blender Studio | B. MakeHuman | C. DaemonBase |
|---|---|---|---|
| Got from | Blender's [Human Base Meshes 1.4.1](https://download.blender.org/demo/asset-bundles/human-base-meshes/) | [MPFB 2.0.18](https://extensions.blender.org/add-ons/mpfb/), a Blender add-on that makes the person | [OpenGameArt](https://opengameart.org/content/human-and-furry-base-meshes-daemonbase), by DaemonOutcast |
| Licence | CC0 (public domain) | CC0 for the person; the add-on's own code is GPL and does not ship | CC0 (public domain) |
| Triangles as got, with eyes | 28,328 | 26,756, before eyes | 2,474 |
| Triangles as pictured, man (woman) | 20,632 (18,985): body 8,800, eyes 3,200, clothes, hair and hat 8,632 (6,986) | 17,680 (16,429): body 8,800, eyes 704, the rest 8,176 (6,926) | 8,790 (8,798): body 1,570 (1,622), eyes 704, the rest 6,516 (6,472) |
| Bones as got | None | 53, one of them the root (its `game_engine` rig) | None |
| Bones as pictured | 52, ours, with B's names | 52 | 52, ours, with B's names |
| Fingers | Five, separate, three joints each | Five, separate, three joints each | Five, separate, one bend in each as got; we cut in a second |
| Face | Yes; the eyes are separate and can turn | Yes; the add-on has shapes for expressions | Yes, simple; the head is a separate piece from the body |
| Man and woman | Yes, the same points | Yes, the same points | Yes, the same body and head points |
| Child and old | Not in it; ours by reshaping | In it, by a slider | Not in it; ours by reshaping |

The body's count is after the skin under the clothes is taken away. The clothes' count is for one side of the cloth;
the pictures add a thickness of 4 mm, and with that built in the clothes' count would be a little more than double. A's
man is just over the 20,000 asked for; its eyes alone can give back 2,500 with no change to be seen.

### The licence lines

- **A.** The readme inside its file: "All provided assets are public domain under the CC0 license." The single pieces in it are
  marked CC0 too.
- **B.** [MakeHuman's licence page](https://static.makehumancommunity.org/about/license.html): "All core assets are
  shared under Creative Commons, CC0. The effective consequence of this is that you are free to do as you see fit with
  the asset or derivates of the assets. You do not need to pay anything, include any copyright notices nor give
  attribution." [Its questions page](https://static.makehumancommunity.org/mpfb/faq/can_i_sell_models.html), on selling:
  "Yes. All core assets (the base mesh, targets, skins…) are shared under CC0."
- **C.** Its page: "License(s): CC0".
- **What CC0 allows**, from [its own text](https://creativecommons.org/publicdomain/zero/1.0/): "You can copy, modify,
  distribute and perform the work, even for commercial purposes, all without asking permission." So a game sold or given
  away, and a public repository.

### The files, to check a download against

No model is in this repository.

| | File | Bytes | SHA-256 |
|---|---|---|---|
| A | [`human-base-meshes-bundle-v1.4.1.zip`](https://download.blender.org/demo/asset-bundles/human-base-meshes/human-base-meshes-bundle-v1.4.1.zip) | 50,643,039 | `811f43accbb31a88266d932f8f5563b2d13586fca0ba2693aad1f5fe582b3515` |
| B | `add-on-mpfb-v2.0.18.zip`, from the add-on's page | 45,956,992 | `c075b3e9b94b8e5556a5f03f4653602d02ea306de08126e8f55ed6dee28a2dad` |
| C | [`daemonbases.zip`](https://opengameart.org/sites/default/files/daemonbases.zip) | 672,422 | `eeca2567e94e2c4b330ecec5f1f61bc75ac271bb716d8d8c2f57b34611b89b18` |

In A the two are `GEO-body_male_stylized` and `GEO-body_female_stylized`, each with two eyes. In C they are `masc.blend`
and `fem.blend`; the other two are animals. B's settings: age 0.5 grown, 0.19 child, 0.95 old; proportions 0.7; the man's
muscle 0.6, the woman's 0.38 and weight 0.42.

## Fitting the game

`RobotBody` finds its bones by Unity's Humanoid names, so a figure that maps to a Humanoid avatar takes the walk, the
run, the crouch, the reach and the swim with little change. This is read from the code, not tried: there was no Unity
here.

What any of the three needs:

- **Fingers that close.** `RobotBody` turns the palm by the first joints of the index, middle and little fingers, and
  bends no finger. In these pictures each finger joint is set down on a circle round the bar (the bar's radius plus half
  the finger's thickness), knuckle first, and the thumb goes round the other way. The same sum would do for the oar,
  the tiller, the rope and the pole, from the bar or line `BoatGear.GripLine` already gives.
- **The clothes made as pieces of the figure**, skinned to the same bones, with the dye on their own material. That
  takes the place of the belt, the bands and the hat `RobotBody.Dress` puts on now.
- **The distances again:** the hat's height, the belt's rounds, the lying pose and the hips' lowest points in `RobotBody` are
  measured on the robot. The eyes stay at 1.62 m (`EyeHeight`); a man 1.76 m tall has
  his at 1.60 m in A, 1.65 m in B and 1.63 m in C.
- **One's own body looking down**, since a shirt and a sash now show there.

And each one's own:

| | More work | Risks |
|---|---|---|
| A | The skeleton and its weights: ours came from Blender's automatic weights and held for standing and the oar, no more. Fewer triangles. A child and an old person shaped by hand | The big head: the camera at the eyes, a hat that fills more of a neighbour's view, the third-person view. The elbow creases when bent hard. The file also carries a note about another model (the Rain rig, CC-BY), left over and not about these |
| B | The least: its own skeleton and weights are made for a game. Cut the triangles, keep the head and hands | A lifelike face among simple palms and rocks can look out of place, and shows more fault when it does not move. An age is a slider in the add-on, so each age is exported as a figure of its own |
| C | The skeleton and weights, a neck that joins head to body, more bends in the fingers, friendlier brows and eyes | **Its maker says it was built "using a combination of the design of" two other makers' base meshes** (Polygon Runaway's and VideroBoy's). The page still gives it as CC0, but ask the maker what was taken before shipping it. Arms are short for the body: the oar had to come nearer |

Not tried in any of them: sitting, kneeling, swimming, lying hurt, climbing, a cloth that swings, a face that moves, and
the frame rate with a village of them.

## Looked at and left out

- **Quaternius, Universal Base Characters** (CC0 on its page, about 13,000 triangles, a Humanoid skeleton, man, woman and teen):
  the strongest one missing. Its download sits behind a check for robots that we did not go round, so nothing of it is pictured. Worth a
  look by hand at [its page](https://quaternius.com/packs/universalbasecharacters.html). Its maker's newer licence (QAL,
  2026-08-28) forbids passing the files on, so read the licence in the download itself.
- **Quaternius's older people, and "Humanoid Low Poly Mesh"** (CC0): the fingers move as one.
- **"Young Warrior" by Girush** (CC0, with a skeleton): one slim youth, no woman and no ages.
- **"Cleaned-up base human models"** (CC-BY-SA or GPL): the licence would bind our changes.
- **Blender Studio's lifelike pair**, in the same file as A: B does the same job with ages.
