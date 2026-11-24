# Hired crew with jobs and orders (2026-11-24)

The user, 2026-11-24: "how do you man a ship that's large? I think we need NPCs that you can hire for jobs and you can
give orders to." Played on the co-op crossing (C1, `tools/coop/crossing.js`), the ship, 40 minutes, the mean of
seeds 1 to 5: `node tools/coop/coop.mjs crew`. Issues #223 (hirelings) and #63 (a setting that needs a crew).

## What was built

- **Jobs.** Each hireling is hired for one job, and that job's **standing rule** is what they do with no orders:
  a **deckhand** works the sheets and the pump; a **rower** the oars and the pump; a **lookout** the crow's nest and
  the lead line; a **bosun** the sheets, pump and oars, and steers only when told and never in a storm. No one hired
  fishes: the line stays the players'. A gunner was left out: the crossing has no fights to measure it on (B1 has).
- **Skill.** New, a hireling reacts 12 s after a job comes up and works at half speed; after 3 crossings 7 s and
  75%; after 6, 2 s and full speed. A gust has to be eased within 8 s, so a new deckhand misses most of them.
- **Orders** (no button, D7): a word to a hireling at their station, or a walk to them when a storm drowns the word.
  An order changes which stations they work: "take the wheel" (bosun only), "trim the main", "pump", "row",
  "keep a lookout", "all hands" (every chore, the most urgent first), "stand easy" (back to the job's rule). A word
  costs the player 3 s; a walk in a storm 10 s; one word reaches everyone in earshot.
- **A player playing well** gives orders when the weather turns: the bosun to the wheel when it freshens, "all hands"
  when a storm comes over, "row" in a calm, "stand easy" when it's fair again. And leaves the pump to the crew.
- A new weather, **turning**: fair, freshening, a storm, easing, in one crossing.

## What it showed

Undone jobs, speed lost, and what one player spends the crossing doing.

| Ship, 1 player | Nobody hired | 2 hands (today) | 3 hired, standing rules | 3 hired, given orders | 3 hired, new |
|---|---|---|---|---|---|
| Fair | 10 of 37, 1% | 3, 0% | 2, 0% | 1, 0% | 3, 0% |
| Fresh | 19 of 70, 23% | 4, 9% | 1, 8% | **1, 2%** | 5, 2% |
| Storm | 115 of 171, 85% | 17, 16% | 3, 11% | 2, 12% | 30, 23% |
| Turning | 46 of 87, 39% | 8, 9% | 2, 7% | **1, 5%** | 12, 11% |

(Three hired: bosun, deckhand, rower.)

- **Orders matter in fresh weather.** Left to standing rules the lone player is stuck at the wheel 60% of the
  crossing. Told "take the wheel", the bosun steers and the player sails (14%), finds things (15%), keeps the
  lookout (54%) and does chores 3% of the time, against 51% with nobody hired.
- **Orders are few:** 1 a crossing in a storm, 3 in fresh, 6 in turning weather; under 30 s of the player's time.
- **In a storm the wheel is the player's.** The bosun won't steer; one player who only steers, with five hired,
  loses 4%; one who runs about loses 12%.
- **Too many hired leaves the player nothing.** With one player: 2 hired leave 5 undone in turning weather, 3 leave
  1, 4 leave 0 but the player is idle 44% of the time. Five hired and a player who only gives orders: idle 99%, and
  22% lost in a storm with no one at the wheel. Only steers: idle 90% in fresh weather and every fish is lost.
- **Two players:** two hired (bosun, deckhand) do it: a storm 7 undone, 1% lost; turning 4, 1%. A third leaves the
  less busy player idle 42%.
- **Skill shows:** in a storm, three new hirelings leave 30 undone; after 2 crossings 20; after 4, 3; after 6, 2.

## Recommendation

- **How many:** one player hires three (bosun, deckhand, rower); two players hire two (bosun, deckhand); three or
  four players need none, maybe a rower for calms. Cap the ship at five aboard counting players.
- **Jobs:** deckhand, rower, bosun. A lookout hireling takes the crow's nest, the best quiet job, from the player:
  offer it but don't push it. No hired fishing.
- **Orders:** the four that do the work are "take the wheel", "all hands", "row" and "stand easy". "Trim the main",
  "pump" and "keep a lookout" are rarely needed because the standing rules cover them: keep them as words a
  hireling understands, don't teach them.
- **Wages** a game day (20 minutes): bosun 5 bronze, deckhand, rower and lookout 3 each. Three hired cost 11, 18% of
  the loop's 60 a game day at the tuned pace; two cost 8, 13%. A seasoned hireling could ask more (for the user).
- **#63, a setting that needs a crew:** with two to a sheet on, two players with two hired lose 4% in a storm and four
  players 10%; one player with four hired 13%. So the setting works only with hirelings for small groups: turn it on
  and the hiring board is how a pair still sails the ship.

What the player ends up doing, with the right crew: steering in storms, trimming and easing, sounding the shoal,
the lookout and the line. The pump and the oars go to the crew. That's the split we want.
