# W15: sea currents between islands (a study, nothing in play changed)

The user, 2026-11-29 (`docs/work/RULINGS.md`, "Rowing into the wind and the long passages"): **fast sea currents between
islands, running both ways, read by foam and kelp: find the current and you are carried, whatever the wind.** This is
the study before currents are built: where they run, how fast, which way, the signs at their edge, and the passage times
to Rik and the next three cities with them, by raft and ship, with numbers from the core and a chart of seed 1.

**It leans on W14** (`../W14/README.md`): the streams run down W14's wind belts, so the currents and the belts are one
world's pattern, and W14's passage model, cities and ways are used as they are. Its numbers are given both in today's
wind and with W14's belts.

Built on `u1-sailing-test` (9b97c2ad) with .NET alone. Printed by one tool line:

```
dotnet run --project core/Islands -c Release -- currents 1     # about 12 minutes on 4 cores
```

Its whole print is [passages-seed1.md](passages-seed1.md); the chart is [currents-seed1.png](currents-seed1.png) (the
four passages) and [currents-seed1-rik.png](currents-seed1-rik.png) (the start to Rik, closer).

SUMMARY

## 1. Where the currents run, how fast and which way

`core/World/SeaCurrents.cs` (a study class, not called by play; tests in `core/Tests/PassageStudyTests.cs`):

- **Streams, the world's lanes.** A stream runs down the middle of each of W14's wind belts, with the belt's wind: west
  in a trade belt, east in a return belt, along the belt's wave. **0.9 m/s** (1.75 knots) within 1.5 km of the belt's
  middle, fading to nothing 1 km beyond. So **two streams side by side run opposite ways**, about a belt's width (17 km
  on seed 1) apart: the user's "running both ways", out in one and home in the other.
- **Channel currents, between near islands.** Where two islands' shores lie under 4 km apart (each island at least
  150 m across; its size taken as its recipe's radius), a current runs through the gap, across the line between them,
  the way the nearer stream runs (so the water's pattern holds together). **1.2 m/s at a 1.5 km gap, faster the
  narrower** (to 1.9 m/s, 3.7 knots, at 940 m and under; 0.7 m/s at 2.5 km and over), as wide as the gap and fading
  past the islands' ends. Seed 1's sea round the four passages holds CHANNELS such channels.
- **Fixed by the seed and the islands' places, steady.** They do not turn with the hour. With a 20-minute game day a
  current that turned with the tide (four times a game day) would turn every 5 world minutes, and on a passage of world
  hours it would carry a boat nowhere; so the proposal keeps them steady (a question below).
- **Round headlands** (a stream bending and quickening round an island's point) are not in these numbers: the model's
  stream runs straight past the islands. A question for the build.

How fast against the boats (inferred): the raft makes 1 to 3 knots through the water in a level-1 to level-2 wind, the
ship 4 to 9. A 1.75-knot stream about doubles the raft's way in light air and adds a quarter to the ship's; a 3.7-knot
channel is faster than the raft sails, and the raft cannot stem it.

## 2. The signs at the edge

Every current is fixed and every edge is visible before the boat is in it (the rule of no chance):

- **A line of foam** along the edge where the moving water meets the still: the white lines on the chart. Seen from the
  deck a kilometre off, as the sea's foam is drawn today (`docs/sea-and-waves.md`).
- **A change of colour**: the stream's water bluer and clearer (it comes from open sea), a channel's greener and murkier
  (shallows stirred).
- **Kelp and drift** gathered along the edge, and the **birds** working it (fish gather where the waters meet); a raft of
  kelp moving past an anchored boat shows the way the water runs.
- **Short, steep ripples** (a tide rip) in a channel where the current runs against the wind.
- **The chart, once learned:** a stream is where it was; the streams lie in the belts' middles, so a crew that knows the
  belts knows where to look.

## 3. The passages with currents

PASSAGES

## 4. The chart

[currents-seed1.png](currents-seed1.png) (200 m a pixel, north up) and [currents-seed1-rik.png](currents-seed1-rik.png)
(50 m a pixel): the sea's blue brighter and greener the faster its current, the pale-cyan arrows its way and speed
(longer is faster; none under 0.15 m/s), white lines the streams' edges (where a crew sees the foam), land green-brown,
shoals sand; the start a green dot, each city's arrival a pink dot with its number; red: today's shortest way; yellow: the
raft's way planned for the currents in today's wind.

## 5. How it was measured

As W14's section 5 (the same tool, `core/Islands/WindsTool.cs`, and model, `core/World/PassageStudy.cs`), with the
current added to the boat's way along its heading (its speed made good through the water, plus the current's share
along the heading; the share across is taken as steered out, not as set off course). A crew sails the quickest way for
what it knows: in today's wind, the currents and its own mean speed on the shortest way today; with the belts, the belts'
wind and the currents.

## Questions for the user

1. **Streams down the belts' middles, both ways side by side, and channels between near islands: is that the pattern?**
   **Recommended: yes**; it ties the currents to the belts so one chart teaches both.
2. **Steady, or turning with a slower tide?** A current that turned four times a game day would turn every 5 world
   minutes. **Recommended: steady** (fixed by the seed), and if a "when" is wanted, a channel that turns on the world's
   hours (a slow tide, say twice a world day), seen by its foam line moving: to try after steady ones are in play.
3. **How fast?** Streams 0.9 m/s, channels to 1.9 m/s. Faster carries farther but a raft that drifts into a channel
   against it cannot get out under sail. **Recommended: these**, with B354's oars making way so a crew can always pull
   clear, and the speeds behind the pace's settings for the playtest.
4. **Round headlands and through reef gaps**: not in these numbers. **Recommended: in the build's second step**, after
   the streams and channels are tried.

## The check layers

This study changes no game file (as W14's). The currents in play, when built, touch the **shared** layer (a new pure
`SeaCurrents` in the core with the boats' forces: a body in moving water, `CoreBoat`; the core's tests and
`sailing.mjs`), the **near** and **far** layers (the foam line, the colour and the kelp drawn on the sea: `Sea.shader`'s
near and far water, the golden views, the frame rate), the **middle** (kelp and birds along the edge), and play (both
players' boats carried alike: the build and two players; the scripted runs and the guards).
