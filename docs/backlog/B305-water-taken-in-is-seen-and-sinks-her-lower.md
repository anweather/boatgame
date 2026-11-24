# B305. Water the ship takes in is seen in her lower deck, and she rides lower for it

**Size:** M · **Milestone:** M1 · **Needs:** B301 · **The user, 2026-11-23**

## Goal

The user: "yes, if the ship takes on water, it should ride lower in the water." Today 5 cubic metres taken in lies 0.05 m deep in her bottom, 1.7 m under the lower deck's floor, and is never seen (B301's unmet line).

## Build

1. Say first what she does today with 5, 20 and 60 cubic metres aboard: how much lower she floats, her trim and her roll (the core), so what is missing is known before it is built.
2. She rides lower by the weight of the water in her, and it runs to her low side and low end as she heels and pitches, by the plan's numbers; a parameter for how much water puts her rail under.
3. The water is seen where a player stands: the lower deck's floor is the bottom of her hold, or the floor is open to it, so 5 cubic metres wets the floor and 20 is ankle to knee deep; level as she heels; none seen with none aboard (B301's guard still at 0).
4. The same for the raft's and the canoes' own water where they have any: say what they do today, change nothing there.

## Done when

- A table: cubic metres aboard against how much lower she floats and the depth over the lower deck's floor, the core beside Unity.
- Pictures in the lower deck with 0, 5 and 20 cubic metres, level and heeled 15 degrees: `docs/backlog/pictures/B305/`, for the user.
- B301's dry guard at 0 with none aboard; the frame rate from her wheel no worse.
- The check layers the change touches.

## Not in this task

- Bailing, pumps, sinking as a loss (later).
- How the water gets in (B280, B286).
