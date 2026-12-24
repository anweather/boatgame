# The dark bench: dark places without Unity

Set up the machine as `tools/sky-bench/README.md` says; `cost.mjs` also needs `spirv-dis` (the package `spirv-tools`) beside `spirv-cross`.

```sh
dotnet build tools/dark-bench/Laid -c Release -o tools/dark-bench/build/laid
dotnet tools/dark-bench/build/laid/darklaid.dll tools/dark-bench/build/hollow --rays 32   # lays the hollow's 408 lamps, 70 s; says seconds and bytes; --fine the page's own rock
node tools/dark-bench/bench.mjs draw out/ ledge,first,shore,under,dark 1280x720           # the hollow, 5 s
node tools/dark-bench/cost.mjs [--before <another checkout's root>]                       # what a pixel costs, and whether it is the same out of doors
node tools/kit-bench/scenes.mjs tools/dark-bench/views.json out/ --size 1280x720 --fine 1 # the ship and a home, before and after
node tools/ashore-bench/bench.mjs draw 1 537460770 out/ --gorge --cliffs --looks none --dark --opens 2.4 --eyes "g-7:1:1.65>4:0:2.5,g-4:-2:1.65>-9:1.5:2"   # the cave
```

- `dotnet run -c Release --project tools/dark-bench/Rooms`: how much of the day comes into a home, a hut and the ship, before and now, 20 s.
- `walks.json`: stepping into a home and out, 36 frames a walk: the kit bench's `--walk eye:at;eye:at` (from the doorway: across, up, in), `--walkers 0,3` draws every third frame from the first, and `--day 0` is night.
- The kit bench's `--dark ship` or `--dark home` lays the box as the game does; `--opens` is how far the eye has opened (worked out when none is given), `--lamplight` how much lamplight it is reckoned with.
- The ashore bench's `--torch x,y,z` (the island's metres) puts a torch there with its shadow; in the cave `-22.6,25.4,-13.6`.
