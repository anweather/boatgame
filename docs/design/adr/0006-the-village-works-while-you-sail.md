# D6. The village works while you sail (2026-11-14)

**Status:** Proposed (paper first: does it pull players home? The village's look is built, `Land/Village`; its first work, the loom, is built ahead of the paper test, B10)

- **Decision:** the players belong to a **village**, not a solo survival
  camp. Villagers have **jobs** (weaver, resin tapper, smoker, shipwright's
  hand) that the players assign, with a few priorities ("sail cloth first").
  Villagers take what they need from the storehouse and turn it into goods while
  the crew is at sea. Players never queue tasks.
  - **Players build the boats** themselves in the boatyard; villagers make
    the parts (rope, pitch, cloth, dried food).
  - **Research:** bringing back a new material opens a branch of the tech
    tree, and a villager spends time working it out (flax opens woven sails;
    a long straight timber opens the keel; a found sunstone opens navigation
    by it). Progress is what you've found, not experience points.
  - **Deterministic:** production is a function of time, jobs and stock, and
    new villagers arrive at fixed moments (a new island found, a verse
    brought home), never by chance (D2).
  - **Survival is for the sea:** food and water matter on a long crossing,
    not at home.
- **Why:** friends get to spend their evening sailing, not chopping trees,
  and coming home is a reward: the storehouse has changed, the loom is working,
  and the village shows what it's short of, which is the next voyage's
  purpose.
- **Open:** does the village keep working while nobody is playing (time on
  the host's save between sessions)? How many villagers, and how much do
  they talk?
- **Reopen if:** players feel the village is a chore, or that it does the
  interesting building for them.

## As built, and what is wanted (2026-11-15)

- The village exists as a place: huts, a shelter, a fire, a dock
  (`Land/Village`). **Nobody lives in it yet**, by the user's word: "empty
  village for now".
- **In time it is to be alive** (the user): "need villagers eventually:
  adults and children, men and women, pets. Life." (B32's issue.)
- **The first work it does** (the user: "flax first to make boat faster is
  a good plan"): flax brought home is woven into a bigger sail while the
  crew is away, shown by a loom filling, not by people
  (B09's issue, https://github.com/anweather/boatgame/issues/598; B10's, https://github.com/anweather/boatgame/issues/599).

## As built: the loom (B10, 2026-11-17)

- **Built before the paper test that would have asked whether it pulls you
  back out** (P5, the roadmap's Q7): the loop is closed once in the game
  first, and the paper test waits.
- The loom under the shelter (`Land/Loom`) weaves the flax hung on the rack
  into cloth, one bundle an hour of the world's clock, nobody seen working
  it. It is arithmetic from the clock (D2, D3): the moment it began and the
  cloth woven by then, so the hours give the same cloth however they pass
  and wherever the crew is; the host keeps the numbers and shares them
  (`Net/NetWorld`), and a save keeps them.
- Twelve bundles make a **woven sail** that lies rolled on the dock's head.
  Carried aboard and let go at the mast, it replaces the raft's sail
  (`Boat.Fit`): half again the area (18 m2 to 12), on the same mast, which
  it strains more. The old sail is left rolled on the deck and can be put
  back.
- The sign that it works: the cloth on the frame longer each time you look,
  and a small fire smoking by the shelter while the loom has flax.
- Not built: villagers, jobs, priorities, research, more than one thing
  made.
