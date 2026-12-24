# The diving bell: is it a good quarter of an hour for four friends?

Brief 319. A way down to the city under the sea, made as a toy before anybody draws it well. Play it: the branch `pages/bell`; how it is made: `tools/bell-page/README.md`.
What it stands on: [what was real](what-was-real.md). Beside it: [three other ways down](three-other-ways.md). For the user: [open questions](open-questions.md).

**The answer: below, yes. On deck, half yes. Worth building, if the deck is given more to see.** Every diver's best moment was the race back to the lit bell on the last of a breath, with something in the arms.
On deck the best was a rope that jerks because a friend has caught what one sent; the worst was minutes of heaving without knowing what for. Trust comes and goes just as hoped: it holds while each pull is answered, and breaks at a silence.

**How far to believe that.** The players were fourteen agents who saw still pictures and gave orders by words, two at most in one round. No person has played it, never three or four at once, and **no stranger brought a find
all the way to the deck**. The last changes (the first find moved into sight, knocks that ran together, ropes that catch a load under the rim) were played only by the scripted mates and the tests.

![](1-the-deck.jpg) ![](2-looking-down.jpg) ![](3-bad-air.jpg) ![](4-the-way-back.jpg) ![](5-a-lamp-not-ours.jpg)

## What one does

| On deck | Below |
|---|---|
| Lift the brake: she sinks, faster the longer it is held. Let go: she stops. | Watch the wall go by in the windows, and the water climb the staves. |
| Take a bar and walk: she rises. Stand at the bar with the brake lifted: she goes down gently. | Pull the cord. The pulls that follow each other closely are one word. |
| Let the barrel run on its own rope, feel somebody take it, haul it back. | Look down for the barrel, take hold, pull it up under the rim: a rush, and the water drops. |
| Draw the yard in to the wall or out from it. | Look down and walk: out under the rim, on one breath. |
| Look down through a bucket with a glass bottom. | Carry something home, alone or two to a load. |

No new button and no number on the screen. What tells one how things stand: the lamp's flame, one's own breath, rags on the rope at every fifth metre, four wooden tongues at the clapper that keep the last word, the sound of the
rope, the light in the bell's windows from outside.

## The rules (`unity/Assets/Boat/Scripts/Games/`, plain C#, tests in `core/Tests.Games/DivingBellTests` and `BellMatesTests`)

| File | Rule | Its numbers |
|---|---|---|
| `BellAir` | Boyle's rule; breath and the lamp's flame foul the air; new air thins what is foul; what does not fit goes out under the rim | 2 m³; the flame is gone and people begin to faint at 62% foul |
| `BellRope` | the weight on the bars, the brake, the wear where the rope lies over its block | 2.6 t less her air: heavy when deep, light when air is sent down |
| `AirBarrel` | the second line; led in under the rim, caught, tipped, torn away if hauled | 1.6 m³, down at 1.7 m/s, up at 1.05 |
| `BellSea` | the swell that gets up at 5½ minutes, told from 4½; the wall with its ledges and its overhang | fixed by the clock and the place, never rolled |
| `BellDiver` | one breath, shorter from bad air and under a load; ears that hurt when she drops fast | 24 s |
| `BellCord` | pulls and words; what a word means is nowhere written | a word ends after 1.7 s |
| `ReefLamp` | the lamp that is not ours: comes to a bell that hangs deep, says back the last word on the cord, then lights the deepest find | flees within 1.7 m |
| `BellRound` | all of it together; who faints wakes on deck | |
| `MateAbove`, `MateBelow`, `MateBeside` | whoever is missing: on deck, below, at the next bar | one is stop, two down, three up, four air: their own agreement |

The dangers and their signs:

| Danger | Its sign | What helps |
|---|---|---|
| bad air | the flame low and yellow, breath short, the edge of sight dark | a barrel; going up |
| the rope wears through where it stands still | strands stand out at the yard's end, a higher creak, at three quarters a crack; the ship's hand says so once | heave or lower a yard |
| the swell | a dark line on the horizon and more wind, a minute before | be up, or keep the rope moving |
| a ledge below, an overhang above | lead grinds on rock, she leans, her air spills; on deck the rope goes slack, or the bars stop | heave; draw the yard out |
| a dropped bell | the ears, and all sounds dull for twenty seconds | the brake in short lifts |

