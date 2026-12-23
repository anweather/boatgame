# From the ship to the Evening Door: the second half of the game

**Today there is no second half.** Once she sails there are three or four good evenings of new islands. After that the crew does jobs for coins it cannot spend.
Nobody tells it that there are four more cities, nobody sings, the storm never comes, and of 1,178 crews played in code not one ends.

**It could be eight evenings that lead somewhere.** The song is kept in pieces by the five cities, and the people who sing it come home with you.

![The whole game as one line](ship-to-the-door/line.png)

## The one way I would build

- **Each city knows the tune and has the words of one line.** The first line, which says where to sail, is only in the two farthest. Four cities of the five are enough.
- **In a far city the line is a person.** Somebody sings it on the quay at dusk, and asks to come home with you. They bring the thing they live by: hens, seedlings, a bell, a boat builder's line.
- **At your own fire the village sings what it has, and falls silent where a line is missing.** That is how you know. Nothing is written on the screen.
- **When you have been to the Door and come home to tell them, the swell begins.** Then it is plain what the hens were for.
- **One voyage with everybody aboard,** lamp to lamp in one evening.

The first part is built as plain rules with tests, and is switched off (`SongPieces`, `-song-in-pieces`). The rest is eleven write-ups in
`docs/work/new-tasks/ship-to-the-door/`, in the order to do them.

## One crew's second half (seed 5, two careful players, from the program's logs)

| Evening | As built | The one way |
|---|---|---|
| 1 | She is launched. Two works raised for the village | The shipwright sings a line and names Kes. At Kes, a town on stilts, somebody sings the last line and comes aboard |
| 2 | A signal fire on the headland; a farm; a wreck-strewn shore | Home with the guest. The fire sings two lines and stops. Then out to Topath, the city of lashed hulks |
| 3 | A keep, a temple | The third line, a bell for the ship, and home. Hens on the way. The fire still stops |
| 4 | A windmill, a grave mound | Bound for the farthest city they land on an empty island with an arch in it. They wonder, and sail on |
| 5 | The long house. Two hours with nothing new | Kar, 97 km out, a city in a crater: *Sail to the morning until you see.* They know that arch |
| 6 | A shed. Nearly three hours with nothing new | Home. The song is sung to its end. That night the swell comes in with no wind behind it. In the morning the village is posts |
| 7 | **Nothing new at all** | All 24 and their guests aboard at dusk. Six nights. The sun comes up inside a stone. **The lamp at the Door** |
| 8 to 18 | An island or two of a new kind an evening; the second city in the 17th | *(the new village; one city still unseen)* |
| 19 to 28 | One new kind of place in ten evenings | |

Landing on the Door before knowing what it is was luck: 3 crews in 100 do.

## The numbers

Crews go on from where the last study left them. The first and last columns are all 199 worlds, the others 14 of them (84 crews), where those two give the same picture.

| | As built | Told where the next city is, no more | a. The cities' parts for her | b. A line a city, no guests | c. What a new home needs | d. The singer comes home | **The one way** (a, c, d) |
|---|---|---|---|---|---|---|---|
| ever end | 0% | 0% | 0% | 100% | 0% | 100% | **100%** |
| evenings from the ship to the end | - | - | - | 6 | - | 8 | **8 (5 to 9)** |
| hours | - | - | - | 15.7 | - | 21.8 | **20.5 (14 to 26)** |
| worth playing, the studies' test | 32% | 40% | 41% | 91% | 35% | 83% | **85%** |
| two things of a kind not met before | 13% | 19% | 22% | 67% | 15% | 69% | **73%** |
| evenings without that, of the first ten | 7.5 | 6.2 | 5.7 | 1.8 | 6.9 | 2.1 | **1.8** |
| cities seen, of five | 1.6 | 5.0 | 5.0 | 3.9 | 1.6 | 3.9 | **3.9** |
| km into new water, an evening | 16 | 36 | 37 | 80 | 17 | 67 | **69** |
| calls at home, an evening | 0.7 | 0.5 | 0.5 | 0.2 | 0.6 | 0.8 | **0.8** |

