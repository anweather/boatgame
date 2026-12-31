# Finding the way by sun, star, swell, foam, birds and cloud (brief 535)

**Verdict: it works, and it can be learnt from the sea itself. A mark on the raft's rail is worth more than any single sign.**
Over 400 made-up passages, somebody who guesses finds the island about one time in four, one sign makes it a little over one in two,
and the six signs together 96 in 100. Two who share the work arrive 99 times in 100, and 7 in 100 of them are lost for over ten minutes against 12 alone.
Those are scripted sailors. No person has played it yet, and no two people.

The page is **Finding the way**: `node tools/way-page/make.mjs` makes `tools/way-page/out/finding-the-way.html`.
You stand at the tiller of a raft at home. The bow points at a low island 8 to 12 km off that nobody can see from there.
There is no compass, no map and no word about the sea on the screen (the buttons at the foot hide with H).
At the end a sheet shows the way you really went. A passage takes about six minutes.

| | |
|---|---|
| ![the sun board](1-day-the-sun-board.jpg) By day, the sun board: the shadow's end lies on the pale line, the red mark shows where the bow pointed at home. | ![the foam](2-day-the-line-of-foam.jpg) The line of foam. Past it the water is blue and runs like a river. |
| ![the cloud](3-the-cloud-that-stays.jpg) The cloud that stays, green underneath, half hidden by the sail. | ![dusk](4-dusk-off-home.jpg) An evening off home: sun, birds and cloud, all over land one can still see. |
| ![birds](5-dusk-birds.jpg) Birds at dusk, far out. | ![night](6-night-the-star-that-stays.jpg) Night: three stars in a row run on to the one that stays. |
| ![grey](7-grey-only-the-swell.jpg) Haze and a grey sky: only the swell is left. | ![raised](8-the-island-raised.jpg) The island raised. |
| ![two](9-two-on-one-raft.jpg) Two on one raft: one steers, one looks about and points. | ![the sheet](10-a-sheet-at-the-end.jpg) The sheet at the end: the stream carried this crew 2.5 km aside. |

## Who arrives

400 passages, 40 worlds; the rest is in [numbers.md](numbers.md). "Lost" is the time past when a straight course would have been there.

| who | arrive | lost over ten minutes |
|---|---|---|
| guesses | 26% | 80% |
| two who guess | 31% | 74% |
| one sign that gives a heading (low sun, sun board, star, swell) | 53 to 59% | 48 to 56% |
| one sign of land alone (birds, cloud) | 33 to 34% | 76 to 77% |
| board and star | 70% | 39% |
| swell and birds | 74% | 33% |
| **the six and a mark, alone** | **96%** | 12% |
| **the six and a mark, two who share** | **99%** | 7% |

- **It holds where it was not tuned:** on 400 passages of 40 other worlds the same crews arrive 29, 53 to 62, 72, 96 and 99 times in 100.
- **Those who miss are 3 to 7 km off** in the middle; who guesses is lost about an hour, which is when the script gives up.
- **Two do better than one, but not by much in arrivals** (99 against 96). The gain is in time lost, and in what each can see: whoever steers has the
  sail before their eyes, just where the island's cloud stands.
- **These numbers rest on my guesses about people:** how far off somebody reads each sign (3 to 14 degrees), that one alone notices a sign 45 times in 100
  and looks to the heading every five and a half minutes. They are at the top of `core/Experiments/FindingTheWay/Sailor.cs`.

## By playing

Two fresh runs of the model, not people, played the same three seas from pictures alone. One was told nothing, one was told the signs.
**Both found all three islands,** so this does not show that learning helps. They measured angles in the pictures and knew already what a north star is.
What they said was worth more, and most of it is mended:

| they said | since then |
|---|---|
| nothing shows which way the stream runs | foam and weed are combed along it at its edge, and a ribbon on the rail shows the wind, which it follows. **Well inside the stream it is still weak** |
| the island's cloud goes out at dusk like a lamp | it stays as a dark shape into the night |
| home is gone in the dark | its fire shows to 2.7 km, as the village's does in the game |
| stars shine through clouds; one arrives in the dark with nothing in sight | mended; in the dark one must come nearer, and the surf is pale and heard |
| the swell has no side to it | its crests are drawn plainer. **Nobody has tried it since** |
| the friend at the helm holds too well | he loses a little as the hours go, so somebody must look up |
| the birds are specks, and dusk is over in seconds | larger, and time runs slower whenever the sun is low |

