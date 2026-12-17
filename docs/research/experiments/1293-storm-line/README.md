# #1293: a cold front carrying a broken line of storms

**The question:** would a cold front bring a broken line of storms (storm discs 10 to 20 km apart along it, lit gaps
between) that a crew can see along the horizon and steer for a gap, where now the front's towers never rain and each
storm comes on its own schedule? And what would it mean for how much of a crew's day storms take, and how they bunch,
against today's; and what would dropping the storms on their own schedule mean?

**Verdict: the look, take it; the line as the storms' only source, don't.** By day in fair air the line reads at
once: from 20 km two or three tall towers stand along the horizon with their rain shafts under them and bright sky
between, and a crew can point at the gap and say how wide (7 km across, 19 degrees of the horizon, at the median).
From 40 km it is a row of pale, hazy towers; from 10 km the rain curtains and the lit gap fill the view. Steering for
the gap works: of the times the line was coming straight at a place, a crew that starts across it at 3 m/s when it is
20 km off is clear of the rain 94% of the time, from 10 km off only 43%. But the fronts are too rare to carry the
storms: a cold front with storms on it passes a place about once every 4 hours of play, so the line's rain covers
0.3% of the time over the open sea, against 7.4% from today's storms. With the line added on top of today's storms the
numbers hardly move (7.6%), and a line among 20 other storms in a 120 km square is not seen as a line. Under the warm
sector's grey deck, the line barely shows at all.

So the line is worth having as a kind of storm of its own, but the storms on their own schedule must stay for most of
the rain, thinned where a line passes so the line stands out. See "What the real task would be".

## What was built

Behind a switch, the default unchanged (with the switch off `WeatherCells.Systems.line` is null, and every path is
the one it was):

