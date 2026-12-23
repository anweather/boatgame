# The voyage in ninety seconds: how the film is cut and drawn

The film itself is on the branch `films/voyage` (`voyage.mp4`), never merged. Here is what makes it. Nothing here needs Unity or a graphics card.

## The parts

| File | What it does |
|---|---|
| `cut.json` | the film: its shots in order with their seconds, dissolves and stand-in stills, then every sound, each placed from the shot it belongs to |
| `cut.py` | lays the cut: drawn frames where a shot has them (`build/<shot>/`), its still under a slow move where not; mixes the sounds, evens them to -16 LUFS, writes the mp4 |
| `shots/*.json` | a shot in a town or at the ship: the place's key and light, and the places the eye passes, in the kit bench's own units |
| `shots/*.mjs` | a shot at sea, or the Door: how everything stands at a second |
| `shoot.mjs` | draws a `.json` shot: `record.mjs` keeps the place and every frame's numbers, `reel.c` draws the frames with the place kept in memory |
| `sail.mjs`, `door.mjs` | draw a sea shot by the raft's bench, and the last shot by the sea bench |
| `movers.mjs` | what moves in a town: cloth, birds, the giant's lid |
| `prepare.mjs` | lays the clock into a checkout's bench: running water, rising smoke, the storm's wall (`storm.hlsl`). The checkout is then not to be committed |

## Draw it again

The machine as `tools/sky-bench/README.md` says, with ffmpeg and Python (numpy, Pillow). Make one folder with a worktree of each branch, by these names:

| Folder | Branch | Draws |
|---|---|---|
| `raft` | `feature/raft-made` | 1, 2, the storm |
| `alive` | `feature/149-villages-alive` | home from the water |
| `before` | `feature/1153-before-the-storm` | the fire, with the game's own flames |
| `places` | `stack/1223-places` | birds, caps, hulls, stilts, the ship |
| `giant` | `stack/1223-places` again | the eye: its gaze is held still, so its code is changed |
| `chalk`, `salt`, `bone`, `cone` | `feature/quarter-chalk`, `-salt`, `-bone-b`, `-cone` | their cities |
| `rock` | `feature/1660-the-door-in-rock` | the last shot; first build `core/Experiments/E1660` and `E1625` in it, and make the rock (10 minutes) into the folder `rock-made` beside it: `node core/Experiments/E1660/run.mjs make <a folder for its steps> sheaf 1 <folder>/rock-made` |
| `song` | `feature/1628-song-and-storm-heard` | the song and the storm |

Then the game's other sounds, from `song`: `dotnet run --project core/SoundRender -c Release -- <folder>/sounds -sound-2`.

```sh
node tools/voyage/prepare.mjs <folder>/raft <folder>/alive ...
node tools/voyage/shoot.mjs 5-cone --places <folder> --rough
node tools/voyage/shoot.mjs 5-cone --places <folder>
node tools/voyage/sail.mjs 4-wall --places <folder>
node tools/voyage/door.mjs 8-door --places <folder>
python3 tools/voyage/cut.py voyage.mp4 --places <folder> --most 38
```

- `--rough` is a small picture each half second on one sheet (`build/<shot>-rough/sheet.jpg`): look at it before drawing the shot.
- When a place changes, move its worktree to the new commit, run `prepare.mjs` on it, draw its shot, cut again. Only that shot is drawn.
- `BENCH_PEOPLE` must name `<folder>/before/unity/Assets/Boat/People/Whole` for the fire.
- A frame is 2 to 6 s on four cores; the Door 10 to 20. Two big places at once run a machine of 16 GB out of memory; a drawer stopped so is run once more, and a shot with frames missing says so.
- `python3 tools/voyage/pops.py` names every frame that jumps from the one before; only the lightning and the wave's strike should.
- `python3 tools/voyage/sheets.py out.jpg 5-cone 5-salt --every 12` lays drawn shots on one picture.

## Rules the cut keeps

- The low home note is sung once, at the end. The hum is broken before the third line's top note by the storm's first gust, and the rowers' verse is cut before its last note.
- The nine cities are cut on the oars: a bar is 1.8 s, a city two bars, the giant three. Change a length only by a bar.
- The cities run through one day, noon to night, so no cut changes the light without a reason.
