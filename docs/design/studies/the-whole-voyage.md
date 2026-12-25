# The whole voyage, played once by the game's own rules

**The story can be played from its first morning to its last lamp.** A pair needs some 26 hours of play, a slow one 33 to 38. The ship floats about halfway.
Before this it could not be: no crew would ever have got its ship. Six things stood in the way, and they are mended.

Nobody has played it by hand yet. A program did, in plain C#, by the same rules the game runs: `core/Islands/Voyage/`. It sails, fishes, carries, pays, waits
for dusk and sleeps in the time those things take. It cannot say whether an hour is fun, only what there was to do in it.

- **Who played:** a pair and one alone, each at an ordinary and at a slow pace, on worlds 1 to 4. Sixteen voyages, none with a fault (24 December 2026, on the
  line where the story and the round are one, `stack/1224-story`, with everything new on).
- **What each did besides:** saved and loaded at every border between chapters and once inside each, and had a friend join late in each.
- **Play one yourself:** `dotnet run --project core/Islands -c Release -- voyage <world> <players> [slow]`, or `voyage <world> four`. It prints every minute.
- **Its test:** `core/Tests.Integration.Islands/TheWholeVoyageTests.cs`. The pair on world 1 runs with the quick tests, all sixteen with the long ones.

## The chapters and their hours

Hours of play, the least and the most of the four worlds.

| Chapter | A pair | Alone | A slow pair | Slow and alone |
|---|---|---|---|---|
| The morning on the beach | 0.3 | 0.4 | 0.5 | 0.6 |
| The village and its asks | 1.7 to 2.0 | 2.0 to 2.3 | 2.8 to 3.2 | 2.9 to 3.6 |
| A shore somebody knows | 3.8 to 4.7 | 4.4 to 5.2 | 4.0 to 4.6 | 4.0 to 4.8 |
| The ship on the slip | 5.8 to 7.4 | 5.9 to 7.6 | 6.5 to 13.7 | 8.8 to 11.4 |
| The song in pieces | 6.4 to 8.3 | 6.4 to 8.3 | 8.7 to 11.0 | 9.2 to 11.4 |
| The Evening Door | 1.1 to 1.5 | 1.1 to 1.6 | 1.5 to 1.8 | 1.6 to 2.6 |
| The great storm | 0.9 to 1.5 | 0.8 to 1.3 | 0.9 to 1.3 | 0.9 to 1.3 |
| Everybody aboard | 0.5 to 0.6 | 0.5 | 0.6 | 0.6 to 0.7 |
| They land | 0.2 to 0.3 | 0.2 to 0.5 | 0.3 to 0.4 | 0.2 to 0.4 |
| The new home | 2.6 to 2.9 | 2.9 to 3.2 | 3.8 to 4.1 | 4.3 to 4.6 |
| The ship floats at | 12.5 to 14.2 | 13.2 to 14.7 | 14.2 to 21.4 | 16.3 to 20.1 |
| Everybody ashore at | 23.7 to 24.0 | 23.9 to 24.8 | 29.2 to 33.6 | 30.9 to 35.0 |
| **The last lamp at** | 26.4 to 26.5 | 26.9 to 27.9 | 33.3 to 37.6 | 35.2 to 39.3 |

## The round's own rules, lived with

The program was written before these. It knows them now, and none stood in the story's way.

| New | What the crew does |
|---|---|
| Ordinary storms, over home too | Rides out 22 to 44 of them at sea in a voyage; sat one out at home in two voyages of sixteen. The great one is given after any that is on its way |
| Time runs by when everybody sits | Every wait and every night goes by the game's own pace (`SitTogether`), and stops for a storm's signs |
| The slow sun | Dusk and dawn are when it says they are |
| A raft left half in the water floats off | Heaves her up at every strange shore and takes her down again |
| No arrow out of sight of known land | Meets it on 0 to 2 passages a voyage, all by ship (a raft has no chart), steers by the sun and looks a while for the island |
| What is dry on a raft burns | Never carries a flame aboard one: torches are made and handed over at home |

## What one sees and hears first in each

