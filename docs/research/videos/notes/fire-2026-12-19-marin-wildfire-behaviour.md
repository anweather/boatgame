# Understanding Wildfire Behavior with Mark Brown (Fire Safe Marin)

- **Link:** https://youtu.be/_cez4AX_Gjs
- **Channel:** Fire Safe Marin (4,840 followers). The speaker is Mark Brown, the executive officer of the Marin
  Wildfire Prevention Authority, a working fire chief.
- **Numbers:** 31,394 views, 759 likes (2.4%), 37 comments, 18:24, uploaded 2023-10-06.
- **Why it was picked:** fire had one note (inFAMOUS, on smoke, embers and firelight), and that note and the study
  cover how fire looks. Nothing had been read on how fire *spreads*, which the valley isle's fire simulates and the
  `burning` tag had never compared. This is a science talk from someone who knows the field. It is well received for a
  local authority's channel, and it is the first note from that channel. Rejected: "Fire Behavior 101" (Matt Hinkle,
  205k views), which is about house fires; a PAX talk on systemic fire design (1k views, little liked); Far Cry 2 fire
  clips (no talk, no transcript worth reading); and Nintendo's Breath of the Wild talk (captions off, see the
  inFAMOUS note).
- **Tags:** burning

## What it teaches

- **Three legs, and three ways heat moves (0:28 to 1:58).** Fire needs fuel, heat and oxygen, and goes out when one
  is taken away. Water separates the fuel from the air. A line cut to bare soil takes the fuel away. Heat reaches new
  fuel by touch (a flame on the next grass), by rising hot air (embers going straight up from a campfire), and by
  radiation (warming your hands).
- **Weather, terrain and fuel decide how it behaves (2:00).** Wind brings more air and leans the flames over the fuel
  ahead, so the fire runs that way. Wind also lifts embers and drops them ahead, and it dries the fuel as it dries
  washing on a line (2:27 to 3:14). A dry wind falling off the mountains warms about 3 degrees F every 1,000 ft it
  drops, and arrives hot and dry (3:14 to 3:57).
- **Humidity, and its signs (4:03 to 5:37).** Warmer air holds the same water at a lower relative humidity. Below
  about 30% is the danger. "You can relax a bit when the fog is in the air or the dew is on the ground, because these
  are signs that the relative humidity is high." Cold dry days in winter count too.
- **Aspect (5:40 to 7:09).** Sun-facing slopes dry out and carry grass and light fuel, while shaded slopes carry
  timber. A west slope in the late afternoon, with the onshore wind, is the most dangerous.
- **Slope and the fire's place on it (7:09 to 9:00).** On a slope the flames lean close to the fuel above them, and
  the hot air rises up the slope, so fire runs uphill. A fire at the top has little to run into. One on the middle can
  drop burning logs that roll down and light the foot. One at the foot has the most to run into, and throws embers
  over the ridge. Only a strong downslope wind drives fire downhill.
- **Chimneys (9:08 to 10:00).** Narrow gullies draw heat up "just like your chimney". Fire runs up the same channels
  water would run down. A wind lined up with a canyon makes the fiercest run.
- **Live and dead fuel moisture (10:00 to 15:23).** Grass and brush hold the most water in spring and dry to a
  critical 60% by late summer. Dead fuel is sorted by how fast its water balances the air's: 1-hour fuel (grass, twigs
  under 1/4 in, it "crunches under my feet"), 10-hour fuel (sticks that crack when broken), 100-hour fuel (about 4
  days) and 1000-hour fuel (logs, about 40 days). So grass is ready to burn nearly every day, but the logs hold years
  of drought, and one wet winter doesn't undo it.
- **What to do with it (15:30 to 18:20).** Water sprayed on a house before the fire comes runs off or dries, so
  leave instead. Go downhill and on paved roads, never up fire roads through canyons, "that's where firefighters die".

## Against ours

(Read 2026-12-19 in the research worktree: `ValleyChem/CLAUDE.md`, `ValleyChemistry.cs`, `ValleyCellLook.cs`,
`ValleyChemShown.cs`, the chemistry core's `Cell.cs`, and `Land/CLAUDE.md` "How fire looks".)

- **Level: wind leans the fire and throws embers.** The core adds a downwind bonus to the cell downwind, so the front
  runs longer that way (72 cells east to 49 west in a minute at 4 m/s). Past 4 m/s the wind throws embers that land
  ahead and light their own spots, further and more often as it rises (I36). The flames' and smoke's drawing leans
  with `WindOverLand`. That is the talk's wind, all of it but the wind drying the fuel.
- **Level: fuel by place, and breaks that hold.** The grass is dry, middling or lush by fixed patches (I33), so a fire
  runs ragged through dry patches and stalls on lush ones. Brush, dirt road, sand, stone and water don't carry it the
  same way, which is the talk's "remove the fuel" leg. Water douses it (`Wet`, `DouseAll`).
- **Ahead: no chance in it, and every step counted.** Every catch is the core's counted chance (D23, `DiceSites` 0),
  so the same fire lit the same way burns the same way. A crew can learn it, which the talk's real fire can't offer.
- **Behind: no slope.** The cells carry no height ("the core's fire and water know no slope"), and the core's fire
  reads none, so a fire climbs a hill as slowly as it crosses a flat, and burns down it as fast. The talk's main lesson
  for a person on the ground (fire runs uphill, stay below it, a fire at the foot is the dangerous one) can't be
  learned on our isle. Filed as #1426.
- **Behind: dryness never changes.** Each grass patch's dryness is fixed by the seed for ever. The 5e game's weather
  never acts on the valley, and neither the hour, nor dew, fog or rain changes how readily it catches. The talk's
  grass balances with the air within an hour, and the talk gives readable signs: dew and fog mean safe, a crunch
  underfoot means dry. Those are the warning signs our rules want (D2: every danger has a sign). Filed as #1427,
  beside #1110 (rain wetting the islands' look).
- **Behind, later: aspect, chimneys and rolling logs.** Sun-facing slopes drier, gullies drawing fire up them, and a
  burning log rolling down to light the foot. Each needs the heights of #1426 first, so they are named in it as next
  steps, not filed.
- **Level, nearly: the three ways heat moves.** Our fire spreads by touch (cell to cell) and by thrown embers, but not
  by radiant heat felt at a distance. A fire's heat on the sailor's body (D24) is not modelled here. This is not filed,
  because it belongs to the body's area more than to spreading.
- **Not for us: the homeowner's advice** (fire-smart gardening, evacuation, red-flag alerts). It is the talk's
  purpose, not a mechanism, and an alert would be a screen message where our rules want a sign in the world.

## Experiments

- #1426: would a fire on the valley isle that runs uphill faster than down (about twice as fast up a 10-degree slope)
  make a hillside fire something a crew reads and keeps below?
- #1427: would the valley's grass catch by the hour and the weather (dew-wet at dawn and in fog, driest in the late
  afternoon, soaked by rain), with dew shine and a dry crunch underfoot as its signs, make when to light or cross a
  meadow a choice?
