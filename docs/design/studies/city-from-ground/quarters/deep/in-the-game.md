# The city under the sea, in the game (brief 361)

The city of the page (`pages/deep`), raised by the game's own code and drawn by its shaders, behind a switch, off. It lies in open water and is
**not on the voyage's map**. Nobody has seen it in Unity yet: everything below was proved without it, and what only a build can say is marked **look**.

![The game's shaders to the left, the page to the right](in-the-game/beside-the-page.jpg)

## One command

Build once (`node tools/make/build.mjs`), then:

```
node tools/make/deep.mjs play <a folder>
```

Two minutes: it makes the city's file and its people's beside the build, copies the build into the folder, and leaves **Swim in the deep.cmd**
there. Double-click it: you sit in the diving bell, at noon, and are let down to the first roofs. Dive under its rim; back in it, hold the jump and you are heaved up. On a Mac the same command opens the
game itself, its save and log in the folder.

`node tools/make/deep.mjs eyes <a folder>` stands at the ten eyes by itself, six seconds each, and leaves ten pictures and `eyes.log` (frames a
second, the middle frame, the worst one).

Keys: move and look as ashore, up with the jump, faster with the run. In the menu: *Go to the city under the sea*.

## Ten eyes, and what to look for

| Eye | Look for |
|---|---|
| 2, over the edge | the wall of houses falling away; a shoal; one with an arm up; the open blue **without an arc or a square in it** |
| 34, a house | the door's lamp keeps its shape; one shakes a cloth, one sits on the step and turns to you when you come near |
| 6, the ship | she lies upside down; the silver round above is the water of the bell of air; flags stand up, as cloth does in water |
| 9, the deep street | ribs overhead, lamps near and far, somebody with floats; **look**: the ribs' shade on the ground |
| 10, looking up | one bright window overhead, dark round it, beams coming down |
| 11, the arch | the arch dark against the blue, lamps behind it |
| 19, the grotto | the whale's skull hung with lamps; light moving on the sand under the holes in the roof |
| 3, the market | sellers and buyers, two who quarrel by turns, a carrier; light threads on the floor |
| 8, the bell of air | you breathe; two guests and two of theirs on the bench; the floor is water, with their feet in it |
| 37, along the wall | the road going round the corner; the reef's crust and sponges near the eye |

Then three things no picture shows:

- **Breath.** Stay down. Sight draws in from half a breath on. When it is gone somebody comes from beside, takes your wrist, and swims you to air.
- **Night** (`-- -start-hour 22.5`): half of them sleep, tied to a kelp in a leaf. ![](in-the-game/3-the-market-at-night.jpg)
- **Dusk** (`-- -start-hour 18.5`): the street's lamps tire, and one swims along and feeds them. Morning (`-- -start-hour 4`): the herd is driven out.

## What it asks

Counted as the great cities' own table is ([kept-towns](../../../kept-towns/README.md)): the dearest quarter turn, 90 degrees wide, no shade.

| Eye | Triangles | Draws | People there | their triangles | their draws |
|---|---|---|---|---|---|
| the door of house 3, a nest | 601 k | 227 | 90 | 241 k | 24 |
| the door of house 0, a nest | 584 k | 234 | 95 | 251 k | 21 |
| the door of house 2, a nest | 556 k | 214 | 92 | 243 k | 22 |
| the door of house 16, a heap | 489 k | 238 | 118 | 308 k | 25 |
| the same house's other door | 456 k | 235 | 97 | 292 k | 26 |
| the door of house 29, pipes | 526 k | 176 | 67 | 185 k | 20 |
| **the caps' landing, the dearest great city** | **2,585 k** | **462** | not counted | | |

The six dearest of 69 eyes; the middle one is 548 k with its people. The shade is 43 to 92 k triangles more, in 46 to 76 draws, each time the sun's
picture is drawn (221 to 357 k and 209 to 292 before: rock and houses no longer throw theirs there, see **The sun**). `deep-cost` in `core/Islands` prints it again.

- **Memory:** 53 MB on the card for rock, houses and cloths; the solid 28 MB, the table of sight 4 MB, the small things 2.5 MB, the people 12 MB.
- **Files:** 22.3 MB the city, 12.4 MB the people; made in half a minute and a minute and a half; the city read in 0.2 s on a worker.
- **Raising it:** at most 3 ms a frame by the code's own clock (20 while one waits in the bell). **Look:** `DEEP laid in ... s` in the log, and
  whether one part takes longer than its turn. The whole is laid at once, not as one comes near.
- **Off:** no file read, no component, no shader of it drawn, nothing asked at any dot. The page's hazes and lamps are in the deep's shaders alone.

## The sun

The beams and the pools they make on the grotto's floor come from one small picture of how deep the sun reaches under each half metre of the sea's face
(`DeepSunReach`, 600 by 368 dots, 1.8 MB), worked out on the workers in about a third of a second, again when the sun has moved half a metre at the deepest street. It knows how the
water bends the sun; the game's own shade does not, so rock and houses are left out of that and only people, small things, cloths and rods still throw theirs. The pattern in the
beams is the sea's own small waves. The window overhead is 97 degrees wide and wavers with the same waves, and each lamp has a soft ball of light.

What a dot asks, by Mesa's compiler for an AMD card (cycles, more or less, never timed):

| What draws | before | now |
|---|---|---|
| the veil, 14 steps, at every dot | 9,956 | 7,249 |
| rock | 5,254 | 5,308 |
| houses | 2,099 | 2,190 |
| people | 27,553 | 27,599 |

The kept towns' dearest city was not counted this way. **A look for the builder:** the pool on the grotto's floor at nine, noon and four, and that nothing jumps as the sun goes on.

## How it follows the great cities, and where it does not

The kept file, its reading on workers, the slices handed over, the turn a frame, the switch and the menu's row are the towns' own (`TownPacked`,
`LowWork`, `HandedOver`, `InParts`, `MenuRows`). Its rock is painted with the broken cliffs' grain and cracks and throws its shade by their passes, its houses by
the kit's; the people are drawn as the towns' crowd is. **Not a town of the list**, though: it is a wall and not a floor, so it needs a table of what sees what,
light laid in each corner, and a solid one can swim against. The kit's and the cliffs' own shaders know no clear water, so its surfaces have shaders of their own.

## One place for each rule

- Shapes, places, sight, light: `LandPlan/Deep` (C#), which the page's maker runs too.
- The water's numbers: `DeepWater.cs`; `tools/deep-page/numbers.mjs` writes them for the shaders and for the page.
- Breath, the body, the rescue, the solid: C#; `tools/deep-page/rules.mjs` turns them for the page. **The other way round**, how the people are painted is the
  page's text, turned for the shader by `skin.mjs`, and the cast is the page's, written for the game by `folk.mjs`.
- **Said twice still:** what the people do as the day goes (`DeepFolk.cs`, `page/lives.js`), and the fish. `DeepFolk.cs` runs in a browser as it is; putting the page on it is about 6 hours.

## Under water, what the game did before

The colour of the water by depth, the nets of light, beams, the line at the eye and a dull ear are the game's, on by default. Land, cliffs and the reef know them. **The kit's
houses and the broken cliffs do not**: any great city's wall seen from under water still has the old fog. One could swim to 25 m and no deeper. In the deep one goes to 57 m.

## What is a stand-in, and what is missing

| What | Now | What it would take |
|---|---|---|
| Sound | the game's dull ear alone: no hum, voices or clicks | the recipes stand (`DeepRecipes`, `DeepHearing`): 8 h to play them |
| Your bubbles, the kitchens' | `DeepSwum.Puffs` tells when; nothing is drawn | 4 h, one draw, 2 k triangles |
| Breath's signs | sight draws in; no heart to hear, no paling | 3 h, no draws |
| Your own hands, and others' bodies swimming | the game's own, lit as in air, no stroke of the arms | 12 h |
| What they say | they turn, are glad and greet, and say nothing | 6 h with the towns' talk |
| The bell | goes down and up with you in it; no deck above, no capstan, not shared | [the bell in the game](the-bell-in-the-game.md) |
| The two guests in the bell | the same man twice, sitting as the page has them | 2 h |
| Beams | steeper than the page's: the game's sun stands at 75 degrees at noon and the page's at 47; at ten and at two they slant | nothing |
| The veil's cost | 14 steps at every dot of the screen, counted above and not timed | **look** first; at half size 5 h |
| The far city | the rock ends in blue; the page's far lights are not here | 4 h, two draws |

## What strangers said

Two who were told nothing looked at the pictures. They named a sea cave market, homes grown of coral, a sunken ship and a covered street. They found near lamps burnt to white,
a square and an arc in the open water, cloths stiff as boards, and water in the bell like marble: all mended, and drawn again above. They also said, and it holds for the
page too: people who hover beside a seat, one man sitting there twice, and a ship so hung with small things that the eye finds no middle.

## Proved, and not

Proved: the whole compiles as Unity compiles it, for Windows and Mac, every shader of it too; the page's test of every way holds against the game's own collision shapes (every
door lets one through, every room has a way to air, nothing to fall through); its page's own tests pass on the game's rules. **Not proved:** a frame's time, what the card makes of the
veil, and how it feels to swim.
