# A thing held, handed and thrown between two players

Brief 537, #1782. 30 December 2026. **Compiled, never seen in Unity, and no two people have tried it.**

**In short.** Two players can now both have their hands on one thing: one takes it out of the other's hand, throws it to them, or carries one end of
it. It is a small module of its own (`unity/Assets/Boat/Scripts/Between/`) that knows of no challenge. Two uses of it stand on the home island behind
`-between-two`, off by default: the hot coal and the long mast. No score, no words on the screen.

![What three machines show when two grab in one moment](one-answer.png)

## What was there

1. A hand is a held button. `Sailor` says which hand is down, which closed this frame, and what fills it.
2. A loose thing (a log, a torch, a coconut) is held while the hand is closed. Opened, it falls or goes where one looks.
3. The host keeps the loose things and shares one list (`LooseShared`): state, who, which hand. A joiner takes at once and asks; the host answers.
4. A thing in somebody's hand can be taken by nobody else. There is no handing over.
5. A loose thing is never thrown. The harpoon and the charms are; a charm by the hand that holds it, tap to drop, hold to throw.
6. Nothing is caught.
7. A timber log is carried by two (`Haul`): the first holds it, the second is a helper at the other end.
8. Things that are not loose things (the rope, the old one's chair) are rules kept by the host, told as plain numbers through `Shared`.
9. `CarriedElse` tells the body what such a thing does: hands full, where they grip, how fast one goes, where the feet may go.
10. A player who leaves while holding a loose thing drops it; a save has held things lying where they were.

It is built on 1, 5, 8 and 9: the same hands, the charm's tap and hold, one more pair of plain messages, and `CarriedElse`, which
could fill only both hands and now can fill one. **The loose things still have their own way (3), so a torch cannot be handed over yet.** That is the first item under "What comes next".

## The rule

- **Taking and handing over:** a hand that closes takes what is within arm's length (1.75 m from the chest), from the ground, the air, a friend's hand or one's own other hand.
- **Throwing:** the hand that holds it: a tap drops, a hold of over a quarter second throws, 4 to 14 m/s.
- **Catching:** an open hand that closes up to a third of a second early. A hand already closed catches nothing.
- **A long thing** has two ends, each following one pair of hands. Alone one drags it. More than 1.5 m too far apart, the later one loses it.
- **Water:** wood floats; what sinks is back where it began after 1.5 s, so nothing is ever lost.

One machine keeps everything. The others show what they were told, with their own hands' asks done on top. Each ask says which change of hands it saw, so
the second of two who grab is refused. Asks are repeated until answered, and each telling is the whole state.

| Over the made line | What happens |
|---|---|
| Both grab in one moment | each sees it in the own hand at once; one keeps it, the other's is gone again after the line's delay (0.45 s in the picture) |
| A message lost, doubled, overtaken | nothing changes but the time it takes |
| One leaves while holding | it falls where they stood |
| The host leaves | each has the things as last seen, in a world alone |
| A friend joins late | the next telling has everything (at most a second) |
| A save opened | everything once; what was in a hand falls to the ground; asks from before it are forgotten |

## The two uses

![Where they stand](places.png)

The places are found from the ground and the palms, near the village, for seeds 1 to 3.

- **The hot coal:** 56 m from a small fire to a bare cone of poles. A hand holds it 2.3 s, then lets go by itself; a hot hand shakes, glows red and
  takes nothing until it has cooled. On the sand the coal dies in 1.8 s and a new one glows in the fire. At the poles the beacon burns, for good.
- **The long mast:** 5 m, through the island's own palms to two crutches 26 m on. Walked into a trunk it shakes the palm and a nut comes down; a head
  it hits lies 1.3 s and lets go. The nut can then be thrown.

## Proved, with no Unity

- The rule: 118 tests, among them 30 runs of a minute of three players grabbing and throwing wildly with a quarter of the messages lost. All machines agreed at the end of every one.
- Five of its guards were taken out one at a time, and a test failed for each.
- Both uses played by two scripts over 150 to 250 ms with a fifth lost, 8 runs each: the coal in 23 to 24 s, the mast in 18 s. A script alone does not get the coal there.
- All 81 assemblies compile for the Editor, Windows and the Mac. The lint says "no errors".
- The core's tests: all 55 projects run, everything passes but one, the bone city's ground that looks like the sea (`FilledGroundLookTests`), which fails on the branch this
  was cut from too. The largest project ran out of memory here with others beside it; its 172 failures were run again in small groups and passed.
- Eight tests of the tools fail, on this branch and on the one it was cut from.

## What is right

- There is one answer on every machine, in every case the brief names.
- Off, nothing is made, drawn, sent or asked each frame.
- The picture of the places found a real fault: the palms are kept in the island's own frame and were read as the world's, so the mast's grove was bare sand. A test holds it now.

## What is not

1. **Nobody has seen it.** Where the coal sits in the hand, how the arms look on the mast, how strongly a palm shakes, the flames' size: all guesses.
2. **A lost grab shows.** The thing is in the hand for as long as the line takes, then in the friend's. Only friends can say whether that feels wrong.
3. **Loose things cannot be handed over or thrown yet.**
4. **On foot only.** Boarding, swimming, hanging on or a knock lets go of everything.
5. **The beacon is seen from near only:** flames and a light, no smoke, no glow from the sea.
6. The sounds are borrowed (a hiss, a pole's knock) and were heard by nobody.
7. Rocks and huts are in the way in play, but the search for the places knows only the ground, the palms, the village and its path.
8. A thing thrown stops dead where it lands: no bounce, no rolling.

## For the PC

Both start with `-between-two` (a friend without it is refused in words). The menu's debug rows "Between two: to the coal" and "... to the long mast" put one there.
Look at: the coal in the own hand and in the friend's; a hand-over; a throw and a catch; the mast through the grove; one quitting while holding; a save and a load.
The log's lines begin with `BETWEEN`. The save is now version 48, the network's number 17.

## What comes next

1. The PC's look, then two friends for ten minutes.
2. The loose things through this rule, so a torch or a coconut can be handed over and thrown: `LooseThings` keeps its places (a rack, a deck, a mast) and asks this who holds it.
3. The beacon as a mark to steer home by at night, with the village fire's own glow and smoke.
4. The other kept challenges that need it: the big bundle and the rope.
