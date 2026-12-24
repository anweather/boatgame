# Two on the raft, and the crossing in the voyage (#1692)

**What two friends would tell.** We woke on the cay, waded out to the raft and I took the oar. My friend climbed on behind me and took the
rope out of my hand. The smoke grew. They went and sat forward, past the sail, and pointed; I steered where they pointed. They fell in, caught the
rope that trails behind her and climbed out. We tied up at a dock with people on it and walked into the village. When we came back the wind had turned.

![The same moments from both sides: aboard, oar and rope, hands changed, pointing, in the water](both-sides.jpg)
![There and back on an upright phone](there-and-back.jpg)

## What holds, and what does not

Two browsers here, the page's stand-in room between them: 150 to 180 ms late, one message in ten lost, stopped once for 2 s. Told about ten times a second.
How far apart the two pages have her, at the same moment of the sea's clock:

| | place | height | turn |
|---|---|---|---|
| usually (half of all frames) | 3 mm | 1 mm | 0.5 degrees |
| 19 frames of 20 | 6 cm | 1.5 cm | 3.4 degrees |
| at the end of 2 s of silence | 8 cm | under 1 cm | **5 to 6 degrees**, eased away in about a second |

- **She does not lurch when the oar changes hands:** in .NET, the same line, her largest jolt is then 5 mm in one frame. The other sees her 0.11 to 0.15 s late, all the time.
- **The other neither floats, sinks nor slides:** they stand on the deck as it is drawn. Where they are shown is some 0.2 s old.
- **Holds:** the one who sails her closes the page; the other has her at once when the room says so, after 3.6 s when it only falls silent.
- **Does not:** for two to three seconds after somebody steps on, the two disagree by up to some centimetres in height. In a long silence her heading is guessed.
- A raft another party sails is drawn from its messages, without sums; its cloth is one's own, borrowed.

![The two browsers' curves](curves-two-browsers.jpg)

| | was | is |
|---|---|---|
| the sums a frame, processor slowed four times | 13.9 ms | **3.4 ms**, two aboard (one frame in twenty over 7); 7.6 with no WebAssembly |
| the smoke in sight past the sail, upright phone, steered by script | 0% of 99 looks | **71% and 100%** in two runs |
| longest stand-still while the village comes in, this machine | | 0.14 s; not measured on a slow phone |
| the page's raft against .NET's, the same sums | to the bit | to the bit |

**Is she the same raft at a quarter of the cost?** The sea is asked every second step, and a step is twice as long. After ten minutes and 1.8 km she
is **39 m** from where she would have been (58 at the worst; with the sea asked less often alone, 123). That sounds worse than it is: starting her 1 mm to the side moves her 30 to 67 m within five
minutes, since before the wind the sail goes over at one crest or the next. By six four-minute runs each her speed, tilt and bobbing agree within 5%. The game itself asks
as before; `OpenSea.every` is 1 there.

## How it works

- **One page sails her:** whoever took the oar first. It tells her place, turn, speeds, oar and sheet in 26 whole numbers (`Rules/HerWord.cs`).
- **The others run the same sums** a little behind and hold each message against where they had her at that very moment of the sea's clock (`Alike.cs`). The error is put right in the sums at once, in the picture slowly.
- **Who has what** (`Crew.cs`): first come, the oar; second, the rope; alone, both. Two who take her at once agree by a count, then by the lower number.
- **The wind turns** (`Lull.cs`): she cannot sail home against the wind that brought her. After she has lain 12 s it dies, the sea goes down, and both come back from the other side: 27 s.
- **Strangers:** the room is everybody's. When a raft has left the cay another lies there for whoever comes next; a friend on the beach steps on to the one that is near.
- **Past the sail** (`Deck.LeanFor`): at the oar one sits out by oneself until the way ahead is clear. A slide of the right thumb looks aside and comes back. Nothing to learn, no button.

![The upright phone as it was, and now](past-the-sail.jpg)

## Not known

- **A real phone, and the real room.** Everything ran here, drawn in software, over a stand-in with the room's calls. How often the real room carries presence, and how late, is not known.
- Nobody but scripts has played it. No stranger has tried the phone since the lean came in.
- Walking the whole of home village after sailing in was opened, not walked. The painted towns (feature/walk-page-painted) are not merged: its last commit is no report yet.

## To try first (the curator)

1. `node tools/walk-sail/make.mjs`, then `node tools/walk-sail/serve.mjs --two`; open the address in two windows, both at The Cay.
2. In one, wade out and click the oar. In the other, climb on and click near the oar: you have the rope.
3. Let go in the first (click), and see her pass to the second. Press C forward of the mast, F to point.
4. Then a phone, held upright, alone.
