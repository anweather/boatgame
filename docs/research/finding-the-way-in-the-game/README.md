# Finding the way, in the game (brief 536; #129, #784, #1109)

**Verdict: all four pieces are in the game, off, behind `-find-the-way`. Unity compiles them; nobody has seen them in Unity yet.
In the game as it is they hardly matter: from 77 shores in 100 the next island is already in sight.** Even somebody who only guesses finds
99 of 100. The skill begins on hops of more than some 12 km, about one passage in sixteen.

| | |
|---|---|
| ![the line](1-the-line-of-foam.jpg) A stream begins: a torn line of foam with weed in it. | ![from the mast](2-from-the-mast.jpg) The same from 14 m up. |
| ![inside](3-inside-it-runs-to-the-right.jpg) Well inside. The weed's root is on the left, its thin ends on the right: it runs to the right. | ![a grey sky](6-green-on-a-grey-sky.jpg) A lagoon's green on a grey sky. |
| ![before](4-a-cloud-as-it-was.jpg) A cloud over a lagoon as the game draws it. | ![after](5-green-under-it.jpg) With the green on its shaded belly. |

The pictures are the game's own shaders, drawn without Unity by the sea and sky benches. There is none of the rail.

## For which passages the skill matters

3244 passages in five of the game's worlds: from every third island to its three nearest, on two mornings of that world's own weather (a fog is waited out).
"Lost" is over ten minutes behind a straight course. The full tables are in [numbers.md](numbers.md).

| water between | of all passages | land seen from the shore one leaves | who guesses: arrives | who guesses: lost | with the signs and the peg: lost | does the skill matter? |
|---|---|---|---|---|---|---|
| 1.5 to 4 km | 46% | 85% | 100% | 1% | 0% | no |
| 4 to 8 km | 39% | 79% | 100% | 1% | 0% | no |
| 8 to 12 km | 8% | 61% | 97% | 4% | 0% | a little |
| 12 to 25 km | 6% | 31% | 88% | 15% | 1% | **yes** |
| *land out of sight for over 6 km* | *5%* | *0%* | *85%* | *19%* | *1%* | ***yes*** |

- **How high the island is changes almost nothing** (75 to 84% seen, low or high). Distance and the morning's haze do.
- Land is raised at 10 km in the middle. Haze that hides it soon passes, and then it stands there; the trial's page held one haze for the whole way.
- Of the islands sailed for, 24% have a cloud, 5% a plain green under it, 44% people. Of the passages that start blind, 35% have another island in sight half way.
- **Without the peg nobody is lost much more often here** (2% against 1% on the longest hops). Its great worth in the trial (80 to 96) came from passages this game seldom has.
- The crews are scripts with my guesses about people in them, as in the first round. No person has sailed any of this.

## What is in

1. **The peg.** A low rail round the raft with a cut every 5 cm; one peg hangs by the helm. Take it, look at a star or the low sun, let go: it stands in the rail under it,
   to 3 degrees. No new button. Friends see it, a late friend too, and a save keeps it.
2. **The streams' signs.** Bluer water within, greener just outside, the torn line, and foam and kelp combed along it. **What was missing:** each patch is thick where the
   water comes from and thin where it goes, because a weed's heavy root hangs in the slower water below. It drifts at the pace the boats are carried.
3. **The green under a cloud.** Worked out from the ground and water below it: turquoise over a lagoon, a dull green over woods, nothing over deep sea. By night the cloud
   stays, dark. No island has a cloud that had none, so none stands over a low one narrower than 600 m.
4. **The swell.** A quarter taller, and a shell hangs on a cord at the port rail. Which way the raft tips as she is lifted tells where the swell goes: right to 11 degrees in the
   middle, 14 before. The shell swings one and a half times as far the swell's way as across it.

## What is not right yet, worst first

1. **Nothing was seen in Unity.** The rail, the peg in the hand, the ring that shows the cut, and the shell are only compiled and tested as sums. Two players were tested as sums too, not over a line.
2. **The game gives the skill no work** (the table). That is a matter of the world, not of these signs.
3. **An island's cloud is often not there.** In nine moments looked at over one island, perhaps three had a cloud over it. The game only makes one likelier; making it stronger gave a
   tall worm, so I left it. The sign promises more than the sky keeps.
4. A peg is read from the seat it was set from: a head moved 10 cm sees one ahead 3.5 degrees off, one abeam up to 12.
5. The shell is a weak sign: some 3 cm of swing either way. The swell itself is plainer to feel than to see.
6. The channels between two islands carry a boat too and have no signs yet, and no birds work a stream's edge (#784 asks for both, and for the chart to mark a stream).
7. A sheet crosses the rail at some trims. A save written without the switch forgets the pegs.

## For whoever sees it in Unity

Start with `-find-the-way` (both players). A stream's middle lies in the middle of a wind belt; its line is 2 km from there. Look for: whether the peg is seen at night; whether the rail is in the way of
boarding or rowing; what the sea costs near a stream (it uses the form that storms use, `SEA_MET`, and only within 3.7 km of a stream's middle); the pass "Clouds: lit by their island" in the frame debugger.
Off, none of it is drawn: no rail, no pass, no sea form.

## What comes next

1. Unity, then one evening of two people with a hop of over 12 km.
2. If finding the way is to be part of the game, some passages must need it: a few far, low islands past 12 km, or haze that lasts a crossing. That is the user's to say.
3. An island's cloud that can be counted on.
4. Signs for the channels.

## How it was proved

- All 79 assemblies compile for the Editor, Windows and the Mac. The sea's and the clouds' shaders compile for both, by the newer compiler and by the older one alone.
- `dotnet test`: the whole of Tests.Sea (306), Tests.Sky (801), Tests.World (96), Tests.Net (44), Tests.Save (94), Tests.Integration.Save (52) and Tests.Crossing (71), and the
  boats' tests that touch the raft (150). Not run: the long tests, the ship's, and a sail with the taller swell in play.
- New: `RailPegTests` (two players and a late friend, the save, what the rail leaves free), `StreamSignsTests`, `LandUnderTests`.

- The numbers: `dotnet run -c Release --project core/Experiments/WayInTheGame -- passages` (five minutes), `swell` (one).
- The pictures: `node tools/sea-bench/bench.mjs draw --set _SeaStream=<x>,<z>,0,0 --set _SeaStreamRun=0,0,1,1`, and `BENCH_FIND_THE_WAY=1 node tools/sky-bench/bench.mjs draw`.
- To keep `Scripts/World` within its line limit I joined four lines of `GameFolder.Given` into one; it does what it did.
