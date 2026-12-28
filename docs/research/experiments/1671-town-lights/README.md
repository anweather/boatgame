# #1671: is a town known by its lights?

**Verdict: today no, with a night of its own yes, out to 8 km in clear air. Worth a task.** Today a sum that knows each
kind of town picks the right one of nine 20 to 31% of the time in clear, calm air (a guess is 11%). With each town lit as
its own guide says, it is right 98 to 100% of the time there, and no two kinds are alike.

Colour does most of it. Without colour the sum picks one of four 35% of the time from 8 km (a guess is 25%) and 45 to
55% from nearer. A player who does not see the colours apart has only the pattern and the movement, and those are not
enough far off.

All of it is off in the game, behind `-town-nights`. The shader's new lines have **not been compiled or seen in Unity**.

## 1. Today

| from | what is drawn |
|---|---|
| 12 km, whole at 10 | `CitySkyline`'s points by `FarLights.shader`: the lamps of the main roads, the inn's and the smoky works' fires, and a point a 16 m square of homes. 40 to 303 a town, one draw |
| the far shape's hand-over to the island, a little over 2 km | `CityLamps`: the same posts as points where they stand, and a point a lit building (`CityWindowsShown`) |
| 500 to 300 m | the points fade into real flames and window panes |
| 45 m | the four nearest posts are real lights |

- All nine towns have one look: three oranges. A lamp's middle is drawn at three times its colour, and the tone curve
  turns that white, so even the orange is mostly lost.
- Lamps stand only along the main roads, so the rings, the dikes, the girths, the galleries and the bridges are dark.
- The curve of the world hides the lowest 1 m from 5 km, 7 m from 8 km and 13 m from 10 km. A low town needs a high light.

## 2. The nine nights

Each is a few rows of data (`CityNights.Own`). A row says which part of the town's plan is lit, how far apart, how high, in
what colour, how it moves and when it goes out. The guide's line is its "By night".

| town | its lights | the one that is nowhere else, never out | mine, not the guide's |
|---|---|---|---|
| chalk | pale lamps up the one street and across it; the wool hall's windows till 11 | the shipyard's shed, broad and low by the water | the shed burns all night; the guide says late |
| cone | a ring of red torches a terrace, out from the bottom up | the fire on the top, never still | |
| salt | an amber grid along the dikes | the boilers' fires, low and red, slowly swelling | the swelling |
| bone | a thread of small gold lamps down the spine | the rib hall, one long lantern | |
| giant | blue-white pearls in curved bands, swinging | the brow house's pearl, as slow as the giant's breath (25 s) | the breathing pearl |
| stilts | honey-gold candles, every one doubled in calm water | the tide temple's, doubled | |
| caps | moss green all over; warm lanterns at the bridges' ends till past midnight | the queen cap, glowing through | |
| cliff | small yellow lights in level rows, a row a gallery | the lift's lamp, up and down once a minute | the lift's lamp |
| hulks | short red-gold rows on the yards (rose-brown until 28 December: close by it was pink, #1794), rising and dipping | the flagship's red lantern | the red |

Homes' windows go out by midnight as today, one in twelve staying lit. They are dimmed from the sea, so the rows stand out.

**Home** is one steady warm light, 27 m over the sea at the top of the flame tree, with 79 small gourds under it (10 m at
most, out by about half past ten). It is over the curve from 8 km. Only the experiment draws it so (`home.png`); the game has no
far light for the village yet.

## 3. Drawn

`dotnet run --project core/Experiments/E1671 -c Release -- sheet <folder> own|now <km> <zoom> [hour] [haze|clear] [wind]`

Several sheets in one run are joined with ` + `. Each sheet is the nine kinds from top to bottom, two islands of each,
from the raft's deck (2 m), no moon, by the shader's own sums; walls and ground hide what they hide in the game. Magnified
up to three times. The world takes 30 s to make, a view far less.

- `now-3km-x2-h21.png` beside `own-3km-x2-h21.png` shows the difference.
- The haze here is damp air with a little weather in it. Nothing shows through it from 8 km, today or new.
- In a strong wind's sea the horizon stands between the waves. The low rows go and come, and the high light stays.
- The bench near by was **not** used: the new lights stand on the towns' whole plans, and the bench draws the landing
  quarters, whose lamps this does not touch.
- Not held against a Unity picture.

## 4. Asked by numbers

Eighteen towns, two of each kind on different islands, from three sides 25 degrees apart. Every row is in `numbers.md`.

| from | today: right of nine | pairs alike, of 36 | own night: right of nine | pairs alike |
|---|---|---|---|---|
| 8 km | 20% | 22 | 100% | 0 |
| 5 km | 24% | 34 | 100% | 0 |
| 3 km | 20% | 34 | 100% | 0 |
| 1.5 km | 31% | 36 | 100% | 0 |
| 500 m | 30% | 34 | 98% | 0 |
| 5 km, haze | 15% | 35 | 59% | 4 |
| 8 km, rough | 19% | 11 | 89% | 0 |

"Alike" is 0.6 or more by the sum in `Alike.cs` (the colours in common, the shape slid over the other's, the movement). I
set 0.6 by looking: two islands' towns of one kind score 0.61 to 0.85, and at 0.62 to 0.64 the bone and the chalk town looked
alike to me. The nearest pairs left are chalk with hulks, salt with stilts and bone with stilts, up to 0.59 in clear air.

**A blind match.** A fresh reader (another run of the model, not a person) got the nine sentences and nine shuffled
pictures. It matched 9 of 9 from 4 km and 9 of 9 from 8 km; the issue asked for 7. On today's lights it got 3 of 9, but it
had seen the other sheets first, so that number is soft. Some sentences name a colour, which helps.

## 5. Asked of people

`page/index.html`, one file, 157 KB: a night on the water, a town's lights far off and moving, four names with a line
each, twelve questions from 3, 5 and 8 km, three of them on a rough sea, one the home village. After each it says what to know
the town by. Nothing kept or sent. The lights are larger than in the game, as through a spyglass. **No person has played it.**
The curator puts it online.

## 6. What it costs

- One draw, as now. At most 300 lights a town (the most today is 303).
- 16 bytes a corner more for how a light moves: up to 19 KB for the one town shown.
- A few sums a corner in the shader. Not measured.

## Left to do if it is taken

1. Compile the shader and look at one approach by night. The doubles in the water are the riskiest part.
2. Close to, the lamps take the new colours but stand on the main roads as before, so the pattern changes at the
   hand-over. `CityLamps` should read the same rows.
3. A far light for the home village.
4. Something besides colour for players who do not tell the colours apart: slower or quicker beats would carry furthest.
