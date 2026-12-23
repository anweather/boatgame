# Each boat's own line on the crew's chart (#1665)

Before, the chart kept one track for the whole crew, so with two boats out it ran back and forth between them. Now each
boat has her own. All are drawn by `ChartDrawing` on seed 1, by
`dotnet run --project core/Islands -c Release -- chart 1 fleet <folder> squares`; the canoe's navigator holds the chart,
so the arrow is at the end of the canoe's line.

- `tracks-1-hour.jpg`: **look at this one.** The raft, the canoe and the ship, one hour out of the village.
- `tracks-1-evening.jpg`: four boats after four hours, two of them rafts.
- `three-ways.jpg`: the three ways tried on that hour's sail, and the one chosen.

| way | what it does well | what it does badly |
|---|---|---|
| 1. her own stroke: the raft dots, the canoe short dashes, the ship long ones | a line can be followed back through a crossing | nobody knows which stroke is whose until told |
| 2. her small picture at the end of a dotted line | known at once, with nothing to explain | where two lines cross, which is which is lost |
| 3. the word (RAFT, CANOE, SHIP) | known at once | reads as an island's name, lies over names and other lines, and two rafts are both RAFT |

**Chosen: 1 and 2 together.** Her picture says whose the line is, and her stroke says which way it went. A second raft has
two marks under her picture and dots in twos, a third three. The trial put the picture on the end of the line; there it
hid the island just reached, so it now stands beside the end, clear of islands.
