# The song is kept by people: the second half of the story, in play

What [the second half of the game](ship-to-the-door.md) would build, built: behind `-song-in-pieces`, a part of `-all-new`, and taken out by one line if the user says no.

**Since it was joined to the rest (2026-12-23, the curator's answer):** the village has the line about the sail from the first evening, sings it and
stops at the next, half a minute in all, so the silence is there before the ship is. The pictures below with three silences are from before that.

## The nine who might come

Each kind of city has one person who has a line of the old song. A world has five cities, so four of these nine come home, or fewer. The words wait for the user, as every city's voice did.

| Who | Lives by | Brings | Asks | Why they come | First words at your fire |
|---|---|---|---|---|---|
| **Hanoth**, the lashed ships | keeps a deck garden | six laying hens in a basket | I have the end of that, and never anybody to sing it at. Is there room, and for six hens? | They took next door for planks, and I'd talked to that wall thirty years. | It keeps still, all this, and nobody's tied it. |
| **Pikal**, the city of fire | a bell founder | a bell as heavy as she is | My mother had that line. I will work. | My aunt will have the foundry. She will not have this. | It is a small fire. It will do. |
| **Olan**, the city on the giant | a weed grower | a tray of seedlings | Does nobody here want to go anywhere? Is there room for a tray? | Did you ever plant a thing, and have the ground turn over? | Does it never move? Not even at night? |
| **Keth**, the city of birds | a boat builder | a boat builder's moulds and line | Moulds, line, me. Room? | Gulls. Can't hear a plank here. | Quiet. Don't hate it. |
| **Liluk**, the city on stilts | a hive climber | a hive of bees, asleep | Room for me, room for them? They're asleep, they're nearly asleep. | One sister got the ladder, one sister got the house. I got them. | One lamp each, here. At home the water had one too. |
| **Nonek**, the white salt city | a pan-raker | a cask of salt | One man, one cask. I paced your deck, and there is room. | Two hundred pans, and I have raked each one. I would like a two hundred and first. | Twenty-four of you. Twenty-five. |
| **Maren**, the chalk city | a weaver | a loom's reed, wrapped in wool | I could stand to see another hill. I'd not be much trouble. | I'm sat down now. It'd be a pity to get up. | That's not a bad fire. |
| **Ferel**, the town in the caps | a pool-netter | a net with very small eyes | I'd thought of going somewhere, if somebody was. You're somebody, in a way. | There was a pool I learned on, and there's a cap over it now. Nobody's mentioned it. | You just light it, then. Out in the open. |
| **Suna**, the bone city | a lamp-bearer | a pot with a fire in it | Room, so. For one, and a small fire. | Forty lamps in the hall, counted. This one was always over. | Your fire, so. Mine is the elder. |

Why they come is never the storm: nobody knows of it. Nobody says what the thing will be for.

## Who names what, in world 5

Whoever has sung a line says where the next is, from where they are standing when they say it: on the quay, on the deck, or at home once they have sung at your fire. The bearing is by the sun and
the days are the ship's own; both are held to the map in twenty worlds. Nothing is written or marked on the chart.

- Maren's shipwright, at Sagorith: *They've a line of that at Kes. I'd not call it singing.* Then: *Kes lies into the sunrise. Eight days by ship, in fair weather.*
- Liluk, on the quay at Kes: *We sing it here, they sing it in Kar.* Then: *Kar, left of the sunrise. Thirteen days by ship, thirteen days by ship.*
- Liluk again, at your fire that night, names Topath: from home it is the nearer of the two.
- With the whole song known nobody names a city.

## Seen, without the game running

Made from the game's own rules, bodies and village by the kit bench (`song-kept-by-people/views.json`; `BENCH_SONG`), not in the
running game. Heard: `docs/research/sound/song-kept-by-people/`, the three evenings at the fire.

| The first evening: a line nobody has | The eldest looks up at the crew |
|---|---|
| ![](song-kept-by-people/1-silence.jpg) | ![](song-kept-by-people/2-the-eldest-looks-up.jpg) |
| **The line they do have** | **Later: three guests among them** |
| ![](song-kept-by-people/3-the-line-they-know.jpg) | ![](song-kept-by-people/4-the-guests-at-the-fire.jpg) |
| **Hanoth's hens** | **Liluk's bees** |
| ![](song-kept-by-people/5-hanoths-hens.jpg) | ![](song-kept-by-people/6-liluks-bees.jpg) |
| **Pikal's bell, on the dock** | |
| ![](song-kept-by-people/7-pikals-bell.jpg) | |

The pictures found two faults the tests had not: the bell stood on the sea's bed under the dock, and the hens nested by the loom
inside the sail house. Both are mended and tested.

## What is in play, and what is only a rule

In play behind the switch: the singer on the quay, their bundle, the crossing with them aboard, the next city named, the fire with its
silences, their life in the village, the save, and the hour the storm is given to the weather. Only a rule with tests: the last voyage
(`LastVoyage`, about 72 minutes from lamp to lamp over 40 worlds, 70 to 73), and the ruin of the village with the guests counted. How the
storm looks is another's work.

## To see it in Unity (nobody has yet)

1. `-all-new -start-hour 18.4` for one line and one silence, or `-all-new -song-in-pieces 4 -start-hour 18.4`, a new game, and stand by the village's fire. Within a minute or two the log says
   `SONG` and they sing: with `4`, two silences, the sail's line and the last, about a minute. Old Neth looks at you in each silence. Walk away and it
   breaks off.
2. The same with `34`, then `1234`: fewer silences, then none. By day look for the hens, the hive, the bell and the rest.
3. The log's line `SONG the five cities` names this world's kinds. Start again with `-song-in-pieces -town <a landing of one of them>
   -town-start -start-hour 17.3` (`stilt-quarter`, `hulk-landing`, `cone-landing`, `giant-landing`, `chalk-quarter` and so on). Follow
   the singing to the quay, hear a line through, carry the bundle aboard, sail home.
4. With a second player joined, at the fire and on the quay: the same words, the same bowed heads, at the same moment.
5. Save and load with the bundle ashore, in a hand, aboard, and in the middle of the song.
6. With no `-song-in-pieces`: no `SONG` in the log, and the village as it was.