## The six that stay, and how each is learnt without a word

Home gives every sign of itself first, while the answer is still in sight. That is the whole of the teaching, and the place "An evening off home" shows it.

| sign | how it teaches itself | what the game needs |
|---|---|---|
| **the sun, low; high, the sun board** | it sets behind the same hill every night; the shadow creeps along the carved line once the board lies right | the board as a thing of the village's (#131); its sum is `WayTools`. Useless from 11 to 13 h, and a board carved at home reads some 8 degrees wrong 10 km north, for the game's latitudes lie close |
| **the star that stays** | three stars in a row run on to it, and all the others turn | it is there. The groups that rise and set (#1599) are drawn on the page; I did not measure them |
| **the swell** | it is flat behind home and begins as one leaves its shelter | the feel in the deck is there. Its side must be plainer to see |
| **the line of foam** | the water turns from green to blue, and the sheet shows where it carried you | the line, the blue and the combed foam (#784); today a stream has no sign in play |
| **birds at dusk** | they pass over the raft and go home | birds out to about 3.5 km. In the game they are seen 1.1 to 1.5 km out; with those, 88 in 100 arrive, not 96 |
| **the cloud that stays, green beneath** | home has one; when time runs, all others slide past it | the green (#1109) is not drawn. A low island narrower than 600 m has no cloud, by the user's word |

**And the mark in the rail.** A peg set under the star or the low sun while the bow is right. Without it 80 arrive, not 96, the largest loss of
all, because most people cannot judge "forty degrees off the bow" by eye. It costs nothing to build and no new button: a hand, a peg, the rail.

## What went, and why

- **The thrown log.** Alone it helps nobody (28 against 26). It tells how fast she goes through the water, never that the water moves.
- **The knotted cord** (how high the north star stands). It helps a little alone (36). At 10 km the other signs do its work;
  over 80 to 120 km it turned 71 into 94 in the trial of #1670. Keep it for the ship.
- **Smoke.** Only a third of the islands are lived in, and it is seen little sooner than the land (31).
- **Smell.** A page and a game cannot give it, and nothing one sees stands for it.
- **The wind on the cheek.** It gets 46 in 100 home and fails the rest: it swings, and turns right round in the next belt. It stays as the ribbon, for the stream.
- **The island's shelter from the swell.** True and in the game, but it helps hardly at all alone (29). It costs nothing, so it may stay unspoken.

## What is not right yet, worst first

1. No person has played it, and no two friends. The two-player raft passes its test in two tabs, not over a real line.
2. Well inside a stream nothing shows which way it runs.
3. The swell may still not tell anybody a side.
4. The page is kinder than the game: the island is low, and haze hides it until 1.1 to 2.3 km. In the game's common air many islands
   show from 10 km, and there is no finding to do. For this skill to matter the game needs low islands or hazy days.
5. The raft goes 1.7 m/s whichever way she points; the wind on her sail is left out. When cloud hides the sun is made up for the page, not the game's weather.
6. The sun and the stars run fast: 20 times the raft's own time, 7 when the sun is low.

## What comes next

1. The user and a friend play three passages. **If one thing is to be watched: does the second one have enough to do?**
2. In Unity, small and first: the peg in the rail, and the island's cloud with its green.
3. Then the streams' signs (#784), then birds that fly further out.
4. A compass, found late (#130), takes the work of the sun, the star and the peg at once. It should come when a crew has stopped enjoying them.
5. The fog brighter on the sun's side (#1623) would give the grey sky a second sign. Not tried here.

## How it is made

- The rules, plain C# in `unity/Assets/Boat/Scripts/Crossing/Way/`: `WayPassage`, `PassageSigns`, `WayRaft`, `WayTools`. The sun, the stars, the swell, the belts and
  their streams are the game's own. Nothing of it is in play yet. Tests: `core/Tests.Crossing/FindingTheWayTests.cs`.
- The scripted sailors: `dotnet run -c Release --project core/Experiments/FindingTheWay -- docs/research/finding-the-way/numbers.md`, some 10 s.
- Pictures: `node tools/way-page/look.mjs <folder>`. Played by words: `node tools/way-page/play.mjs`. Two tabs: `node --test tools/way-page/two.test.mjs`.
- All five of the page's shaders draw by Direct3D 11 with Windows' own compiler, under Wine.
- **Seen in passing:** `tools/kite-page` can no longer be made from `develop`: the weather's settings are found by reflection now, which the turner to JavaScript refuses.