| Chapter | First seen | First heard | What the crew does |
|---|---|---|---|
| The morning on the beach | The sand of a small cay, a wreck in the shallows, soon a thin smoke over the next island | The surf | Builds the raft from what washed up and sails to the smoke |
| The village and its asks | The dock and the people on it | *A torch to weed by* | Fetches resin, flax and fish for coins; buys the rack and the shelter |
| A shore somebody knows | Something half way: gulls over a shoal, a mast out of the water, an empty canoe | *Straight at where the sun stands at noon. You will see a cloud that has caught on something.* | Sails to the shores people tell of, sits at their views, comes home for coins |
| The ship on the slip | The wright's bench and her five tallies | *They build ships at Rik. Sail right of the sunset.* | Earns each of five pieces, carries the coins to the city, sees her grow |
| The song in pieces | A singer on a quay at dusk | *Go in with the evening, and be home.* Then the home fire, which stops where a line is missing | Sails to four more cities; three singers come home to live |
| The Evening Door | A stone with a hole in it, standing up out of the sea | The song sung to its end the evening before | Sails into the sunrise and back to tell them |
| The great storm | A long swell from one side, with no wind behind it | The surf louder than the wind | Hauls the canoes up and climbs the hill with everybody; houses go one by one |
| Everybody aboard | The whole village coming down to the beach | One singing at the rail, others humming | Asks each family aboard and sails ten days and nights |
| They land | All of them on the sand under the arch | The first fire catching | Carries the fire ashore, then the old one, then the rest |
| The new home | A stack of timber, and posts beside it | A bell, once, with the last lamp | Fetches timber three times and sees each time what has risen |

The last picture is eight homes with a lamp each, one lamp at the landing, and the fire.

## The three dullest stretches

They are all long sails over water already crossed. Something can be chosen in each (another course, a line out), but nothing new is met.

1. **The raft's way home after paying the wright.** 26 to 66 minutes, two or three times before the ship floats. It is the worst: the raft is slow and the
   sea between is known by then.
2. **The way home with a singer aboard.** 25 to 72 minutes. The singer sits there and says one thing. This is the easiest to mend: they could sing their line at dusk, or ask what things are.
3. **The timber for the new home.** 26 to 54 minutes a way, up to three times, at the very end when the story is already told. Two trips might be enough.

Nothing to do at all is rare. The longest is 8 minutes under a shelter in a storm in the third chapter, then 3 to 4 waiting for dusk on a quay.
The test allows twenty.

**One thing gets dull that is not a stretch:** three of every four things a villager asks from their own hand is a torch. The board asks for the
nuts, the fish, the flax and the resin, and a person never asks for what the board asks for, so torches are what is left. It is left as it was made; more kinds of thing to ask for would mend it.

## What stood in the way, and what was done

| Found | Mended so |
|---|---|
| No crew ever got a ship: the yard wants to know you, and nobody in play told it you were known | Home's good word counts at the yard |
| The coins ran out at about 865 of the 1,100 she costs | A trade ship brings coins home from the city (it does so whether or not the crew works: home has 900 at the start and some 4,600 after sixty days, and the city as much less) |
| Nobody said where ships are built | After two jobs somebody says which city, and the way by the sun |
| Some villagers' lines could never be said, for nothing told them the ship was begun or the Door found | They are told |
| The singers who had moved in were nowhere, or a third of a kilometre off, when the storm came | They shelter with the others, and go down with them |
| The village jumped from the hill to the beach in one moment | They walk down |
| People leapt some metres as they set off up the hill | They go from where they stand, one household behind the other |
| The board went on asking in a village that was gone, and asked nowhere at the new one | It is still from the storm on, and hangs again at the new home |

**Left as it is:** in world 2 the way up home's hill has one step of 3.7 metres, which people climb in about a second. It wants a look in the game.

## What the program does not know

- Its sailing is a fair one by the raft's and the ship's speeds. A new player who sails badly takes longer than the slow crew.
- It never wanders. Hours spent on the reef, at the games or in a city are all on top.
- It does not see: a thing in the wrong place on the screen, or hidden, it cannot tell. The list for that is `docs/work/in-play-list.md`.
