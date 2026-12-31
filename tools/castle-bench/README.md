# The castle bench: the island with the Japanese castle by the game's own shaders, without Unity (#1823)

What is built, the trodden ground and every plant are drawn by `CastleBuilt`, `CastleGround` and `CutLeaf.shader` as they stand, in the game's sky, light, haze and tone curve,
on a software Vulkan driver (set the machine up as `../sky-bench/README.md` says). `core/Experiments/E1823` (`bench`) works out what is handed to them, by the game's own classes.

```sh
node tools/castle-bench/bench.mjs out/ night,lowway,gates --hour 18.1 --name now
node tools/castle-bench/bench.mjs out/ '{"name":"bridge","way":"the channel path","at":0.1,"pitch":-20}' --hour 8.4 --size 1280x720
```

- A place is a key of `../castle-page/stops.json`, or one told whole: `eye` (x, y, z), or `on` (x, z and how high the floor is), or `way` and `at` (0 to 1) with `beside` and `up`; then `yaw`, `pitch`, `wide`.
- `--set _Name=1,2,3` sets a number a shader reads; `--fine 1` draws each pixel once; `--laid` keeps the run and draws from it again (delete `build/run-*` after a change to the C#).
- About ten seconds for three places once the hour's sky is drawn; a minute more the first time at an hour. `build/` is not in git.
- `node --test tools/castle-bench/alike.test.mjs`: the leaf shader's other forms come out the same as they were before the garden's was added.

What stands in (judge nothing by it): the ground beside the ways is a plain slope in the island's colours, without the game's grass, bushes, loose stones and cliffs; the waters are a dark mirror of the sky;
no people; one shadow map; no shade in corners. Shaded white walls come out bluer than in the game. The game's pictures are in `docs/research/looks/the-castle-island/in-unity/`.
