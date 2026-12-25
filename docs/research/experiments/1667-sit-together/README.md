# #1667: everybody sits, and time runs by

Behind `-sit-together`, off; on `-all-new`'s list. Nobody has seen it in Unity yet; two friends were played on the walking page.

![Two friends at the fire inside the Evening Door: one is asked, the other sees it; then the evening comes by itself](two-at-a-fire.jpg)

## How it is

- **Sitting still asks.** Five seconds with the look still, or lying back, and one has asked for time to pass; whoever looks about has
  not, however long they sit. A look round in the first three seconds takes it back, and the next try waits twice as long. Once it
  runs one may look where one likes. No other button.
- **Who has not sat is asked**, once for each time a friend sits: one line at the foot, eight seconds, in the colour of the friend's
  cloth, with the key that answers it (C, a pad's east button; a tap on the page). Never twice in a minute; it waits while they are in
  the water, on a ladder, down, or hold a line in a strong wind. The friend who sits sees who is still up and that they were asked.
- **Everybody sits: it runs**, wherever each one is.

| Where they are | What runs | How fast |
|---|---|---|
| nobody's boat is under way (ashore, tied up, at anchor, run up on the sand) | the world's time: light, weather, village, fires; the sea keeps its pace | 4 times after 3 s, 8 after half a minute; 30 with everybody in a bed of the home village |
| a boat of theirs is under way, whoever waits ashore | the whole game | 8 times on open sea, 4 near land or a boat; with a friend ashore 8 until land is 1 km off |

- **It stops** when somebody gets up, joins, raises a hand near by or a sail comes within 200 m of one ashore; at land 1 km ahead (once: sit down
  again and it goes on at 4 times until 250 m or so); for a storm coming where any of them sits, a gust, a strike, a list, water, something
  breaking, ice, a whirlpool, a rogue wave, a boat close; for a dragging anchor within 1 km; for a hunting pack; for a game's round;
  ashore, on the moment of dawn and dusk. At sea dawn and dusk pass, as the user asked before.
- **One place decides.** Each machine tells of its own sitter and of the boats it runs, since only that machine feels its boat strike or
  fill; the host takes them together and moves the one clock all follow. Somebody who joins comes into that hour. A host who leaves ends the
  session, and each keeps the hour they were at.

## The thousand partings again (`partings.txt`)

`dotnet run -c Release --project core/Experiments/E1662 -- <folder> 100 sits`, 50 s. The friend ashore first rubs a fire alight (150 s) and
only then sits; the landfall costs the 12.5 s it takes to get up, sit and run again. The middle case, minutes:

| | Raft, day | Raft, night | Raft, fog | Ship, day | Ship, night | Ship, fog |
|---|---|---|---|---|---|---|
| as it is | 36.8 | 35.6 | 36.9 | 17.0 | 17.2 | 17.1 |
| they turn back and look first | 13.0 | 12.9 | 12.0 | **8.3** | **8.3** | **8.1** |
| they sail straight there | 10.5 | 10.5 | 10.5 | 6.8 | 6.8 | 7.1 |
| straight, but nobody sits again after the landfall | 15.4 | 15.4 | 15.4 | 7.7 | 7.7 | 8.0 |

So about 12 by raft holds; **under 8 by ship holds only if they do not turn back to look in the water first.** The fire on the beach
(`-beach-fire`) is still rules only, so today the friend ashore just sits on the sand.

## Is there somewhere to sit?

The bare ground, any deck, a quay's edge and a stair always do. Things that ask to be sat on:

| Place | To sit on | The furthest home from a seat | |
|---|---|---|---|
| Home, as made | 18, 19 to lie on | 0 m | the logs and the bench worked; the other bench, the hammocks and the mats now do |
| The near isle's village | 20, 15 to lie on | 23 m | **none worked before**; now all |
| The ordinary islands' homes, eleven tried | 2 (the cliff's) to 61 | 1 to 30 m (the cone's) | **none worked before**; now all |
| The cay one wakes on | the fallen palm, 3, looking at the ring of the old fire | | **none before** |
| The towns | 10 (the fjord town) to 202 | not measured here | worked already, one town at a time: `docs/design/studies/town-hands/` |
| The ship, the raft | the deck, the raft's edges | | no bench or stool aboard is one to take: **lacks** |
| The wild shores, the strange islands | the ground | | driftwood logs are not to be sat on: **lacks** |

The fjord town (10) and the rookery (25) have few for their size. A bench a villager sits on can still be taken by a player.

## What the page showed

`node tools/walk-code/serve.mjs evening-door --two`, two tabs; `node tools/walk-page/sitting.mjs <folder> --out <a made page>` films it.

- It works between two pages, and their evenings stayed within half a second of each other, at 4 and at 8 times.
- At 4 times one hardly sees it run in ten seconds; at 8 people come and sit, the lamps are lit and the stars come out in half a minute.
  That is why it deepens. Drawn at a few pictures a second here, so how walking people look at 8 times is not judged.
- The friend asked while walking has to let go of the walk key; it is ignored for a second after the answer.

## For whoever has Unity, two players first

1. `-sit-together`, both at home's fire. One sits: does the other's line come after five seconds, in the right colour, and go? Answer with C, walking.
2. Both seated: does the light walk, do the people hurry without looking broken? One gets up: it must stop at once on both.
3. **Parted: the guest sails the raft, the host sits on the beach.** The host's machine does not run that raft. Does she run at 8 times, stop at
   land a kilometre off, and stop when she touches?
4. One sits in a rowed boat in a strong wind with a hand on the sheet: nothing may be asked until it is let go.
5. The guest leaves in the middle, joins again: same hour on both.
6. With nothing switched on, `node tools/make/net.mjs <folder> 90 local hurry` and `... sleep` as before: `Hurrying` was taken apart for this.

## What is not done

- Friends have no names in the game: with `-people` the line says what they are ("Fisher"), without it "Your friend", in their colour.
- "Somebody comes" is a sail or a friend's raised hand; a villager who walks up and speaks does not stop it.
- What stopped it is told only for a friend. Land, weather or a strike are left to be seen.
