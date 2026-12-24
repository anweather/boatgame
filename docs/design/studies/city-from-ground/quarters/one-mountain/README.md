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

## For the owner to decide

1. **The crown stands 100 m over the street, not 250.** One sees its houses from the bench, and climbs to them in two minutes. *Our answer: keep it; the guide's heights can follow.*
2. **Who walks up still takes the last hoist.** *Our answer: yes; the town is met from below, hanging, and that is the best sight of it.*
3. **The wing ends the round** at the quay one began from. *Our answer: yes on the page; whether it hurts a game about sailing is in the wing's own study.*

## What is not good yet

- How fast it runs on a real card, and how soon it opens there, is not measured here: this machine has no graphics card.
- When the great clouds take over from the light ones the sky changes in one step, some time after one has begun to walk.
- The crown's pinnacles are a yellower, smoother stone than the wall under them.
- Night over the whole town cost twice the day on the owner's card; the light cloud is marched more thinly at night, but whether that was it is not measured.
- People are drawn only in the piece one is in.
- On the wing the sea lies deeper than the way up says; the cloud hides the change.
