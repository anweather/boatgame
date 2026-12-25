# #1692: sailing our own raft on the page

**Since then:** the crossing is inside the walking page, two sail one raft, and the sums are 3.4 ms a frame on the slowed processor: [together/README.md](together/README.md). What stands below is how it was before that.

**The question.** Could one sail our own raft on the walking page, on the game's own sea and by the game's own sums, from the cay to home, on a phone too?

**The answer: yes, it sails, and it is the game's raft to the last bit; take it, but not yet as a promise for slow phones.** Two of
the issue's three conditions hold. The third, 4 ms a frame on the slowed processor, does not: it is 13.9 ms. So the sums run beside the page
on another core (a web worker), and nobody has tried it on a real phone.

![Off the cay, half way, and home, on a computer; and the stranger's phone from the first minute to the beach](crossing.jpg)

## The numbers

| | Found | Take it if |
|---|---|---|
| the core's raft and the page's after ten minutes, the same wind, sea and helm | **0 m apart** after 1.8 km; 96,000 numbers, none different | a few raft's lengths |
| the same for half a minute among shoals and posts | **0 of 4,800 different** | |
| the sums a frame, Chromium slowed four times | **13.9 ms** (one in twenty over 25); not slowed 2.6 | 4 ms: **missed** |
| the same with no WebAssembly | 37 ms slowed: too slow to sail | |
| a stranger, a phone's size, only touches | **arrived**, 4 min 11 s from the first touch | gets there |
| their course | on the raft at 8 s, both hands full at 12 s; straight from 32 to 55 s, lost the smoke, swung about; held for good from about 110 s | |
| drawn for a phone at sea | about 100,000 triangles; up to 218,000 at the dock | 245,000 |
| the rules sent, gzipped | 82 KB, 468 methods | |

- The stranger was an agent that got the page and "get to the smoke". Time stood still while it thought, so a person has it harder. One trial, before the last changes.
- All pictures were drawn in software. How fast a phone's graphics chip draws this is **not known**.

## What is the game's own C#, unchanged

The core's `CoreBoat` and all it calls: the 63 waves, the breaking crests, the gusts, the hull in the water, sail, steering oar, leeway, the
crew's weight, the cloth's shape. The sea is drawn from the same waves, with the phases of the same moment, at every corner of its mesh. A gust is dark on the water, the pennant streams, a
wrong sail shakes. The raft is the kit's. One thing was added to the game: `OpenSea` can be told of a shelter (lower waves over a shoal).

## What could not cross, and what stands in for it

| In the game | On the page |
|---|---|
| Unity's rigid body | `CoreBody`, the core's own, not a stand-in made here |
| the ground and the dock under her (PhysX) | nine points under her logs and round posts, `Rules/Afloat.cs`: about 40 lines |
| surf along a shore | the waves fall to 0.15 of their height as the water shoals from 3.2 m to 0.2 |
| `BoatRig`, a component | its sums for fullness and shaking, written again in `SailSeen.cs` |
| the halyard, the oars, the peg, the gust that breaks the first trip's mast | left out |
| gusts' drift, from the islands' plan | one number, told by .NET through the sky's face |

**A friend cannot stand on her yet.** The rules hold two sailors already (the trial has two aboard). The page's room only says where each one is.
Missing: one page that sails her for both and sends her place, turn, sheet and oar some ten times a second; the other's hands sent back; and who takes over when that page closes.

## What the rounds and the stranger changed

1. Water that was not there: a C# default argument is lost when JavaScript calls the method. Ask such calls from C#.
2. She sailed through a canoe: whatever stands in the water round the dock is now a post.
3. By thumbs, she lay with her bow to the beach and the oar's place was hard to find: she is tied by the stern, and a tap anywhere near the oar takes hold.
4. On an upright phone the sail covers where one is going. The view is wider and one leans to look past. **Still the worst thing on a phone.**
5. The stranger could not let go (six touches), and my hint for slowing down was wrong before the wind. Two slower taps now do, one tap when she is ashore, and the hint says to haul in. Not tried again by a stranger.

## What we learnt about rules that run in both

- **Plain C# crosses whole.** Of 443 methods, the translator lacked about ten habits (spans, `as`, a sort of two rows). No rule had to be rewritten.
- **A face is where to cut.** The gusts asked for the islands' plan; because they ask through `SkyFaces`, one small class answered.
- **Small structs are what costs.** 46,000 `Vector3`s a step were most of 8.5 ms. The translator now takes them apart (`--apart`), and the sea's sum has a WebAssembly twin, as it already has a
  side-by-side one in .NET. 1.5 ms a step now; .NET takes about 1. The twin (`Waves/waves.c`) is the one sum written twice, held to the bit by a test.
- **What is left is the work itself:** 249 corners of the hull, 63 waves, five times each, eighty times a second. To come under 4 ms the game would have to ask less: a coarser hull
  for the raft, or the sea asked every second step. That changes how she sails, so it is a decision, not a tidy-up.

## To put it online for a phone

It asks for WebGL2, a web worker from the page's own files, and WebAssembly (with SIMD: iOS 16.4, Chrome 91 or later); an artifact page allows the worker, and WebAssembly there is
to be tried first, since without it the raft is too slow on a phone. It is 52 files and 6.9 MB, 4.5 MB as sent. No server is needed. A button leads back to the beach.

## To put it between two places of the voyage

The worker, the sea, the raft and the hands take any two places: a `Frame` each says where they lie in the world. For one more crossing: its line in `Told/Crossing.cs` (where from,
where to, the wind), and `begins()` in `sail.js`, which names the cay and home, made to read them from `places.json`. In the walking page, the `joins` that lead by foot from one place to
another would open this one. Before that: a real phone, and a friend aboard.

**Use:** `tools/walk-sail/README.md`. It is not published; it is not on `pages/walk`.
