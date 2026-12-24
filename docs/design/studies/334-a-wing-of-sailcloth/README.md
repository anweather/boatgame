# A wing of sailcloth: from the city above the clouds down to the sea

A try, for the user to say yes or no to when they have flown it (brief 334). Nothing of it is in the game. One stands on the Lip of the city above the clouds at five in the
afternoon with a wing of cloth and bamboo on one's back: ten steps, silence, the sun, the sea of cloud coming up; white, wet and without a horizon; then the world from
below, small and blue, a raft with a blue pennant off a harbour, a run over the waves, the splash, and a friend who holds out an oar.

**To fly it:** the branch `pages/wing` (one commit, plain files). **To see it:** `down.mp4`, the whole way without a cut.

| Keys | |
|---|---|
| W | runs; in the air it pulls the bar in: steeper and faster |
| S | pushes the bar out: slower; too far and the cloth flaps and the wing mushes down |
| A, D | lean; let go and one comes level again, as long as one sees the horizon |
| mouse | the head; a look to one side leans a little by itself |
| F | one hand off the bar, to point: the wing is felt to drop towards the other |

No new button (D7): the same keys that walk move the body under the wing. Nothing is drawn on the screen for height, speed or sink.

## What real ones do, and what was taken

| What | The number | Where it is from |
|---|---|---|
| Lilienthal's glider | 6.7 m span, 13.6 m2, 20 kg, glide 4 at most, flights to 250 m | [Wikipedia, Normalsegelapparat](https://en.wikipedia.org/wiki/Lilienthal_Normalsegelapparat); just under 4 by [the DLR's measuring, 2016](https://www.dlr.de/en/latest/news/2016/20160520_dlr-investigates-the-manoeuvrability-of-the-lilienthal-glider-aircraft-passes-the-wind-tunnel-tests-with-flying-colours_17880) |
| His own words | the start is a run against the wind; 6 to 7 m/s of wind were enough; wings of 10 to 20 m2 weigh 15 to 25 kg; he throws his body to the raised wing; he lands by raising the front and losing speed | [Practical Experiments, 1896](https://invention.psychology.msstate.edu/i/Lilienthal/library/Lilienthal_Practical_Exp.html) |
| What killed him | the nose rose, it stalled, and he fell some 15 m; only legs and hips could be moved, too little to get it back | [Wikipedia, Lilienthal](https://en.wikipedia.org/wiki/Otto_Lilienthal); the DLR's Dillmann: he could not steer strongly enough against that day's warm air |
| A cloth hang glider of the first years | glide 4, stall 14 mph (6.3 m/s), sink 450 ft/min (2.3 m/s) | US patent 3,995,799, as a search quoted it |
| Close over the ground | the drag of lift halves at a tenth of the span | [SKYbrary](https://www.skybrary.aero/index.php/Ground_Effect); the curve is Wieselsberger's, from memory, and gives 0.52 there |
| Under a big cloud | felt from some 300 m below its floor; it grows stronger and smoother | [Wikipedia, cloud suck](https://en.wikipedia.org/wiki/Cloud_suck). Our 1.9 m/s is a mild one, ours |
| Before a slope | rising air close before it, enough from about 10 knots of wind; sinking behind | [Wikipedia, ridge lift](https://en.wikipedia.org/wiki/Ridge_lift); the shares (0.62 before, 0.45 behind) are ours |
| Within a cloud | a slow roll is not felt; one takes the bank for level; the turn winds itself in | [Wikipedia, spatial disorientation](https://en.wikipedia.org/wiki/Spatial_disorientation), [graveyard spiral](https://en.wikipedia.org/wiki/Graveyard_spiral) |

Ours is a little larger than his, for a body that hangs from it and may swing all its weight: 9.2 m, 17 m2, 24 kg, with a person of 74 kg.

| Cloth to the air | The bar | m/s | sinks m/s | glide |
|---|---|---|---|---|
| 3.5 degrees | pulled in | 14.8 | 4.5 | 3.1 |
| 10 degrees | hands easy | 10.6 | 2.2 | 4.7 |
| 13 degrees | pushed out a little | 9.6 | 1.9 | 4.9 |
| 26 degrees | pushed out: a mush | 10.2 | 5.5 | 1.5 |
| 10 degrees, two people | hands easy | 13.9 | 2.9 | 4.7 |

At the sea; in the thinner air at 2,250 m everything is an eighth faster.

## The rule

`unity/Assets/Boat/Scripts/World/ClothWing.cs` (the wing) and `WingAir.cs` (its air), plain C#, 23 tests in `core/Tests.World/ClothWingTests.cs`. The page runs the same two files
(`tools/walk-code/make.mjs`).

- **It never kills.** Too slow is a mush at 5 to 6 m/s into water or trees; one is wet and has no wing. Flown into the mountain above the cloud, the nets hold.
- **A turn is never clean.** The wing slides a little to its low side. So drops run and gather there, and the ribbon blows to the high side. A perfectly flown turn would hide its bank from both;
  this wing cannot fly one, and that is what makes the cloud fair.
- **Seeing the horizon keeps one level** without thinking of it. In the cloud nobody sees it, and the least lean winds itself in to 18 degrees. This was changed after the first two strangers: the
  wing had wound itself in everywhere, and neither got down in 90 turns.
- **The air** is asked of the place: the wind by height, the evening air a sunlit wall draws up to itself (that is what one runs against), the push before a slope, the rise under a thick cloud,
  the sink beside it. It lies fixed by the seed: hidden, never rolled (D2).
- **What tells one what:** speed is the wind's note and the cloth's drumming; a stall is silence and flapping; sink is one's ears, which close and open again every 180 m; height over the water is
  the wing's own shadow and the trees.

## The way, and what was cut

| | In the world | On the page |
|---|---|---|
| the Lip over the sea | 2,250 m | 1,420 m |
| the cloud's floor | 1,500 m | 600 m |
| the air beneath the cloud | 1,500 m | 600 m (900 m cut) |
| time in the air | about 15 minutes | 8 to 10 minutes |

Flown by the test's pilot, who only does what the drops say: 9.3, 8.0 and 8.6 minutes at three hours of the clouds' drift, a minute and a half to two and a half of it in the white, down on the water within 75 m
of the raft each time.

**How far?** In still air 4.7 times the height: some 6.6 km on the page, 10.5 km from the true height, less by any head wind. Flown well, the next island of the page, 5.6 km off, can just about be
reached: the pilot comes down beside its beach or 100 m short (12.4 minutes, a test). In the game the first crossing is about 2.7 km, so from the true height a wing would pass right over it.

**Where one can come down:** beside the raft (the landing this is about); on any beach, standing, with the wing whole; on the harbour's roofs; in the trees, with a broken wing. Whoever comes
down far from the raft is fetched, and it takes them an hour.

## Two friends

Both with a wing: it works, tried with two tabs of one browser (`two-friends.jpg`, `node tools/wing-page/two.mjs`). Over the line goes what goes for a walker (place, look, clock) and three
numbers more: bank, nose and heading. A friend's wing was seen 3 to 4 m behind where it truly was, a third of a second's flight.

Whoever is alone is not quite alone: one of the Tied runs first and goes ahead to the raft, flown by the same rule.

**One wing for two**, the second tied under it, is in the sums and the tests and not on the page: a third faster (13.9 m/s), a third more sink, the same glide, a run that needs 9 m/s of air. It
would be the better story, for one steers and the other calls the drops.

## Does it hurt the game?

Honestly: it could. This game is about sailing, and from the true height the wing goes some 10 km in fifteen minutes, which no raft does. What holds it back:

- **One way only, down,** and only from one mountain, which one has to sail to and climb.
- **The wing is lent.** It must go back up in the lift; splashed, it is gone. Or, better, it is **made of one's own sail**: then whoever flies has a boat without a sail at the bottom, and a friend who
  brought her round. Our answer: the sail.
- **It carries nothing** but the body: no goods, no asks, no chart kept dry.
- **The boat is the landing.** Somebody has to be there with an oar. So one of the crew sails round the mountain while the other climbs it, and both have the better evening for it.

If it were free, or quick to do again, it would make boats dull. As the end of one long climb, once a voyage, it gives the sea back: nobody has looked at the raft so gladly before. Our answer: yes,
once in a world, by the sail.

## The sky

Two skies, side by side in `skies.jpg` (left the light one, right the game's own):

- **The light one, as the page opens:** the hanging side's own clouds from above, with the ring of colours round one's shadow; from beneath and from within new here (`below.js`, `cloth-wing.js`), with no loop in them.
- **The game's own clouds** (`look/clouds-that-open-at-once`, READY in the night): add `#peak-hanging&great` to the page's address. Their floor at 1,500 m lies where the page's cloud ends, they come over the light ones
  when they are compiled, and their own picture of how far off the cloud stands tells the wing whether the eye is in it (`wing-sky.js`). Only their files were taken, not the branch, which
  brings some 4,000 others with it.
- **Why they are not the first one sees:** at five in the afternoon they are brown and flat beside the light ones, on this machine's drawer and to our eye. Their light from above is being made anew
  (`look/the-sea-of-cloud-from-above`); when the two are one, `great` in `main.js` becomes the usual. The way down under them was looked at in stills, not flown.

## What is built

| File | What |
|---|---|
| `tools/walk-page/page/wing.js` | the hands, the eyes, the raft and the oar, who goes first, friends |
| `tools/walk-page/page/below.js` | everything beneath the cloud |
| `tools/walk-page/page/cloth-wing.js` | the wing, the hands, the ribbon, the drops, the white |
| `tools/walk-page/page/wing-heard.js` | its sound, all from noise |
| `tools/walk-page/page/wing-sky.js`, `heaven.js`, `clouds.js`, `clouds/` | the game's own clouds over it, when asked |
| `tools/walk-page/Wing/` | the peak's foot, and eight islands by the game's own maker |
| `tools/wing-page/` | `make.mjs` (the page, `--publish`), `see.mjs` (stills), `film.mjs`, `play.mjs` (one picture at a time), `two.mjs`, `wing.test.mjs` |

```sh
node tools/walk-page/make.mjs --build --only peak-hanging && node tools/wing-page/make.mjs --isles
node --test tools/wing-page/wing.test.mjs
```

This branch carries `feature/peak-hanging-side` merged into `feature/walk-the-gorge`, for the Lip is there.

## Five rounds, and six strangers

Pictures: `round-1.jpg` to `round-5.jpg`; `down.mp4` and `down-strip.jpg`, the whole way (the run and the landing true to time, eight times as fast between; 148 s).

| Round | What was wrong | What was done |
|---|---|---|
| 1 | the cloud's inside brown with a dark sun in it; the mountain a white cut-out over the cloud's floor; shallows without waves; a stranger's back on the way of the run | all made again |
| 2 | the head wind held one still before the wall; a whole minute's circling with the hands off; the near sea blurred | the evening air keeps to the wall |
| 3 | a flat white; the oar in one's face; the raft not to be found | a white that moves, a pennant |
| 4 | two strangers, neither down | level by itself, one who goes first, trees, drops that gather, the wing's shadow on the water |
| 5 | two more, one down | her body stays under her wing, smoke up to the cloud, the ribbon to be read when it hangs straight, the tower melts into the cloud, words sooner |

**Do they land?** Six agents who had never flown got one picture at a time and the keys. **One came down: a plunge 35 m from the raft, and was hauled out by the oar.** The other five were still in
the air when their 90 to 130 turns were used up; nobody crashed, fell or was stuck. Numbers five and six flew before the last mends of round 5 (quicker to level, the readable ribbon, the curling
smoke, the earlier word before the water), and nobody has flown those. A picture every few seconds is far harder than a moving one, so whether a person lands is still open: that is the user's to try.

What they said alike: the ribbon is the best thing to fly by; leaving the white over a green island is the moment they would come back for, the ring of colours round one's shadow the second;
nothing tells height or speed (they had no sound, which is where both are told); the glide to the cloud is a little long.

## What is weak

- **Over the cloud, a minute or more with little to do.** Shorten it, or give it something: another wing's games, birds, a thermal over a dome.
- **The clouds' edges far off are blocky** (drawn at half the picture's size, `peak.js`).
- **Hands** are mittens with fingers; whitecaps from high up are flecks; the cliff's rock repeats.
- **Where the wind is wrong:** the hanging side's kites fly away from the wall, so its wind blows off the mountain, at one's back on the Lip. A wing needs it the other way. Here it has turned by five
  o'clock and the kites are in.
- On the user's PC round 4 ran at 130 pictures a second (the curator's note). The heaviest view since is the woods beneath the cloud, some 650,000 triangles.
- The sound was made and wired but heard by nobody: no ears here.

## What the user decides

1. **Yes or no**, when flown.
2. **Whose wing?** Lent, and brought back up; or one's own sail. *Our answer: the sail.*
3. **One for two?** *Our answer: yes, later: one flies, the other calls the drops.*
4. **How often?** *Our answer: one mountain, one Lip; a new wing takes the Tied a season.*
5. **The wind at the Lip** turns towards the wall in the evening. *Our answer: yes; the kites coming in are its sign.*
