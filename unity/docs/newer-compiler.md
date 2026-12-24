# The quick build: Direct3D 12 alone, by Unity's newer compiler

`node tools/make/build.mjs --direct3d12` (add `--mountain` for the city above the clouds). For a build that is only looked at, on Windows.

| Shader, every form new (Ryzen 7 7700X) | Older compiler (FXC) | Newer (DXC) |
|---|---|---|
| the houses, 182 to 576 forms | 11 min | 50 s |
| the sea, 134 forms | 11 min | in the 3 min 23 s below |
| the land, 36 to 74 forms | 5 min | 39 s |
| the clouds' march, one form | 5 to 17 min, and some refused (X8000) | seconds, none refused |
| **The whole build of the three cities, all of ours new** | over an hour | **3 min 23 s** |

With the Editor opened, compiled and closed again a round is 3 min 20 s.

## What it does

- Unity compiles for Windows once for Direct3D 11 and 12 together, by the older compiler. A program that says `#pragma use_dxc d3d11` goes to the newer one, and then **draws under Direct3D 12 only**. The word is `d3d11`: Unity calls its whole Windows platform so. `d3d12` is not a word it knows, and it says nothing.
- So the mark must never stand in the repository. The tool writes it into every program of ours before the build and takes it out after it, also when the build fails (`tools/lib/newer-compiler.mjs`; its test fails if a shader is left marked). The list of graphics APIs is Direct3D 12 alone for that build and is put back.
- The stamp says `direct3d12`, and `release.mjs` refuses such a build. **Releases stay as they are:** Direct3D 11 first, 12 second, the older compiler, which is also the one a shader must pass before it is merged for a release.
- `PalmStand.shader` says `never_use_dxc`: it writes into the engine's own matrix, which the newer compiler does not let it.

## What to know

- A killed `build.mjs` leaves the marks standing (`git status` shows 77 shaders): the next `build.mjs`, of either kind, takes them out.
- Direct3D 12 keeps its own library of pipelines in the save folder, so the first run after a build stops more often. A bench round quit with a crash in one of three (`Assets/Boat/Scripts/Play/CLAUDE.md`): it harms no walk, but take no release's numbers from such a build.
- A new Unity version may turn the two round. Then this file and the tool go.
