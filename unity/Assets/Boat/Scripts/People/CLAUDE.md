# The people: what makes a body alive (#149)

Code in `Assets/Boat/Scripts/People/`, plain C#; its files in `Assets/Boat/People/`: sixteen models (`.fbx`, `.png`), `Moves/*.bytes`,
`bodies.txt`, `people.txt`, `parts.txt`. All are written by `docs/design/studies/149-figures/people/making/` (`unity.py`, `ingame.py`), never by
hand. How to bring it up in Unity, step by step: `docs/design/studies/149-figures/people/in-the-game.md`.

## As a module (R25)

- **Is:** `Boat.People`: sums only. `PersonMouth` (a mouth from how loud a voice is; `VoiceEar`, `MurmurVoice`), `PersonLife` (breath, sway, blinks,
  eyes and head), `PersonFace` (the parts of a moment made one face) and `PersonFeelings` (looks eased), `PersonMove` and `MovePlayer` (the 68
  moves, read and mixed), `PersonPose` (the 53 bones, the two-bone reach), `PersonLaying` (all of it over the game's own pose), `BodySays` (what
  a body says by itself: the table, and what gives way to what), `PeopleRows` and `PeoplePicked` (people from numbers, and who gets whom). Not
  the body in Unity: that is `../Play/RobotBodyPerson.cs` and `RobotBodyLife.cs`. Not the kneeling: `../Play/LowGrip.cs`.
- **A module of its own** and not the player's because villagers and hired hands will use it too, and they are not the player's.
- **Faces:** none; what it needs comes in as arguments. **May reference:** `Boat.World` (for `Seeded`).
- **Shaders:** none: a person is drawn by the game's own lit shader. **Tests:** `core/Tests.People/`, held to the Python's numbers in
  `core/Tests.People/python/` (`making/ingame.py held-moves held-life held-actor held-reach` writes them again). No Unity tests.
- **Prove a change:** `dotnet test core/Tests.People`, `node tools/work/lint.mjs`; to see it, `making/beside.py` (a film, the Python's and
  this side by side) and `making/on_the_game.py` (the game's own poses).
- **Gotchas:** everything is in Unity's axes (left is -x, ahead is +z); the Python's are not (`spot` and `turn` in `ingame.py`). A bone's turn is
  from the arms-out stance the model is imported in, never from another pose. Ways to look are in radians, x to the person's own left.

## What a move may have

`PersonMove.Owns` says which of six groups it is a move of (hips, legs, trunk, head, each arm). `PersonLaying` then takes away what is not its to
have: an arm whose hand holds something; the hips and legs of a body that walks, sits, kneels or swims. There the back and head bend by as much
as the move bends them from standing at ease.

## Across machines

Nothing is sent. Every pick (a blink, a wait, a mouth shape) comes from the person's own seed, and what `BodySays` is told each machine sees for
itself. A new row in its table must be something every machine knows; if only one does, that one has to send it.