## Played, changed, played again

Each round: one alone below, one alone on deck, two together (`tools/bell-page/play.mjs`); in the last only the two alone.

| Round | What they said | What was changed after it |
|---|---|---|
| 1 | "I had the cure in my hand twice and still drowned": the barrel hung unseen outside the rim. Nobody could count the knocks. On deck nothing showed how deep she hung. The rope parted; its three signs were understood as danger, not what to do. | The barrel is led in under the rim. The clapper keeps the last word on four tongues. Rags on the rope. Lit windows. A glass bucket. Walking the bars heaves whichever way one faces, standing holds back. The ship's hand speaks of the worn rope. |
| 2 | "Letting go of the brake on the single knock" and the first barrel tipped in were the best; one pull for both "stop" and "air" the worst: a bell full of bad air was not heard. Heaved under the overhang, a bell was lost. Two fell through the gap in the rail. | One is stop, four is air. The mate feels her hold fast and swings her free. A rope across the gap until she is up. The blue rope is the barrel's. |
| 3 | "I pulled once and one knock came back; then two, one, two ... and I had each hand ready." But answers cut a word in two, so "up" came through as "down". "I worked hard for 8 minutes and don't know what for." Three minutes winding up an empty bell. | Each end's pulls are counted apart. More hands heave faster. The ship's hand says what came up. Coughing on deck when somebody wakes there. Foam where air comes up. The lamp eats air too. |
| Last | "I never had reason to doubt them" (below). On deck the mate's repeats ran together into nine knocks and ninety. The first find was not to be seen from the bell. | The mate waits before saying a thing again (a test holds it). The find lies where one sees it on the way down. Ropes under the rim catch a load. |

**The best moment.** Turning round with the bird in one's arms and seeing the bell hang there with her windows lit, farther than one thought. The second: a pale lamp under one's feet that is nobody's.

**What is dull.** The ride down (45 seconds at first, about 30 now). The capstan for whoever sees only sea and planks. Waiting on deck after waking there.

**By script** (`node tools/bell-page/through.mjs`), two mates who make no mistakes and speak only by the cord:

| | one below | two below |
|---|---|---|
| all up, or given up, after | 245 s | 628 s |
| finds, of three | 3 | 2 |
| barrels of air | 0 | 2 |
| words on the cord | 26 | 64 |
| longest silence | 41 s | 62 s |
| longest with nothing to do on deck | 26 s | 24 s |
| out in the water | 39 s | 22 s |
| woke on deck | 0 times | 1 times |
| flame low after | 121 s | 73 s |

People are far slower: the pairs were still at it after seven to twelve minutes, so for them the swell comes in the middle and air matters more.

**Do first, if it is built:**

1. Give the deck eyes: a lamp's glow and a boil of bubbles one can read, and the find swung over the rail into somebody's arms. The deck player must know what the work was for.
2. Shorten the way back after a faint.
3. Four people, by voice, one evening. Only that answers the question in the title.

**Weak in the toy:** the bodies are sticks and their arms stiff; coral sits on the rock like buttons; coming in from under the rim is fiddly; a phone was never tried (some 200,000 triangles).

## What the game would need (written down, nothing changed)

- These rules read no clock and no scene. They sit in `Games/` because they are a round among friends; if the bell stays they want a module of their own, with the sea's and the reef's heights handed in instead of `BellSea`.
- A ship with a yard that swings out, a capstan that several hands walk, and a hold on a rope that pays out. A body that swims with a load and holds one breath. The body in a cave (brief 315) and the sea from below (brief 318) are near neighbours.
- The page steps the round on one machine and tells the others, fifteen times a second. The game's own way of sharing a boat would do the same.
- Never seen in Unity. Its water, rock and people are stand-ins made in an evening.
