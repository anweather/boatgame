# K33: the city's people, moment by moment

The owner, walking the bone city's build: "Where do people with jobs and places to be land? City is empty." This is
the core's half: where each of a city's people is at any moment, which way they face, how fast they go and what they
are doing, from their days (K31, K32), with no Unity. The Unity half draws them.

Made by `dotnet run --project core/Islands -c Release -- crowd` (seed 13's bone city, Mawas, and seed 1's chalk city,
Rik, on game day 3 under a fair sky):

- `crowd-bone-seed13.md`, `crowd-chalk-seed1.md`: counts by pose at each of eight hours; out of doors at noon and at
  midnight and the most on one street; over the whole day at one-minute steps, everyone in the sea, in the wall, in a
  building or under its eaves, and two in one place; the largest step a second apart; the children, the old, the
  keepers and the waterfront's works hour by hour; what it costs; the same answer on a second making.
- `bone-seed13-noon.png`, `chalk-seed1-noon.png`: the plan at noon, 1 m a pixel, a dot each by pose (white walking,
  yellow carrying, light blue standing, orange at work, purple sitting, pink a child at play, cyan buying, red keeping
  a stall) and a grey line for each one's last minute of play (60 s, 1.2 game hours).
- `bone-seed13-day.png`, `chalk-seed1-day.png`: the day strip, eight hours (0, 3, 6, 9 above; 12, 15, 18, 21 below),
  2 m a pixel.

## The numbers (Mawas; Rik)

- Out of doors at noon: 1,378 of 1,478 (93%); 702 of 1,117 (63%, many home for the noon break). At midnight: 52 (the
  bone city's night counters at their posts); none. The most on one street at noon: 100 on Moth Street (a minor street of
  110 m, a workshop row); 35 on Math Street (416 m).
- Over the whole day at one-minute steps (937,235 and 786,159 sightings out of doors): in the sea 0, in the wall 0
  (its ditch or bank's room 0 too), inside a building's footprint 0, on a roof (within 0.25 m of its walls) 0; two
  standing, sitting or at play in one place (nearer than 0.5 m) 0. Passing as they walk: about 24,600 and 12,300
  pair-moments nearer than 0.5 m, mostly people of one workplace arriving or leaving together.
- A second apart: the largest step 3.80 m (a walker of the 8 whose way round could not borrow enough time, at 3.8 m/s);
  2.62 m; no step longer than the walker's own pace. Paces: the stroll 2.13 m/s, the median walked 2.26, the 99th in a
  hundred 2.35.
- A call for the 300 nearest within 400 m of the market: 0.38 ms; 0.23 ms (60 m: 0.02 ms; everyone at once 0.08 ms).
  A second making of the town gives the same figures (0 of 17,736 and of 13,404 differ) and the same 300.
- Once a game day: the people's days 0.8 s and 1.7 s, the crowd's day 0.5 s and 0.3 s. Once a town: the land lattice
  1.1 s and 3.0 s, the walk grid 0.2 s and 0.3 s, 4.3 and 9.6 MB (a byte a half-metre cell; Rik's reaches out to its
  fields).
- Children at play by day: 104 to 116 in Mawas (69 to 77 of them on a green or open plot, the rest in the street by
  the house, their green further than half a game hour's walk); 93 in Rik (36 on a green or open plot). None out after
  dusk. The keepers at their shops 5 of 5 and 6 of 6 through the work hours; the waterfront's works, yard and quay 94
  and 75 at work.

## What the player would see

At night the streets are empty but for the night watch at its posts. People come out of their doors at waking and walk
the streets to work, keeping to the side of the street, through the wall's gates to the fields, carrying their
trade's thing; by mid-morning the workshops, the shops and the works by the water have their people standing out front,
the stalls in the market have a keeper behind each and buyers in front, the old sit on the benches and at their doors,
and children play on the play greens and open plots. At the noon break some go home and some sit at their work; at the
end of work everyone walks home; at dusk the bone city's people sit before the great building and the chalk city's go
to the inn (indoors) or sit by a fire in their street; the children are in by dusk.

## What the Unity half must call and do

1. **The ground.** Fill `TalkTown.ground` (`TownGround`) as `TalkTowns.From(seed, place, plan)` and
   `TalkTowns.Land(town, shape)` do from the plan and the island (play's own city module, which may use both the island
   maker and the talk). Once a town, on a worker: the land lattice is 1 to 3 s, the walk grid a tenth of a second.
2. **The people.** `var folk = new Folk(town); var crowd = new CityCrowd(folk);` once a town.
3. **A day.** `crowd.Day(day, sky, stock)` on a worker when a game day begins (or before the city is entered): about a
   second for the people's days and half a second more for the crowd's (stands, ways, the index) for 1,500 people. Each
   machine makes it alone from the seed and the day: nothing is sent, and a player joining late makes the same.
4. **Each frame** (or every few): `crowd.Seen(world, eye, reach, list, sky, stock)` with the game time (`GameClock`),
   the camera's place on the ground and a reach (the draw distance; 150 to 400 m): the 300 nearest shown, nearest
   first, about 0.2 to 0.5 ms. Keep a figure for each `CrowdFigure.who` seen; drop the ones not seen.
5. **Draw a figure** at `at` on the ground (the height from the terrain or the street's surface), turned to `heading`,
   moving at `pace` (m/s; 0 standing) and posed by `pose`: `Walking`; `Carrying` (`thing` is their trade's word, or the
   good bought, or "market": a basket); `Standing`; `AtWork` (a trade's motion at their workplace's door: the figure
   faces the street); `Sitting` (on a bench when one is there, else on the ground or a step); `Playing` (a child; the
   heading already sways, a hop or run in place reads well); `Buying` (facing a stall) and `Keeping` (behind it).
   `Indoors` and `Asleep` are never returned by `Seen`.
6. **A figure appears** at a door's step (or a stall, a bench) when it leaves a building, and goes when it goes in:
   fade it in and out over a second rather than pop it.
7. **Talk** (D50, K32) uses the same people: `Talker` for the person `who` stands for, at the place the crowd puts them.

## What was found

- The days put nearly all the grown at work out of doors by their workplace by day (about 1,200 of Mawas's 1,478 at
  noon); many of a workshop row's people stand in a spread crowd before it.
- Folk's walks join a door's middle to the street by a straight hop (under 25 m next door, and the door's first leg),
  which crosses houses: the crowd takes those round the buildings, so a third of the walks are longer than Folk timed
  them and borrow time from the stays either side (most from the minutes indoors before them).
- People who leave one workplace together walk one way together: those passing within half a metre of another as they
  walk are counted, apart from the stands (never two in one).
