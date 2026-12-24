# An island of spires: a new kind of island

Brief 406, 2026-12-24. The user, after walking in the three cities: "Seems like a new island type for these? Island with Huge tall mountain and very tall spires."
A kind of the island maker's own, made from a seed, in three sizes; the greatest is the one the city above the clouds stands on. Behind `-spire-isles`, **off. Nothing here has been seen in Unity**: the shape, the rock, the places and the tests are the game's own C#, the pictures the benches'.

![The great one, a middle one and a small one](spires.jpg)

## Tonight: how a builder with Unity raises it

| To | Start the game with |
|---|---|
| have them in the sea | `-spire-isles` (one switch; without it nothing is read or made) |
| lie off a landing | `-spire-isles -spire-start great -new-game` (or `middle`, `small`); also three rows on the Debug page, "Sail to a great island of spires" and so on |
| stand in the city on the great one | `node tools/make/town.mjs file peak-hanging`, then `-spire-isles -town peak-hanging -town-start -new-game -aboard` |

A player's build has the clouds that pass before the mountain only when made with `tools/make/build.mjs --mountain`.

**Look at first, in this order**
1. The **small** one from its landing: do the needles stand on the ground, is anything see-through, does one bump into a needle's foot?
2. The **middle** one, sailing in from 5 km: at about 1.5 to 2 km off the shore the far shape gives way to the island itself. Does the outline jump?
3. The **great** one from the landing, looking up; then the frame's time there. It is the dearest: 1,278 pieces of rock drawn from far off (1.6 million triangles), and some 70,000 trees.
4. The city on it: is any of the mountain in a room or on a way?

**What can go wrong**
- *Seconds to make the great one.* Without Unity, on four cores: some 20 s in all, of which the 2 m rock, some two thirds, is made after the island stands, and 5 s more for its trees. The vastest island of today takes some 5 s.
- *The crossing from far to near shape* has only been held by a test of the outline, never seen.
- *Another copy in the crew without the switch* sails through the land. Start all alike.
- *The wood wants `-island-plants`* (on in the game as everybody has it). A middle island has some 107,000 trees, more than any island before it: if the frame falls ashore, look there first.
- *The great one is looked for to 110 km* (`SpireIslesHanded.GreatSeenTo`), the others to 40 as every island: from 60 km on a clear dawn there should be a tooth on the line. If it shows through haze or pops in, that is the number to turn.
- *If the needles are painted like camouflage*, the corner's fields are out of order; the layout is the cliffs' own and is not changed here.

## The kind

Hard sandstone in thick flat beds, cut by upright joints: water widens the joints, the beds stay level, and what is left between them stands as needles in rows (Zhangjiajie, Meteora).

| | Small | Middle | Great |
|---|---|---|---|
| Highest spire | 150 to 400 m | 700 to 1,200 m | 3,240 m |
| The mountain under them | 0.3 of that | 0.4 | up to 2,560 m |
| Land, from its middle | 280 to 570 m | 900 to 1,410 m | some 2,400 m |
| Spires | some 27 | some 41 | 40 |
| How many a world | 6 | 3 | 1 |
| Anybody there | nobody | nobody | the city's 34 ways and 35 doors |

