# The crown stands in the game (brief 412)

Behind the town's own switch, `-town peak-hanging`, off by itself. **Nothing here has been seen in Unity.** It was raised, walked and counted by the game's own C# without it, and drawn by the game's
own shaders on the bench.

![](the-sill.jpg)

## One command

```sh
node tools/make/build.mjs --mountain
node tools/make/town.mjs play peak-hanging <folder>
```

It writes both towns' files (20 s each) and two things to double-click: **Walk in the peak hanging** (up in the basket) and **Stand on the peak crown** (straight to the head of the stair). By hand: the first
one's flags and `-town-stand peak-crown`. With `-town-try <folder>` it stands at the town's ten eyes and then the crown's ten by itself.

## The way up

From the lift: the plank street, the market, the cleft stair to the goats' ledge, and at its east end the **ladder way**: planks and eight flights, 80 m up, a minute and a half on foot. It ends on the first pinnacle,
the Sill, before the first bridge.

The crown stands 100 m over the street, as on the page of the one mountain, not the 279 m of its first plan: one sees its roofs from the bench and is there in two minutes. *Whose word: that page's; say so if the
mountain should have it higher.*

## Ten eyes, and what to look for

Metres are the crown's own; in the town's add -125, 100, -52.

| | Eye (x, up, z) | Look for |
|---|---|---|
| 1 | the stair's head: 250, 4, 176 | No step between the stair's last board and the rock |
| 2 | the Sill: 250, 4, 190 | The picture above. Is the rock of the pinnacle the wall's own, or does one see a seam |
| 3 | the Needle's head: 304, 44, 177 | The two-foot stair behind one: 0.72 m wide, a rope for the hand. Does the camera stay out of the rock |
| 4 | the looms' street: 315, 46, 217 | Steps underfoot, cloth over the drop |
| 5 | the green: 318, 57, 264 | Grass on the rock, goats, children |
| 6 | the byres: 326, 60, 312 | Then on to **the chair**, at 343, 66, 329 |
| 7 | the Step: 286, 74, 354 | The hewn stair up to the Bowl, two lamps on it |
| 8 | the Bowl: 272, 96, 374 | The water. It does not mirror (below) |
| 9 | the kites: 391, 53, 244 | |
| 10 | the combs: 246, 58, 280 | The nets stand still |

**Use the chair.** It goes to and fro by itself by the world's clock, 16 s at each end, 49 s over 64 m: walk in at the open side, a bar closes, it turns about on its rope half way, walk out on the far tooth.
Two players see it in one place and nothing is sent for it. Look for: no shake underfoot, no way to fall out.

**Fall off a bridge.** Grey, and one stands at the stair's head again.

**By night** (`-start-hour 21`): lamps light the rock and the houses' panes are warm.

## Three things most likely wrong

| What one would see | Where to mend it |
|---|---|
| The crown's houses stand and its rock is not there, or comes late | `PeakChunks` (`MadeIslands/PeakCliffs.cs`): its box now reaches back to 470 |
| Lamps go out in one of the two towns as one climbs between them: the shaders hold one town's lamps at a time, and they change hands 12 m under the crown's floor | `TownUpon.Among` |
| One is shaken in the chair, or left behind | `TownChair.Update`, the same way of carrying as the lift's |

## Is it fast enough

Not measured: no graphics card was here. Counted, the dearest of sixteen ways one can look:

| Eye | The town | The crown | The rock | All, triangles | All, draws |
|---|---:|---:|---:|---:|---:|
| the reader's bench | 414 k | 289 k | 649 k | 1,352 k | 488 |
| the goats' ledge | 405 k | 313 k | 487 k | 1,205 k | 429 |
| the Lip, outward | 343 k | 289 k | 25 k | 657 k | 217 |
| the stair's head | 325 k | 407 k | 361 k | 1,093 k | 382 |
| the Bowl | 284 k | 446 k | 544 k | 1,274 k | 449 |
| *giants' landing, its dearest* | | | | *1,725 k* | *269* |

(Counted before the pines were made in tufts: the crown is some 50 k triangles more now, the draws the same.)

**Draws are the number to look at:** more than the giants' 269, for each piece of rock is one.

- **The file:** `Towns/peak-crown.town`, 10.9 MB, read in 0.4 s beside the town's 3.8. On its page the crown was 17.6 MB and 1,250 k triangles: its rock is out of it, one with the wall's, and what stands far off is drawn plainer.
- **The rock costs more to raise:** 2.3 s to find its pieces and 9 s for those that must stand first, on four workers; the town alone was said to take 3. It is done while one rides up. If the first minute stutters, look here.
- With no `peak-crown.town` beside the build the town stands as before, and the log says so.

## Walked

On the very shapes the game collides with, by the core: 37 of 37 doors, 36 of 36 rooms, 25 of 25 ways, all from the head of the stair, the far tooth by the chair; and in the town 51 of 51 ways, the stair among them
(`CrownInPlayTests`, `PlaceChairTests`, `PeakInPlayTests`). Walking there in Unity's own body is yours to try.

## Beside the page

![](beside-the-page.jpg)

Left the game's shaders on the bench, right the page. The bench draws no sea of cloud; the game does. More: [the way up](ladder-foot.jpg), [from the bench](from-the-bench.jpg), [the green](the-green.jpg),
[from the Needle](the-needle.jpg), [the long bridge](bridge-long.jpg), [the chair](chair.jpg), [night](crown-night.jpg).

**Lost, and what each would take** (hours are a guess):

| Missing | Would take |
|---|---|
| The lake mirrors nothing: it is a flat blue | the game's own still water on it, 2 h |
| Nets, cloth, bridges and kites do not move | a sway in the kit's shader told by the piece (`PlaceStir` says how much), 3 h |
| The cloud that pours over the saddle of an evening | the page's volume, or the mountain's own cloud led there, 4 h or more |
| People do little, as on the page | |

## After the curator's look (11:02)

- **The pines** are tufts with sky between them, not plates ([the looms' street](looms-street.jpg)).
- **The purple ground by night** was the colourless pane below; [the night](crown-night.jpg) is drawn anew.
- **The grey slab over the reader's bench** is the weather reader's eave from below. Every slate roof of the hanging side has rafters and battens under its slates now; at that corner one sees one rafter and the slab still
  has a straight edge.
- **Not done:** the cold rim of a moonlit rock. The rock's shader has none, and the wall under the street stays black by night.

## Found on the way

- **Windows lit the ground pink** by night: a glowing pane had no colour of its own, and a missing colour is magenta. The six villages' door lamps had it too. Mended for all (`TownLamps.Burning`), held by a test.
- The mountain behind the town was cut back so that the crown stands free in it (`PeakMountain.CrownsRoom`, one line in `Height`); the needles are as they were. Whoever works on them: keep that line.
- `feature/peak-crown` came in whole; its fifteen long methods were split, its shapes the same to the last bit.
