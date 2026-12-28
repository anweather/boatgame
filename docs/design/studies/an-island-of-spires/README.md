# An island of spires: a new kind of island

Brief 406, 2026-12-24. The user, after walking in the three cities: "Seems like a new island type for these? Island with Huge tall mountain and very tall spires."
A kind of the island maker's own, made from a seed, in three sizes; the greatest is the one the city above the clouds stands on. Behind `-spire-isles`, **off. Nothing here has been seen in Unity**: the shape, the rock, the places and the tests are the game's own C#, the pictures the benches'.

![The great one, a middle one and a small one](spires.jpg)

## The nest is climbed (the second round of brief 427)

![The rope and its perch; from the nest; the great one's cloud in layers at first light and at evening](the-nest.jpg)

- **Up the rope and over, hand over hand** (`SpireClimb`): walk into the rope that hangs at the end of the way and one goes up it as up any ladder, to the side of a perch of boards on the needle (46 to 61 m); walk out from the perch and one hangs under the long rope by both hands and goes along it (28 to 84 m) to the nest. No new button. Both hands must be empty for the long rope; a jump lets go, and one falls. There and back 4 to 7 minutes. A test goes it on four islands with the sailor's own rules and finds no rock in the way and something to stand on at both ends.
- **What one sees only from up there:** between the two needles, over the wood and the sea, an arrow of pale stones 18 m long in a clearing. It points to the island with the city.
- **The wood from far off** was bare in the bench's picture only: in the game 14,170 trees stand on a middle one's far shape (104,000 triangles). The bench has the leaves' colour now.
- **The great one's collar of cloud** lies in layers one sees through between (`MountainCloud.hlsl`): sums on noise that was read already, no texture read more, compiled in only while the mountain stands (`SKY_MOUNTAIN`). It is the same cloud the city above the clouds has: **look at that city's pictures once with it.** Not timed on a graphics card.
- **For whoever draws the calm behind a needle on the water:** `SeaLee.hlsl` would need the eight nearest needles (place and half thickness, from `WindRound.posts`) in one array and `WindRound.Behind`'s sums after its hills', under a keyword of its own so that without needles nothing is asked.
- **Not done:** the spar in the nest cannot be taken; a friend is seen climbing the rope over with a ladder's body, not hanging; the rock in level beds still waits (that branch said NOT READY at 13:30). **Not seen in Unity.**

## The round of brief 427: one can go there

![First light and evening from 8 km; the landings; down on the raft; the stone; the rope; the lamp](go-there.jpg)

- **The way up** is cut into the land on every small and middle one, from the seed: from the landing past a **brow** from which one looks down on one's own raft, over the saddle; on the small ones on to the foot of the highest needle and half way round it, on the middle ones to the needle with the rope. The walker of the other islands goes it on the ground as drawn, with the needles' rock in the way, on eight islands of eight tried (`SpireWalkTests`). Small: 640 to 1,150 m of way, up to 57 to 112 m; middle: 1.8 to 3.8 km, up to 245 to 360 m; nowhere steeper than one in two. The great one has its stair and baskets (brief 411).
- **What one finds:** at the landing a rag on a stick and an old fire ring. On the saddle a flat stone with an arrow and three strokes cut in it, pointing at the next island, which one sees from there on 16 of 18 islands in worlds 1 and 2; one can sit on it. On a middle one a rope hangs down a needle to one's hand and over to the next, and there lies a nest with a spar in it. It is climbed since (above). Behind a small one's highest needle a stone tied with a rag. The great one shows the sea one lamp, from the landing's side and ten sides of 24 in all; clouds may hide it.
- **The wind among the needles:** nearly still for four widths behind one and back by ten, the wake's edges swinging; harder in a gap the narrower it is; **every gap sings its own low note** (46 to 165 Hz) and only when it blows. It is a part of the wind shadow, so sails, waves and ears have the same answer.
- **One rule with the island cut in two** (brief 421): the wind in a street between walls is `Climate/StreetWind`, with that branch's own numbers. **To do there:** let `CutWind` call `StreetWind.Along` and `Squeezed` in place of its copies; its `WindTurned` comes after the wind shadow and does not get in the way.

**Six strangers, told nothing** (great at first light, a middle one at evening, its landing, down on the raft):

| | They said |
|---|---|
| How high is the great one (3,240 m)? | 300, 350, 350, 400, 450, 600 m |
| How high is the middle one (778 m)? | 80, 120, 120, 120, 120, 150 m |
| What is it? | a steep rock island with needles and a collar of cloud; a ruined castle or a crown on a low island |
| Would you go there? | **six of six** |
| What first? | five go to the old fire to see whether it is warm; then up to the needles |

**The size is not won:** the goal was 1,500 m for the great one. True birds are too small to be seen from 8 km (1.15 m across is under a dot), and the haze is left alone, as the curator asked. What they called fake is mostly the bench: stand-in trees, bare ground, no surf. Two things they named are answered above: the cloud's collar in one hard puff, and the middle one bare from far.

**Not done in this round:** the rock in level beds waits for the one branch of all cliffs (brief 426), not READY when this was written. **Not seen or heard in Unity:** any of it. The sea's shaders do not know the wind among the needles, so no calm patch is drawn on the water behind one.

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

**One thing worth the climb** (made in brief 427, above)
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
**Next:** the rock's paint in level beds and bands (`look/1660-every-cliff-in-flows`); birds on the needles in the sea.

## What is weak

- From far off strangers say castle first; the curator calls that the pull. Birds round the needles would give it its size; the outline alone does not.
- The wind, the lee and the great one's cost in a real frame are reasoned, not measured.
- On the small ones the 4 m rock loses the thinnest edges of a blade; from near, the finer rock has them.
- The wind shadow takes a small one's highest needle for the height of its whole hill, so its lee is longer than its broad mountain gives.
- The layers of `look/1660-every-cliff-in-flows` are not merged: it changes a dozen shared rock files that also changed on the peak's branch. The needles are painted as the city's rock is.
