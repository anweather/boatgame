# Things between two players in play (`Boat.BetweenShown`)

Every loose thing of the world, and the hot coal and the long mast on the home island (#1782, `-between-two`, off), over the rule in `../CLAUDE.md`.
Compiled, never seen in Unity.

## As a module (R25)

- **Is:** `BetweenInPlay` (the one object: hands in, answers out), `BetweenDrawn` (what one sees), `GroundBetween` (colliders and the sea), and in
  `Plain/` what the core tests: `CoalByHand`, `MastByTwo`, `BetweenSites` (where they stand), `HomeSites` (home handed to it), `HandsAt` (chest and palms from the eyes).
- **The loose things:** `LooseInPlay` (the world and the rule kept of one mind), `LooseDoes` (what they do in play), `LooseSeen` (the hoop, the splashes), and in
  `Plain/` `LooseWays` (a row a kind), `WhatItDoes` (the sums), `OneMind` (who is right when they differ), `ThrowingPlace` (the hoop on the beach).
- **Faces:** it fills `Shared.Between` (what is heard, the text a save keeps), and says its hands by `CarriedElse` (`Fills` one hand, `Carries` both, `Steps` the
  feet). Named by none. **May reference:** its `.asmdef`.
- **Shaders:** none. **Tests:** `core/Tests.Betweenshown/`.
- **Prove a change:** `dotnet test core/Tests.Betweenshown`, the lint, `node tools/check/unity-compile.mjs`; in play, two of them with the switch.

## How it goes

- **The coal:** a fire on the sand some 40 m from the village, a bare cone of poles 56 m on. A hand holds it 2.3 s; one over half hot takes nothing (it glows
  red and shakes). On the ground it dies in 1.8 s, in the sea at once, and another glows in the fire. Within 1.5 m of the poles they burn, for good (saved).
- **The mast:** 5 m, in a grove of the island's own palms, to two crutches 26 m on. Alone it drags at 0.3 of walking, by two 0.75. Walked into a trunk
  at over 0.5 m/s it brings a nut down, towards the nearer of the two; a head it hits lies 1.3 s. A fallen nut may be thrown.
- **Hands:** closing one takes; a small thing stays in the hand, a tap drops it, a longer hold throws, the other hand takes it over. The mast is held as
  long as a hand is closed. Boarding, swimming, hanging on and a knock let go of everything.
- **The menu's debug rows** "Between two: to the coal", "... to the long mast" put one there.

## The loose things

- **One list:** `LooseThings.Rule` is set once the places are found; from then on no `LooseShared` row is sent and none of `Take`, `Drop`, `PutAboard`, `Hang`,
  `Stand`, `Fit`, `Shelve`, `Stamp`, `Lay`, `Haul` is asked: a hand's deed is one ask, whatever it is on. `Pull`, `Resin` and `Tow` stay: they ask a
  plant or a boat, not a thing. With the switch off the old way is untouched.
- **Each frame (`BetweenInPlay.LateUpdate`):** `Reads` (what the world did by itself, `OneMind`), then what was heard, the bodies, `Step`, the own hands, `Shows`
  (what the rule answered done to the things). An ask that comes between frames waits for `Reads`, or the world's old state would undo it.
- **What lies is looked at by the world** (`LooseThings.Reached`, as ever), what flies or is in a friend's hand by the rule (`HandsBetween.Nearest`).
- **A tap** puts it where one looks (rack, deck, stand, mast, mound, frame), else drops it; **a hold** throws it, `LooseWays.fastest` from its weight.
- **What they do:** a torch burns on and lights a torch or a lamp it passes; a bucket fills in the sea, puts out what it passes and is empty where it lands;
  a thrown fish slips after 0.55 s until it is caught the third time; an egg breaks on ground, not in a hand, a basket, the sea or laid down; a log or a
  timber let go in a run slides; an egg waits 0.4 s with friends, for a catch still on its way, and only the keeper breaks it; a head hit swims 1.1 s and the thing bounces off. What floats within reach of home's sloping bed comes in with each wave.
- **The hoop:** by `ThrowingPlace`, with 2 buckets, a basket and 4 eggs (`Land/Pails`, new eggs at 6 in the morning).
- **The old dog** (`-village-animals`) is one more body with one hand, his mouth (`LooseWays.Dog`): he fetches what `LooseWays.Fetched` names.

## Gotchas

- **The keeper may be kilometres off:** the island a friend throws on is not raised there. `LandBetween` asks its plan, or the thing falls through the hill to the sea.
- **The dog is sent, not guessed:** the thrower's machine alone says what came to rest (`CameToRest`, then `BeastsDrawn.Fetching` to all).

- A new `LooseKind` needs a row in `LooseWays.Kilos` and its range in `LooseWays.Of` (`WhatItDoesTests` fails without).
- A bucket's water is `Loose.Full`, saved and told in the torch's column (`LooseThings.MarkOf`).

- Everybody must start with the switch. The places are worked out on a low worker (about 1 to 2 s); until then nothing is there.
- `PalmGroves.Palm.at` is in the island's own frame, not the world's: `HomeSites` adds the middle.
- `PalmStand.Lift` takes the palm nearest a foot: the first knock lifts it out of the drawn-many palms for good.
- A log line of each: `BETWEEN ...`.
