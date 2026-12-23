# The people come alive: what they feel, say and do (issue #149)

The user, 2026-12-22: "People look good. How are the emotions and gestures that people do?" There were seven looks on a still face and six still poses. Now there are
fourteen looks that mix, eyes that look at things, a mouth that moves with a voice, and sixty-eight moves.

**See first:** [two friends talking on the raft](friends-talking.gif), [a village at work](village-at-work.gif), [a great wave](a-great-wave.gif).

## The films

| Film | What to look for |
|---|---|
| [friends-talking.gif](friends-talking.gif) | Mouths, eyes and hands; who listens looks at who speaks; the eyes go to what is pointed at |
| [village-at-work.gif](village-at-work.gif) | Ten seconds: net, pot, loom, mallet, broom, scraper, a log and a basket carried, tag through the middle |
| [a-great-wave.gif](a-great-wave.gif) | Hauling, "look there!", afraid and braced, out of breath, a hand on the shoulder |
| [all-it-can-feel.gif](all-it-can-feel.gif) | One face through fourteen looks and two that are mixed |
| [greetings-in-three-cities.gif](greetings-in-three-cities.gif) | A hand on the rib; two flat hands; hands cupped round a small light |
| [first-sight-of-land.gif](first-sight-of-land.gif) | A look along the horizon, a point, the other gets up, both cheer |
| [up-you-get.gif](up-you-get.gif) | Helped up by the hand, thanks, a hand on the shoulder |
| [children.gif](children.gif) | Tag, a hopping game, a stone thrown to skip, a ride on the shoulders |
| [a-voice-moves-the-mouth.gif](a-voice-moves-the-mouth.gif) | Two faces driven by the level of a spoken voice, drawn under them: loud, soft, a pause, a shout, a laugh. The voice is a machine's; the smile and the laughing look are set by hand |

## The strips

