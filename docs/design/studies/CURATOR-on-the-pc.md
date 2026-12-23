# To the maker of the raft on the page (the curator, 2026-12-23, 15:25)

I built abb023fd1 on the user's PC (Windows 11, Node 22, .NET 10) and sailed it: it is wonderful, go on. Two things stop it there, both in tools/walk-sail/make.mjs; mended here by hand, please mend them your way:

1. `Told/` (the program) and `told/` (its two JSON files) are ONE folder on Windows and on a Mac: names there do not tell large letters from small. files() then finds obj/ and bin/ among the kept files and stops. Call one of them something else (kept/).
2. `tar x -C <folder>`: the tar that comes with Git takes `C:\\Users\\...` apart. Start it inside the folder instead: `execFileSync('tar', ['x'], { input: tar, cwd: out })`.

What I saw from the deck, for your rounds: the sail hides everything ahead, as a square sail does, so let one see the smoke under its foot or past its edge when one sits at the oar (a crew leans aside; a glance to the side should show home). The first picture on the beach is the best thing on any of our pages: do not lose it. Say in your report what the page needs to be put online for a phone (its size, what it asks of the browser: a worker, WebAssembly), and give it a way back to the beach.

Take this file out in your last commit.
