# To friends: how to get the next version

Seven lines to paste (change the number if the release has another). There is nothing to type or switch on: everything new is simply the game.

> There is a new Boat, the first since November: https://github.com/anweather/boatgame/releases/tag/v0.0.14-alpha
> Your old copy will not find it by itself, so this once, download `Boat-stable-Setup.exe` from the bottom of that page and run it.
> Windows will say "Windows protected your PC", because it does not know us: press **More info**, then **Run anyway**.
> From now on start Boat from the Start menu. It looks for a new version each time and updates itself; you can delete the old folder.
> Your saved game comes along by itself, and the old save is kept. To begin again, press Esc and choose **New game**.
> Everything new is on by itself. To see the beginning as it is now, choose **New game** even if you have a save.
> To play together you both need this version: Esc, Play together, **Host**, and read the code to the others.

## What is behind it, for the user

- **0.0.13 does not find it.** The updater was written on 25 November but is not in 0.0.13 (its tag and its published zip hold no launcher), so everybody
  downloads once more. A 0.0.13 that tries to join a new game is told both versions, on both machines.
- **After that it does:** at each start the launcher asks for 2 seconds. A small update is taken at once, a bigger one while one plays, and it starts next time.
  Holding Shift at the start asks whether to go back or stay. The menu says in one line what was done.
- **What they download:** `Boat-stable-Setup.exe` (installs for one person, no administrator) or the zip, which never updates itself.
- **How big:** 0.0.13 was 61 MB to download and 142 MB on the disk. The new one is bigger: the fire's pictures alone come to some 42 MB on the disk by their settings, and sounds, two islands' files and the people
  come besides. The size is known when it is built; `release.mjs` prints the zip's. The numbers in this line are the only ones measured.
- **What Windows says:** the setup and the game are not signed (your ruling: "Code signing: not yet"), so SmartScreen stops the first run, and the browser may ask to keep
  the file. Windows may also ask about the network the first time somebody hosts.
- **Who had 0.0.13:** GitHub counts no download of its zip, and two of 0.0.12's. If a friend has an older one, all here holds: every save older than the forest island's move is carried over.
- **Never proved with a real build:** the setup and the updates have run only on a stand-in for the game (`tools/make/updates.mjs`). The feed (`anweather/boat-releases`) is public and holds no release yet.
