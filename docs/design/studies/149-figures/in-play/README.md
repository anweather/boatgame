# The people in play: the first step (#149)

One man and one woman sailor in the robot's place, behind `-people`, off by default until the user has seen them in play.
Taken on the Mac, 2026-12-22, in the game's own light; `tools/measure/play/people.mjs` takes them again.

| Sheet | What it shows |
|---|---|
| [man.jpg](man.jpg), [woman.jpg](woman.jpg) | From where a friend's eyes would be: across the raft at noon and in a low sun, at the helm, rowing, hauling the sheet, sitting, asleep, hanging on the side, swimming, and ashore |
| [own.jpg](own.jpg) | Your own hands and body as you see them: standing, walking, kneeling aboard, at the oars, with a torch, swimming |
| [two-players.jpg](two-players.jpg) | Two players in the built game: what the host saw of the joiner |

## What is in

- **Who you are:** the first player is the man, the second the woman, and so on by turns. The crew's colour is on what is dyed.
- **On the robot's own bones and motions**, so every pose the game has works as before.
- **Hands closed on what they hold:** the palm on the wood or the rope, the fingers round it. On every hold the palm is within
  1.6 cm of its grip (`hands.mjs`); the robot's wrist was within 8.
- **Asleep:** the hat is off and the eyes shut. Sitting, the shorts lie on the thigh and the palms on the knees.
- **Your own view:** your hands, sash, legs and feet; your shadow keeps its head and hat.
- **From 35 m** the far shape is drawn.

## The measures

| | Robot | Man | Woman |
|---|---|---|---|
| Eyes over the soles, standing | 1.62 m | 1.65 | 1.54 |
| Arm, shoulder to wrist | 0.53 m | 0.51 | 0.45 |
| Hips over the deck, sitting | 0.20 m | 0.13 | 0.13 |

The eye you look from stays at 1.62 m for everyone. The woman's body is drawn at her own height, so a friend sees her shorter.
Swimming, lying and diving hang from each one's own eyes.

## What they cost

120 bodies of each at once on an M2 Pro, taken alone, the sky taken away so that the rest shows:

| Milliseconds each | Robot | Person |
|---|---|---|
| The card, near | 0.005 | under 0.01 |
| The card, 60 m off | 0.03 | 0.02 |
| The processor, near | 0.07 | 0.17 |
| The processor, 60 m off | 0.07 | 0.10 |

Nothing for a crew. For a village of 41 near at once it would be 7 ms: a person near is seven pieces (body, eyes, hair, dyed and
undyed cloth, the hat and its band), each drawn again for every shadow. Joining them to two or three comes before more people.

## What is weak

- **At the raft's tiller and with the sheet they stoop very low.** So does the robot: the grips are at shin height and nobody
  kneels to them. On a person it shows.
- **The wrap** lies open at the knee when kneeling. It has no seated shape yet; the shorts have one.
- **Looking straight down**, a sliver of a sleeve's inside can be seen (0.1 to 1.1% of the view).
- The face has one look, a faint smile, and does not blink.
- The motions are still Unity's Starter Assets', which are not in the repository.

## Found on the way

A rower on the raft held air: the hand's place on an oar was the old oar's, 0.2 m past the end of the drawn one. Mended for
everyone, robot or not, in a commit of its own ("The raft's oars end in the rower's hands").

The brown drum in the air behind the raft, seen in the first pictures, was the fishing line's coil, hung where a boat with sides would
have her rail. It lies on the logs now, a coil of rope ("The fishing line's coil lies on the boat").
