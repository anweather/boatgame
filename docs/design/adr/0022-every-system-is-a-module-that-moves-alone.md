# D22. Every system is a module that moves alone (2026-11-22)

**Status:** Accepted (the user, 2026-11-22: "Let's figure out how to decouple better here. It still seems like our
coupling is high. Look how fast we moved when we started this project. Why can't we decouple these systems in a way
that every system moves as fast as a new project.")

- **Why a new project is fast:** nothing shared to edit, nothing else to break, nothing else's checks to run, and
  nobody else in the file. Nine days in, every feature edits the same few functions (the audit's ten most-changed
  places: the sea's one colouring function, `Sky.cs`, the scene builder's one function, `Sailor.cs`, `Boat.cs`,
  `NetSession`'s switches, `Islands.Raise`, the debug panel's one function, `Castaway`), every builder waits on one
  Editor, and every change runs every check.
- **Decision:** the game is a set of **modules**: the sea, the sky and weather, the far field, the land, the boats,
  the ship, the player, life, sound, the network, the save, the tools. Each has:
  1. **Its own folder and a written face:** what it offers the others (a few plain interfaces and values, in the
     core) and what it may use. `tools/work/modules.txt` holds the map; lint fails a new reach across it, and the count
     of old ones may only fall (D20's layers are the same idea for drawing).
  2. **Its plan in the core** with its tests (T12), so most of its work needs no Editor.
  3. **Its own place to stand:** a small scene of that module alone (the sea and sky with nothing on them, the ship
     on a flat sea, an island alone), its own views and its own frame-rate line. A task in one module runs that
     module's checks.
  4. **A way in that is adding a file, not editing a shared function:** the scene is built from parts each module
     brings; two-player tests, debug rows, an island's raising steps and the weather's readers register themselves.
  5. **One writer for anything shared** (a shader global, the fog, the clock), read through its owner.
- **What it buys:** two builders in two modules never meet in a file; a module's batch is checked in minutes; a new
  module starts like a new project.
- **Order:** measure first (the map and the count), then the registration points, proved by the scripted runs and
  the pictures staying the same to the bit, then the modules' own scenes, then the compiler holding the map (an
  assembly a module) once the cycles are cut.
- **Built by:** R01 to R08, with T10 (the Sea folder split), B171 (one list of boats and a network port) and F07
  (the far sea apart from the near).