- **The studies' test is too kind to a ship:** any new island passes it. So I added a harder one, two things of a *kind* the crew has never met.
- **Being told of the cities is what shows them. The song is what makes them matter:** told only where they lie, crews see all five and are bored again.
- **The parts (a) and the things (c) do almost nothing alone.** They are worth having as gifts, not as reasons. I would not build them first.
- **Why the singer and not only the line:** without her the crew hardly goes home, one call in five evenings. The storm then takes a village they have half forgotten.
- **A crew that does not care for the song** loses nothing. It plays as today, and its village stands for good.
- **If every city sang the whole song,** the crew would know the way before it had the ship, and the game would be over in 3 evenings with one city seen.

## Its shape

- **When the storm comes.** By what they have done and heard, never by the clock. In the twelfth evening by the clock it ruins the village of 95% of the crews who never
  followed the song, and they have nowhere to go. By my rule it comes in the 6th evening since the ship (4th to 8th), after about 50 jobs.
- **Between the storm and the last voyage:** one night's sleep, about three hours of play. Longer is waiting in ruins. The time to grieve is the hour of signs before it.
- **The last voyage** is 41 km, 2 hours of the ship's own time and six of the game's nights. With the hurry: 25 minutes loading, 17 sailing, 21 for the last dawn and the evening, 17
  landing. **Lamp to lamp 92 minutes (74 to 108);** 997 crews in 1,000 are under two hours. So it is one evening, with room for the first night at its true length.
- **After it:** a new village to raise, the fifth city, nine tenths of the sea, and the old island to go back to for a door post.
- **The whole game:** about 27 hours, ten evenings.
- **The weak spot:** the village is hardly changed when the storm takes it, half a work raised on average. The guests are what will be missed. Each one's coming could also raise a work.

## For you to decide, the most important first

| | I would | Why |
|---|---|---|
| Is the song kept by people who come home with you? | Yes, once the paper play says people care | It is the one thing here that gives the far cities, the village and the storm the same reason |
| The storm only for a crew that has found the way? | Yes | Nobody loses a village for a story they did not follow |
| Verses on five islands (D8, #1628's write-up), or lines in five cities? | Lines in cities | The cities are the best of the sea, and today nothing sends anybody there |
| Is it all right that they may find the Door early? | Yes | Told nothing, eight crews in ten have it in sight and one in ten lands there; and "we know that arch" is the best moment in the whole log |
| May a crew sail with two lines missing? | Yes; the first two say enough | One crew in twelve does. Stopping it would need a rule nobody could see |
| The last voyage hurried or lived? | Its first night and last dawn lived, the middle hurried | At its true length it is two hours of open sea |
| The cities' parts for her: sold or given? | Given, for a guest brought home | Sold, they changed little |

**First, half an hour at a table:** [P17, the silence in the song](../paper/P17-the-silence-in-the-song.md). My crews go because I told them to. Whether *people* want to is the one thing no program can say.

## What was a guess

- **What a crew wants.** Mine break off their jobs for the song after 20 minutes (wandering), an hour (careful) or an hour and a half (greedy). Where I let them finish every job first, a try with 24
  crews, it took 14 evenings and a fifth never ended.
- That coins matter less to a crew that has nothing to buy, and how far each kind of crew cares to sail.
- The times for loading and landing 24 people, and what is "at stake" in the picture: that scale is mine.
- Who lives on an island was worked out only near home and near each city. Far out at sea there is a little more to find than these crews found. Fog is left out.
- The worlds are those of today; the new mix of island sizes, still being finished, will move some cities.

More: [what there is to do once she sails](ship-to-the-door/what-there-is.md); [every count, and how to run it](ship-to-the-door/counts.md).
