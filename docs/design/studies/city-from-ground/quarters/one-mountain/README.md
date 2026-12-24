# One mountain

The pieces of the city above the clouds, joined on one page (brief 352, `pages/mountain`): the quay in the rain, the way up, the last hoist, the hanging side, the ladder way,
the crown, and the leap from the Lip back down to the sea. No piece was taken apart: each stays its maker's own place in `tools/walk-page/places.json`, so a newer round is a merge.

## How the pieces stand

| Piece | Its zero, in the world's metres | What joins it |
|---|---|---|
| the way up | 0, 0, 0 | its shoulder (406 m) is the hoist's foot |
| the hanging side | 943, 522, 586 | the hoist, 120 m, 46 s; the ladder way from the goats' ledge, 80 m up in eight flights |
| the crown | 818, 622, 534 | the ladder way's head is the edge of the Sill |

Heights are pressed together, as on the way up: the page's cloud lies at about 345 m, its top stands at 718. The great clouds are asked with 1,845 m added, so they see the true heights.

## What was changed in the makers' shapes

- **The hanging side's rock** (`PeakRock.Capped`) ends where the crown's pinnacles begin and is their foot; it was a tower of its own, 360 m over the street. It goes back 440 m, not 330.
- **The ladder way** (`PeakWays.Ladders`) is new: planks and stairs by the hanging side's own rules.
- **The way up's mountain** (`WayUpRock.Flank`) falls away all round from under the hanging side; its stand-in town and its painted summit are gone, for the true ones are there.
- **The crown** leaves out its derrick at the head of the old ladder way (`without`), its floor of cloud and its far foot.
- **One light:** all three are lit by `views.json` here (`lit` in `places.json`): the hanging side's noon, low sun, dusk and night, the crown's dawn.

## How it is drawn

`page/mountain.js`: one piece is walked in, the others are drawn into the same picture by their own drawers, moved by how far their zeros lie apart. The cloud's belt, the rain and the great
clouds are asked once, in the world's metres. The light cloud of the hanging side (`page/peak.js`) stands from the first picture, and stays on a phone; the game's great ones begin to compile only
when all three pieces are there, and take over when they have wholly come. Under the cloud the upper pieces are neither built nor drawn; over it, what lies more than 42 m below its top is not.

```sh
node tools/walk-page/make.mjs --build --only the-way-up,peak-hanging,peak-crown
node tools/mountain-page/make.mjs                      # the page, in tools/mountain-page/out; --publish "what changed"
node --test tools/walk-page/mountain.test.mjs          # the seams, walked by the page's body
node --test tools/walk-page/edges.test.mjs             # off every way in eight directions with the key held: nobody is left under the boards (50 s)
node tools/mountain-page/walk.mjs                      # the same in a real browser, by keys
node tools/mountain-page/leap.mjs <folder>             # from the Lip to the raft, a picture at each stage
node tools/walk-page/see-mountain.mjs <folder> "town:hanging:~140,30,10:~120,50,110:0.5" --clouds --out tools/mountain-page/out
```

An address ending in `#the-way-up#hanging`, `#bench`, `#lip`, `#ladder`, `#crown`, `#green`, `#bowl` or `#shoulder` begins there.

## The round (brief 378)

`node tools/mountain-page/round.mjs` walks it by the page itself in a clock of its own, four minutes for the whole; `--from hanging|crown|lip` begins later. From quay to quay it is **28 min 44 s at a walk**:

| Part | Time |
|---|---|
| on foot from the quay through the cloud to the shoulder | 8 min 25 s |
| the hoist | 56 s |
| the street and the ladder way to the crown | 1 min 39 s |
| over the crown's rope bridges to its lake | 2 min 45 s |
| back to the street | 3 min 58 s |
| the bench | 36 s |
| to the Lip, down on the boards, the wing taken | 1 min 33 s |
| the wing (flown by the friend's own steering) | 8 min 32 s |
| the swim to the raft, home to the quay | 20 s |

On it one waves, rides, crosses the bridges, climbs the stairs, sits by the lake and on the bench, lies down on the boards looking over, leaps, lands and is rowed home. It holds no ladder climbed by hand and no friend beside one.

Pictures, 1600 by 900: [the quay](378-quay.jpg), [the ride in the grey](378-ride-in-the-grey.jpg) and [out under the town](378-ride-out-under-the-town.jpg), the market [at noon](378-market-noon.jpg) and [at dusk](378-market-dusk.jpg), [the bench](378-bench.jpg),
[the town at night](378-town-at-night.jpg), [the crown](378-crown.jpg), [the Lip](378-lip.jpg), the wing [over](378-wing-over-the-cloud.jpg) and [under the cloud](378-wing-under-the-cloud.jpg), [down by the raft](378-down-by-the-raft.jpg), [home](378-home.jpg). A software renderer made them, a few frames each: the clouds are softer than on a card.

## For the owner to decide

1. **The crown stands 100 m over the street, not 250.** One sees its houses from the bench, and climbs to them in two minutes. *Our answer: keep it; the guide's heights can follow.*
2. **Who walks up still takes the last hoist.** *Our answer: yes; the town is met from below, hanging, and that is the best sight of it.*
3. **The wing ends the round** at the quay one began from. *Our answer: yes on the page; whether it hurts a game about sailing is in the wing's own study.*

## What is not good yet

- How fast it runs on a real card, and how soon it opens there, is not measured here: this machine has no graphics card.
- The great clouds now come over the light ones in nine seconds (`Heaven.much`), or at once inside the cloud; who takes the wing within those nine seconds still sees one step.
- The four seconds' stop: the other pieces' shaders and the wing's are compiled beside the first steps and a piece is laid when one stands still, or after nine seconds. Direct3D is not here, so whether the stop is gone is not known.
- The grey round the last hoist is seen only from inside the basket; from the shoulder one looks up through clear air.
- The crown's pinnacles are still a smoother stone than the wall under them.
- Night over the whole town cost twice the day on the owner's card; the light cloud is marched more thinly at night, but whether that was it is not measured.
- People are drawn only in the piece one is in.
- On the wing the sea lies deeper than the way up says; the cloud hides the change.
