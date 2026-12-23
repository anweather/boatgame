# Five more figures for the people of the game (issue #149)

The user saw [three figures](../README.md) on 2026-12-22, chose none and said "keep looking". Here are five that differ
from those and from each other. Start with [all eight side by side](all-eight.jpg), then each one's own sheet.

| | Sheet | In a line | Where from |
|---|---|---|---|
| **D** | [Faceted](d-faceted.jpg) | Cut from flat planes like the rocks and huts, with a friendly face. The lightest | Shaped by us |
| **E** | [Soft and calm](e-soft.jpg) | Rounded, with small dark eyes that turn to two arcs in a smile. **Show first** | Shaped by us |
| **F** | [Carved wood](f-carved-wood.jpg) | A carved, painted figure: wood grain in the skin, hair cut in grooves | Shaped by us |
| **G** | [Sturdy sailor](g-sturdy-sailor.jpg) | Broad, big hands, a weathered face, a beard or a long braid. **Show second** | Shaped by us |
| **H** | [Slender](h-slender.jpg) | Tall and fine, with a drawn (anime) face | Found ready-made |

**Only H was found finished.** The brief hoped for more found ones and one or two shaped by us. Of the free figures we looked at,
nearly all had fingers in one piece, no woman, an unclear source or a licence that binds us (the list is at the end). So D, E, F
and G are our own shaping of one free base, MakeHuman's, which was also under B in the first three. We changed the head, hands
and proportions, made the hair and eyes, and gave each its own surface.

## The two to show first, and why

1. **E, soft and calm.** It is the furthest from the three that were not chosen: not comic, not lifelike, not hard. The
   eyes still read under a hat brim at 4 m, and the smile is the clearest of the five. A plain face also hides best that a game's
   face moves little.
2. **G, sturdy sailor.** The most of a person: you would know this one again. The hands look able to hold an oar.

D is the third, and the first to pick if the people should match the rocks and huts most closely, or if the frame rate is
short.

## What to look at

1. **The face you would like across the raft for an hour**, at rest and smiling.
2. **The 4 m pictures.** They are cut from a 1920 x 1080 view at the game's 60 degrees, point for point. At noon the hat
   shades the face on all five.
3. **The 15 m pictures.** No face can be read there on any of them. What tells one from another is hair, hat, build and the
   crew's colour.

Not to judge: the raft, the sea and the light are quick ones made in Blender, not the game's. The clothes' cut is the same for all
and still tight at the waist. Nothing here was tried in Unity.

## The facts

| | D | E | F | G | H |
|---|---|---|---|---|---|
| Licence | CC0 | CC0 | CC0 | CC0 | CC0 |
| Triangles as pictured, man (woman) | 11,757 (15,986) | 38,817 (38,038) | 30,839 (33,494) | 50,191 (47,474) | 25,024 (35,988) |
| of these, body and head skin | 5,750 (5,820) | 10,078 (10,928) | 9,350 (9,740) | 12,050 (13,108) | 5,370 (7,002) body, 1,360 (1,350) face |
| of these, hair, brows, beard | 3,668 (6,020) | 16,988 (13,676) | 10,256 (10,792) | 26,672 (21,196) | 9,356 (15,640) |
| Bones | 53 (`game_engine`) | 53 | 53 | 53 | 54 of a Humanoid, named in the file |
| Fingers | Five, three joints each | the same | the same | the same | the same |
| Smile | From MakeHuman's face shapes | the same, and the eyes change shape | the same | the same, with teeth | In the file, with blinks and five mouth shapes |
| Child and old | MakeHuman's age shapes | the same | the same | the same | Not in it |

All are over the 20,000 asked for but D. The clothes are 7,000 to 12,000 of that on E to H and 1,300 to 3,100 on D, so the
same clothes cut simpler, and hair made of fewer, wider locks, bring E, F and H down. G's hair and beard need the most work.
The counts are for one side of the cloth; the pictures add a thickness of 4 mm.

### The licence lines

