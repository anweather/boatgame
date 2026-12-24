# A sunset one can watch, and showers one sees coming

**Asked (2026-12-23):** the slow sun of `../a-better-mix-of-weather/README.md` as a switch for the user to look at; more rain,
as showers; and the wind that kept the raft from the forest island, gone. Built without Unity.

The mends below come with the slow sun or with any look of the evening (`SunsDisc.Steady`). With every such switch off a dusk is drawn as it was.

## The slow sun (`-slow-sun`, off)

One function (`Scripts/World/SlowSun.cs`): within 7.5 degrees of the horizon, over it or under it, the sun goes at a third of its
pace, eased in and out over 25 s; the rest of the day and the night go 1.27 times as quick.

| | Even sun | Slow sun |
|---|---|---|
| a day | 1200 s | 1200 s, to the bit |
| noon, midnight, sunrise, sunset | | moved by 0 s |
| a sunset, 7.5 degrees over to 7.5 under, nobody hurrying | 52 s | 155 s |
| a sunset as played, hurried passages and all (within 8 degrees) | 24 s | see the table below |
| the furthest the sky's hour is from the clock's | 0 | about an hour, 2 minutes of play before and after sunset |

It is laid by home's latitude and by a place's own hour, so a place to the east has its own slow dusk first. By the ice wall the
sun sinks at a slant and the zone is 3.9 degrees either way there.

### Who worked the sun out by himself

