# The third note stands in the game (brief 390)

Humming with the people of the city under the sea ([the study](../../cities/deep/third-note.md), its page `pages/the-third-note`) in the game itself, behind **`-the-third-note`** beside `-the-deep`, both off.
**Nobody has seen it in Unity and nobody has heard it.** Its code and shaders compile as Unity would compile them (`tools/check/unity-compile.mjs`), its rules are played whole in plain C#, and the pictures are drawn by the game's own shaders from those same rules.

## For the builder with Unity: one command

Build (`node tools/make/compile.mjs build`, `node tools/make/build.mjs`), then

```sh
node tools/make/deep.mjs third <folder>       # makes the city's file and its people's anew (the people's has a new format: an old one is refused), copies the build; double-click "Hum the third note.cmd"
node tools/make/net.mjs <folder> 200 --game -the-deep --game -the-deep-start --game -the-third-note --game -start-hour --game 12 --game -day-minutes --game 96     # two on one machine
```

One waits in the diving bell until the city stands, then is put before the child, 17 m down. Debug menu: "The third note: to the child", "The third note: the hour the lamps are fed". Lines beginning `THIRD` in the log say who hums and what the host decided. **Headphones.**

**What to do:** close an empty hand and keep it closed; you hum. Look up for high, down for low. Before the child, look at it and hum until the beating slows and stands. Follow it to the net; hum when he pulls. Then the one before the shut door, below and behind: a note, or only stay. Air: straight up, some six seconds with the run key.

| Look at, listen for | It should | If not |
|---|---|---|
| **the beat, with shut eyes before the child** | slow down as you come near the note, and stand | `ThirdVoices`, `ThirdNote.Drawn` |
| the chord when it is in | ring inside your head, not only get louder | `ThirdSung.skull`, `ThirdVoices.Rings` |
| how loud it is beside the boat, the water, a friend's voice | a throat near you; one's own softest. The levels are guesses | `ThirdVoices.Volume` |
| your own hand, looking down | a loose fist on the breastbone, not in it; the other arm still swims | `ThirdInPlay.Bone` |
| a friend's hand | the same, for as long as they hum | `ThirdInPlay.Grip` |
| two of you, one hums | both hear the chord at the same moment | `ThirdKeeping.Ahead` (0.35 s); raise it on a slow line |
| the light on their skin | bands run fast, slow, stand, and then the whole skin lights | `_DEEP_BEATS` in `DeepFolk.shader` |
| the child when it has laughed | swims ahead to the net, no leap | `ThirdKeeping.ChildAt` |
| the net's rope | goes to both his hands and stays in them as he pulls | `ThirdFolk.Rope` |
| a friend joining after the child has laughed | sees it where it is, and hears no chord a second time | `ThirdInPlay.Tell` |
| dusk (18.6): stay near | all hum, then fall silent for one missing note; hum it | `ThirdKeeping.TownSince` |
| the cost, `ThirdInPlay.Update`, `ThirdPlayed.Update` | not measured in Unity. The sound of eight throats takes 4 to 7 % of one core here, on the sound's own thread | |

## How does one hum?

Three ways were tried, two of them by 24 made-up strangers who know nothing, close a hand now and then, let their eyes wander, and once they hear themselves go by the beat alone (`core/Tests.Sound/ThirdWaysTests`).

| Way | The child's note | The note at the door | Against it |
|---|---|---|---|
| **a closed hand, as high as one looks** (taken) | 8 s, 29 at worst | 21 s, 33 at worst | for the note at the door one's eyes leave whoever one sings to (25 degrees up) |
| a closed hand, the look lifts it and the eyes stay | 7 s, 29 at worst | 20 s, 33 at worst | the look stops looking: a second rule for the same stick, for no gain |
| one's own throat, by the microphone | a hum aloud is found to a quarter of a tone | the same | below |

**The microphone fails three ways.** Without headphones it hears the game: with nobody humming, the lonely one's own note out of the speakers was taken for a hum with near certainty, so it would answer itself. Beside a sleeping child a whisper is not found at all. And whoever has none could not play.
**So nobody needs one.** The hand hums, and the game sings the note. The microphone stays what it is: a friend who hums aloud is heard as always, and changes nothing.

Why a stranger finds the hand: an empty hand under water does nothing else, so the first press hums, and a look straight at the child is within two degrees of its note, so it beats at once. That is the argument; **a made-up stranger cannot say whether a real one would think of pressing.** Give it to somebody who has read nothing.

