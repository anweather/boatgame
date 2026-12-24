# Ordinary storms over home (#1706)

Every few evenings one of the fronts the weather already sends brings an ordinary storm over the home waters, so that a crew knows the gong, the shutters, the hauled boats and the banded sail before the
great one comes. Behind `-storms-at-home`, off, on the list `-all-new` turns on. **No Unity has run it**: compiled as Unity compiles, proved in the core, pictured by the kit bench.

[three-hours.mp4](three-hours.mp4): 18 seconds of the hour before, the hour in it and the morning after.

## How often

Twenty worlds, twenty evenings of three hours each (`dotnet run -c Release --project core/Experiments/E1706 count 1 20 20`):

| | |
|---|---|
| storms a world | 6 to 10, 7.6 on the mean: one in 2.6 evenings |
| the first | 89 minutes in at the soonest, 189 in the middle world; in the first evening in 10 worlds, by the second in 17, by the third in 19, and in one world the fifth (769 min) |
| between two | 337 minutes at least, 423 in the middle, 1,038 at most |
| over the village | 6.0 to 8.0 minutes |

Which front is no roll: read from the world's start, each front deep enough is taken unless the last storm was under five and a half hours of play before. It breaks in the evening nearest its front's own hour, so the
gong goes in the morning, the wind comes at dusk and the boats go back at first light. The minutes are the world's own clock: a crew that sits or sleeps time away meets its first sooner by its own watch.

## Its signs, in minutes before the first gust

Wisps 20 (a day of the game), a milky veil 17.5, a swell 15, the birds in 12, the gong and the sail over the tree 10, a grey veil 10, the wall of cloud 7, the sail down 1.5.

## What tells the great one apart

| | an ordinary one | the great one |
|---|---|---|
| the first sign | high wisps, the sea flat | a long swell under an open sky, no cloud |
| how long before | a day | three days |
| the birds | come in to land | go out and do not come home |
| when it strikes | at dusk | in the afternoon |
| its wind | level 3.5 to 4 | past 5, with a still eye and a second wall |

Whoever knows six ordinary ones has learnt "wisps, then swell". Swell first, and nothing in the sky, is the wrong way round. From the day the great one begins no ordinary storm comes any more, and one already on
its way passes and is mended first.

## At sea off home

By the boats' measured speeds in the weather they meet, eight worlds (`... E1706 sea 1 8`). In from how far, in nine worlds of ten and in the middle one:

| turning for home at | raft | canoe | ship |
|---|---|---|---|
| the wisps, 20 min | 1.75, 2.0 km | 1.75, 2.0 | 2.5, 3.5 |
| the swell, 15 min | 1.25, 1.75 | 1.25, 1.5 | 1.75, 2.5 |
| the sail over the tree, 9.6 min | 0.75, 1.0 | 0.75, 1.0 | 1.25, 1.75 |

- **Run** across its way from 2 km out: begun at the wisps the raft goes clear in 6 worlds of 8, at the sail in 3; the ship in 8 and 6.
- **Behind the near isle:** the storm passes it 4 to 7 km aside in all eight, and in its lee the swell is 0.2 to 0.3 m where it is 1.1 to 1.3 off home. In two of the eight another, common storm stood over the isle in the same half hour.

## What it costs

At the storm's height the sea reaches 0.95 m up the sand. Fish left lower are gone; anything else is laid on dry sand along the same shore. What is higher, hung, held or aboard stays. Kal and Sukir say so while there
is time. The raft and a sail left up have no rule here: they meet the wind and the sea as they do in any storm (the raft pulled up is #1705's).

## Where to sit it out

The sail house, open to the crew, its lamps lit: Ratasen, Sano and Kas sit there. Everybody else is at home behind barred doors, but Niloth, who holds a lamp at the dock while a boat is out.

## What somebody told nothing saw in the film

"Warning, pack up, sit out the storm, morning after"; the people "calm, mildly busy, nobody afraid"; the sail house "the clearest invitation"; at the end "nothing serious" lost: "we came through it; tidy up".
They found a fault, mended: Niloth's lamp went out whenever Niloth shaded the eyes. Not mended, older than this: from the path below it **the storm sail reads as a broken grey block in the sky**, not a sail; the trees do
not bend; the packing up is hardly seen in this film.

## Making the film again

`BENCH_COMPANY=1 BENCH_PEOPLE=$PWD/unity/Assets/Boat/People/Whole node docs/design/studies/1706-storms-at-home/film.mjs <folder> 8 640x360`: about half an hour on four cores beside other work.
