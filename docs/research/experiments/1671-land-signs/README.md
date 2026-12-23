# Land before it is seen

**Verdict: today land says almost nothing past 15 km, and nothing at all by night. Three signs would change that by day.** Of
300 islands of seeds 1 to 5, 9% give a crew anything from 20 km at midday today: the island's own top, or the day cloud over
it. With a standing cloud, smoke and a lagoon's green it is 48%, and 27% from 30 km. By night it goes from none to 6%.

The three are plain rules in `LandSigns.cs`. The smoke, and a burning cone's glow, are drawn from them by the far view behind
`-far-sights`, off (#1672). **Nothing draws the cloud, the green or a city's glow yet.**

## What sailors used, and how far off

| sign | how far, by the sources | how sure |
|---|---|---|
| a low atoll with trees, itself | 7 to 10 miles (11 to 16 km) | [Hokule'a archive](https://archive.hokulea.com/navigate/land.html) |
| white tern | about 120 miles (190 km); a 1944 airmen's guide says up to 50 | the same page; [Dominion, 1944](https://paperspast.natlib.govt.nz/newspapers/DOM19440219.2.37) |
| noddy | about 40 miles (65 km); the 1944 guide says 15 to 20 | the same two |
| boobies | red-footed to 100 miles, blue-faced to 50, brown 20 to 30 | the 1944 guide only |
| green on a cloud's belly over a lagoon | "from afar", no number | [Papahanaumokuakea](https://papahanaumokuakea.gov/monument_features/physical_atoll_reflection.html) |
| cloud piled over an island | over 30 miles, credited to David Lewis | a [secondary page](https://satyori.com/ancient-sciences/polynesian-wayfinding/); not checked in his book |
| swell bent or thrown back by an island | navigators name it 40 km up-swell; a buoy there could not measure it | [Oceanography, 2009](https://doaj.org/article/e5ccfc734d9043b1a54a905493825d82) |
| a town's glow on cloud | within 4 miles, by one kayaker's rule | [Kayarchy](https://www.kayarchy.com/html/02technique/005seakayaknavigation/007nightnavigation.htm) |
| lava lighting the ground and cloud | a river of lava seen from about 30 km, on land | NASA on Iceland, by a search's summary |
| smoke by day, drifting plants | no distance found | |

The bird numbers and the atoll's were read on the page or in a search's summary of it. The rest come from summaries only.

## Which the game has, and how far out

| sign | in the game | reaches |
|---|---|---|
| birds out at dawn, home at dusk (D14) | yes, three kinds | 1.1 to 1.5 km from the roost, not the 2.6 to 9 they are made for: a 20 minute day leaves them no time to fly further |
| cloud on a peak | the forest island and home only | wherever it stands over the horizon |
| day cloud over land | the four nearest islands, late morning to evening | 24 km, half gone by 21. It is over low islands as over high, so it says "land", never which |
| the swell's lee and bent swell | yes | 6 km behind an island at most, felt to 8 |
| land and sea breeze | yes | 6 km |
| land's litter (#1127) | an experiment | 8 km and more downwind |
| weed (#1324) | an experiment, and it marks the slack between winds, not land | |
| a lagoon's green on cloud (#1109) | an open idea; no write-up of it is on `develop` | |
| a great city's lights | yes | 12 km |
| smoke, or a glow on cloud | no. The smoking cone's plume is only planned | |

## How many of 300 islands speak

Sixty islands a seed, from the raft's deck (2 m), clear dry air, no storm, four tenths cloud. 35 are 60 m high or more, 45 have
a lagoon behind a reef, 87 have a settlement, 15 are smoking cones and 2 hold a great city. All of it, damp air too, is in
`numbers.md`.

| from | today, 8 in the morning | today, midday | today, night | with the three, midday | with the three, night |
|---|---|---|---|---|---|
| 15 km | 15% | 19% | 0% | 51% | 6% |
| 20 km | 5% | 9% | 0% | 48% | 6% |
| 30 km | 1% | 1% | 0% | 27% | 6% |

- "Gives something" means at least 2 pixels tall and 4 wide over the horizon and not lost in the air. That bar is mine.
- **Smoke does the most** (32% of islands to 20 km), and it leans on my guess that a village's smoke stands 260 m high and 90 m
  wide. If a village's smoke were not seen, about a quarter of the islands would speak by day, as from 30 km.
- Half the islands still say nothing: low, empty and with no lagoon. That is right. A sign over every island is no sign.
- Damp air takes the lagoon's green away by 30 km, which leaves 13%.

## The three, and why these

1. **A standing cloud** over an island 60 m high or more, all day, taller over a higher one.
2. **Smoke by day** from a settlement, a city or a burning cone, and a **glow by night** from a city or a cone.
3. **A lagoon's green** on the belly of a cloud, where there is cloud to show it.

- Each is worked out from the island, who lives there, the hour and the weather over it. Nothing is rolled or remembered,
  so every machine has the same ones.
- A sign is only ever over land. A storm hides them, a clear sky has no belly to turn green, and a missing sign
  proves nothing.
- **Birds are not among them,** though they were the sailors' best. In a 20 minute day a bird that flies 11 to 15 m/s has two
  minutes to get out. To make them carry they would have to fly faster than birds do, or set out before dawn.
- Swell and litter end at about 8 km, where most islands already show.

## Can you tell?

`horizons-8.png`: ten horizons, each a strip of three moments two minutes apart; `horizons-9.png` is ten more; `key.txt` says which have land 20 km off, under the horizon.
Our own simple drawing, two of the game's pixels to one; not Unity's clouds.

A fresh reader (another run of the model, not a person) was told the three signs. From the **first moment alone** of
`horizons-8` it got 9 of 10: smoke and green at once, but of two standing clouds with nothing else it guessed one and missed the other. From
`horizons-9`'s **three moments** it got 10 of 10, by measuring which cloud had not moved. A person on a rolling raft will find that
harder.

So smoke and green read at a glance. The standing cloud must be **watched**, for a few minutes, against the others.

## What a crew must learn, and who tells them

| to learn | who could say it (a proposal) |
|---|---|
| "The cloud that does not move has a hill under it." | the look-out in the home village's flame tree, pointing at home's own cloud |
| "Smoke is people. At night the red one is the cone, never a town." | the fishers, on the first evening asked |
| "Green under a cloud is a lagoon: shallow water, and a reef to mind." | an old pearl diver on an atoll |
| "No sign does not mean no land." | the same, or the sea itself |

Home already shows the first: its peak keeps a cloud, so a crew can learn it before it leaves.

## Left to do if it is taken

Draw them: the standing cloud through the same four-island list the day cloud uses (it needs more than four), smoke and glow
as far shapes beside the island, the green as a colour on the cloud's belly (#1109). None of it has been tried in Unity.

Run: `dotnet run --project core/Experiments/LandSignsTrial -c Release -- numbers <folder>`, or `draw <folder> <number>`. About 15 s.
