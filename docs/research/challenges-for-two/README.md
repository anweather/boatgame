# Fifteen small challenges for two: seven kept, eight gone

Brief 527, #1782. Round 1, 29 December 2026.

**In short.** Thirty ideas in a line each ([ideas.md](ideas.md)), fifteen built and played, seven kept and made better. Each can be
tried on one page, alone with a made friend or by two at one keyboard. **No two people have played them yet**: what follows is
from scripts, from pictures, and from judging. The laughing is a guess until friends have tried.

![The coal goes from hand to hand; the red hands are too hot to take it again](coal.jpg)

## Try it

The page is **Challenges for two** (its link is in `returns.json`). Made anew with

```sh
node tools/challenges-page/make.mjs <index.html to write>
node --test tools/challenges-page/challenges.test.mjs
dotnet test core/Experiments/ChallengesForTwoTests
dotnet run --project core/Experiments/ChallengesForTwo -c Release -- count     # or keys, or alone
```

The rules, the friend's mind and what is drawn are plain C# (`core/Experiments/ChallengesForTwo/`), a file a challenge, turned to
JavaScript as they stand by `tools/walk-code`. The page draws, listens to keys and makes the sounds; it decides nothing.

The made friend answers after 0.15 to 0.55 seconds and now and then does the wrong thing: jumps too early, says left for right,
lets the lion come too near. It speaks aloud and lifts its hands. It understands yours: an empty hand held up on the left says "left",
on the right "right", both "stop" or "let go".

## The seven

