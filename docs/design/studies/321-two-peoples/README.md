# The peoples of the peak and of the hollow (brief 321)

Two peoples more, made the way the nine cities' were ([149](../149-nine-peoples/README.md)): eight outfits and twelve persons each, a murmur, over forty lines. **All of it is proposed for the owner.**

| | |
|---|---|
| [peak-above-the-clouds.jpg](peak-above-the-clouds.jpg) | The Tied, all eight outfits, in a low sun with the cloud under the boards |
| [hollow-by-lamps.jpg](hollow-by-lamps.jpg) | The hollow's, lit by nothing but their own lamps, the smith's fire and one lamp over the street |
| [twelve-of-each.jpg](twelve-of-each.jpg) | The twelve of each at one scale |
| [moves.jpg](moves.jpg) | Four of each in ten poses, the third in wind |
| [in-the-peak.jpg](in-the-peak.jpg) | In the peak's own page (brief 309's branch at 8000f606), wearing and speaking: a trial, pushed nowhere |
| [in-the-hollow.jpg](in-the-hollow.jpg) | In the hollow's own page (brief 313's at 8931dd2d), wearing: a trial, pushed nowhere |
| [on-the-page.jpg](on-the-page.jpg) | Both speaking in the walking page. The town is the caps', borrowed for the trial |

Who they are: [the peak's](../../cities/peak/people.md), [the hollow's](../../cities/hollow/people.md). What each outfit is for: the end of [wardrobes.md](../149-nine-peoples/wardrobes.md).

## How each is known

| | By outline | By colour |
|---|---|---|
| The peak | a strip of cloth flying from the crown of every cap; a harness crossed at the breast; loads hung from the brow | felt and undyed cloth; deep blue only on a child, a kite maker, a watcher |
| The hollow | a white collar standing behind the head; a lamp on the shoulder; upright quilting | bone, clay, ash; green only on who keeps the Light and who grows cress |

The peak shares cliffs and ropes with the city of the birds, so it was kept away from that wardrobe on purpose: no bill, no bound legs, no padded rings.
The hollow's collar does work: in the picture by lamps it is what makes a face readable.

## How a place takes them

1. **The peak** (walking page): `"folk": "peak"` in `places.json` in place of `chalk`, and no `cloths`; in `cast/peak-hanging.json` each `look` becomes `peak-net-keeper`, `peak-carrier`, `peak-brake-hand`,
   `peak-kite-maker`, `peak-goat-keeper` or `peak-cloud-watcher`; in `Talk/words.json`, `"voice": "peak"` and the borrowed `speaks` block out. The place's own lines stay, and these are laid beside them. Then
   `make.mjs --only peak-hanging` and `talk.mjs`. One line there has three sentences, which `talk.mjs` refuses: "The cloth seller. The blue is not for sale. The blue is for finding you."
   Both branches add to the end of `words.json`: keep both.
2. **The hollow** (a page of its own): `git apply docs/design/studies/321-two-peoples/hollow-page.patch` after merging this branch: old, grown and child each in their own clothes. That page has no talk yet: the lines
   are in `docs/design/cities/hollow/says.txt`, the murmur's numbers in `voice.json`, the letters in `page/letters-hollow.json`. The elders carry a chair on the back, and the page gives them another: one of the two should go.
   The shoulder lamp's flame is the painted colour with part 9; there it is lit like cloth until the page's shader lights it, as `personBurning` does.
3. **Any other place on the walking page:** `"folk": "peak"` or `"hollow"`, `make.mjs --only <key>`, `talk.mjs`: it speaks at once, with no entry in `Talk/words.json`.

## What it costs, counted

| | Whole, as made | Far figure, triangles | Corners, most | Sent |
|---|---:|---:|---:|---:|
| The peak | 5,806 to 6,913 | 1,679 to 1,894 | under 5,400 | 1.01 MB |
| The hollow | 6,470 to 7,570 | 1,598 to 2,051 | under 5,400 | 1.13 MB |

A town of 150 is 53 draws, as every city's. The burning flame is a shader of its own, made only where somebody wears a flame.

## How they sound

The same sentence by the game's own `Murmur` and hum (`soundrender murmurs <folder>`): the peak 4.2 s, thrown up at the end; the hollow 6.4 s, six semitones lower, less than half as loud by its numbers. Measured, not listened to: nobody has heard them yet.

## What is weak

- **The lamp lights nobody in the page.** It glows, but the page's lamps are laid into the air once and cannot walk. A place in the dark should put a small lamp of its own near those who stand.
- **The strip on the cap does not move in the page**, which has no wind on cloth; it is made as if a light wind always blew. In the near figures `Blown` moves it.
- **The strip and the held things** (crook, wind staff, lidded lamp) are in the pictures; only the strip is in the page. What a hand holds there is the page's own.
- **The cap of the peak**, low and round with flaps, is the piece nearest to a real one: worth a look by the owner.
- **Faces were made by the crowd's own chance**, from one seed; nobody chose them one by one.
- A few lines have a tag the game cannot yet give (`+basket`, `+lip`, `+fell`, `+dark`, `+gate`, `+shout`): the game would have to note that a crew came by the lift or the dark, stood on the Lip, fell into the cloud, found the gate, or shouted in the Shout. The page knows only "has just come".
