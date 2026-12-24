# Hold the rope: the one thing to do in the city above the clouds

Brief 349. The Tied say of a dead man that he was let go. So a woman ties a rope round herself, looks who is there, and puts its end into your hands.

Play it: the branch `pages/hold-the-rope` (one stands beside her when it begins); on the city's own page it stands at the head of the plank street. What is real in it, with sources: [what-is-real.md](what-is-real.md).
For the user to decide: [open-questions.md](open-questions.md). What the strangers said, round by round: [played.md](played.md).

![](1-the-end-of-the-rope.jpg) ![](2-her-back.jpg) ![](3-the-nets-fill.jpg) ![](4-she-slips.jpg) ![](5-the-thread.jpg)

Films (no sound): [held](held.mp4), [let go](let-go.mp4), [a friend goes out](friend-goes-out.mp4).

## What happens

1. A street's water falls out of its spout and past its gutter into the cloud: the gutter has slipped off its hook and hangs. She ties herself on, holds the end out and says nearly the only words there are: "One, wait. Two, more."
2. She goes out along the beam and stops when the line is short, with two tugs. Twice a gust comes: far nets fill one after another, the blue kite drops, cloud comes up over the edge. She crouches.
3. She leans out on your rope and fishes the gutter up with a hooked pole, three times, each a step farther out. The third time the beam creaks for a second and a half, and she falls.
4. **Held,** she hangs, climbs, sits a while and looks at you, goes back up and hangs the gutter in its hook. The water comes down the street into one tub after another, and three children run beside it. She comes to you, takes a thread of the deep blue
   and ties it round your wrist, taps the ring at her breast twice, and goes after the water, looking back once. From then on people who see you nod.
5. **Let go,** a second line she never mentioned catches her. She climbs back alone, coils the rope, and looks at you for nine seconds. Then she sits with her back to you. Close a hand beside her: "Tomorrow." It grows dark, and it is tomorrow.
   Who drops the rope three times while she stands out there sees her come in and do the same.

## What the hands do (no new button)

| The hands and the body | What comes of it |
|---|---|
| both closed | she is held |
| one opened | the rope runs through the other: slack, or a burn |
| one opened and closed again within 0.6 s | an arm's length taken in, hand over hand |
| both opened | the rope lies on the boards; close a hand near it and you have it again |
| walking back against a taut rope | one leans, and holds twice as much as upright |
| sitting; at the kerb with the feet against it | holds most |
| walking round the old post | the rope winds round it, and each quarter turn takes nearly half the load away |

Keys: the two mouse buttons, or Q and E; C sits. On a phone a thumb held left and a thumb held right are the hands, and still walk and look.

## With a friend

It goes over the page's room. A second hand on the rope behind the first shares the load. Or she takes the loop off, holds it open before the one whose hands are empty, and asks "Or you?": who closes a hand there is tied on where they stand (four seconds), is given the pole, and goes out in her stead.
Out there one walks with the walking keys, crouches with C and tugs by closing a hand, as often as one likes: the two must agree what it means. A quick hand over hand by the holder is felt as a tug back. At the beam's end she calls once: "Both hands. Fish it up." The slip comes for the friend too.
Till she steps on the beam the loop is still to be had. The page that came first keeps the round; when it leaves, the next goes on.

![](6-or-you.jpg) ![](7-the-friend-hangs.jpg)

## The rule (`unity/Assets/Boat/Scripts/Games/`, plain C#, `core/Tests.Games/RopeRoundTests`)

| File | What |
|---|---|
| `HeldRope` | hands, feet, skin; the edge of wood; the post |
| `RidgeGust` | a front that walks: at the nets six seconds before it is at the beam |
| `RopeRound` | her, the slip, the second line, the water, the friend in her place; what one machine tells the others |

Nothing is rolled. The gusts are begun by how far she has come, and the slip is always at the third lift: the first time one cannot know, the second time one waits for the creak.

On the page: `tools/walk-page/page/tied.js` (hands, her, who keeps the round), `tieddraw.js` (ropes, hands, gutter, water, rags of cloud), `tiedsound.js` (all from noise and sums). The beam, the post, the tubs and the row of nets are the place's own
(`PeakHanging.Rope*`, `PeakHangingWorks`). `node tools/walk-page/rope.mjs` plays it by words with the time held still.

## What is weak

- **Nobody has heard it.** Tug, creak, hum and hiss were made by numbers; the strangers were told in words what sounds there were. Only an ear can say whether the creak warns.
- **No person has played it,** nor two friends: only fourteen agents, by still pictures, and two pages driven by script. How it feels to keep two buttons down for three minutes is not known.
- Her face has two expressions, a smile and none.
- Open hands stay open: when she or a friend holds a pole or a rope, seen from outside, the fingers do not close on it. One's own hands do, and look carved.
- Who walks out on the beam with no rope is stopped at its end by nothing one can see, as everywhere on the walking page.
- The long middle, holding while she works with her back to you, was called dull in every round, less after it was cut.
- The game itself has none of this yet. It would need her as a person who walks a line, the rope drawn, and the hands closing on a rope that moves (the grips are there).

## What it costs

On a place without a rope, nothing: the three files are not fetched. Here about 7 draws and 10,000 triangles more, and one uniform in the nets' shader. In `page/town.js` things standing high over the void could wrap round and draw as a slab
200 m tall; that is mended for every place.
