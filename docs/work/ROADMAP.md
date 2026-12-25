# Roadmap (2026-11-15)

Where the game is going, in the order that gets two friends playing something
whole soonest. The tracker of single tasks is GitHub's issues, one a task
with its write-up (`node tools/work/backlog.mjs next`, T72). Where the work stands day to day is
`docs/work/HANDOFF.md`.

## Where we are: Alpha 0.0.5

Three days in. What exists is **the beginning and the sea**:

- **A beginning with no words** (D16): wrecked on a cay, a raft's frame in
  the shallows, four logs and a mast to find and carry, the village's smoke
  on the horizon to sail to.
- **A sea worth crossing:** waves from the weather, weather from pressure
  systems, a sky with real clouds, day and night, a storm that throws a raft
  fifteen metres, islands from the seed with reefs, fish and birds.
- **A boat you work with two hands:** tiller, oars, the sail ropes, anchor,
  bucket; you can fall off it, hang on to it, be pulled aboard, dive off it.
- **Two players** through a join code, with voices placed in the world.
- **A village to arrive at:** huts, a fire at night, a dock. Nobody lives
  there and nothing happens there.
- **The means to work fast:** a menu, save and load, four skip points,
  a ten-minute scripted run that prints numbers, F10 playtest notes.

What does not exist: **anything to do after arriving.** The loop in
`docs/design/IDEAS.md` (home, build, cross, chart, return) has its crossing and
nothing else.

And almost none of it has been played by a person for more than a few
minutes. Every "works" in the handoff means "a script did it".

## The milestones

### M1. The demo holds up (next)

*Two friends can play the three places for half an hour without hitting
something broken or baffling.* No new systems: what is there, made sound.

- The first crossing takes about six minutes, not 26 (B01, B22).
- Two players can build the raft together and it is seen to work (B02).
- You can get back aboard after falling off, in fair weather and foul (B04).
- The raft can be tied up at the dock (B03).
- The view never goes inside your own body or anything else (B19).
- Two on a deck: weight that heels the boat, no standing in each other (B27).
- A hand knows what it is about to take: the aim ring says tiller from oar (B08).
- The storm looks like a storm (B07); the surf is real waves (B06).
- It sounds like something (B05).
- Settings, a pad in the menus, saves you can trust (B14, B15, B16).
- Frame rate measured again with everything in it (B17).

**Done when:** a playtest of thirty minutes by two people on two machines
produces playtest notes with nothing in them that stops play.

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

- Smoke means a village, and nothing else smokes (decided): an empty island
  is found by birds, the land cloud and the sky. Perhaps a volcano's plume
  as a landmark (B13, B31).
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

Villagers: adults and children, men and women, pets, life (B32). The village
in depth (jobs, research, villagers arriving), better boats
(U3: pitch, keel, clinker, lateen; the longship and a crew), charting in
depth, food and water, tides and seasons, the song and the myth islands.

## Decisions

**Answered by the user** (2026-11-15 where no other date is given):

| # | Question | The answer |
|---|---|---|
| Q1 | How long is the first crossing? | **About six minutes** ("let's make first crossing like 6 minutes"). A shorter distance and a somewhat quicker raft: B22, measured by B01. |
| Q2 | Do other islands smoke before you have been there? | **Only where there is a village** ("islands shouldn't smoke except if there is a village. Except maybe a volcano with a large plume of smoke / eruption"). The crew lights no beacons. Smoke means people; an empty island is found by birds, the land cloud and the sky. A volcano is a maybe (B13, B31). |
| Q4 | What do you bring home first, and what does the village make of it? | **Flax, to make the boat faster** ("flax first to make boat faster is a good plan"): a bigger sail. B09, B10. |
| Q5 | Who lives in the village? | **Nobody for now. In time: villagers, adults and children, men and women, pets, life.** B10 shows the work by things; the people are B32. |
| Q6 | The players' figure? | **A free figure in our clothes** (2026-12-22: "Free figure, our clothes"). A ready-made free person with a face and real hands, dressed as an islander in the player's own colour; villagers of every age come from the same one. The user picks from two or three dressed candidates before anything is built (D59, B18: #149). |
| Q9 | A volcano? | **Yes, later** (2026-11-25). One great smoking cone on a far island, 60 to 100 km from home; the forest island stays an old volcanic island (B31: #98). |

**Still yours.** My recommendation is first in each. None blocks the work
that is ready.

| # | Question | Options | Recommended |
|---|---|---|---|
| Q3 | **Leaving the village.** The wind that brings you pins you there; you must row out. | (a) leave it, and give a sign (the oars lie ready on the dock); (b) move the dock to a shore the wind lies along; (c) let the raft point 20 degrees into the wind | (a) for now, as you said; revisit after the two-player playtest. |
| Q7 | **Paper prototypes.** P1 to P3 and P5 are written and unplayed; the project's own rule says paper first. | (a) play P3 and P5 before M3 and the village's depth; (b) drop the rule | (a): they guard the two biggest unbuilt parts and cost an evening. |
| Q8 | **Sliding on a tipped deck.** With a quicker raft, it tips past 20 degrees at moments in fair weather; empty hands slide from 20. | (a) raise it to 25; (b) leave it and play | (b), then (a) if it annoys. |

## What can be built without you, and what can't

**Overnight, by an agent with the Editor open** (see `docs/work/how-we-work.md`):
anything whose spec has a "Done when" made of numbers and scripts. The first
batch is B01, B22, B02, B19, B27, B04, B16, B14, B15, B08, B17, B20, in
that order, then B03, B06, B07, B05; then M2: B11, B09, B10.

**Needs your eyes or ears:** whether the storm, the surf and the figure look
right; all sound; how anything feels in the hand. An agent can build these and
show pictures and numbers, and you judge.

**Needs two people:** voices heard, the shared deck, the horn.
