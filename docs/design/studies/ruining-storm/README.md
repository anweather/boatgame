# The great storm that ruins the village (S06, #1626)

The storm is `RuiningStorm` (`unity/Assets/Boat/Scripts/Sky/RuiningStorm.cs`), what it leaves `HomeVillageRuin`
(`unity/Assets/Boat/Scripts/IslandMaker/City/HomeVillage/HomeVillageRuin.cs`). `before-after.png` and the tables:
`dotnet run --project core/Islands -c Release -- home-ruin <folder> [seed]`.

## Its hours, from the moment it is begun (a game day is 20 minutes of play)

| what | minutes of play before it is overhead |
|---|---|
| a long swell from its quarter, no wind behind it (0.6 m, growing to 1.4 m) | 60 |
| high cloud thickening | 48 |
| the birds gone | 36 |
| its towers on the horizon | 30 |
| their flashes by night, the storm 20 km off | 24 |
| the grey veil every storm has | 12 |
| overhead, wind level 5 or more off the sea | 0, for 19 minutes |

## What it leaves

Two to four of the nine buildings keep a roof on seeds 1 to 5 (4, 2, 2, 4, 4), and on 53 of seeds 6 to 60 (five on the other
two). Seed 1:

| building | made | age | wind it felt | its strain (1 loses its thatch) | the sea over its ground | left | goes, min after it is overhead |
|---|---|---|---|---|---|---|---|
| the walk-in hut | reed, footing | 0.24 | 28 m/s | 1.06 | dry | torn | 8.9 |
| the weaver's hut | reed, footing | 0.64 | 27 m/s | 1.04 | dry | torn | 9.2 |
| the net-mender's hut | reed, footing | 0.99 | 26 m/s | 0.89 | dry | whole |  |
| the fishers' long house | woven, stilts | 0.29 | 32 m/s | 1.91 | dry | down | 5.0 |
| the young fishers' house | woven, footing | 0.87 | 32 m/s | 1.60 | dry | down | 5.9 |
| the boatwright's house | woven, stilts | 0.32 | 24 m/s | 0.96 | dry | whole |  |
| the canoe shed | open, footing | 0.61 | 32 m/s | 2.60 | 0.9 m | down | 3.7 |
| the old folk's hut | reed, platform | 0.85 | 26 m/s | 0.99 | dry | whole |  |
| the reef fishers' hut | reed, footing | 0.57 | 25 m/s | 0.84 | dry | whole |  |

## Where the 24 people are, seed 1

They sit it out 150 m from the fire, 13 m up, in the lee of the hill.

| from | who | leaves, min before | in the lee, min before | comes down, min after it is overhead | on the beach |
|---|---|---|---|---|---|
| the walk-in hut | 2 grown, 1 old, 2 child | 18.9 | 15.3 | 29.0 | 33.1 |
| the fishers' long house | 2 grown, 3 child | 18.7 | 14.5 | 29.8 | 34.4 |
| the old folk's hut | 2 old | 16.9 | 13.8 | 30.5 | 34.0 |
| the reef fishers' hut | 2 grown, 2 child | 16.6 | 13.0 | 31.3 | 35.3 |
| the weaver's hut | 1 grown, 1 old | 15.6 | 12.3 | 32.0 | 35.7 |
| the net-mender's hut | 1 old | 15.7 | 11.5 | 32.8 | 37.4 |
| the boatwright's house | 2 grown, 1 child | 14.9 | 10.8 | 33.5 | 38.1 |
| the young fishers' house | 2 grown | 12.5 | 10.0 | 34.3 | 37.0 |
