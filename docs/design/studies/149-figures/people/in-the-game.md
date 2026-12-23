# The people alive in the game: what is left to do in Unity (#149)

Everything here was made without Unity. The plain C# is tested. The Unity part is written and was type-checked against Unity 2021's public
assemblies, but **it has never been compiled by this project's Unity, nor run**. It stands on the first step in play
([`../in-play/`](../in-play/README.md)): the same body, the same switch, `-people`, off by default.

## See first

| | |
|---|---|
| [game-poses.jpg](in-the-game/game-poses.jpg) | The game's own poses on two people: hands on what they hold, down on a knee at the helm |
| [friends-talking.gif](in-the-game/friends-talking.gif), [a-great-wave.gif](in-the-game/a-great-wave.gif), [up-you-get.gif](in-the-game/up-you-get.gif) | Left, the study's film. Right, the same from the game's own C# and files |
| [village-at-work.gif](in-the-game/village-at-work.gif), [all-it-can-feel.gif](in-the-game/all-it-can-feel.gif), [first-sight-of-land.gif](in-the-game/first-sight-of-land.gif) | Three more |

## Ten steps

Do them in order; each stands on the one before. Pictures of every pose: `node tools/measure/play/people.mjs <folder>`; add `--person "Ice cutter"`
for one person of `Assets/Boat/People/people.txt`.

| # | Do | You should see | If not |
|---|---|---|---|
| 1 | Open the project and let it import. `node tools/make/compile.mjs build` | No C# errors. The scene's `Robot kit` holds 16 people, 68 moves and 3 text files | A compile error is most likely in `RobotBodyLife.cs` or `RobotKitPart.cs`. An empty list: a file name in `RobotKitPart` |
| 2 | Look at one model, `healer.fbx`, in the Inspector | Rig: Humanoid, a green tick. 41 shapes on `Body` | No tick: compare with `man.fbx`, which worked on the Mac; the `.meta` files are copies of its |
| 3 | Play without the switch | The robot, as before, in everything | Stop and mend this first. Only `RobotBody.cs`, `SailorHands.cs` and `NetSailor.cs` were touched in what the robot uses |
| 4 | Play with `-people`, third person, standing ashore | A person of your seed. They breathe, blink, and look where you look | **Limbs twisted:** the arms-out stance was not read (`Enliven`, `rests`): it must be read before the Animator first moves the bones. **Wrong colours:** the picture is upside down (`PeopleRows.Painted`) |
| 5 | `-people Baker`, then `Singer`, `Ice-cutter`, `Smith` | Four plainly different people | **Faces all alike:** the shape names (`PeopleRows.FaceNumbers`) are not found on `Body` |
| 6 | The raft's tiller, then the sheet, from your own eyes and from beside | They go down on one knee in half a second, back nearly straight, head up. Your view sinks less than it did | **A knee in a cross beam or the mast:** `GetDown` keeps only the feet off the beams. **The hand short of the grip:** raise `LowGrip.MostLower` |
| 7 | Row the raft, then stand up | Sitting on both heels, swinging from the hips; the brow strains on the pull | **Hips sliding:** the oars' sway is counted twice (`swung` in `GetDown`) |
| 8 | Two players: `make/net.mjs <folder> 160 local hands`, then talk to each other | Hands as before (`hands.mjs`, 1.6 cm at most). The friend's mouth moves with their voice and shuts when they stop; you look at them | **Mouth still:** `VoiceMeter.Quick` is 0 (no tap under `VoiceAnchor`). **Mouth never shuts:** raise `VoiceEar.Floor` |
| 9 | A storm; the ice in the north; a long run | Braced before a great wave with eyes on it; shivering with empty hands; bent over, hands on knees, after a run | **Bracing at every wave:** raise `CrestLeast` in `RobotBodyLife`; 1.8 m was a guess |
| 10 | The bench, with and without the switch, and a build | Note what one person costs, and eight | **Too dear:** `Alive` (60 m) is how far off a person is still laid; bring it to 35 |

Then call `RobotBody.Tell` where the game knows of the seven things not yet told to a body: land in sight, a fish on the line, a close scrape,
a thing given, something to be proud of, a fire near by, a late hour. **Each must be known on every machine**, or sent.

## What is measured

| | |
|---|---|
| The 68 moves in C# against the Python | 0.34 degrees and 3 mm at most, at a move's own frames |
| Moves mixed, with breath and sway, over 8 s | 2 mm at most |
| Mouth, blinks, eyes, ear | The same to 0.004, two people, 10 to 15 s |
| A hand that must meet something, on the 13 grown models | Before the reach 2.3 cm in the middle and 17.6 at worst; after, under 0.1 cm, one in twenty over 1.2, 9.5 at worst (an old woman hauling: her arm is too short) |
| The six films, C# against the Python | A joint 0.07 to 0.46 cm off in the middle; most, 33 cm, is a shorter woman's knees sitting on the ground, folded another way |
| The game's poses on the 13 | Palms on their grips; soles within 1.5 cm of the ground; elbows clear of the chest |
| Files | Moves 341 KB in all, 14.5 at most; each model under 1 MB with its far shape |

The game-pose sheet uses grips set by hand near where the raft has them, and our own standing and walking: Unity's motions are not in the
repository.

## What to know before you start

- **People are fewer than the crowd's pictures.** Forty people stand on sixteen models: face, skin, hair colour and cloth are their own;
  the way of the hair, the clothes' cut and the build are the nearest model's. The baker has the sled maker's plaits.
- **Your own mouth does not move** in your own third person: your own microphone is not measured. Your friends see it move.
- **The face's shading does not change with a look:** the shapes carry no normals, to keep the files small.
- **Villagers and hired hands** have their rows and their pick (`PeoplePicked.Village`, `Hired`), and `MurmurVoice` for their mouths. The home village's 24 are drawn behind `-people` (`149-villages-alive/`), not compiled yet; hired hands are not.
- **A very low grip** (0.2 m) still bends a short-armed person 35 degrees; at 0.3 m it is under 30.
- The wrap is whole over a sitting or kneeling knee now (a `Seated` shape, as the shorts have); its hem is still crumpled on somebody cross-legged.

## Making it again

In `making/`, after the first steps in [`README.md`](README.md):

```
python3 unity.py ../../../../../../unity/Assets/Boat/People
python3 unity_check.py ../../../../../../unity/Assets/Boat/People
python3 ingame.py moves bodies rows held-moves held-life held-actor held-reach
dotnet build -c Release ../../../../../../core/PeoplePosed
python3 beside.py talking wave village feeling land helping
python3 on_the_game.py
```