| Who | Before | Now |
|---|---|---|
| the sky's hour here (sun, light, stars, lamps, village, birds, boats, chart) | `PaceSettings.HourAt` | asks the one function |
| a place's hour from home's (warmth, the cities' people, the sky at a place) | `Warmth.LocalHour` | asks it |
| the moon's month | `PaceSettings.Days` | asks it |
| the talking people's hour, and the moment of an hour ("by dusk") | `TalkSettings`, its own sum | asks it |
| the fog's hour, and its dawn | `Fog.HourOf`, and a sum of its own in `Find` | both ask it |
| the calms' noon | `Calm.AtNoon`, its own sum | asks it |
| the afternoon storms' hour, and their seconds | `AfternoonStorms`, two sums | both ask it |
| the stop at dawn and dusk while resting | `PassingTime.NextLight` | asks it |
| the green flash's sinking sun | `GreenFlash`, an even hour | asks it |
| moving the hour by hand (the debug page, the views, the skips) | `Sky.ShiftHour`, `ShiftHourAt`, `ViewTaker` | ask it |
| the forest cap's table | `ForestCap`, its own sum | asks it |

Eleven, all asking one place. The night has no cost line of its own that reads the sun: the cost lines count real time. Two were left,
on purpose: `PlayedCrew` (the economy's played crew, whose fishing hours are even and only counted) and the old experiments.

What goes by hours goes slower with them near the horizon. People walked home at a third of their pace; `feature/pace-by-seconds` mends
that in one place (`Talk/WalkedTime.cs`).

### What jumped, and what it was (2026-12-23, on `look/1518-slow-sun`)

Measured with `tools/sea-bench/steady.mjs`: ten skies as the seed gives them (two open, two broken, two grey, two with a storm, a fog,
rain), only the hour moving. The number is the quickest change of a band of the picture in half a second of the even sun, in steps of
CIE Lab (2 is just seen); the slow sun takes three times as long over each.

| What was seen | What it was |
|---|---|
| the golden path went out with a third of the disc up | the water was lit by the disc's middle alone; now by what is left of the disc (`SunsDisc`) |
| orange to rose in three seconds | the afterglow came in over one degree of the sun; now from the disc's touching the line to 3.5 degrees under |
| pink streaks along the horizon, gone again | far clouds lit white, for they lost what hides them before the afterglow's own hiding had come; now they stay hidden |
| the path came and went with small clouds | the clouds' shade at the raft was one thin ray through seven points; now the whole disc's |
| the clouds' shadows switched off at 3.4 degrees | a plain cut in the shader; now they fade |
| the red band came back after the afterglow | the afterglow left while the air's own red still stood under it; it now leaves later and slower |
| low clouds went dark at once | the earth's shadow had no soft edge; now the disc's width |
| the moon took the light over in one frame | the sun's light now fades first, and the clouds' shading goes over with it |
| a cloud's bright rim, and its gold, came on at full strength | both now come in from nothing |
| the light under a grey deck and on the water flickered | read at one point racing over the weather's map; now across the disc |

Left as it is: by day a patch of sunlight between two cloud shadows may cross the raft in a second or two.

### How slow? Four evenings side by side

[evening-strip.jpg](evening-strip.jpg): the same evening every 15 seconds of the unhurried clock, at today's pace and with the sun two, three and
four times slower near the line (`-slow-sun 2`, `3`, `4`). Low light (the sun within 8 degrees) is 10%, 19%, 27% and 37% of an evening, counted on 24
first evenings each; the sunset in the hand is 24 and 70 s as counted before, the other two reckoned from their share.
[dawn.jpg](dawn.jpg): ten pictures of a dawn with the slow sun, from the film.

### The hurry, today, and the smallest change (not built)

- **Sailing, everyone seated:** the passage runs 4 times as fast, 8 on open sea. Dusk is told and passed over (`Hurry.Told`: the
  user's "No stops at dawn and dusk", C67). A slow sunset is over in 20 to 40 s.
- **Resting:** time runs 4 times as fast, 30 in bed, and stops on the very moment of sunset, when half the slow sunset is gone.
- **Proposed:** with the slow sun on, an evening's last light is a reason to stop, once: when the sun comes within 7.5 degrees over
  the horizon (hour 17.48) the hurry eases to the common pace, and goes on when the crew stands and sits again, as for land. At rest
  the dusk mark moves from 18 to 17.48, unless everyone lies in bed. One new reason beside `Why.Light`, one crossing beside
  `Hurry.LightTurns`, one mark in `NextLight`. Dawn stays as it is. It goes against C67, so it is the user's to say.

## Showers (`Showers`, on; `-showers 0` takes them away)

240 first evenings of three hours, on 40 worlds, by the study's own meter (`shares-*.json`):

| | Before | With showers | With showers and the slow sun |
|---|---|---|---|
| rain | 1.3% | 3.2% | 3.1% |
| evenings with no rain | 29.6% | 0.8% | 0.4% |
| all grey, without rain or fog | 6.3% | 6.2% | 6.0% |
| grey, fog or rain together | 13.8% | 15.6% | 15.1% |
| fog | 6.3% | 6.3% | 6.0% |
| night | 42.2% | 42.2% | 34.3% |
| the sun within 8 degrees of the horizon | 9.3% | 9.3% | 27.6% |
| a sunset in the hand | 24 s | 24 s | 70 s |
| the same, not hurried | 57 s | 57 s | 166 s |

- Low light is then more than a quarter of an evening. Whether that is lovely or too much is what the film is for.

- "Grey, fog or rain" goes up by the rain itself. The sky all grey without rain does not.
- Each shower: 2 to 5 minutes, 80 s of it coming on and 80 s going off, 1.8 to 3 km wide, drifting 8 m/s. Its cloud stands
  tall a minute or more before the first drop.
- **How long one sees it come:** a shower drifts only 1 to 2.4 km while it rains, so a crew under its path sees the rain itself coming
  for anything from no time to about four minutes, after a minute or two of its cloud growing. From the side one sees all of it.
- **How thick they stand:** for 3% of an evening, about a tenth of the sea has rain on it in the middle of a showery afternoon, so
  one often sees several. Fewer, farther between, is `-shower-km 5`, at about half the rain.
- A day is 20 minutes, so a long shower that begins at 14 h ends in the evening light.

### Found by looking

- The sky's shader reads a front's rain up to 7 km off its true place (a wide front hides it). A small shower drawn that way had its
  cloud in one place and its rain in another. The cloud map now carries it as a small dark cloud with rain under it
  (`WeatherMapBake.Drawn`); the sea's waves read the map without it, so it raises no storm sea.
- Its veil is still thin near noon. A heavier one is a number in the shader (`RainShaft`), to be judged in Unity.

### A rainbow

There is one in the game, in the waterfall's mist (`FallsMist.shader`), and none at sea. What it takes: in `RainWithin`
(`SkyCommon.hlsl`), where the ray goes through rain the sun reaches, add a band 40 to 42.5 degrees from the point straight away from
the sun, red outside, times the sun's share through the cloud there and how low it is (none over 42 degrees up). Two dot products a
step; no texture. Issues #1528 and #1529 ask for it.

## The films

`films/2026-12-22`: `sunset-24s-beside-64s.mp4` (taken again on 2026-12-23 without its jumps) and `dawn-64s.mp4`. The sky, the sea and their
light are the game's own shaders, every new look on, drawn without Unity; the raft is boxes. In the sunset the sun takes 24 and 64 s as in the
hand, while the waves run at their own pace.

To draw them again: `node docs/research/a-sunset-one-can-watch/plans.mjs <folder>`, then for each plan
`node tools/sea-bench/film.mjs <plan.json> <folder> keys` and `... frames` (a part of the parts at a time: `keys 0 4` to `keys 3 4`, side by side).

`shower-crossing.mp4` was made before the two lines were joined, from `film.patch` on `look/1518-all-looks`: the sky runs 6 times as fast, the waves at their
own pace; it is seen from 5 km to the side, from noon to dusk, and reads as a heavy cloud gathering, raining and thinning more than as
one small shower crossing: others stand behind it. `plans.mjs` writes its plan too (`shower.json`); the patch is no longer needed.

## To count again

```sh
dotnet build -c Release core/Experiments/FirstEvenings
R=core/Experiments/FirstEvenings/bin/Release/net8.0/first-evenings.dll
dotnet $R skies .cache/both 1 200 5 slowSun=3
python3 docs/research/skies-of-an-evening/kinds.py count .cache/both out.json 20
```
