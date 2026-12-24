# #1705: the raft stays where she was pulled up

**Verdict: keep it, behind `-pulled-up`, for a round in Unity.** Over #1694's 240 landings, heaved or not, no raft is lost for good
(#1694: 31 of 66 gone, eleven of twelve followed never came back). No Unity has run it.

## The numbers (`numbers.txt`)

| 240 landings each | heaved by one | heaved by two | left as she ran in |
|---|---|---|---|
| lies where the crew put her after half an hour | 234 | 237 | 138 |
| went off, found again on the same island | 6 | 3 | 100 |
| still on her way when the half hour ended | 0 | 0 | 2 (both taken in its last minute) |
| **lost for good** | **0** | **0** | **0** |

- **The heave:** half are up in 6.9 s alone and 3.8 s by two, over 3 m of sand; one in ten takes over 21 s alone (11 by two), on shallow
  beaches or where she still floats and has to be led in. Eight of the nine that went off had never lain still on the sand: they were out of depth before the hands got her in.
- **The warning:** at least 60 s from the first knock till the sea has her, always. 19 of the 100 floated off as soon as the crew's
  weight was off them, with no knock: there the sign is that she floats.
- **Found:** at most 5 and a half minutes after she goes, 75 to 190 m on foot along the shore. From where she was left her mast and loose sail are in sight at
  61 of 100; nine in ten within 72 m of walking, the worst 160 m.
- **It is a rule that holds her, not the sand:** copies left at the same spots with nothing but their weight went at 8 of 48.

## What one sees and hears

- **Heave:** two hands closed on her (the second within 0.35 s; one alone still climbs aboard) and walk. A tug a second: the sand
  hisses, she comes, the soft sand keeps the furrow. No new button. Enough is when her lower end lies clear of the wash: her bow has pushed a
  ridge, she drops over it, a deep thud, the hands come off. Off again the same way, half as heavy; afloat the hands lead and hold
  her, and opening one climbs aboard.
- **Half in the water:** each wave that lifts her knocks her logs twice (heard to 60 m) and slips her 10 cm. Taking hold stops it.
- **Gone:** along the shore outside the breakers, up onto sand one can walk to, sail loose. Birds and smoke are not built.
- **Stays:** pulled up her body is held still: no sea, storm or hurried time reaches it. Saved (version 37), kept through a handover, told to
  a friend who joins. Her stone on sand no deeper than 0.6 m does not drag, and comes along when she is heaved.

## Does anybody have to know this at the dock, home's beach or the cay?

No. Tied, she is not touched by any of it; home's beach behaves as every beach, and the bell brings another raft. On the waking cay
she knocks and slips up to half a metre and is never taken: the sign is met there without the loss.

## Crews told nothing (`told`; agents as players, words for pictures)

| crew | beach | before leaving her | then |
|---|---|---|---|
| 1, 2 | 13, 39 | dropped the stone: my prompt had named it an anchor | she stayed; the stone then kept them from launching. Mended |
| 3 | 13 | saw her float as they stepped off, pulled her up | stayed; lost afloat at the launch, letting go to climb aboard. Mended |
| 4 | 39 | nothing, she lay dry | she stayed; launched in 8 tugs |
| 5 | 3 | saw her float, pulled her up | stayed; afloat and aboard in 20 s |
| 6 | 5 | told to run off without a look | found her sail 111 m along; could not launch her: the hands came off at every tug, and "sea" pointed wrong in the text. Both mended |

They pull her up by themselves when they SEE her lift. That two hands heave was found at the first try by all who tried, but the prompt had told
crews 3 to 6 that one hand climbs aboard. What was mended after crew 6 no crew has played again. Where nothing moves in the first
seconds nobody thinks of her, and there she mostly does stay. If players in Unity do not pull her up: make the first lift bigger, not a line of text.

## How far to trust it

The core's raft and #1694's sea and ground; shares good to about one in ten. "A blow" is a windy hour, no great storm. Rocks, other boats and
wakes are not in it. The way round is laid by the island's plan, so she could pass through a rock that stands off the beach.

```sh
dotnet run --project core/Experiments/E1705 -c Release -- run <folder> 40 30          # 15 minutes on four cores; "heaved" after it: 3
dotnet run --project core/Experiments/E1705 -c Release -- told 5 any <file of lines>  # play a crew: "4 A: jump B: jump"
```
