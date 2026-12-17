# #1297: a fog bank as a long oval drifting with the wind

**The question:** would a fog bank three to five times longer than it is wide, lying along the wind and drifting with
it at a few metres a second, read from a boat as a flat grey wall on the water with masts and island tops standing
above it? And can a crew then choose between going round and waiting it out? Today a fog bank is a round patch about
7 km across over a fixed place.

**Where it stands (2026-12-17): the numbers are in, the pictures are not.** The PC was lent for the day, so this
branch holds everything that runs without Unity: the banks, their tests, the numbers program and a map. What still
needs the Editor:
- the bank drawn as an oval wall with a low top (`FogBanks.Bank.top`, 8 to 20 m, carried but not yet drawn), so a
  mast stands above it;
- the view keys;
- the pictures from 5 and 1 km, from its edge, from inside, and of a mast above it;
- the sheet at `unity/Builds/pictures/E1297/for-user.jpg`.

**The answer so far, from the numbers alone: yes, a real choice.** These are the banks a crew sees ahead of her
across her course, not the ones that form round her (seven in ten).
- Going straight through, she spends 14 minutes in fog on average.
- Going round from first sight keeps her out of the fog 46% of the time (5 km sight) or 43% (1 km), for about
  5 minutes more on the way than going through.
- Waiting until the bank has drifted off her course keeps her out 55% to 58% of the time. The cost is 13 to 23
  minutes more than going through, the wait itself 12 minutes at the median from 1 km and 27 from 5 km.

So going round is cheap and works half the time; waiting works a little more often and costs much more. Seen from
farther off, waiting costs more (she heaves to sooner), and going round gains little over seeing it at 1 km.

**Found on the way, a fault in today's fog (worth its own task):** away from home's waters today's fog covers 35% of
the time over the open sea (the map's left half, at 4800 s), and a 16.6 km crossing round home meets fog every time,
29 minutes of it at the median. W23 made a bank away from home last up to three times its minutes (fogMost 10 min
times a depth up to 3, so 30 minutes), but a place's fogs still come once a day of the pace (20 minutes), so the banks
overlap. That is also why B506's two tests failed. The banks here, at 2% of the time, are a far smaller share.

## What was built

Behind a switch, the default unchanged (`FogBanks.On` false, every path the one it was):

- `unity/Assets/Boat/Scripts/Sky/FogBanks.cs`, `-fog-banks` (a row in `CommandLine`'s table, #1297). With it on,
  `Fog.At` and `Fog.Coming` read the banks instead of the round banks over sites.
  - **Where and when:** one bank per site of a lattice 20 km apart (`BankKm`), in each three of fogDays' periods
    (`Every`). It forms only where the site's wind is light then (under `Fog.WindFrom`, 7 m/s) and no storm is near.
  - **Shape:** 2 to 5 km wide and 3 to 5 times that long, lying along the wind it formed in. It drifts with that
    wind at half its speed, held to 1 to 3 m/s. It forms over 2 minutes, lies 20 to 60 minutes and lifts over 2.
  - **Its edge:** a grey wall `Fog.Rim` (300 m) deep, measured as a true distance from the oval. Outside it, today's
    signs: the haze within 1.2 km, the wind falling light within 1.8 km. Its top is 8 to 20 m.
  - A pure sum of the seed, the clock and the place (D2). Each bank's plan is kept per thread.
- `core/Tests.Sky/FogBankTests.cs`: off unless asked; long ovals along the wind, drifting with it; thick inside,
  clear just past its wall; the same round the world. Tests.Sky 157 pass.
- `core/Experiments/E1297/`: the numbers and the map (`dotnet run --project core/Experiments/E1297 --
  docs/research/experiments/1297-fog-banks 40`, about a minute).

## How it was measured

`numbers.md`, seed 1, 40 days of the pace (13.3 hours of play):

- **Fog at a place:** 24 open-sea places 10, 20 and 40 km round home, every 10 s, thick where the fog is 0.5 or more.
- **The banks:** 150 came within 40 km of home in the 40 days. At the median they were 3.3 km wide, 13.1 km long,
  drifting 1.5 m/s, lying 36 minutes, their tops 14 m.
- **Crossings:** 1280 of 16.6 km between places on a ring 10 km round home, as #1295's. She sails 3 m/s in the wind,
  less where it falls light before a bank, and rows at least 1 m/s.
  - Through: straight on.
  - Round: from first sight of a formed bank lying across her course, steer for the nearer end of its oval, 300 m
    clear, and on.
  - Wait: from first sight, heave to until it no longer lies across her course.
  - "Formed round her or as she left" means she was within 300 m of the bank when it formed.
- The time lost going through (23 to 29 minutes for a crossing that meets fog) is mostly the wind falling light near
  a bank, today's sign, which reaches 1.8 km round a bank 13 km long.

The map (`map.png`, 60 km square round home at 4800 s, today on the left, the banks on the right): white the fog,
grey the haze, the yellow dotted lines the crossings, orange a bank's drift over 20 minutes.

## What is left, and what the real task would be

- **Unity (waits for the PC):**
  - The bank's wall and low top drawn (`SkyFog`'s wall reads `Fog.At` round the eye; the top is new).
  - The view keys, the pictures and the sheet.
- **If taken:**
  - The banks replace the round banks.
  - fogKm, fogLeast and fogMost are re-read as the banks' size and life.
  - The signs' reach (haze, the wind easing) is sized to the bank, not as now 1.2 and 1.8 km round a 13 km oval.
  - `FogTests` and the fog's signs (`WeatherKinds`) are re-kept to the banks.
  - Today's fog away from home is put right first or with it (above).