Seven frames a move, on different people: [meeting and parting](gestures-1.jpg), [showing and asking](gestures-2.jpg), [together and in the cold](gestures-3.jpg), [the cities' own](cities-1.jpg) and
[the rest of them](cities-2.jpg), [at work](work.jpg), [at rest, and the children](rest-and-children.jpg), [a sailor's body](a-sailor-s-body.jpg). The faces: [baker](faces-baker.jpg), [smith](faces-smith.jpg),
[old singer](faces-old-singer.jpg), [healer](faces-healer.jpg).

## 1. Faces

Every look is one blend shape, from 0 to 1, made alike on every face (`LOOKS` in [`../making/folk.py`](../making/folk.py)).

- **Mended:** worry (brows drawn up and together) and strain (eyes screwed up, lips pressed down: no longer a grin). Smile and laugh are as they were.
- **New:** `Sad`, `Afraid`, `Stern`, `Tired`, `Cold`, `Moved`, `Proud`, `Listening`. Two small ones for life: `BrowUp` (a flash of the brows on greeting or on a stressed word) and `Squint` (against the sun).
- **Mixed:** weights add. When all the feelings together pass 1.25 they are scaled down to it.
- **Mouths:** `SayAh`, `SayEe`, `SayOh`, `SayOo`, and `SayMm`, lips shut. While someone speaks, the mouth's part of a feeling gives way by up to 45%.
- **Eyes:** `LookLeft`, `LookRight` (31 degrees at 1), `LookUp`, `LookDown` (24 degrees; the lid goes with the eye). They are shapes and not bones, so the skeleton keeps its 53.

### What a face does with nobody asking

[`../making/life.py`](../making/life.py) is the whole of it, about 150 lines with no Blender in them: the sums to carry over to C#.

- **`Loudness`** turns a voice's level into 0 to 1 against that voice's own loudest, so a quiet microphone still moves the mouth and its hiss does not.
- **The mouth** is driven by that alone. It opens fast (30 a second) and shuts slower (17), it moves on the beats of the voice more than on its height, and it tires after 0.16 s, so it cannot hang open. Each time the loudness rises again, about once a syllable, it moves to another of the four shapes, never the same twice.
  A pause shuts the lips. A loud word gives a small nod.
- **Eyes** jump to a thing in about 0.05 s. The head follows for 62% of the way in about a third of a second, and the eyes turn back in the head as it arrives. They are never quite still: a small jump every 0.5 to 1.7 s.
- **Blinks** come every 1.8 to 5.2 s, one in six double, and one with any large turn of the eyes. `LIDS` says how far each look has already shut the lid, so that a blink ends shut and never past it.
- **The body** breathes, sways, and moves its weight from one foot to the other with the feet held still.

Its picks (which mouth shape, when to blink) come from a seed a person. They change only the look, and nothing in play depends on them.

## 2 and 3. The moves

Sixty-eight files in [`../moves/`](../moves/), one a move, listed with their length and what they are in [`moves.json`](../moves/moves.json). The largest is 47 KB and all together are 2 MB.

- **Gestures (23):** Greet, Hail, Nod, Yes, No, Thanks, Farewell, Beckon, LookThere, ThatWay, PointSky, Shrug, HoldOut, Clap, Cheer, Hush, ShieldEyes, Listen, HandOnShoulder, HelpUp and GetUp (one for each of the two), WarmHands, Shiver.
  Hail, Cheer, PointSky and LookThere are the large ones, with the whole arm away from the body.
- **The cities' own (17), each from its guide:** bone BoneTruth; stilt StiltSame, StiltHeel; caps CapLight, CapFaceTheWay; chalk ChalkPlank, ChalkDust; salt SaltWeigh, SaltBrush; hulks HulkKnots, HulkTap; cone ConePlume; giant GiantHush, GiantThanks;
  rookery RookChin, RookKnot, RookThanks. The guides forbid some of the common ones: caps and rookery people never point with a hand, and nobody in the bone city waves near a lamp.
- **At work:** MendNet, StirPot, Weave, Hammer, CarryOnShoulder, CarryInHands, Sweep, ScrapeHull. **At rest:** Stand, SitByFire, Talk, Hark (listening), Doze, FeedChild. **Going:** Walk, TurnLeft and TurnRight (a quarter turn, the feet stepping).
- **Children:** Fed, Chase, Flee, SkipStone, Hop, OnShoulders (and BearChild, the grown-up under it).
- **A sailor's body:** Haul, Brace, Winded, FishOn.

The lines a person says (`TalkKind`) and their move, unless their city has its own:

| Line | Move | Line | Move |
|---|---|---|---|
| Greeting | Greet, or Hail over 8 m | Way, WayFar | ThatWay; LookThere if it can be seen |
| Nod, Heard | Nod | Unknown | Shrug |
| LeaveTaking | Farewell | Ask | HoldOut, the token on the palm |
| Yes, Taken | Yes | Refused | No |
| No | No | Done | Thanks, or Clap |
| Thanks | Thanks | Weather | PointSky; fog or storm, ShieldEyes |

**How they are made.** [`../making/moves.py`](../making/moves.py) holds key poses ("the palm on the chest, fingers across"), and [`../making/move.py`](../making/move.py) works out the joints, eases between them, and lets the hand and head trail a little behind the arm and
the body. Files are at 20 frames a second with the needless keys left out. The face's part of a move is in the same file, as weights on a mesh named `Body`.

**On other people.** One set is made on a grown body (`man`) and the children's on a child's (`boy`). A move plays on anyone by turning each bone as far from the T-pose as it was turned there; Unity's Humanoid does this.
Measured over nine moves where the hands must meet something, on all thirty: a wrist is 0.2 to 7 cm off in the middle case, and 13 cm at worst, on the most stooped of the old. In play a small reach closes that gap. **The pictures here solve each move on the
person's own body**, so they show what it looks like with that reach.

**Two people never move as one.** Each has a pace of their own (0.92 to 1.07 times), and two who do the same thing should start at least a third of a second apart, one of them with the smaller gesture. **Weight goes first:** when one
move gives way to another, hips and feet change over the first 70% of the time, the back a little after, the arms last (`blend` in `move.py`).

## 4. What a player's body says by itself

No button is added (D7). Left, what the game already knows; right, what the others see. The strongest wins; the next may show at half strength.

| What happens | On the face | On the body |
|---|---|---|
| Hauling a rope, a log lifted, an oar pulled hard | `Effort` on the pull, gone on the reach | Haul: the weight thrown back |
| A great wave coming, seen or not | `Afraid`, eyes to its crest | Brace, from about 3 s before it; a hand on something fixed stays there |
| A gust, the deck past 15 degrees | `Surprise`, then `Effort` | Knees bent, arms out: Brace at a third |
| Cold rain, the ice wind, just out of cold water | `Cold` | Shiver when the hands are empty, else only the small shake |
| Running or swimming long | `Tired`, mouth open with the breath | The chest heaves; Winded once at a stop, if nothing is held |
| Someone speaks within 12 m | `Listening` at a third | Eyes to them in a moment, the head after; back after 2 to 4 s of quiet |
| You speak (voice chat) | The mouth; brows on the loud words | A small nod on the loud words |
| Someone points or an arm goes up | `BrowUp` | Eyes along the arm to what it points at |
| A fish on the line | `Surprise`, then laughing and straining by turns | FishOn: the line jumps in the hands |
| The first sight of land, or home again | `Surprise`, then `Smile` | Eyes to it. Nothing more: the cheer is the player's own |
| A sail drawing well, a race won, a hard thing done | `Proud` | Taller, the chin up |
| Low sun in the eyes | `Squint` | The free hand up to the brow, if it stays so for 3 s |
| By a fire in the evening | Eases to rest | WarmHands or SitByFire while seated and empty-handed |
| Late, long awake, passing time | `Tired`, slow blinks | Doze, in a resting place |
| A mate in the water, or hurt | `Worry` | Eyes stay on them |
| A thing given or received | `Smile`, eyes from the thing to the face | None: the hands are the player's |
| A close scrape, just past | `Afraid`, turning to `Laugh` over 2 s | A breath out, the shoulders down |

**What the two hands say already,** when they are empty:

| What the player does | What the others see |
|---|---|
| One hand raised and swung | A wave: the others' brows go up |
| One hand held out at something | The fingers close to a point, and the others' eyes follow it |
| One hand held out at a person near by | It opens: a hand to take, to help up or to be given a thing |
| Both hands up | A cheer: `Laugh` |
| A hand on a mate | It rests on the shoulder |

A body never moves the player's own view, nor a hand that is holding something.

## What still looks stiff

- **Cloth and hair do not follow.** Sleeves stand out like boards when an arm is raised, a braid turns with the head as one piece, and a wrap stretches between the knees.
- **Fingers** go from one shape to another together. On cupped or folded hands they stay a little spread.
- **The knees and hips** do little in the gestures. Someone standing and speaking is alive from the waist up.
- **Starting and stopping a walk** have no moves of their own. Films cross-fade, and a foot can slide.
- **Tired, stern and strain** depend on the brows, so on a face with a low fringe they are weak.
- The loom's shuttle, the net and the pot are stand-ins for the pictures and are not made for the game.
- The great wave, sea, huts and light are this study's own quick drawing, not the game's.

## What a builder with Unity does next

**[`../in-the-game.md`](../in-the-game.md) is the list to follow now;** steps 1 to 5 below are written. One thing below is wrong: `VoiceMeter.Level` is measured once a
second, too slow for a mouth, so `VoiceMeter.Quick` was added beside it.

1. **The voice-driven mouth.** Take `Mouth` in `life.py` to plain C# in the core, with its tests: silence with a hissing microphone keeps the lips shut, and they are never more than 0.4 open for longer than 0.4 s. On the voice in the film (a made one, not a person's recording) silence gave 0 and the longest was 0.38 s. Feed `Loudness` with `VoiceMeter.Level` (`Scripts/Net/VoiceMeter.cs`), which is already measured for each friend's voice.
   For villagers use `loud` in `Murmur`'s beats. Set the five `Say` shapes on `Body`.
2. **The eyes.** Take `Life` the same way: given a point to look at, it gives the four `Look` shapes, `Blink`, and the turn of head and neck. First thing to look at: whoever is speaking.
3. **Bring in the shapes.** Use `man`, `boy`, `boatwright`, `healer`, `sled-maker`, `child-3`, `ice-cutter-in-own-clothes` and `grower-in-own-clothes` in [`../models/`](../models/): they are made again with the new shapes (1.6 to 2.4 MB). The other eight have the old ones; `models.py` makes any of them again.
4. **One move, on one person:** Greet. Turn the `.glb` into `.fbx` as `making/fbx.py` does for a model, import it as Humanoid, and play it on the man, a woman and a child.
5. **The table in part 4,** a row at a time, on the crew mates that others see. Hauling, waves and cold first.
6. **Villagers at work** from `HomeVillageData`'s trades and the hour of their day. Then see what 41 of them cost.

## Making them again

After the first steps in [`../README.md`](../README.md), and with `gcc` (Pillow writes the GIFs):

```
for i in 0 1 2 3; do python3 making/clips.py moves $i 4 & done; wait
python3 making/clips.py list 0 4
python3 making/clips.py drift 0 1
python3 making/film.py talking village wave feeling cities land helping children voice
python3 making/strips.py faces:0 faces:1 faces:2 faces:3 gestures-1 gestures-2 gestures-3 cities-1 cities-2 work rest-and-children a-sailor-s-body
```

`clips.py moves` reads every file back into Blender and compares hands, feet and head with the numbers it came from: at most 5 mm off, all under 60 KB. `quick.c` draws a frame in a tenth of a second to a second, so a film can be looked at and mended within minutes.