- **D, E, F, G** (MakeHuman, by the MPFB add-on's files). [Its licence page](https://static.makehumancommunity.org/about/license.html): "All
  core assets are shared under Creative Commons, CC0. The effective consequence of this is that you are free to do as you see
  fit with the asset or derivates of the assets. You do not need to pay anything, include any copyright notices nor give
  attribution." The add-on's own code is GPL; it was not run here and does not ship.
- **H** (VRoid Studio's sample people, by pixiv's VRoid project). Inside each file: `licenseName: CC0`, `commercialUssageName: Allow`, and
  a link with `modification=allow` and `redistribution=allow`.
  [The page we got them from](https://opengameart.org/content/vroid-studio-cc0-models): "These models come from the alpha versions of VRoid
  Studio and were explicitly released by VRoid under CC0", "License(s): CC0". VRoid's own help page sits behind a check for robots, which we did not go round:
  **a person should open [it](https://vroid.pixiv.help/hc/en-us/articles/4402614652569) once before H ships.** VRoid's newer samples, some with the same names,
  have other terms.
- **What CC0 allows**, from [its own text](https://creativecommons.org/publicdomain/zero/1.0/): "You can copy, modify, distribute and perform the
  work, even for commercial purposes, all without asking permission."

The hair, brows, eyes and clothes are ours, but for H's eyes, brows and hair, which are its own recoloured (the woman's ponytail is ours).

### The files, to check a download against

No model is in this repository.

| | File | Bytes | SHA-256 |
|---|---|---|---|
| D to G | `add-on-mpfb-v2.0.18.zip`, from [the add-on's page](https://extensions.blender.org/add-ons/mpfb/) | 45,956,992 | `c075b3e9b94b8e5556a5f03f4653602d02ea306de08126e8f55ed6dee28a2dad` |
| H, man | [`hairsample_male.zip`](https://opengameart.org/sites/default/files/hairsample_male.zip) | 15,474,155 | `ba87440272b157a443dbe2cddb375eb175bce3586a45a84779bb018a5e730129` |
| H, woman | [`hairsample_female.zip`](https://opengameart.org/sites/default/files/hairsample_female.zip) | 14,314,392 | `e00fc6618d37e03c501025a34fe599a0f0c9a3d2260415c26b194197def5bbe4` |

## How they were made, and making them again

D to G exist only as numbers, in [`making/`](making). `styles.py` has each one's shape (how wide the jaw, how big the
hands), `hair.py` the locks, `body.py` the clothes, the poses and the grip. With Python 3.13, `pip install bpy==5.3.1 pillow` and `curl`:

```
cd docs/design/studies/149-figures/second/making
python3 fetch.py
python3 final.py E face
```

`fetch.py` gets the three files and stops if a checksum is wrong. `final.py` takes a letter, D to H, and `full`, `face`, `hands`, `noon`
or `low`, and writes to `out/`. `sheet.py` puts the sheets together and wants every picture first.

## What it would take to use each

For any of them: write it out as a file Unity reads and map it to a Humanoid, put it in `RobotBody`'s place, make the clothes as
skinned pieces with the dye on their own material, and measure the hat, belt, lying and seated distances again
([the first page](../README.md#fitting-the-game) says where). Fingers closing on a bar is worked out in `grip` in `making/body.py`.

| | Its own work | Risks |
|---|---|---|
| D | The least to draw. Fewer triangles on the hands if wanted. The flat look needs hard edges kept on export | The face's planes shift in a smile; a face that talks would need care |
| E | The smile's eyes are a second pair, swapped: a small piece of code. Cut the hair and clothes | The sleeping, hurt and afraid faces need eye shapes of their own |
| F | The wood is a pattern made in Blender: paint it to a picture, or write it as a shader. Its grain must stay with the limb | People of wood is a story choice, not only a look: why are they wooden? The game's masts and huts are wood too |
| G | Redraw hair and beard as fewer, larger locks (about 27,000 triangles to about 5,000). Two or three beards and faces, or every man is the same man | A strong face is noticed when repeated, more so in a village of 41 |
| H | Skeleton, weights, blinks and smile are done: the least work to get moving. Child and old by hand | The anime look sits apart from the plain palms and huts. We made the two look older than they come, and the faces are still young |

The bent elbows crease a little on D to G. Sitting, swimming, lying hurt, climbing, moving cloth and the frame rate with a village of
them are untried on all five.

## Looked at and left out

- **Quaternius, Universal Base Characters**: still the strongest one missing. Its maker's own page has no file a program may
  fetch, and itch.io refused ours, so we stopped there. By hand it is a few minutes: [its page](https://quaternius.com/packs/universalbasecharacters.html), and
  read the licence inside the download.
- **Grab3D's man and woman** (CC0, no login): made by an AI picture-to-model tool, its own licence file says, and a shop such as Steam asks
  that to be told. 131,000 to 262,000 triangles.
- **Low-poly human male and female** (OpenGameArt, CC0): calm faceted faces, but four fingers in one block.
- **Young Warrior by Girush** (CC0): one slim youth, no woman.
- **Gilbert** (CC-BY 4.0): a face with character in its picture, but no woman.
- **Cássio and Serafina** (CC0): named people of their maker's own story.
- **Anime male and female bodies** (CC0): no eyes, and H does the same better.