The strangers found one fault in the study's rule. A beat slower than about one in a second and a half sounds still, but the rule did not take it for still, and two of 24 hummed for ever at a child that never laughed. `ThirdNote.StillUnder` went from 0.4 to 0.75; the page has the same number in this branch, and the one online does not yet.

## What the game had, and what was missing

| | Serves as it is | Was missing | Size |
|---|---|---|---|
| the sums | `ThirdNote`, `ThirdNoteLeft`, the chords, the hearing under water | lay in the sound module, which the city may not use: moved down to `LandPlan/Deep` | `ReefChord` |
| who is answered, for a whole crew | the page's `third.js`, for one player | several who hum, who decides, leaving, joining, the next day | `ThirdKeeping`, 367 lines |
| the hand | the hand's closing; a hand held on something, own and a friend's, made for the chair (`CarriedElse`) | that a swimmer's hand can be held so; several who say so | `ThirdHum`, 38 lines, 10 in the sailor |
| the throats | the ears' dulling under water | a sound made as it is heard, not a clip | `ThirdVoices`, 154 lines |
| the three people | the deep's people, their skin, all their moves but three | those moves in the kept file; the light that beats | `ThirdFolk`, 163 lines; one word in the shader |
| net, door, rope | the small things' drawing | their shapes | `ThirdShapes`, 80 lines |
| the hour of the lamps | the town's hum as a recipe | made on a worker, played by the world's clock | in `ThirdVoices` |
| a second computer | the shared world's way of asking and telling | two messages: how high one hums, 12 times a second while one does; the whole as some 100 letters, twice a second | 10 lines |
| breath | `DeepBreath` | humming costs what a stroke costs | 2 lines |

## How it is kept right

Every machine hums from the world's own clock, so while nobody sings all of them already hum alike. The host alone decides that a note is in, and says so for a moment 0.35 s ahead; until then the two tones stand together, and then the chord begins on both machines at once.
`core/Tests.Landplan/ThirdPlayedTests` plays two machines a tenth of a second apart: one alone, and a friend whose machine does not decide, each from the child to the door; both chords within a frame; a wrong note, a late hum, a hum at nobody; staying beside the door; a friend who leaves in the middle of a hum or with the net half up; the one who decides leaving; somebody joining half way; nobody coming.
**After each of them they wait again the next day,** and nobody comes or goes while one of us is within 28 m. If nobody comes, the town puts the missing note in itself at the hour of the lamps.

Off, nothing of it is made, sent, sung or drawn, and the shader's form is not in use. The people's file is 0.1 MB larger for everybody with `-the-deep`.

## The six moments, beside the page's

| The page | The game's shaders |
|---|---|
| ![](page-1.jpg) | ![](1-the-child.jpg) |
| ![](page-2.jpg) | ![](2-nearly.jpg) |
| ![](page-3.jpg) | ![](3-it-laughs.jpg) |
| ![](page-4.jpg) | ![](4-the-net-is-light.jpg) |
| ![](page-5.jpg) | ![](5-before-the-door.jpg) |
| ![](page-6.jpg) | ![](6-it-is-in.jpg) |

Close by: ![](a-the-childs-face.jpg) ![](b-the-haulers-hands.jpg) ![](c-the-hand-on-the-door.jpg)

More: ![](7-only-there.jpg) ![](8-the-hour-of-the-lamps.jpg) ![](9-ones-own-hand.jpg) ![](10-a-friend.jpg)

`node tools/deep-bench/bench.mjs <the-deep.town> <folder> --eyes third --size 1600x900 --fine 2 --hour 11.4` draws them again (a minute and a half). **The players' bodies there are stand-ins,** one's own with its head left out; the game's are the players', and how their hand lies is the first thing to look at.

## Weak still

- **No bubbles:** the page lets small ones go as one hums. The game draws none of anybody's yet (4 h, for the breath's as well).
- The hauler's fists curl but do not close round the rope; close by one sees it end at the palm.
- The door burns red under the house's ember lamp, where the page's is dark.
- Who answers is whoever is nearest, not whom one looks at.
- The town's other sounds are not in the game, so its hum at dusk comes out of a silence.
- The rest of the study's page was joined to the deep's newer page in this branch (its tests pass); it was not published.

**For the user:** "May a player hum back?" and "Does one hum by looking or by the hand's height?" in `docs/design/cities/deep/open-questions.md` are built as proposed there, behind the switch.
