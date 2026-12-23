# The three benches on a real graphics card, with a clock

The two commands, each typed in the repository's root, once its machine is set up (below):

```sh
node tools/bench-card/first.mjs ../first-on-the-pc      # the PC
node tools/bench-card/first.mjs ../first-on-the-mac     # the Mac
```

Each prints one paragraph: the card, its driver, what it lacks for our shaders, and how far its picture of the open sea at noon is from the
software driver's. In the folder: `beside.png` (the card's, the software's, the difference eight times over), `found.txt`, `cards.json`.

Then a time, on either:

```sh
node tools/sky-bench/light.mjs time ../sky-times --card --beside origin/develop
```

**No real card has run any of this yet.** All but the card's own name, times and faults was proved on the software driver (below).

## What the three share

The sky, sea and kit benches differ only in what they lay out. The rest is here once:

| File | What it does |
|---|---|
| `host.c` | the program that draws: reads `manifest.txt` in a folder, plays its steps, saves its pictures. It opens Vulkan itself, so it needs no library to link |
| `machine.mjs` | finds the tools, builds the host, chooses the card or the software driver, takes the graphics lock |
| `steps.mjs` | the list of steps as the benches write it, and two versions' lists by turns |
| `time.mjs`, `film.mjs` | `--time` and `--beside`; `--movie` |
| `lib.mjs`, `many.mjs` | a pass out of its `.shader` file, the globals packed, the PNG; the shaders compiled side by side |
| `first.mjs`, `kept/` | the first run, and the software's picture of its view for a machine with no software driver (`first.mjs keep` makes it again) |

## The words

- `--card`: the machine's own card, a separate one before a built-in one. Without it the software driver draws, the same to the byte as before. If no
  card answers, a sentence says so and the software driver draws. It works on `bench.mjs` of all three, `scenes.mjs`, `film.mjs`, `raft.mjs` and `light.mjs time`.
- `--time`: thirty frames after ten to warm up. For each part its middle time and its worst tenth (the mean of the slowest three), in thousandths of a second.
- `--beside <commit or folder>`: the same view with another version's shaders in the same run, a frame of each by turns, the first of each pair changing. A folder is
  a checkout or its `Assets/Boat/Scripts`; a commit's shaders are taken out of git, so fetch it first. Only the shaders are the old ones: the numbers fed to them
  are today's. The old picture is written beside the new.
- `--movie` (a kit scene with `--film frames,a second,from`): straight into an .mp4.

On a card the graphics lock is taken as every other tool here takes it, and nothing is drawn while `desktop-lock.txt` names somebody: it stops and says who.

## Setting up a machine

All need Node, .NET 8, ffmpeg (films) and LunarG's Vulkan SDK 1.4.370.0, for dxc, spirv-cross and the headers.

- **Linux**: `../sky-bench/README.md`.
- **Windows** (278 MB): https://sdk.lunarg.com/sdk/download/1.4.370.0/windows/vulkan_sdk.exe, into its usual folder. Vulkan itself is the card driver's own. The host needs a C
  compiler: clang, gcc, zig or Visual Studio's C++ tools if there; else `python -m pip install ziglang==0.17.1` (100 MB).
- **Mac** (393 MB): https://sdk.lunarg.com/sdk/download/1.4.370.0/mac/vulkan_sdk.zip, into `~/VulkanSDK`, and Xcode's command line tools. A Mac has no Vulkan of its own: MoltenVK turns it
  into Metal. The first `--card` fetches it by itself: MoltenVK 1.2.11, 1.9 MB (2.1 on an Intel Mac), from Maven Central, where the LWJGL project publishes it (`lwjgl-vulkan` 3.3.6),
  held to a sha256 in `machine.mjs`. No npm package carries it plainly. If the fetch fails, the SDK's own is used.

`BENCH_DXC`, `BENCH_SPIRV_CROSS`, `BENCH_DOTNET`, `BENCH_CC`, `BENCH_FFMPEG` and `BENCH_VULKAN` (a Vulkan library) name another of each.

## What a time means, and does not

- The sky's time is the clouds' trace and resolve, the skybox and the tone curve, each frame its own quarter of the clouds, as in the game. The sea's is the small waves,
  the foam, the sea and the tone curve. The kit's is every pass of one picture, with one 8192 shadow map where the game has four cascades.
- Compare a version with a version, never a sum with the game's frame: the pictures here are kept in 32 bits where the game has 16, there is no 4x MSAA, and a step waits for the
  one before.
- A Mac's card works on parts of several passes at once, so there its parts may overlap: trust "the whole frame, waited for" first.
- On the software driver the clock works and its numbers mean nothing.
- A card that can't read 32-bit pictures smoothly keeps the smooth ones in 16 bits; `BENCH_HALF=1` tries that anywhere.

## Films

The people of the hour are laid as they are drawn and piped to the host, three frames are under way at once, the driver turns each to eight bits, and the raw pixels go down a pipe to ffmpeg.
At the end it says how many frames a second it made, how many the drawing alone would allow, and which of these held it back: the drawing, telling the card what to
draw, laying the people, reading back, the encoder.

Measured on 4 cores with no card, the home village at 960x540 (`--fine 1`): the drawing 1 frame a second, laying the people about 34, reading back over 200, the encoder about 120 (at 1280x720). So a
card should be held back by laying the people, near 34 a second, more with more cores.

## The host's lines

Beside the textures, targets, meshes and passes: `part <name>` names what follows for the clock; `frame` begins a frame; `again <n>` plays the frames n times; `clock` times them into
`times.txt`; `in <folder>` takes names and files from that folder; `mesh <name> moving -` is a mesh whose corners come in on the standard input, a count then eight numbers
each, a frame at a time; `film <target>` sends each frame out as raw RGBA. `card.json` says what drew.

The tests: `node --test tools/bench-card/bench-card.test.mjs` (no card, compiler or Unity).