- **A spire** is a broken blade: flat sides that meet in edges, a top broken aslant, split or with a piece fallen, two lower ones against it, five to ten times as high as it is thick (the great one's own from 3 to 11). They stand in rows along the joints, on the crests, in the wood at the foot and in the sea before the shore. No two are alike.
- **The mountain**: one long ridge and one steep, a saddle in each, ledges and cliffs by the rock's beds, one bay with one landing that a boat can come to and a crew walk up from.
- **The great one is not a second mountain.** Its land, and the place and height of each spire, are `PeakMountain`'s (brief 393, as finished), read and not copied: when 393 changes a number, this follows. **One function cuts every spire of all three sizes: `PeakMountain.Blade`**, in the size asked for; the solid is this kind's (`SpireIsle.Rock`). That mountain is **3,240 m, not the 2,600 m of the brief**; I took it because the brief says to take 393's outline.

## Where they stand

`SpirePlaces.Great` and `Others` are the lines to change: a size, a bearing and a distance from home. The rule takes the free square nearest to that, and rather a little aside than nearer home.
Free means: no island's land near, for the great one 15 km from a city, clear of the Evening Door's quiet water, the ice and home. Tested in worlds 1 to 6 at 112 km (it stands over 90 km off in each), and in worlds 1 to 3 at 30 and 60 km.
No other island moves when the switch is on.

**Proposed:** the great one at 112 km, out of home's sight; the middle ones at 48 to 84 km; the small ones at 26 to 70 km, so that none is met on the first evening and a crew has seen two small ones before it hears of the great one.

## How the game carries the needles

| Part | How |
|---|---|
| The rock | A solid of its own (`SpireIsle.Rock`), skinned a piece at a time as the city's rock already is (`SpireCliffs`, an `IBrokenRock`). Its sides are too steep for a height map; none hangs over, so nothing ends in the air |
| The ground | The island maker's height map (641 points a side at most, 8.6 MB), without the needles; in each needle thick enough a core that nowhere shows |
| From afar | `SpireFar`: each needle a body of fourteen sides cut from the same solid, laid over the far ground (`RockFar`) |
| What one bumps into | The rock within 50 m of the ground, everywhere on the island; the city brings its own floors |
| Behind the eye | The game's own hiding of pieces; nothing new |
| Memory | The great one's rock 82 MB (25 at 4 m, 57 at 2 m), a middle one's some 11, a small one's 1.3 |

**The seat of the city:** the city's square lies with its middle at the great island's middle, 2,225 m up. Tests: its rock is the same at every place tried round the city, no needle comes within 3 m of a way, a door or the basket, and the mountain stays 600 m under them or inside the rock.

## What it does to the rest

- **Wind.** The game's lee already counts any high ground, so a crew behind a middle one finds still water; for the great one the study's mend still holds (its lee ends at a step 12 km out).
- **Weather that passes.** Only the great one is higher than the clouds' floor (1,500 m), and it alone is told to the clouds.
- **Wood.** The island maker's own jungle, thick at the foot, thinning to a ragged tree line, none on a needle, on the landing or in the city's square (18,000 trees on a small one, 107,000 on a middle one, some 70,000 on the great one).
- **Gulls, water, a village.** Not made. Proposed: birds on the needles in the sea, so that they are heard before they are seen in fog; a fall in the bay for water; no village, only an old fire ring at the landing.

**One thing worth the climb**
- *Small:* on the saddle, a flat stone from which one sees which way the next island lies, and somebody's carved mark pointing to it.
- *Middle:* a rope left hanging between two needles, and on the far one a nest with a spar in it that no tree here grew.
- *Great:* the city. From the sea nobody can tell that it is the one with people, but for one lamp at night.

## What strangers said

Five, told nothing, three pictures each. Nobody said mushroom, tower blocks or cactus. **All five would go there.** Two called it "The Needles" unasked, three "Cathedral Island", others "Witchspire" and "Castle Rock".

| | First word from far off | Near to |
|---|---|---|
| Round 1 (great, middle, small) | evil castle; fairy-tale castle; castle | witch hats, termite mounds; stone needles; chimneys |
| Round 2, the needles lopsided, finned and with wider feet (middle, small) | fairy castle; fairy-tale castle | stone needles, termite mounds; rock spires, "the castle turned out to be stone" |

They guess it far too low (150 m for a middle one of 778 m, 600 for the great one): nothing beside it says how big it is. (These two rounds saw cones with rough skin; the blades of the pictures here came after.) What they called fake is mostly the bench's stand-in trees and ground; the even bands in the rock ("brickwork") are the city rock's own paint, and that is ours to mend.

![From 25, 8, 2 and 0.3 km](from-the-sea.jpg)

## Decided (the curator, 24 December)

3,240 m stays. Three middle and six small a world, where they are asked for now. Trees before the way up.
**Next:** the rock's paint in level beds and bands (`look/1660-every-cliff-in-flows`); the carved stone, the rope and the nest, the fire rings; birds on the needles in the sea; the way up.

## What is weak

- From far off strangers say castle first; the curator calls that the pull. Birds round the needles would give it its size; the outline alone does not.
- The wind, the lee and the great one's cost in a real frame are reasoned, not measured.
- On the small ones the 4 m rock loses the thinnest edges of a blade; from near, the finer rock has them.
- The way up from the landing is not cut on any size. The study's way was found on another mountain and does not fit this one.
- The layers of `look/1660-every-cliff-in-flows` are not merged: it changes a dozen shared rock files that also changed on the peak's branch. The needles are painted as the city's rock is.
