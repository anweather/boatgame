# D38. Boats and buildings are cut into patches that get wet and burn by rules with no rolls (2026-11-24)

**Status:** Accepted (the user's eight answers, 2026-11-24, on the study `docs/design/studies/5e-effects-engine.md`,
issue #79). As built: X11 (the rules in the core), X12 (the raft, the dugout, the village canoe, the ship, a hut and the dock cut into patches, in the core), X19 (every number data, in a file read again when it changes, with dials on each thing and skin; the user, 2026-11-24: "adjustable in files and data so that we can tune it on the fly and even hot swap config ... now your boat is twice as flammable"), X13 (rain, the sea, its spray, the bilge, a crest and a bucket wet the patches, sun and wind dry them, a soaked patch grips at 0.45 of a dry one, in the core), X14 (a torch or lantern held or dropped, a strike, the cooking fire spilt past 25 degrees of roll, a pitch pot spilt; put out by a bucket, a crest and rain; the signs, smoke then glow then flame; in the core)), X17's core half (the patches packed small, what changed and the whole, the same hash on the other side; the save's text, version 20; one face, `IPatchShare`, with the host's way behind it).

- **Decision:** the 5e game's cell engine is rewritten small for this game, without Unity, on **patches**.
  - **A patch** is a small square of one material on a thing's surface: about 25 cm on wood, coarser on a sail (the
    user's answer 5). Not a "cell": the glossary's weather cell has that word (answer 2). Patches are laid in
    **skins**, one a part (a deck, a side of the hull, a mast, a sail, a roof), each patch knowing its neighbours in its
    skin and linked to the patches of the skins it touches (a mast's foot to the deck round it). The rules know only
    patches of a material, so a boat, a hut or a tree can use them (answer 8: boats and village buildings together).
  - **No rolls** (answer 1, D2). Fire spreads by heat that builds: a burning patch gives each neighbour heat at its
    material's rate a second, twice as much upward and half as much downward; every patch cools a little each step; a
    patch catches when its heat reaches its material's catch heat, burns for its material's time and is left burnt
    through. The same start gives the same fire on every machine and every thread: whole-number sums in a fixed order,
    one hash of every patch kept as a test. Each patch's catch heat differs from its neighbours' by up to an eighth, by
    its place alone, so a fire's front is ragged without chance. **Smoke and darkening come first**: a patch warmed to
    half its catch smokes and at three quarters is scorched, before it burns.
  - **Three steps of wetness** (answer 3): **dry** catches easily; **damp** is slow and smokes: held at its catch heat
    it smokes while the heat drives the damp off (15 s for a plank, 5 for canvas, 30 for a mast's timber) and only then
    catches; **soaked** never catches however long it is heated (it steams), and is slippery underfoot (X13). Wetting raises a step; sun and wind dry a step at a time, each material by its own time.
    Water on a burning patch (a bucket, a wave) soaks it and puts it out.
  - **What starts and stops a fire** (answer 4): a torch or lantern held or dropped, lightning on the mast, the cooking
    fire aboard, a spilt pitch or oil pot; a bucket, a wave over the side, rain (X14). Nothing in this decision lights
    anything by itself.
  - **Which parts** (answer 5): the deck, the hull, the masts and the sails; ropes are left whole for now (X12).
  - **Real harm, after warning** (answer 6, D24): a burnt-through plank near the waterline leaks, a burnt sail stops
    pulling for its share, a mast burnt through at its foot falls; each only after its patch has smoked for a set time,
    so there is time to fight it, and a boat is left crippled or awash, never gone in an instant (X16).
  - **The host runs the patches and sends what changed** (answer 7: "Host for now, but let's be flexible here if we
    change in future"); one who joins gets the whole set (X17). Because the step is the same sums everywhere, every
    machine working it out for itself (lockstep) stays open behind one interface.
  - **Seen** (X15): wet wood darker and glossier, scorched then charred, burnt through as a hole, flames and smoke, steam
    where water meets fire, on the part's own material.
- **Why:** the user wants the boat's surfaces to take the weather and fire (issue #79: "we got this chemistry engine
  that we created, how do we use that on the boat itself"). The 5e engine rolls a seeded chance for every spread; a
  player cannot read a roll (D2), and the paper prototype (issue #79, the deck) found heat counts make a fire you can
  read and race. Its grid is flat, fixed to the world and 1.5 m a cell; a boat needs small patches in her own frame,
  linked part to part, so the design and the tables are taken and the code is new.
- **Reopen if:** fire on a big ship is too fast or too slow to fight with buckets (tune the materials' numbers first);
  the step costs too much on the ship (about 20,000 patches); two players' patches disagree once it is shared; or the
  patches are wanted on ropes, trees or grass.
- **On a raft what is dry burns and the logs do not (the user, 2026-12-23, #1592).** The sail, the ropes, the mat, flax, poles and a rolled
  sail catch, each by its own material; the logs and the mast only blacken, so a fire never sinks a raft. She carries a jar to throw water
  with. A raft cannot yet light the ship or a building (`RaftFires`).
