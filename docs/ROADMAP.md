# Roadmap (2026-11-15)

Where the game is going, in the order that gets two friends playing something
whole soonest. The tracker of single tasks is `docs/BACKLOG.md`; each task's
spec is in `docs/backlog/`. Where the work stands day to day is
`docs/HANDOFF.md`.

## Where we are: Alpha 0.0.5

Three days in. What exists is **the beginning and the sea**:

- **A beginning with no words** (D16): wrecked on a cay, a raft's frame in
  the shallows, four logs and a mast to find and carry, the village's smoke
  on the horizon to sail to.
- **A sea worth crossing:** waves from the weather, weather from pressure
  systems, a sky with real clouds, day and night, a storm that throws a raft
  fifteen metres, islands from the seed with reefs, fish and birds.
- **A boat you work with two hands:** tiller, oars, halyard, sheet, anchor,
  bucket; you can fall off it, hang on to it, be pulled aboard, dive off it.
- **Two players** through a join code, with voices placed in the world.
- **A village to arrive at:** huts, a fire at night, a dock. Nobody lives
  there and nothing happens there.
- **The means to work fast:** a menu, save and load, four jump-ahead points,
  a five-minute scripted tour that prints numbers, F10 playtest notes.

What does not exist: **anything to do after arriving.** The loop in
`docs/IDEAS.md` (home, build, cross, chart, return) has its crossing and
nothing else.

And almost none of it has been played by a person for more than a few
minutes. Every "works" in the handoff means "a script did it".

## The milestones

### M1. The demo holds up (next)

*Two friends can play the three places for half an hour without hitting
something broken or baffling.* No new systems: what is there, made sound.

- The first crossing takes a time you'd choose, not 26 minutes (B01, B22).
- Two players can build the raft together and it is seen to work (B02).
- You can get back aboard after falling off, in fair weather and foul (B04).
- The raft can be tied up at the dock (B03).
- The view never goes inside your own body or anything else (B19).
- Two on a deck: weight that heels the boat, no standing in each other (B27).
- A hand knows what it is about to take: the ring says tiller from oar (B08).
- The storm looks like a storm (B07); the surf is real waves (B06).
- It sounds like something (B05).
- Settings, a pad in the menus, saves you can trust (B14, B15, B16).
- Frame rate measured again with everything in it (B17).

**Done when:** a playtest of thirty minutes by two people on two machines
produces a notes file with nothing in it that stops play.

### M2. A reason to go and a reason to come back

*The loop, once, at its smallest* (the old backlog's items 3 to 5 and 7).

- Something to find on another island and carry home (B09).
- The village makes something of it while you are away (B10; D6).
- That something makes the raft a better boat you can feel (B10).
- Losing the boat is a setback, not the end: washed up, the wreck stays
  where it sank (B11).

**Done when:** one crossing out and back changes what boat you have.

### M3. Finding your way

*The ladder of D16, steps 2 to 4.*

- Beacons: an island you have reached stays found (B13).
- A mark to hold a heading by the sun and the pole star (B12).
- The first chart, however crude (P3 on paper first).
- A compass, late.

**Done when:** a crew can reach the west island, 5.9 km off with nothing in
sight for the middle third, and get home, without the debug panel.

### M4. A game around it

- A start screen, continue, a world per save.
- The updater (D1: Velopack), so friends always have the newest build.
- Quality settings; the frame rate on an RTX 4070 and on one weak machine.
- A figure of our own in place of the dressed robot (B18).

### Later

The village in depth (jobs, research, villagers arriving), better boats
(U3: pitch, keel, clinker, lateen; the longship and a crew), charting in
depth, food and water, tides and seasons, the song and the myth islands.

## Decisions that are yours

Each of these changes the order above or a spec. My recommendation is first
in each. None blocks M1's first batch.

| # | Question | Options | Recommended |
|---|---|---|---|
| Q1 | **How long is the first crossing?** It is 1.5 km and about 26 minutes at the raft's 0.95 m/s. | (a) 600 m, about 10 min, the island visible under its smoke from the start; (b) 1 km, about 12 min with a faster raft (1.4 m/s); (c) leave it | (b): keep "smoke with no land under it", make the raft quicker. B01 measures whichever. |
| Q2 | **Do other islands smoke before you have been there?** | (a) no: you light a beacon where you land, and it smokes from then on; (b) yes, some are lived on | (a): the first crossing is a lesson, every one after is a discovery. Needed for B13. |
| Q3 | **Leaving the village.** The wind that brings you pins you there; you must row out. | (a) leave it, and give a sign (the oars lie ready on the dock); (b) move the dock to a shore the wind lies along; (c) let the raft point 20 degrees into the wind | (a) for now, as you said; revisit after the two-player playtest. |
| Q4 | **What do you bring home first, and what does the village make of it?** | (a) flax, woven into a bigger sail; (b) resin, to seal a hull (needs a hull); (c) food | (a): the raft already has a sail, and a bigger one is felt at once. Needed for B09, B10. |
| Q5 | **Who lives in the village?** D6 says villagers who work while you sail; P5 (on paper) was to test it. | (a) nobody yet: the work is shown by things (a loom filling); (b) a few figures standing at their work, not moving; (c) play P5 first | (a) for M2, (b) soon after. |
| Q6 | **The players' figure.** Dressed robot now. | (a) a free low-poly pack (CC0); (b) commission; (c) leave it | (a), after M1. Yours to pick: it sets the look of every person. |
| Q7 | **Paper prototypes.** P1 to P3 and P5 are written and unplayed; the project's own rule says paper first. | (a) play P3 and P5 before M3 and the village's depth; (b) drop the rule | (a): they guard the two biggest unbuilt parts and cost an evening. |
| Q8 | **Sliding on a tipped deck.** With the faster raft, it tips to 22 degrees at moments in fair weather; empty hands slide from 20. | (a) raise it to 25; (b) leave it and play | (b), then (a) if it annoys. |

## What can be built without you, and what can't

**Overnight, by an agent with the Editor open** (see `docs/backlog/README.md`):
anything whose spec has a "Done when" made of numbers and scripts. The first
batch is B01, B02, B19, B27, B04, B16, B14, B15, B08, B17, B20, in that
order, then B03, B06, B07, B05.

**Needs your eyes or ears:** whether the storm, the surf and the figure look
right; all sound; how anything feels in the hand. An agent can build these and
show pictures and numbers, and you judge.

**Needs two people:** voices heard, the shared deck, the horn.