- `unity/Assets/Boat/Scripts/Sky/StormLine.cs`. `-storm-line` turns it on; `-storm-line-only` also drops the storms on
  their own schedule (`Storms.Gather` and `Storms.Raising` skip every site's storms, and the afternoon storms go).
  - **Lay:** for each low, as `WeatherCells.AddLow` adds it, storm discs along its cold front: the first 4 km plus
    half a spacing out from the low, then every 10 to 20 km (`LeastApart`, `MostApart`, from the seed by the low's slot
    and life), 1.5 km ahead of the front's line on its own bend and wobble (`Ahead`), up to 10 km short of the front's
    end; one place in five left empty (`Missed`), so a gap is sometimes two spacings wide.
  - **Size by strength:** a disc's size is the low's depth times 0.6 to 1.1 from the seed, and smaller toward the
    front's far, newer end (0.6 of it there, `NewEnd`): a deep low's line carries middling and great storms, a
    filling low's showers. Its rain comes on as the low deepens past 0.2 and is full by 0.45; its towers from 0.1.
  - **Ride the front:** the discs move with the low (20 m/s the steering way, so about 16 m/s across the front).
  - **The lit gaps:** the front's low band of cloud (the one `WeatherCells.At` draws today, humidity 0.92 and low tops
    on 2.5 km either side of the front) is drawn by the line instead, at full strength within 4 km of a disc's edge and
    at 0.3 of it between, so the gaps stand clear.
  - The discs are W30's: `Storms.AddDisc` draws them (rain, dark base, towers by size) and `Storms.SpreadOf` a great
    one's deck and anvil; `Storms.Add`, `StormAt` and so the felt weather, the wind's storm share and the calms' and
    fogs' "a storm is near" read them; `Lightning` flashes them by size. Their rain keeps out of the home waters and the
    home lane (`Settle`), as the storms' does.
  - Not done: the swell from a line's storms (`Storms.Raising` reads only the sites), `WeatherAhead`'s signs for them
    (the warm front's cirrus and veils come before every cold front already), the mast's lightning.
- `ViewList`, `ViewTaker`: a view's weather `line=<km>@<bearing>[:<strength>]` holds a line that far off, coming
  from that bearing (`StormLine.Hold`, the seed's own spacings and sizes, strength 0.9); `linegap=1` slides it so the
  eye faces its nearest gap's middle; `linebare=1` draws the front's band alone, as a cold front looks today.
- `core/Experiments/E1293`: the numbers and the maps (`dotnet run -c Release --project core/Experiments/E1293 --
  docs/research/experiments/1293-storm-line 60`).
- `tools/views/sky/e1293-storm-line-views.txt` (held) and `e1293-storm-line-seed-views.txt` (the seed's own weather).

## What was measured

All from seed 1: 16 places over the open sea 25 and 50 km round home, 60 days of the pace (20 hours of play each),
sampled every 20 s; a place is under rain when the storm there is 0.5 or more (`numbers.md`).

| | under rain | minutes of a 20-minute day | of it from the line | rain spells an hour | a spell, median | longest clear spell | median clear spell | most storms in an hour |
|---|---|---|---|---|---|---|---|---|
| today | 7.4% | 1.5 | none | 0.50 | 7.3 min | 5.7 h | 45 min | 3 |
| the line on top | 7.6% | 1.5 | 4% | 0.54 | 6.7 min | 5.7 h | 42 min | 4 |
| the line only | 0.3% | 0.1 | all | 0.04 | 3.7 min | 17.9 h | 6.8 h | 1 |

- **How much of a crew's day:** the line adds a fiftieth to it (7.4 to 7.6%). Alone it would take about 4 seconds of
  a 20-minute day.
- **How they bunch:** on top, a front with its line now and then brings a fourth storm into an hour (3 at most today),
  and the median clear spell shortens by 3 minutes. Alone, rain comes about once a day of play at a place, in short
  spells (the line crosses a place at 16 m/s, so 4 minutes under a disc), with up to 18 hours of play between.

**A line seen coming:** 208 times a front with storms on it came at one of the places, judged as it stood 40, 20 and
10 km off. "In a disc's way": the place lay on a disc's path; "clear by steering": a crew going across the line at
3 m/s from then until it arrives gets 500 m clear of every disc's rain; "round an end": the place lay beyond the
line's outer discs, so nothing was in its way.

| seen from | times | arrives in | in a disc's way | of those, clear by steering | a gap's width | its angle | round an end |
|---|---|---|---|---|---|---|---|
| 40 km | 75 | 41 min | 24% | 100% | 7.9 km | 11 deg | 67% |
| 20 km | 70 | 21 min | 23% | 94% | 6.8 km | 19 deg | 73% |
| 10 km | 63 | 10 min | 37% | 43% | 7.7 km | 42 deg | 65% |

No gap was under 3 degrees seen from its distance.

**Pictures** (`unity/Builds/pictures/E1293/`, from the build, 1280x720, 60 degrees; the sheet is `sheet.jpg` here):

- Held, at 14 h in fair weather, the line coming from the north, beside the front as it is today: today's front is a
  long low roll of cloud on the horizon, unbroken, with no rain. The line from 40 km: three pale towers in the haze, a
  gap between each. From 20 km: two great towers with dark bases and grey rain shafts, the horizon bright between them;
  the gap is the obvious place to aim. From 10 km: the rain curtains either side, the gap's sea and sky lit. From
  inside the gap: the towers' dark bases overhang on either hand, their rain falling a few km off, blue sky ahead.
- Held under a warm-sector deck (humidity 0.8, overcast 0.5, stratus 0.5): the line is a darker grey smear on a grey
  horizon from 20 km and gone from 40 km. Behind a real cold front the air clears, which a held view cannot draw (one
  sky for the whole view), so this is the worst case.
- The seed's own weather (25 km east of home, the line coming from the south-south-east, `fog=0`): the place is
  under the warm sector's grey deck all the while. Today a long pale roll stands on the horizon; with the line a
  darker smear and one rain shaft show in it at 20 km, and at 10 km the whole sky is grey. In the seed's weather,
  where this front came, a crew would not pick a gap from 20 km.
- Maps (`map-20km.png`, `map-arrives.png`): a 120 km square at one moment, today's storms blue, the line's orange.
  Today there are about 20 storms raining in the square at once; the line's three sit among them.

## Rounds

1. The discs sized 0.45 to 1 times the low's depth: from the seed's weather, the line was three showers 3 to 4 km
   across, a line of puffs, not storms. Now 0.6 to 1.1, so a deep low's line is middling and great storms.
2. Under a warm-sector deck the towers are hidden. Thinning the warm sector's own deck over the 18 km ahead of a
   line was tried: it changed nothing seen, since the grey there comes as much from the low's own cloud round it and
   the background damp. Taken out again; a real task would have to clear the air ahead of a line on purpose.

## Dropping the storms on their own schedule

If only fronts brought storms, as the line only does:

- Rain over the open sea would fall from 7.4% of the time to 0.3%. A crossing of an hour or two would almost never
  meet a storm; the storms' many uses would go with them: the one watched storm in sight of home (B132), the stormy
  seas (a region a storm is overhead 80% of the time), the afternoon storms by heat (W23), the storm skip point, the
  storms' swell (B115), the storm-dodge experiment's answer (#1143), and every kept number and test that counts them
  (`StormTests`, `StormSightTests`, `GreatStormTests`, `StormDiscTests`, the scripted run's storm scenes).
- To keep today's rain from lines alone the fronts would have to come about 25 times as often, or each line be a
  wide band of rain and not a broken line; either loses what makes the line readable.
- The fronts' signs would then be the storms' only signs: the warm front's cirrus, veils and rain sheet come before
  each cold front, so a storm would never come without its warning, which is better than today, where a storm's own
  signs come along its track for about 15 minutes.

So: keep the storms on their own schedule, and add the line.

## What the real task would be (take the look)

- `StormLine` on by default, its line drawn as here, and the storms on their own schedule thinned within about 15 km
  ahead and behind a front's line (by the line's own strength), so the line reads as a line and the day's rain stays
  about as it is.
- The line's storms in `Storms.Raising` (their swell), `WeatherAhead` (a line coming), the mast's lightning.
- Rest the line's sizes and spacings on a picture round from the seed's own weather at several seeds, and a play:
  can a crew in the raft steer through a gap from 20 km and stay dry (the numbers say 94%)?
- Re-record the kept numbers it moves, in their own commit.
