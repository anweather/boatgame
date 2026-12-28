# The people of the reef (brief 317)

Who lives in the city under the sea, made to be put in the water by whoever makes its quarter (316) and its bell (319). **Nothing is in the game** but the hum's recipe, which nothing plays yet.
What they are like: [people](../../cities/deep/people.md), [wardrobe](../../cities/deep/wardrobe.md), [voice](../../cities/deep/voice.md), [what the user decides](../../cities/deep/open-questions-people.md).

**The page:** branch `pages/reef-people`. Eight of them in blue water: touch one to go up to 3 m, drag to turn round them, ask a feeling, listen, and try to read them with no words. "The meeting" is the bell of air with a fire in it; "Four ideas" is what they were picked from.

![The ten](ten.jpg)

## The four ideas

![Four ideas](four-ideas.jpg)

| | Idea | A stranger, told nothing |
|---|---|---|
| A | nearly us | "a man in a costume"; last |
| **B** | legs, a crest, long hands and feet | "calm, readable"; would follow into a cave, would leave a child with them; second |
| C | nearer a fish: eyes apart, tall crest, fins on the limbs | "strange and beautiful but has a face you can read"; first |
| D | truly strange | "eerie, near monster"; "better as a rare deep-sea kin" |

**Taken: B with C's best**: the higher crest, half of its face, larger fins and a pattern that goes on over the face. D's paleness and large eyes went to those born at the bottom of the wall.

## Can one read them?

Four strangers (fresh agents, told nothing). Two saw a person hanging still, so that only skin, crest and eyes could speak, and then a second person moving as they like; [this is the sheet](read-them.jpg), rows in the order they had them.

| | First stranger, skin alone | then moving | Second stranger, after mending | then moving |
|---|---|---|---|---|
| afraid | yes | yes | yes | yes |
| calm | yes | yes | yes | yes |
| a joke | "unsettled, or excited" | "talking, curious" | "content or drowsy" | "content, friendly" |
| glad | yes | yes | yes, unsure | yes |
| angry | yes | yes | yes | yes |

So four of five are read at once, without a word; three were asked for. The **joke** is taken for good humour and not for a joke, which will do until somebody laughs. These were still pictures: moving and with the hum is untried on a person. The page's own test ("Can you read them?") is for that.

![Faces by feeling](looks.jpg)

## The rounds

1. Holes for eyes, everything milky: the normals were turned the wrong way.
2. A pattern that squashed at the jaw, sashes round heads, torsos missing, garish colours, bodices that clung. Cloth is now draped over the body before it is cut.
3. The joke cut white holes; a crook through a face; inner skirts through outer ones.
4. After the strangers: one pose and one face for all, "burglar masks", things not gripped, a shrunken adult for a child. Seven ways to idle, faces of their own, bars and streaks at the eye in place of masks, hands that hold, true children.
5. The page: everybody faced away; the camera sat behind somebody's head; fish too large.
6. Expressions, a crest seen from the front, longer feet, a bodice that could be taken for skin.

## What it costs

| | Whole, under 4.5 m | Near, to 14 m | Plain |
|---|---|---|---|
| Ours today | 21,000 to 27,000 triangles | 9,300 to 10,500 | 1,700 to 2,900 |
| Theirs | 19,200 to 25,700 | 8,800 to 11,900 (the old one's sleeves and shawl) | 2,000 to 2,500 |

One draw a person. The ten with our own man and the moves are 3.4 MB as sent. The page draws 120,000 triangles in 29 draws at most views. Its speed on a real phone is not known; it draws fewer dots by itself when a frame takes over 30 ms.

## For whoever puts them in a place

```js
import { Folk, Person, Drawn } from './reef.js';
const folk = await Folk.fetched('people/'), drawn = new Drawn(gl, folk, light), oru = new Person(folk, 'herder');
oru.at = [2, -14, 5];                        // where the soles are when they hang upright
oru.does('swimming'); oru.mood.feels('glad'); oru.look = eye; oru.flow = [0.4, 0, 0];   // the current, in what they wear
oru.goes(dt); drawn.draw([oru], { seen, eye, ...whatever the light asks });
```

- `light` is the place's own: GLSL with `uniform vec3 eyeAt` and `vec4 seenAs(vec3 own, vec3 at, vec3 normal, float shine, float sheen)`; `page/water.js` is a stand-in. Copy `reef.js`, `skin.js`, `moves.js`, `turns.js`, `people/` and the walk page's `gl.js`.
- `new Person(folk, 'herder', { family: 23 })` gives the same build another family's pattern, so ten builds make a crowd.
- `person.level` holds a level; without it distance picks. Who is outside the picture is not drawn. A feeling nobody has costs nothing in the shader.
- `page/hum.json` holds thirty hums; `hum.mjs` makes them from the game's recipe.
- Moves: `Water` in `moves.js` by name, and fourteen of our own people's.

## Making

```sh
python3 -m pip install bpy numpy pillow      # and MakeHuman's free person: 149-figures/second/making/fetch.py
sh tools/reef-people/all.sh "ten faces"      # the people made anew (10 s), and sheets
sh tools/reef-people/look.sh [phone]         # the page as somebody sees it (10 s)
node --test tools/reef-people/reef.test.mjs
node tools/reef-people/make.mjs --publish "what changed"
```

## What is weak

- Long wraps open and let the knees through when one sits: nobody in a long wrap sits on the page.
- The hands have two joints for all four fingers together, so nobody can point with one.
- Wrinkles and folds are painted light, not cloth; a skirt is still a little like a cone.
- The small child reads as small before it reads as three years old.
- Our own man beside them is cut from planes, as all our people are, and they are smooth. Either they are cut too, or it is said to be the water.
- No Unity has seen any of it. The game's skeleton has their first 23 bones under the same names; the four for the fingers, the skin's sums and the crest's rise need a shader and a rig there.
