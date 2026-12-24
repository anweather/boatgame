# The way in to the city in the cave (brief 314)

The passages from a sea cave to the ledge over the town in the hollow: one way shaped by hand like a piece of music, two wrong ones, and one that comes back.
Drawn on a page of its own (branch `pages/hollow-way-in`); nothing of it is in the game. How real caves go, with sources: [how-caves-go.md](how-caves-go.md).

![](pictures/18-the-ledge.jpg)

Films: [all of it in seven pieces](the-way-in.mp4), [the last twenty steps](the-last-twenty-steps.mp4).

## The score

Minutes are of somebody who knows the signs (6 min 10 s in all, `HollowWayInTests`). Nobody has yet gone through it for the first time: the 12 to 18 minutes asked for are not measured.

| Min | Where | What it does |
|---|---|---|
| 0 | the sea cave, the day behind one ([1](pictures/01-sea-cave.jpg), [2](pictures/02-the-day-behind.jpg)) | easy |
| 0.3 | the dive, a pocket of air half way ([3](pictures/03-the-dive.jpg)) | the first fright: one breath, no light but behind and, late, ahead |
| 1 | the grey hall, the last grey light, torches beside an ember ([4](pictures/04-the-grey-hall.jpg)) | rest; from here the light is what one carries |
| 1.5 | the canyon, 75 m, always a little narrower ([5](pictures/05-the-canyon.jpg)) | unease; a small round room at its end |
| 2.5 | the squeeze, 0.42 m ([6](pictures/06-the-squeeze.jpg)), then the crawl in cold water with a bell to kneel up in half way ([7](pictures/07-the-crawl.jpg)) | tight |
| 3.8 | the pit, 7 m down by the hands ([8](pictures/08-the-pit.jpg)) | |
| 4.3 | **the black hall**, 68 by 50 m, no wall seen; the cord is torn after 15 m, then small heaps of stones ([9](pictures/09-the-black-hall.jpg)) | the worst: it is open |
| 5 | the fork of three ([10](pictures/10-the-fork.jpg)), the low arch with the water ([14](pictures/14-the-low-arch.jpg)) | the choice |
| 5.4 | the chimney, 13 m in two climbs, a perch between ([15](pictures/15-the-chimney.jpg)), the crack that breathes, uphill ([16](pictures/16-the-crack.jpg)) | |
| 6 | a bend, a glow ([17](pictures/17-the-glow.jpg)), the ledge | |

**Wrong ways:** the wide one goes down to [a still pool under dripstone](pictures/11-the-still-pool.jpg); the high one to [a sea beast in the rock and the hands somebody left beside it](pictures/12-the-old-one.jpg).
Off the high one a round way comes out on [a balcony over the black hall](pictures/13-the-balcony.jpg), a rope down from it. From everywhere there is a way on or back.

**What tells the right way:** the flame leans (air only where it goes through; none in the wrong ways, too thinly spread to feel in the black hall), soot at a hand's height every 5.5 m,
the knotted cord, the water. At the fork the biggest hole is wrong and the lowest right.

## Where it is

- **The maker** (plain C#, `unity/Assets/Boat/Scripts/LandPlan/Hollow/`): `PassageNet` and `WornPassage` (a cave as a net: each passage its kind, sizes, slope, water, air), `PassageRock` (rock or air at any place, water, draught),
  `HollowWayIn` (this one), `PassageBody` (a simple body: stoops, crawls, turns its shoulders, dives, climbs), `PassageWalker` (somebody who knows the way; tests and films). The skin is `GorgeSkin`'s.
- **Tests:** `core/Tests.Landplan/HollowWayInTests` walks every leg both ways, floods the whole hollow for leaks, holds rock between passages, the flame and the ledge.
- **The page:** `node tools/hollow-way-page/make.mjs` (20 s), `look.mjs pictures|films`, `page.test.mjs`; `--publish "<what changed>"` puts it on `pages/hollow-way-in`. The page runs these very C# files, turned (`tools/walk-code`).
  An address ending in `#debug` shows milliseconds a frame. Up to 380,000 triangles a frame and 130 draws, 10 MB sent; **timed on no real card**, only on this machine's software one, so it lowers its own size when a frame takes over 26 ms.

## Joining it to the town (brief 313) and the rest

- It ends on the town's ledge as its guide puts it, 30 m over the lake: `HollowWayIn.InTheHall` turns a place here into the hall's metres. The town seen from the ledge on this page is a stand-in of lamps and boxes (`cityStandIn` in `cave.js`).
- The better body of brief 315 (`feature/a-body-in-a-cave`) had not said READY; what can be gripped here is a `CaveHold` (from, to, which way out of the rock, where one stands over and under it).
- The page's sounds (`heard.js`) are sums made in the page, checked by nobody's ear. Brief 320 has the real ones.
- For the game: passages streamed in chunks as the gorge's, the body in Unity's own controller, one shadowed torch.

## Two strangers (2026-12-24)

Told nothing, one saw the films as stills two seconds apart, the other eleven pictures.

- Turn back: in the dive's dark middle ("I can't tell if I have air"), where the cord ends in the black hall, and at the crack.
- On: the ledge "easily"; the end taken for a hidden town, or a shrine with candles.
- The fork: the right one was chosen, by the water. "Most people would go left."
- Dull: the crawl that never changed, the climb with one's face to a wall. Since then the crawl has bends and the bell, the climb a perch and a look upward.
- Mended: hairline cracks between chunks, the stiff arm, stuck-on steps, a cut-off shaft of light, water like a dark sheet. They have not seen it since.

## Weak still

The climb is the plainest part. Stone close to the torch is soft and very golden. The friend is lit but casts no shadow. On a phone it is walked with two thumbs and takes hold by itself; tried on no phone.

## For the user to decide

1. Does a torch of eleven minutes frighten or nag? *My answer: keep it; there are six places with more.*
2. When it goes out one still sees half a metre, as if by touch. Or true black? *Mine: as it is, for black stops play.*
3. Running out of breath, or falling over 9 m, puts one back where one last breathed or stood. Is that enough? *Mine: yes; it is the dark that should frighten.*
4. The dive needs no torch and none survives it, so the first is found after it. *Mine: right; it makes the grey hall a gift.*
