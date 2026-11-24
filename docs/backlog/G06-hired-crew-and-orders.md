# G06. Hired crew with jobs, skill and orders

**Size:** M · **Milestone:** M2 · **Needs:** nothing · **The user, 2026-11-24:** "we need NPCs that you can hire for jobs and
you can give orders to"; a seasoned hireling asks for a higher wage.

## Goal

One or two players can sail the ship with hired hands. Prototyped in `tools/coop` (`node tools/coop/coop.mjs crew`,
`docs/studies/hired-crew-2026-11-24.md`): one player with three seasoned hands loses 2% of the ship's speed in fresh weather
and 12% in a storm (85% alone).

## Build

1. Jobs: bosun (sheets, pump, oars; steers when told, never in a storm), deckhand (sheets, pump), rower, lookout. No
   hireling fishes.
2. Skill: a new hand is 12 s late to a job at half speed, 2 s late at full speed after six crossings.
3. Orders by a word at a station or to the hand (3 s; a walk in a storm), no new button (D7): take the wheel, all hands,
   row, stand easy. Without orders a hand follows the job's standing rule.
4. Wages from the strongbox each game day: 3 bronze rising to 5 with skill, the bosun 5 to 7; unpaid, they leave.

## Done when

- The crossing's numbers in the core: one player and three seasoned hands within 2 points of the prototype's speed lost.
- A second player sees each hand's work and each order (two copies of the build).
