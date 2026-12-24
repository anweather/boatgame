# The dark bench: dark places without Unity

Set up the machine as `tools/sky-bench/README.md` says; `cost.mjs` also needs `spirv-dis` (the package `spirv-tools`) beside `spirv-cross`.

```sh
dotnet build core/Islands -c Release
dotnet core/Islands/bin/Release/net8.0/islands.dll hollow-keep hollow.town --rays 32      # the city in the hollow as the game keeps it, its light laid: 10 minutes; --dark lays none, 14 s
node tools/dark-bench/hollow.mjs hollow.town out/ --size 1280x720 [--only 1,4]            # its 24 views by the game's rock, kit, still water and beam: a minute
node tools/dark-bench/hollow.mjs hollow.town out/ --views tools/dark-bench/chair-views.json --size 1600x900          # the chair in the Light at its moments, played by the game's rules, with the sun's shadow
dotnet core/Islands/bin/Release/net8.0/islands.dll hollow-keep new.town --light-from hollow.town          # the same light, after a change to people or paint: 20 s
node tools/dark-bench/hollow.mjs hollow.town --count --size 640x360 --only 1,2 [--shaders <another checkout's root>]  # what a dot costs by the branches truly taken: 20 s
dotnet core/Islands/bin/Release/net8.0/islands.dll hollow-ways-keep hollow-ways.town        # the two ways to it, 70 s; hollow-ways-try goes through them, hollow-ways-float takes the raft down the river
node tools/dark-bench/ways.mjs hollow-ways.town out/ --city hollow.town --size 1600x900   # their ten eyes (ways-views.json), a minute
node tools/dark-bench/cost.mjs [--before <another checkout's root>]                       # what a pixel costs, and whether it is the same out of doors
node tools/kit-bench/scenes.mjs tools/dark-bench/views.json out/ --size 1280x720 --fine 1 # the ship and a home, before and after
node tools/ashore-bench/bench.mjs draw 1 537460770 out/ --gorge --cliffs --looks none --dark --opens 2.4 --eyes "g-7:1:1.65>4:0:2.5,g-4:-2:1.65>-9:1.5:2"   # the cave
```

- The kit bench's `--dark ship` or `--dark home` lays the box as the game does; `--opens` is how far the eye has opened (worked out when none is given), `--lamplight` how much lamplight it is reckoned with.
- The ashore bench's `--torch x,y,z` (the island's metres) puts a torch there with its shadow; in the cave `-22.6,25.4,-13.6`.
- `hollow.mjs` takes its eyes from `hollow-views.json` (the page's own), says the triangles and draws of each, and opens the eye as the game would (`--opens` holds it). It draws no sun's shadow; its people hold still.
- `ways.mjs` draws no torch, hand, raft or shadow of the hand's light, and what lies about is lit by no torch: the kit takes that from Unity's own lights.
