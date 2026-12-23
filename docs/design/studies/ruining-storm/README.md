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
| its wall seen on the sea, 6 km off (`WallAt`; whole at 5 min, 3 km) | 10 |
| its wall strikes | 0 |

Then its shape (#1648, `StormShape`; every length a setting, `unity/docs/weather-and-storms.md`): a rise of 3 minutes, a height
of 5 in three pushes, a still eye of 3, a second height of 4 from the other side in two pushes, a tail of 7. 22 minutes in all.
The pictures and the storm minute by minute: `docs/research/weather/storm-shape/README.md`.

## What it leaves

Two to four of the nine buildings keep a roof on seeds 1 to 5 (3, 2, 2, 4, 4), and on 58 of seeds 1 to 60 (five on the other
two). The first wind strips and racks; the second, from the land, throws down what the first left leaning and finds what it
left open or tired. Seed 1:

| building | made | age | wind it felt | its strain (1 loses its thatch) | the sea over its ground | in the eye | goes, min | the wind back, its strain then | in the morning | goes further, min |
|---|---|---|---|---|---|---|---|---|---|---|
| the walk-in hut | reed, footing | 0.24 | 28 m/s | 1.06 | dry | torn | 6.5 | 18 m/s, 0.94 | torn |  |
| the weaver's hut | reed, footing | 0.64 | 27 m/s | 1.04 | dry | torn | 7.1 | 15 m/s, 0.68 | torn |  |
| the net-mender's hut | reed, footing | 0.99 | 26 m/s | 0.89 | dry | whole |  | 21 m/s, 0.77 | whole |  |
| the fishers' long house | woven, stilts | 0.29 | 32 m/s | 1.91 | dry | bare, leaning | 0.9 | 22 m/s, 2.95 | down | 11.6 |
| the young fishers' house | woven, footing | 0.87 | 32 m/s | 1.60 | dry | bare, leaning | 1.6 | 19 m/s, 1.81 | down | 11.6 |
| the boatwright's house | woven, stilts | 0.32 | 24 m/s | 0.96 | dry | whole |  | 23 m/s, 1.31 | bare | 11.9 |
| the canoe shed | open, footing | 0.61 | 32 m/s | 2.60 | 0.9 m | down | 0.3 | 20 m/s, 3.18 | down |  |
| the old folk's hut | reed, platform | 0.85 | 26 m/s | 0.99 | dry | whole |  | 20 m/s, 0.93 | whole |  |
| the reef fishers' hut | reed, footing | 0.57 | 25 m/s | 0.84 | dry | whole |  | 22 m/s, 0.89 | whole |  |

## Where the 24 people are, seed 1

They sit the first wind out 150 m from the fire, 13 m up, in the lee of the hill. In the eye they go to where the second wind can
be borne too: here 12 m along the same hollow, on other seeds up to 84 m, over the ridge. One, old, is late (`HomeLate`): in the
walk-in hut, 172 m from that lee. The first row's times are the others' of that hut.

| from | who | leaves, min before | in the lee, min before | comes down, min after it is overhead | on the beach |
|---|---|---|---|---|---|
| the walk-in hut | 2 grown, 1 old, 2 child | 18.9 | 15.3 | 32.0 | 37.1 |
| the fishers' long house | 2 grown, 3 child | 18.7 | 14.5 | 32.8 | 37.8 |
| the old folk's hut | 2 old | 16.9 | 13.8 | 33.5 | 37.3 |
| the reef fishers' hut | 2 grown, 2 child | 16.6 | 13.0 | 34.3 | 39.7 |
| the weaver's hut | 1 grown, 1 old | 15.6 | 12.3 | 35.0 | 40.0 |
| the net-mender's hut | 1 old | 15.7 | 11.5 | 35.8 | 41.0 |
| the boatwright's house | 2 grown, 1 child | 14.9 | 10.8 | 36.5 | 41.7 |
| the young fishers' house | 2 grown | 12.5 | 10.0 | 37.3 | 40.8 |