| | Needs the other's | Where it stands | Seen from afar | What it gives | What the game lacks for it |
|---|---|---|---|---|---|
| **The hot coal**: from the fire to a beacon by hand; a hand holds it two breaths, wet sand kills it | hands | A beach with a fire at one end (a villager's, or a vent on the smoking island) and a cold beacon on the head | Smoke at one end, a bare cone of poles at the other | A lit beacon: a mark to steer home by at night | A hand that grows too hot; catching a thrown thing; a beacon that lights |
| **The sea lion**: it sleeps on both your oars; one makes it angry, the other takes an oar, then again | both bodies | Any beach where a raft has been left | A brown lump that barks, and your own flag beyond it | Your oars back; elsewhere whatever it lies on | A creature that minds noise and follows the loudest; being shoved without harm |
| **The long mast**: five metres of timber through a palm grove, a coconut for every knock | hands | A grove between the wreck and a boat on the sand | A boat with no mast beside two empty crutches | A mast: the boat can carry a bigger sail | One thing held by two, over the network; palms that shake and drop nuts |
| **The big bundle**: a sail so big that its carrier sees nothing, over a crooked beam | eyes | A wreck in the shallows | The ribs of a wreck with something white on the near end | The sail itself, for the raft | A carried thing that fills the view; slow turning under a load |
| **The blowholes**: the sea's waves seen from a rock, the gully below seen by nobody who watches | eyes | A rocky shore that takes the swell | White plumes, one after another, out of dry rock | A way through to the bay behind | A blowhole driven by the game's own swell; being thrown and landing in water |
| **In line**: two marks brought in line by shouting, then the raft let go on that line through the reef | eyes | A gap in a reef before a beach with a dune | A tall red mark behind a white stone | A safe way in that stays, and goes on the chart: the crew's first leading marks | A mark one can carry and plant; a raft that runs in along a line |
| **The broken deck**: one jumps on the board, the other flies up to the wreck's deck | weight | Any wreck or ledge too high to climb | A chest on a deck with no ladder | The chest, and a ladder that stays for good | A board that tips by weight; being thrown |

![Who carries sees nothing (right); who walks ahead is the eyes (left)](bundle.jpg)

They ask for different things: three want eyes, two hands, one weight, one both bodies. None gives a score, none puts a word in the
view. Nothing is drawn by chance: the waves, the boards and the crabs are the same each time, and what could go wrong is in sight.

## Played by script

A hundred runs each by two made friends. "By keys" lets both only press what the page has for two (walk, turn, two hands, jump; no
sidestep, no looking up or down), which is nearer to two people. A slip is a fall, a burn, a knock, a dead coal.

| Kept | Done | Seconds, middle | Slips a run | By keys: done | Seconds, middle | Slips | Stood still 45 s |
|---|---|---|---|---|---|---|---|
| The hot coal | 100 | 19 | 3.1 | 100 | 23 | 4.7 | 0 |
| The sea lion | 100 | 31 | 5.3 | 98 | 42 | 8.4 | 2 |
| The long mast | 100 | 20 | 0.3 | 100 | 16 | 0.1 | 0 |
| The big bundle | 97 | 54 | 0.9 | 90 | 55 | 3.6 | 25 |
| The blowholes | 100 | 28 | 0.4 | 100 | 28 | 0.5 | 0 |
| In line | 100 | 19 | 0.2 | 100 | 21 | 0.2 | 0 |
| The broken deck | 100 | 8 | 0.5 | 100 | 44 | 2.4 | 9 |

With one of the two standing still, none of the seven was done in 40 runs. Scripts know the way and never talk past each other, so
people will take several times as long; the script says that a challenge *can* be done and where it sticks, not that it is fun.

![The sea lion has seen who shouted (left); the oar lies free (right)](sea-lion.jpg)

## The eight that went

| Went | Why, in a line | Done, by keys |
|---|---|---|
| The rolling log | The one I was sorriest for: both only do the same thing at the same time, and with plain keys nobody ever got across | 100, 0 |
| The crabs | Two people chasing five crabs is funny for a minute and then stuck: one in three runs stood still, by keys every one | 100, 41 |
| Hand in hand | The second post is the first again; its good part, holding a friend against the water, belongs in the storm on the raft | 100, 100 |
| The loose barrel | One can watch the barrel and shout, but both end up doing the same; better as something that happens on a real crossing | 100, 97 |
| Two oars | Good, and already the game's own: it is rowing, not a challenge | 100, 100 |
| Heave | One shout, five times over; keep the rule (both within a third of a second, on the wave) for getting any boat off a beach | 100, 100 |
| The rope over the yard | A riddle: once solved it is solved, in eight seconds; the board does the flying better | 100, 100 |
| The sun in a plate | One walks slowly, the other points: nobody shouts. By keys it cannot be aimed, so it was not judged fairly there | 100, 0 |

They are on the page too, under "The 8 that went", rough as they are.

![The red mark over the white stone: the raft runs in through the gap](in-line.jpg)

## What is right

- Everything runs from the same C#; each of the fifteen plays to its end in .NET and in the browser.
- Failing costs seconds: one flies, falls, burns a hand or is shoved, and stands where they can begin again. The bundle has a landing half way.
- The page's five shaders draw by Direct3D 11 and Microsoft's compiler under Wine (`tools/challenges-page/windows.mjs`).

## What is not

1. **No friends have tried them.** The issue is done only when they have.
2. **At one keyboard each sees the other's half.** Where one needs the other's *eyes* (the blowholes, the bundle, in line) that spoils it: put a book
   between the halves, or play it alone with the made friend. It needs two machines to be judged fairly.
3. The long mast is too easy for the scripts (a knock in one run of three). Whether people knock more, only people can say; the palms' gaps are two numbers in `LongMast.cs`.
4. The big bundle sticks in one run of four by keys, at the second bend.
5. The made friend's voice is the browser's own reading voice, or tones where it has none.
6. How fast it draws was not measured on a graphics card, and I listened to nothing: there is neither a card nor a loudspeaker here.
7. The ground, the people and the wreck are stand-ins.

## What comes next

1. Two friends, two machines, one evening: the seven in the page's order; note where they shout and where they go quiet.
2. Those that survive go to the game one at a time. **In line** first: it needs least that is new and leaves something on the chart. Then **the hot coal**.
3. The one piece most of them share is **a thing held or thrown between two players over the network**. Build that once.
